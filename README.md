\# ARK BANK - Çok Katmanlı Güvenli Bankacılık Platformu



Manisa Celal Bayar Üniversitesi Salihli MYO - Bilgisayar Programcılığı  

\*\*Ders:\*\* BLG2109 Görsel Programlama II (GP07)  

\*\*Geliştirici:\*\* Eyüp Can Arkan  



\---



\##  Proje Hakkında

ARK BANK; C# Windows Forms ve MS SQL Server kullanılarak N-Tier (Çok Katmanlı) mimari prensipleriyle geliştirilmiş, rol tabanlı yetkilendirme (RBAC), kriptografik güvenlik standartları ve akıllı tehdit algılama mekanizmalarına sahip kurumsal bir masaüstü bankacılık uygulamasıdır.



\##  Öne Çıkan Güvenlik ve FinTech İnovasyonları

\- \*\*PBKDF2-HMAC-SHA256:\*\* 100.000 iterasyon ve kullanıcı başına 16 bayt benzersiz kriptografik Salt ile şifrelenen parola altyapısı.

\- \*\*Panik Parolası (Duress Code):\*\* Zorlama ve tehdit altında açılan oturumlarda sahte 250 TL bakiye gösterimi, gerçek işlemlerin gizlenmesi ve arka planda `CRITICAL\_DURESS\_ALARM` kaydı.

\- \*\*Akıllı Risk Motoru ve Dinamik 2FA (OTP):\*\* 5.000 TL ve üzeri transferlerde otomatik tetiklenen 6 haneli güvenlik onay ekranı.

\- \*\*Zaman Kilitli Kasa (Vault):\*\* Belirlenen süre dolana kadar çekilemeyen bloke mevduat güvencesi.

\- \*\*IMessageFilter Oturum Yönetimi:\*\* Fare ve klavye hareketlerini dinleyen, 10 dakika eylemsizlikte otomatik kapanan ve son 1 dakika kala uyaran canlı sayaç sistemi.



\##  Mimari Yapı

\- \*\*UI (Presentation Layer):\*\* Windows Forms, modern kurumsal koyu tema (`UiTheme`), dinamik placeholder (hint) desteği.

\- \*\*BLL (Business Logic Layer):\*\* İş kuralları, transfer validasyonları, parola politikaları ve risk motoru.

\- \*\*DAL (Data Access Layer):\*\* Parametreli SQL komutları, SQL Transaction ve veri tabanı bağlantı fabrikası.

\- \*\*Entities:\*\* Tablo nesne modelleri (`User`, `Role`, `AccountTransaction`, `AuditLog` vb.).

\- \*\*Helpers:\*\* Global oturum (`Session`), `PasswordHasher`, aktivite dinleyicisi.



\##  Test Hesapları

\- \*\*Admin:\*\* `admin@banka.com` | Parola: `Admin2026!`

\- \*\*User (Normal):\*\* `user@banka.com` | Parola: `User2026!`

\- \*\*User (Panik / Duress):\*\* `user@banka.com` | Parola: `Panic2026!`

#  ARK BANK — Kurumsal & Özel Bankacılık Portalı (v4.0)

**ARK BANK**, C# Windows Forms, MS SQL Server ve saf GDI+ 3D grafik motoru kullanılarak **N-Tier (Çok Katmanlı)** mimariyle geliştirilmiş, ileri düzey kriptografik güvenlik ve FinTech modüllerine sahip bir kurumsal bankacılık masaüstü uygulamasıdır.

---

##  Sistem Mimarisi (N-Tier)

Proje, sürdürülebilirlik ve ölçeklenebilirlik için 5 katmanlı bir yapıda tasarlanmıştır:

* **`MyProject007` (UI):** Özel GDI+ 3D kontrolleri, koyu kurumsal tema (`UiTheme`), kayar bildirimler ve gömülü REST API sunucusu.
* **`MyProject007.BLL` (Business Logic Layer):** Kimlik doğrulama, transfer kuralları ve dinamik Fraud/Risk puanlama motoru (`FraudDetectionEngine`).
* **`MyProject007.DAL` (Data Access Layer):** MS SQL Server veritabanı erişimi, parametreli sorgular ve atomik SQL Transaction yönetimi.
* **`MyProject007.Entities`:** Kullanıcı, hesap, işlem ve denetim varlık modelleri.
* **`MyProject007.Helpers`:** PBKDF2-HMAC-SHA256 parola özetleme, RFC 6238 TOTP (Google Authenticator), oturum yönetimi (`Session`) ve PDF/CSV raporlama servisi.

