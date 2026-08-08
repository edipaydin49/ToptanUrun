// =============================================================================
// DOSYA   : MyDataLayoutControl.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Controls
// AMAÇ    : Tüm düzenleme formlarının ana layout kontrolü.
//           DataLayoutControl'ü özelleştirerek:
//             1. Her layout öğesinin caption rengi otomatik Maroon yapılır
//             2. Table layout modu ile 3 sütunlu yapı oluşturulur:
//                Sütun 0: Label — 200px sabit genişlik
//                Sütun 1: Değer (kontrol) — %100 esnek genişlik
//                Sütun 2: Ekstra — 99px sabit (F4 butonu gibi ek butonlar için)
//             3. Tab sırası otomatik ayarlanmaz (kendi tab sıramızı kullanırız)
//             4. Her grup varsayılan 9 satır + 1 esnek satır içerir
// ÖNEMLI   : Tüm EditForm'larda sadece bu kontrol kullanılır.
//             DataLayoutControl yerine düz LayoutControl kullanmayın —
//             nesne bağlama (databinding) MyDataLayoutControl üzerinde çalışır.
// =============================================================================

using DevExpress.XtraDataLayout;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    /// <summary>
    /// ToptanSatiş projesinin tüm düzenleme formlarında kullanılan ana layout kontrolü.
    /// Label renkleri otomatik Maroon, 3 sütunlu table layout ile tutarlı form görünümü sağlar.
    /// </summary>
    [ToolboxItem(true)]
    public class MyDataLayoutControl : DataLayoutControl
    {
        public MyDataLayoutControl()
        {
            // Tab sırası otomatik belirlenmez — designer'da belirlediğimiz
            // TabIndex sırasına göre hareket eder
            OptionsFocus.EnableAutoTabOrder = false;
        }

        protected override LayoutControlImplementor CreateILayoutControlImplementorCore()
        {
            return new MyLayoutControlImplementor(this);
        }
    }

    /// <summary>
    /// MyDataLayoutControl için özelleştirilmiş layout yöneticisi.
    /// Her layout öğesi ve grubu oluşturulurken Maroon ve tablo yapısı uygulanır.
    /// </summary>
    internal class MyLayoutControlImplementor : LayoutControlImplementor
    {
        public MyLayoutControlImplementor(ILayoutControlOwner owner) : base(owner) { }

        /// <summary>
        /// Her layout öğesi (label + kontrol çifti) oluşturulurken label rengini Maroon yapar.
        /// Bu sayede tüm formlarda tutarlı Maroon caption rengi sağlanır.
        /// </summary>
        public override BaseLayoutItem CreateLayoutItem(LayoutGroup parent)
        {
            var item = base.CreateLayoutItem(parent);

            // Label yazısını Maroon yap — proje genelinde standart
            item.AppearanceItemCaption.ForeColor = Color.Maroon;

            return item;
        }

        /// <summary>
        /// Her layout grubu oluşturulurken tablo layout modunu ve
        /// 3 sütunlu yapıyı otomatik olarak ayarlar.
        /// </summary>
        public override LayoutGroup CreateLayoutGroup(LayoutGroup parent)
        {
            var grp = base.CreateLayoutGroup(parent);

            // Tablo düzeni — satır ve sütun hizalaması
            grp.LayoutMode = LayoutMode.Table;

            // ── Sütun tanımları ─────────────────────────────────────────────

            // Sütun 0: Label alanı — sabit 200px
            // Uzun label metinleri için yeterli genişlik
            grp.OptionsTableLayoutGroup.ColumnDefinitions[0].SizeType = SizeType.Absolute;
            grp.OptionsTableLayoutGroup.ColumnDefinitions[0].Width = 200;

            // Sütun 1: Kontrol alanı — kalan alanın tamamı
            // Form genişliği ne olursa olsun kontrolü kaplayacak
            grp.OptionsTableLayoutGroup.ColumnDefinitions[1].SizeType = SizeType.Percent;
            grp.OptionsTableLayoutGroup.ColumnDefinitions[1].Width = 100;

            // Sütun 2: Ekstra alan — sabit 99px
            // F4 seçim butonu, Kaydet butonu gibi ek butonlar için
            grp.OptionsTableLayoutGroup.ColumnDefinitions.Add(
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 99 }
            );

            // ── Satır tanımları ─────────────────────────────────────────────

            // Mevcut varsayılan satırları temizle
            grp.OptionsTableLayoutGroup.RowDefinitions.Clear();

            // 9 adet sabit yükseklikli satır (her biri 24px — kontrol yüksekliği)
            for (int i = 0; i < 9; i++)
            {
                grp.OptionsTableLayoutGroup.RowDefinitions.Add(
                    new RowDefinition { SizeType = SizeType.Absolute, Height = 24 }
                );

                // Son sabit satırdan sonra esnek satır ekle
                // MemoEdit (Aciklama) gibi büyüyen alanlar bu satırda yer alır
                if (i + 1 != 9) continue;

                grp.OptionsTableLayoutGroup.RowDefinitions.Add(
                    new RowDefinition { SizeType = SizeType.Percent, Height = 100 }
                );
            }

            return grp;
        }
    }
}