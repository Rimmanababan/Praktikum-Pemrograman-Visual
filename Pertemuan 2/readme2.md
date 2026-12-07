# Praktikum Pemrograman Visual

## Pertemuan 2 — Komponen Visual

**Nama:** Rimma Nababan
**NIM:** 241712074
**Kelas:** KOM B'2

### Pembahasan

Pada pertemuan ini, dibuat form profil mahasiswa sederhana menggunakan tiga komponen Windows Forms, yaitu Label, TextBox, dan Button. Setiap komponen memiliki fungsi masing-masing untuk menampilkan keterangan, memasukkan data, dan menjalankan perintah.



### 1. Label

Label berfungsi untuk menampilkan teks atau keterangan pada form. Pada aplikasi ini, Label digunakan untuk memberikan keterangan Nama, NIM, dan Kom.

### 2. TextBox

TextBox digunakan untuk memasukkan data mahasiswa. Setiap TextBox memiliki nama (Name) agar mudah dipanggil dalam kode program.

| Komponen         | Name           |
| ---------------- | -------------- |
| TextBox nama     | `txtNama`      |
| TextBox NIM      | `txtNim`       |
| TextBox kom      | `txtKom`       |
| Button tampilkan | `btnTampilkan` |
| Button hapus     | `btnHapus`     |
| Button keluar    | `btnKeluar`    |

### 3. Button dan Event Click

Button berfungsi menjalankan perintah ketika diklik. Event Click digunakan untuk menentukan tindakan yang dilakukan oleh setiap tombol.

**Tombol Tampilkan**

Menampilkan data mahasiswa yang sudah diisi ke dalam MessageBox.

```vb
MessageBox.Show("Nama: " & txtNama.Text & vbCrLf &
                "NIM: " & txtNim.Text & vbCrLf &
                "Kom: " & txtKom.Text,
                "Profil Mahasiswa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
```

**Tombol Hapus**

Mengosongkan semua kolom isian dan mengembalikan kursor ke kolom Nama.

```vb
txtNama.Clear()
txtNim.Clear()
txtKom.Clear()
txtNama.Focus()
```

**Tombol Keluar**

Menutup form aplikasi.

```vb
Me.Close()
```

### Kesimpulan

Form profil mahasiswa dibuat menggunakan Label, TextBox, dan Button. Setiap tombol memiliki fungsi berbeda, yaitu menampilkan data, menghapus isian, dan menutup aplikasi.
