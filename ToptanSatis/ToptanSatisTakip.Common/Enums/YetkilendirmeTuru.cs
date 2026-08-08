using System.ComponentModel;
namespace ToptanSatisTakip.Common.Enums
{
    public enum YetkilendirmeTuru : byte
    {
        [Description("Sql Server Yetkilendirmesi")]
        SqlServer = 1,
        [Description("Windows Yetkilendirmesi")]
        Windows = 2
    }
}