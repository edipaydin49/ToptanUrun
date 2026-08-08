// =============================================================================
// DOSYA   : BelgeZinciriForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BaseForms
// AMAÇ    : Sipariş → İrsaliye → Fatura zincirini tek bir salt okunur listede
//           gösteren genel dialog. Hangi belgeden açıldığına bakılmaksızın
//           (Sipariş, İrsaliye veya Satış Faturası) zincirin tamamını bulur:
//           Irsaliye.SiparisId ve Irsaliye.FaturaId FK'ları takip edilerek
//           ilişkili tüm belgeler tek listede toplanır.
//           SiparisListForm / IrsaliyeListForm / SatisFaturaListForm'daki
//           "Belge Hareketleri" (sağ tık) menüsünden açılır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;

namespace ToptanSatisTakip.UI.Win.Forms.BaseForms
{
    /// <summary>Belge Hareketleri zincirinde bir satırı temsil eder.</summary>
    public class BelgeZinciriSatiri
    {
        public string BelgeTuru { get; set; }
        public string Kod { get; set; }
        public DateTime Tarih { get; set; }
        public string CariAdi { get; set; }
        public decimal? Tutar { get; set; }
        public string Durum { get; set; }
    }

    public partial class BelgeZinciriForm : DevExpress.XtraEditors.XtraForm
    {
        public BelgeZinciriForm(KartTuru baslangicTuru, long baslangicId)
        {
            InitializeComponent();
            Text = "Belge Hareketleri";

            grid.DataSource = ZinciriGetir(baslangicTuru, baslangicId);

            btnKapat.Click += (s, e) => Close();
        }

        /// <summary>
        /// Başlangıç belgesinden (Sipariş/İrsaliye/Fatura fark etmeksizin) yola
        /// çıkarak zincirin tamamını (Sipariş + bağlı İrsaliye'ler + bağlı
        /// Fatura'lar) toplar.
        /// </summary>
        private static List<BelgeZinciriSatiri> ZinciriGetir(KartTuru baslangicTuru, long baslangicId)
        {
            long? siparisId = null;

            switch (baslangicTuru)
            {
                case KartTuru.Siparis:
                    siparisId = baslangicId;
                    break;
                case KartTuru.Irsaliye:
                    siparisId = (new IrsaliyeBll().Single(x => x.Id == baslangicId) as IrsaliyeS)?.SiparisId;
                    break;
                case KartTuru.SatisFaturasi:
                    siparisId = (new SatisFaturaBll().Single(x => x.Id == baslangicId) as SatisFaturaS)?.SiparisId;
                    break;
            }

            var satirlar = new List<BelgeZinciriSatiri>();

            if (siparisId != null)
            {
                var siparis = new SiparisBll().List(x => x.Id == siparisId).Cast<SiparisL>().FirstOrDefault();
                if (siparis != null)
                    satirlar.Add(new BelgeZinciriSatiri
                    {
                        BelgeTuru = "Sipariş",
                        Kod = siparis.Kod,
                        Tarih = siparis.SiparisTarihi,
                        CariAdi = siparis.CariAdi,
                        Tutar = siparis.GenelToplam,
                        Durum = siparis.SiparisDurumu.ToName()
                    });
            }

            // İrsaliyeler: siparişe bağlıysa siparişin tüm irsaliyeleri, değilse
            // (doğrudan/sipariş dışı irsaliye) sadece başlangıç irsaliyesi.
            var irsaliyeler = siparisId != null
                ? new IrsaliyeBll().BelgeZinciriIcinGetir(x => x.SiparisId == siparisId).ToList()
                : baslangicTuru == KartTuru.Irsaliye
                    ? new IrsaliyeBll().BelgeZinciriIcinGetir(x => x.Id == baslangicId).ToList()
                    : new List<IrsaliyeS>();

            satirlar.AddRange(irsaliyeler.Select(x => new BelgeZinciriSatiri
            {
                BelgeTuru = "İrsaliye",
                Kod = x.Kod,
                Tarih = x.IrsaliyeTarihi,
                CariAdi = x.CariAdi,
                Tutar = null,
                Durum = x.IrsaliyeTuru.ToName()
            }));

            // Faturalar: siparişten doğrudan kesilenler + irsaliyeden dönüştürülenler
            // + (sipariş/irsaliye zinciri yoksa) başlangıç faturasının kendisi.
            var faturaIdleriIrsaliyeden = irsaliyeler
                .Where(x => x.FaturaId != null)
                .Select(x => x.FaturaId.Value)
                .ToList();

            var baslangicBizzatFatura = baslangicTuru == KartTuru.SatisFaturasi;

            var faturalar = new SatisFaturaBll()
                .List(x => (siparisId != null && x.SiparisId == siparisId)
                    || faturaIdleriIrsaliyeden.Contains(x.Id)
                    || (baslangicBizzatFatura && x.Id == baslangicId))
                .Cast<SatisFaturaL>()
                .ToList();

            satirlar.AddRange(faturalar.Select(x => new BelgeZinciriSatiri
            {
                BelgeTuru = "Fatura",
                Kod = x.Kod,
                Tarih = x.FaturaTarihi,
                CariAdi = x.CariAdi,
                Tutar = x.GenelToplam,
                Durum = x.Iptal ? "İptal Edildi" : "Geçerli"
            }));

            return satirlar;
        }
    }
}
