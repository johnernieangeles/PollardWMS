Public Class CreateSalesDataEntry
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerCode.KeyDown

        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
            Dim geCustomer As New CustomerClass
            Dim dt As DataTable = geCustomer.loadByCode(txtCustomerCode.Text)

            For Each row In dt.Rows
                txtCustomerName.Text = row("C_Name").ToString()
                txtAreaName.Text = row("C_AreaName").ToString()
                txtRoute.Text = row("C_RouteNam").ToString()
                txtSalesmanCode.Text = row("C_SRname").ToString()
                txtCRLimit.Text = row("C_Crlimit").ToString()
                txtAr.Text = ""
                txtPdc.Text = ""
                txtCRLbal.Text = ""
                txtSalesInvoice.Text = ""
                txtDiscountRate.Text = row("s_Discount").ToString()
                txtTerms.Text = row("C_Terms").ToString()
                txtDueDate.Value = DateTime.Now

            Next



        End If
    End Sub

    Private Sub KryptonDataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellEndEdit

        If KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = "" Then Exit Sub
        Dim cellValue As String = KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value

        Dim getProduct As New Product_Class
        Dim dt As DataTable = getProduct.loadBycode(cellValue)
        Dim price_packs As Decimal
        For Each row In dt.Rows
            KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductDescription").Value = row("PRO_DES").ToString()
            KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = row("PRICE_CASE").ToString()
            KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = row("DISC").ToString()
            price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = 0.00
            lblQuantityCase.Text = CDbl(row("Stock_Case").ToString()).ToString("N2")
            lblQuantityPacks.Text = CDbl(row("Stock_Pack").ToString()).ToString("N2")

        Next
        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value) = False Then
            Exit Sub
        Else
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value * KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value

        End If

        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value) = False Then
            Exit Sub
        Else
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value + (price_packs * KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value)).ToString("N2")
        End If
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        For Each row2 In KryptonDataGridView1.Rows

            lblGrossTotal.Text = (CDbl(row2.cells("amount").Value) + lblGrossTotal.Text).ToString("N2")
            lblDiscount.Text = CDbl(CDbl(lblDiscount.Text) + (CDbl(row2.cells("discount").Value) / 100 * CDbl(row2.cells("amount").Value))).ToString("N2")
            lblNetTotal.Text = CDbl(lblGrossTotal.Text - lblDiscount.Text).ToString("N2")
            lblQuantityCase.Text = CDbl(lblQuantityCase.Text - CDbl(row2.cells("ProductCase").Value)).ToString("N2")
            lblQuantityPacks.Text = CDbl(lblQuantityPacks.Text - CDbl(row2.cells("packs").Value)).ToString("N2")
        Next
    End Sub

    Private Sub CreateSalesDataEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        clearFields()
        Dim csclass As New CustomerClass
        csclass.load_area(txtAreaName)
        csclass.load_route(txtRoute)
        csclass.load_Agent(txtSalesmanCode)
    End Sub

    Private Sub CreateSalesDataEntry_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F1 Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                Dim newid As Integer = get_lastId()
                If txtSalesInvoice.Text = "" Then
                    MessageBox.Show("Please enter sales invoice number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                For Each row In KryptonDataGridView1.Rows
                    Dim getProduct As New Product_Class
                    If row.cells("code").Value = "" Then Continue For
                    Dim dt As DataTable = getProduct.loadBycode(row.cells("code").Value)
                    Dim salesCat As Integer = dt.Rows(0)("PROD_CAT").ToString()
                    Dim salesClass As String = dt.Rows(0)("PROD_CLAS").ToString()
                    Dim pricepack As Decimal = dt.Rows(0)("PRICE_PACK").ToString()
                    Save_transaction(txtSalesInvoice.Text, txtDueDate.Value, txtCustomerCode.Text, txtSalesmanCode.SelectedValue, txtAreaName.SelectedValue, txtRoute.SelectedValue, row.cells("code").Value, row.cells("ProductDescription").Value,
                                     row.cells("ProductCase").Value, row.cells("packs").Value, row.cells("amount").Value, row.cells("price").Value, row.cells("discount").Value, salesCat, salesClass, CDbl(lblDiscount.Text))

                    getProduct.update_product_inv(row.cells("code").Value, row.cells("ProductCase").Value, row.cells("packs").Value)
                Next
                MessageBox.Show("Transaction saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                clearFields()
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Public Sub clearFields()
        txtCustomerCode.Text = ""
        txtCustomerName.Text = ""
        txtAreaName.Text = ""
        txtRoute.Text = ""
        txtSalesmanCode.Text = ""
        txtCRLimit.Text = ""
        txtAr.Text = ""
        txtPdc.Text = ""
        txtCRLbal.Text = ""
        txtSalesInvoice.Text = ""
        txtDiscountRate.Text = ""
        txtTerms.Text = ""
        txtDueDate.Text = DateTime.Now
        lblQuantityCase.Text = "0.00"
        lblQuantityPacks.Text = "0.00"
        lblGrossTotal.Text = "0.00"
        lblDiscount.Text = "0.00"
        lblNetTotal.Text = "0.00"
        KryptonDataGridView1.Rows.Clear()
    End Sub
    Public Sub Save_transaction(salesInv As Integer, salesDate As Date, custcode As String, srcode As String, areacode As String, routecode As String, prodcode As String,
                                    prodDesc As String, qtycase As Decimal, qtypack As Decimal, salesamt As Decimal, pricecase As Decimal, discase As Decimal, salescat As Integer, sclass As String, discount As Decimal)

        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim cmd As OleDb.OleDbCommand
        conn.Open()
        cmd = New OleDb.OleDbCommand("sp_insert_Update_saleshistory", conn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@salesinv", salesInv)
        cmd.Parameters.AddWithValue("@salesDate", salesDate)
        cmd.Parameters.AddWithValue("@custCode", custcode)
        cmd.Parameters.AddWithValue("@srcode", srcode)
        cmd.Parameters.AddWithValue("@areacode", areacode)
        cmd.Parameters.AddWithValue("@routecode", routecode)
        cmd.Parameters.AddWithValue("@prodCode", prodcode)
        cmd.Parameters.AddWithValue("@prodDesc", prodDesc)
        cmd.Parameters.AddWithValue("@qtyCase", qtycase)
        cmd.Parameters.AddWithValue("@qtyPack", qtypack)
        cmd.Parameters.AddWithValue("@salesamt", salesamt)
        cmd.Parameters.AddWithValue("@pricecase", pricecase)
        cmd.Parameters.AddWithValue("@discase", discase)
        cmd.Parameters.AddWithValue("@salesCat", salescat)
        cmd.Parameters.AddWithValue("@sclass", sclass)
        cmd.Parameters.AddWithValue("@discount", discount)

        cmd.ExecuteNonQuery()

        cmd.Dispose()
        conn.Close()
        conn.Dispose()

        ' 

        'clearFields()
    End Sub

    Public Function get_lastId() As Integer
        Dim con As New DB_Class
        Dim Newid As Integer = 0
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP 1 SALES_INV FROM SALEHIST ORDER BY SALES_INV DESC", CommandType.Text)
        If dt.Rows.Count > 0 Then
            Dim lastId As String = dt.Rows(0)("SALES_INV").ToString()
            Newid = lastId + 1

        Else
            Newid = "000001"
        End If
        Return Newid
    End Function


End Class