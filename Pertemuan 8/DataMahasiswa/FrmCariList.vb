Option Strict On

Public Class FrmCariList

    Private semua As List(Of Mahasiswa)

    Private Sub FrmCariList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        semua = BuatDaftarMahasiswa()
        bsMahasiswa.DataSource = semua
        dgvMahasiswa.DataSource = bsMahasiswa
        dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
        dgvMahasiswa.Columns("Ipk").HeaderText = "IPK"
        dgvMahasiswa.Columns("Nama").FillWeight = 180
        dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Format = "N2"
        lblJumlah.Text = "Menampilkan " & semua.Count.ToString() & " dari " & semua.Count.ToString() & " data"
    End Sub

    ' Pencarian manual: setiap data diperiksa dengan perulangan, lalu hasilnya dipasang ulang ke grid.
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Dim kata As String = txtCari.Text.Trim().ToLower()
        Dim hasil As New List(Of Mahasiswa)

        For Each mhs As Mahasiswa In semua
            If mhs.Nama.ToLower().Contains(kata) OrElse mhs.Nim.Contains(kata) Then
                hasil.Add(mhs)
            End If
        Next

        bsMahasiswa.DataSource = hasil
        lblJumlah.Text = "Menampilkan " & hasil.Count.ToString() & " dari " & semua.Count.ToString() & " data"
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
