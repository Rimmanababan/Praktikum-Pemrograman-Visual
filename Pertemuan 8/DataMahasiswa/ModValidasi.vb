Option Strict On

Imports System.Globalization

Public Module ModValidasi

    ' True jika teks terdiri dari tepat "jumlah" karakter angka.
    Public Function SemuaDigit(teks As String, jumlah As Integer) As Boolean
        If teks Is Nothing OrElse teks.Length <> jumlah Then
            Return False
        End If

        For Each huruf As Char In teks
            If Not Char.IsDigit(huruf) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function Kosong(teks As String) As Boolean
        Return String.IsNullOrWhiteSpace(teks)
    End Function

    ' Menerima angka desimal dengan koma maupun titik, misalnya 3,45 atau 3.45.
    Public Function CobaDesimal(teks As String, ByRef hasil As Decimal) As Boolean
        hasil = 0D

        If String.IsNullOrWhiteSpace(teks) Then
            Return False
        End If

        Dim bersih As String = teks.Trim().Replace(",", ".")

        Return Decimal.TryParse(bersih, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, hasil)
    End Function

End Module
