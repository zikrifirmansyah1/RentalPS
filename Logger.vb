Imports System.IO
Imports System.Text

Public Class Logger
    Private logFilePath As String = "laporan_harian.csv"

    Public Sub New()
        InitializeLogFile()
    End Sub

    Private Sub InitializeLogFile()
        If Not File.Exists(logFilePath) Then
            File.WriteAllText(logFilePath, "Timestamp,Jenis_Aktivitas,Username,Deskripsi" & Environment.NewLine)
        End If
    End Sub

    Public Sub LogActivity(activityType As String, username As String, description As String)
        Try
            Dim logEntry As String = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{activityType},{username},{description}"
            File.AppendAllText(logFilePath, logEntry & Environment.NewLine, Encoding.UTF8)
        Catch ex As Exception
            ' Ignore logging errors
        End Try
    End Sub

    Public Function GetDailyLogs() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Timestamp")
        dt.Columns.Add("Jenis_Aktivitas")
        dt.Columns.Add("Username")
        dt.Columns.Add("Deskripsi")

        If Not File.Exists(logFilePath) Then Return dt

        Try
            Dim lines() As String = File.ReadAllLines(logFilePath)
            Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")

            For i As Integer = 1 To lines.Length - 1 ' Skip header
                If String.IsNullOrEmpty(lines(i)) Then Continue For

                Dim fields() As String = lines(i).Split(","c)
                If fields.Length >= 4 AndAlso fields(0).StartsWith(today) Then
                    dt.Rows.Add(fields(0), fields(1), fields(2), fields(3))
                End If
            Next
        Catch ex As Exception
            ' Return empty datatable on error
        End Try

        Return dt
    End Function
End Class