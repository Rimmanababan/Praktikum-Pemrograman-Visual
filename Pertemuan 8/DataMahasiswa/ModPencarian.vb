Option Strict On

Public Module ModPencarian

    ' Melindungi teks pencarian agar aman dipakai pada filter BindingSource (operator LIKE).
    Public Function AmankanTeksFilter(teks As String) As String
        Dim hasil As New System.Text.StringBuilder()

        For Each huruf As Char In teks
            Select Case huruf
                Case "'"c
                    hasil.Append("''")
                Case "["c, "]"c, "*"c, "%"c
                    hasil.Append("[").Append(huruf).Append("]")
                Case Else
                    hasil.Append(huruf)
            End Select
        Next

        Return hasil.ToString()
    End Function

End Module
