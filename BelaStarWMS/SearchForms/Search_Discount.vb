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

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objDiscount As New Discount_Class

        If txtSearch.Text = "" Then

            objDiscount.Load_Discount(dgvDiscount)
        Else
            objDiscount.loadBySearch(dgvDiscount, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With CreateDiscount
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub
End Class