<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDariArray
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
        btnTampilkan = New Button()
        btnKosongkan = New Button()
        dgvMahasiswa = New DataGridView()
        lblJumlah = New Label()
        btnTutup = New Button()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(760, 52)
        lblJudul.Text = "DATA DARI ARRAY"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' btnTampilkan
        ' 
        btnTampilkan.BackColor = Color.FromArgb(15, 118, 110)
        btnTampilkan.ForeColor = Color.White
        btnTampilkan.FlatStyle = FlatStyle.Flat
        btnTampilkan.Location = New Point(40, 72)
        btnTampilkan.Size = New Size(130, 32)
        btnTampilkan.Text = "Tampilkan"
        btnTampilkan.UseVisualStyleBackColor = False
        btnTampilkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTampilkan.FlatAppearance.BorderSize = 0
        btnTampilkan.TabIndex = 1
        ' 
        ' btnKosongkan
        ' 
        btnKosongkan.BackColor = Color.FromArgb(217, 119, 6)
        btnKosongkan.ForeColor = Color.White
        btnKosongkan.FlatStyle = FlatStyle.Flat
        btnKosongkan.Location = New Point(185, 72)
        btnKosongkan.Size = New Size(130, 32)
        btnKosongkan.Text = "Kosongkan"
        btnKosongkan.UseVisualStyleBackColor = False
        btnKosongkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKosongkan.FlatAppearance.BorderSize = 0
        btnKosongkan.TabIndex = 2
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
        dgvMahasiswa.Location = New Point(40, 122)
        dgvMahasiswa.Size = New Size(680, 290)
        dgvMahasiswa.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvMahasiswa.TabIndex = 3
        ' 
        ' lblJumlah
        ' 
        lblJumlah.Location = New Point(40, 424)
        lblJumlah.Size = New Size(300, 24)
        lblJumlah.Text = "Jumlah data: 0"
        lblJumlah.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblJumlah.TabIndex = 4
        ' 
        ' btnTutup
        ' 
        btnTutup.BackColor = Color.FromArgb(159, 18, 57)
        btnTutup.ForeColor = Color.White
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.Location = New Point(590, 420)
        btnTutup.Size = New Size(130, 32)
        btnTutup.Text = "Tutup"
        btnTutup.UseVisualStyleBackColor = False
        btnTutup.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTutup.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.TabIndex = 5
        ' 
        ' FrmDariArray
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data dari Array"
        ClientSize = New Size(760, 470)
        Controls.Add(btnTutup)
        Controls.Add(lblJumlah)
        Controls.Add(dgvMahasiswa)
        Controls.Add(btnKosongkan)
        Controls.Add(btnTampilkan)
        Controls.Add(lblJudul)
        Name = "FrmDariArray"
        ResumeLayout(False)
        PerformLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents btnTampilkan As Button
    Friend WithEvents btnKosongkan As Button
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents btnTutup As Button

End Class
