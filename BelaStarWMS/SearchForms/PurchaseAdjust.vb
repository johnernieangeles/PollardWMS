Public Class PurchaseAdjust
    Private Sub PurchaseAdjust_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PurchaseAdjust_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Exit Purchased Adjustment ?", MsgBoxStyle.YesNo, "Confirm Exit") = MsgBoxResult.Yes Then

                Me.Close()
                Me.Dispose()
            End If
        End If
        If e.KeyCode = Keys.Enter Then

            KryptonDataGridView1.Rows.Clear()
            load_summary()
        End If
        Dim getProduct As New Product_Class
        If e.KeyCode = Keys.F1 Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                If MsgBox("Are you sure you want to Update Item From Purchase Order?", MsgBoxStyle.YesNo, "Confirm Receive") = MsgBoxResult.Yes Then
                    ' For Each row In KryptonDataGridView1.Rows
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
                    'If row.Cells("poNO").Value = "" Then Continue For
                    '    '     Receive_Order(row.Cells("poNO").Value, row.Cells("poDate").Value, row.Cells("productCod").Value, row.Cells("prodClass").Value)
                    '    getProduct.update_product_inv_add(row.cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)

                    'Next

                    '    Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value)
                    If KryptonDataGridView1.SelectedRows.Count = 0 Then Exit Sub
                    With KryptonDataGridView1.SelectedRows.Item(0)
                        If .Cells("PONo").Value = "" Then Exit Sub
                        'Delete_Order(.Cells("poNO").Value, .Cells("poDate").Value, .Cells("productCod").Value, .Cells("ProdClass").Value)
                        Dim pono As String = .Cells("poNO").Value
                        Dim poDate As Date = .Cells("poDate").Value
                        Dim prodCode As String = .Cells("productCod").Value
                        Dim prodClass As String = .Cells("ProdClass").Value
                        Dim qtyCase As Decimal = .Cells("quantity").Value
                        Dim qtyPck As Decimal = .Cells("qtypc").Value
                        Dim classcode As String = ""
                        Dim classNM As String = ""
                        Dim dt3 As DataTable = load_Supplier(.Cells("prodClass").Value)

                        For Each row3 In dt3.Rows
                            classcode = row3("CLASS").ToString()
                            classNM = row3("CLASSNAME").ToString()
                        Next

                        With Purchase_Adjustment
                            ._poNo = pono
                            ._PoDate = poDate
                            ._prodCode = prodCode
                            ._prodClass = prodClass
                            ._qtycase = qtyCase
                            ._qytpck = qtyPck
                            ._class = classcode
                            ._classname = classNM
                            .StartPosition = FormStartPosition.CenterScreen
                            .ShowDialog()
                        End With

                    End With

                End If
                '  MessageBox.Show("Received Order Succesfully Sync Into Inventory", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ' KryptonDataGridView1.Rows.Clear()
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
        If e.KeyCode = Keys.Delete Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                If MsgBox("Are you sure you want to Delete Item From Purchase Order ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                    'For Each row In KryptonDataGridView1.Rows
                    '    If row.Cells("poNO").Value = "" Then Continue For
                    '    Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value)
                    With KryptonDataGridView1.SelectedRows.Item(0)
                        If .Cells("PONo").Value = "" Then Exit Sub
                        Dim dt As DataTable = load_summary_code_Product(.Cells("poNO").Value, .Cells("productCod").Value)

                        Dim qtyCase As Decimal = .Cells("quantity").Value
                        Dim qtyPck As Decimal = .Cells("qtypc").Value
                        Delete_Order(.Cells("poNO").Value, .Cells("poDate").Value, .Cells("productCod").Value, .Cells("ProdClass").Value, qtyCase, qtyPck)
                        'getProduct.update_product_inv(.Cells("productCod").Value, qtyCase, qtyPck)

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
                        Dim qtycasetoupdate As Decimal
                        Dim qtypackstoupdate As Decimal

                        Dim dt2 As DataTable = getProduct.loadBycode(.Cells("productCod").Value)

                        For Each row2 In dt2.Rows
                            proddesc = row2("PRO_DES").ToString()

                            Dim salesCat As Integer = row2("PROD_CAT").ToString()
                            Dim salesClass As String = row2("PROD_CLAS").ToString()
                            Dim pricepack As Decimal = row2("PRICE_PACK").ToString()
                            Dim qtyCases As Decimal = CDbl(row2("QTY_CASE").ToString())
                            Dim invcase As Decimal = CDbl(row2("STOCK_CASE").ToString())
                            Dim invpack As Decimal = CDbl(row2("STOCK_PACK").ToString())
                            If invpack + .Cells("qtypc").Value >= qtyCases Then

                                Dim addedcase As Integer = CInt(Math.Floor((invpack + CInt(.Cells("qtypc").Value)) / qtyCases))

                                qtycasetoupdate = (invcase - .Cells("quantity").Value) - 1
                                qtypackstoupdate = (invpack + qtyCases) - .Cells("qtypc").Value
                                getProduct.update_product_inv_new(.Cells("productCod").Value, qtycasetoupdate, qtypackstoupdate)

                            Else

                                getProduct.update_product_inv(.Cells("productCod").Value, .Cells("quantity").Value, .Cells("qtypc").Value)
                            End If
                        Next

                        Dim dt3 As DataTable = load_Supplier(.cells("prodClass").Value)

                        For Each row3 In dt3.Rows
                            class_ = row3("CLASS").ToString()
                            classname = row3("CLASSNAME").ToString()
                        Next
                        insertlogs.insertPurchaselogs("DELETE", .Cells("poNO").Value, class_, .Cells("productCod").Value, .Cells("quantity").Value, .Cells("qtypc").Value, price, total, gUsersId, DateTime.Now,
                                                      proddesc, classname, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                        '   Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value)

                    End With
                    ' Next



                End If
                MessageBox.Show("Cancel Purchased Succesfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ''KryptonDataGridView1.Rows.Clear()
                'load_summary()
                Dim rowIndex As Integer = KryptonDataGridView1.SelectedRows(0).Index
                KryptonDataGridView1.Rows.RemoveAt(rowIndex)
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

        If e.KeyCode = Keys.F2 Then
            If KryptonDataGridView1.Rows.Count > 0 Then
                If MsgBox("Are you sure you want to Delete All Item From Purchase Order ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                    For Each row In KryptonDataGridView1.Rows
                        If row.Cells("poNO").Value = "" Then Continue For
                        Dim dt As DataTable = load_summary_code_Product(row.Cells("poNO").Value, row.Cells("productCod").Value)

                        Dim qtyCase As Decimal = row.Cells("quantity").Value
                        Dim qtyPck As Decimal = row.Cells("qtypc").Value
                        Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value, qtyCase, qtyPck)
                        'getProduct.update_product_inv(row.Cells("productCod").Value, qtyCase, qtyPck)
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

                        Dim qtycasetoupdate As Decimal
                        Dim qtypackstoupdate As Decimal

                        Dim dt2 As DataTable = getProduct.loadBycode(row.Cells("productCod").Value)

                        For Each row2 In dt2.Rows
                            proddesc = row2("PRO_DES").ToString()

                            Dim salesCat As Integer = row2("PROD_CAT").ToString()
                            Dim salesClass As String = row2("PROD_CLAS").ToString()
                            Dim pricepack As Decimal = row2("PRICE_PACK").ToString()
                            Dim qtyCases As Decimal = CDbl(row2("QTY_CASE").ToString())
                            Dim invcase As Decimal = CDbl(row2("STOCK_CASE").ToString())
                            Dim invpack As Decimal = CDbl(row2("STOCK_PACK").ToString())
                            If invpack + row.Cells("qtypc").Value >= qtyCases Then

                                Dim addedcase As Integer = CInt(Math.Floor((invpack + CInt(row.Cells("qtypc").Value)) / qtyCases))

                                qtycasetoupdate = (invcase - row.Cells("quantity").Value) - 1
                                qtypackstoupdate = (invpack + qtyCases) - row.Cells("qtypc").Value
                                getProduct.update_product_inv_new(row.Cells("productCod").Value, qtycasetoupdate, qtypackstoupdate)

                            Else

                                getProduct.update_product_inv(row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value)
                            End If
                        Next

                        Dim dt3 As DataTable = load_Supplier(
                            row.cells("prodClass").Value)

                        For Each row3 In dt3.Rows
                            class_ = row3("CLASS").ToString()
                            classname = row3("CLASSNAME").ToString()
                        Next
                        insertlogs.insertPurchaselogs("CANCEL", row.Cells("poNO").Value, class_, row.Cells("productCod").Value, row.Cells("quantity").Value, row.Cells("qtypc").Value, price, total, gUsersId, DateTime.Now,
                                                      proddesc, classname, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                        '   Delete_Order(row.Cells("poNO").Value, CDate(row.Cells("poDate").Value), row.Cells("productCod").Value, row.Cells("prodClass").Value)

                    Next
                End If
                KryptonDataGridView1.Rows.Clear()
                load_summary()
            Else
                MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If


    End Sub

    Private Sub Delete_Order(PoNO As String, PoDate As Date, prodCode As String, prodClass As String, qtycase As Decimal, qtypacl As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("DELETE TOP(1) FROM PURHIST WHERE PO_NO = '" & PoNO & "' AND PRODUCTCOD = '" & prodCode & "'   and PROD_CLASS = '" & prodClass & "' and QUANTITY = " & qtycase & "  and QTY_PC = " & qtypacl & " and CAST(PO_DATE AS DATE) = '" & PoDate.Date.ToString("yyyy-MM-dd") & "'", CommandType.Text)
    End Sub


    Public Sub load_summary()
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PO_NO = '" & txtPoNumber.Text & "' ", CommandType.Text)

        If dt.Rows.Count > 0 Then
            KryptonDataGridView1.Rows.Clear()
            For Each row In dt.Rows
                KryptonDataGridView1.Rows.Add(row("PO_NO").ToString(), row("PO_DATE").ToString(), row("PRODUCTCOD").ToString(), row("PROD_CLASS").ToString, row("QUANTITY"), row("QTY_PC"))
            Next

        Else
            MessageBox.Show("No data found for the given PO Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If
    End Sub
    Private Function load_prod_details(prodcode As String, pono As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PRODUCTCOD = '" & prodcode & "' AND PO_NO = '" & pono & "'", CommandType.Text)
        Return dt
    End Function
    Private Sub update_adjustment(po_no As String, prodcode As String, qtycase As Decimal, qtypck As Decimal, amount As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PURHIST SET QUANTITY = " & qtycase & " ,QTY_PC = " & qtypck & ",AMOUNT = " & amount & " WHERE PO_NO = '" & po_no & "' AND PRODUCTCOD = '" & prodcode & "'", CommandType.Text)
    End Sub

    Private Function load_summary_code_Product(po As String, prodcode As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PO_NO = '" & po & "' and PRODUCTCOD  = '" & prodcode & "'", CommandType.Text)
        Return dt
    End Function
    Private Function load_Supplier(classname As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT CLASS,CLASSNAME,CONCAT(CLASS,' - ',CLASSNAME) as DISPLAY FROM DISCOUNT WHERE CLASS = '" & classname & "' ", CommandType.Text)
        Return dt
    End Function
End Class