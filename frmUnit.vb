Imports System.Data.SQLite

Public Class frmUnit
    Private username As String
    Private dbHelper As New DatabaseHelper()
    Private logger As New Logger()
    Private currentUnitId As Integer = 0

    Public Sub New(loggedInUsername As String)
        InitializeComponent()
        username = loggedInUsername
    End Sub

    Private Sub frmUnit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUnits()
        ClearForm()
        logger.LogActivity("BUKA_UNIT", username, "Membuka form unit")
    End Sub

    Private Sub LoadUnits()
        Try
            Dim query As String = "SELECT * FROM units ORDER BY nama_unit"
            Dim dt As DataTable = dbHelper.ExecuteQuery(query)

            dgvUnit.DataSource = dt
            FormatDataGridView()
        Catch ex As Exception
            MessageBox.Show($"Error loading units: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatDataGridView()
        If dgvUnit.Columns.Count > 0 Then
            dgvUnit.Columns("id").Visible = False
            dgvUnit.Columns("nama_unit").HeaderText = "Nama Unit"
            dgvUnit.Columns("tipe").HeaderText = "Tipe"
            dgvUnit.Columns("harga_per_jam").HeaderText = "Harga/Jam"
            dgvUnit.Columns("harga_per_jam").DefaultCellStyle.Format = "C0"
            dgvUnit.Columns("status").HeaderText = "Status"
            dgvUnit.Columns("stok").HeaderText = "Stok"
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If String.IsNullOrEmpty(txtNama.Text) OrElse String.IsNullOrEmpty(txtTipe.Text) OrElse
           String.IsNullOrEmpty(txtHarga.Text) OrElse String.IsNullOrEmpty(txtStok.Text) Then
            MessageBox.Show("Semua field harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not Integer.TryParse(txtHarga.Text, Nothing) OrElse Not Integer.TryParse(txtStok.Text, Nothing) Then
            MessageBox.Show("Harga dan stok harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@nama_unit", txtNama.Text},
                {"@tipe", txtTipe.Text},
                {"@harga_per_jam", Convert.ToInt32(txtHarga.Text)},
                {"@stok", Convert.ToInt32(txtStok.Text)},
                {"@status", cmbStatus.SelectedItem.ToString()}
            }

            Dim query As String
            Dim activityType As String

            If currentUnitId = 0 Then
                query = "INSERT INTO units (nama_unit, tipe, harga_per_jam, stok, status) VALUES (@nama_unit, @tipe, @harga_per_jam, @stok, @status)"
                activityType = "TAMBAH_UNIT"
                logger.LogActivity(activityType, username, $"Menambah unit: {txtNama.Text}")
            Else
                query = "UPDATE units SET nama_unit = @nama_unit, tipe = @tipe, harga_per_jam = @harga_per_jam, stok = @stok, status = @status WHERE id = @id"
                parameters.Add("@id", currentUnitId)
                activityType = "EDIT_UNIT"
                logger.LogActivity(activityType, username, $"Mengedit unit ID {currentUnitId}")
            End If

            dbHelper.ExecuteNonQuery(query, parameters)
            MessageBox.Show("Data unit berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUnits()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If currentUnitId = 0 Then
            MessageBox.Show("Pilih unit yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Hapus unit ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim deleteQuery = "DELETE FROM units WHERE id = @id"
                Dim deleteParams As New Dictionary(Of String, Object) From {{"@id", currentUnitId}}

                dbHelper.ExecuteNonQuery(deleteQuery, deleteParams)
                logger.LogActivity("HAPUS_UNIT", username, $"Menghapus unit ID {currentUnitId}")
                MessageBox.Show("Unit berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadUnits()
                ClearForm()
            Catch ex As Exception
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ClearForm()
        txtNama.Clear()
        txtTipe.Clear()
        txtHarga.Clear()
        txtStok.Clear()
        txtStok.Text = "1"
        cmbStatus.SelectedIndex = 0
        currentUnitId = 0
        btnHapus.Enabled = False
    End Sub

    Private Sub dgvUnit_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUnit.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUnit.Rows(e.RowIndex)
            currentUnitId = Convert.ToInt32(row.Cells("id").Value)
            txtNama.Text = row.Cells("nama_unit").Value.ToString()
            txtTipe.Text = row.Cells("tipe").Value.ToString()
            txtHarga.Text = row.Cells("harga_per_jam").Value.ToString()
            txtStok.Text = row.Cells("stok").Value.ToString()
            cmbStatus.SelectedItem = row.Cells("status").Value.ToString()
            btnHapus.Enabled = True
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadUnits()
        logger.LogActivity("REFRESH_UNIT", username, "Refresh data unit")
        MessageBox.Show("Data unit diperbarui!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

            logger.LogActivity("KEMBALI_DASHBOARD", username, "Kembali ke dashboard dari form unit")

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