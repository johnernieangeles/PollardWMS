Public Class CreateUser
    Private Sub CreateUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim User As New User_Class

        If User.SaveUser(
            txtUsername.Text.Trim,
            txtPassword.Text,
            txtLName.Text.Trim,
            txtFName.Text.Trim,
            txtMName.Text.Trim,
            gUsersId) Then

            MessageBox.Show("User successfully saved.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            Me.Close()

        End If
    End Sub
End Class