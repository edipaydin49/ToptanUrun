using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Runtime.InteropServices;
using System.Security;
using ToptanSatisTakip.Dal.Base;
using ToptanSatisTakip.Dal.Interfaces;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Bll.Functions
{
    public static class GeneralFunctions
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["ToptanSatisContext"].ConnectionString;
        }

        public static List<string> DegisenAlanlariGetir<T>(this T oldEntity, T currentEntity)
        {
            var alanlar = new List<string>();

            foreach (var prop in currentEntity.GetType().GetProperties())
            {
                if (prop.PropertyType.Namespace == "System.Collections.Generic") continue;

                var oldValue = prop.GetValue(oldEntity) ?? string.Empty;
                var currentValue = prop.GetValue(currentEntity) ?? string.Empty;

                if (prop.PropertyType == typeof(byte[]))
                {
                    var oldBytes = string.IsNullOrEmpty(oldValue.ToString())
                        ? new byte[] { 0 } : (byte[])oldValue;
                    var curBytes = string.IsNullOrEmpty(currentValue.ToString())
                        ? new byte[] { 0 } : (byte[])currentValue;

                    if (oldBytes.Length != curBytes.Length)
                        alanlar.Add(prop.Name);
                }
                else if (prop.PropertyType == typeof(SecureString))
                {
                    var oldStr = ((SecureString)oldValue).ConvertToUnSecureString();
                    var curStr = ((SecureString)currentValue).ConvertToUnSecureString();
                    if (!oldStr.Equals(curStr))
                        alanlar.Add(prop.Name);
                }
                else if (!currentValue.Equals(oldValue))
                {
                    alanlar.Add(prop.Name);
                }
            }
            return alanlar;
        }

        private static TContext CreateContext<TContext>() where TContext : DbContext
        {
            return (TContext)Activator.CreateInstance(typeof(TContext), GetConnectionString());
        }

        public static void CreateOfUnitOfWork<T, TContext>(ref IUnitOfWork<T> unitOfWork)
            where T : class, IBaseEntity
            where TContext : DbContext
        {
            if (unitOfWork != null) unitOfWork.Dispose();
            unitOfWork = new UnitOfWork<T>(CreateContext<TContext>());
        }

        public static SecureString ConvertToSecureString(this string value)
        {
            var secureString = new SecureString();
            if (!string.IsNullOrEmpty(value))
            {
                foreach (var c in value.ToCharArray())
                    secureString.AppendChar(c);
            }
            secureString.MakeReadOnly();
            return secureString;
        }

        public static string ConvertToUnSecureString(this SecureString value)
        {
            var result = Marshal.SecureStringToBSTR(value);
            return Marshal.PtrToStringAuto(result);
        }
    }
}