---

##  Öne Çıkan Özellikler

###  Saf C# GDI+ 3D Görsel Motoru (Harici Kütüphanesiz)
* **Etkileşimli 3D Dünya Küresi (`Ark3DGlobeControl`):** Giriş ekranında fare ile tutulup her yöne döndürülebilen, ataletli (momentumlu) 60 FPS global finans ağı küresi.
* **3D Çevrilebilir Banka Kartı (`ArkBank3DCardControl`):** Fare hareketine göre 3D eğilen, tıklandığında arka yüzüne dönen, dinamik ışık yansımalı ve kasa durumunu gösteren kurumsal kart.
* **3D Mekanik Kasa Kapısı (`Ark3DVaultControl`):** Çelik sürgülü, dönen 5 kollu çark animasyonlu ve LED durum göstergeli kasa arayüzü.
* **3D Derinlikli Paneller (`Ark3DPanel`) & Kayar Bildirimler (`ArkToastNotification`):** Fareyi takip eden spot ışıklı kartlar ve ekranın sağ altından kayarak çıkan modern bildirimler.

###  Siber Güvenlik & Kriptografi
* **PBKDF2-HMAC-SHA256 Parola Güvenliği:** Tuzlanmış (salted) ve yüksek iterasyonlu parola özetleme.
* **Acil Durum / Panik Parolası (Duress Code):** Tehdit altında oturum açıldığında sahte bakiye gösteren, transferleri kilitleyen ve arka planda sessiz alarm üreten koruma mekanizması.
* **Dinamik Fraud & Anomali Motoru (`FraudDetectionEngine`):** Tutar, bakiye boşaltma oranı (%85+), gece yarısı işlem anomalisi ve işlem sıklığını (velocity) analiz ederek 0–100 arası canlı Risk Skoru üretir; kritik işlemlerde transferi otomatik durdurur.
* **Gerçek Google Authenticator (RFC 6238 TOTP):** `TotpAuthenticator` ile telefonunuzdaki Authenticator uygulamalarıyla saniyesi saniyesine uyumlu 6 haneli 2FA doğrulama.
* **Oturum Zaman Aşımı Sayacı:** 10 dakikalık eylemsizlik kontrolü ve son 1 dakika uyarısı.

###  FinTech & Varlık Yönetimi (`WealthAndVaultForm`)
* **3D Zaman Kilitli Kasa:** Vadesiz hesaptan kasaya bakiye kilitleme ve kilit açıldıktan sonra geri çekme.
* **Sanal & Hayalet Kart Fabrikası:** Özel limitli sanal kart veya tek kullanımlık "Hayalet Kart" üretme, dondurma ve imha etme.
* **Canlı Döviz & Altın Portföyü:** USD, EUR ve Gram Altın alım-satımı ile anlık portföy değeri takibi.
* **Kurumsal PDF Dekont & Excel (CSV) Aktarım:** Her transfer sonrası SHA-256 doğrulama imzalı yazdırılabilir/PDF dekont üretimi ve hesap hareketlerini tek tıkla Excel uyumlu `.csv` formatında dışa aktarma.

###  Admin SOC, Gömülü REST API & Birim Testleri
* **3D Siber Güvenlik Operasyon Merkezi (`AdminSoc3DControl`):** Canlı dönen 3D tehdit küresi, panik alarmı simülatörü ve anlık işlem hacmi/anomali grafiği.
* **Gömülü REST API (`ArkBankApiServer`):** `http://localhost:5055/` üzerinde çalışan mini Swagger dokümantasyonlu canlı HTTP servisi (`/api/status`, `/api/totp`, `/api/risk`).
* **Otomatik Birim Test Konsolu (`UnitTestRunnerForm`):** TOTP doğrulama ve Fraud Risk senaryolarını milisaniye bazında test eden görsel test çalıştırıcısı.

---

##  Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/Eyupcanarkan/MyProject007-ArkBank.git](https://github.com/Eyupcanarkan/MyProject007-ArkBank.git)

