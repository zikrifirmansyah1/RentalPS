Public Class frmStok
    Private username As String
    Private dbHelper As New DatabaseHelper()
    Private logger As New Logger()

    Public Sub New(loggedInUsername As String)
        InitializeComponent()
        username = loggedInUsername
    End Sub

    Private Sub frmStok_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStok()
        UpdateStatistik()
        logger.LogActivity("BUKA_STOK", username, "Membuka form stok")
    End Sub

    Private Sub LoadStok()
        Try
            Dim query As String = "
                SELECT 
                    nama_unit as 'Nama Unit',
                    tipe as 'Tipe',
                    harga_per_jam as 'Harga per Jam',
                    stok as 'Stok Tersedia',
                    status as 'Status'
                FROM units 
                ORDER BY status, nama_unit"

            Dim dt As DataTable = dbHelper.ExecuteQuery(query)
            dgvStok.DataSource = dt

            ' Format harga column
            If dgvStok.Columns.Contains("Harga per Jam") Then
                dgvStok.Columns("Harga per Jam").DefaultCellStyle.Format = "C0"
            End If
        Catch ex As Exception
            MessageBox.Show($"Error loading stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateStatistik()
        Try
            Dim query As String = "SELECT SUM(stok) as total_stok, COUNT(*) as total_unit FROM units"
            Dim dt As DataTable = dbHelper.ExecuteQuery(query)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                lblTotalStok.Text = row("total_stok").ToString()

                ' Hitung unit tersedia (status = 'Tersedia')
                Dim availableQuery As String = "SELECT COUNT(*) as available_units FROM units WHERE status = 'Tersedia' AND stok > 0"
                Dim availableDt As DataTable = dbHelper.ExecuteQuery(availableQuery)
                If availableDt.Rows.Count > 0 Then
                    lblUnitTersedia.Text = availableDt.Rows(0)("available_units").ToString()
                End If
            End If
        Catch ex As Exception
            ' Ignore error for statistics
            lblTotalStok.Text = "0"
            lblUnitTersedia.Text = "0"
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadStok()
        UpdateStatistik()
        logger.LogActivity("REFRESH_STOK", username, "Refresh data stok")
        MessageBox.Show("Data stok diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' TOMBOL KEMBALI KE DASHBOARD - DITAMBAHKAN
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
                Dim userFullName As String = GetUserFullName(username)
                Dim dashboard As New frmDashboard(username, userFullName)
                dashboard.Show()
                Me.Close()
            End If

            logger.LogActivity("KEMBALI_DASHBOARD", username, "Kembali ke dashboard dari form stok")

        Catch ex As Exception
            ' Fallback: navigasi sederhana
            NavigateToDashboardSimple()
        End Try
    End Sub

    ' Method helper untuk mendapatkan nama lengkap user
    Private Function GetUserFullName(username As String) As String
        Try
            ' Ganti dengan logic sesuai database Anda
            ' Contoh: ambil dari tabel users
            ' Return dbHelper.GetUserFullName(username)
            Return username ' Fallback: gunakan username jika tidak ada data
        Catch
            Return username
        End Try
    End Function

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