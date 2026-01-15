 Yves Rocher Stok ve Satış Takip Otomasyonu

Yönetim Bilişim Sistemleri 2. Sınıf Nesne Yönelimli Programlama dersi final projesi olarak geliştirilmiş, N-Katmanlı Mimari (N-Tier Architecture) yapısına uygun, kurumsal bir stok ve satış yönetim sistemidir.

 Proje Tanıtım Videosu

Projenin çalışır halini, mimarisini ve tüm özelliklerini izlemek için aşağıdaki videoya tıklayabilirsiniz:
https://youtu.be/t6fQXkp_xLs

 Proje Hakkında

Bu proje, bir Yves Rocher mağazasının temel ihtiyaçları olan stok takibi, satış işlemleri ve finansal raporlama süreçlerini dijitalleştirmek amacıyla geliştirilmiştir. Proje, sadece kod yazmak değil, sürdürülebilir bir yazılım mimarisi kurmak üzerine odaklanmıştır.

 Mimari Yapı (N-Tier Architecture)

Proje, kod karmaşasını önlemek, güvenliği sağlamak ve bakımı kolaylaştırmak için 4 temel katmana ayrılmıştır:

Entity (Varlık) Katmanı: Veritabanı tablolarının (Ürün, Müşteri, Satış) C# tarafındaki nesne karşılıklarıdır.

DAL (Veri Erişim) Katmanı: Veritabanı ile iletişim kuran, SQL sorgularını (CRUD) barındıran katmandır.

BLL (İş Mantığı) Katmanı: Veritabanına gitmeden önceki kuralların (Örn: Stok eksiye düşemez, Müşteri adı boş olamaz) denetlendiği katmandır.

UI (Sunum) Katmanı: Kullanıcının etkileşime girdiği, Yves Rocher kurumsal kimliğine uygun tasarlanmış Windows Forms ekranlarıdır.

 Özellikler

 1. Güvenlik ve Rol Yönetimi

Rol Bazlı Giriş: Yönetici, Satış Personeli ve Depo Sorumlusu için ayrı yetkilendirmeler mevcuttur.

Depo Sorumlusu: Sadece ürün ekleyebilir/düzenleyebilir, satış ve rapor ekranlarını göremez.

Satış Personeli: Sadece satış yapabilir, stok yönetimine karışamaz.

Yönetici: Tüm raporlara, ayarlara ve modüllere tam erişim sağlar.

2. Gelişmiş Stok Yönetimi

Kritik Stok Uyarısı: Stoğu 10 adedin altına düşen ürünler listede otomatik olarak Kırmızı yanar ve Dashboard'da özel bir uyarı kartı ile bildirilir.

Dinamik Arama: Binlerce ürün arasından anlık filtreleme yapılabilir.

Görsel Seçim: Tıklanan ürünün detayları otomatik olarak düzenleme alanlarına doldurulur.

 3. Satış Simülasyonu

Transaction Mantığı: Satış yapıldığı an, satılan adet otomatik olarak stoktan düşülür ve kasa cirosuna eklenir.

Anlık Hesaplama: Ürün ve adet seçildiğinde toplam tutar otomatik hesaplanır ve ekrana yansıtılır.

 4. Akıllı Raporlama ve Analiz

Grafik Desteği: En çok satan ürünler 3D Pasta Grafiği ile görselleştirilir.

Tarih Filtreleme: İstenilen iki tarih arasındaki kâr-zarar durumu dinamik olarak sorgulanabilir.

Excel'e Aktar: Tüm raporlar (Kritik Stok, Ciro, Müşteri Raporu vb.) tek tıkla Excel dosyası (.xlsx) olarak dışarı aktarılabilir.

Dashboard: Ana sayfada Günlük Ciro, Toplam Ürün ve Kritik Stok sayıları anlık kartlar (Widget) halinde gösterilir.

Ekran Görüntüleri

Giriş Ekranı

Dashboard (Ana Sayfa)





Ürün Yönetimi

Satış Ekranı





Raporlama ve Grafikler

Excel Çıktısı




 Kurulum

Projeyi kendi bilgisayarınızda çalıştırmak için:

Bu repoyu klonlayın veya ZIP olarak indirin.

database.sql dosyasını MySQL (phpMyAdmin veya Workbench) üzerinden import edin.

DAL klasörü içindeki Baglanti.cs dosyasını açın ve Connection String'i kendi veritabanı bilgilerinizle güncelleyin.

Visual Studio üzerinden projeyi başlatın.

Giriş Bilgileri (Demo):

Yönetici: Ayşe Avcı / 123

Depo: depocu / 123

Satış: personel / 123


Geliştirici

Ayşe Avcı
Yönetim Bilişim Sistemleri Öğrencisi