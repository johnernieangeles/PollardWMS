Public Class Search_ProductCategory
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
    Private Sub Search_ProductCategory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objProductCategory As New ProductCategory_Class

        objProductCategory.Load_ProductCategory(dgvProductCategory)
    End Sub

    Private Sub LoadData()
        Dim obj As New ProductCategory_Class
        obj.Load_ProductCategory(dgvProductCategory)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objProductCategory As New ProductCategory_Class

        If txtSearch.Text = "" Then

            objProductCategory.Load_ProductCategory(dgvProductCategory)
        Else
            objProductCategory.loadBySearch(dgvProductCategory, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Using frm As New CreateProductCategory

            frm.isNewCategory = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using

        LoadData()
    End Sub

    Private Sub dgvProductCategory_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductCategory.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateProductCategory

                frm.isNewCategory = False
                frm.CategoryCode = dgvProductCategory.Rows(e.RowIndex).Cells("K_CODE").Value.ToString()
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