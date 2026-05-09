Public Class CreatePurchaseOrder
    Public is_new As Boolean
    Private Sub CreatePurchaseOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub KryptonDataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellEndEdit
        If KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = "" Then Exit Sub
        Dim cellValue As String = KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value


        Dim getProduct As New Product_Class
        Dim dt As DataTable = getProduct.loadBycode(cellValue)
        Dim price_packs As Decimal
        For Each row In dt.Rows
            KryptonDataGridView1.Rows(e.RowIndex).Cells("productdesc").Value = row("PRO_DES").ToString()
            KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = row("PRICE_CASE").ToString()

            price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = 0.00


        Next


        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value) = False Then
            Exit Sub
        Else
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value * KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value).ToString("N2")

        End If

        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value) = False Then
            Exit Sub
        Else
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value + (price_packs * KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value)).ToString("N2")
        End If
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        lblFreight.Text = 0.00
        txtTotalCase.Text = 0.00
        For Each row2 In KryptonDataGridView1.Rows
            txtTotalCase.Text = CDbl(txtTotalCase.Text) + CDbl(row2.cells("cse").Value).ToString("N2")
            lblGrossTotal.Text = (CDbl(row2.cells("amount").Value) + lblGrossTotal.Text).ToString("N2")
            lblDiscount.Text = CDbl(CDbl(lblDiscount.Text) + (CDbl(txtDiscount.Text) / 100 * CDbl(row2.cells("amount").Value))).ToString("N2")

        Next
        lblFreight.Text = CDbl(txtFreight.Text).ToString("N2") * (txtTotalCase.Text)
        lblNetTotal.Text = CDbl(lblGrossTotal.Text - (CDbl(lblDiscount.Text) + CDbl(lblFreight.Text))).ToString("N2")
    End Sub

    Private Sub CreatePurchaseOrder_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F1 Then
            If KryptonDataGridView1.Rows.Count = 0 Then
                MessageBox.Show("Please Add Product To Continue", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)


            ElseIf txtReceiptNo.Text = "" Then
                MessageBox.Show("Please enter receipt number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtReceiptNo.Focus()
                Exit Sub
            ElseIf txtSupplier.Text = "" Then

                MessageBox.Show("Please enter supplier code", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtSupplier.Focus()
                Exit Sub
            ElseIf txtRrno.Text = "" Then
                MessageBox.Show("Please enter RR number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtRrno.Focus()
                Exit Sub


            Else
                If KryptonDataGridView1.Rows.Count > 0 Then
                    Dim getProduct As New Product_Class
                    For Each row In KryptonDataGridView1.Rows
                        Dim dt As DataTable = getProduct.loadBycode(row.cells("code").Value)
                        If row.cells("code").Value = "" Then Continue For
                        Insert_update_purchase_order(txtReceiptNo.Text, dtppodate.Value, row.Cells("Code").Value, txtSupplier.Text, row.Cells("cse").Value, row.Cells("pack").Value, lblFreight.Text, txtDiscount.Text, row.Cells("amount").Value, row.Cells("pricecase").Value, txtRrno.Text)
                        getProduct.update_product_inv_add(row.cells("code").Value, row.Cells("cse").Value, row.Cells("pack").Value)
                    Next
                    MessageBox.Show("Transaction saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    clearFields()
                End If
            End If
        End If
    End Sub
    Public Sub clearFields()
        txtReceiptNo.Text = ""
        txtSupplier.Text = ""
        txtRrno.Text = ""
        dtppodate.Value = DateTime.Now
        txtFreight.Text = 0.00
        txtDiscount.Text = 0.00
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        txtTotalCase.Text = 0.00
        KryptonDataGridView1.Rows.Clear()
    End Sub

    Public Sub Insert_update_purchase_order(receiptno As String, podate As Date, prodcode As String, supplier As String, qtycase As Decimal, qtypck As Decimal, freight As Decimal,
                                            disrate As Decimal, amount As Decimal, pricecase As Decimal, rrno As String)
        Dim con As New DB_Class


        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim cmd As OleDb.OleDbCommand
        conn.Open()
        cmd = New OleDb.OleDbCommand("sp_Insert_update_PurchaseHistory", conn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@PO_NO", receiptno)
        cmd.Parameters.AddWithValue("@PO_DATE", podate)
        cmd.Parameters.AddWithValue("@PRODUCTCOD", prodcode)
        cmd.Parameters.AddWithValue("@PROD_CLASS", supplier)
        cmd.Parameters.AddWithValue("@QUANTITY", qtycase)
        cmd.Parameters.AddWithValue("@QTY_PC", qtypck)
        cmd.Parameters.AddWithValue("@FREIGHT", freight)
        cmd.Parameters.AddWithValue("@DISRATE", disrate)
        cmd.Parameters.AddWithValue("@AMOUNT", amount)
        cmd.Parameters.AddWithValue("@PER_CASE", pricecase)
        cmd.Parameters.AddWithValue("@RRNO", rrno)


        cmd.ExecuteNonQuery()


        cmd.Dispose()
        conn.Close()
        conn.Dispose()

    End Sub

    Private Sub txtReceiptNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtReceiptNo.KeyDown

    End Sub
End Class