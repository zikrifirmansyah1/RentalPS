Imports System.IO

Public Class frmLaporan
    Private username As String
    Private userFullName As String ' DITAMBAHKAN
    Private logger As New Logger()

    Public Sub New(username As String)
        Me.New(username, String.Empty)
    End Sub

    ' CONSTRUCTOR DIUBAH - DITAMBAHKAN PARAMETER userFullName
    Public Sub New(loggedInUsername As String, loggedInFullName As String)
        InitializeComponent()
        username = loggedInUsername
        userFullName = loggedInFullName ' DITAMBAHKAN
    End Sub

    Private Sub frmLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLaporanHarian()
        LoadStatistik()
        logger.LogActivity("BUKA_LAPORAN", username, "Membuka form laporan")
    End Sub

    Private Sub LoadLaporanHarian()
        Try
            Dim logs As DataTable = logger.GetDailyLogs()
            dgvLaporan.DataSource = logs

            If dgvLaporan.Columns.Count > 0 Then
                dgvLaporan.Columns("Timestamp").HeaderText = "Waktu"
                dgvLaporan.Columns("Jenis_Aktivitas").HeaderText = "Jenis Aktivitas"
                dgvLaporan.Columns("Username").HeaderText = "Pengguna"
                dgvLaporan.Columns("Deskripsi").HeaderText = "Deskripsi"
            End If
        Catch ex As Exception
            MessageBox.Show($"Error loading logs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadStatistik()
        Try
            Dim dbHelper As New DatabaseHelper()

            ' Total rental hari ini
            Dim todayRentals As Integer = 0
            Dim rentals As DataTable = dbHelper.GetRentals()
            For Each row As DataRow In rentals.Rows
                If DateTime.Parse(row("start_time").ToString()).Date = DateTime.Now.Date Then
                    todayRentals += 1
                End If
            Next

            ' Pendapatan hari ini
            Dim todayIncome As Integer = 0
            For Each row As DataRow In rentals.Rows
                If DateTime.Parse(row("start_time").ToString()).Date = DateTime.Now.Date AndAlso
                   row("status").ToString() = "Selesai" Then
                    todayIncome += Convert.ToInt32(row("total_price"))
                End If
            Next

            ' Aktivitas hari ini
            Dim todayActivities As Integer = dgvLaporan.Rows.Count

            lblTotalRental.Text = todayRentals.ToString()
            lblPendapatanHari.Text = FormatCurrency(todayIncome)
            lblTotalAktivitas.Text = todayActivities.ToString()
        Catch ex As Exception
            ' Ignore error
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadLaporanHarian()
        LoadStatistik()
        logger.LogActivity("REFRESH_LAPORAN", username, "Refresh laporan harian")
        MessageBox.Show("Laporan diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV files (*.csv)|*.csv"
                sfd.FileName = $"laporan_rental_{DateTime.Now:yyyyMMdd}.csv"

                If sfd.ShowDialog() = DialogResult.OK Then
                    ' File sudah otomatis tersimpan sebagai laporan_harian.csv oleh Logger
                    File.Copy("laporan_harian.csv", sfd.FileName, True)
                    logger.LogActivity("EXPORT_LAPORAN", username, "Export laporan ke CSV")
                    MessageBox.Show("Laporan berhasil diexport!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error exporting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Simple print summary
        Dim summary As String = $"LAPORAN HARIAN RENTAL PS" & Environment.NewLine &
                               $"Tanggal: {DateTime.Now:dd/MM/yyyy}" & Environment.NewLine &
                               $"Total Rental: {lblTotalRental.Text}" & Environment.NewLine &
                               $"Pendapatan: {lblPendapatanHari.Text}" & Environment.NewLine &
                               $"Total Aktivitas: {lblTotalAktivitas.Text}"

        MessageBox.Show(summary, "Ringkasan Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
        logger.LogActivity("PRINT_LAPORAN", username, "Print ringkasan laporan")
    End Sub

    ' TOMBOL KEMBALI KE DASHBOARD - DIKOREKSI
    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Try
            ' Cari form dashboard yang sudah ada
            Dim existingDashboard As Form = Application.OpenForms.OfType(Of frmDashboard)().FirstOrDefault()

            If existingDashboard IsNot Nothing Then
                ' Jika dashboard sudah ada, tampilkan dan tutup form current
                existingDashboard.Show()
                existingDashboard.WindowState = FormWindowState.Normal
                existingDashboard.BringToFront()
                Me.Close()
            Else
                ' Jika dashboard belum ada, buat baru dengan parameter yang sesuai
                ' GUNAKAN userFullName YANG SUDAH DISIMPAN
                Dim dashboard As New frmDashboard(username, userFullName)
                dashboard.Show()
                Me.Close()
            End If

            logger.LogActivity("KEMBALI_DASHBOARD", username, "Kembali ke dashboard dari form laporan")

        Catch ex As Exception
            ' Fallback: navigasi sederhana
            NavigateToDashboardSimple()
        End Try
    End Sub

    ' ALTERNATIF: Navigasi sederhana tanpa parameter
    Private Sub NavigateToDashboardSimple()
        For Each form As Form In Application.OpenForms
            If TypeOf form Is frmDashboard Then
                form.Show()
                form.WindowState = FormWindowState.Normal
                form.BringToFront()
                Me.Close()
                Return
            End If
        Next

        ' Jika dashboard tidak ditemukan, buka form main menu atau form default
        Dim mainForm As Form = Application.OpenForms(0) ' Form pertama yang dibuka
        If mainForm IsNot Nothing AndAlso mainForm.IsDisposed = False Then
            mainForm.Show()
            mainForm.WindowState = FormWindowState.Normal
            mainForm.BringToFront()
        End If
        Me.Close()
    End Sub
End Class