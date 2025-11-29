Imports System.IO
Imports System.Text

Public Class DatabaseHelper
    Private dbPath As String = "rental_ps_data.txt"
    Private usersPath As String = "users_data.txt"
    Private rentalsPath As String = "rentals_data.txt"

    Public Sub New()
        InitializeDatabase()
    End Sub

    Private Sub InitializeDatabase()
        If Not File.Exists(usersPath) Then
            CreateSampleData()
        End If
    End Sub

    Private Sub CreateSampleData()
        ' Sample users
        Dim usersData As New List(Of String) From {
            "id,username,password,full_name,role",
            "1,admin,admin123,Administrator,admin"
        }
        File.WriteAllLines(usersPath, usersData, Encoding.UTF8)

        ' Sample units
        Dim unitsData As New List(Of String) From {
            "id,nama_unit,tipe,harga_per_jam,status,stok",
            "1,PS5 Digital Edition,PS5,15000,Tersedia,3",
            "2,PS5 Disc Edition,PS5,17000,Tersedia,2",
            "3,PS4 Pro 1TB,PS4,10000,Tersedia,4",
            "4,PS4 Slim 500GB,PS4,8000,Tersedia,3",
            "5,PS3 Super Slim,PS3,5000,Maintenance,1"
        }
        File.WriteAllLines(dbPath, unitsData, Encoding.UTF8)

        ' Sample rentals (hanya header)
        File.WriteAllText(rentalsPath, "id,unit_id,customer_name,phone,duration_hours,total_price,start_time,end_time,status", Encoding.UTF8)
    End Sub

    Public Function GetUsers() As DataTable
        Return ReadCSV(usersPath)
    End Function

    Public Function GetUnits() As DataTable
        Return ReadCSV(dbPath)
    End Function

    Public Function GetRentals() As DataTable
        Return ReadCSV(rentalsPath)
    End Function

    Private Function ReadCSV(filePath As String) As DataTable
        Dim dt As New DataTable()

        If Not File.Exists(filePath) Then Return dt

        Dim lines() As String = File.ReadAllLines(filePath, Encoding.UTF8)
        If lines.Length = 0 Then Return dt

        ' Create columns from header
        Dim headers() As String = lines(0).Split(","c)
        For Each header In headers
            dt.Columns.Add(header)
        Next

        ' Add data rows
        For i As Integer = 1 To lines.Length - 1
            If String.IsNullOrEmpty(lines(i)) Then Continue For
            Dim fields() As String = lines(i).Split(","c)
            If fields.Length = headers.Length Then
                dt.Rows.Add(fields)
            End If
        Next

        Return dt
    End Function

    Public Function ExecuteQuery(query As String) As DataTable
        ' Simple query simulation
        If query.Contains("users") Then
            Return GetUsers()
        ElseIf query.Contains("units") Then
            Return GetUnits()
        ElseIf query.Contains("rentals") Then
            Return GetRentals()
        Else
            Return New DataTable()
        End If
    End Function

    Public Sub ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing)
        ' Simple implementation for INSERT/UPDATE/DELETE
        If query.Contains("INSERT INTO units") Then
            AddNewUnit(parameters)
        ElseIf query.Contains("UPDATE units") Then
            UpdateUnit(parameters)
        ElseIf query.Contains("DELETE FROM units") Then
            DeleteUnit(parameters)
        ElseIf query.Contains("INSERT INTO rentals") Then
            AddNewRental(parameters)
        ElseIf query.Contains("UPDATE rentals") Then
            UpdateRental(parameters)
        ElseIf query.Contains("UPDATE users") Then
            UpdateUser(parameters)
        End If
    End Sub

    Private Sub AddNewUnit(parameters As Dictionary(Of String, Object))
        Dim units As DataTable = GetUnits()
        Dim newId As Integer = units.Rows.Count + 1

        Dim newRow As String = $"{newId},{parameters("@nama_unit")},{parameters("@tipe")}," &
                              $"{parameters("@harga_per_jam")},{parameters("@status")},{parameters("@stok")}"

        File.AppendAllText(dbPath, Environment.NewLine & newRow, Encoding.UTF8)
    End Sub

    Private Sub UpdateUnit(parameters As Dictionary(Of String, Object))
        Dim units As List(Of String) = File.ReadAllLines(dbPath, Encoding.UTF8).ToList()

        For i As Integer = 1 To units.Count - 1
            Dim fields() As String = units(i).Split(","c)
            If fields(0) = parameters("@id").ToString() Then
                units(i) = $"{parameters("@id")},{parameters("@nama_unit")},{parameters("@tipe")}," &
                          $"{parameters("@harga_per_jam")},{parameters("@status")},{parameters("@stok")}"
                Exit For
            End If
        Next

        File.WriteAllLines(dbPath, units, Encoding.UTF8)
    End Sub

    Private Sub DeleteUnit(parameters As Dictionary(Of String, Object))
        Dim units As List(Of String) = File.ReadAllLines(dbPath, Encoding.UTF8).ToList()
        units.RemoveAll(Function(line) line.StartsWith(parameters("@id").ToString() & ","))
        File.WriteAllLines(dbPath, units, Encoding.UTF8)
    End Sub

    Private Sub AddNewRental(parameters As Dictionary(Of String, Object))
        Dim rentals As List(Of String) = File.ReadAllLines(rentalsPath, Encoding.UTF8).ToList()
        Dim newId As Integer = rentals.Count ' ID berdasarkan jumlah baris

        Dim newRow As String = $"{newId},{parameters("@unit_id")},{parameters("@customer_name")}," &
                              $"{parameters("@phone")},{parameters("@duration_hours")}," &
                              $"{parameters("@total_price")},{DateTime.Now},,Aktif"

        File.AppendAllText(rentalsPath, Environment.NewLine & newRow, Encoding.UTF8)
    End Sub

    Private Sub UpdateRental(parameters As Dictionary(Of String, Object))
        Dim rentals As List(Of String) = File.ReadAllLines(rentalsPath, Encoding.UTF8).ToList()

        For i As Integer = 1 To rentals.Count - 1
            Dim fields() As String = rentals(i).Split(","c)
            If fields(0) = parameters("@id").ToString() Then
                rentals(i) = $"{parameters("@id")},{fields(1)},{fields(2)},{fields(3)},{fields(4)}," &
                            $"{fields(5)},{fields(6)},{DateTime.Now},Selesai"
                Exit For
            End If
        Next

        File.WriteAllLines(rentalsPath, rentals, Encoding.UTF8)
    End Sub

    Private Sub UpdateUser(parameters As Dictionary(Of String, Object))
        Dim users As List(Of String) = File.ReadAllLines(usersPath, Encoding.UTF8).ToList()

        For i As Integer = 1 To users.Count - 1
            Dim fields() As String = users(i).Split(","c)
            If fields(1) = parameters("@username").ToString() Then
                users(i) = $"{fields(0)},{parameters("@username")},{parameters("@password")},{fields(3)},{fields(4)}"
                Exit For
            End If
        Next

        File.WriteAllLines(usersPath, users, Encoding.UTF8)
    End Sub
End Class