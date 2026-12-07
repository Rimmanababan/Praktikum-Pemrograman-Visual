# Pertemuan 6 — Database

Aplikasi sederhana untuk mengelola data mahasiswa menggunakan **Visual Basic .NET (Windows Forms)** dan **PostgreSQL (Supabase)**.

## Fitur Aplikasi

* **Tambah Data:** Menambahkan data mahasiswa berupa NIM, nama, dan jurusan ke database.
* **Tampilkan Data:** Menampilkan seluruh data mahasiswa ke dalam DataGridView.
* **Koneksi Database:** Menghubungkan aplikasi dengan database PostgreSQL.

## Teknologi yang Digunakan

* Visual Studio
* Visual Basic .NET
* Windows Forms
* .NET 10
* PostgreSQL
* Supabase
* Npgsql
* Microsoft.Extensions.Configuration

## Struktur Project

```text
Pertemuan6-Database/
│
├── FormMahasiswa.vb
├── FormMahasiswa.Designer.vb
├── FormMahasiswa.resx
├── ModDatabase.vb
├── ModFuction.vb
├── ModQuery.vb
├── ApplicationEvents.vb
├── appsettings.json
└── Pertemuan6-Database.vbproj
```

## Struktur Database

Database menggunakan tabel `mahasiswa` dengan kolom:

| Kolom   | Keterangan            |
| ------- | --------------------- |
| id      | ID mahasiswa          |
| nim     | Nomor Induk Mahasiswa |
| nama    | Nama mahasiswa        |
| jurusan | Jurusan mahasiswa     |

## Konfigurasi Database

Pengaturan koneksi database disimpan di file `appsettings.json`.

Contoh konfigurasi:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=HOST;Port=5432;Database=postgres;Username=USERNAME;Password=PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

Sesuaikan HOST, USERNAME, dan PASSWORD dengan informasi koneksi database Supabase milik sendiri.


## Identitas

**Nama:** Rimma Nababan
**NIM:** 241712074
**Kelas:** KOM B'2

**Mata Kuliah:** Praktikum Pemrograman Visual
# Pertemuan6-Database