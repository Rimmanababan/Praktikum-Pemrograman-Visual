<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblPenminjaman = New Label()
        txtKodeBuku = New TextBox()
        Label1 = New Label()
        lblJudul = New Label()
        lblKategori = New Label()
        lblNamaPenminjaman = New Label()
        txtJudul = New TextBox()
        txtNamaPeminjam = New TextBox()
        lblLamaPinjam = New Label()
        txtLamaPinjam = New TextBox()
        cboKategori = New ComboBox()
        btnPinjam = New Button()
        btnBersihkan = New Button()
        btnEkspor = New Button()
        lblStatus = New Label()
        lstPeminjaman = New ListBox()
        errPinjam = New ErrorProvider(components)
        CType(errPinjam, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblPenminjaman
        ' 
        lblPenminjaman.AutoSize = True
        lblPenminjaman.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPenminjaman.Location = New Point(43, 34)
        lblPenminjaman.Name = "lblPenminjaman"
        lblPenminjaman.Size = New Size(220, 32)
        lblPenminjaman.TabIndex = 0
        lblPenminjaman.Text = "Peminjaman Buku"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(53, 111)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(224, 31)
        txtKodeBuku.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(47, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(97, 25)
        Label1.TabIndex = 2
        Label1.Text = "Kode Buku"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(51, 156)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(97, 25)
        lblJudul.TabIndex = 3
        lblJudul.Text = "Judul Buku"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblKategori.Location = New Point(51, 219)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(78, 25)
        lblKategori.TabIndex = 4
        lblKategori.Text = "Kategori"
        ' 
        ' lblNamaPenminjaman
        ' 
        lblNamaPenminjaman.AutoSize = True
        lblNamaPenminjaman.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblNamaPenminjaman.Location = New Point(51, 285)
        lblNamaPenminjaman.Name = "lblNamaPenminjaman"
        lblNamaPenminjaman.Size = New Size(141, 25)
        lblNamaPenminjaman.TabIndex = 5
        lblNamaPenminjaman.Text = "Nama Peminjam"
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(53, 184)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(224, 31)
        txtJudul.TabIndex = 6
        ' 
        ' txtNamaPeminjam
        ' 
        txtNamaPeminjam.Location = New Point(53, 312)
        txtNamaPeminjam.Name = "txtNamaPeminjam"
        txtNamaPeminjam.Size = New Size(224, 31)
        txtNamaPeminjam.TabIndex = 7
        ' 
        ' lblLamaPinjam
        ' 
        lblLamaPinjam.AutoSize = True
        lblLamaPinjam.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLamaPinjam.Location = New Point(51, 347)
        lblLamaPinjam.Name = "lblLamaPinjam"
        lblLamaPinjam.Size = New Size(112, 25)
        lblLamaPinjam.TabIndex = 8
        lblLamaPinjam.Text = "Lama Pinjam"
        ' 
        ' txtLamaPinjam
        ' 
        txtLamaPinjam.Location = New Point(53, 377)
        txtLamaPinjam.Name = "txtLamaPinjam"
        txtLamaPinjam.Size = New Size(224, 31)
        txtLamaPinjam.TabIndex = 9
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi ", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(53, 247)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(224, 33)
        cboKategori.TabIndex = 10
        ' 
        ' btnPinjam
        ' 
        btnPinjam.Location = New Point(53, 445)
        btnPinjam.Name = "btnPinjam"
        btnPinjam.Size = New Size(112, 34)
        btnPinjam.TabIndex = 11
        btnPinjam.Text = "Pinjam"
        btnPinjam.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Location = New Point(220, 445)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(112, 34)
        btnBersihkan.TabIndex = 12
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Location = New Point(393, 445)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(112, 34)
        btnEkspor.TabIndex = 13
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatus.Location = New Point(0, 521)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(189, 25)
        lblStatus.TabIndex = 14
        lblStatus.Text = "Jumlah peminjaman: 0"
        ' 
        ' lstPeminjaman
        ' 
        lstPeminjaman.FormattingEnabled = True
        lstPeminjaman.HorizontalScrollbar = True
        lstPeminjaman.Location = New Point(301, 111)
        lstPeminjaman.Name = "lstPeminjaman"
        lstPeminjaman.Size = New Size(555, 304)
        lstPeminjaman.TabIndex = 16
        ' 
        ' errPinjam
        ' 
        errPinjam.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(958, 545)
        Controls.Add(lstPeminjaman)
        Controls.Add(lblStatus)
        Controls.Add(btnEkspor)
        Controls.Add(btnBersihkan)
        Controls.Add(btnPinjam)
        Controls.Add(cboKategori)
        Controls.Add(txtLamaPinjam)
        Controls.Add(lblLamaPinjam)
        Controls.Add(txtNamaPeminjam)
        Controls.Add(txtJudul)
        Controls.Add(lblNamaPenminjaman)
        Controls.Add(lblKategori)
        Controls.Add(lblJudul)
        Controls.Add(Label1)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblPenminjaman)
        Name = "Form1"
        Text = "Form1"
        CType(errPinjam, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPenminjaman As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblNamaPenminjaman As Label
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtNamaPeminjam As TextBox
    Friend WithEvents lblLamaPinjam As Label
    Friend WithEvents txtLamaPinjam As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents btnPinjam As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnEkspor As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lstPeminjaman As ListBox
    Friend WithEvents errPinjam As ErrorProvider

End Class
