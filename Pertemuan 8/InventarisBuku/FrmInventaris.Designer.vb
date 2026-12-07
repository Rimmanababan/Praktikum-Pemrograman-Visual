<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventaris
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
        lblJudulForm = New Label()
        lblKodeBuku = New Label()
        lblJudul = New Label()
        lblPenulis = New Label()
        lblKategori = New Label()
        lblTahun = New Label()
        lblStok = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtPenulis = New TextBox()
        cboKategori = New ComboBox()
        txtTahun = New TextBox()
        txtStok = New TextBox()
        btnTambah = New Button()
        btnBersihkan = New Button()
        lblGaris = New Label()
        lblPencarian = New Label()
        txtCari = New TextBox()
        lblFilterKategori = New Label()
        cboFilterKategori = New ComboBox()
        lblUrutkan = New Label()
        cboUrut = New ComboBox()
        chkStokHabis = New CheckBox()
        dgvBuku = New DataGridView()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        btnKeluar = New Button()
        errBuku = New ErrorProvider(components)
        bsBuku = New BindingSource(components)
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.BackColor = Color.FromArgb(15, 118, 110)
        lblJudulForm.ForeColor = Color.White
        lblJudulForm.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudulForm.Location = New Point(0, 0)
        lblJudulForm.Size = New Size(900, 52)
        lblJudulForm.Text = "INVENTARIS BUKU PERPUSTAKAAN"
        lblJudulForm.TextAlign = ContentAlignment.MiddleCenter
        lblJudulForm.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudulForm.TabIndex = 0
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(40, 83)
        lblKodeBuku.Text = "Kode buku"
        lblKodeBuku.TabIndex = 1
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(40, 123)
        lblJudul.Text = "Judul"
        lblJudul.TabIndex = 2
        ' 
        ' lblPenulis
        ' 
        lblPenulis.AutoSize = True
        lblPenulis.Location = New Point(40, 163)
        lblPenulis.Text = "Penulis"
        lblPenulis.TabIndex = 3
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(470, 83)
        lblKategori.Text = "Kategori"
        lblKategori.TabIndex = 4
        ' 
        ' lblTahun
        ' 
        lblTahun.AutoSize = True
        lblTahun.Location = New Point(470, 123)
        lblTahun.Text = "Tahun terbit"
        lblTahun.TabIndex = 5
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(470, 163)
        lblStok.Text = "Stok"
        lblStok.TabIndex = 6
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(130, 80)
        txtKodeBuku.Size = New Size(120, 23)
        txtKodeBuku.MaxLength = 6
        txtKodeBuku.TabIndex = 7
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(130, 120)
        txtJudul.Size = New Size(300, 23)
        txtJudul.MaxLength = 100
        txtJudul.TabIndex = 8
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(130, 160)
        txtPenulis.Size = New Size(300, 23)
        txtPenulis.MaxLength = 100
        txtPenulis.TabIndex = 9
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Location = New Point(570, 80)
        cboKategori.Size = New Size(150, 23)
        cboKategori.TabIndex = 10
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(570, 120)
        txtTahun.Size = New Size(80, 23)
        txtTahun.MaxLength = 4
        txtTahun.TabIndex = 11
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(570, 160)
        txtStok.Size = New Size(80, 23)
        txtStok.MaxLength = 5
        txtStok.TabIndex = 12
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.FromArgb(15, 118, 110)
        btnTambah.ForeColor = Color.White
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.Location = New Point(750, 76)
        btnTambah.Size = New Size(110, 32)
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        btnTambah.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTambah.FlatAppearance.BorderSize = 0
        btnTambah.TabIndex = 13
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.BackColor = Color.FromArgb(217, 119, 6)
        btnBersihkan.ForeColor = Color.White
        btnBersihkan.FlatStyle = FlatStyle.Flat
        btnBersihkan.Location = New Point(750, 116)
        btnBersihkan.Size = New Size(110, 32)
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = False
        btnBersihkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnBersihkan.FlatAppearance.BorderSize = 0
        btnBersihkan.TabIndex = 14
        ' 
        ' lblGaris
        ' 
        lblGaris.AutoSize = False
        lblGaris.BackColor = Color.FromArgb(204, 232, 228)
        lblGaris.Location = New Point(40, 203)
        lblGaris.Size = New Size(820, 2)
        lblGaris.TabIndex = 15
        ' 
        ' lblPencarian
        ' 
        lblPencarian.AutoSize = True
        lblPencarian.Location = New Point(40, 223)
        lblPencarian.Text = "Cari judul/penulis"
        lblPencarian.TabIndex = 16
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(165, 220)
        txtCari.Size = New Size(190, 23)
        txtCari.TabIndex = 17
        ' 
        ' lblFilterKategori
        ' 
        lblFilterKategori.AutoSize = True
        lblFilterKategori.Location = New Point(375, 223)
        lblFilterKategori.Text = "Kategori"
        lblFilterKategori.TabIndex = 18
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Location = New Point(440, 220)
        cboFilterKategori.Size = New Size(130, 23)
        cboFilterKategori.TabIndex = 19
        ' 
        ' lblUrutkan
        ' 
        lblUrutkan.AutoSize = True
        lblUrutkan.Location = New Point(590, 223)
        lblUrutkan.Text = "Urutkan"
        lblUrutkan.TabIndex = 20
        ' 
        ' cboUrut
        ' 
        cboUrut.DropDownStyle = ComboBoxStyle.DropDownList
        cboUrut.FormattingEnabled = True
        cboUrut.Location = New Point(650, 220)
        cboUrut.Size = New Size(140, 23)
        cboUrut.TabIndex = 21
        ' 
        ' chkStokHabis
        ' 
        chkStokHabis.AutoSize = True
        chkStokHabis.Location = New Point(40, 255)
        chkStokHabis.Text = "Hanya tampilkan stok habis"
        chkStokHabis.TabIndex = 22
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.AllowUserToDeleteRows = False
        dgvBuku.ReadOnly = True
        dgvBuku.BackgroundColor = Color.White
        dgvBuku.BorderStyle = BorderStyle.FixedSingle
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.RowHeadersVisible = False
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Location = New Point(40, 290)
        dgvBuku.Size = New Size(820, 280)
        dgvBuku.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvBuku.TabIndex = 23
        ' 
        ' lblJumlah
        ' 
        lblJumlah.Location = New Point(40, 585)
        lblJumlah.Size = New Size(300, 24)
        lblJumlah.Text = "Menampilkan 0 dari 0 buku"
        lblJumlah.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblJumlah.TabIndex = 24
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.Location = New Point(360, 585)
        lblTotalStok.Size = New Size(200, 24)
        lblTotalStok.Text = "Total stok: 0"
        lblTotalStok.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblTotalStok.TabIndex = 25
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(159, 18, 57)
        btnKeluar.ForeColor = Color.White
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Location = New Point(730, 580)
        btnKeluar.Size = New Size(130, 32)
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        btnKeluar.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKeluar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.TabIndex = 26
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' bsBuku
        ' 
        ' 
        ' FrmInventaris
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Pertemuan 8 - Inventaris Buku"
        ClientSize = New Size(900, 640)
        Controls.Add(btnKeluar)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(dgvBuku)
        Controls.Add(chkStokHabis)
        Controls.Add(cboUrut)
        Controls.Add(lblUrutkan)
        Controls.Add(cboFilterKategori)
        Controls.Add(lblFilterKategori)
        Controls.Add(txtCari)
        Controls.Add(lblPencarian)
        Controls.Add(lblGaris)
        Controls.Add(btnBersihkan)
        Controls.Add(btnTambah)
        Controls.Add(txtStok)
        Controls.Add(txtTahun)
        Controls.Add(cboKategori)
        Controls.Add(txtPenulis)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblStok)
        Controls.Add(lblTahun)
        Controls.Add(lblKategori)
        Controls.Add(lblPenulis)
        Controls.Add(lblJudul)
        Controls.Add(lblKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmInventaris"
        ResumeLayout(False)
        PerformLayout()
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblPenulis As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblTahun As Label
    Friend WithEvents lblStok As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents lblGaris As Label
    Friend WithEvents lblPencarian As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterKategori As Label
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents lblUrutkan As Label
    Friend WithEvents cboUrut As ComboBox
    Friend WithEvents chkStokHabis As CheckBox
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents btnKeluar As Button
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents bsBuku As BindingSource

End Class
