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

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objProductCategory As New ProductCategory_Class

        If txtSearch.Text = "" Then

            objProductCategory.Load_ProductCategory(dgvProductCategory)
        Else
            objProductCategory.loadBySearch(dgvProductCategory, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With CreateProductCategory
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub
End Class