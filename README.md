# 🔍 Basit TCP Port Tarayıcı (C#)

Bu proje, C# kullanılarak geliştirilmiş basit bir **TCP port tarayıcıdır**.  
Belirlediğim yaygın portları (FTP, SSH, HTTP, HTTPS, MySQL vb.) bir hedef IP adresi üzerinde tarar ve her bir portun **Açık (OPEN)**, **Kapalı (CLOSED)** veya **Hata (ERROR)** durumunu gösterir.

Bu uygulamayı;  
- ağ temellerini anlamak,  
- TCP bağlantılarının nasıl çalıştığını görmek  
- ve C# ile network programlamasını öğrenmek  
için geliştirdim.

---

## 🚀 Özellikler
- Yaygın portları otomatik olarak tarar  
- TCP bağlantısı kullanarak port durumunu test eder  
- Renkli çıktı (Açık = Yeşil, Kapalı = Kırmızı, Hata = Sarı)  
- Düzenli tablo görünümü  
- System.Net ve TcpClient ile basit ve anlaşılır yapı  

---

## 🖥 Örnek Çıktı

=== Simple Port Scanner ===

Scanning ports on: 127.0.0.1

PORT STATUS SERVICE

21 CLOSED FTP
22 CLOSED SSH
80 OPEN HTTP
443 CLOSED HTTPS
8080 CLOSED HTTP-Alt
---

---

## 📌 Notlar
- Bu uygulama **TCP portları** tarar.  
- UDP taraması yapılmaz (tasarım gereği).  
- Lütfen sadece **izin sahibi olduğunuz** ağlarda tarama yapın.

---

## 🔧 Geliştirme Planı 
Gelecekte eklemeyi düşündüğüm özellikler:
- Async/await ile çok daha hızlı tarama  
- Paralel port taraması (Task.WhenAll)  
- Kullanıcının istediği port aralığını girebilmesi  
- Daha detaylı servis tespiti  
- UDP port desteği  

---

## 👤 Geliştirici
**Fatmagül ÇELİK**  
Bilgisayar mühendisliği öğrencisi — C#, ağ temelleri ve siber güvenlik üzerine çalışıyorum.

