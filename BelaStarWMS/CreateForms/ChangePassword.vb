Public Class ChangePassword


    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click

        If txtNewPassword.Text.Trim = "" Then
            MessageBox.Show("Please enter a new password.")
            txtNewPassword.Focus()
            Exit Sub
        End If

        Dim UC As New User_Class

        If UC.ChangePassword(gUsersId, txtNewPassword.Text.Trim) Then
            MessageBox.Show("Password changed successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)


            Dim objUserLogs As New User_Logs
            objUserLogs.InsertUser_Logs("CHANGEPASS", gUserName, UC.HashMD5(txtNewPassword.Text), gUsersLName.Trim, gUsersFName, gUsersMName, 1, gUsersId)
            Me.Close()
        Else
            MessageBox.Show("Failed to change password.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class