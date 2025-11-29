Imports System.IO

Public Class frmLogin
    Private dbHelper As New DatabaseHelper()
    Private logger As New Logger()

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrEmpty(txtUsername.Text) OrElse String.IsNullOrEmpty(txtPassword.Text) Then
            MessageBox.Show("Username dan password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim users As DataTable = dbHelper.GetUsers()
            Dim loginSuccess As Boolean = False

            For Each row As DataRow In users.Rows
                If row("username").ToString() = txtUsername.Text AndAlso
                   row("password").ToString() = txtPassword.Text Then

                    logger.LogActivity("LOGIN", txtUsername.Text, $"User berhasil login")

                    Dim dashboard As New frmDashboard(txtUsername.Text, row("full_name").ToString())
                    dashboard.Show()
                    Me.Hide()
                    loginSuccess = True
                    Exit For
                End If
            Next

            If Not loginSuccess Then
                MessageBox.Show("Username atau password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Application.Exit()
    End Sub

    Private Sub lnkLupaPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLupaPassword.LinkClicked
        Dim frm As New frmLupaPassword()
        frm.ShowDialog()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsername.Text = "admin"
        txtPassword.Text = "admin123"
    End Sub
End Class