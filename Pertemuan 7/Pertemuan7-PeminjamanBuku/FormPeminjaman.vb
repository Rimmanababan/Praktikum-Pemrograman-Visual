Option Strict On

Imports System.IO
Imports System.Text

Public Class FormPeminjaman

    Private Const PesanKode As String = "Kode harus BK diikuti 4 angka, contoh BK0012."

    ' Kode buku yang sedang dipinjam, dipakai untuk mencegah peminjaman ganda.
    Private ReadOnly kodeDipinjam As New List(Of String)()

    ' Seluruh data peminjaman, dipakai saat ekspor ke CSV.
    Private ReadOnly dataPinjam As New List(Of String())()

    Private Sub FormPeminjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.SelectedIndex = -1
        PerbaruiStatus()
    End Sub

    Private Sub PerbaruiStatus()
        lblStatus.Text = "Jumlah peminjaman: " & dataPinjam.Count.ToString()
    End Sub

    ' Memeriksa semua isian. Setiap kesalahan ditandai dengan ErrorProvider.
    Private Function ValidasiInput() As Boolean
        Dim valid As Boolean = True
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim lama As Integer

        errPinjam.Clear()

        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, PesanKode)
            valid = False
        ElseIf kodeDipinjam.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku dengan kode ini sedang dipinjam.")
            valid = False
        End If

        If txtJudul.Text.Trim() = "" Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Pilih salah satu kategori.")
            valid = False
        End If

        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama peminjam minimal 3 karakter.")
            valid = False
        End If

        If Not Integer.TryParse(txtLamaPinjam.Text.Trim(), lama) OrElse lama < 1 OrElse lama > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus bilangan bulat 1 sampai 14.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim kategori As String = cboKategori.Text
        Dim nama As String = txtNamaPeminjam.Text.Trim()
        Dim lama As Integer = Integer.Parse(txtLamaPinjam.Text.Trim())
        Dim kembali As String = Date.Today.AddDays(lama).ToString("dd/MM/yyyy")

        kodeDipinjam.Add(kode)
        dataPinjam.Add(New String() {kode, judul, kategori, nama, lama.ToString(), kembali})

        lstPeminjaman.Items.Add(kode & " | " & judul & " | " & kategori & " | " & nama &
                                " | " & lama.ToString() & " hari | kembali " & kembali)

        PerbaruiStatus()
        KosongkanForm()
    End Sub

    Private Sub KosongkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        KosongkanForm()
    End Sub

    ' Pemeriksaan cepat saat pengguna berpindah dari kolom kode buku.
    Private Sub txtKodeBuku_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtKodeBuku.Validating
        Dim kode As String = txtKodeBuku.Text.Trim()

        If kode <> "" AndAlso Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, PesanKode)
        Else
            errPinjam.SetError(txtKodeBuku, "")
        End If
    End Sub

    Private Sub txtLamaPinjam_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLamaPinjam.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Kolom yang mengandung titik koma atau tanda kutip dibungkus tanda kutip ganda.
    Private Function KolomCsv(nilai As String) As String
        If nilai.Contains(";") OrElse nilai.Contains("""") OrElse nilai.Contains(vbCr) OrElse nilai.Contains(vbLf) Then
            Return """" & nilai.Replace("""", """""") & """"
        End If

        Return nilai
    End Function

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If dataPinjam.Count = 0 Then
            MessageBox.Show("Belum ada data peminjaman untuk diekspor.", "Ekspor CSV",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim lokasi As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "peminjaman.csv")

        Try
            Using penulis As New StreamWriter(lokasi, False, New UTF8Encoding(True))
                penulis.WriteLine("Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam (hari);Tanggal Kembali")

                For Each baris As String() In dataPinjam
                    Dim kolom As New List(Of String)()

                    For Each nilai As String In baris
                        kolom.Add(KolomCsv(nilai))
                    Next

                    penulis.WriteLine(String.Join(";", kolom))
                Next
            End Using

            MessageBox.Show("Data berhasil diekspor ke:" & vbCrLf & lokasi, "Ekspor CSV",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As IOException
            MessageBox.Show("File tidak dapat ditulis. Jika peminjaman.csv sedang dibuka di Excel, tutup dulu lalu coba lagi.",
                            "Ekspor gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Akses ditolak. Periksa izin pada folder Documents.",
                            "Ekspor gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

End Class
