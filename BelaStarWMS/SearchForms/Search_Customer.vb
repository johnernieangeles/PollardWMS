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
        Using frm As New CreateCustomerForm

            frm.isNewCustomer = True
            frm.StartPosition = FormStartPosition.CenterScreen
            frm.ShowDialog()

        End Using
    End Sub

    Private Sub dgvCustomer_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomer.CellDoubleClick
        If e.RowIndex >= 0 Then

            Using frm As New CreateCustomerForm

                frm.isNewCustomer = False
                frm.CustomerCode = dgvCustomer.Rows(e.RowIndex).Cells("C_Code").Value.ToString()
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog()

            End Using

            Dim objCustomer As New CustomerClass
            objCustomer.Load_Customers(dgvCustomer)

        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class