Option Strict On

' Data contoh yang dipakai oleh beberapa form.
Public Module ModDataContoh

    Public Function BuatDaftarMahasiswa() As List(Of Mahasiswa)
        Dim daftar As New List(Of Mahasiswa)

        daftar.Add(New Mahasiswa("241712005", "Siti Aisyah Lubis", "Teknik Informatika", 2024, 3.62D))
        daftar.Add(New Mahasiswa("241712018", "Rafi Hutapea", "Sistem Informasi", 2024, 3.40D))
        daftar.Add(New Mahasiswa("231712009", "Maria Simanjuntak", "Teknik Komputer", 2023, 3.78D))
        daftar.Add(New Mahasiswa("231712022", "Dedi Harahap", "Teknik Informatika", 2023, 3.15D))
        daftar.Add(New Mahasiswa("221712004", "Anisa Ritonga", "Manajemen Informatika", 2022, 3.55D))
        daftar.Add(New Mahasiswa("221712027", "Bagas Panjaitan", "Sistem Informasi", 2022, 2.98D))
        daftar.Add(New Mahasiswa("241712031", "Natalia Sihombing", "Teknik Komputer", 2024, 3.84D))
        daftar.Add(New Mahasiswa("231712035", "Yoga Pratama", "Manajemen Informatika", 2023, 3.27D))

        Return daftar
    End Function

End Module
