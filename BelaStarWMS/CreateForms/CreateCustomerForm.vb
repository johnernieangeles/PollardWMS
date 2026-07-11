Public Class CreateCustomerForm
    Public Property isNewCustomer As Boolean = False
    Public Property CustomerCode As String
    Private Sub CreateCustomerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True

        cboAreaCode.DrawMode = DrawMode.OwnerDrawFixed
        cboRouteCode.DrawMode = DrawMode.OwnerDrawFixed
        cboSalemanCode.DrawMode = DrawMode.OwnerDrawFixed

        cboAreaCode.DropDownStyle = ComboBoxStyle.DropDownList
        cboRouteCode.DropDownStyle = ComboBoxStyle.DropDownList
        cboSalemanCode.DropDownStyle = ComboBoxStyle.DropDownList

        loadCombo()

        If isNewCustomer = True Then
            txtCSCode.Enabled = True
            Dim objCustomer As New CustomerClass
            Dim lastCode As Integer = objCustomer.get_last_customer_code() + 1
            txtCSCode.Text = lastCode
            btnAdd.Enabled = True
        Else

            Dim objCustomer As New CustomerClass
            Dim dt As DataTable = objCustomer.loadByCode(CustomerCode)

            If dt.Rows.Count > 0 Then

                txtCSCode.Text = dt.Rows(0)("C_Code").ToString()
                txtCSName.Text = dt.Rows(0)("C_Name").ToString()
                txtCSAddress.Text = dt.Rows(0)("C_Address").ToString()

                txtAreaName.Text = dt.Rows(0)("C_AREACODE").ToString()
                cboAreaCode.Text = dt.Rows(0)("C_AREANAME").ToString()

                txtRouteName.Text = dt.Rows(0)("C_ROUTECOD").ToString()
                cboRouteCode.Text = dt.Rows(0)("C_ROUTENAM").ToString()

                txtSalesmanName.Text = dt.Rows(0)("C_SRNAME").ToString()
                cboSalemanCode.Text = dt.Rows(0)("C_SRCODE").ToString()

                txtCSDiscount.Text = dt.Rows(0)("S_DISCOUNT").ToString()
                txtCSTerms.Text = dt.Rows(0)("C_TERMS").ToString()

                txtCSFlour.Text = dt.Rows(0)("C_FLOUR").ToString()
                txtCSSugar.Text = dt.Rows(0)("C_SUGAR").ToString()
                txtCSOil.Text = dt.Rows(0)("C_OIL").ToString()
                txtCSing.Text = dt.Rows(0)("C_ING").ToString()

                txtCSCreditLimit.Text = dt.Rows(0)("C_CRLIMIT").ToString()

                txtCustomerContact.Text = dt.Rows(0)("C_CONTACT").ToString()
                txtCSTelNo.Text = dt.Rows(0)("C_TELNO").ToString()

                btnChange.Enabled = True
                btnDelete.Enabled = True

                FormatCurrencyTextBox(txtCSFlour)
                FormatCurrencyTextBox(txtCSOil)
                FormatCurrencyTextBox(txtCSSugar)
                FormatCurrencyTextBox(txtCSing)
                FormatCurrencyTextBox(txtCSCreditLimit)
            End If

        End If
    End Sub



    Private Sub loadCombo()
        Dim objCustomer As New CustomerClass
        objCustomer.load_area(cboAreaCode)
        objCustomer.load_route(cboRouteCode)
        objCustomer.load_Agent(cboSalemanCode)


    End Sub

    Private Sub cboAreaName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAreaCode.SelectedIndexChanged
        If cboAreaCode.SelectedIndex = -1 Then
            txtAreaName.Text = ""
        Else
            Dim drv As DataRowView = CType(cboAreaCode.SelectedItem, DataRowView)
            txtAreaName.Text = drv("Area_Name").ToString()
        End If
    End Sub

    Private Sub cboRouteName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRouteCode.SelectedIndexChanged
        If cboRouteCode.SelectedIndex = -1 Then
            txtRouteName.Text = ""
        Else
            Dim drv As DataRowView = CType(cboRouteCode.SelectedItem, DataRowView)
            txtRouteName.Text = drv("Route_Name").ToString()
        End If
    End Sub

    Private Sub cboSRname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSalemanCode.SelectedIndexChanged
        If cboSalemanCode.SelectedIndex = -1 Then
            txtSalesmanName.Text = ""
        Else
            Dim drv As DataRowView = CType(cboSalemanCode.SelectedItem, DataRowView)
            txtSalesmanName.Text = drv("ASALESMAN").ToString()
        End If
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim objCustomer As New CustomerClass



        If objCustomer.CustomerExists(CInt(txtCSCode.Text)) Then
            MessageBox.Show("Customer Code already exists. Please use a different code.",
                        "Duplicate Customer",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
            txtCSCode.Focus()
            Exit Sub
        End If

        If txtCSTerms.Text = "" OrElse CDec(txtCSTerms.Text) <= 0 Then
            MessageBox.Show("Terms is required.")
            txtCSTerms.Focus()
            Exit Sub
        End If

        Dim isAdded As Boolean = objCustomer.addNewCustomer(
    CInt(txtCSCode.Text),
    txtCSName.Text,
    txtCSAddress.Text,
    cboAreaCode.SelectedValue,
    txtAreaName.Text,
    cboRouteCode.SelectedValue,
    txtRouteName.Text,
    cboSalemanCode.SelectedValue,
    txtSalesmanName.Text,
    CDec(If(txtCSDiscount.Text = "", "0", txtCSDiscount.Text)),
    CDec(If(txtCSTerms.Text = "", "0", txtCSTerms.Text)),
    CDec(If(txtCSFlour.Text = "", "0", txtCSFlour.Text)),
    CDec(If(txtCSSugar.Text = "", "0", txtCSSugar.Text)),
    CDec(If(txtCSOil.Text = "", "0", txtCSOil.Text)),
    CDec(If(txtCSing.Text = "", "0", txtCSing.Text)),
    CDec(If(txtCSCreditLimit.Text = "", "0", txtCSCreditLimit.Text)),
    txtCustomerContact.Text,
    txtCSTelNo.Text)
        If True Then
            MessageBox.Show("Customer Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Masterfile_Logs.AddLog(
                "Customer",
                "Add",
                "Added Customer: " & txtCSCode.Text.Trim &
                " - " & txtCSName.Text.Trim)

            Me.Close()
        Else
            MessageBox.Show("Failed to add customer. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        Dim objCustomer As New CustomerClass


        If txtCSCode.Text <> CustomerCode Then

            If objCustomer.CustomerExists(txtCSCode.Text) Then
                MessageBox.Show("Product code already exists.")
                Exit Sub
            End If

        End If

        If txtCSTerms.Text = "" OrElse CDec(txtCSTerms.Text) <= 0 Then
            MessageBox.Show("Terms is required.")
            txtCSTerms.Focus()
            Exit Sub
        End If

        Dim isUpdated As Boolean = objCustomer.UpdateCustomer(
    CInt(CustomerCode),
    CInt(txtCSCode.Text),
    txtCSName.Text,
    txtCSAddress.Text,
    cboAreaCode.SelectedValue,
    txtAreaName.Text,
    cboRouteCode.SelectedValue,
    txtRouteName.Text,
    cboSalemanCode.SelectedValue,
    txtSalesmanName.Text,
    CDec(If(txtCSDiscount.Text = "", "0", txtCSDiscount.Text)),
    CDec(If(txtCSTerms.Text = "", "0", txtCSTerms.Text)),
    CDec(If(txtCSFlour.Text = "", "0", txtCSFlour.Text.Replace(",", ""))),
    CDec(If(txtCSSugar.Text = "", "0", txtCSSugar.Text.Replace(",", ""))),
    CDec(If(txtCSOil.Text = "", "0", txtCSOil.Text.Replace(",", ""))),
    CDec(If(txtCSing.Text = "", "0", txtCSing.Text.Replace(",", ""))),
    CDec(If(txtCSCreditLimit.Text = "", "0", txtCSCreditLimit.Text.Replace(",", ""))),
    txtCustomerContact.Text,
    txtCSTelNo.Text)
        If isUpdated Then
            MessageBox.Show("Customer Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Masterfile_Logs.AddLog(
                "Customer",
                "Update",
                "Updated Customer: " & txtCSCode.Text.Trim &
                " - " & txtCSName.Text.Trim)
            Me.Close()
        Else
            MessageBox.Show("Failed to update customer. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim objCustomer As New CustomerClass

            If objCustomer.deleteCustomer(CustomerCode) Then
                MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Masterfile_Logs.AddLog(
                "Customer",
                "Delete",
                "Deleted Customer: " & txtCSCode.Text.Trim &
                " - " & txtCSName.Text.Trim)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub

    Private Sub txtCSDiscount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSDiscount.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSDiscount.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSTerms_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSTerms.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSTerms.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSFlour_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSFlour.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSFlour.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSSugar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSSugar.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSSugar.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSOil_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSOil.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSOil.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSing_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSing.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSing.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSCreditLimit_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSCreditLimit.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSCreditLimit.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtCSTelNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCSTelNo.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtCSTelNo.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub txtCSDiscount_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSDiscount.Validating

    End Sub

    Private Sub txtCSFlour_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSFlour.Validating
        FormatCurrencyTextBox(txtCSFlour)
    End Sub

    Private Sub txtCSSugar_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSSugar.Validating
        FormatCurrencyTextBox(txtCSSugar)
    End Sub

    Private Sub txtCSOil_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSOil.Validating
        FormatCurrencyTextBox(txtCSOil)
    End Sub

    Private Sub txtCSing_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSing.Validating
        FormatCurrencyTextBox(txtCSing)
    End Sub

    Private Sub txtCSCreditLimit_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCSCreditLimit.Validating
        FormatCurrencyTextBox(txtCSCreditLimit)
    End Sub

    Private Sub FormatCurrencyTextBox(ByVal txt As System.Windows.Forms.TextBox)
        If txt.Text.Trim <> "" Then
            Dim value As Double
            If Double.TryParse(txt.Text.Replace(",", ""), value) Then
                txt.Text = value.ToString("N2")
            End If
        End If
    End Sub
    Private Sub cboAreaName_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboAreaCode.DrawItem
        DrawCodeNameCombo(sender, e, "Area_Code", "Area_Name")
    End Sub
    Private Sub cboRouteName_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboRouteCode.DrawItem
        DrawCodeNameCombo(sender, e, "Route_Code", "Route_Name")
    End Sub
    Private Sub cboSRname_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboSalemanCode.DrawItem
        DrawCodeNameCombo(sender, e, "ACODE", "ASALESMAN")
    End Sub

    Private Sub DrawCodeNameCombo(sender As Object, e As DrawItemEventArgs, codeField As String, nameField As String)

        If e.Index < 0 Then Exit Sub

        Dim cbo As ComboBox = CType(sender, ComboBox)
        Dim row As DataRowView = CType(cbo.Items(e.Index), DataRowView)

        Dim code As String = row(codeField).ToString()
        Dim name As String = row(nameField).ToString()

        Dim textToShow As String

        If cbo.DroppedDown Then
            textToShow = code & " - " & name
        Else
            textToShow = code
        End If

        e.DrawBackground()
        Using b As New SolidBrush(e.ForeColor)
            e.Graphics.DrawString(textToShow, e.Font, b, e.Bounds)
        End Using
        e.DrawFocusRectangle()

    End Sub
    Private Sub Combo_DropDownClosed(sender As Object, e As EventArgs) _
    Handles cboAreaCode.DropDownClosed, cboRouteCode.DropDownClosed, cboSalemanCode.DropDownClosed

        CType(sender, ComboBox).Invalidate()

    End Sub

    Private Sub CreateCustomerForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            e.SuppressKeyPress = True
        End If
    End Sub
End Class