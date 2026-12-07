Option Strict On

Public Class FrmProfil

    ' Menampilkan isi ketiga TextBox dalam satu kotak pesan.
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MessageBox.Show("Nama: " & txtNama.Text & vbCrLf &
                        "NIM: " & txtNim.Text & vbCrLf &
                        "Kom: " & txtKom.Text,
                        "Profil Mahasiswa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
    End Sub

    ' Mengosongkan isian supaya form bisa dipakai lagi.
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        txtNama.Clear()
        txtNim.Clear()
        txtKom.Clear()
        txtNama.Focus()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

End Class
