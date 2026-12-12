# YMH219-Translator

Nesne Tabanli Programlama (YMH 219) dersi kapsaminda gelistirilen, HttpClient, async/await ve System.Text.Json ile asenkron ceviri yapan Windows Forms uygulamasidir.

## Kullanilan Teknoloji / NuGet Paketleri
* C# ve .NET Windows Forms (System.Net.Http, System.Text.Json, async/await)
* Ceviri Servisi: MyMemory Translation API (anahtarsiz ucretsiz kullanim)
* Harici NuGet paketi kullanilmamistir

## Kurulum ve Calistirma Adimlari
1. Depoyu klonlayin: git clone https://github.com/elifbaburhan/YMH219-Translator.git
2. Cozum veya proje dosyasini Visual Studio ile acin.
3. Internet baglantisi acikken uygulamayi derleyip (Ctrl + Shift + B) calistirin (F5).

## Uygulamanin Temel Ozellikleri
* Kaynak ve hedef dil secimi ile asenkron (async/await) ceviri
* Ceviri isleminin CeviriServisi sinifinda kapsullenmesi ve JSON yanitinin System.Text.Json ile cozumlenmesi
* Cevrimdisi / servis / bos girdi hatalarinda uygulama cokmeden bilgilendirici mesaj gosterimi
* Ceviri gecmisi listeleme ve .txt olarak kaydetme

## Ekran Goruntuleri
![Ceviri Ekrani](TranslatorApp/TranslatorApp/screenshots/translator1.png)
![Hata Mesaji Ekrani](TranslatorApp/TranslatorApp/screenshots/translator2.png)

## Bilinen Sinirlamalar / Gelistirme Notlari
* Ucretsiz API kullanim kotalarina ve anlik ag durumuna bagli gecikmeler yasanabilir.

## Ogrenci Bilgileri
* **Ad - Soyad:** Elif Baburhan
* **Ogrenci Numarasi:** 250541022
