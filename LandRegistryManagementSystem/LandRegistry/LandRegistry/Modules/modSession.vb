Option Strict On
Option Explicit On

' Login-related variables (variables.txt, Group 4)
Public Module modSession
    Public currentUserId As Integer = 0
    Public currentUsername As String = String.Empty
    Public currentFullName As String = String.Empty
    Public currentRole As String = String.Empty
    Public isLoggedIn As Boolean = False
    Public loginAttempts As Integer = 0

    Public Sub ClearSession()
        currentUserId = 0
        currentUsername = String.Empty
        currentFullName = String.Empty
        currentRole = String.Empty
        isLoggedIn = False
        loginAttempts = 0
    End Sub
End Module
