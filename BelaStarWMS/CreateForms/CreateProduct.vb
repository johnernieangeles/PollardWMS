Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class CreateProduct
    Public Property isNewProduct As Boolean = False
    Public Property ProductCode As String
    Private Sub CreateProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        loadCombo()
        Dim obj As New Product_Class

        If isNewProduct = True Then

            txtProdCode.Text = ""
            btnAdd.Enabled = True
            Exit Sub

        End If

        Dim dt As DataTable = obj.loadBycode(ProductCode)

        If dt.Rows.Count > 0 Then

            btnChange.Enabled = True
            btnDelete.Enabled = True
            'txtProdCode.Enabled = False

            txtProdCode.Text = dt.Rows(0)("PROD_CODE").ToString()
            txtProdDesc.Text = dt.Rows(0)("PRO_DES").ToString()
            cboProductCategory.Text = dt.Rows(0)("PROD_CAT").ToString()
            txtProdClass.Text = dt.Rows(0)("PROD_CLAS").ToString()

            txtProdQtyperCase.Text = dt.Rows(0)("QTY_CASE").ToString()
            txtProdPriceperCase.Text = dt.Rows(0)("PRICE_CASE").ToString()
            txtProdPriceperPack.Text = dt.Rows(0)("PRICE_PACK").ToString()
            txtProdCostperCase.Text = dt.Rows(0)("COST_CASE").ToString()

            txtProdSOHperCase.Text = dt.Rows(0)("STOCK_CASE").ToString()
            txtProdSOHperPack.Text = dt.Rows(0)("STOCK_PACK").ToString()

            txtProdKoP.Text = dt.Rows(0)("PROD_KIND").ToString()
            txtProdDTG.Text = dt.Rows(0)("DISC").ToString()
            txtProdMinStock.Text = dt.Rows(0)("MIN_STOCKS").ToString()

            FormatCurrencyTextBox(txtProdPriceperCase)
            FormatCurrencyTextBox(txtProdCostperCase)
            FormatCurrencyTextBox(txtProdPriceperPack)
            FormatCurrencyTextBox(txtProdDTG)
        End If

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim obj As New Product_Class

        If obj.CheckIfExists(txtProdCode.Text) Then
            MessageBox.Show("Product already exists.")
            Exit Sub
        End If

        If txtProdCode.Text = "" Then
            MessageBox.Show("Product Code is required.")
            txtProdCode.Focus()
            Exit Sub
        End If

        If txtProdQtyperCase.Text = "" OrElse CDec(txtProdQtyperCase.Text) <= 0 Then
            MessageBox.Show("Quantity per Case is required.")
            txtProdQtyperCase.Focus()
            Exit Sub
        End If

        If txtProdPriceperCase.Text = "" OrElse CDec(txtProdPriceperCase.Text) <= 0 Then
            MessageBox.Show("Price per Case is required.")
            txtProdPriceperCase.Focus()
            Exit Sub
        End If

        If txtProdPriceperPack.Text = "" OrElse CDec(txtProdPriceperPack.Text) <= 0 Then
            MessageBox.Show("Price per Pack is required.")
            txtProdPriceperPack.Focus()
            Exit Sub
        End If

        If txtProdCostperCase.Text = "" OrElse CDec(txtProdCostperCase.Text) <= 0 Then
            MessageBox.Show("Cost per Case is required.")
            txtProdCostperCase.Focus()
            Exit Sub
        End If

        If txtProdMinStock.Text = "" OrElse CDec(txtProdMinStock.Text) <= 0 Then
            MessageBox.Show("Minimum Stocks is required.")
            txtProdMinStock.Focus()
            Exit Sub
        End If


        If obj.addProduct(txtProdCode.Text,
                          txtProdDesc.Text,
                          cboProductCategory.SelectedValue,
                          txtProdClass.Text,
                          txtProdKoP.Text,
                          CDbl(txtProdPriceperCase.Text),
                          Val(txtProdQtyperCase.Text),
                          CDbl(txtProdPriceperPack.Text),
                          CDbl(txtProdCostperCase.Text),
                          Val(txtProdSOHperCase.Text),
                          Val(txtProdSOHperPack.Text),
                          Val(txtProdDTG.Text),
                          Val(txtProdMinStock.Text)
        ) Then

            MessageBox.Show("Product Added Successfully")
            Me.Close()

        Else

            MessageBox.Show("Failed to add product")

        End If
    End Sub

    Private Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        Dim obj As New Product_Class


        If txtProdCode.Text <> ProductCode Then

            If obj.CheckIfExists(txtProdCode.Text) Then
                MessageBox.Show("Product code already exists.")
                Exit Sub
            End If

        End If

        If obj.updateProduct(
            txtProdCode.Text,
            txtProdDesc.Text,
            cboProductCategory.Text,
            txtProdClass.Text,
            txtProdKoP.Text,
            CDec(txtProdPriceperCase.Text),
            CDec(txtProdQtyperCase.Text),
            CDec(txtProdPriceperPack.Text),
            CDec(txtProdCostperCase.Text),
            CDec(txtProdSOHperCase.Text),
            CDec(txtProdSOHperPack.Text),
            txtProdDTG.Text,
            CDec(txtProdMinStock.Text),
            ProductCode
        ) Then

            MessageBox.Show("Product Updated Successfully")
            Me.Close()

        Else

            MessageBox.Show("Update Failed")

        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
    "Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New Product_Class

            If obj.deleteProduct(ProductCode) Then
                MessageBox.Show("product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub

    Private Sub txtProdQtyperCase_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdQtyperCase.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdQtyperCase.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdPriceperCase_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdPriceperCase.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdPriceperCase.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdPriceperPack_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdPriceperPack.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdPriceperPack.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdCostperCase_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdCostperCase.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdCostperCase.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdSOHperCase_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdSOHperCase.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdSOHperCase.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdSOHperPack_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdSOHperPack.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdSOHperPack.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdDTG_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdDTG.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdDTG.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub txtProdMinStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtProdMinStock.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtProdMinStock.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub cboProductCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProductCategory.SelectedIndexChanged
        If cboProductCategory.SelectedValue IsNot Nothing AndAlso
       Not TypeOf cboProductCategory.SelectedValue Is DataRowView Then

            txtProdKoP.Text = cboProductCategory.SelectedValue.ToString()

        End If
    End Sub

    Private Sub loadCombo()
        Dim objProduct As New Product_Class
        objProduct.load_productcategory(cboProductCategory)


    End Sub

    Private Sub txtProdPriceperCase_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtProdPriceperCase.Validating
        FormatCurrencyTextBox(txtProdPriceperCase)
    End Sub

    Private Sub txtProdCostperCase_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtProdCostperCase.Validating
        FormatCurrencyTextBox(txtProdCostperCase)
    End Sub

    Private Sub txtProdPriceperPack_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtProdPriceperPack.Validating
        FormatCurrencyTextBox(txtProdPriceperPack)
    End Sub
    Private Sub txtProdDTG_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtProdDTG.Validating
        FormatCurrencyTextBox(txtProdDTG)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub FormatCurrencyTextBox(ByVal txt As System.Windows.Forms.TextBox)
        If txt.Text.Trim <> "" Then
            Dim value As Double
            If Double.TryParse(txt.Text.Replace(",", ""), value) Then
                txt.Text = value.ToString("N2")
            End If
        End If
    End Sub


End Class