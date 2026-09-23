Public Class WareHouseReceiving
    Private Sub PurchaseAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PurchaseAdjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Purchased Adjustment ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then

                Me.Close()
                Me.Dispose()
            End If
        End If
            If e.KeyCode = Keys.Enter Then
            Dim dt As DataTable = load_summary()
            KryptonDataGridView1.Rows.Clear()
            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    KryptonDataGridView1.Rows.Add(row("PO_NO").ToString(), row("PO_DATE").ToString(), row("PRODUCTCOD").ToString(), row("PROD_CLASS").ToString, row("QUANTITY"), row("QTY_PC"))
                Next

            Else
                MessageBox.Show("No data found for the given PO Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        End If
        Dim getProduct As New Product_Class
        If e.KeyCode = Keys.F1 Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                If MsgBox("Are you sure you want to Receive Purchase Order?", MsgBoxStyle.YesNo, "Confirm Receive") = MsgBoxResult.Yes Then
                    For Each row In KryptonDataGridView1.Rows
                        'If row.Cells("productCod").Value = "" Then Continue For
                        'Dim getProduct As New Product_Class
                        'Dim dt As DataTable = getProduct.loadBycode(row.Cells("productCod").Value)
                        'Dim amount As Decimal
                        'Dim price_packs As Decimal = CDbl(dt.Rows(0)("PRICE_PACK").ToString()).ToString("N2")
                        'Dim dt2 As DataTable = load_prod_details(row.Cells("productCod").Value, row.Cells("poNo").Value)

                        'If dt2.Rows.Count > 0 Then
                        '    amount = CDbl(((row.Cells("quantity").Value * dt2.Rows(0)("per_case").ToString()) + (row.Cells("qtypc").Value * price_packs)) - (row.Cells("quantity").Value * dt2.Rows(0)("Freight").ToString())).ToString("N2")
                        'End If
                        'getProduct.update_product_inv(row.Cells("productCod").Value, dt2.Rows(0)("Quantity"), dt2.Rows(0)("Qty_pc"))
                        'update_adjustment(row.Cells("poNo").Value, row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value, amount)


                        'getProduct.update_product_inv_add(row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)
                        If row.Cells("poNO").Value = "" Then Continue For
                        Dim dt As DataTable = load_summary_code_Product(row.Cells("poNO").Value, row.cells("productCod").Value)
                        Dim qtycasetoupdate As Decimal
                        Dim qtypackstoupdate As Decimal


                        Dim insertlogs As New SalesEntry_Logs
                        Dim price As Decimal = 0
                        Dim total As Decimal = 0
                        Dim proddesc As String = ""
                        Dim class_ As String = ""
                        Dim classname As String = ""

                        For Each row1 In dt.Rows
                            price = row1("PER_CASE").ToString
                            total = row1("AMOUNT").ToString()
                        Next


                        Receive_Order(row.Cells("poNO").Value, row.Cells("poDate").Value, row.Cells("productCod").Value, row.Cells("prodClass").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)

                        Dim dt2 As DataTable = getProduct.loadBycode(row.Cells("productCod").Value)
                        For Each row2 In dt2.Rows
                            proddesc = row2("PRO_DES").ToString()

                            Dim salesCat As Integer = row2("PROD_CAT").ToString()
                            Dim salesClass As String = row2("PROD_CLAS").ToString()
                            Dim pricepack As Decimal = row2("PRICE_PACK").ToString()
                            Dim qtyCase As Decimal = CDbl(row2("QTY_CASE").ToString())
                            Dim invcase As Decimal = CDbl(row2("STOCK_CASE").ToString())
                            Dim invpack As Decimal = CDbl(row2("STOCK_PACK").ToString())
                            If invpack + row.cells("qtypc").Value >= qtyCase Then

                                Dim addedCase As Integer = CInt(Math.Floor((invpack + CInt(row.Cells("qtypc").Value)) / qtyCase))

                                qtycasetoupdate = invcase + (row.cells("quantity").Value + addedcase)
                                qtypackstoupdate = (invpack + row.cells("qtypc").Value) - (qtyCase * addedcase)
                                getProduct.update_product_inv_new(row.cells("productCod").Value, qtycasetoupdate, qtypackstoupdate)

                            Else

                                getProduct.update_product_inv_add(row.cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)
                            End If
                        Next


                        Dim dt3 As DataTable = load_Supplier(row.cells("prodClass").Value)

                        For Each row3 In dt3.Rows
                            class_ = row3("CLASS").ToString()
                            classname = row3("CLASSNAME").ToString()
                        Next
                        insertlogs.insertPurchaselogs("RECEIVE", row.Cells("poNO").Value, class_, row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value, price, total, gUsersId, DateTime.Now,
                                                      proddesc, classname, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                        '   Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value)
                    Next
                End If
                MessageBox.Show("Received Order Succesfully Sync Into Inventory", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                KryptonDataGridView1.Rows.Clear()

                txtPoNumber.Text = ""
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

    End Sub

    Private Sub Receive_Order(PoNO As String, PoDate As Date, prodCode As String, prodClass As String, quantity As Decimal, qty_pc As Decimal)
        Dim con As New DB_Class


        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim cmd As OleDb.OleDbCommand
        conn.Open()
        cmd = New OleDb.OleDbCommand("sp_Insert_update_PurchaseHistory_FROM_TEMP", conn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@PO_NO", PoNO)
        cmd.Parameters.AddWithValue("@PO_DATE", PoDate)
        cmd.Parameters.AddWithValue("@PRODUCTCOD", prodCode)
        cmd.Parameters.AddWithValue("@PROD_CLASS", prodClass)
        cmd.Parameters.AddWithValue("@QUANTITY", quantity)
        cmd.Parameters.AddWithValue("@QTY_PC", qty_pc)

        cmd.ExecuteNonQuery()


        cmd.Dispose()
        conn.Close()
        conn.Dispose()
    End Sub

    Private Sub Delete_Order(PoNO As String, PoDate As Date, prodCode As String, prodClass As String)
        Dim con As New DB_Class
        con.ExecuteNonQuery("DELETE FROM PURCHASE WHERE PO_NO = '" & PoNO & "' AND PRODUCTCOD = '" & prodCode & "'   and PROD_CLASS = '" & prodClass & "'", CommandType.Text)
    End Sub


    Private Function load_summary() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURCHASE WHERE PO_NO = '" & txtPoNumber.Text & "' ", CommandType.Text)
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
    Private Function load_Supplier(classname As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT CLASS,CLASSNAME,CONCAT(CLASS,' - ',CLASSNAME) as DISPLAY FROM DISCOUNT WHERE CLASS = '" & classname & "' ", CommandType.Text)
        Return dt
    End Function
    Private Function load_summary_code_Product(po As String, prodcode As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURCHASE WHERE PO_NO = '" & po & "' and PRODUCTCOD = '" & prodcode & "'", CommandType.Text)
        Return dt
    End Function
End Class