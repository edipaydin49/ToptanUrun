using System;
using System.Collections.Generic;
using System.Linq;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Bll.Functions
{
    public static class Converts
    {
        /// <summary>
        /// Kaynak entity'yi hedef tipine dönüştürür.
        /// Aynı isimli property'leri kopyalar, navigation property'leri atlar.
        /// </summary>
        public static TTarget EntityConvert<TTarget>(this IBaseEntity source)
        {
            if (source == null) return default(TTarget);

            var hedef = Activator.CreateInstance<TTarget>();
            var kaynakProp = source.GetType().GetProperties();
            var hedefProp = typeof(TTarget).GetProperties();

            foreach (var kp in kaynakProp)
            {
                // Navigation property'leri atla
                if (kp.PropertyType.Namespace == "System.Collections.Generic") continue;

                var value = kp.GetValue(source);
                var hp = hedefProp.FirstOrDefault(x => x.Name == kp.Name);

                if (hp != null && hp.CanWrite)
                    hp.SetValue(hedef, ReferenceEquals(value, "") ? null : value);
            }

            return hedef;
        }

        /// <summary>
        /// Entity listesini hedef tipine dönüştürür.
        /// </summary>
        public static IEnumerable<TTarget> EntityListConvert<TTarget>(this IEnumerable<IBaseEntity> source)
        {
            if (source == null) return new List<TTarget>();
            return source.Select(x => x.EntityConvert<TTarget>()).ToList();
        }
    }
}