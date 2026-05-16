Public Class CreateProduct
    Public Property isNewProduct As Boolean = False
    Public Property ProductCode As String
    Private Sub CreateProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim obj As New Product_Class

        If isNewProduct = True Then

            txtProdCode.Text = ""
            Exit Sub

        End If

        Dim dt As DataTable = obj.loadBycode(ProductCode)

        If dt.Rows.Count > 0 Then

            txtProdCode.Text = dt.Rows(0)("PROD_CODE").ToString()
            txtProdDesc.Text = dt.Rows(0)("PRO_DES").ToString()
            txtProdCat.Text = dt.Rows(0)("PROD_CAT").ToString()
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

        End If

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim obj As New Product_Class

        If obj.addProduct(txtProdCode.Text, txtProdDesc.Text, txtProdCat.Text, txtProdClass.Text, CDec(txtProdQtyperCase.Text), CDec(txtProdPriceperCase.Text), CDec(txtProdPriceperPack.Text), CDec(txtProdCostperCase.Text), CDec(txtProdSOHperCase.Text), CDec(txtProdSOHperPack.Text), txtProdKoP.Text, txtProdDTG.Text, CDec(txtProdMinStock.Text)
        ) Then

            MessageBox.Show("Product Added Successfully")
            Me.Close()

        Else

            MessageBox.Show("Failed to add product")

        End If
    End Sub

    Private Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        Dim obj As New Product_Class

        If obj.updateProduct(
            txtProdCode.Text,
            txtProdDesc.Text,
            txtProdCat.Text,
            txtProdClass.Text,
            CDec(txtProdQtyperCase.Text),
            CDec(txtProdPriceperCase.Text),
            CDec(txtProdPriceperPack.Text),
            CDec(txtProdCostperCase.Text),
            CDec(txtProdSOHperCase.Text),
            CDec(txtProdSOHperPack.Text),
            txtProdKoP.Text,
            txtProdDTG.Text,
            CDec(txtProdMinStock.Text)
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
End Class