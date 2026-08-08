using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum IrsaliyeTuru : byte
    {
        [Description("Satış İrsaliyesi")]
        SatisIrsaliyesi = 1,
        [Description("Satın Alma İrsaliyesi")]
        SatinAlmaIrsaliyesi = 2,
        [Description("İade İrsaliyesi")]
        IadeIrsaliyesi = 3,
        [Description("Transfer İrsaliyesi")]
        TransferIrsaliyesi = 4
    }
}