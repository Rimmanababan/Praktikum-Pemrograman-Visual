Option Strict On

Public Class FrmInventaris

    Private tabelBuku As DataTable
    Private siap As Boolean = False

    Private Sub FrmInventaris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tabelBuku = New DataTable("Buku")
        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))

        IsiDataAwal()

        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboUrut.Items.AddRange(New Object() {"Urutan awal", "Judul A-Z", "Tahun terbaru", "Stok terbanyak"})
        cboKategori.SelectedIndex = -1
        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0

        bsBuku.DataSource = tabelBuku
        dgvBuku.DataSource = bsBuku
        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("Judul").FillWeight = 180
        dgvBuku.Columns("Penulis").FillWeight = 130
        dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        siap = True
        Tampilkan()
    End Sub

    ' Sepuluh buku contoh sebagai data awal.
    Private Sub IsiDataAwal()
        Dim awal(,) As Object = {
            {"BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 5},
            {"BK0002", "Bumi", "Tere Liye", "Fiksi", 2014, 3},
            {"BK0003", "Negeri 5 Menara", "Ahmad Fuadi", "Fiksi", 2009, 0},
            {"BK0004", "Cantik Itu Luka", "Eka Kurniawan", "Fiksi", 2002, 2},
            {"BK0005", "Atomic Habits", "James Clear", "Nonfiksi", 2018, 6},
            {"BK0006", "Filosofi Teras", "Henry Manampiring", "Nonfiksi", 2018, 4},
            {"BK0007", "Kamus Besar Bahasa Indonesia", "Badan Bahasa", "Referensi", 2016, 2},
            {"BK0008", "Atlas Dunia", "Tim Penyusun", "Referensi", 2019, 0},
            {"BK0009", "Majalah Teknologi", "Tim Redaksi", "Majalah", 2024, 8},
            {"BK0010", "Majalah Pendidikan", "Tim Redaksi", "Majalah", 2025, 3}
        }

        For i As Integer = 0 To awal.GetUpperBound(0)
            tabelBuku.Rows.Add(awal(i, 0), awal(i, 1), awal(i, 2), awal(i, 3), awal(i, 4), awal(i, 5))
        Next
    End Sub

    ' ---------------------------------------------------------------- validasi

    Private Function ValidasiInput() As Boolean
        Dim valid As Boolean = True
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim tahun As Integer
        Dim stok As Integer

        errBuku.Clear()

        If Not KodeBerformatBenar(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode harus BK diikuti 4 angka, contoh BK0011.")
            valid = False
        ElseIf KodeSudahAda(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode buku sudah digunakan.")
            valid = False
        End If

        If txtJudul.Text.Trim() = "" Then
            errBuku.SetError(txtJudul, "Judul wajib diisi.")
            valid = False
        End If

        If txtPenulis.Text.Trim() = "" Then
            errBuku.SetError(txtPenulis, "Penulis wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Pilih kategori buku.")
            valid = False
        End If

        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) OrElse tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus antara 1900 dan tahun ini.")
            valid = False
        End If

        If Not Integer.TryParse(txtStok.Text.Trim(), stok) OrElse stok < 0 Then
            errBuku.SetError(txtStok, "Stok harus bilangan bulat 0 atau lebih.")
            valid = False
        End If

        Return valid
    End Function

    Private Function KodeBerformatBenar(kode As String) As Boolean
        If kode.Length <> 6 OrElse Not kode.StartsWith("BK", StringComparison.Ordinal) Then
            Return False
        End If

        For i As Integer = 2 To 5
            If Not Char.IsDigit(kode(i)) Then
                Return False
            End If
        Next

        Return True
    End Function

    Private Function KodeSudahAda(kode As String) As Boolean
        For Each baris As DataRow In tabelBuku.Rows
            If baris("KodeBuku").ToString() = kode Then
                Return True
            End If
        Next

        Return False
    End Function

    ' ---------------------------------------------------------------- tombol

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then
            MessageBox.Show("Periksa kembali isian yang ditandai.", "Validasi Data",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        tabelBuku.Rows.Add(txtKodeBuku.Text.Trim().ToUpperInvariant(),
                           txtJudul.Text.Trim(),
                           txtPenulis.Text.Trim(),
                           cboKategori.Text,
                           Integer.Parse(txtTahun.Text.Trim()),
                           Integer.Parse(txtStok.Text.Trim()))

        KosongkanInput()
        Tampilkan()

        MessageBox.Show("Buku berhasil ditambahkan.", "Informasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub KosongkanInput()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        txtTahun.Clear()
        txtStok.Clear()
        cboKategori.SelectedIndex = -1
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        KosongkanInput()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

    Private Sub AngkaSaja(sender As Object, e As KeyPressEventArgs) Handles txtTahun.KeyPress, txtStok.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' ---------------------------------------------------------------- filter dan urutan

    ' Karakter khusus pada teks pencarian dilindungi supaya filter tidak error.
    Private Function AmankanFilter(teks As String) As String
        Dim hasil As New System.Text.StringBuilder()

        For Each huruf As Char In teks
            Select Case huruf
                Case "'"c
                    hasil.Append("''")
                Case "["c, "]"c, "*"c, "%"c
                    hasil.Append("[").Append(huruf).Append("]")
                Case Else
                    hasil.Append(huruf)
            End Select
        Next

        Return hasil.ToString()
    End Function

    Private Sub Tampilkan()
        If Not siap Then
            Return
        End If

        Dim syarat As New List(Of String)()
        Dim kata As String = txtCari.Text.Trim()

        If kata <> "" Then
            Dim aman As String = AmankanFilter(kata)
            syarat.Add("(Judul LIKE '%" & aman & "%' OR Penulis LIKE '%" & aman & "%')")
        End If

        If cboFilterKategori.SelectedIndex > 0 Then
            syarat.Add("Kategori = '" & cboFilterKategori.Text.Replace("'", "''") & "'")
        End If

        If chkStokHabis.Checked Then
            syarat.Add("Stok = 0")
        End If

        If syarat.Count > 0 Then
            bsBuku.Filter = String.Join(" AND ", syarat)
        Else
            bsBuku.RemoveFilter()
        End If

        Select Case cboUrut.Text
            Case "Judul A-Z"
                bsBuku.Sort = "Judul ASC"
            Case "Tahun terbaru"
                bsBuku.Sort = "Tahun DESC"
            Case "Stok terbanyak"
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.RemoveSort()
        End Select

        PerbaruiRingkasan()
    End Sub

    Private Sub PerbaruiRingkasan()
        Dim totalStok As Integer = 0

        For Each item As DataRowView In bsBuku.List
            totalStok += CInt(item("Stok"))
        Next

        lblJumlah.Text = "Menampilkan " & bsBuku.Count.ToString() & " dari " & tabelBuku.Rows.Count.ToString() & " buku"
        lblTotalStok.Text = "Total stok: " & totalStok.ToString()
    End Sub

    Private Sub FilterBerubah(sender As Object, e As EventArgs) Handles txtCari.TextChanged, cboFilterKategori.SelectedIndexChanged, cboUrut.SelectedIndexChanged, chkStokHabis.CheckedChanged
        Tampilkan()
    End Sub

End Class
