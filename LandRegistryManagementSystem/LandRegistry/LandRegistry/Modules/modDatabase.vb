Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.IO
Imports System.Threading.Tasks
Imports MySql.Data.MySqlClient

' Database settings and connection check (variables.txt, Group 2)
Public Module modDatabase

    Public isConnected As Boolean = False

    ' Looks for .env next to the exe first, then in each parent folder
    ' (bin\Debug\net8.0-windows -> project folder -> solution folder).
    ' This way it works even if Visual Studio did not copy the file.
    Private Function FindEnvFile() As String
        Dim folder As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)
        Dim levelsChecked As Integer = 0
        Do While folder IsNot Nothing AndAlso levelsChecked < 8
            Dim candidate As String = Path.Combine(folder.FullName, ".env")
            If File.Exists(candidate) Then Return candidate
            folder = folder.Parent
            levelsChecked += 1
        Loop
        Return String.Empty
    End Function

    ' Reads .env into a dictionary. VB is case-insensitive, so the DotEnv class
    ' must be qualified fully or it resolves to the "dotenv" namespace.
    Private Function ReadEnvFile() As IDictionary(Of String, String)
        Dim envPath As String = FindEnvFile()
        If envPath = String.Empty Then
            Throw New InvalidOperationException("The .env file was not found. Looked in " &
                AppContext.BaseDirectory & " and its parent folders. Put .env in the same folder as LandRegistry.sln.")
        End If

        Return dotenv.net.DotEnv.Read(New dotenv.net.DotEnvOptions(envFilePaths:={envPath}, trimValues:=True))
    End Function

    ' Builds the connection string. Throws if settings are missing.
    Public Function BuildConnectionString() As String
        Dim env As IDictionary(Of String, String) = ReadEnvFile()

        Dim dbHost As String = Nothing
        Dim dbPort As String = Nothing
        Dim dbName As String = Nothing
        Dim dbUser As String = Nothing
        Dim dbPass As String = Nothing
        env.TryGetValue("DB_HOST", dbHost)
        env.TryGetValue("DB_PORT", dbPort)
        env.TryGetValue("DB_NAME", dbName)
        env.TryGetValue("DB_USER", dbUser)
        env.TryGetValue("DB_PASS", dbPass)

        If String.IsNullOrWhiteSpace(dbHost) OrElse String.IsNullOrWhiteSpace(dbName) OrElse
           String.IsNullOrWhiteSpace(dbUser) Then
            Throw New InvalidOperationException("Database settings are missing. Check your .env file (keys: DB_HOST, DB_PORT, DB_NAME, DB_USER, DB_PASS).")
        End If
        If String.IsNullOrWhiteSpace(dbPass) Then dbPass = String.Empty

        Dim portNumber As UInteger = 3306UI
        If Not String.IsNullOrWhiteSpace(dbPort) AndAlso Not UInteger.TryParse(dbPort, portNumber) Then
            Throw New InvalidOperationException("DB_PORT must be a whole number (for example 3306). Check your .env file.")
        End If

        ' Built with the builder so passwords containing ; or = stay intact.
        Dim builder As New MySqlConnectionStringBuilder()
        builder.Server = dbHost
        builder.Port = portNumber
        builder.Database = dbName
        builder.UserID = dbUser
        builder.Password = dbPass
        builder.AllowPublicKeyRetrieval = True
        builder.SslMode = MySqlSslMode.Disabled
        builder.ConnectionTimeout = 8UI
        Return builder.ConnectionString
    End Function

    ' Opens a real connection to MySQL; sets isConnected.
    Public Async Function TestConnectionAsync() As Task
        isConnected = False
        Using connection As New MySqlConnection(BuildConnectionString())
            Await connection.OpenAsync()
        End Using
        isConnected = True
    End Function

    ' Used by later phases for queries.
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(BuildConnectionString())
    End Function
End Module
