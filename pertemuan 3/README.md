# Praktikum Pemrograman Visual

## Pertemuan 3 — Struktur Kendali

**Nama:** Rimma Nababan  
**NIM:** 241712074  
**Kelas:** KOM B'2

### Pembahasan

Pertemuan ini membahas operator aritmatika dan struktur kendali `If...ElseIf...Else` pada Visual Basic. Aplikasinya adalah program pengecekan nilai ujian yang menampilkan gambar berbeda sesuai nilai yang dimasukkan.

### 1. Komponen yang Digunakan

| Komponen | Name | Fungsi |
|---|---|---|
| Label | `Label1` | Keterangan "Nilai Ujian:" |
| TextBox | `txtNilai` | Input nilai ujian |
| Button | `btnInput` | Proses input |
| PictureBox | `picImage` | Tampilkan gambar hasil |

### 2. Validasi Input

Program memeriksa apakah input valid menggunakan `Integer.TryParse()` dan membatasi nilai 0-100:

```vb
If Not Integer.TryParse(txtNilai.Text, nilaiUjian) Then
    MessageBox.Show("Masukkan dalam bentuk angka")
    Return
End If

If nilaiUjian < 0 OrElse nilaiUjian > 100 Then
    MessageBox.Show("Masukkan nilai 0 - 100")
    Return
End If
```

### 3. Struktur Kendali If-ElseIf-Else

Berdasarkan nilai yang dimasukkan, program menampilkan gambar berbeda:

```vb
If nilaiUjian <= 50 Then
    picImage.Image = Image.FromFile("Assets\giphy.gif")
ElseIf nilaiUjian <= 75 Then
    picImage.Image = Image.FromFile("Assets\giphy1.webp")
Else
    picImage.Image = Image.FromFile("Assets\giphy2.webp")
End If
```

| Nilai | Gambar yang Ditampilkan | Kategori |
|---|---|---|
| 0 - 50 | giphy.gif | Kurang |
| 51 - 75 | giphy1.webp | Cukup |
| 76 - 100 | giphy2.webp | Baik |

### 4. Event KeyPress

Agar TextBox hanya menerima angka, digunakan event `KeyPress`:

```vb
Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress
    If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
        e.Handled = True
    End If
End Sub
```

### Hasil Praktik

![Tampilan Form](img/form-design.png)
*Tampilan form dengan TextBox, Button, dan PictureBox*

![Hasil Input Nilai 45](img/hasil-nilai-45.png)
*Contoh input nilai 45 (Kategori: Kurang)*

![Hasil Input Nilai 70](img/hasil-nilai-70.png)
*Contoh input nilai 70 (Kategori: Cukup)*

![Hasil Input Nilai 85](img/hasil-nilai-85.png)
*Contoh input nilai 85 (Kategori: Baik)*

### Cara Menjalankan

1. Buka file `Pertemuan3-StrukturKendali.slnx` di Visual Studio 2022
2. Pastikan folder `Assets` berisi 3 file gambar:
   - `giphy.gif` (untuk nilai 0-50)
   - `giphy1.webp` (untuk nilai 51-75)
   - `giphy2.webp` (untuk nilai 76-100)
3. Tekan F5 atau klik tombol Run
4. Masukkan nilai ujian (0-100) pada TextBox
5. Klik tombol "Cek Nilai"

### Kesimpulan

Dari pertemuan ini saya memahami cara menggunakan struktur kendali `If...ElseIf...Else` untuk membuat keputusan dalam program, melakukan validasi input agar data yang diproses sesuai format, dan menampilkan gambar secara dinamis menggunakan `PictureBox` berdasarkan kondisi tertentu.
