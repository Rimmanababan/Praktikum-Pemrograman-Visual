
Option Strict On

Module ModuleKodeBuku

    ' Memeriksa format kode buku.
    Public Function KodeBukuValid(kode As String) As Boolean
        kode = kode.Trim().ToUpper()

        If kode.Length <> 6 OrElse Not kode.StartsWith("BK") Then Return False

        For Each huruf As Char In kode.Substring(2)
            If Not Char.IsDigit(huruf) Then Return False
        Next

        Return True
    End Function

End Module
