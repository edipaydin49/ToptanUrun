using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Masraf Merkezi harcama girişinin türü — her tür kendi gider hesabına
    /// bağlanır (bkz. MuhasebeOtomasyonBll.MasrafGirisi). Maaş seçilince
    /// MasrafHareketiEditForm ayrıca Plasiyer seçimi ister (bkz. o formun
    /// PlasiyerGerekliMi()).
    /// </summary>
    public enum MasrafTuru : byte
    {
        [Description("Maaş")]
        Maas = 1,
        [Description("Elektrik")]
        Elektrik = 2,
        [Description("Su")]
        Su = 3,
        [Description("Kira")]
        Kira = 4,
        [Description("Tadilat Tamirat")]
        TadilatTamirat = 5,
        [Description("Diğer")]
        Diger = 6
    }
}
