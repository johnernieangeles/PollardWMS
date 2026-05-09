Imports System.Data.OleDb

Public Class Search_Customer
    Private Sub Search_Customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objCustomer As New CustomerClass

        objCustomer.Load_Customers(dgvCustomer)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If txtSearch.Text = "" Then
            Dim objCustomer As New CustomerClass
            objCustomer.Load_Customers(dgvCustomer)
        Else
            Dim objCustomer As New CustomerClass
            objCustomer.loadBySearch(dgvCustomer, txtSearch.Text)
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With CreateCustomerForm
            .isNewCustomer = True
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub
End Class