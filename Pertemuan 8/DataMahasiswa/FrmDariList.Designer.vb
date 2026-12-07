<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDariList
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
        lblNim = New Label()
        lblNama = New Label()
        lblJurusan = New Label()
        lblAngkatan = New Label()
        lblIpk = New Label()
        txtNim = New TextBox()
        txtNama = New TextBox()
        cboJurusan = New ComboBox()
        txtAngkatan = New TextBox()
        txtIpk = New TextBox()
        btnTambah = New Button()
        dgvMahasiswa = New DataGridView()
        lblJumlah = New Label()
        btnTutup = New Button()
        bsMahasiswa = New BindingSource(components)
        errInput = New ErrorProvider(components)
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        CType(errInput, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(800, 52)
        lblJudul.Text = "DATA DARI LIST"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Location = New Point(40, 83)
        lblNim.Text = "NIM (9 digit)"
        lblNim.TabIndex = 1
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(40, 123)
        lblNama.Text = "Nama"
        lblNama.TabIndex = 2
        ' 
        ' lblJurusan
        ' 
        lblJurusan.AutoSize = True
        lblJurusan.Location = New Point(40, 163)
        lblJurusan.Text = "Jurusan"
        lblJurusan.TabIndex = 3
        ' 
        ' lblAngkatan
        ' 
        lblAngkatan.AutoSize = True
        lblAngkatan.Location = New Point(440, 83)
        lblAngkatan.Text = "Angkatan"
        lblAngkatan.TabIndex = 4
        ' 
        ' lblIpk
        ' 
        lblIpk.AutoSize = True
        lblIpk.Location = New Point(440, 123)
        lblIpk.Text = "IPK"
        lblIpk.TabIndex = 5
        ' 
        ' txtNim
        ' 
        txtNim.Location = New Point(140, 80)
        txtNim.Size = New Size(150, 23)
        txtNim.MaxLength = 9
        txtNim.TabIndex = 6
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(140, 120)
        txtNama.Size = New Size(260, 23)
        txtNama.TabIndex = 7
        ' 
        ' cboJurusan
        ' 
        cboJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cboJurusan.FormattingEnabled = True
        cboJurusan.Location = New Point(140, 160)
        cboJurusan.Size = New Size(260, 23)
        cboJurusan.TabIndex = 8
        ' 
        ' txtAngkatan
        ' 
        txtAngkatan.Location = New Point(530, 80)
        txtAngkatan.Size = New Size(80, 23)
        txtAngkatan.MaxLength = 4
        txtAngkatan.TabIndex = 9
        ' 
        ' txtIpk
        ' 
        txtIpk.Location = New Point(530, 120)
        txtIpk.Size = New Size(80, 23)
        txtIpk.MaxLength = 4
        txtIpk.TabIndex = 10
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.FromArgb(15, 118, 110)
        btnTambah.ForeColor = Color.White
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.Location = New Point(640, 76)
        btnTambah.Size = New Size(120, 32)
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        btnTambah.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTambah.FlatAppearance.BorderSize = 0
        btnTambah.TabIndex = 11
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.AllowUserToAddRows = False
        dgvMahasiswa.AllowUserToDeleteRows = False
        dgvMahasiswa.ReadOnly = True
        dgvMahasiswa.BackgroundColor = Color.White
        dgvMahasiswa.BorderStyle = BorderStyle.FixedSingle
        dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMahasiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMahasiswa.RowHeadersVisible = False
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(40, 215)
        dgvMahasiswa.Size = New Size(720, 320)
        dgvMahasiswa.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvMahasiswa.TabIndex = 12
        ' 
        ' lblJumlah
        ' 
        lblJumlah.Location = New Point(40, 550)
        lblJumlah.Size = New Size(300, 24)
        lblJumlah.Text = "Jumlah data: 0"
        lblJumlah.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblJumlah.TabIndex = 13
        ' 
        ' btnTutup
        ' 
        btnTutup.BackColor = Color.FromArgb(159, 18, 57)
        btnTutup.ForeColor = Color.White
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.Location = New Point(630, 545)
        btnTutup.Size = New Size(130, 32)
        btnTutup.Text = "Tutup"
        btnTutup.UseVisualStyleBackColor = False
        btnTutup.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTutup.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.TabIndex = 14
        ' 
        ' bsMahasiswa
        ' 
        ' 
        ' errInput
        ' 
        errInput.ContainerControl = Me
        ' 
        ' FrmDariList
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data dari List"
        ClientSize = New Size(800, 600)
        Controls.Add(btnTutup)
        Controls.Add(lblJumlah)
        Controls.Add(dgvMahasiswa)
        Controls.Add(btnTambah)
        Controls.Add(txtIpk)
        Controls.Add(txtAngkatan)
        Controls.Add(cboJurusan)
        Controls.Add(txtNama)
        Controls.Add(txtNim)
        Controls.Add(lblIpk)
        Controls.Add(lblAngkatan)
        Controls.Add(lblJurusan)
        Controls.Add(lblNama)
        Controls.Add(lblNim)
        Controls.Add(lblJudul)
        Name = "FrmDariList"
        ResumeLayout(False)
        PerformLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        CType(bsMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        CType(errInput, ComponentModel.ISupportInitialize).EndInit()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNim As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblJurusan As Label
    Friend WithEvents lblAngkatan As Label
    Friend WithEvents lblIpk As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents cboJurusan As ComboBox
    Friend WithEvents txtAngkatan As TextBox
    Friend WithEvents txtIpk As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents btnTutup As Button
    Friend WithEvents bsMahasiswa As BindingSource
    Friend WithEvents errInput As ErrorProvider

End Class
