<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPeminjaman
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        lblJudul = New Label()
        lblKode = New Label()
        lblJudulBuku = New Label()
        lblKategori = New Label()
        lblPeminjam = New Label()
        lblLama = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        cboKategori = New ComboBox()
        txtNamaPeminjam = New TextBox()
        txtLamaPinjam = New TextBox()
        lblPetunjuk = New Label()
        btnPinjam = New Button()
        btnBersihkan = New Button()
        btnEkspor = New Button()
        lstPeminjaman = New ListBox()
        lblStatus = New Label()
        btnKeluar = New Button()
        errPinjam = New ErrorProvider(components)
        CType(errPinjam, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(640, 52)
        lblJudul.Text = "FORM PEMINJAMAN BUKU"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' lblKode
        ' 
        lblKode.AutoSize = True
        lblKode.Location = New Point(40, 83)
        lblKode.Text = "Kode buku"
        lblKode.TabIndex = 1
        ' 
        ' lblJudulBuku
        ' 
        lblJudulBuku.AutoSize = True
        lblJudulBuku.Location = New Point(40, 123)
        lblJudulBuku.Text = "Judul buku"
        lblJudulBuku.TabIndex = 2
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(40, 163)
        lblKategori.Text = "Kategori"
        lblKategori.TabIndex = 3
        ' 
        ' lblPeminjam
        ' 
        lblPeminjam.AutoSize = True
        lblPeminjam.Location = New Point(40, 203)
        lblPeminjam.Text = "Nama peminjam"
        lblPeminjam.TabIndex = 4
        ' 
        ' lblLama
        ' 
        lblLama.AutoSize = True
        lblLama.Location = New Point(40, 243)
        lblLama.Text = "Lama pinjam (hari)"
        lblLama.TabIndex = 5
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(190, 80)
        txtKodeBuku.Size = New Size(150, 23)
        txtKodeBuku.MaxLength = 6
        txtKodeBuku.TabIndex = 6
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(190, 120)
        txtJudul.Size = New Size(400, 23)
        txtJudul.MaxLength = 100
        txtJudul.TabIndex = 7
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Location = New Point(190, 160)
        cboKategori.Size = New Size(200, 23)
        cboKategori.TabIndex = 8
        ' 
        ' txtNamaPeminjam
        ' 
        txtNamaPeminjam.Location = New Point(190, 200)
        txtNamaPeminjam.Size = New Size(300, 23)
        txtNamaPeminjam.MaxLength = 60
        txtNamaPeminjam.TabIndex = 9
        ' 
        ' txtLamaPinjam
        ' 
        txtLamaPinjam.Location = New Point(190, 240)
        txtLamaPinjam.Size = New Size(80, 23)
        txtLamaPinjam.MaxLength = 2
        txtLamaPinjam.TabIndex = 10
        ' 
        ' lblPetunjuk
        ' 
        lblPetunjuk.Location = New Point(40, 276)
        lblPetunjuk.Size = New Size(560, 20)
        lblPetunjuk.Text = "Format kode: BK diikuti 4 angka, contoh BK0012. Lama pinjam 1 sampai 14 hari."
        lblPetunjuk.ForeColor = Color.FromArgb(71, 85, 105)
        lblPetunjuk.TabIndex = 11
        ' 
        ' btnPinjam
        ' 
        btnPinjam.BackColor = Color.FromArgb(15, 118, 110)
        btnPinjam.ForeColor = Color.White
        btnPinjam.FlatStyle = FlatStyle.Flat
        btnPinjam.Location = New Point(40, 306)
        btnPinjam.Size = New Size(120, 32)
        btnPinjam.Text = "Pinjam"
        btnPinjam.UseVisualStyleBackColor = False
        btnPinjam.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnPinjam.FlatAppearance.BorderSize = 0
        btnPinjam.TabIndex = 12
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.BackColor = Color.FromArgb(217, 119, 6)
        btnBersihkan.ForeColor = Color.White
        btnBersihkan.FlatStyle = FlatStyle.Flat
        btnBersihkan.Location = New Point(175, 306)
        btnBersihkan.Size = New Size(120, 32)
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = False
        btnBersihkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnBersihkan.FlatAppearance.BorderSize = 0
        btnBersihkan.TabIndex = 13
        ' 
        ' btnEkspor
        ' 
        btnEkspor.BackColor = Color.FromArgb(19, 78, 74)
        btnEkspor.ForeColor = Color.White
        btnEkspor.FlatStyle = FlatStyle.Flat
        btnEkspor.Location = New Point(310, 306)
        btnEkspor.Size = New Size(120, 32)
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = False
        btnEkspor.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnEkspor.FlatAppearance.BorderSize = 0
        btnEkspor.TabIndex = 14
        ' 
        ' lstPeminjaman
        ' 
        lstPeminjaman.FormattingEnabled = True
        lstPeminjaman.ItemHeight = 15
        lstPeminjaman.HorizontalScrollbar = True
        lstPeminjaman.Location = New Point(40, 356)
        lstPeminjaman.Size = New Size(560, 150)
        lstPeminjaman.BorderStyle = BorderStyle.FixedSingle
        lstPeminjaman.TabIndex = 15
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(40, 518)
        lblStatus.Size = New Size(350, 24)
        lblStatus.Text = "Jumlah peminjaman: 0"
        lblStatus.TabIndex = 16
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(159, 18, 57)
        btnKeluar.ForeColor = Color.White
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Location = New Point(480, 512)
        btnKeluar.Size = New Size(120, 32)
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        btnKeluar.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.TabIndex = 17
        ' 
        ' errPinjam
        ' 
        errPinjam.ContainerControl = Me
        ' 
        ' FormPeminjaman
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Text = "Pertemuan 7 - Peminjaman Buku"
        ClientSize = New Size(640, 560)
        Controls.Add(btnKeluar)
        Controls.Add(lblStatus)
        Controls.Add(lstPeminjaman)
        Controls.Add(btnEkspor)
        Controls.Add(btnBersihkan)
        Controls.Add(btnPinjam)
        Controls.Add(lblPetunjuk)
        Controls.Add(txtLamaPinjam)
        Controls.Add(txtNamaPeminjam)
        Controls.Add(cboKategori)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblLama)
        Controls.Add(lblPeminjam)
        Controls.Add(lblKategori)
        Controls.Add(lblJudulBuku)
        Controls.Add(lblKode)
        Controls.Add(lblJudul)
        Name = "FormPeminjaman"
        ResumeLayout(False)
        PerformLayout()
        CType(errPinjam, ComponentModel.ISupportInitialize).EndInit()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKode As Label
    Friend WithEvents lblJudulBuku As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblPeminjam As Label
    Friend WithEvents lblLama As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents txtNamaPeminjam As TextBox
    Friend WithEvents txtLamaPinjam As TextBox
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents btnPinjam As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnEkspor As Button
    Friend WithEvents lstPeminjaman As ListBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnKeluar As Button
    Friend WithEvents errPinjam As ErrorProvider

End Class
