# IT Varlık Takip Sistemi

## 📋 Proje Tanıtımı

IT Varlık Takip Sistemi, kuruluşlardaki bilgisayar, yazılım, ağ cihazları ve diğer IT varlıklarının merkezi olarak yönetilmesini sağlayan bir **kurumsal yönetim uygulamasıdır**.

### ✨ Temel Özellikler

- **Varlık Yönetimi**: IT varlıklarının envanterini tutma, kategorize etme ve durumlarını izleme
- **Kategorize İşlemi**: Varlıkları kategorilere göre sınıflandırma (Bilgisayar, Yazılım, Ağ Cihazı vb.)
- **Durum Takibi**: Varlıkların durumunu takip etme (Aktif, İşlemde, Depo vb.)
- **Lokasyon Yönetimi**: Varlıkların fiziksel konumlarını yönetme, ağaç yapısı desteği
- **Departman Yönetimi**: Departmanlara varlık ataması, ağaç yapısı desteği
- **Varlık Atama**: Personele varlık atama ve takibi
- **Bakım Kayıtları**: Varlık bakımı ve onarımlarının documentasyonu
- **Lisans Yönetimi**: Yazılım lisanslarının yönetimi ve takibi
- **Ağ Kayıtları**: IP adresleri ve ağ bilgilerinin yönetimi
- **Raporlama**: Çeşitli raporlar ile varlık analitiği
- **Kimlik Doğrulama**: JWT-based güvenli API erişimi
- **Role-Based Access Control**: Rol tabanlı erişim kontrolü
## 🏗️ Proje Mimarisi

### Katman Yapısı (Clean Architecture
ITVarlikTakip/ 
├── ITVarlikTakip.Domain/ # Enterprise Business Rules 
│ ├── Entities/ # Domain entityleri 
│ ├── Enums/ # Enumlar 
│ └── Common/ │ 
├── ITVarlikTakip.Application/ # Application Business Rules
│ ├── Abstractions/ # Service interfaces 
│ ├── Dtos/ # Data Transfer Objects │
├── Validators/ # FluentValidation validators 
│ └── Common/ │ 
├── ITVarlikTakip.Infrastructure/ # Frameworks & Drivers 
│ ├── Persistence/ # Database context │ 
├── Configuration/ # JWT ve diğer config │ 
├── Identity/ # Identity user │ 
├── Services/ # Service implementations │ 
└── Migrations/ # Entity Framework migrations │ 
├── ITVarlikTakip.WebAPI/ # Interface Adapters │ 
├── Controllers/ # API endpoints │ 
├── Program.cs # Service registration │
└── appsettings*.json │ 
└── varlik-takip-ui/ # Angular Frontend 
├── src/ 
└── public/
### Teknik Stack

| Katman | Teknoloji |
|--------|-----------|
| **Backend** | .NET 9.0, C# |
| **Database** | SQL Server 2022 |
| **ORM** | Entity Framework Core |
| **Authentication** | JWT (JSON Web Tokens) |
| **Validation** | FluentValidation |
| **API** | ASP.NET Core Web API |
| **Frontend** | Angular 21 |
| **Containerization** | Docker, Docker Compose |

## 🚀 Kurulum ve Setup

### Ön Gereksinimler

