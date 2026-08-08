namespace ToptanSatisTakip.Model.Entities.Base.Interfaces
{
    /// <summary>
    /// Buluta senkronizasyon takibi yapılabilen entity'lerin ortak arayüzü.
    /// BaseEntity ve BaseHareketEntity tarafından implement edilir — böylece
    /// tüm tablolar otomatik olarak IsSenkronize alanına sahip olur.
    /// SenkronizasyonBll bu arayüz üzerinden generic çalışır.
    /// </summary>
    public interface ISenkronizeEdilebilir
    {
        bool IsSenkronize { get; set; }
    }
}
