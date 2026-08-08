using System;

namespace ToptanSatisTakip.Model.Attributes
{
    /// <summary>
    /// Mükerrer kayıt kontrolü için kullanılır.
    /// Validation sırasında aynı kod daha önce kullanılmışsa hata verir.
    /// </summary>
    public class Kod : Attribute
    {
        public string Description { get; }
        public string ControlName { get; }

        /// <param name="description">Uyarı mesajında gösterilecek açıklama (ör: "Stok Kodu")</param>
        /// <param name="controlName">Hata sonrası focus olacak control adı (ör: "txtKod")</param>
        public Kod(string description, string controlName)
        {
            Description = description;
            ControlName = controlName;
        }
    }
}
