namespace ToptanSatisTakip.Model.Entities.Base
{
    /// <summary>
    /// Aktif/Pasif durumu olan entity'ler için temel sınıf.
    /// Durum = true  → Aktif
    /// Durum = false → Pasif
    /// </summary>
    public class BaseEntityDurum : BaseEntity
    {
        public bool Durum { get; set; } = true;
    }
}
