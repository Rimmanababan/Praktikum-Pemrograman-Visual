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
        components = New ComponentModel.Container()
        lblJudulForm = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtPenulis = New TextBox()
        lblKodeBuku = New Label()
        lblJudulBuku = New Label()
        lblPenulis = New Label()
        cboKategori = New ComboBox()
        lblKategori = New Label()
        lblTahunTerbit = New Label()
        lblStok = New Label()
        lblCari = New Label()
        txtStok = New TextBox()
        txtTahun = New TextBox()
        btnTambah = New Button()
        txtCari = New TextBox()
        btnBersihkan = New Button()
        lblFilterKategori = New Label()
        cboFilterKategori = New ComboBox()
        dgvBuku = New DataGridView()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        bsBuku = New BindingSource(components)
        errBuku = New ErrorProvider(components)
        chkStokHabis = New CheckBox()
        lblUrutkanBuku = New Label()
        cboUrut = New ComboBox()
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(23, 30)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(354, 32)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(37, 123)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(355, 31)
        txtKodeBuku.TabIndex = 1
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(37, 207)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(355, 31)
        txtJudul.TabIndex = 2
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(37, 291)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(355, 31)
        txtPenulis.TabIndex = 3
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(30, 93)
        lblKodeBuku.Name = "lblKodeBuku"
        lblKodeBuku.Size = New Size(97, 25)
        lblKodeBuku.TabIndex = 4
        lblKodeBuku.Text = "Kode Buku"
        ' 
        ' lblJudulBuku
        ' 
        lblJudulBuku.AutoSize = True
        lblJudulBuku.Location = New Point(34, 180)
        lblJudulBuku.Name = "lblJudulBuku"
        lblJudulBuku.Size = New Size(97, 25)
        lblJudulBuku.TabIndex = 5
        lblJudulBuku.Text = "Judul Buku"
        ' 
        ' lblPenulis
        ' 
        lblPenulis.AutoSize = True
        lblPenulis.Location = New Point(35, 263)
        lblPenulis.Name = "lblPenulis"
        lblPenulis.Size = New Size(66, 25)
        lblPenulis.TabIndex = 6
        lblPenulis.Text = "Penulis"
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(37, 379)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(355, 33)
        cboKategori.TabIndex = 7
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(35, 341)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(78, 25)
        lblKategori.TabIndex = 8
        lblKategori.Text = "Kategori"
        ' 
        ' lblTahunTerbit
        ' 
        lblTahunTerbit.AutoSize = True
        lblTahunTerbit.Location = New Point(31, 435)
        lblTahunTerbit.Name = "lblTahunTerbit"
        lblTahunTerbit.Size = New Size(106, 25)
        lblTahunTerbit.TabIndex = 9
        lblTahunTerbit.Text = "Tahun Terbit"
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(32, 512)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(47, 25)
        lblStok.TabIndex = 10
        lblStok.Text = "Stok"
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(500, 93)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(149, 25)
        lblCari.TabIndex = 11
        lblCari.Text = "Cari Judul/Penulis"
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(37, 540)
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(355, 31)
        txtStok.TabIndex = 12
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(37, 463)
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(355, 31)
        txtTahun.TabIndex = 13
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(35, 597)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(171, 34)
        btnTambah.TabIndex = 14
        btnTambah.Text = "Tambah Buku"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(500, 121)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(629, 31)
        txtCari.TabIndex = 15
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Location = New Point(256, 597)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(136, 34)
        btnBersihkan.TabIndex = 16
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' lblFilterKategori
        ' 
        lblFilterKategori.AutoSize = True
        lblFilterKategori.Location = New Point(500, 159)
        lblFilterKategori.Name = "lblFilterKategori"
        lblFilterKategori.Size = New Size(121, 25)
        lblFilterKategori.TabIndex = 17
        lblFilterKategori.Text = "Filter Kategori"
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboFilterKategori.Location = New Point(500, 203)
        cboFilterKategori.Name = "cboFilterKategori"
        cboFilterKategori.Size = New Size(230, 33)
        cboFilterKategori.TabIndex = 18
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Location = New Point(500, 245)
        dgvBuku.MultiSelect = False
        dgvBuku.Name = "dgvBuku"
        dgvBuku.ReadOnly = True
        dgvBuku.RowHeadersVisible = False
        dgvBuku.RowHeadersWidth = 62
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.ShowEditingIcon = False
        dgvBuku.Size = New Size(629, 292)
        dgvBuku.TabIndex = 19
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(501, 567)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(229, 25)
        lblJumlah.TabIndex = 20
        lblJumlah.Text = "Menampilkan 0 dari 0 buku"
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.AutoSize = True
        lblTotalStok.Location = New Point(500, 602)
        lblTotalStok.Name = "lblTotalStok"
        lblTotalStok.Size = New Size(206, 25)
        lblTotalStok.TabIndex = 21
        lblTotalStok.Text = "Total stok yang tampil: 0"
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' chkStokHabis
        ' 
        chkStokHabis.AutoSize = True
        chkStokHabis.Location = New Point(754, 205)
        chkStokHabis.Name = "chkStokHabis"
        chkStokHabis.Size = New Size(174, 29)
        chkStokHabis.TabIndex = 22
        chkStokHabis.Text = "Hanya stok habis"
        chkStokHabis.UseVisualStyleBackColor = True
        ' 
        ' lblUrutkanBuku
        ' 
        lblUrutkanBuku.AutoSize = True
        lblUrutkanBuku.Location = New Point(934, 159)
        lblUrutkanBuku.Name = "lblUrutkanBuku"
        lblUrutkanBuku.Size = New Size(118, 25)
        lblUrutkanBuku.TabIndex = 23
        lblUrutkanBuku.Text = "Urutkan Buku"
        ' 
        ' cboUrut
        ' 
        cboUrut.DropDownStyle = ComboBoxStyle.DropDownList
        cboUrut.FormattingEnabled = True
        cboUrut.Items.AddRange(New Object() {"Urutan awal", "Judul A-Z", "Tahun terbaru", "Stok terbanyak"})
        cboUrut.Location = New Point(934, 203)
        cboUrut.Name = "cboUrut"
        cboUrut.Size = New Size(195, 33)
        cboUrut.TabIndex = 24
        ' 
        ' FrmInventaris
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1178, 664)
        Controls.Add(cboUrut)
        Controls.Add(lblUrutkanBuku)
        Controls.Add(chkStokHabis)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(dgvBuku)
        Controls.Add(cboFilterKategori)
        Controls.Add(lblFilterKategori)
        Controls.Add(btnBersihkan)
        Controls.Add(txtCari)
        Controls.Add(btnTambah)
        Controls.Add(txtTahun)
        Controls.Add(txtStok)
        Controls.Add(lblCari)
        Controls.Add(lblStok)
        Controls.Add(lblTahunTerbit)
        Controls.Add(lblKategori)
        Controls.Add(cboKategori)
        Controls.Add(lblPenulis)
        Controls.Add(lblJudulBuku)
        Controls.Add(lblKodeBuku)
        Controls.Add(txtPenulis)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmInventaris"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventaris Buku Perpustakaan"
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudulBuku As Label
    Friend WithEvents lblPenulis As Label
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblTahunTerbit As Label
    Friend WithEvents lblStok As Label
    Friend WithEvents lblCari As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents lblFilterKategori As Label
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents bsBuku As BindingSource
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents chkStokHabis As CheckBox
    Friend WithEvents cboUrut As ComboBox
    Friend WithEvents lblUrutkanBuku As Label

End Class
