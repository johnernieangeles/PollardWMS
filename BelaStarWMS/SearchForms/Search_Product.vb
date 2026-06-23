Public Class Search_Product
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

    Private Sub Search_Product_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objProduct As New Product_Class

        objProduct.Load_Product(dgvProduct)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objProduct As New Product_Class

        If txtSearch.Text = "" Then

            objProduct.Load_Product(dgvProduct)
        Else
            objProduct.loadBySearch(dgvProduct, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Using frm As New CreateProduct

            frm.isNewProduct = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using

        Dim obj As New Product_Class
        obj.Load_Product(dgvProduct)

    End Sub

    Private Sub dgvProduct_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProduct.CellDoubleClick

        If e.RowIndex >= 0 Then

            Using frm As New CreateProduct

                frm.isNewProduct = False
                frm.ProductCode = dgvProduct.Rows(e.RowIndex).Cells("PROD_CODE").Value.ToString()
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog()

            End Using

            'refresh grid after update
            Dim obj As New Product_Class
            obj.Load_Product(dgvProduct)

        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class