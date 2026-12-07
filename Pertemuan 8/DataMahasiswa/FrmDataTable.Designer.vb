<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDataTable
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
        lblCari = New Label()
        txtCari = New TextBox()
        btnReset = New Button()
        dgvMahasiswa = New DataGridView()
        lblJumlah = New Label()
        btnTutup = New Button()
        bsMahasiswa = New BindingSource(components)
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(760, 52)
        lblJudul.Text = "DATA DARI DATATABLE"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(40, 83)
        lblCari.Text = "Cari nama atau NIM"
        lblCari.TabIndex = 1
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(180, 80)
        txtCari.Size = New Size(250, 23)
        txtCari.TabIndex = 2
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.FromArgb(217, 119, 6)
        btnReset.ForeColor = Color.White
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.Location = New Point(450, 76)
        btnReset.Size = New Size(110, 32)
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        btnReset.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnReset.FlatAppearance.BorderSize = 0
        btnReset.TabIndex = 3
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
        dgvMahasiswa.Location = New Point(40, 125)
        dgvMahasiswa.Size = New Size(680, 290)
        dgvMahasiswa.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvMahasiswa.TabIndex = 4
        ' 
        ' lblJumlah
        ' 
        lblJumlah.Location = New Point(40, 430)
        lblJumlah.Size = New Size(400, 24)
        lblJumlah.Text = "Menampilkan 0 dari 0 data"
        lblJumlah.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblJumlah.TabIndex = 5
        ' 
        ' btnTutup
        ' 
        btnTutup.BackColor = Color.FromArgb(159, 18, 57)
        btnTutup.ForeColor = Color.White
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.Location = New Point(590, 426)
        btnTutup.Size = New Size(130, 32)
        btnTutup.Text = "Tutup"
        btnTutup.UseVisualStyleBackColor = False
        btnTutup.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnTutup.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.TabIndex = 6
        ' 
        ' bsMahasiswa
        ' 
        ' 
        ' FrmDataTable
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data dari DataTable"
        ClientSize = New Size(760, 500)
        Controls.Add(btnTutup)
        Controls.Add(lblJumlah)
        Controls.Add(dgvMahasiswa)
        Controls.Add(btnReset)
        Controls.Add(txtCari)
        Controls.Add(lblCari)
        Controls.Add(lblJudul)
        Name = "FrmDataTable"
        ResumeLayout(False)
        PerformLayout()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        CType(bsMahasiswa, ComponentModel.ISupportInitialize).EndInit()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents btnTutup As Button
    Friend WithEvents bsMahasiswa As BindingSource

End Class
