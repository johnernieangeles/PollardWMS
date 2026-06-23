Public Class Search_Salesman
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
        Dim obj As New Salesman_Class
        obj.Load_Salesman(dgvSalesman)
    End Sub

    Private Sub Search_Salesman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objSalesman As New Salesman_Class

        objSalesman.Load_Salesman(dgvSalesman)
    End Sub
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objSalesman As New Salesman_Class

        If txtSearch.Text = "" Then

            objSalesman.Load_Salesman(dgvSalesman)
        Else
            objSalesman.loadBySearch(dgvSalesman, txtSearch.Text)
        End If
    End Sub


    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Using frm As New CreateSalesman

            frm.isNew = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using

        LoadData()
    End Sub

    Private Sub dgvSalesman_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSalesman.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateSalesman

                frm.isNew = False
                frm.Acode = dgvSalesman.Rows(e.RowIndex).Cells("ACODE").Value.ToString()
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog()

            End Using

            LoadData()
        End If
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class