- **.NET 9.0 SDK** (https://dotnet.microsoft.com/download)
- **SQL Server 2022** (yerel veya Docker)
- **Node.js 20+** (Frontend için)
- **Docker & Docker Compose** (opsiyonel)
- **Visual Studio 2022 / Rider** (IDE)

### Development Ortamında Kurulum

#### 1. Veritabanı Hazırlığı

**Seçenek A: Docker ile SQL Server**
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=0100404aA" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```
Seçenek B: Lokal SQL Server
SQL Server Management Studio (SSMS) ile bağlanın
appsettings.json içerisinde connection string'i güncelleyin
```json

2. Backend Setup
```bash
# Repository'yi klonlayın
cd ITVarlikTakip

# İlk migration'ı uygulayın (Migrations klasöründen)
dotnet ef database update --project ITVarlikTakip.Infrastructure --startup-project ITVarlikTakip.WebAPI

# Veya Package Manager Console'dan:
# Update-Database

# WebAPI'yi çalıştırın
cd ITVarlikTakip.WebAPI
dotnet run --configuration Development
```
API başarıyla başlatıldığında: https://localhost:5001 adresinde erişilebilir Swagger UI: https://localhost:5001/swagger

#### 3. Frontend Setup
```bash
cd varlik-takip-ui

# Bağımlılıkları yükleyin
npm install

# Development sunucusunu başlatın
npm start
```
Angular uygulaması başarıyla başlatıldığında: http://localhost:4200 adresinde erişilebilir olacaktır.

---

## **BÖLÜM 4: Migrations**

```markdown
## 🗄️ Entity Framework Migrations

### Migration Nedir?

Migrations, veritabanı şemasını kodla eşitlemek için kullanılan version control sistemidir.

### Migration Yönetimi

#### Yeni Migration Oluşturma
```bash
cd ITVarlikTakip.Infrastructure

# Değişiklikleri tespit ederek migration dosyası oluştur
dotnet ef migrations add MigrationAdi --startup-project ../ITVarlikTakip.WebAPI

# Örnek:
# dotnet ef migrations add AgKaydiVarlikAlaninaSilindi --startup-project ../ITVarlikTakip.WebAPI
```

#### Migration'ları Uygulama
```bash
# Son migration'ı veritabanına uygula
dotnet ef database update --startup-project ../ITVarlikTakip.WebAPI

# Belirli bir migration'a git
dotnet ef database update MigrationAdi --startup-project ../ITVarlikTakip.WebAPI
```
#### Migration'ları Geri Alma
```bash
# Bir önceki migration'a dön
dotnet ef database update PrevMigrationAdi --startup-project ../ITVarlikTakip.WebAPI

# Son migration'ı kaldır
dotnet ef migrations remove --startup-project ../ITVarlikTakip.WebAPI
```
### Migration Dosyaları
Mevcut Migrations
Tarih
Migration
Açıklama
2026-05-11
20260511190006_IlkMigrasyon
İlk migration - Tüm temel tablolar
⚠️ Migration Best Practices
Her migration'dan sonra ApplicationDbContextModelSnapshot.cs otomatik olarak güncellenir
Production'a geçmeden önce migration'ları test ortamında test edin
Migration'a anlamlı isimler verin (ör. AddAgKaydiTable, RemoveUnusedColumn)
Geri gitmek gerekebileceğinden migrations'ı asla silin

---

## **BÖLÜM 5: Authentication ve CORS**

```markdown
## 🔐 Authentication & Authorization

### JWT Konfigürasyonu

`appsettings.json` dosyasında güncelleyin:

```json
{
  "Jwt": {
    "Anahtar": "Minimum32KarakteruzunlugundaBirGizliKelime!!",
    "Veren": "ITVarlikTakip",
    "Audiyans": "ITVarlikTakipKullanicilari",
    "SureDakika": 1440
  }
}
```

Güvenli Anahtar Oluşturma
Production'da güvenli, rastgele bir anahtar kullanmak kritiktir:
```csharp
// C# konsolunda çalıştırın
using System.Security.Cryptography;
var key = new byte[32];
using (var generator = RandomNumberGenerator.Create())
{
    generator.GetBytes(key);
}
Console.WriteLine(Convert.ToBase64String(key));
```

### CORS Konfigürasyonu
appsettings.json
```json
{
  "Cors": {
    "IzinliKokenler": [
      "http://localhost:4200",
      "https://yourdomain.com"
    ]
  }
}
```
---

## **BÖLÜM 6: Docker**

```markdown
## 🐳 Docker ile Kullanım

### Docker Compose ile Tüm Stack'i Çalıştırma

```bash
docker-compose up -d
```
### Servisler
```
API: http://localhost:5000
UI: http://localhost:80
SQL Server: localhost:1433
```

### Docker Compose Kapatma
```bash
docker-compose down

# Veritabanı verilerini temizle (reset)
docker-compose down -v
```

Manuel Docker Build
```bash
# API Docker imajını build et
docker build -f Dockerfile.api -t itvarliktakip-api:latest .

# API container'ını çalıştır
docker run -p 8080:8080 \
  -e "ConnectionStrings__VarsayilanBaglanti=Server=mssql,1433;Database=ITVarlikTakip;User Id=sa;Password=;TrustServerCertificate=True;MultipleActiveResultSets=true" \
  -e "Jwt__Anahtar=YourSecureKeyHere" \
  itvarliktakip-api:latest
```

---

## **BÖLÜM 7: Development vs Production (1/2)**

```markdown
## 📊 Development vs Production Ortamı

### Development Ortamı Konfigürasyonu

**appsettings.Development.json:**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Özel Ayarlar:
✅ Swagger UI aktif
✅ HTTPS yönlendirmesi deaktiftir (localde)
✅ Detaylı logging
✅ Lokal SQL Server bağlantısı
Production Ortamı Konfigürasyonu
appsettings.Production.json oluşturun
```json
{
  "ConnectionStrings": {
    "VarsayilanBaglanti": "Server=prod-server,1433;Database=ITVarlikTakip;User Id=sa;Password=ProductionSifre;TrustServerCertificate=False;Encrypt=true;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Anahtar": "Production-Guzlu-32-Plus-Karakter-Anahtar!!",
    "Veren": "ITVarlikTakip",
    "Audiyans": "ITVarlikTakipKullanicilari",
    "SureDakika": 1440
  },
  "Cors": {
    "IzinliKokenler": [
      "https://yourdomain.com",
      "https://www.yourdomain.com"
    ]
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error"
    }
  }
}
```

---

## **BÖLÜM 8: Production Checklist ve Deployment**

```markdown
### Production Ortamına Geçiş Checklist

