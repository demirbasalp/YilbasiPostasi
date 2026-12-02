# Yılbaşı Postası

Arkadaşlar ve aile için, eski yılbaşı kartlarından esinlenen mobil uyumlu bir hediye çekilişi uygulaması. Her katılımcı kişisel davet bağlantısından istek listesini hazırlar ve çekilişten sonra kime hediye alacağını öğrenir.

## Çekiliş nasıl işler?

1. **Çekilişi oluştur.** Bir ad ver. İstersen hediyeleşme tarihini ve kişi başına maksimum hediye tutarını belirle. Bütçe için TRY, EUR ve USD desteklenir.
2. **Katılımcıları ekle.** Birbirini çekmemesi gereken iki kişiyi çift olarak işaretle. Her katılımcıya adının yanındaki **Daveti paylaş** düğmesiyle kendi bağlantısını gönder.
3. **İstek listelerini hazırla.** Katılımcılar her satıra bir hediye fikri veya ürün bağlantısı yazabilir. Listeler çekilişten sonra da güncellenebilir.
4. **Çekilişi yap.** Herkes bir kişiye hediye alır ve bir kişiden hediye alır. Kimse kendisini veya işaretlenen eşini çekemez. Geçerli eşleşme bulunamazsa organizatör listeyi düzenleyip tekrar deneyebilir. Başarılı çekilişte eşleşmeler kesinleşir.
5. **Zarfı aç.** Katılımcı aynı davet bağlantısında **Kim çıktı?** düğmesine dokunarak hediye alacağı kişiyi ve o kişinin güncel istek listesini görür.

## Yerelde çalıştırma

Bilgisayarında **.NET 10 SDK** kurulu olmalı. Proje klasöründe çalıştır:

```sh
dotnet run --project ChristmasLottery.csproj
```

Tarayıcıda [localhost:5274](http://localhost:5274) adresini aç. Visual Studio kullanıyorsan `ChristmasLottery.slnx` çözümünü açıp `ChristmasLottery` profilini başlatabilirsin. SQLite veritabanı ilk açılışta otomatik oluşturulur.

## Ubuntu’da yayınlama

Hazır `ChristmasLottery-Ubuntu.tar.gz` yayın paketini kullanıyorsan sunucuda Docker ve Docker Compose gerekir. Paketin bulunduğu dizinde çalıştır:

```sh
mkdir -p christmas-lottery
tar -xzf ChristmasLottery-Ubuntu.tar.gz -C christmas-lottery
cd christmas-lottery
docker compose up -d --build
curl -I http://127.0.0.1:5274/
```

Paketin varsayılan portu `5274`. Başka bir port kullanmak için paketi açtığın dizindeki `.env` dosyasına örneğin `LOTTERY_PORT=5275` ekleyip Compose’u başlat. Mobil tarayıcılarda cihazın paylaşım menüsünü kullanabilmek için uygulamayı güvenilir bir HTTPS adresinden aç.

## Veriler ve bağlantılar

Uygulama ASP.NET Core Razor Pages ve Entity Framework Core kullanır. Çekilişler, katılımcılar, eşleşmeler ve istek listeleri `App_Data/post.db` içinde saklanır. Docker paketinde `draws` adlı volume, `/app/App_Data` dizinini kalıcı tutar.

Üyelik gerekmez. **Yönetim bağlantısına sahip olan kişi çekilişi yönetebilir.** Her davet bağlantısı da ilgili katılımcının sayfasını açar. Gerçek yönetim ve davet bağlantılarını, veritabanını ve `App_Data/keys` içeriğini herkese açık depoya eklemeyin.
