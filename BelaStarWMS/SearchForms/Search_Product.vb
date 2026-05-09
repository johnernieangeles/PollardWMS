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

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs)
        Dim objProduct As New Product_Class

        If txtSearch.Text = "" Then

            objProduct.Load_Product(dgvProduct)
        Else
            objProduct.loadBySearch(dgvProduct, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With CreateProduct
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub
End Class