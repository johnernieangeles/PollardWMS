Public Class Search_Discount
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

    Private Sub Search_Discount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objDiscount As New Discount_Class

        objDiscount.Load_Discount(dgvDiscount)
    End Sub
    Private Sub LoadData()
        Dim obj As New Discount_Class
        obj.Load_Discount(dgvDiscount)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objDiscount As New Discount_Class

        If txtSearch.Text = "" Then

            objDiscount.Load_Discount(dgvDiscount)
        Else
            objDiscount.loadBySearch(dgvDiscount, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Using frm As New CreateDiscount

            frm.isNew = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using

        LoadData()
    End Sub

    Private Sub dgvDiscount_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDiscount.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateDiscount

                frm.isNew = False
                frm.ClassCode = dgvDiscount.Rows(e.RowIndex).Cells("CLASS").Value.ToString()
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