- [ ] **Veritabanı**: Production SQL Server'ı kurulmuş ve erişilebilir mi?
- [ ] **Bağlantı**: Connection string güncellenmiş mi? (`appsettings.Production.json`)
- [ ] **JWT Anahtarı**: Güvenli, 32+ karakterli rastgele bir anahtar ayarlanmış mı?
- [ ] **HTTPS**: SSL sertifikası yapılandırılmış mı?
- [ ] **CORS**: İzin verilen domain'ler güncellenmiş mi?
- [ ] **Logging**: Production log levels ayarlanmış mı?
- [ ] **Secrets Management**: Hassas veriler (şifreler, anahtarlar) güvenli şekilde depolanmış mı?
  - Azure Key Vault
  - AWS Secrets Manager
  - Environment variables
- [ ] **Firewall**: Gerekli port'lar açılmış mı? (5000 for API, 80/443 for UI)
- [ ] **Backup**: Veritabanı backup stratejisi belirlenmiş mi?
- [ ] **Monitoring**: Application monitoring kurulmuş mu? (Application Insights, NewRelic vb.)
- [ ] **Load Testing**: Uygulamanın yükü karşılayabileceğini test ettiniz mi?

### Production Deployment (Docker)

```bash
# Production ortamı değişkenleriyle container başlat
docker run -d \
  --name itvarliktakip-api \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__VarsayilanBaglanti="Server=prod-server,1433;Database=ITVarlikTakip;..." \
  -e Jwt__Anahtar="YourSecureProductionKey" \
  -e Cors__IzinliKokenler__0="https://yourdomain.com" \
  -p 80:8080 \
  itvarliktakip-api:latest

---

## **BÖLÜM 9: Komutlar ve Veritabanı Şeması**

```markdown
## 🔧 Bazı Faydalı Komutlar

### .NET CLI Komutları

```bash
# Çözümü restore et
dotnet restore

# Build et
dotnet build

# Debug ile çalıştır
dotnet run --configuration Debug

# Release ile çalıştır
dotnet run --configuration Release

# Unit testleri çalıştır (test project'i varsa)
dotnet test



Entity Framework Komutları
```bash
# Migration oluştur
dotnet ef migrations add MigrationName --project ITVarlikTakip.Infrastructure --startup-project ITVarlikTakip.WebAPI

# Migration'ı uygula
dotnet ef database update --project ITVarlikTakip.Infrastructure --startup-project ITVarlikTakip.WebAPI

# Migration'ları listele
dotnet ef migrations list --project ITVarlikTakip.Infrastructure --startup-project ITVarlikTakip.WebAPI

# Script oluştur (manual deployment için)
dotnet ef migrations script --project ITVarlikTakip.Infrastructure --startup-project ITVarlikTakip.WebAPI
```

Angular CLI Komutları
```bash
# Yeni component oluştur
ng generate component component-name

# Yeni service oluştur
ng generate service service-name

# Yeni module oluştur
ng generate module module-name

# Build et
ng build

# Üretim için optimize build
ng build --configuration production
```
## 🗂️ Veritabanı Şeması

Entity
Açıklama
Varlik
Ana IT varlığı (Bilgisayar, Printer vb.)
Kategori
Varlık kategorileri (Bilgisayar, Yazılım vb.)
Durum
Varlık durumları (Aktif, İşlemde, Depo vb.)
Lokasyon
Fiziksel konumlar (İç İçe yapı destekler)
Departman
Departmanlar (İç İçe yapı destekler)
Tedarikci
Varlık tedarikçileri
VarlikNot
Varlıklara ait notlar
BakimKaydi
Bakım ve onarım kayıtları
VarlikAtama
Personele varlık atama
Lisans
Yazılım lisanları
AgKaydi
Ağ bilgileri (IP, MAC adresi vb.)
VarlikOzelAlan
Özel kullanıcı alanları
UygulamaKullanici
Sistem kullanıcıları (Identity)

Relationships

Varlik
├── 1:M ─► VarlikNot
├── 1:M ─► BakimKaydi
├── 1:M ─► VarlikAtama
├── 1:M ─► Lisans
├── 1:M ─► AgKaydi
├── 1:M ─► VarlikOzelAlan
├── M:1 ◄── Kategori (Restricted Delete)
├── M:1 ◄── Durum (Restricted Delete)
├── M:1 ◄── Lokasyon (SetNull)
├── M:1 ◄── Departman (SetNull)
└── M:1 ◄── Tedarikci (SetNull)



📚 Kaynaklar
.NET 9 Documentation
Entity Framework Core
ASP.NET Core Web API
Angular Documentation
Docker Documentation
SQL Server Documentation
📄 Lisans
Bu proje şirket içi kullanım için tasarlanmıştır.
👥 İletişim
Herhangi bir soru veya sorun için lütfen IT Destek ile iletişime geçin.

Son Güncelleme: 11 Mayıs 2026
Sürüm: 1.0.0

