// =============================================================================
// DOSYA   : IBaseFormShow.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Show / Interfaces
// AMAÇ    : EditForm açma mekanizmasını soyutlayan arayüz.
//           ShowEditForms<TForm> bu interface'i implement eder.
//           BaseListForm.formShow değişkeni bu tipi tutar —
//           hangi EditForm'un açılacağını runtime'da belirler.
//
//           Kullanım:
//             protected IBaseFormShow formShow;
//             formShow = new ShowEditForms<BankaEditForm>();
//             formShow.ShowDialogEditForms(kartTuru, id);
// =============================================================================

using ToptanSatisTakip.Common.Enums;

namespace ToptanSatisTakip.UI.Yonetim.Show.Interfaces
{
    /// <summary>
    /// BaseListForm'daki Düzenle butonu için EditForm açma sözleşmesi.
    /// Her liste formu kendi ShowEditForms&lt;TEditForm&gt;() örneğini
    /// bu interface üzerinden kullanır.
    /// </summary>
    public interface IBaseFormShow
    {
        /// <summary>
        /// Yeni (id=0) veya mevcut (id>0) kaydı düzenlemek için EditForm açar.
        /// id = 0 → Insert modu, id > 0 → Update modu.
        /// Yetki kontrolü içeride yapılır.
        /// </summary>
        /// <param name="kartTuru">Açılacak formun kart türü — yetki kontrolü için</param>
        /// <param name="id">Düzenlenecek kaydın Id'si (0 = yeni kayıt)</param>
        /// <returns>Kaydedilen kaydın Id'si, iptal edilirse 0 döner</returns>
        long ShowDialogEditForms(KartTuru kartTuru, long id);
    }
}