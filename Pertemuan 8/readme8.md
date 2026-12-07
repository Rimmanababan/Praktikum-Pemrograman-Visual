# Praktikum Pemrograman Visual

## Pertemuan 8 — Data Mahasiswa dan Inventaris Buku

**Nama:** Rimma Nababan  
**NIM:** 241712074  
**Kelas:** KOM B'2

Pertemuan ini berisi dua proyek:

1. [`DataMahasiswa`](DataMahasiswa/): berbagai cara menyimpan dan menampilkan data (array, `List`, `DataTable`) serta pencarian.
2. [`InventarisBuku`](InventarisBuku/): aplikasi inventaris perpustakaan dengan filter, pengurutan, dan ringkasan data.

---

## A. DataMahasiswa

Form utama `FrmUtama` membuka empat form, masing-masing memperlihatkan satu cara mengelola data.

| Form | Sumber data | Yang dipelajari |
|---|---|---|
| `FrmDariArray` | array dua dimensi | mengisi grid baris demi baris dengan nested loop |
| `FrmDariList` | `List(Of Mahasiswa)` | kelas sendiri, `BindingSource`, tambah data dengan validasi |
| `FrmDataTable` | `DataTable` | filter pencarian dengan `BindingSource.Filter` |
| `FrmCariList` | `List(Of Mahasiswa)` | pencarian manual dengan perulangan |

### Kelas Mahasiswa

Satu baris data dibungkus dalam kelas dengan lima properti: `Nim`, `Nama`, `Jurusan`, `Angkatan`, `Ipk`. Karena memakai properti, `DataGridView` dapat membuat kolom secara otomatis dari nama properti tersebut.

### BindingSource

`BindingSource` berada di antara sumber data dan grid. Sumber data bisa diganti atau difilter tanpa mengubah grid.

```vb
bsMahasiswa.DataSource = daftar
dgvMahasiswa.DataSource = bsMahasiswa
```

### Validasi tambah data

`ModValidasi` berisi tiga fungsi kecil: `SemuaDigit` (NIM harus 9 angka), `Kosong`, dan `CobaDesimal` (IPK boleh memakai koma atau titik). Kesalahan ditandai dengan `ErrorProvider`. NIM yang sudah ada ditolak.

### Filter dan karakter khusus

Filter `DataTable` memakai `LIKE`:

```vb
bsMahasiswa.Filter = "Nama LIKE '%" & kata & "%' OR Nim LIKE '%" & kata & "%'"
```

Teks yang diketik pengguna harus diamankan dulu. Tanda kutip tunggal digandakan, dan karakter wildcard (`[`, `]`, `*`, `%`) dibungkus kurung siku. Itu dilakukan oleh `AmankanTeksFilter` di `ModPencarian`. Tanpa ini, mengetik tanda kutip saja bisa membuat filter error.

![Form utama](img/data-mahasiswa-utama.png)

![Data dari List](img/data-mahasiswa-list.png)

---

## B. InventarisBuku

Aplikasi menyimpan data buku di `DataTable` (belum memakai database) dengan kolom:

| Kolom | Tipe | Keterangan |
|---|---|---|
| `KodeBuku` | String | kode unik, format `BK` + 4 angka |
| `Judul` | String | judul buku |
| `Penulis` | String | nama penulis |
| `Kategori` | String | Fiksi, Nonfiksi, Referensi, Majalah |
| `Tahun` | Integer | tahun terbit |
| `Stok` | Integer | jumlah stok |

### Tambah buku

Sebelum ditambahkan, data diperiksa: format dan keunikan kode, judul dan penulis tidak kosong, kategori dipilih, tahun antara 1900 dan tahun berjalan, stok bilangan bulat tidak negatif. Isian yang salah ditandai `ErrorProvider`.

### Pencarian, filter, dan pengurutan

Tiga kontrol dipadukan pada satu prosedur `Tampilkan`. Setiap syarat dikumpulkan dalam `List(Of String)` lalu digabung dengan `AND`:

```vb
If syarat.Count > 0 Then
    bsBuku.Filter = String.Join(" AND ", syarat)
Else
    bsBuku.RemoveFilter()
End If
```

- **Cari**: judul atau penulis mengandung kata kunci.
- **Kategori**: pilihan `Semua` menghapus syarat kategori.
- **Hanya stok habis**: menambah syarat `Stok = 0`.
- **Urutkan**: `Judul A-Z`, `Tahun terbaru`, `Stok terbanyak`, atau urutan awal lewat `bsBuku.Sort`.

### Ringkasan

Setiap kali tampilan berubah, jumlah buku yang tampil dan total stoknya dihitung ulang dari data yang sedang terlihat, bukan dari seluruh tabel.

```vb
For Each item As DataRowView In bsBuku.List
    totalStok += CInt(item("Stok"))
Next
```

Flag `siap` mencegah prosedur filter berjalan sebelum form selesai dimuat, karena mengisi `ComboBox` pada saat `Load` juga memicu event perubahan.


### Kesimpulan

Dari pertemuan 8 saya belajar bahwa satu data dapat disimpan dengan beberapa cara, dan `DataTable` serta `BindingSource` cocok bila data perlu difilter dan diurutkan. Input pencarian harus diamankan, dan beberapa filter bisa digabung dengan mengumpulkannya lebih dulu dalam satu daftar syarat.
