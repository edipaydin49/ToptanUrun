using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ToptanSatisTakip.Common.Functions
{
    public static class EnumFunctions
    {
        // ── Attribute Okuma ─────────────────────────────────────────────────────

        private static T GetAttribute<T>(this Enum value) where T : Attribute
        {
            if (value == null) return null;

            var memberInfo = value.GetType().GetMember(value.ToString());
            if (memberInfo.Length == 0) return null;

            var attributes = memberInfo[0].GetCustomAttributes(typeof(T), false);
            return attributes.Length > 0 ? (T)attributes[0] : null;
        }

        // ── Description Okuma ────────────────────────────────────────────────────

        /// <summary>
        /// [Description] attribute değerini döndürür.
        /// Örnek: KartTuru.Stok → "Stok Kartı"
        /// </summary>
        public static string ToName(this Enum value)
        {
            if (value == null) return string.Empty;
            var attribute = value.GetAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : value.ToString();
        }

        // ── Liste Üretimi ────────────────────────────────────────────────────────

        /// <summary>
        /// Enum türündeki tüm Description değerlerini liste olarak döndürür.
        /// </summary>
        public static IReadOnlyList<string> GetDescriptionList<T>() where T : struct
        {
            return typeof(T)
                .GetMembers()
                .SelectMany(m => m.GetCustomAttributes(typeof(DescriptionAttribute), true)
                    .Cast<DescriptionAttribute>())
                .Select(a => a.Description)
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Enum türündeki tüm değerleri (değer, açıklama) çiftleri olarak döndürür.
        /// Combo box / dropdown doldurmak için kullanışlıdır.
        /// </summary>
        public static IReadOnlyList<KeyValuePair<T, string>> GetEnumList<T>() where T : struct
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e => new KeyValuePair<T, string>(e, ((Enum)(object)e).ToName()))
                .ToList()
                .AsReadOnly();
        }

        // ── Enum Parse ───────────────────────────────────────────────────────────

        /// <summary>
        /// İsim veya Description string'inden enum değerini döndürür.
        /// Örnek: "Stok Kartı".GetEnum&lt;KartTuru&gt;() → KartTuru.Stok
        /// </summary>
        public static T GetEnum<T>(this string description) where T : struct
        {
            if (string.IsNullOrWhiteSpace(description))
                return default(T);

            // Önce doğrudan isim eşleşmesi
            if (Enum.IsDefined(typeof(T), description))
                return (T)Enum.Parse(typeof(T), description, true);

            // Sonra Description eşleşmesi
            foreach (var name in Enum.GetNames(typeof(T)))
            {
                var enumVal = (T)Enum.Parse(typeof(T), name);
                if (description == ((Enum)(object)enumVal).ToName())
                    return enumVal;
            }

            return default(T);
        }

        /// <summary>
        /// Byte değerinden enum döndürür (veritabanı okumalarında kullanışlıdır).
        /// </summary>
        public static T GetEnumByValue<T>(this byte value) where T : struct
        {
            if (Enum.IsDefined(typeof(T), value))
                return (T)Enum.ToObject(typeof(T), value);

            return default(T);
        }
    }
}