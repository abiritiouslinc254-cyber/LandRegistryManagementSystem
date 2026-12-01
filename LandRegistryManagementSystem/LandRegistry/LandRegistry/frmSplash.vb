Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks

Public Class frmSplash

    Private dots As Integer = 0
    Private spinnerAngle As Single = 0

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        lblTitle.Text = APP_NAME
        lblSubtitle.Text = APP_TAGLINE
        lblVersion.Text = APP_VERSION
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await RunStartupAsync()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)
        spinnerAngle = (spinnerAngle + 6.0F) Mod 360.0F
        picSpinner.Invalidate()
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(10, 10, picSpinner.Width - 20, picSpinner.Height - 20)

        Using trackPen As New Pen(Color.FromArgb(40, 0, 0, 0), 6)
            g.DrawEllipse(trackPen, rect)
        End Using
        Using redPen As New Pen(ColorTranslator.FromHtml("#991B07"), 6)
            redPen.StartCap = LineCap.Round
            redPen.EndCap = LineCap.Round
            g.DrawArc(redPen, rect, spinnerAngle, 100.0F)
        End Using
        Using yellowPen As New Pen(ColorTranslator.FromHtml("#FFE28A"), 6)
            yellowPen.StartCap = LineCap.Round
            yellowPen.EndCap = LineCap.Round
            g.DrawArc(yellowPen, rect, spinnerAngle + 180.0F, 45.0F)
        End Using
    End Sub

    ' Real database check (not just a timer), then open the login screen.
    Private Async Function RunStartupAsync() As Task
        Dim sw As Stopwatch = Stopwatch.StartNew()
        Try
            lblStatus.Text = "Initializing System"
            Await Task.Delay(600)

            lblStatus.Text = "Connecting to Database"
            Await modDatabase.TestConnectionAsync()

            Dim remaining As Integer = MIN_SPLASH_MS - CInt(sw.ElapsedMilliseconds)
            If remaining > 0 Then Await Task.Delay(remaining)

            tmrAnimation.Stop()
            lblDots.Visible = False
            lblStatus.Visible = False
            picSpinner.Visible = False
            lblCheck.Visible = True
            lblWelcome.Visible = True
            Await Task.Delay(1200)

            Dim loginForm As New frmLogin()
            AddHandler loginForm.FormClosed, Sub() Me.Close()   ' closing login ends the app
            loginForm.Show()
            Me.Hide()

        Catch ex As Exception
            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblDots.Visible = False
            lblStatus.Text = "Connection Failed"
            Debug.WriteLine("DB connection error: " & ex.Message)   ' details go to the Output window

            Dim msg As String = "We could not connect to the database." & Environment.NewLine &
                "Please make sure MySQL is running and your .env settings are correct." &
                Environment.NewLine & Environment.NewLine & "Details: " & ex.Message
            MessageBox.Show(msg, APP_NAME, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        End Try
    End Function

    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Application.Exit()
    End Sub

End Class
