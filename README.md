# Survey System

Full-stack anket yönetim sistemi.
Admin anket oluşturur ve kullanıcıları atar, kullanıcılar doldurur, sistem rapor üretir.

## Teknolojiler

* ASP.NET Core Web API (.NET 8)
* Clean Architecture
* JWT Authentication
* Entity Framework Core
* SQL Server (Docker)
* Vanilla JS Frontend

---

## Çalıştırma

### 1) Veritabanı (Docker)

```bash
docker compose up -d
```

### 2) Backend

Visual Studio ile `SurveySystem.API` projesini çalıştır:

Swagger:

```
https://localhost:7031/swagger
```

### 3) Frontend

`survey-ui` klasörünü VS Code ile aç ve Live Server ile başlat:

```
index.html → Open with Live Server
```

---

## Demo Kullanıcılar

Admin:

```
admin@test.com
123456
```

User:

```
user@test.com
123456
```

---

## Özellikler

* JWT ile kimlik doğrulama
* Rol bazlı yetkilendirme (Admin/User)
* Anket oluşturma ve kullanıcı atama
* Kullanıcı anket doldurma
* Sonuç raporlama (tamamlayan / tamamlamayan / dağılım)

---

## Not

Proje geliştirme ortamı için yapılandırılmıştır.
Docker SQL Server otomatik migration alır ve seed data oluşturur.
