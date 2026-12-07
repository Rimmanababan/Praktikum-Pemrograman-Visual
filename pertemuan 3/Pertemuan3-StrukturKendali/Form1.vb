Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Form load event
    End Sub

    Private Sub txtNilai_TextChanged(sender As Object, e As EventArgs) Handles txtNilai.TextChanged
        ' TextBox text changed event
    End Sub

    Private Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        Dim nilaiUjian As Integer

        ' Validasi apakah input berupa angka
        If Not Integer.TryParse(txtNilai.Text, nilaiUjian) Then
            MessageBox.Show("Masukkan dalam bentuk angka", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNilai.Focus()
            Return
        End If

        ' Validasi rentang nilai 0-100
        If nilaiUjian < 0 OrElse nilaiUjian > 100 Then
            MessageBox.Show("Masukkan nilai 0 - 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNilai.Focus()
            Return
        End If

        ' Struktur kendali untuk menampilkan gambar berdasarkan nilai
        If nilaiUjian <= 50 Then
            picImage.Image = Image.FromFile("Assets\giphy.gif")
            MessageBox.Show("Nilai: " & nilaiUjian & vbCrLf & "Kategori: Kurang", "Hasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ElseIf nilaiUjian <= 75 Then
            picImage.Image = Image.FromFile("Assets\giphy1.webp")
            MessageBox.Show("Nilai: " & nilaiUjian & vbCrLf & "Kategori: Cukup", "Hasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Else
            picImage.Image = Image.FromFile("Assets\giphy2.webp")
            MessageBox.Show("Nilai: " & nilaiUjian & vbCrLf & "Kategori: Baik", "Hasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress
        ' Validasi agar hanya angka yang bisa diinput
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class
