Imports System.IO

Public Class frmDashboard
    Private username As String
    Private fullName As String
    Private logger As New Logger()

    Public Sub New(loggedInUsername As String, loggedInFullName As String)
        InitializeComponent()
        username = loggedInUsername
        fullName = loggedInFullName
    End Sub

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = $"Halo, {fullName}"
        LoadDashboardStats()
        logger.LogActivity("DASHBOARD", username, "Mengakses dashboard")
    End Sub

    Private Sub LoadDashboardStats()
        Dim dbHelper As New DatabaseHelper()

        ' Total units
        Dim totalUnits As Integer = dbHelper.GetUnits().Rows.Count

        ' Available units
        Dim availableUnits As Integer = 0
        For Each row As DataRow In dbHelper.GetUnits().Rows
            If row("status").ToString() = "Tersedia" AndAlso Convert.ToInt32(row("stok")) > 0 Then
                availableUnits += 1
            End If
        Next

        ' Active rentals
        Dim activeRentals As Integer = 0
        For Each row As DataRow In dbHelper.GetRentals().Rows
            If row("status").ToString() = "Aktif" Then
                activeRentals += 1
            End If
        Next

        ' Today's income
        Dim todayIncome As Integer = 0
        For Each row As DataRow In dbHelper.GetRentals().Rows
            Try
                If row("status").ToString() = "Selesai" AndAlso
                   row("start_time").ToString() <> "" AndAlso
                   DateTime.Parse(row("start_time").ToString()).Date = DateTime.Now.Date Then
                    todayIncome += Convert.ToInt32(row("total_price"))
                End If
            Catch ex As Exception
                ' Skip row if date parsing fails
            End Try
        Next

        lblTotalUnit.Text = totalUnits.ToString()
        lblTersedia.Text = availableUnits.ToString()
        lblRentalAktif.Text = activeRentals.ToString()
        lblPendapatan.Text = FormatCurrency(todayIncome)
    End Sub

    Private Sub btnRental_Click(sender As Object, e As EventArgs) Handles btnRental.Click
        Dim frm As New frmRental(username)
        frm.Show()
        logger.LogActivity("BUKA_RENTAL", username, "Membuka menu rental")
    End Sub

    Private Sub btnUnit_Click(sender As Object, e As EventArgs) Handles btnUnit.Click
        Dim frm As New frmUnit(username)
        frm.Show()
        logger.LogActivity("BUKA_UNIT", username, "Membuka menu unit")
    End Sub

    Private Sub btnStok_Click(sender As Object, e As EventArgs) Handles btnStok.Click
        Dim frm As New frmStok(username)
        frm.Show()
        logger.LogActivity("BUKA_STOK", username, "Membuka menu stok")
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        Dim frm As New frmLaporan(username)
        frm.Show()
        logger.LogActivity("BUKA_LAPORAN", username, "Membuka menu laporan")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        logger.LogActivity("LOGOUT", username, "Logout dari sistem")
        Dim loginForm As New frmLogin()
        loginForm.Show()
        Me.Close()
    End Sub

    ' Tombol Refresh Data - EVENT HANDLER BARU
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadDashboardStats()
        logger.LogActivity("REFRESH_DASHBOARD", username, "Refresh data dashboard")
        MessageBox.Show("Data dashboard berhasil diperbarui!", "Refresh Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class