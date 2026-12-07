Option Strict On

Module ModulValidasi

    ' Kode buku valid jika berbentuk "BK" lalu empat angka, misalnya BK0012.
    Public Function KodeBukuValid(kode As String) As Boolean
        kode = kode.Trim().ToUpperInvariant()

        If kode.Length <> 6 Then
            Return False
        End If

        If Not kode.StartsWith("BK", StringComparison.Ordinal) Then
            Return False
        End If

        For i As Integer = 2 To 5
            If Not Char.IsDigit(kode(i)) Then
                Return False
            End If
        Next

        Return True
    End Function

End Module
