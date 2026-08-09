# Spor Toto Asistanı

Sportotoextra, Hedef15sportoto, Sportoto77, 1X2extra gibi uygulamalara benzer; oran
karşılaştırma ve **garantili sistem kolon hesaplama** aracı. Web tabanlıdır, Node.js +
Express ile yazılmıştır ve `npm start` ile tek komutla ayağa kalkar.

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
  buradaki kolonlar minimum olmayabilir: kod, açgözlü (greedy) bir kapsama algoritması
  kullanır ve **her üretimden sonra bağımsız olarak (çoğunlukla brute-force ile)
  doğrular** - `test/systemGenerator.test.js` bu doğrulamayı ayrıca bağımsız bir
  brute-force ile çapraz kontrol eder. Amaç: yanlış bir "garanti" iddiasıyla gerçek para
  kaybettirmemek.

Öneri motoru da benzer şekilde dürüsttür: sadece girdiğiniz oranların ima ettiği
olasılığı gösterir, sonucu tahmin etmez.

## Neden canlı veri çekmiyor (sportoto.gov.tr / Nesine / Bilyoner)

Bu proje bu ortamda geliştirilirken sportoto.gov.tr ve bahis sitelerine giden ağ erişimi
engellendi, dolayısıyla canlı bir kazıma (scraping) entegrasyonu ne yazılabildi ne de
doğrulanabildi. Bunun yerine:

- Takım adları **elle girilebilir** (istediğiniz herhangi bir adı yazabilirsiniz, örn.
  sportoto.gov.tr/spor-toto-listeler sayfasındaki güncel listeden kopyalayarak) veya
  `src/data/teams.json` içindeki başlangıç kataloğundan seçilebilir.
- Oranlar her bahis sitesi için **elle girilir**.
- Kod, `src/lib` altında net arayüzlerle ayrılmıştır; ileride bir API/kazıma entegrasyonu
  eklemek isterseniz sadece `/api/teams` ve odds girişini dolduran katmanı değiştirmeniz
  yeterli olur, hesaplama mantığına dokunmanız gerekmez.

## Kurulum ve çalıştırma

```bash
cd SporTotoAsistan
npm install
npm start        # http://localhost:3000
```

Geliştirme sırasında dosya değişince otomatik yeniden başlatma için:

```bash
npm run dev
```

## Testler

Kombinatorik motoru gerçek para ile bahis kararını etkilediği için özellikle titizlikle
test edilmiştir: her "garanti" sistemi, üretimden bağımsız ikinci bir brute-force
kontrolüyle her olası sonuç kombinasyonu için doğrulanır.

```bash
npm test
```

## Proje yapısı

```
server.js                  Express giriş noktası
src/lib/oddsMath.js         Oran -> zımni olasılık, çoklu site konsensusu
src/lib/confidenceEngine.js Banko/çift/üçlü öneri sıralaması (piyasa bazlı, tahmin değil)
src/lib/systemGenerator.js  Tam Sistem + Garantili Sistem kolon üretimi ve doğrulama
src/lib/teamCatalog.js      Takım/bahis sitesi verisi okuma
src/data/teams.json         Başlangıç takım kataloğu (serbestçe düzenlenebilir)
src/data/bookmakers.json    Bahis sitesi ön ayarları (id, isim, renk)
src/routes/api.js           REST API (/api/teams, /api/suggest, /api/system/generate, ...)
public/                     Vanilla HTML/CSS/JS arayüz (derleme adımı gerektirmez)
test/                       node:test birim testleri (kritik: systemGenerator.test.js)
```

## Sorumlu oyun

Bu araç bir karar destek/organizasyon aracıdır, kazanma garantisi vermez. Spor
bahisleri/toto oyunları risk içerir. Lütfen yalnızca kaybetmeyi göze alabileceğiniz
miktarla oynayın ve 18 yaşından küçükseniz oynamayın.
