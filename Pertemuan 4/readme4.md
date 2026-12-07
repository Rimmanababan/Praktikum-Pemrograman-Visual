# Praktikum Pemrograman Visual

## Pertemuan 4 — Perulangan

Aplikasi sederhana untuk menampilkan urutan angka berdasarkan nilai awal dan nilai akhir yang dimasukkan pengguna. Aplikasi dibuat menggunakan Visual Basic .NET dengan Windows Forms.

### Fitur Aplikasi

- **Input Nilai Awal:** Memasukkan angka pertama.
- **Input Nilai Akhir:** Memasukkan angka terakhir.
- **Validasi Input:** Memastikan data yang dimasukkan berupa angka.
- **Validasi Rentang:** Memastikan nilai awal tidak lebih besar dari nilai akhir.
- **Tampilkan Hasil:** Menampilkan urutan angka secara otomatis menggunakan perulangan `For`.

### Komponen yang Digunakan

| Komponen | Name | Fungsi |
|---|---|---|
| Label | `lblNilaiAwal` | Keterangan nilai awal |
| Label | `lblNilaiAkhir` | Keterangan nilai akhir |
| TextBox | `txtNilaiAwal` | Input nilai awal |
| TextBox | `txtNilaiAkhir` | Input nilai akhir |
| Button | `btnInput` | Menjalankan perulangan |
| ListBox | `lstHasil` | Menampilkan hasil angka |

### Materi yang Digunakan

- **Perulangan For:** Mengulang angka dari nilai awal sampai nilai akhir.
- **Step:** Mengatur langkah perulangan.
- **Integer.TryParse:** Memeriksa apakah input berupa angka.
- **If...Else:** Memeriksa kondisi sebelum menjalankan perulangan.
- **KeyPress:** Membatasi input agar hanya menerima angka dan tombol kontrol.

### Teknologi

- Visual Studio
- Visual Basic .NET
- Windows Forms
- .NET 10

### Cara Menjalankan

1. Buka file `Pertemuan4.slnx` menggunakan Visual Studio.
2. Tunggu hingga project selesai dimuat.
3. Tekan tombol **Start** atau `F5`.
4. Masukkan nilai awal dan nilai akhir.
5. Klik tombol **Input** untuk menampilkan urutan angka.

### Identitas

**Nama:** Rimma Nababan  
**NIM:** 241712074  
**Kelas:** KOM B'2

**Mata Kuliah:** Praktikum Pemrograman Visual

---

**Catatan:** Nilai awal yang lebih besar dari nilai akhir akan ditolak melalui validasi. Aplikasi menerima nilai awal yang lebih kecil atau sama dengan nilai akhir.
