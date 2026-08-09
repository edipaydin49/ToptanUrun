# Spor Toto Asistanı

Sportotoextra, Hedef15sportoto, Sportoto77, 1X2extra gibi uygulamalara benzer; oran
karşılaştırma ve **garantili sistem kolon hesaplama** aracı. ASP.NET Core (.NET 8, C#) ile
yazılmıştır - hem web sitesi hem de C# projesidir.

## Neler yapar

1. **Kupon kurulumu** - istediğiniz sayıda maç için ev sahibi/deplasman takımlarını elle
   yazabilir ya da yerleşik takım kataloğundan (Süper Lig + büyük Avrupa kulüpleri) seçebilirsiniz.
2. **Çoklu bahis sitesi oran karşılaştırması** - Nesine (sarı), Bilyoner (yeşil), Misli
   (mavi), İddaa (kırmızı) için hazır renkli kutucuklar; istediğiniz kadar özel site
   ekleyip kendi renginizi seçebilirsiniz.
3. **Konsensus olasılık ve öneri motoru** - girdiğiniz oranlardan (vig/komisyon payı
   temizlenerek) "piyasa olasılığını" hesaplar, en güvenilir maçları banko, kapışmalı
   maçları çift/üçlü olarak önerir. **Bu bir tahmin değildir**, sadece girilen oranların
   o maç için ne düşündüğünü özetler; her zaman elle değiştirilebilir.
4. **Tam Sistem / 14-13-12 Garanti kolon üretimi** - seçimlerinize göre N/N (tam), N-1,
   N-2, N-3 garanti sistemlerini üretir (15 maçlık kuponda tam olarak istediğiniz gibi
   "15 / 14 Garanti / 13 Garanti / 12 Garanti").

## "Garanti" ne anlama gelir - lütfen okuyun

Bu araç kazanma **olasılığınızı sihirli bir şekilde artırmaz**. "14 Garanti" gibi
sistemler, iyi bilinen bir kombinatorik tekniktir (kapsama kodu / *covering code*):

- Bankocular (tek işaretli maçlar) tüm kolonlarda sabittir. Bir banko yanlış çıkarsa
  **hiçbir sistem bunu telafi edemez** - bu bir yazılım kısıtı değil, matematiksel bir
  gerçektir.
- Çift/üçlü işaretlediğiniz (belirsiz bıraktığınız) maçlar için sistem, gerçek sonuçlar
  işaretlediğiniz seçenekler içinde kaldığı sürece (yani hiçbir maçta - banko dahil -
  tamamen dışında kalınmadığı sürece), üretilen kolonlardan **en az birinin** en az
  (N - kayıp payı) doğru tutturacağını garanti eder.
- Bu, resmi olarak satılan "sistem cetvelleri" ile aynı matematiksel aileden gelir, ancak
  buradaki kolonlar minimum olmayabilir: `SystemGenerator` açgözlü (greedy) bir kapsama
  algoritması kullanır ve **her üretimden sonra bağımsız olarak (boyuta göre brute-force
  veya analitik yöntemle) doğrular** - `SystemGeneratorTests.cs` bu doğrulamayı ayrıca
  üretim kodundan tamamen bağımsız yazılmış ikinci bir brute-force ile çapraz kontrol
  eder. Amaç: yanlış bir "garanti" iddiasıyla gerçek para kaybettirmemek.

Öneri motoru da benzer şekilde dürüsttür: sadece girdiğiniz oranların ima ettiği
olasılığı gösterir, sonucu tahmin etmez.

## Neden canlı veri çekmiyor (sportoto.gov.tr / Nesine / Bilyoner)

Bu proje geliştirilirken sportoto.gov.tr ve bahis sitelerine giden ağ erişimi
engellendi, dolayısıyla canlı bir kazıma (scraping) entegrasyonu ne yazılabildi ne de
doğrulanabildi. Bunun yerine:

- Takım adları **elle girilebilir** (istediğiniz herhangi bir adı yazabilirsiniz, örn.
  sportoto.gov.tr/spor-toto-listeler sayfasındaki güncel listeden kopyalayarak) veya
  `src/SporTotoAsistan.Api/Data/teams.json` içindeki başlangıç kataloğundan seçilebilir.
- Oranlar her bahis sitesi için **elle girilir**.
- `SporTotoAsistan.Core` katmanı web/ASP.NET Core'dan tamamen bağımsızdır; ileride bir
  API/kazıma entegrasyonu eklemek isterseniz sadece `CatalogService` ve odds girişini
  dolduran katmanı değiştirmeniz yeterli olur, hesaplama mantığına dokunmanız gerekmez.

## Kurulum ve çalıştırma

Gereksinim: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
cd SporTotoAsistan
dotnet run --project src/SporTotoAsistan.Api   # http://localhost:5000 (veya konsolda yazan port)
```

Belirli bir portta çalıştırmak için:

```bash
ASPNETCORE_URLS="http://localhost:3000" dotnet run --project src/SporTotoAsistan.Api
```

## Testler

Kombinatorik motoru gerçek para ile bahis kararını etkilediği için özellikle titizlikle
test edilmiştir: her "garanti" sistemi, üretimden bağımsız ikinci bir brute-force
kontrolüyle her olası sonuç kombinasyonu için doğrulanır.

```bash
dotnet test
```

## Proje yapısı

```
SporTotoAsistan.sln
src/
  SporTotoAsistan.Core/            Web katmanindan bagimsiz saf hesaplama mantigi
    OddsMath.cs                     Oran -> zimni olasilik, coklu site konsensusu
    ConfidenceEngine.cs             Banko/cift/uclu oneri siralamasi (piyasa bazli, tahmin degil)
    SystemGenerator.cs              Tam Sistem + Garantili Sistem kolon uretimi ve dogrulama
  SporTotoAsistan.Api/              ASP.NET Core Minimal API + statik dosya sunumu
    Program.cs                       /api/teams, /api/bookmakers, /api/suggest, /api/system/*
    Services/CatalogService.cs       Takim/bahis sitesi verisi okuma
    Data/teams.json                  Baslangic takim katalogu (serbestce duzenlenebilir)
    Data/bookmakers.json             Bahis sitesi on ayarlari (id, isim, renk)
    wwwroot/                         Vanilla HTML/CSS/JS arayuz (derleme adimi gerektirmez)
  SporTotoAsistan.Core.Tests/       xUnit birim testleri (kritik: SystemGeneratorTests.cs)
```

## Sorumlu oyun

Bu araç bir karar destek/organizasyon aracıdır, kazanma garantisi vermez. Spor
bahisleri/toto oyunları risk içerir. Lütfen yalnızca kaybetmeyi göze alabileceğiniz
miktarla oynayın ve 18 yaşından küçükseniz oynamayın.
