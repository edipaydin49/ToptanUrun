using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Dal.Interfaces;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.Base
{
    public class BaseBll<T, TContext> : IBaseBll
        where T : BaseEntity
        where TContext : DbContext
    {
        private readonly Control _ctrl;
        private IUnitOfWork<T> _unitOfWork;

        // ── Validation ───────────────────────────────────────────────────────────

        private bool Validation(
            IslemTuru islemTuru,
            BaseEntity oldEntity,
            BaseEntity currentEntity,
            Expression<Func<T, bool>> filter)
        {
            var errorControl = GetValidationErrorKontrol();
            if (errorControl == null) return true;

            if (_ctrl != null && _ctrl.Controls[errorControl] != null)
                _ctrl.Controls[errorControl].Focus();

            return false;

            string GetValidationErrorKontrol()
            {
                // Boş alan kontrolü
                foreach (var property in typeof(T).GetPropertyAttributesFromType<ZorunluAlan>())
                {
                    if (property.Attribute == null) continue;
                    var tEntity = currentEntity.EntityConvert<T>();
                    var value = property.Property.GetValue(tEntity);

                    if (property.Property.PropertyType == typeof(long))
                        if ((long)value == 0) value = null;

                    if (!string.IsNullOrEmpty(value != null ? value.ToString() : null)) continue;

                    Messages.HataliVeriMesaji(property.Attribute.Description);
                    return property.Attribute.ControlName;
                }

                // Mükerrer kod kontrolü
                foreach (var property in typeof(T).GetPropertyAttributesFromType<Kod>())
                {
                    if (property.Attribute == null) continue;
                    if (islemTuru == IslemTuru.EntityUpdate && oldEntity.Kod == currentEntity.Kod) continue;
                    if (_unitOfWork.Rep.Count(filter) < 1) continue;

                    Messages.MukerrerKayitHataMesaji(property.Attribute.Description);
                    return property.Attribute.ControlName;
                }

                return null;
            }
        }

        // ── Constructors ─────────────────────────────────────────────────────────

        protected BaseBll() { }

        protected BaseBll(Control ctrl)
        {
            _ctrl = ctrl;
        }

        // ── Korumalı Base Metodlar ───────────────────────────────────────────────

        protected TResult BaseSingle<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            return _unitOfWork.Rep.Find(filter, selector);
        }

        protected IQueryable<TResult> BaseList<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            return _unitOfWork.Rep.Select(filter, selector);
        }

        protected bool BaseInsert(BaseEntity entity, Expression<Func<T, bool>> filter)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            if (!Validation(IslemTuru.EntityInsert, null, entity, filter)) return false;
            _unitOfWork.Rep.Insert(entity.EntityConvert<T>());
            var basarili = _unitOfWork.Save();

            if (basarili) IslemGunluguKaydet(IslemTuru.EntityInsert, entity.Id, null, null, null);
            return basarili;
        }

        protected bool BaseUpdate(
            BaseEntity oldEntity,
            BaseEntity currentEntity,
            Expression<Func<T, bool>> filter)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            if (!Validation(IslemTuru.EntityUpdate, oldEntity, currentEntity, filter)) return false;

            var degisenAlanlar = oldEntity.DegisenAlanlariGetir(currentEntity);
            if (degisenAlanlar.Count == 0) return true;

            _unitOfWork.Rep.Update(currentEntity.EntityConvert<T>(), degisenAlanlar);
            var basarili = _unitOfWork.Save();

            if (basarili) IslemGunluguKaydetToplu(oldEntity, currentEntity, degisenAlanlar);

            return basarili;
        }

        protected bool BaseDelete(BaseEntity entity, KartTuru kartTuru, bool mesajVer = true)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            if (mesajVer && Messages.SilMesaj(kartTuru.ToName()) != DialogResult.Yes) return false;
            _unitOfWork.Rep.Delete(entity.EntityConvert<T>());
            var basarili = _unitOfWork.Save();

            if (basarili) IslemGunluguKaydet(IslemTuru.EntityDelete, entity.Id, null, null, null);
            return basarili;
        }

        /// <summary>
        /// İşlem denetim izi (audit log) satırı yazar — Insert/Update/Delete
        /// başarıyla kaydedildikten SONRA çağrılır, en iyi çaba (best-effort)
        /// ile çalışır: herhangi bir hata (ör. IslemGunlugu tablosuna erişim
        /// sorunu) sessizce yutulur ve ASLA ana kayıt işlemine yansımaz —
        /// bu yüzden burada dönüş değeri yoktur, sadece dene/başarısız olursa
        /// vazgeç mantığı vardır.
        /// </summary>
        private void IslemGunluguKaydet(
            IslemTuru islemTuru, long kayitId, string alan, object eskiDeger, object yeniDeger)
        {
            try
            {
                var kayit = new IslemGunlugu
                {
                    Tablo = typeof(T).Name,
                    KayitId = kayitId,
                    IslemTuru = islemTuru,
                    Alan = alan,
                    EskiDeger = eskiDeger?.ToString(),
                    YeniDeger = yeniDeger?.ToString(),
                    Tarih = DateTime.Now,
                    KullaniciId = OturumBilgisi.KullaniciId
                };

                new IslemGunluguBll().InsertSingleSessiz(kayit);
            }
            catch
            {
                // Denetim izi kaydı asla ana kayıt işlemini engellememeli.
            }
        }

        /// <summary>
        /// BaseUpdate'te değişen alanların hepsini TEK bir toplu ekleme ile
        /// (alan başına ayrı bağlantı/SaveChanges açmadan) kaydeder.
        /// </summary>
        private void IslemGunluguKaydetToplu(BaseEntity oldEntity, BaseEntity currentEntity, List<string> degisenAlanlar)
        {
            try
            {
                var kayitlar = degisenAlanlar.Select(alan =>
                {
                    var prop = currentEntity.GetType().GetProperty(alan);
                    var eski = prop?.GetValue(oldEntity);
                    var yeni = prop?.GetValue(currentEntity);
                    return (BaseHareketEntity)new IslemGunlugu
                    {
                        Tablo = typeof(T).Name,
                        KayitId = currentEntity.Id,
                        IslemTuru = IslemTuru.EntityUpdate,
                        Alan = alan,
                        EskiDeger = eski?.ToString(),
                        YeniDeger = yeni?.ToString(),
                        Tarih = DateTime.Now,
                        KullaniciId = OturumBilgisi.KullaniciId
                    };
                }).ToList();

                new IslemGunluguBll().InsertSessiz(kayitlar);
            }
            catch
            {
                // Denetim izi kaydı asla ana kayıt işlemini engellememeli.
            }
        }

        /// <summary>
        /// Doğrulama (ZorunluAlan/mükerrer Kod kontrolü) YAPMADAN, SADECE
        /// belirtilen alan(lar)ı partial UPDATE eder. StokMiktari gibi arka
        /// planda (satış/sevkiyat/stok hareketi kaydı sırasında) otomatik
        /// güncellenen sayısal alanlar için kullanılır — kullanıcı formundan
        /// gelen tam/geçerli bir entity olmadığından normal BaseUpdate'in
        /// validasyonu (diğer ZorunluAlan'lar dolu değil) burada uygunsuz düşer.
        /// </summary>
        protected bool BasePartialUpdate(BaseEntity entity, string[] fields)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            _unitOfWork.Rep.Update(entity.EntityConvert<T>(), fields);
            return _unitOfWork.Save();
        }

        protected string BaseYeniKodVer(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            Expression<Func<T, bool>> where = null)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _unitOfWork);
            return where == null
                ? _unitOfWork.Rep.YeniKodUret(prefix, kodSelector)
                : _unitOfWork.Rep.YeniKodUret(prefix, kodSelector, where);
        }

        // ── Dispose ──────────────────────────────────────────────────────────────

        public void Dispose()
        {
            if (_ctrl != null) _ctrl.Dispose();
            if (_unitOfWork != null) _unitOfWork.Dispose();
        }
    }
}