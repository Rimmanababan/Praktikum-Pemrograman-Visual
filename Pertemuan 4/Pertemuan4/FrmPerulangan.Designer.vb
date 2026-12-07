<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPerulangan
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
        btnInput = New Button()
        lblNilaiAwal = New Label()
        lblNilaiAkhir = New Label()
        txtNilaiAwal = New TextBox()
        txtNilaiAkhir = New TextBox()
        lstHasil = New ListBox()
        SuspendLayout()
        ' 
        ' btnInput
        ' 
        btnInput.BackColor = SystemColors.ActiveCaption
        btnInput.Location = New Point(407, 165)
        btnInput.Name = "btnInput"
        btnInput.Size = New Size(112, 53)
        btnInput.TabIndex = 0
        btnInput.Text = "Input"
        btnInput.UseVisualStyleBackColor = False
        ' 
        ' lblNilaiAwal
        ' 
        lblNilaiAwal.AutoSize = True
        lblNilaiAwal.Location = New Point(323, 41)
        lblNilaiAwal.Name = "lblNilaiAwal"
        lblNilaiAwal.Size = New Size(98, 25)
        lblNilaiAwal.TabIndex = 2
        lblNilaiAwal.Text = "Nilai Awal :"
        ' 
        ' lblNilaiAkhir
        ' 
        lblNilaiAkhir.AutoSize = True
        lblNilaiAkhir.Location = New Point(323, 101)
        lblNilaiAkhir.Name = "lblNilaiAkhir"
        lblNilaiAkhir.Size = New Size(96, 25)
        lblNilaiAkhir.TabIndex = 3
        lblNilaiAkhir.Text = "Nilai Akhir:"
        ' 
        ' txtNilaiAwal
        ' 
        txtNilaiAwal.Font = New Font("Swis721 BlkCn BT", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNilaiAwal.ForeColor = SystemColors.MenuHighlight
        txtNilaiAwal.Location = New Point(427, 41)
        txtNilaiAwal.Name = "txtNilaiAwal"
        txtNilaiAwal.Size = New Size(150, 29)
        txtNilaiAwal.TabIndex = 4
        ' 
        ' txtNilaiAkhir
        ' 
        txtNilaiAkhir.Font = New Font("Swis721 BlkCn BT", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNilaiAkhir.ForeColor = SystemColors.MenuHighlight
        txtNilaiAkhir.Location = New Point(427, 101)
        txtNilaiAkhir.Name = "txtNilaiAkhir"
        txtNilaiAkhir.Size = New Size(150, 29)
        txtNilaiAkhir.TabIndex = 5
        ' 
        ' lstHasil
        ' 
        lstHasil.FormattingEnabled = True
        lstHasil.Location = New Point(323, 271)
        lstHasil.Name = "lstHasil"
        lstHasil.Size = New Size(254, 129)
        lstHasil.TabIndex = 6
        ' 
        ' FrmPerulangan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lstHasil)
        Controls.Add(txtNilaiAkhir)
        Controls.Add(txtNilaiAwal)
        Controls.Add(lblNilaiAkhir)
        Controls.Add(lblNilaiAwal)
        Controls.Add(btnInput)
        Name = "FrmPerulangan"
        Text = "perulangan"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnInput As Button
    Friend WithEvents lblNilaiAwal As Label
    Friend WithEvents lblNilaiAkhir As Label
    Friend WithEvents txtNilaiAwal As TextBox
    Friend WithEvents txtNilaiAkhir As TextBox
    Friend WithEvents lstHasil As ListBox

End Class
