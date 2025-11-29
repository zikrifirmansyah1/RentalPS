Imports System.IO

Public Class frmLupaPassword
    Private dbHelper As New DatabaseHelper()

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If String.IsNullOrEmpty(txtUsername.Text) OrElse String.IsNullOrEmpty(txtPasswordBaru.Text) Then
            MessageBox.Show("Semua field harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtPasswordBaru.Text <> txtKonfirmasi.Text Then
            MessageBox.Show("Konfirmasi password tidak cocok!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@username", txtUsername.Text},
                {"@password", txtPasswordBaru.Text}
            }

            dbHelper.ExecuteNonQuery("UPDATE users SET password = @password WHERE username = @username", parameters)
            MessageBox.Show("Password berhasil direset! Silakan login dengan password baru.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.Close()
    End Sub
End Class