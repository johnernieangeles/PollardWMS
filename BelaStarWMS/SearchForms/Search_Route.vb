Public Class Search_Route
    Implements ChildClass
    Public Sub commandpass() Implements ChildClass.commandPass
        'Select Case sButton
        '    Case "New"

        '    Case "Open"
        '        Open()
        '    Case "Search"
        '        LoadSearchPlant()
        '    Case Else
        '        sButton = ""
        'End Select
    End Sub
    Private Sub LoadData()
        Dim obj As New Route_Class
        obj.Load_Route(dgvRoute)
    End Sub

    Private Sub Search_Route_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objRoute As New Route_Class

        objRoute.Load_Route(dgvRoute)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objRoute As New Route_Class

        If txtSearch.Text = "" Then

            objRoute.Load_Route(dgvRoute)
        Else
            objRoute.loadBySearch(dgvRoute, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Using frm As New CreateRoute

            frm.isNew = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using

        LoadData()
    End Sub

    Private Sub dgvRoute_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRoute.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateRoute

                frm.isNew = False
                frm.RouteCode = dgvRoute.Rows(e.RowIndex).Cells("ROUTE_CODE").Value.ToString()
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog()

            End Using

            LoadData()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class