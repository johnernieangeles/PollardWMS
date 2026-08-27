Imports System.Data.OleDb

Public Class Search_Customer

    Private Sub Search_Customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim objCustomer As New CustomerClass

        cboSalesMan.DrawMode = DrawMode.OwnerDrawFixed
        cboSalesMan.DropDownStyle = ComboBoxStyle.DropDown
        objCustomer.load_Agent(cboSalesMan)
        objCustomer.Load_CustomerswithAcode(dgvCustomer)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim objCustomer As New CustomerClass

        Dim salesmanCode As String = ""

        If cboSalesMan.SelectedIndex >= 0 Then
            Dim row As DataRowView = CType(cboSalesMan.SelectedItem, DataRowView)
            salesmanCode = row("ACODE").ToString()
        End If

        If txtSearch.Text = "" Then
            objCustomer.Load_CustomerswithAcode(dgvCustomer, salesmanCode)
        Else
            objCustomer.loadBySearch(dgvCustomer, txtSearch.Text, salesmanCode)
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
            objCustomer.Load_CustomerswithAcode(dgvCustomer)

        End If
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Menu_Form.Load_MDI(DashBoard)
    End Sub

    Private Sub cboSalesMan_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboSalesMan.DrawItem
        DrawCodeNameCombo(sender, e, "ACODE", "ASALESMAN")
    End Sub
    Private Sub DrawCodeNameCombo(sender As Object, e As DrawItemEventArgs, codeField As String, nameField As String)

        If e.Index < 0 Then Exit Sub

        Dim cbo As ComboBox = CType(sender, ComboBox)
        Dim row As DataRowView = CType(cbo.Items(e.Index), DataRowView)

        Dim code As String = row(codeField).ToString()
        Dim name As String = row(nameField).ToString()

        Dim textToShow As String

        textToShow = code & " - " & name

        e.DrawBackground()
        Using b As New SolidBrush(e.ForeColor)
            e.Graphics.DrawString(textToShow, e.Font, b, e.Bounds)
        End Using
        e.DrawFocusRectangle()

    End Sub

    Private Sub cboSalesMan_TextChanged(sender As Object, e As EventArgs) Handles cboSalesMan.TextChanged
        Dim objCustomer As New CustomerClass

        Dim salesmanCode As String = ""

        If cboSalesMan.SelectedIndex >= 0 Then
            Dim row As DataRowView = CType(cboSalesMan.SelectedItem, DataRowView)
            salesmanCode = row("ACODE").ToString()
        End If

        If txtSearch.Text = "" Then
            objCustomer.Load_CustomerswithAcode(dgvCustomer, salesmanCode)
        Else
            objCustomer.loadBySearch(dgvCustomer, txtSearch.Text, salesmanCode)
        End If
    End Sub
End Class