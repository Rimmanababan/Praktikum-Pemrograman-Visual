<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUtama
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
        lblKet = New Label()
        btnDariArray = New Button()
        btnDariList = New Button()
        btnDataTable = New Button()
        btnCariList = New Button()
        btnKeluar = New Button()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.FromArgb(15, 118, 110)
        lblJudul.ForeColor = Color.White
        lblJudul.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblJudul.Location = New Point(0, 0)
        lblJudul.Size = New Size(420, 52)
        lblJudul.Text = "DATA MAHASISWA"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblJudul.TabIndex = 0
        ' 
        ' lblKet
        ' 
        lblKet.Location = New Point(40, 72)
        lblKet.Size = New Size(340, 22)
        lblKet.Text = "Pilih cara menampilkan data"
        lblKet.ForeColor = Color.FromArgb(71, 85, 105)
        lblKet.TextAlign = ContentAlignment.MiddleCenter
        lblKet.TabIndex = 1
        ' 
        ' btnDariArray
        ' 
        btnDariArray.BackColor = Color.FromArgb(15, 118, 110)
        btnDariArray.ForeColor = Color.White
        btnDariArray.FlatStyle = FlatStyle.Flat
        btnDariArray.Location = New Point(70, 110)
        btnDariArray.Size = New Size(280, 40)
        btnDariArray.Text = "Dari Array"
        btnDariArray.UseVisualStyleBackColor = False
        btnDariArray.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnDariArray.FlatAppearance.BorderSize = 0
        btnDariArray.TabIndex = 2
        ' 
        ' btnDariList
        ' 
        btnDariList.BackColor = Color.FromArgb(15, 118, 110)
        btnDariList.ForeColor = Color.White
        btnDariList.FlatStyle = FlatStyle.Flat
        btnDariList.Location = New Point(70, 165)
        btnDariList.Size = New Size(280, 40)
        btnDariList.Text = "Dari List (Of Mahasiswa)"
        btnDariList.UseVisualStyleBackColor = False
        btnDariList.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnDariList.FlatAppearance.BorderSize = 0
        btnDariList.TabIndex = 3
        ' 
        ' btnDataTable
        ' 
        btnDataTable.BackColor = Color.FromArgb(15, 118, 110)
        btnDataTable.ForeColor = Color.White
        btnDataTable.FlatStyle = FlatStyle.Flat
        btnDataTable.Location = New Point(70, 220)
        btnDataTable.Size = New Size(280, 40)
        btnDataTable.Text = "Dari DataTable + Filter"
        btnDataTable.UseVisualStyleBackColor = False
        btnDataTable.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnDataTable.FlatAppearance.BorderSize = 0
        btnDataTable.TabIndex = 4
        ' 
        ' btnCariList
        ' 
        btnCariList.BackColor = Color.FromArgb(15, 118, 110)
        btnCariList.ForeColor = Color.White
        btnCariList.FlatStyle = FlatStyle.Flat
        btnCariList.Location = New Point(70, 275)
        btnCariList.Size = New Size(280, 40)
        btnCariList.Text = "Pencarian pada List"
        btnCariList.UseVisualStyleBackColor = False
        btnCariList.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnCariList.FlatAppearance.BorderSize = 0
        btnCariList.TabIndex = 5
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.FromArgb(159, 18, 57)
        btnKeluar.ForeColor = Color.White
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Location = New Point(140, 332)
        btnKeluar.Size = New Size(140, 32)
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        btnKeluar.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.TabIndex = 6
        ' 
        ' FrmUtama
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(238, 246, 245)
        ForeColor = Color.FromArgb(30, 41, 59)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Text = "Pertemuan 8 - Data Mahasiswa"
        ClientSize = New Size(420, 380)
        Controls.Add(btnKeluar)
        Controls.Add(btnCariList)
        Controls.Add(btnDataTable)
        Controls.Add(btnDariList)
        Controls.Add(btnDariArray)
        Controls.Add(lblKet)
        Controls.Add(lblJudul)
        Name = "FrmUtama"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKet As Label
    Friend WithEvents btnDariArray As Button
    Friend WithEvents btnDariList As Button
    Friend WithEvents btnDataTable As Button
    Friend WithEvents btnCariList As Button
    Friend WithEvents btnKeluar As Button

End Class
