This project will continue to be developed.
Bu proje geliştirilmeye devam edecek.

# Library API Project 📚
*(Türkçe versiyonu aşağıdadır)*

A comprehensive RESTful Web API project built with **ASP.NET Core 10**. This project simulates a library management system where users can manage books, authors, and loans. It is built using an N-Tier architecture to ensure separation of concerns, scalability, and maintainability.

## 🚀 Features
- **N-Tier Architecture**: Divided into Web, Presentation, Services, Repositories, and Entities layers.
- **Entity Framework Core**: Code-First approach with SQL Server.
- **Authentication & Authorization**: JWT (JSON Web Token) based authentication with role-based access control (`User`, `Editor`, `Administrator`).
- **Global Exception Handling**: Custom exception middleware for uniform error responses and security (hiding internal server errors from clients).
- **Logging**: Integrated with NLog for file-based logging, plus custom Action Filters to log requests.
- **Performance**: Response Caching and In-Memory Caching are configured.
- **Security**: Rate Limiting applied to prevent abuse and brute-force attacks.
- **Data Mapping**: AutoMapper integration for mapping between Entities and DTOs.
- **API Documentation**: OpenAPI support included for easy endpoint testing.

## 🛠️ Tech Stack
- .NET 10 (C#)
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- NLog
- AutoMapper
- AspNetCoreRateLimit

## ⚙️ Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/LibraryProject.git
   ```
2. Navigate to the web project directory:
   ```bash
   cd LibraryProject/Library.web
   ```
3. Apply database migrations:
   ```bash
   dotnet ef database update --project ../Library.Repositories --startup-project .
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

---

# Kütüphane API Projesi 📚

**ASP.NET Core 10** ile geliştirilmiş kapsamlı bir RESTful Web API projesi. Bu proje, kitapların, yazarların ve ödünç alma işlemlerinin yönetilebildiği bir kütüphane yönetim sistemini simüle etmektedir. Kodun sürdürülebilirliğini, ölçeklenebilirliğini ve sorumlulukların ayrılmasını sağlamak amacıyla **Çok Katmanlı Mimari (N-Tier Architecture)** kullanılarak inşa edilmiştir.

## 🚀 Özellikler
- **Çok Katmanlı Mimari**: Web, Presentation (Sunum), Services (İş Kuralları), Repositories (Veri Erişimi) ve Entities (Varlıklar) katmanlarından oluşur.
- **Entity Framework Core**: SQL Server ile Code-First yaklaşımı kullanılmıştır.
- **Kimlik Doğrulama ve Yetkilendirme**: JWT tabanlı kimlik doğrulama ve rol bazlı erişim kontrolü (`User`, `Editor`, `Administrator`).
- **Global Hata Yönetimi**: Hataları tek bir merkezden yakalayıp istemciye standart cevaplar dönen (sunucu hatalarını dışarıya kapatan) özel exception middleware.
- **Loglama**: NLog entegrasyonu ile dosya bazlı loglama ve isteklere özel geliştirilmiş Action Filter loglaması.
- **Performans**: Yanıt önbellekleme (Response Caching) ve bellek içi önbellekleme (In-Memory Caching) aktiftir.
- **Güvenlik**: Kötüye kullanımı ve brute-force saldırılarını önlemek için Rate Limiting (İstek Sınırlandırma).
- **Veri Eşleme (Mapping)**: Entity ve DTO'lar arasındaki dönüşümler için AutoMapper kullanımı.
- **API Dokümantasyonu**: End-point'leri kolayca test edebilmek için OpenAPI desteği.

## 🛠️ Kullanılan Teknolojiler
- .NET 10 (C#)
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- NLog
- AutoMapper
- AspNetCoreRateLimit

## ⚙️ Başlarken (Kurulum)

### Gereksinimler
- .NET 10 SDK
- SQL Server

### Adımlar
1. Projeyi bilgisayarınıza indirin:
   ```bash
   git clone https://github.com/kullanici-adiniz/LibraryProject.git
   ```
2. Web projesi dizinine gidin:
   ```bash
   cd LibraryProject/Library.web
   ```
3. Veritabanını oluşturmak için migration'ları uygulayın (komutu `.web` klasöründeyken çalıştırın):
   ```bash
   dotnet ef database update --project ../Library.Repositories --startup-project .
   ```
4. Projeyi çalıştırın:
   ```bash
   dotnet run
   ```
