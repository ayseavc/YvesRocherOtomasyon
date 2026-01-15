-- phpMyAdmin SQL Dump
-- version 5.2.1deb3
-- https://www.phpmyadmin.net/
--
-- Anamakine: localhost:3306
-- Üretim Zamanı: 15 Oca 2026, 20:02:07
-- Sunucu sürümü: 8.0.44-0ubuntu0.24.04.1
-- PHP Sürümü: 8.3.6

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `26_132430038`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `musteriler`
--

CREATE TABLE `musteriler` (
  `id` int NOT NULL,
  `ad_soyad` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `telefon` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci DEFAULT NULL,
  `adres` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci DEFAULT NULL,
  `musteri_turu` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci DEFAULT 'Perakende'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;

--
-- Tablo döküm verisi `musteriler`
--

INSERT INTO `musteriler` (`id`, `ad_soyad`, `telefon`, `adres`, `musteri_turu`) VALUES
(1, 'Zeynep Kaya', '05551234567', 'Bağdat Caddesi No:12 D:4 Kadıköy, İstanbul', 'Perakende'),
(2, 'Mustafa Demir', '05329876543', 'Atatürk Bulvarı Güneş Apt. No:45 Çankaya, Ankara', 'Perakende'),
(3, 'Elif Şahin', '05441112233', 'Kıbrıs Şehitleri Cad. No:88 Alsancak, İzmir', 'Perakende'),
(4, 'Kerem Yılmaz', '04676346', 'Fatih Sultan Mehmet Mah. Lale Sok. No:5 Sarıyer, İstanbul', 'Perakende'),
(5, 'Aslı Çelik', '05056667777', 'Bahçelievler Mah. 7. Cadde No:12/B Çankaya, Ankara', 'Perakende'),
(6, 'Barış Özkan', '05339998877', 'Konyaaltı Cad. Deniz Apt. No:20 Muratpaşa, Antalya', 'Perakende'),
(7, 'Gamze Öztürk', '05542223320', 'Cumhuriyet Meydanı Papatya Sok. No:3 Bursa', 'Perakende'),
(9, 'Buse Arslan', '05423334455', 'Karşıyaka Çarşı İçi No:112 İzmir', 'Perakende'),
(10, 'Caner Yıldırım', '05381110022', 'Alemdar Mah. Yerebatan Cad. No:14 Fatih, İstanbul', 'Perakende'),
(11, 'Pınar Güneş', '05596665544', 'Gazipaşa Bulvarı Menekşe Apt. No:7 Trabzon', 'Perakende'),
(12, 'Hakan Doğan', '05418889900', 'İsmet İnönü Cad. No:55 Eskişehir', 'Perakende'),
(13, 'Seda Kılıç', '05375554433', 'Gazi Muhtar Paşa Bulvarı No:22 Şehitkamil, Gaziantep', 'Perakende'),
(14, 'Tolga Aksoy', '05063332211', 'Yahya Kaptan Mah. Salkım Söğüt Sok. No:9 İzmit', 'Perakende'),
(15, 'Derya Koç', '05457776655', 'Mevlana Cad. Selçuklu İş Merkezi No:44 Konya', 'Perakende'),
(16, 'Fatih Kurt', '05392221100', '100. Yıl Mah. Barbaros Cad. No:10 Tekirdağ', 'Perakende'),
(19, 'Gözde Polat', '05438887766', 'Tunalı Hilmi Cad. No:90/A Çankaya, Ankara', 'Perakende'),
(21, 'Sevde Yıldız', '0555324412', 'İstanbul', 'Perakende');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `satislar`
--

CREATE TABLE `satislar` (
  `id` int NOT NULL,
  `musteri_id` int DEFAULT NULL,
  `urun_id` int DEFAULT NULL,
  `adet` int DEFAULT NULL,
  `toplam_fiyat` decimal(10,2) DEFAULT NULL,
  `tarih` datetime DEFAULT NULL,
  `indirim_tutari` decimal(10,2) DEFAULT '0.00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Tablo döküm verisi `satislar`
--

INSERT INTO `satislar` (`id`, `musteri_id`, `urun_id`, `adet`, `toplam_fiyat`, `tarih`, `indirim_tutari`) VALUES
(1, 2, 2, 1, 15000.00, '2025-12-30 16:24:09', 0.00),
(2, 2, 2, 1, 15000.00, '2025-12-30 22:53:47', 0.00),
(3, 3, 3, 5, 25.00, '2025-12-30 22:57:27', 2.50),
(4, 3, 2, 1, 15000.00, '2025-12-30 23:01:27', 0.00),
(5, 2, 3, 5, 25.00, '2025-12-30 23:14:43', 0.00),
(6, 2, 2, 1, 15000.00, '2025-12-30 23:15:20', 1500.00),
(7, 2, 2, 1, 15000.00, '2025-12-30 23:18:13', 0.00),
(8, 4, 3, 2, 10.00, '2025-12-31 00:31:13', 0.00),
(9, 2, 4, 1, 80.00, '2026-01-03 23:05:35', 8.00),
(10, 3, 3, 8, 40.00, '2026-01-04 00:28:24', 0.00),
(14, 3, 5, 4, 120.00, '2026-01-07 18:35:34', 0.00),
(15, 4, 3, 5, 25.00, '2026-01-07 19:55:21', 2.50),
(16, 2, 3, 5, 25.00, '2026-01-08 00:31:10', 0.00),
(17, 3, 3, 5, 25.00, '2026-01-08 20:49:32', 0.00),
(18, 3, 3, 2, 10.00, '2026-01-08 20:53:01', 1.00),
(19, 3, 5, 5, 150.00, '2026-01-08 21:00:27', 0.00),
(20, 3, 3, 5, 25.00, '2026-01-08 21:08:23', 0.00),
(21, 3, 5, 4, 120.00, '2026-01-08 22:06:05', 12.00),
(22, 3, 5, 50, 1500.00, '2026-01-09 02:16:19', 0.00),
(23, 3, 3, 4, 20.00, '2026-01-09 04:50:56', 0.00),
(24, 3, 10, 10, 6500.00, '2026-01-09 05:49:54', 650.00),
(25, 21, 39, 1, 380.00, '2026-01-09 21:52:16', 0.00),
(26, 21, 44, 1, 620.00, '2026-01-09 23:16:49', 0.00),
(27, 22, 24, 1, 600.00, '2026-01-09 23:20:53', 0.00),
(28, 22, 18, 3, 570.00, '2026-01-09 23:31:18', 0.00),
(29, 23, 35, 5, 8750.00, '2026-01-09 23:34:32', 0.00),
(30, 23, 3, 40, 15200.00, '2026-01-09 23:38:39', 0.00),
(31, 5, 24, 2, 1200.00, '2026-01-15 21:51:15', 0.00),
(32, 5, 24, 5, 3000.00, '2026-01-15 22:26:43', 0.00);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `urunler`
--

CREATE TABLE `urunler` (
  `id` int NOT NULL,
  `urun_adi` varchar(100) DEFAULT NULL,
  `fiyat` decimal(10,2) DEFAULT NULL,
  `stok` int DEFAULT NULL,
  `alis_fiyati` decimal(10,2) DEFAULT '0.00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Tablo döküm verisi `urunler`
--

INSERT INTO `urunler` (`id`, `urun_adi`, `fiyat`, `stok`, `alis_fiyati`) VALUES
(2, 'Comme une Evidence Parfüm', 1250.00, 50, 800.00),
(6, 'Monoi de Tahiti Vücut Yağı', 650.00, 4, 350.00),
(7, 'Hydra Végétal Nemlendirici Jel Krem', 750.00, 25, 400.00),
(8, 'Pure Algue Yüz Yıkama Jeli', 550.00, 18, 300.00),
(9, 'Dökülme Karşıtı Şampuan', 420.00, 65, 220.00),
(10, 'Grand Rouge Mat Ruj - Kırmızı', 650.00, 2, 380.00),
(11, 'Arnica Onarıcı El Kremi', 280.00, 50, 140.00),
(12, 'Sel d’Azur Parfüm 100ml', 1800.00, 4, 950.00),
(13, 'Monoï Vücut ve Saç Spreyi', 400.00, 35, 200.00),
(14, 'Sebo Végétal Gözenek Sıkılaştırıcı', 590.00, 10, 320.00),
(15, 'So Elixir Purple Parfüm 50ml', 2200.00, 14, 1100.00),
(16, 'Yıpranmış Saçlar İçin Uyku Bakım Kremi', 480.00, 32, 250.00),
(17, 'Işıltı Veren Kayısı Peeling', 290.00, 40, 150.00),
(18, 'Hindistan Cevizi Banyo ve Duş Jeli', 190.00, 82, 90.00),
(19, 'Vertige Longueur Uzatan Maskara', 650.00, 22, 350.00),
(20, 'Shea Yağı Besleyici Vücut Sütü', 550.00, 60, 300.00),
(21, 'Parlaklık Veren Saç Sirkesi', 490.00, 55, 280.00),
(22, 'Güneş Koruyucu Yüz Kremi GKF 50+', 780.00, 10, 420.00),
(23, 'Detoks Etkili Micellar Şampuan', 360.00, 45, 180.00),
(24, 'BB Krem - Orta Ton', 600.00, 10, 320.00),
(26, 'Anti-Age Global Gençleştirici Bakım Kremi', 1200.00, 15, 600.00),
(27, 'Ambre Noir Erkek Parfüm 100ml', 1600.00, 8, 850.00),
(28, 'Pure Menthe Siyah Nokta Karşıtı Maske', 450.00, 30, 220.00),
(29, 'Frambuazlı Dudak Balmı', 160.00, 100, 80.00),
(30, 'Sensitive Camomille Yatıştırıcı Tonik', 380.00, 25, 190.00),
(31, 'Lifting Végétal Sarkma Karşıtı Serum', 1350.00, 12, 700.00),
(32, 'Vanilya Bourbon Vücut Losyonu', 350.00, 40, 180.00),
(33, 'Go Green Oje - Bordo', 190.00, 50, 90.00),
(34, 'Sebo Pure Végétal Matlaştırıcı Krem', 560.00, 20, 280.00),
(35, 'Hoggar Erkek Parfüm 50ml', 1750.00, 1, 900.00),
(36, 'Lavanta Özlü Rahatlatıcı Ayak Kremi', 260.00, 45, 120.00),
(37, 'Riche Crème Kırışıklık Karşıtı Göz Kremi', 1450.00, 8, 750.00),
(38, 'Flawless Skin Fondöten - Bej 200', 890.00, 16, 450.00),
(39, 'Suya Dayanıklı Göz Kalemi - Siyah', 380.00, 49, 190.00),
(40, 'Mango & Kişniş Enerji Veren Duş Jeli', 210.00, 70, 95.00),
(41, 'Onarıcı Saç Maskesi - Jojoba Özlü', 540.00, 24, 280.00),
(42, 'Elixir Botanique Canlandırıcı Serum', 1850.00, 7, 950.00),
(43, 'Couleurs Nature Oje - Şeker Pembe', 175.00, 60, 85.00),
(44, 'Hydra Végétal Nemlendirici Göz Jeli', 620.00, 19, 310.00),
(45, 'Evidence Parfümlü Vücut Sütü', 480.00, 30, 250.00);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `users`
--

CREATE TABLE `users` (
  `id` int NOT NULL,
  `k_adi` varchar(50) DEFAULT NULL,
  `sifre` varchar(50) DEFAULT NULL,
  `ad_soyad` varchar(50) DEFAULT NULL,
  `rol` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Tablo döküm verisi `users`
--

INSERT INTO `users` (`id`, `k_adi`, `sifre`, `ad_soyad`, `rol`) VALUES
(1, 'Ayşe Avcı', '123', 'Ayşe Avcı', 'Yönetici'),
(2, 'depocu', '123', 'Depo Görevlisi', 'Depo Görevlisi'),
(3, 'personel', '123', 'Satış Personeli', 'Satış Personeli');

--
-- Dökümü yapılmış tablolar için indeksler
--

--
-- Tablo için indeksler `musteriler`
--
ALTER TABLE `musteriler`
  ADD PRIMARY KEY (`id`);

--
-- Tablo için indeksler `satislar`
--
ALTER TABLE `satislar`
  ADD PRIMARY KEY (`id`);

--
-- Tablo için indeksler `urunler`
--
ALTER TABLE `urunler`
  ADD PRIMARY KEY (`id`);

--
-- Tablo için indeksler `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`);

--
-- Dökümü yapılmış tablolar için AUTO_INCREMENT değeri
--

--
-- Tablo için AUTO_INCREMENT değeri `musteriler`
--
ALTER TABLE `musteriler`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- Tablo için AUTO_INCREMENT değeri `satislar`
--
ALTER TABLE `satislar`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=33;

--
-- Tablo için AUTO_INCREMENT değeri `urunler`
--
ALTER TABLE `urunler`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=46;

--
-- Tablo için AUTO_INCREMENT değeri `users`
--
ALTER TABLE `users`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
