Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblBeratLaundry.Click

    End Sub


    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        Dim berat As Double
        Dim hargaPerKg As Double
        Dim harga As Double
        Dim diskon As Double
        Dim total As Double

        ' Cek input berat
        If Not Double.TryParse(txtBerat.Text, berat) Then
            MessageBox.Show("Masukkan berat laundry dengan benar!")
            Exit Sub
        End If

        ' Menentukan harga per kg
        If berat <= 5 Then
            hargaPerKg = 7000
        Else
            hargaPerKg = 6000
        End If

        ' Menghitung harga
        harga = berat * hargaPerKg

        ' Menentukan diskon
        If cmbMember.Text = "Member" Then

            If berat >= 8 Then
                diskon = harga * 0.15
            Else
                diskon = harga * 0.1
            End If

        Else
            diskon = 0
        End If

        ' Menghitung total
        total = harga - diskon

        ' Menampilkan hasil
        txtHarga.Text = "Rp " & harga.ToString("N0")
        txtDiskon.Text = "Rp " & diskon.ToString("N0")
        txtTotal.Text = "Rp " & total.ToString("N0")
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtBerat.Clear()
        txtHarga.Clear()
        txtDiskon.Clear()
        txtTotal.Clear()

        cmbMember.SelectedIndex = -1
    End Sub
End Class
