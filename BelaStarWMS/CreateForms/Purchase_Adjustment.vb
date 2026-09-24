Public Class Purchase_Adjustment

    Public _poNo As String
    Public _PoDate As Date
    Public _prodCode As String
    Public _prodClass As String
    Public _qtycase As Decimal
    Public _qytpck As Decimal
    Public _class As String
    Public _classname As String


    Public Sub Purchase_Adjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'BelastarDataSet.PRODUCT1' table. You can move, or remove it, as needed.
        Me.PRODUCT1TableAdapter.Fill(Me.BelastarDataSet.PRODUCT1)
        'TODO: This line of code loads data into the 'BelastarDataSet.PRODUCT1' table. You can move, or remove it, as needed.
        Me.PRODUCT1TableAdapter.Fill(Me.BelastarDataSet.PRODUCT1)

        With KryptonDataGridView1
            Dim cellValue As String = _prodCode


            Dim getProduct As New Product_Class
            Dim dt As DataTable = getProduct.loadBycode(cellValue)
            For Each row In dt.Rows
                .Rows.Add(_prodCode, row("PRO_DES").ToString(), 0.00, _qtycase, _qytpck, _qtycase * row("PRICE_CASE").ToString())
            Next
        End With
    End Sub

    Private Sub KryptonDataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellEndEdit
        If KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = "" Then Exit Sub
        Dim cellValue As String = KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value


        Dim getProduct As New Product_Class
        Dim dt As DataTable = getProduct.loadBycode(cellValue)
        Dim price_packs As Decimal
        For Each row In dt.Rows
            KryptonDataGridView1.Rows(e.RowIndex).Cells("productdesc").Value = row("PRO_DES").ToString()
            If KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = 0 Then
                KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = row("COST_CASE").ToString()

            End If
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

    End Sub

    Private Sub Purchase_Adjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Dim getProduct As New Product_Class
        Dim insertlogs As New SalesEntry_Logs
        If KryptonDataGridView1.Rows.Count > 0 Then
            If e.KeyCode = Keys.F1 Then
                If MsgBox("Are you sure you want to Update Item From Purchase Order?", MsgBoxStyle.YesNo, "Confirm Receive") = MsgBoxResult.Yes Then
                    For Each row In KryptonDataGridView1.Rows
                        'If row("PONo").Value = "" Then Exit Sub
                        'Dim pono As String = row("poNO").Value
                        'Dim poDate As Date = row("poDate").Value
                        If row.cells("code").Value = "" Then Continue For
                        Dim prodCode As String = row.cells("code").Value
                        'Dim prodClass As String = row("ProdClass").Value
                        Dim qtyCase As Decimal = row.cells("cse").Value
                        Dim qtyPack As Decimal = row.cells("pack").Value

                        update_adjustment(_poNo, prodCode, qtyCase, qtyPack, row.cells("amount").Value)
                        getProduct.update_product_inv(_prodCode, _qtycase, _qytpck)
                        getProduct.update_product_inv_add(row.Cells("code").Value, qtyCase, qtyPack)

                        insertlogs.insertPurchaselogs("ADJUST", _poNo, _class, row.Cells("code").value, qtyCase, qtyPack, CDec(row.cells("amount").Value), CDec(row.cells("amount").Value), gUsersId, DateTime.Now,
                                                      row.cells("productdesc").Value, _classname, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                    Next

                    MessageBox.Show("Purchase Order Adjustment Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    KryptonDataGridView1.Rows.Clear()

                    With PurchaseAdjust
                        .KryptonDataGridView1.Rows.Clear()
                        .load_summary()
                    End With
                    Me.Close()
                End If
            End If
        Else
            MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Purchased Adjustment ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then

                Me.Close()
                Me.Dispose()
            End If
        End If
    End Sub



    Private Sub update_adjustment(po_no As String, prodcode As String, qtycase As Decimal, qtypck As Decimal, amount As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE TOP(1) PURHIST SET PRODUCTCOD = '" & prodcode & "' ,QUANTITY = " & qtycase & " ,QTY_PC = " & qtypck & ",AMOUNT = " & amount & " WHERE PO_NO = '" & _poNo & "' AND PRODUCTCOD = '" & _prodCode & "' AND QUANTITY = " & _qtycase & " AND QTY_PC = " & _qytpck & " AND CAST (PO_DATE AS DATE) = '" & _PoDate.Date.ToString("yyyy-MM-dd") & "'", CommandType.Text)
    End Sub

    Private Sub Purchase_Adjustment_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub
End Class