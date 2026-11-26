# YMH219 - Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulamasıdır.
Notlar `List<Not>` içinde tutulur ve **System.Text.Json** ile JSON dosyasına serileştirilir.
Uygulama kapatılıp açıldığında notlar otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler

- C# / .NET 10 (net10.0-windows), Windows Forms
- `System.IO`: `File`, `StreamReader`, `StreamWriter`, `Directory`, `Path`
- `System.Text.Json`: `JsonSerializer.Serialize` / `Deserialize`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/yusufdursn0/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın.

Komut satırından: `dotnet run --project NotepadApp`

Notlar varsayılan olarak şu dosyada saklanır:

```
%AppData%\YMH219-NotepadApp\notlar.json
```

## Temel Özellikler

- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme** (silmeden önce onay sorulur).
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur ve gösterilir.
- Her ekleme/düzenleme/silmeden sonra notlar **otomatik olarak JSON dosyasına kaydedilir**.
- Uygulama açıldığında notlar **otomatik geri yüklenir**.
- Seçili notu **.txt olarak dışa aktarma** (başlık, kategori, tarihler ve içerik).
- **Dosya** menüsünden farklı bir JSON dosyasına kaydetme veya başka bir not dosyası açma.
- **Arama:** başlık, içerik veya kategoride anlık arama.
- **Kategori** desteği ve kategoriye göre filtreleme.
- Kaydedilmemiş değişiklik varken başka nota geçerken veya uygulamayı kapatırken uyarı verilir.
- Klavye kısayolları: `Ctrl+N` yeni not, `Ctrl+S` kaydet, `Ctrl+E` dışa aktar, `Ctrl+O` dosya aç.

### Hata yönetimi

| Durum | Davranış |
|-------|----------|
| Not dosyası yok (ilk çalıştırma) | Boş listeyle açılır, ilk kayıtta dosya oluşturulur |
| JSON dosyası bozuk | Kullanıcıya bildirilir, bozuk dosya `.bak` olarak yedeklenir, boş listeyle devam edilir |
| Açılan dosya geçerli not dosyası değil | Hata mesajı verilir, mevcut notlar korunur |
| Yazma izni yok / disk hatası | Hata mesajı gösterilir, uygulama kapanmaz |
| Başlık boş | Kaydetmeye izin verilmez, uyarı gösterilir |

Kaydetme sırasında önce geçici bir dosyaya yazılıp sonra asıl dosya değiştirilir; böylece yazma yarıda kalırsa eski notlar bozulmaz.

### Örnek JSON

```json
[
  {
    "Id": "75f32022-b80f-48f8-8f84-69d44ecf19c8",
    "Baslik": "Kitap okuma listesi",
    "Icerik": "1. Suç ve Ceza\n2. Simyacı\n3. Küçük Prens",
    "Kategori": "Kişisel",
    "OlusturmaTarihi": "2026-11-27T00:41:14.97+03:00",
    "DuzenlemeTarihi": "2026-11-27T00:41:14.98+03:00"
  }
]
```

## Sınıf Yapısı

| Sınıf | Görevi |
|-------|--------|
| `Not` | Tek bir not: Id, başlık, içerik, kategori, oluşturma/düzenleme tarihi |
| `NotYoneticisi` | `List<Not>` yönetimi: ekle, sil, ara, kategoriler, JSON kaydet/yükle, .txt dışa aktar, bozuk dosya yedekleme |
| `MainForm` | Arayüz, menü ve buton olayları, kaydedilmemiş değişiklik kontrolü |

## Ekran Görüntüleri

**Not listesi ve düzenleme ekranı**

![Notlar](screenshots/notlar.png)

**Arama ("okul")**

![Arama](screenshots/arama.png)

**Bozuk JSON dosyası ile açıldığında**

![Bozuk dosya](screenshots/bozuk-dosya.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- İçerik düz metin olarak saklanır; kalın/italik gibi biçimlendirme kaydedilmez.
- Aynı anda iki pencerede açılırsa son kaydeden pencerenin verisi geçerli olur.
- Notlar şifrelenmeden saklanır.

## Öğrenci

- **Ad Soyad:** Yusuf Dursun
- **Öğrenci No:** 230541104
