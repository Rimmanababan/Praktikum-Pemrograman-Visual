Option Strict On

Public Class FrmDariArray

    ' Array dua dimensi: setiap baris adalah satu mahasiswa, setiap kolom satu atribut.
    Private ReadOnly dataMahasiswa(,) As String = {
        {"241712005", "Siti Aisyah Lubis", "Teknik Informatika", "2024", "3.62"},
        {"241712018", "Rafi Hutapea", "Sistem Informasi", "2024", "3.40"},
        {"231712009", "Maria Simanjuntak", "Teknik Komputer", "2023", "3.78"},
        {"231712022", "Dedi Harahap", "Teknik Informatika", "2023", "3.15"},
        {"221712004", "Anisa Ritonga", "Manajemen Informatika", "2022", "3.55"},
        {"221712027", "Bagas Panjaitan", "Sistem Informasi", "2022", "2.98"},
        {"241712031", "Natalia Sihombing", "Teknik Komputer", "2024", "3.84"},
        {"231712035", "Yoga Pratama", "Manajemen Informatika", "2023", "3.27"}
    }

    Private Sub FrmDariArray_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvMahasiswa.Columns.Add("colNim", "NIM")
        dgvMahasiswa.Columns.Add("colNama", "Nama")
        dgvMahasiswa.Columns.Add("colJurusan", "Jurusan")
        dgvMahasiswa.Columns.Add("colAngkatan", "Angkatan")
        dgvMahasiswa.Columns.Add("colIpk", "IPK")
        dgvMahasiswa.Columns("colNama").FillWeight = 180
        dgvMahasiswa.Columns("colAngkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvMahasiswa.Columns("colIpk").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        dgvMahasiswa.Rows.Clear()

        For i As Integer = 0 To dataMahasiswa.GetUpperBound(0)
            Dim indeks As Integer = dgvMahasiswa.Rows.Add()

            For j As Integer = 0 To dataMahasiswa.GetUpperBound(1)
                dgvMahasiswa.Rows(indeks).Cells(j).Value = dataMahasiswa(i, j)
            Next
        Next

        lblJumlah.Text = "Jumlah data: " & dgvMahasiswa.Rows.Count.ToString()
    End Sub

    Private Sub btnKosongkan_Click(sender As Object, e As EventArgs) Handles btnKosongkan.Click
        dgvMahasiswa.Rows.Clear()
        lblJumlah.Text = "Jumlah data: 0"
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
