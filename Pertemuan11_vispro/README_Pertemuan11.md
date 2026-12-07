# Pertemuan 11 – Implementasi Windows API pada Visual Basic .NET

## Deskripsi
Project ini merupakan aplikasi **Asisten Presentasi berbasis Windows Forms** yang dibuat menggunakan Visual Basic .NET. Aplikasi berfungsi sebagai timer untuk membantu pengguna mengatur durasi presentasi tanpa harus terus berpindah dari aplikasi slide.

Materi utama yang diterapkan adalah penggunaan **Windows API (Application Programming Interface)** melalui mekanisme *Platform Invocation Services* (P/Invoke). Dengan Windows API, aplikasi dapat berinteraksi dengan fungsi sistem operasi Windows, seperti mengatur posisi jendela dan mendaftarkan kombinasi tombol pintas.

## Tujuan
- Memahami pemanggilan fungsi Windows API dari Visual Basic .NET.
- Menerapkan deklarasi fungsi API menggunakan `Declare` dan `DllImport`.
- Menggunakan timer untuk menghitung sisa waktu presentasi.
- Menerapkan *global hotkey* untuk menjalankan perintah aplikasi.
- Mengatur agar jendela aplikasi dapat selalu berada di atas jendela lain.

## Fitur Aplikasi
1. **Pengaturan durasi** – pengguna dapat menentukan waktu presentasi dalam menit dan detik.
2. **Mulai dan jeda** – timer dapat dijalankan, dijeda, kemudian dilanjutkan kembali.
3. **Ulangi timer** – mengatur ulang hitungan waktu sesuai durasi yang dipilih.
4. **Mode ringkas** – menyembunyikan area pengaturan agar tampilan timer lebih sederhana.
5. **Tetap di atas aplikasi lain** – menjaga jendela timer berada di atas jendela biasa.
6. **Shortcut keyboard** – menyediakan kombinasi tombol untuk mengendalikan timer:
   - `Ctrl + Alt + F9` : mulai/jeda timer.
   - `Ctrl + Alt + F10` : mengulangi timer.
7. **Pemberitahuan waktu habis** – menampilkan perubahan status dan warna; bunyi pemberitahuan dapat diaktifkan melalui opsi yang tersedia.

## Materi Windows API yang Digunakan

| Fungsi / Konstanta | Kegunaan |
|---|---|
| `GetTickCount64` | Mengambil jumlah milidetik sejak Windows dijalankan untuk membantu menghitung waktu yang telah berlalu. |
| `MessageBeep` | Memunculkan bunyi pemberitahuan dari Windows. |
| `SetWindowPos` | Mengatur posisi jendela, termasuk status *topmost* atau tetap di atas jendela lain. |
| `RegisterHotKey` | Mendaftarkan kombinasi tombol pintas pada sistem Windows. |
| `UnregisterHotKey` | Membatalkan pendaftaran tombol pintas. |
| `WM_HOTKEY` | Pesan Windows yang diterima ketika kombinasi tombol pintas terdaftar ditekan. |

Fungsi-fungsi tersebut dideklarasikan pada `ModWindowsApi.vb` dengan memanfaatkan `System.Runtime.InteropServices`. Pemrosesan pesan tombol pintas dilakukan melalui *override* `WndProc` pada `FrmDemoApi.vb`.

## Struktur File

```text
Pertemuan11/
├── FrmDemoApi.vb             # Logika utama aplikasi dan pengelolaan timer
├── FrmDemoApi.Designer.vb    # Susunan komponen antarmuka Windows Forms
├── FrmDemoApi.resx           # Resource form
├── ModWindowsApi.vb          # Deklarasi Windows API dan fungsi pendukung
├── Program.vb                # Titik awal aplikasi
├── frmDemoApi.vbproj         # Konfigurasi project
└── README.md                 # Dokumentasi project
```

Folder `bin` dan `obj` merupakan folder hasil proses build. Keduanya dapat dibuat kembali oleh Visual Studio saat project dijalankan atau dibangun.

## Teknologi dan Persyaratan
- Bahasa pemrograman: Visual Basic .NET
- Framework: .NET 10 (`net10.0-windows`)
- Antarmuka: Windows Forms
- IDE yang disarankan: Visual Studio 2026 dengan workload **.NET desktop development**
- Sistem operasi: Windows

## Cara Menjalankan
1. Ekstrak file project ke folder lokal, misalnya `D:\Pertemuan11`.
2. Buka Visual Studio.
3. Pilih **Open a project or solution**.
4. Pilih file `frmDemoApi.vbproj` di dalam folder project.
5. Pastikan .NET 10 SDK dan workload .NET desktop development sudah terpasang.
6. Jalankan aplikasi menggunakan tombol **Start** atau tekan `F5`.

## Cara Menggunakan Aplikasi
1. Masukkan durasi presentasi pada bagian menit dan detik.
2. Tekan **Mulai presentasi** untuk menjalankan hitungan mundur.
3. Tekan **Jeda** jika ingin menghentikan sementara, lalu **Lanjutkan** untuk meneruskan.
4. Tekan **Ulangi** untuk mengatur ulang timer.
5. Aktifkan **Tetap di atas aplikasi lain** agar timer tetap terlihat ketika berpindah ke aplikasi slide.
6. Gunakan **Mode ringkas** untuk menyederhanakan tampilan.
7. Jika diperlukan, aktifkan opsi **Bunyi saat selesai** untuk mendapatkan pemberitahuan suara.

## Catatan
- Shortcut hanya dapat digunakan apabila pendaftaran hotkey oleh Windows berhasil. Status ketersediaannya ditampilkan pada aplikasi.
- Jika kombinasi shortcut sedang digunakan aplikasi lain, tombol pada form tetap dapat digunakan.
- Fitur Windows API pada project ini ditujukan untuk lingkungan Windows.
- Penghitungan waktu menggunakan `GetTickCount64` agar didasarkan pada waktu sistem yang berlalu, bukan hanya jumlah pemanggilan event timer.

## Kesimpulan
Project Pertemuan 11 menunjukkan penerapan Windows API pada aplikasi Visual Basic .NET melalui P/Invoke. Implementasinya terlihat pada penggunaan fungsi sistem Windows untuk mengatur jendela, memberikan notifikasi, dan menangani shortcut keyboard. Selain itu, project menggabungkan konsep tersebut dengan komponen Windows Forms untuk menghasilkan aplikasi timer presentasi yang praktis.

---
**Project:** Pertemuan 11 – Demo Windows API  
**Jenis aplikasi:** Windows Forms (Visual Basic .NET)
