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
        With CreateSalesman
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub

End Class