<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDemoApi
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
        lblAsisten = New Label()
        pnlTimer = New Panel()
        pnlPengaturan = New Panel()
        lblKeterangan = New Label()
        lblStatus = New Label()
        lblWaktu = New Label()
        Label1 = New Label()
        btnMulai = New Button()
        btnUlangi = New Button()
        btnRingkas = New Button()
        chkTeratas = New CheckBox()
        lblDurasi = New Label()
        lblMenit = New Label()
        lblDetik = New Label()
        nudMenit = New NumericUpDown()
        nudDetik = New NumericUpDown()
        chkBunyi = New CheckBox()
        Label2 = New Label()
        lblShortcut = New Label()
        tmrHitung = New Timer(components)
        lblSisa = New Label()
        pnlTimer.SuspendLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblAsisten
        ' 
        lblAsisten.AutoSize = True
        lblAsisten.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAsisten.Location = New Point(25, 36)
        lblAsisten.Name = "lblAsisten"
        lblAsisten.Size = New Size(201, 30)
        lblAsisten.TabIndex = 0
        lblAsisten.Text = "Asisten Presentasi"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = Color.Pink
        pnlTimer.Controls.Add(lblSisa)
        pnlTimer.Controls.Add(pnlPengaturan)
        pnlTimer.Controls.Add(lblKeterangan)
        pnlTimer.Controls.Add(lblStatus)
        pnlTimer.Controls.Add(lblWaktu)
        pnlTimer.ForeColor = Color.RosyBrown
        pnlTimer.Location = New Point(25, 121)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(485, 180)
        pnlTimer.TabIndex = 1
        ' 
        ' pnlPengaturan
        ' 
        pnlPengaturan.Location = New Point(0, 186)
        pnlPengaturan.Name = "pnlPengaturan"
        pnlPengaturan.Size = New Size(522, 360)
        pnlPengaturan.TabIndex = 15
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.Font = New Font("Sylfaen", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblKeterangan.ForeColor = SystemColors.ButtonHighlight
        lblKeterangan.Location = New Point(29, 133)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(417, 31)
        lblKeterangan.TabIndex = 3
        lblKeterangan.Text = "Atur durasi, lalu mulai ketika Anda siap."
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Sylfaen", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = SystemColors.ButtonHighlight
        lblStatus.Location = New Point(167, 14)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(163, 31)
        lblStatus.TabIndex = 4
        lblStatus.Text = "Siap Presentasi"
        ' 
        ' lblWaktu
        ' 
        lblWaktu.AutoSize = True
        lblWaktu.BackColor = Color.Pink
        lblWaktu.Font = New Font("Showcard Gothic", 26F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWaktu.ForeColor = SystemColors.ButtonHighlight
        lblWaktu.Location = New Point(153, 56)
        lblWaktu.Name = "lblWaktu"
        lblWaktu.Size = New Size(170, 65)
        lblWaktu.TabIndex = 0
        lblWaktu.Text = "05:00"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(25, 66)
        Label1.Name = "Label1"
        Label1.Size = New Size(325, 25)
        Label1.TabIndex = 2
        Label1.Text = "Jaga durasi tanpa meninggalkan slide A"
        ' 
        ' btnMulai
        ' 
        btnMulai.Location = New Point(39, 325)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(220, 52)
        btnMulai.TabIndex = 4
        btnMulai.Text = "Mulai Presentasi"
        btnMulai.UseVisualStyleBackColor = True
        ' 
        ' btnUlangi
        ' 
        btnUlangi.Location = New Point(331, 325)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(179, 52)
        btnUlangi.TabIndex = 5
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = True
        ' 
        ' btnRingkas
        ' 
        btnRingkas.Location = New Point(331, 408)
        btnRingkas.Name = "btnRingkas"
        btnRingkas.Size = New Size(179, 52)
        btnRingkas.TabIndex = 6
        btnRingkas.Text = "Mode Ringkas"
        btnRingkas.UseVisualStyleBackColor = True
        ' 
        ' chkTeratas
        ' 
        chkTeratas.AutoSize = True
        chkTeratas.Location = New Point(68, 421)
        chkTeratas.Name = "chkTeratas"
        chkTeratas.Size = New Size(241, 29)
        chkTeratas.TabIndex = 7
        chkTeratas.Text = "Tetap dia atas aplikasi lain"
        chkTeratas.UseVisualStyleBackColor = True
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(39, 494)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(192, 30)
        lblDurasi.TabIndex = 8
        lblDurasi.Text = "Durasi Presentasi"
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMenit.Location = New Point(39, 536)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(57, 25)
        lblMenit.TabIndex = 9
        lblMenit.Text = "Menit"
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDetik.Location = New Point(217, 536)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(53, 25)
        lblDetik.TabIndex = 10
        lblDetik.Text = "Detik"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(102, 536)
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(84, 31)
        nudMenit.TabIndex = 11
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(276, 530)
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(72, 31)
        nudDetik.TabIndex = 12
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Location = New Point(373, 530)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(174, 29)
        chkBunyi.TabIndex = 13
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(33, 635)
        Label2.Name = "Label2"
        Label2.Size = New Size(93, 25)
        Label2.TabIndex = 14
        Label2.Text = "Timer siap"
        ' 
        ' lblShortcut
        ' 
        lblShortcut.AutoSize = True
        lblShortcut.Location = New Point(152, 645)
        lblShortcut.Name = "lblShortcut"
        lblShortcut.Size = New Size(79, 25)
        lblShortcut.TabIndex = 15
        lblShortcut.Text = "Shortcut"
        ' 
        ' lblSisa
        ' 
        lblSisa.AutoSize = True
        lblSisa.Location = New Point(203, 116)
        lblSisa.Name = "lblSisa"
        lblSisa.Size = New Size(63, 25)
        lblSisa.TabIndex = 16
        lblSisa.Text = "Label3"
        ' 
        ' FrmDemoApi
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(764, 679)
        Controls.Add(lblShortcut)
        Controls.Add(Label2)
        Controls.Add(chkBunyi)
        Controls.Add(nudDetik)
        Controls.Add(nudMenit)
        Controls.Add(lblDetik)
        Controls.Add(lblMenit)
        Controls.Add(lblDurasi)
        Controls.Add(chkTeratas)
        Controls.Add(btnRingkas)
        Controls.Add(btnUlangi)
        Controls.Add(btnMulai)
        Controls.Add(Label1)
        Controls.Add(pnlTimer)
        Controls.Add(lblAsisten)
        Name = "FrmDemoApi"
        Text = "Form1"
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblAsisten As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblWaktu As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnUlangi As Button
    Friend WithEvents btnRingkas As Button
    Friend WithEvents chkTeratas As CheckBox
    Friend WithEvents lblDurasi As Label
    Friend WithEvents lblMenit As Label
    Friend WithEvents lblDetik As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents pnlPengaturan As Panel
    Friend WithEvents lblShortcut As Label
    Friend WithEvents tmrHitung As Timer
    Friend WithEvents lblSisa As Label

End Class
