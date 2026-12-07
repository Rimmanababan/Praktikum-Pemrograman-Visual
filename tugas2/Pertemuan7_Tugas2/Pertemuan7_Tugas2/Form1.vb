
Option Strict On

Imports System.IO

Public Class Form1

    Private daftarKode As New List(Of String)
    Private daftarData As New List(Of String)

    ' Mengatur kategori dan status awal.
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        lblStatus.Text = "Jumlah peminjaman: 0"
        btnBersihkan.CausesValidation = False
    End Sub

    ' Memvalidasi semua input.
    Private Function ValidasiInput() As Boolean
        errPinjam.Clear()
        Dim valid As Boolean = True
        Dim lama As Integer
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()

        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Kode harus BK dan 4 angka.")
            valid = False
        ElseIf daftarKode.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            valid = False
        End If

        If txtJudul.Text.Trim() = "" Then
            errPinjam.SetError(txtJudul, "Judul wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Pilih kategori.")
            valid = False
        End If

        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama minimal 3 karakter.")
            valid = False
        End If

        If Not Integer.TryParse(txtLamaPinjam.Text, lama) OrElse lama < 1 OrElse lama > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Isi 1 sampai 14 hari.")
            valid = False
        End If

        Return valid
    End Function

    ' Mencatat peminjaman buku.
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click

        If Not ValidasiInput() Then Return

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()
        Dim lama As Integer

        Integer.TryParse(txtLamaPinjam.Text, lama)

        Dim kembali As String = Date.Today.AddDays(lama).ToString("dd/MM/yyyy")

        Dim data As String = kode & " | " & txtJudul.Text.Trim() &
        " | " & cboKategori.Text & " | " & txtNamaPeminjam.Text.Trim() &
        " | " & lama & " hari | kembali " & kembali

        lstPeminjaman.Items.Add(data)

        daftarKode.Add(kode)

        daftarData.Add(String.Join(";", {
        kode, txtJudul.Text.Trim(), cboKategori.Text,
        txtNamaPeminjam.Text.Trim(), lama.ToString(), kembali
    }))

        lblStatus.Text = "Jumlah peminjaman: " & lstPeminjaman.Items.Count

        BersihkanForm()

    End Sub


    ' Mengosongkan form.
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Tombol bersihkan.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Memvalidasi kode saat fokus berpindah.
    Private Sub txtKodeBuku_Validating(sender As Object, e As ComponentModel.CancelEventArgs) Handles txtKodeBuku.Validating
        Dim kode As String = txtKodeBuku.Text.Trim()

        If kode <> "" AndAlso Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Format BK diikuti 4 angka.")
        Else
            errPinjam.SetError(txtKodeBuku, "")
        End If
    End Sub

    ' Mengekspor data ke CSV.
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If daftarData.Count = 0 Then
            MessageBox.Show("Belum ada data peminjaman.")
            Return
        End If

        Dim lokasi As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "peminjaman.csv")

        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(lokasi, False)
            writer.WriteLine("Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam;Tanggal Kembali")

            For Each data As String In daftarData
                writer.WriteLine(data)
            Next

            MessageBox.Show("Data berhasil diekspor.")

        Catch ex As IOException
            MessageBox.Show("File sedang dibuka. Tutup Excel lalu coba lagi.")

        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Akses ditolak. Periksa izin folder Documents.")

        Finally
            If writer IsNot Nothing Then writer.Close()
        End Try
    End Sub

End Class
