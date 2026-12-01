Option Strict On
Option Explicit On

Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblHeading.Text = APP_NAME
        lblMessage.Text = String.Empty
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If username = String.Empty OrElse password = String.Empty Then
            lblMessage.Text = "Please enter your username and password."
            Return
        End If

        ' Phase One: design only. Credential checking against the users table
        ' (with hashed passwords) is added once the login rules are agreed.
        lblMessage.ForeColor = Color.DimGray
        lblMessage.Text = "Login validation will be added in the next phase."
    End Sub

End Class
