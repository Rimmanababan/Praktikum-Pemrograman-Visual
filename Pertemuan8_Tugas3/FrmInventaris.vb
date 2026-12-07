
Option Strict On

Imports System.Data
Imports System.Collections.Generic
Imports System.Text.RegularExpressions

Public Class FrmInventaris

    Private tabelBuku As DataTable

    ' Menyiapkan data awal dan tampilan inventaris.
    Private Sub FrmInventaris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tabelBuku = New DataTable("tabelBuku")

        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))

        tabelBuku.Rows.Add("BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 8)
        tabelBuku.Rows.Add("BK0002", "Bumi Manusia", "Pramoedya A. Toer", "Fiksi", 1980, 0)
        tabelBuku.Rows.Add("BK0003", "Filosofi Teras", "Henry Manampiring", "Nonfiksi", 2018, 5)
        tabelBuku.Rows.Add("BK0004", "Kamus Bahasa Indonesia", "Tim Bahasa", "Referensi", 2020, 3)
        tabelBuku.Rows.Add("BK0005", "Majalah Sains Nusantara", "Redaksi Sains", "Majalah", 2024, 0)
        tabelBuku.Rows.Add("BK0006", "Manfaat Cahaya", "Ahmad Fauzi", "Nonfiksi", 2019, 4)
        tabelBuku.Rows.Add("BK0007", "Negeri 5 Menara", "Ahmad Fuadi", "Fiksi", 2009, 6)
        tabelBuku.Rows.Add("BK0008", "Atlas Indonesia", "Tim Kartografi", "Referensi", 2022, 2)
        tabelBuku.Rows.Add("BK0009", "Menjelajah Taman Kita", "Redaksi Taman", "Majalah", 2023, 7)
        tabelBuku.Rows.Add("BK0010", "Sejarah Nusantara", "Dewi Lestari", "Nonfiksi", 2021, 0)
        tabelBuku.Rows.Add("BK0011", "Ronggeng Dukuh Paruk", "Ahmad Tohari", "Fiksi", 2003, 4)

        ' Mengisi pilihan kategori.
        cboKategori.Items.Clear()
        cboKategori.Items.AddRange(New Object() {
            "Fiksi", "Nonfiksi", "Referensi", "Majalah"
        })

        cboFilterKategori.Items.Clear()
        cboFilterKategori.Items.AddRange(New Object() {
            "Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"
        })

        cboUrut.Items.Clear()
        cboUrut.Items.AddRange(New Object() {
            "Urutan awal", "Judul A-Z", "Tahun terbaru", "Stok terbanyak"
        })

        cboKategori.SelectedIndex = -1
        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0

        ' Mengatur tampilan DataGridView.
        dgvBuku.ReadOnly = True
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.MultiSelect = False
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.RowHeadersVisible = False

        ' Menghubungkan tabel melalui DefaultView dan BindingSource.
        bsBuku.DataSource = tabelBuku.DefaultView
        dgvBuku.DataSource = bsBuku

        ' Merapikan judul, lebar, dan perataan kolom.
        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("Judul").FillWeight = 180
        dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns("Stok").DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter

        TerapkanFilterDanUrutan()
    End Sub

    ' Memvalidasi seluruh input buku.
    Private Function ValidasiInput() As Boolean
        errBuku.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim penulis As String = txtPenulis.Text.Trim()
        Dim tahun As Integer
        Dim stok As Integer
        Dim valid As Boolean = True

        If Not Regex.IsMatch(kode, "^BK\d{4}$") Then
            errBuku.SetError(txtKodeBuku, "Kode harus BK diikuti 4 digit.")
            valid = False
        Else
            For Each baris As DataRow In tabelBuku.Rows
                If String.Equals(baris("KodeBuku").ToString(), kode,
                                 StringComparison.OrdinalIgnoreCase) Then
                    errBuku.SetError(txtKodeBuku, "Kode buku sudah terdaftar.")
                    valid = False
                    Exit For
                End If
            Next
        End If

        If judul = "" Then
            errBuku.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        If penulis = "" Then
            errBuku.SetError(txtPenulis, "Penulis wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Pilih kategori buku.")
            valid = False
        End If

        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) Then
            errBuku.SetError(txtTahun, "Tahun harus berupa bilangan bulat.")
            valid = False
        ElseIf tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus 1900 sampai tahun ini.")
            valid = False
        End If

        If Not Integer.TryParse(txtStok.Text.Trim(), stok) Then
            errBuku.SetError(txtStok, "Stok harus berupa bilangan bulat.")
            valid = False
        ElseIf stok < 0 Then
            errBuku.SetError(txtStok, "Stok tidak boleh negatif.")
            valid = False
        End If

        Return valid
    End Function

    ' Menambahkan buku baru setelah semua input valid.
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then
            MessageBox.Show("Periksa kembali isian yang ditandai.",
                            "Validasi", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        tabelBuku.Rows.Add(
            txtKodeBuku.Text.Trim().ToUpperInvariant(),
            txtJudul.Text.Trim(),
            txtPenulis.Text.Trim(),
            cboKategori.SelectedItem.ToString(),
            Integer.Parse(txtTahun.Text.Trim()),
            Integer.Parse(txtStok.Text.Trim()))

        TerapkanFilterDanUrutan()
        BersihkanInput()

        MessageBox.Show("Buku berhasil ditambahkan.",
                        "Informasi", MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub

    ' Mengosongkan input dan pesan validasi.
    Private Sub BersihkanInput()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        cboKategori.SelectedIndex = -1
        txtTahun.Clear()
        txtStok.Clear()
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Menjalankan tombol Bersihkan.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanInput()
    End Sub

    ' Mengamankan karakter khusus dalam kata pencarian.
    Private Function AmankanPencarian(teks As String) As String
        Return teks.Replace("'", "''").
                    Replace("[", "[[]").
                    Replace("]", "[]]").
                    Replace("%", "[%]").
                    Replace("*", "[*]")
    End Function

    ' Menerapkan pencarian gabungan dan pengurutan data.
    Private Sub TerapkanFilterDanUrutan()
        If tabelBuku Is Nothing OrElse bsBuku.DataSource Is Nothing Then Return

        Dim syarat As New List(Of String)
        Dim kata As String = txtCari.Text.Trim()

        If kata <> "" Then
            kata = AmankanPencarian(kata)
            syarat.Add("(Judul LIKE '%" & kata &
                       "%' OR Penulis LIKE '%" & kata & "%')")
        End If

        If cboFilterKategori.SelectedIndex > 0 Then
            Dim kategori As String =
                cboFilterKategori.SelectedItem.ToString().Replace("'", "''")
            syarat.Add("Kategori = '" & kategori & "'")
        End If

        If chkStokHabis.Checked Then
            syarat.Add("Stok = 0")
        End If

        ' Filter dan Sort diterapkan pada DataView melalui BindingSource.
        bsBuku.Filter = String.Join(" AND ", syarat)

        Select Case cboUrut.Text
            Case "Judul A-Z"
                bsBuku.Sort = "Judul ASC"
            Case "Tahun terbaru"
                bsBuku.Sort = "Tahun DESC"
            Case "Stok terbanyak"
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.Sort = "KodeBuku ASC"
        End Select

        PerbaruiRingkasan()
    End Sub

    ' Menghitung jumlah buku dan total stok yang tampil.
    Private Sub PerbaruiRingkasan()
        Dim jumlah As Integer = 0
        Dim totalStok As Integer = 0

        For Each baris As DataGridViewRow In dgvBuku.Rows
            If Not baris.IsNewRow AndAlso baris.Visible Then
                jumlah += 1
                totalStok += CInt(baris.Cells("Stok").Value)
            End If
        Next

        lblJumlah.Text = "Menampilkan " & jumlah.ToString() &
                         " dari " & tabelBuku.Rows.Count.ToString() & " buku"
        lblTotalStok.Text = "Total stok yang tampil: " & totalStok.ToString()
    End Sub

    ' Memperbarui hasil ketika teks pencarian berubah.
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TerapkanFilterDanUrutan()
    End Sub

    ' Memperbarui hasil ketika kategori filter berubah.
    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        TerapkanFilterDanUrutan()
    End Sub

    ' Memperbarui hasil ketika urutan buku berubah.
    Private Sub cboUrut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUrut.SelectedIndexChanged
        TerapkanFilterDanUrutan()
    End Sub

    ' Memperbarui hasil ketika pilihan stok habis berubah.
    Private Sub chkStokHabis_CheckedChanged(sender As Object, e As EventArgs) Handles chkStokHabis.CheckedChanged
        TerapkanFilterDanUrutan()
    End Sub

End Class
