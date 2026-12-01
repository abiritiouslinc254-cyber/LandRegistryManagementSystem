<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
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
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblHeading = New Label()
        lblInstruction = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblMessage = New Label()
        SuspendLayout()

        pnlTopAccent.BackColor = ColorTranslator.FromHtml("#991B07")
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Height = 12
        pnlTopAccent.Name = "pnlTopAccent"

        pnlBottomAccent.BackColor = ColorTranslator.FromHtml("#FFE28A")
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Height = 12
        pnlBottomAccent.Name = "pnlBottomAccent"

        lblHeading.AutoSize = False
        lblHeading.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblHeading.ForeColor = ColorTranslator.FromHtml("#991B07")
        lblHeading.Location = New Point(0, 50)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(520, 55)
        lblHeading.Text = "Land Registry"
        lblHeading.TextAlign = ContentAlignment.MiddleCenter

        lblInstruction.AutoSize = False
        lblInstruction.Font = New Font("Segoe UI", 10.5F)
        lblInstruction.ForeColor = Color.DimGray
        lblInstruction.Location = New Point(0, 105)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(520, 26)
        lblInstruction.Text = "Sign in with your registry account"
        lblInstruction.TextAlign = ContentAlignment.MiddleCenter

        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 10.0F)
        lblUsername.Location = New Point(90, 160)
        lblUsername.Name = "lblUsername"
        lblUsername.Text = "Username or email"

        txtUsername.Font = New Font("Segoe UI", 12.0F)
        txtUsername.Location = New Point(90, 185)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(340, 29)
        txtUsername.TabIndex = 0

        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 10.0F)
        lblPassword.Location = New Point(90, 230)
        lblPassword.Name = "lblPassword"
        lblPassword.Text = "Password"

        txtPassword.Font = New Font("Segoe UI", 12.0F)
        txtPassword.Location = New Point(90, 255)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(340, 29)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True

        btnLogin.BackColor = ColorTranslator.FromHtml("#991B07")
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(90, 305)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(340, 42)
        btnLogin.TabIndex = 2
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = False

        lblMessage.AutoSize = False
        lblMessage.Font = New Font("Segoe UI", 10.0F)
        lblMessage.ForeColor = Color.Firebrick
        lblMessage.Location = New Point(90, 360)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(340, 40)
        lblMessage.TextAlign = ContentAlignment.TopCenter

        AutoScaleMode = AutoScaleMode.None
        BackColor = ColorTranslator.FromHtml("#F8F9FA")
        ClientSize = New Size(520, 460)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Land Registry - Login"
        AcceptButton = btnLogin
        Controls.AddRange(New Control() {lblMessage, btnLogin, txtPassword, lblPassword, txtUsername,
                                         lblUsername, lblInstruction, lblHeading,
                                         pnlBottomAccent, pnlTopAccent})
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblMessage As Label
End Class
