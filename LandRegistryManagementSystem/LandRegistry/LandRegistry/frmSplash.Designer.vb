<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        picSpinner = New PictureBox()
        lblCheck = New Label()
        lblStatus = New Label()
        lblDots = New Label()
        lblWelcome = New Label()
        lblVersion = New Label()
        lblCopyright = New Label()
        tmrAnimation = New Timer(components)
        CType(picSpinner, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        pnlTopAccent.BackColor = ColorTranslator.FromHtml("#991B07")
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Height = 12
        pnlTopAccent.Name = "pnlTopAccent"

        pnlBottomAccent.BackColor = ColorTranslator.FromHtml("#FFE28A")
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Height = 12
        pnlBottomAccent.Name = "pnlBottomAccent"

        lblTitle.AutoSize = False
        lblTitle.Font = New Font("Segoe UI", 32.0F, FontStyle.Bold)
        lblTitle.ForeColor = ColorTranslator.FromHtml("#991B07")
        lblTitle.Location = New Point(0, 70)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(914, 70)
        lblTitle.Text = "Land Registry"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter

        lblSubtitle.AutoSize = False
        lblSubtitle.UseMnemonic = False
        lblSubtitle.Font = New Font("Segoe UI", 12.0F)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(0, 140)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(914, 30)
        lblSubtitle.Text = "Secure parcel records, transfers & titles"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter

        picSpinner.BackColor = Color.Transparent
        picSpinner.Location = New Point(407, 210)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(100, 100)
        picSpinner.TabStop = False

        lblCheck.AutoSize = False
        lblCheck.Font = New Font("Segoe UI", 54.0F, FontStyle.Bold)
        lblCheck.ForeColor = ColorTranslator.FromHtml("#2E7D32")
        lblCheck.Location = New Point(0, 195)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(914, 100)
        lblCheck.Text = ChrW(&H2714)
        lblCheck.TextAlign = ContentAlignment.MiddleCenter
        lblCheck.Visible = False

        lblStatus.AutoSize = False
        lblStatus.Font = New Font("Segoe UI", 12.0F)
        lblStatus.ForeColor = Color.FromArgb(60, 60, 60)
        lblStatus.Location = New Point(0, 335)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(914, 28)
        lblStatus.Text = "Initializing System"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter

        lblDots.AutoSize = False
        lblDots.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblDots.ForeColor = ColorTranslator.FromHtml("#991B07")
        lblDots.Location = New Point(0, 362)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(914, 26)
        lblDots.TextAlign = ContentAlignment.MiddleCenter

        lblWelcome.AutoSize = False
        lblWelcome.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(60, 60, 60)
        lblWelcome.Location = New Point(0, 335)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(914, 40)
        lblWelcome.Text = "Connected. Welcome!"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Visible = False

        lblVersion.AutoSize = True
        lblVersion.Font = New Font("Segoe UI", 9.0F)
        lblVersion.ForeColor = Color.Gray
        lblVersion.Location = New Point(20, 440)
        lblVersion.Name = "lblVersion"
        lblVersion.Text = "v1.0.0"

        lblCopyright.AutoSize = False
        lblCopyright.Font = New Font("Segoe UI", 9.0F)
        lblCopyright.ForeColor = Color.Gray
        lblCopyright.Location = New Point(560, 440)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(334, 20)
        lblCopyright.Text = "© 2026 Land Registry Project"
        lblCopyright.TextAlign = ContentAlignment.MiddleRight

        tmrAnimation.Interval = 60

        AutoScaleMode = AutoScaleMode.None
        BackColor = ColorTranslator.FromHtml("#F8F9FA")
        ClientSize = New Size(914, 480)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Land Registry"
        Controls.AddRange(New Control() {lblCopyright, lblVersion, lblWelcome, lblDots, lblStatus,
                                         lblCheck, picSpinner, lblSubtitle, lblTitle,
                                         pnlBottomAccent, pnlTopAccent})
        CType(picSpinner, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents tmrAnimation As Timer
End Class
