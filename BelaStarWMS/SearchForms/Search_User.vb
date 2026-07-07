Public Class Search_User
    Private Sub Search_User_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUser()
    End Sub

    Public Sub LoadUser()
        Dim objUser As New User_Class
        objUser.Load_Users(dgvUser)
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With CreateUser
            .isNewUser = True
            .UserCode = 0
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub dgvUser_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUser.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateUser

                frm.isNewUser = False
                frm.UserCode = CInt(dgvUser.Rows(e.RowIndex).Cells("User ID").Value.ToString())
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog()

            End Using

        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objUser As New User_Class

        If txtSearch.Text = "" Then

            objUser.Load_Users(dgvUser)
        Else
            objUser.loadBySearch(dgvUser, txtSearch.Text)
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class