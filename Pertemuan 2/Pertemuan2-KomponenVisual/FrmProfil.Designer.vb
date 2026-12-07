<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProfil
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
        lblJudul = New Label()
        lblNama = New Label()
        lblNim = New Label()
        lblKom = New Label()
        txtNama = New TextBox()
        txtNim = New TextBox()
        txtKom = New TextBox()
        btnTampilkan = New Button()
        btnHapus = New Button()
        btnKeluar = New Button()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(500, 52)
        lblJudul.Text = "PROFIL MAHASISWA"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(40, 93)
        lblNama.Text = "Nama"
        lblNama.TabIndex = 1
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Location = New Point(40, 143)
        lblNim.Text = "NIM"
        lblNim.TabIndex = 2
        ' 
        ' lblKom
        ' 
        lblKom.AutoSize = True
        lblKom.Location = New Point(40, 193)
        lblKom.Text = "Kom"
        lblKom.TabIndex = 3
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(120, 90)
        txtNama.Size = New Size(340, 23)
        txtNama.TabIndex = 4
        ' 
        ' txtNim
        ' 
        txtNim.Location = New Point(120, 140)
        txtNim.Size = New Size(340, 23)
        txtNim.TabIndex = 5
        ' 
        ' txtKom
        ' 
        txtKom.Location = New Point(120, 190)
        txtKom.Size = New Size(340, 23)
        txtKom.TabIndex = 6
        ' 
        ' btnTampilkan
        ' 
        btnTampilkan.BackColor = Color.FromArgb(15, 118, 110)
        btnTampilkan.ForeColor = Color.White
        btnTampilkan.FlatStyle = FlatStyle.Flat
        btnTampilkan.Location = New Point(40, 250)
        btnTampilkan.Size = New Size(130, 32)
        btnTampilkan.Text = "Tampilkan"
        btnTampilkan.UseVisualStyleBackColor = False
        btnTampilkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTampilkan.FlatAppearance.BorderSize = 0
        btnTampilkan.TabIndex = 7
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.FromArgb(217, 119, 6)
        btnHapus.ForeColor = Color.White
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.Location = New Point(185, 250)
        btnHapus.Size = New Size(130, 32)
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        btnHapus.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.TabIndex = 8
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(159, 18, 57)
        btnKeluar.ForeColor = Color.White
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Location = New Point(330, 250)
        btnKeluar.Size = New Size(130, 32)
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        btnKeluar.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.TabIndex = 9
        ' 
        ' FrmProfil
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Text = "Profil Mahasiswa"
        ClientSize = New Size(500, 340)
        Controls.Add(btnKeluar)
        Controls.Add(btnHapus)
        Controls.Add(btnTampilkan)
        Controls.Add(txtKom)
        Controls.Add(txtNim)
        Controls.Add(txtNama)
        Controls.Add(lblKom)
        Controls.Add(lblNim)
        Controls.Add(lblNama)
        Controls.Add(lblJudul)
        Name = "FrmProfil"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblNim As Label
    Friend WithEvents lblKom As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNim As TextBox
    Friend WithEvents txtKom As TextBox
    Friend WithEvents btnTampilkan As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnKeluar As Button

End Class
