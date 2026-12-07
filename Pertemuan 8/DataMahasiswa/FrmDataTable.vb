Option Strict On

Public Class FrmDataTable

    Private tabel As DataTable

    Private Function BuatTabel() As DataTable
        Dim hasil As New DataTable("Mahasiswa")

        hasil.Columns.Add("Nim", GetType(String))
        hasil.Columns.Add("Nama", GetType(String))
        hasil.Columns.Add("Jurusan", GetType(String))
        hasil.Columns.Add("Angkatan", GetType(Integer))
        hasil.Columns.Add("Ipk", GetType(Decimal))

        hasil.Rows.Add("241712005", "Siti Aisyah Lubis", "Teknik Informatika", 2024, 3.62D)
        hasil.Rows.Add("241712018", "Rafi Hutapea", "Sistem Informasi", 2024, 3.40D)
        hasil.Rows.Add("231712009", "Maria Simanjuntak", "Teknik Komputer", 2023, 3.78D)
        hasil.Rows.Add("231712022", "Dedi Harahap", "Teknik Informatika", 2023, 3.15D)
        hasil.Rows.Add("221712004", "Anisa Ritonga", "Manajemen Informatika", 2022, 3.55D)
        hasil.Rows.Add("221712027", "Bagas Panjaitan", "Sistem Informasi", 2022, 2.98D)
        hasil.Rows.Add("241712031", "Natalia Sihombing", "Teknik Komputer", 2024, 3.84D)
        hasil.Rows.Add("231712035", "Yoga Pratama", "Manajemen Informatika", 2023, 3.27D)

        Return hasil
    End Function

    Private Sub FrmDataTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tabel = BuatTabel()
        bsMahasiswa.DataSource = tabel
        dgvMahasiswa.DataSource = bsMahasiswa
        AturKolom()
        PerbaruiJumlah()
    End Sub

    Private Sub AturKolom()
        dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
        dgvMahasiswa.Columns("Ipk").HeaderText = "IPK"
        dgvMahasiswa.Columns("Nama").FillWeight = 180
        dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Format = "N2"
        dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvMahasiswa.Columns("Angkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub PerbaruiJumlah()
        lblJumlah.Text = "Menampilkan " & bsMahasiswa.Count.ToString() & " dari " & tabel.Rows.Count.ToString() & " data"
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Dim kata As String = AmankanTeksFilter(txtCari.Text.Trim())

        If kata = "" Then
            bsMahasiswa.RemoveFilter()
        Else
            bsMahasiswa.Filter = "Nama LIKE '%" & kata & "%' OR Nim LIKE '%" & kata & "%'"
        End If

        PerbaruiJumlah()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtCari.Clear()
        txtCari.Focus()
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
