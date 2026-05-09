Public Class CreateCustomerForm
    Public Property isNewCustomer As Boolean = False
    Private Sub CreateCustomerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadCombo()
        If isNewCustomer = True Then
            Dim objCustomer As New CustomerClass
            Dim lastCode As Integer = objCustomer.get_last_customer_code() + 1
            txtCSCode.Text = lastCode
        End If
    End Sub



    Private Sub loadCombo()
        Dim objCustomer As New CustomerClass
        objCustomer.load_area(cboAreaName)
        objCustomer.load_route(cboRouteName)

    End Sub

    Private Sub cboAreaName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAreaName.SelectedIndexChanged
        If cboAreaName.SelectedIndex = -1 Then
            txtCSAreaCode.Text = ""
        Else
            txtCSAreaCode.Text = cboAreaName.SelectedValue.ToString()
        End If
    End Sub

    Private Sub cboRouteName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRouteName.SelectedIndexChanged
        If cboRouteName.SelectedIndex = -1 Then
            txtCSRouteCode.Text = ""
        Else
            txtCSRouteCode.Text = cboRouteName.SelectedValue.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim objCustomer As New CustomerClass
        Dim isAdded As Boolean = objCustomer.addNewCustomer(CInt(txtCSCode.Text), txtCSName.Text, txtCSAddress.Text, txtCSAreaCode.Text, cboAreaName.Text, txtCSRouteCode.Text, cboRouteName.Text, txtCSSRCode.Text, txtCSSRName.Text, CDec(txtCSDiscount.Text), CDec(txtCSTerms.Text), CDec(txtCSFlour.Text), CDec(txtCSSugar.Text), CDec(txtCSOil.Text), CDec(txtCSing.Text), CDec(txtCSCreditLimit.Text), txtCustomerContact.Text, txtCSTelNo.Text)
        If True Then
            MessageBox.Show("Customer Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Else
            MessageBox.Show("Failed to add customer. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class