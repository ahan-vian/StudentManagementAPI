# Student Management API 🎓

Sistem pengurusan data akademik yang dibangunkan menggunakan **ASP.NET Core Web API**. Projek ini menerapkan seni bina yang bersih dengan **Repository Pattern** dan menguruskan perhubungan pangkalan data *Many-to-Many* antara Mahasiswa dan Mata Pelajaran.

## 🚀 Ciri-Ciri Utama
- **CRUD Mahasiswa:** Pendaftaran, kemaskini, dan penghapusan data pelajar (Teknik Fisika & umum).
- **Pengurusan Mata Pelajaran:** Penambahan dan pemantauan kursus akademik.
- **Sistem Enrollment (KRS):** Pendaftaran mata pelajaran oleh pelajar dengan logik pengesahan unik.
- **Sistem Gred:** Pemberian gred (A, B, C) untuk setiap pendaftaran.
- **Pagination & Filtering:** Pengambilan data yang optimum dengan sokongan pencarian nama dan penapisan mengikut jurusan.
- **Dokumentasi Swagger:** API yang didokumentasikan sepenuhnya untuk integrasi mudah dengan Frontend.

## 🛠️ Teknologi yang Digunakan
- **Framework:** .NET 8 / .NET 9 (ASP.NET Core)
- **Database:** SQLite (Ringan & Mudah Alih)
- **ORM:** Entity Framework Core
- **Design Pattern:** Repository Pattern & Data Transfer Object (DTO)
- **Documentation:** Swagger UI / Swashbuckle

## 📋 Prasyarat
Sebelum memulakan, pastikan anda mempunyai:
- [.NET SDK](https://dotnet.microsoft.com/download) versi terbaru.
- Visual Studio Code atau Visual Studio 2022.
- Alat barisan perintah `dotnet-ef` untuk migrasi pangkalan data.

## ⚙️ Persediaan Projek

1. **Klon Repositori**
   ```bash
   git clone https://github.com/ahan-vian/StudentManagementAPI.git
   cd StudentManagementAPI

2. **Restore Package**
    ```bash
    dotnet restore

3. **Migrasi Pangkalan Data**
    ```bash
    dotnet ef database update
    
4. **Migrasi Pangkalan Data**
    ```bash
    dotnet run

## Struktur EndPoint
| Method | Endpoint | Fungsi |
|--------|----------|--------|
| GET | `/api/students` | Ambil semua pelajar (Paging & Search) |
| POST | `/api/students` | Daftar pelajar baru |
| POST | `/api/students/enroll` | Pelajar mendaftar mata pelajaran (KRS) |
| PUT | `/api/students/grade` | Beri gred kepada pelajar |
| DELETE | `/api/students/{id}` | Padam data pelajar |

