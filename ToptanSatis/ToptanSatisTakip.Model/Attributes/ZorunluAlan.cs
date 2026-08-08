using System;

namespace ToptanSatisTakip.Model.Attributes
{
    /// <summary>
    /// Zorunlu alan validasyonu için kullanılır.
    /// Validation sırasında alan boşsa hata verir ve ilgili control'e focus yapar.
    /// </summary>
    public class ZorunluAlan : Attribute
    {
        public string Description { get; }
        public string ControlName { get; }

        /// <param name="description">Uyarı mesajında gösterilecek alan adı (ör: "Stok Adı")</param>
        /// <param name="controlName">Hata sonrası focus olacak control adı (ör: "txtStokAdi")</param>
        public ZorunluAlan(string description, string controlName)
        {
            Description = description;
            ControlName = controlName;
        }
    }
}
