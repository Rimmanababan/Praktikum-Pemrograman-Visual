# Praktikum Pemrograman Visual

## Pertemuan 5 — Fungsi, Array, dan Modul

**Nama:** Rimma Nababan  
**NIM:** 241712074  
**Kelas:** KOM B'2

### Tujuan

Mempelajari `Sub` dan `Function`, array satu dan dua dimensi, serta cara mengelompokkan kode ke dalam `Module`.



### 1. Sub dan Function

Keduanya adalah blok kode yang bisa dipanggil berulang. Bedanya, `Function` mengembalikan nilai, sedangkan `Sub` tidak.

```vb
Public Sub TampilkanPesan(nama As String)
    MessageBox.Show("Halo, " & nama & "!")
End Sub

Public Function Luas(panjang As Integer, lebar As Integer) As Integer
    Return panjang * lebar
End Function
```

### 2. Array

Array menyimpan banyak nilai bertipe sama. Indeksnya dimulai dari 0.

```vb
Public nilai() As Integer = {55, 62, 70, 78, 85, 92}
```

`nilai(0)` bernilai 55 dan `nilai.Length` bernilai 6, jadi indeks terakhir adalah `nilai.Length - 1`.

### 3. Array dua dimensi

Array dua dimensi seperti tabel dengan baris dan kolom. Pembacaannya memakai dua perulangan bersarang dan `GetUpperBound` untuk batas tiap dimensi.

```vb
Public nilai2D(,) As Integer = {
    {60, 65, 70},
    {72, 78, 81},
    {85, 88, 94}
}
```

`nilai2D(1, 2)` mengambil baris kedua kolom ketiga, yaitu 81.

### 4. Module

`Module` adalah tempat kode yang bisa dipakai dari seluruh form tanpa membuat objek. Proyek ini dibagi dua:

- `ModFungsi.vb`: `TampilkanPesan`, `Luas`, `Keliling`, `RataRata`, `Tertinggi`.
- `ModArray.vb`: data array `nilai` dan `nilai2D`.

Form `FrmArray` hanya mengatur tampilan dan memanggil isi module.

### Praktik

Form memiliki empat bagian:

1. **Hitung**: membaca panjang dan lebar, lalu menampilkan luas dan keliling lewat `Function`.
2. **Sapa**: memanggil `Sub TampilkanPesan` dengan nama yang diketik.
3. **Array 1 Dimensi**: menampilkan isi `nilai` dengan `For`, serta rata-rata dan nilai tertinggi.
4. **Array 2 Dimensi**: menampilkan matriks baris demi baris dengan nested loop.

Cuplikan pembacaan array dua dimensi:

```vb
For baris As Integer = 0 To nilai2D.GetUpperBound(0)
    Dim teksBaris As String = "Baris " & (baris + 1).ToString() & " :"

    For kolom As Integer = 0 To nilai2D.GetUpperBound(1)
        teksBaris &= "  " & nilai2D(baris, kolom).ToString()
    Next

    lstHasil.Items.Add(teksBaris)
Next
```


### Kesimpulan

Fungsi membuat perhitungan bisa dipakai ulang, array memudahkan penyimpanan banyak data, dan module menjaga form tetap rapi karena logika dan data dipisahkan dari tampilan.
