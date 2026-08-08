namespace ToptanSatisTakip.Model.Entities.Base.Interfaces
{
    /// <summary>
    /// Grid üzerinde satır bazlı Insert/Update/Delete takibi için kullanılır.
    /// Alt tablo (hareket) DTO'ları bu interface'i implement eder.
    /// </summary>
    public interface IBaseHareketEntity
    {
        bool Insert { get; set; }
        bool Update { get; set; }
        bool Delete { get; set; }
    }
}
