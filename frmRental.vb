Imports System.IO

Public Class frmRental
    Private username As String
    Private dbHelper As New DatabaseHelper()
    Private logger As New Logger()
    Private currentRentalId As Integer = 0
    Private unitsCache As DataTable = Nothing

    Public Sub New(loggedInUsername As String)
        InitializeComponent()
        username = loggedInUsername
    End Sub

    Private Sub frmRental_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAvailableUnits()
        LoadActiveRentals()
        ClearForm()
        logger.LogActivity("BUKA_RENTAL", username, "Membuka form rental")
    End Sub

    Private Sub LoadAvailableUnits()
        Try
            Dim units As DataTable = dbHelper.GetUnits()
            unitsCache = units ' cache for quick lookups
            cmbUnit.Items.Clear()

            For Each row As DataRow In units.Rows
                If row("status").ToString() = "Tersedia" AndAlso Convert.ToInt32(row("stok")) > 0 Then
                    cmbUnit.Items.Add(New ComboBoxItem(row("nama_unit").ToString(), Convert.ToInt32(row("id"))))
                End If
            Next

            If cmbUnit.Items.Count > 0 Then
                cmbUnit.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading units: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadActiveRentals()
        Try
            Dim rentals As DataTable = dbHelper.GetRentals()
            dgvRental.DataSource = rentals
            FormatDataGridView() ' DIKOREKSI: Hapus parameter
        Catch ex As Exception
            MessageBox.Show("Error loading rentals: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Safely format grid columns: only touch columns that exist
    Private Sub FormatDataGridView() ' DIKOREKSI: Hapus parameter
        Try
            If dgvRental.Columns Is Nothing OrElse dgvRental.Columns.Count = 0 Then Return

            ' DIKOREKSI: Tambahkan End If yang hilang dan perbaiki syntax
            If ColumnExists("id") Then dgvRental.Columns("id").Visible = False
            If ColumnExists("unit_id") Then dgvRental.Columns("unit_id").Visible = False
            If ColumnExists("nama_unit") Then dgvRental.Columns("nama_unit").HeaderText = "Unit PS"
            If ColumnExists("tipe") Then dgvRental.Columns("tipe").HeaderText = "Tipe"
            If ColumnExists("customer_name") Then dgvRental.Columns("customer_name").HeaderText = "Nama Customer"
            If ColumnExists("phone") Then dgvRental.Columns("phone").HeaderText = "Telepon"
            If ColumnExists("duration_hours") Then dgvRental.Columns("duration_hours").HeaderText = "Durasi (Jam)"
            If ColumnExists("total_price") Then dgvRental.Columns("total_price").HeaderText = "Total Harga"
            If ColumnExists("start_time") Then dgvRental.Columns("start_time").HeaderText = "Waktu Mulai"
            If ColumnExists("status") Then dgvRental.Columns("status").HeaderText = "Status"
        Catch ex As Exception
            ' Defensive: do not crash UI formatting on unexpected schema
            ' Consider logging this error for diagnostics
        End Try
    End Sub

    Private Function ColumnExists(columnName As String) As Boolean
        Try
            Return dgvRental.Columns.Contains(columnName)
        Catch
            Return False
        End Try
    End Function

    Private Sub btnMulaiRental_Click(sender As Object, e As EventArgs) Handles btnMulaiRental.Click
        If cmbUnit.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(txtCustomer.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelepon.Text) OrElse String.IsNullOrWhiteSpace(txtDurasi.Text) Then
            MessageBox.Show("Semua field harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim durationInt As Integer
        If Not Integer.TryParse(txtDurasi.Text.Trim(), durationInt) OrElse durationInt <= 0 Then
            MessageBox.Show("Durasi harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim selectedItem As ComboBoxItem = DirectCast(cmbUnit.SelectedItem, ComboBoxItem)
            Dim unitId As Integer = selectedItem.Value

            ' Get unit price using cached data (falls back to db if needed)
            Dim unitPrice As Integer = GetUnitPriceById(unitId)

            Dim totalPrice As Integer = unitPrice * durationInt

            ' Insert rental record
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@unit_id", unitId},
                {"@customer_name", txtCustomer.Text.Trim()},
                {"@phone", txtTelepon.Text.Trim()},
                {"@duration_hours", durationInt},
                {"@total_price", totalPrice},
                {"@start_time", DateTime.Now}
            }

            dbHelper.ExecuteNonQuery("INSERT INTO rentals (unit_id, customer_name, phone, duration_hours, total_price, start_time, status) VALUES (@unit_id, @customer_name, @phone, @duration_hours, @total_price, @start_time, 'Aktif')", parameters)

            logger.LogActivity("MULAI_RENTAL", username, "Memulai rental " & cmbUnit.Text & " untuk " & txtCustomer.Text)
            MessageBox.Show("Rental berhasil dimulai! Total: " & FormatCurrency(totalPrice), "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadAvailableUnits()
            LoadActiveRentals()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSelesai_Click(sender As Object, e As EventArgs) Handles btnSelesai.Click
        If currentRentalId = 0 Then
            MessageBox.Show("Pilih rental yang akan diselesaikan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Selesaikan rental ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@id", currentRentalId},
                    {"@end_time", DateTime.Now}
                }
                dbHelper.ExecuteNonQuery("UPDATE rentals SET status = 'Selesai', end_time = @end_time WHERE id = @id", parameters)

                logger.LogActivity("SELESAI_RENTAL", username, "Menyelesaikan rental ID " & currentRentalId)
                MessageBox.Show("Rental selesai!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoadAvailableUnits()
                LoadActiveRentals()
                ClearForm()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ClearForm()
        txtCustomer.Clear()
        txtTelepon.Clear()
        txtDurasi.Text = "1"
        currentRentalId = 0
        btnSelesai.Enabled = False
        lblTotal.Text = "Rp 0"
        If cmbUnit.Items.Count > 0 Then cmbUnit.SelectedIndex = 0
    End Sub

    Private Sub dgvRental_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRental.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvRental.Rows(e.RowIndex)
            If row IsNot Nothing AndAlso row.Cells("id") IsNot Nothing AndAlso row.Cells("id").Value IsNot Nothing Then
                Integer.TryParse(row.Cells("id").Value.ToString(), currentRentalId)
                btnSelesai.Enabled = True
            Else
                currentRentalId = 0
                btnSelesai.Enabled = False
            End If
        End If
    End Sub

    Private Sub cmbUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbUnit.SelectedIndexChanged
        CalculateTotal()
    End Sub

    Private Sub txtDurasi_TextChanged(sender As Object, e As EventArgs) Handles txtDurasi.TextChanged
        CalculateTotal()
    End Sub

    Private Sub CalculateTotal()
        Dim duration As Integer
        If cmbUnit.SelectedIndex <> -1 AndAlso Integer.TryParse(txtDurasi.Text.Trim(), duration) Then
            Try
                Dim selectedItem As ComboBoxItem = DirectCast(cmbUnit.SelectedItem, ComboBoxItem)
                Dim unitId As Integer = selectedItem.Value

                Dim unitPrice As Integer = GetUnitPriceById(unitId)
                Dim totalPrice As Integer = unitPrice * duration

                lblTotal.Text = FormatCurrency(totalPrice)
            Catch ex As Exception
                lblTotal.Text = "Rp 0"
            End Try
        Else
            lblTotal.Text = "Rp 0"
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAvailableUnits()
        LoadActiveRentals()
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

            logger.LogActivity("KEMBALI_DASHBOARD", username, "Kembali ke dashboard dari form rental")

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

    ' Get unit price by id using cached units (safe fallback to db)
    Private Function GetUnitPriceById(unitId As Integer) As Integer
        Try
            If unitsCache Is Nothing Then
                unitsCache = dbHelper.GetUnits()
            End If

            If unitsCache IsNot Nothing Then
                For Each row As DataRow In unitsCache.Rows
                    If Convert.ToInt32(row("id")) = unitId Then
                        Return Convert.ToInt32(row("harga_per_jam"))
                    End If
                Next
            End If

            ' Fallback: attempt direct query if your DatabaseHelper supports it
            ' Return dbHelper.GetUnitPrice(unitId)

            Return 0
        Catch
            Return 0
        End Try
    End Function

    ' Helper class for ComboBox
    Private Class ComboBoxItem
        Public Property Text As String
        Public Property Value As Integer

        Public Sub New(text As String, value As Integer)
            Me.Text = text
            Me.Value = value
        End Sub

        Public Overrides Function ToString() As String
            Return Text
        End Function
    End Class
End Class