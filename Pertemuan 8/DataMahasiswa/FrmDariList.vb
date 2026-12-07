Option Strict On

Public Class FrmDariList

    Private ReadOnly daftar As New List(Of Mahasiswa)

    Private Sub FrmDariList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboJurusan.Items.AddRange(New Object() {"Teknik Informatika", "Sistem Informasi", "Teknik Komputer", "Manajemen Informatika"})
        cboJurusan.SelectedIndex = -1

        ' Empat data awal dimasukkan langsung ke List.
        daftar.Add(New Mahasiswa("241712005", "Siti Aisyah Lubis", "Teknik Informatika", 2024, 3.62D))
        daftar.Add(New Mahasiswa("241712018", "Rafi Hutapea", "Sistem Informasi", 2024, 3.40D))
        daftar.Add(New Mahasiswa("231712009", "Maria Simanjuntak", "Teknik Komputer", 2023, 3.78D))
        daftar.Add(New Mahasiswa("231712022", "Dedi Harahap", "Teknik Informatika", 2023, 3.15D))

        bsMahasiswa.DataSource = daftar
        dgvMahasiswa.DataSource = bsMahasiswa
        dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
        dgvMahasiswa.Columns("Ipk").HeaderText = "IPK"
        dgvMahasiswa.Columns("Nama").FillWeight = 180
        dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Format = "N2"

        PerbaruiJumlah()
    End Sub

    Private Sub PerbaruiJumlah()
        lblJumlah.Text = "Jumlah data: " & bsMahasiswa.Count.ToString()
    End Sub

    Private Function ValidasiInput() As Boolean
        Dim valid As Boolean = True
        Dim angkatan As Integer
        Dim ipk As Decimal

        errInput.Clear()

        If Not SemuaDigit(txtNim.Text, 9) Then
            errInput.SetError(txtNim, "NIM harus terdiri dari 9 digit angka.")
            valid = False
        Else
            For Each mhs As Mahasiswa In daftar
                If mhs.Nim = txtNim.Text Then
                    errInput.SetError(txtNim, "NIM sudah terdaftar.")
                    valid = False
                    Exit For
                End If
            Next
        End If

        If Kosong(txtNama.Text) Then
            errInput.SetError(txtNama, "Nama wajib diisi.")
            valid = False
        End If

        If cboJurusan.SelectedIndex = -1 Then
            errInput.SetError(cboJurusan, "Pilih jurusan terlebih dahulu.")
            valid = False
        End If

        If Not Integer.TryParse(txtAngkatan.Text, angkatan) OrElse angkatan < 2015 OrElse angkatan > Date.Today.Year Then
            errInput.SetError(txtAngkatan, "Angkatan harus antara 2015 dan tahun ini.")
            valid = False
        End If

        If Not CobaDesimal(txtIpk.Text, ipk) OrElse ipk < 0D OrElse ipk > 4D Then
            errInput.SetError(txtIpk, "IPK harus berupa angka 0 sampai 4.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim ipk As Decimal
        CobaDesimal(txtIpk.Text, ipk)

        bsMahasiswa.Add(New Mahasiswa(txtNim.Text, txtNama.Text.Trim(), cboJurusan.Text,
                                      Integer.Parse(txtAngkatan.Text), ipk))

        PerbaruiJumlah()
        KosongkanInput()
    End Sub

    Private Sub KosongkanInput()
        txtNim.Clear()
        txtNama.Clear()
        cboJurusan.SelectedIndex = -1
        txtAngkatan.Clear()
        txtIpk.Clear()
        errInput.Clear()
        txtNim.Focus()
    End Sub

    Private Sub AngkaSaja(sender As Object, e As KeyPressEventArgs) Handles txtNim.KeyPress, txtAngkatan.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
