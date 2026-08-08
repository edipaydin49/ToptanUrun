using System;
using ToptanSatisTakip.Common.Enums;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// İşlem denetim izi grid listesi DTO'su — IslemGunluguListForm tarafından kullanılır.
    /// </summary>
    public class IslemGunluguL
    {
        public long Id { get; set; }
        public string Tablo { get; set; }
        public long KayitId { get; set; }
        public IslemTuru IslemTuru { get; set; }
        public string Alan { get; set; }
        public string EskiDeger { get; set; }
        public string YeniDeger { get; set; }
        public DateTime Tarih { get; set; }
        public string KullaniciAdi { get; set; }
    }
}
