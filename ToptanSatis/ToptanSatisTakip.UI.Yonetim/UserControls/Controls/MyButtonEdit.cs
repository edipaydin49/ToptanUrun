// =============================================================================
// DOSYA   : MyButtonEdit.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Controls
// AMAÇ    : Popup liste seçimi için düğmeli metin kutusu.
//           Özellikler:
//             - Metin alanı yazılamaz (seçim sadece popup listeden yapılır)
//             - Id property'si: seçilen kaydın veritabanı Id'sini tutar
//             - IdChanged event: Id değişince bağlı kontrolleri tetikler
//               Örn: Cari seçilince plasiyer combo'su güncellenir
//             - EnabledChange event: bağlı kontrollerin aktif/pasif durumu
//             - F4 kısayolu ile popup liste açılır (SelectFunctions.Sec)
//             - Varsayılan StatusBarKisayol: "F4 :"
// KULLANIM: Cari, Stok, Plasiyer, Şube gibi ilişkili kayıt seçimlerinde
// =============================================================================

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.ComponentModel;
using System.Drawing;
using ToptanSatisTakip.UI.Yonetim.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    /// <summary>
    /// Cari, stok, şube gibi ilişkili kayıt seçimi için popup düğmeli kontrol.
    /// F4 tuşu veya düğmeye tıklama ile SelectFunctions.Sec() çağrılır.
    /// </summary>
    [ToolboxItem(true)]
    public class MyButtonEdit : ButtonEdit, IStatusBarKisayol
    {
        public MyButtonEdit()
        {
            // Kullanıcı buraya doğrudan yazamaz, sadece popup'tan seçer
            Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            Properties.AppearanceFocused.BackColor = Color.LightCyan;
        }

        public override bool EnterMoveNextControl { get; set; } = true;
        public string StatusBarAciklama { get; set; }
        public string StatusBarKisayol { get; set; } = "F4 :";
        public string StatusBarKisayolAciklama { get; set; }

        #region Id Property ve Events

        private long? _id;

        /// <summary>
        /// Seçilen kaydın veritabanı Id değeri.
        /// BLL'e gönderilecek foreign key değeri buradan alınır.
        /// Değer değiştiğinde IdChanged ve EnabledChange event'leri tetiklenir.
        /// </summary>
        [Browsable(false)] // Designer property listesinde görünmez
        public long? Id
        {
            get { return _id; }
            set
            {
                var oldValue = _id;
                var newValue = value;

                // Aynı değer tekrar set edilirse event tetikleme
                if (newValue.HasValue && oldValue.HasValue && newValue == oldValue)
                    return;

                _id = value;

                // Seçilen kaydın Id'si değişti — bağlı kontrolleri bilgilendir
                IdChanged?.Invoke(this, new IdChangedEventArgs(oldValue, newValue));

                // Bağlı kontrollerin aktif/pasif durumunu güncelle
                EnabledChange(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Seçilen Id değiştiğinde tetiklenir.
        /// Örn: Banka seçilince Banka Şube combo'su bu event ile dolar.
        /// delegate {} yazarak null kontrolü gerekmez.
        /// </summary>
        public event EventHandler<IdChangedEventArgs> IdChanged = delegate { };

        /// <summary>
        /// Kontrol aktif/pasif durumu değiştiğinde tetiklenir.
        /// Bağlı kontrollerin Enabled durumunu yönetmek için kullanılır.
        /// </summary>
        public event EventHandler EnabledChange = delegate { };

        #endregion
    }

    /// <summary>
    /// IdChanged event'i için eski ve yeni Id değerlerini taşıyan event argümanı.
    /// </summary>
    public class IdChangedEventArgs : EventArgs
    {
        public IdChangedEventArgs(long? oldValue, long? newValue)
        {
            OldValue = oldValue;
            NewValue = newValue;
        }

        /// <summary>Değişmeden önceki Id değeri.</summary>
        public long? OldValue { get; }

        /// <summary>Yeni seçilen Id değeri.</summary>
        public long? NewValue { get; }
    }
}