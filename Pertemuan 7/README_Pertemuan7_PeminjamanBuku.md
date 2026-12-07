# Aplikasi Peminjaman Buku

Aplikasi desktop sederhana berbasis **Visual Basic .NET** dan **Windows Forms** untuk mencatat data peminjaman buku. Aplikasi ini menyediakan validasi input, daftar peminjaman, perhitungan tanggal kembali, serta ekspor data ke file CSV.

## 1. Deskripsi Project

Project **Pertemuan 7 – Peminjaman Buku** dibuat sebagai latihan pengembangan aplikasi Windows Forms menggunakan Visual Basic .NET. Pengguna dapat memasukkan informasi buku dan peminjam, memeriksa kelengkapan data, lalu menambahkan transaksi ke daftar peminjaman.

Data peminjaman disimpan sementara selama aplikasi berjalan. Untuk menyimpan salinan data di luar aplikasi, tersedia fitur ekspor ke CSV.

## 2. Fitur Aplikasi

- **Input data peminjaman**, meliputi kode buku, judul buku, kategori, nama peminjam, dan lama pinjam.
- **Validasi kode buku** dengan format `BK` diikuti empat angka, contohnya `BK0012`.
- **Pencegahan peminjaman ganda** untuk kode buku yang masih tercatat sedang dipinjam selama aplikasi berjalan.
- **Validasi isian**, termasuk judul wajib diisi, kategori harus dipilih, nama peminjam minimal 3 karakter, dan lama pinjam 1–14 hari.
- **Perhitungan tanggal kembali** berdasarkan tanggal saat transaksi ditambahkan dan lama pinjam.
- **Daftar peminjaman** yang menampilkan transaksi yang berhasil dimasukkan.
- **Ekspor CSV** ke folder Documents dengan nama `peminjaman.csv`.
- **Bersihkan form** untuk mengosongkan isian dan **Keluar** untuk menutup aplikasi.

## 3. Aturan Validasi

| Kolom | Ketentuan |
|---|---|
| Kode buku | Harus terdiri dari `BK` dan empat angka, misalnya `BK0012` |
| Judul buku | Tidak boleh kosong |
| Kategori | Harus memilih Fiksi, Nonfiksi, Referensi, atau Majalah |
| Nama peminjam | Minimal 3 karakter |
| Lama pinjam | Bilangan bulat dari 1 sampai 14 hari |

Pesan kesalahan ditampilkan menggunakan komponen `ErrorProvider` pada kolom yang perlu diperbaiki. Kolom lama pinjam juga membatasi masukan keyboard agar hanya menerima angka dan tombol kontrol.

## 4. Teknologi yang Digunakan

- **Bahasa pemrograman:** Visual Basic .NET
- **Platform aplikasi:** Windows Forms
- **Target framework project:** `net10.0-windows`
- **IDE yang disarankan:** Visual Studio dengan workload pengembangan desktop .NET
- **Ekspor data:** CSV dengan encoding UTF-8

## 5. Struktur File Utama

```text
Pertemuan7-PeminjamanBuku/
├── Pertemuan7-PeminjamanBuku.slnx
├── Pertemuan7-PeminjamanBuku.vbproj
├── FormPeminjaman.vb
├── FormPeminjaman.Designer.vb
├── FormPeminjaman.resx
├── ModulValidasi.vb
└── My Project/
    ├── Application.myapp
    ├── Application.Designer.vb
    └── ApplicationEvents.vb
```

Keterangan:

- `FormPeminjaman.vb` berisi proses utama form, validasi input, penambahan data, pengosongan form, dan ekspor CSV.
- `FormPeminjaman.Designer.vb` berisi deklarasi serta pengaturan komponen antarmuka Windows Forms.
- `FormPeminjaman.resx` menyimpan resource form.
- `ModulValidasi.vb` berisi fungsi `KodeBukuValid` untuk memeriksa format kode buku.
- File `.slnx` dan `.vbproj` digunakan untuk membuka serta mengatur solution dan project di Visual Studio.
- Folder `My Project` berisi konfigurasi dan file pendukung aplikasi.

## 6. Cara Menjalankan Project

1. Ekstrak folder project apabila masih berbentuk ZIP.
2. Buka file `Pertemuan7-PeminjamanBuku.slnx` menggunakan Visual Studio.
3. Pastikan Visual Studio memiliki dukungan pengembangan aplikasi desktop .NET dan SDK yang sesuai dengan target `net10.0-windows`.
4. Tunggu proses pemuatan project dan restore komponen selesai.
5. Jalankan aplikasi menggunakan tombol **Start** atau tekan `F5`.

## 7. Cara Menggunakan Aplikasi

1. Isi **Kode buku** dengan format `BK` diikuti empat angka, misalnya `BK0012`.
2. Masukkan **Judul buku**.
3. Pilih salah satu **Kategori**: Fiksi, Nonfiksi, Referensi, atau Majalah.
4. Masukkan **Nama peminjam** dengan minimal 3 karakter.
5. Masukkan **Lama pinjam** antara 1 sampai 14 hari.
6. Klik **Pinjam**. Jika data valid, transaksi akan ditambahkan ke daftar dan tanggal kembali dihitung otomatis.
7. Klik **Bersihkan** jika ingin mengosongkan form tanpa menambahkan transaksi.
8. Klik **Ekspor CSV** untuk menyimpan seluruh data peminjaman yang tercatat ke `Documents/peminjaman.csv`.
9. Klik **Keluar** untuk menutup aplikasi.

## 8. Hasil Ekspor Data

File hasil ekspor bernama **`peminjaman.csv`** dan disimpan pada folder **Documents** milik pengguna Windows. File berisi kolom:

- Kode Buku
- Judul Buku
- Kategori
- Nama Peminjam
- Lama Pinjam (hari)
- Tanggal Kembali

Pemisah kolom yang digunakan adalah titik koma (`;`). File dapat dibuka menggunakan Microsoft Excel atau aplikasi pengolah spreadsheet lain.

**Catatan:** Data transaksi disimpan di memori aplikasi, bukan pada database. Karena itu, daftar peminjaman akan kembali kosong ketika aplikasi ditutup. Ekspor CSV perlu dilakukan sebelum aplikasi ditutup apabila data ingin disimpan.

## 9. Kesimpulan

Aplikasi Peminjaman Buku menerapkan konsep dasar pemrograman Visual Basic .NET pada Windows Forms, seperti pengolahan input, percabangan dan perulangan untuk validasi, penggunaan fungsi dan modul, pengelolaan data dalam koleksi, event pada tombol dan kontrol, serta penulisan file CSV. Aplikasi ini membantu proses pencatatan peminjaman secara sederhana dengan pemeriksaan data agar input lebih konsisten.
