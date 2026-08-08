using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// İndirimin uygulanacağı stok/ürün grubu bilgileri.
    /// </summary>
    public class IndirimUrunBilgileri : BaseHareketEntity
    {
        public long IndirimId { get; set; }
        public long? StokId { get; set; }
        public long? UrunGrubuId { get; set; }
        public long? UrunKategorisiId { get; set; }

        // Navigation
        public Indirim Indirim { get; set; }
        public Stok Stok { get; set; }
        public UrunGrubu UrunGrubu { get; set; }
        public UrunKategorisi UrunKategorisi { get; set; }
    }
}