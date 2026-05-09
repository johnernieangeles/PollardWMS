Public Class PurchaseAdjustment
    Private Sub PurchaseAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PurchaseAdjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim dt As DataTable = load_summary()

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    KryptonDataGridView1.Rows.Add(row("PO_NO").ToString(), row("PO_DATE").ToString(), row("PRODUCTCOD").ToString(), row("PROD_CLASS").ToString, row("QUANTITY"), row("QTY_PC"))
                Next

            Else
                MessageBox.Show("No data found for the given PO Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        End If

        If e.KeyCode = Keys.F1 Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                For Each row In KryptonDataGridView1.Rows
                    If row.Cells("productCod").Value = "" Then Continue For
                    Dim getProduct As New Product_Class
                    Dim dt As DataTable = getProduct.loadBycode(row.Cells("productCod").Value)
                    Dim amount As Decimal
                    Dim price_packs As Decimal = CDbl(dt.Rows(0)("PRICE_PACK").ToString()).ToString("N2")
                    Dim dt2 As DataTable = load_prod_details(row.Cells("productCod").Value, row.Cells("poNo").Value)

                    If dt2.Rows.Count > 0 Then
                        amount = CDbl(((row.Cells("quantity").Value * dt2.Rows(0)("per_case").ToString()) + (row.Cells("qtypc").Value * price_packs)) - (row.Cells("quantity").Value * dt2.Rows(0)("Freight").ToString())).ToString("N2")
                    End If
                    getProduct.update_product_inv(row.Cells("productCod").Value, dt2.Rows(0)("Quantity"), dt2.Rows(0)("Qty_pc"))
                    update_adjustment(row.Cells("poNo").Value, row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value, amount)


                    getProduct.update_product_inv_add(row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)

                Next
                MessageBox.Show("Adjustment saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                KryptonDataGridView1.Rows.Clear()
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub


    Private Function load_summary() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PO_NO = '" & txtPoNumber.Text & "' ", CommandType.Text)
        Return dt
    End Function
    Private Function load_prod_details(prodcode As String, pono As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PRODUCTCOD = '" & prodcode & "' AND PO_NO = '" & pono & "'", CommandType.Text)
        Return dt
    End Function
    Private Sub update_adjustment(po_no As String, prodcode As String, qtycase As Decimal, qtypck As Decimal, amount As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PURHIST SET QUANTITY = " & qtycase & " ,QTY_PC = " & qtypck & ",AMOUNT = " & amount & " WHERE PO_NO = '" & po_no & "' AND PRODUCTCOD = '" & prodcode & "'", CommandType.Text)
    End Sub
End Class