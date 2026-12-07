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
        lblBeratLaundry = New Label()
        lblStatusMember = New Label()
        lblHarga = New Label()
        lblDiskon = New Label()
        lblTotalBayar = New Label()
        txtBerat = New TextBox()
        txtHarga = New TextBox()
        txtDiskon = New TextBox()
        txtTotal = New TextBox()
        cmbMember = New ComboBox()
        btnHitung = New Button()
        btnReset = New Button()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        SuspendLayout()
        ' 
        ' lblBeratLaundry
        ' 
        lblBeratLaundry.AutoSize = True
        lblBeratLaundry.Location = New Point(203, 111)
        lblBeratLaundry.Name = "lblBeratLaundry"
        lblBeratLaundry.Size = New Size(154, 25)
        lblBeratLaundry.TabIndex = 0
        lblBeratLaundry.Text = "Berat Laundry(kg):"
        ' 
        ' lblStatusMember
        ' 
        lblStatusMember.AutoSize = True
        lblStatusMember.Location = New Point(203, 165)
        lblStatusMember.Name = "lblStatusMember"
        lblStatusMember.Size = New Size(136, 25)
        lblStatusMember.TabIndex = 1
        lblStatusMember.Text = "Status Member:"
        ' 
        ' lblHarga
        ' 
        lblHarga.AutoSize = True
        lblHarga.Location = New Point(265, 217)
        lblHarga.Name = "lblHarga"
        lblHarga.Size = New Size(64, 25)
        lblHarga.TabIndex = 2
        lblHarga.Text = "Harga:"
        ' 
        ' lblDiskon
        ' 
        lblDiskon.AutoSize = True
        lblDiskon.Location = New Point(258, 270)
        lblDiskon.Name = "lblDiskon"
        lblDiskon.Size = New Size(71, 25)
        lblDiskon.TabIndex = 3
        lblDiskon.Text = "Diskon:"
        ' 
        ' lblTotalBayar
        ' 
        lblTotalBayar.AutoSize = True
        lblTotalBayar.Location = New Point(229, 324)
        lblTotalBayar.Name = "lblTotalBayar"
        lblTotalBayar.Size = New Size(101, 25)
        lblTotalBayar.TabIndex = 4
        lblTotalBayar.Text = "Total Bayar:"
        ' 
        ' txtBerat
        ' 
        txtBerat.BackColor = Color.Aquamarine
        txtBerat.Location = New Point(363, 111)
        txtBerat.Name = "txtBerat"
        txtBerat.Size = New Size(232, 31)
        txtBerat.TabIndex = 5
        ' 
        ' txtHarga
        ' 
        txtHarga.BackColor = Color.Aquamarine
        txtHarga.Location = New Point(363, 217)
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(232, 31)
        txtHarga.TabIndex = 7
        ' 
        ' txtDiskon
        ' 
        txtDiskon.BackColor = Color.Aquamarine
        txtDiskon.Location = New Point(363, 264)
        txtDiskon.Name = "txtDiskon"
        txtDiskon.Size = New Size(232, 31)
        txtDiskon.TabIndex = 8
        ' 
        ' txtTotal
        ' 
        txtTotal.BackColor = Color.Aquamarine
        txtTotal.Location = New Point(363, 321)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(232, 31)
        txtTotal.TabIndex = 9
        ' 
        ' cmbMember
        ' 
        cmbMember.AccessibleRole = AccessibleRole.MenuItem
        cmbMember.BackColor = Color.Aquamarine
        cmbMember.FormattingEnabled = True
        cmbMember.Items.AddRange(New Object() {"Member", "Bukan Member"})
        cmbMember.Location = New Point(363, 165)
        cmbMember.Name = "cmbMember"
        cmbMember.Size = New Size(232, 33)
        cmbMember.TabIndex = 10
        ' 
        ' btnHitung
        ' 
        btnHitung.BackColor = Color.DarkTurquoise
        btnHitung.Location = New Point(304, 382)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(112, 48)
        btnHitung.TabIndex = 11
        btnHitung.Text = "Hitung"
        btnHitung.UseVisualStyleBackColor = False
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.IndianRed
        btnReset.Location = New Point(483, 382)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(112, 48)
        btnReset.TabIndex = 12
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(24, 24)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnReset)
        Controls.Add(btnHitung)
        Controls.Add(cmbMember)
        Controls.Add(txtTotal)
        Controls.Add(txtDiskon)
        Controls.Add(txtHarga)
        Controls.Add(txtBerat)
        Controls.Add(lblTotalBayar)
        Controls.Add(lblDiskon)
        Controls.Add(lblHarga)
        Controls.Add(lblStatusMember)
        Controls.Add(lblBeratLaundry)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblBeratLaundry As Label
    Friend WithEvents lblStatusMember As Label
    Friend WithEvents lblHarga As Label
    Friend WithEvents lblDiskon As Label
    Friend WithEvents lblTotalBayar As Label
    Friend WithEvents txtBerat As TextBox
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents txtDiskon As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents cmbMember As ComboBox
    Friend WithEvents btnHitung As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip

End Class
