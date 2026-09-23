Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar

Public Class Search_SalesAdjustment
    Private Sub Search_SalesAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Public Sub load_summary_by_SalesInVoice()
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHIST WHERE SALES_INV = '" & txtPoNumber.Text & "' and CUSTCODE = '" & CsCode.Text & "' and SALES_DATE = '" & CDate(dtpInvDate.Value).ToString("MM-dd-yyyy") & "'", CommandType.Text)

        If dt.Rows.Count > 0 Then
            For Each row In dt.Rows
                If CsCode.Text = "" Then
                    CsCode.Text = row("CUSTCODE").ToString()
                End If
                KryptonDataGridView1.Rows.Add(row("SALES_INV").ToString(), CDate(row("SALES_DATE").ToString()).ToString("MM/dd/yyyy"), row("CUSTCODE").ToString(), row("S_SRCODE").ToString(), row("S_AREACODE").ToString(), row("S_ROUTCODE").ToString(), row("SCODE_PROD").ToString(), row("S_DESC").ToString(), row("SALES_CASE").ToString(), row("SALES_PACK").ToString(), row("SALES_AMT").ToString())
            Next
        Else
            txtPoNumber.Enabled = True
            CsCode.Enabled = True
            MessageBox.Show("No data found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Public Sub load_summary_by_CustomerCode()
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHIST WHERE CUSTCODE = '" & CsCode.Text & "' and SALES_INV = '" & txtPoNumber.Text & "' and SALES_DATE = '" & CDate(dtpInvDate.Value).ToString("MM-dd-yyyy") & "'", CommandType.Text)


        If dt.Rows.Count > 0 Then
            For Each row In dt.Rows
                If txtPoNumber.Text = "" Then
                    txtPoNumber.Text = row("SALES_INV").ToString()
                End If
                KryptonDataGridView1.Rows.Add(row("SALES_INV").ToString(), CDate(row("SALES_DATE").ToString()).ToString("MM/dd/yyyy"), row("CUSTCODE").ToString(), row("S_SRCODE").ToString(), row("S_AREACODE").ToString(), row("S_ROUTCODE").ToString(), row("SCODE_PROD").ToString(), row("S_DESC").ToString(), row("SALES_CASE").ToString(), row("SALES_PACK").ToString(), row("SALES_AMT").ToString())
            Next
        Else
            txtPoNumber.Enabled = True
            CsCode.Enabled = True
            MessageBox.Show("No data found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub txtPoNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPoNumber.KeyDown
        If e.KeyCode = Keys.Enter Then

            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            load_summary_by_SalesInVoice()

        End If


    End Sub

    Private Sub CsCode_KeyDown(sender As Object, e As KeyEventArgs) Handles CsCode.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            load_summary_by_CustomerCode()

        End If
    End Sub

    Private Sub Search_SalesAdjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Exit Sales Adjustment ?", MsgBoxStyle.YesNo, "Confirm Exit") = MsgBoxResult.Yes Then
                Me.Close()
                Me.Dispose()
            End If
        End If

        If e.KeyCode = Keys.F1 Then
            If MsgBox("Are you sure you want to Update Sales Data Entry ?", MsgBoxStyle.YesNo, "Confirm Update") = MsgBoxResult.Yes Then
                'If KryptonDataGridView1.Rows.Count > 0 Then
                '    For Each row In KryptonDataGridView1.Rows
                '        If row.cells("SALES_INV").value = "" Then Continue For
                '        Save_transaction(CInt(txtPoNumber.Text), dtpInvDate.Value, CsCode.Text, KryptonDataGridView1.Rows(0).Cells("SCODE_PROD").Value)
                '        Dim prodClass As New Product_Class
                '        prodClass.update_product_inv(row.cells("SCODE_PROD").Value, row.cells("SALES_CASE").Value, row.cells("SALES_PACKS").Value)
                '    Next
                '    KryptonDataGridView1.Rows.Clear()
                '    txtPoNumber.Enabled = True
                '    CsCode.Enabled = True
                'Else
                '    MessageBox.Show("No data to adjust", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                'End If

                If KryptonDataGridView1.SelectedRows.Count > 0 Then
                    With KryptonDataGridView1.SelectedRows.Item(0)
                        If .Cells("SALES_INV").Value = "" Then Exit Sub
                        Dim salesinv As String = .Cells("SALES_INV").Value
                        Dim invDate As Date = CDate(.Cells("SALES_DATE").Value)
                        Dim custNo As String = .Cells("CUSTCODE").Value
                        Dim prodCode As String = .Cells("SCODE_PROD").Value
                        Dim scase As Decimal = .Cells("SALES_CASE").Value
                        Dim spack As Decimal = .Cells("SALES_PACK").Value
                        Dim getcustomer As New CustomerClass
                        Dim dt As DataTable = getcustomer.loadByCode(.Cells("CUSTCODE").Value)
                        Dim custname As String = dt.Rows(0)("C_NAME").ToString()
                        With SalesAdjustment
                            ._salesInv = salesinv
                            ._salesDate = CDate(invDate)
                            ._custCode = custNo
                            ._prodCode = prodCode
                            ._custName = custname
                            ._case = scase
                            ._pack = spack
                            .StartPosition = FormStartPosition.CenterScreen
                            .ShowDialog()
                        End With
                    End With

                Else
                    MessageBox.Show("No data to adjust", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If
            End If
        End If
        If e.KeyCode = Keys.F2 Then
            If MsgBox("Are you sure you want to Cancel Sales Adjustment ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                If KryptonDataGridView1.Rows.Count > 0 Then
                    For Each row In KryptonDataGridView1.Rows
                        If row.cells("SALES_INV").value = "" Then Continue For
                        Dim salesInv As String = row.Cells("SALES_INV").Value
                        Dim invDate As Date = row.Cells("SALES_DATE").Value
                        Dim custNo As String = row.Cells("CUSTCODE").Value
                        Dim prodCode As String = row.Cells("SCODE_PROD").Value

                        Dim getProduct As New Product_Class
                        Dim getcustomer As New CustomerClass
                        Dim proddesc As String = ""
                        Dim qtycasetoupdate As Decimal
                        Dim qtypackstoupdate As Decimal
                        Dim dt2 As DataTable = getProduct.loadBycode(row.Cells("SCODE_PROD").Value)
                        Dim dt As DataTable = getcustomer.loadByCode(row.Cells("CUSTCODE").Value)
                        For Each row2 In dt2.Rows
                            proddesc = row2("PRO_DES").ToString()

                            Dim salesCat As Integer = row2("PROD_CAT").ToString()
                            Dim salesClass As String = row2("PROD_CLAS").ToString()
                            Dim pricepack As Decimal = row2("PRICE_PACK").ToString()
                            Dim qtyCase As Decimal = CDbl(row2("QTY_CASE").ToString())
                            Dim invcase As Decimal = CDbl(row2("STOCK_CASE").ToString())
                            Dim invpack As Decimal = CDbl(row2("STOCK_PACK").ToString())
                            If invpack + row.cells("SALES_PACK").Value >= qtyCase Then

                                Dim addedcase As Integer = (invpack + row.cells("SALES_PACK").Value) / qtyCase

                                qtycasetoupdate = invcase + (row.cells("SALES_CASE").Value + 1)
                                qtypackstoupdate = (invpack + row.cells("SALES_PACK").Value) - (qtyCase * 1)

                                getProduct.update_product_inv_new(row.cells("SCODE_PROD").Value, qtycasetoupdate, qtypackstoupdate)

                            Else

                                getProduct.update_product_inv_add(row.Cells("SCODE_PROD").Value, row.Cells("SALES_CASE").Value, row.Cells("SALES_PACK").Value)
                            End If
                        Next


                        Cancel_Adjustment(salesInv, invDate, custNo, prodCode, row.Cells("SALES_CASE").Value, row.Cells("SALES_PACK").Value)


                        Dim pricecase As Decimal = dt2.Rows(0)("PRICE_CASE").ToString()


                        Dim customername As String = dt.Rows(0)("C_NAME").ToString()
                        Dim insertlogs As New SalesEntry_Logs
                        insertlogs.insertlogs("CANCEL", salesInv, custNo, row.Cells("SCODE_PROD").Value, row.Cells("SALES_CASE").Value, row.Cells("SALES_PACK").Value, pricecase, row.Cells("SALES_AMT").Value, gUsersId, DateTime.Now, row.Cells("S_DESC").Value,
                                                        customername, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))


                    Next
                    Delete_AR(txtPoNumber.Text)
                    KryptonDataGridView1.Rows.Clear()
                    txtPoNumber.Enabled = True
                    CsCode.Enabled = True
                Else
                    MessageBox.Show("No data to cancel", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If

        If e.KeyCode = Keys.Delete Then
            If MsgBox("Are you sure you want to Delete Item from Sales ?", MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
                If KryptonDataGridView1.Rows.Count > 0 Then
                    With KryptonDataGridView1.SelectedRows.Item(0)
                        If .Cells("SALES_INV").Value = "" Then Exit Sub
                        Dim salesInv As String = .Cells("SALES_INV").Value
                        Dim invDate As Date = .Cells("SALES_DATE").Value
                        Dim custNo As String = .Cells("CUSTCODE").Value
                        Dim prodCode As String = .Cells("SCODE_PROD").Value


                        Dim getProduct As New Product_Class
                        Dim getcustomer As New CustomerClass
                        Dim proddesc As String = ""
                        Dim qtycasetoupdate As Decimal
                        Dim qtypackstoupdate As Decimal

                        Dim dt As DataTable = getcustomer.loadByCode(.Cells("CUSTCODE").Value)

                        Dim dt2 As DataTable = getProduct.loadBycode(.Cells("SCODE_PROD").Value)
                        Dim pricecase As Decimal = dt2.Rows(0)("PRICE_CASE").ToString()

                        Dim customername As String = dt.Rows(0)("C_NAME").ToString()
                        For Each row2 In dt2.Rows
                            proddesc = row2("PRO_DES").ToString()

                            Dim salesCat As Integer = row2("PROD_CAT").ToString()
                            Dim salesClass As String = row2("PROD_CLAS").ToString()
                            Dim pricepack As Decimal = row2("PRICE_PACK").ToString()
                            Dim qtyCase As Decimal = CDbl(row2("QTY_CASE").ToString())
                            Dim invcase As Decimal = CDbl(row2("STOCK_CASE").ToString())
                            Dim invpack As Decimal = CDbl(row2("STOCK_PACK").ToString())
                            If invpack + .Cells("SALES_PACK").Value >= qtyCase Then

                                Dim addedcase As Integer = (invpack + .Cells("SALES_PACK").Value) / qtyCase

                                qtycasetoupdate = invcase + (.Cells("SALES_CASE").Value + addedcase)
                                qtypackstoupdate = (invpack + .Cells("SALES_PACK").Value) - (qtyCase * addedcase)

                                getProduct.update_product_inv_new(.Cells("SCODE_PROD").Value, qtycasetoupdate, qtypackstoupdate)

                            Else

                                getProduct.update_product_inv_add(.Cells("SCODE_PROD").Value, .Cells("SALES_CASE").Value, .Cells("SALES_PACK").Value)
                            End If
                        Next


                        Cancel_Adjustment(salesInv, invDate, custNo, prodCode, .Cells("SALES_CASE").Value, .Cells("SALES_PACK").Value)

                        'getProduct.update_product_inv_add(prodCode, .Cells("SALES_CASE").Value, .Cells("SALES_PACK").Value)



                        Dim insertlogs As New SalesEntry_Logs
                        insertlogs.insertlogs("DELETE", salesInv, custNo, .Cells("SCODE_PROD").Value, .Cells("SALES_CASE").Value, .Cells("SALES_PACK").Value, pricecase, .Cells("SALES_AMT").Value, gUsersId, DateTime.Now, .Cells("S_DESC").Value,
                                                customername, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))


                    End With
                    update_AR(txtPoNumber.Text)
                    'KryptonDataGridView1.Rows.Clear()
                    txtPoNumber.Enabled = True
                    CsCode.Enabled = True
                Else
                    MessageBox.Show("No data to Delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If

    End Sub

    Private Sub Cancel_Adjustment(salesInv As String, invDate As Date, custNo As String, prodCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("DELETE TOP (1) FROM SALEHIST  WHERE SALES_INV = '" & salesInv & "'  and CUSTCODE =  '" & custNo & "' and SCODE_PROD =  '" & prodCode & "'and CAST(SALES_DATE AS DATE) =  '" & invDate.Date.ToString("yyyy-MM-dd") & "'and SALES_CASE =  '" & qtyCase & "'and SALES_PACK =  '" & qtyPack & "'", CommandType.Text)

    End Sub
    Private Sub Delete_AR(salesInv As String)
        Dim con As New DB_Class
        con.ExecuteNonQuery("DELETE TOP (1) FROM AR  WHERE AR_INVNO = '" & salesInv & "'", CommandType.Text)

    End Sub

    Public Sub Save_transaction(salesInv As Integer, salesDate As Date, custcode As String, prodcode As String
                              )

        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim cmd As OleDb.OleDbCommand
        conn.Open()
        cmd = New OleDb.OleDbCommand("sp_insert_Update_saleshistory_FROM_TEMP", conn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@_salesinv", salesInv)
        cmd.Parameters.AddWithValue("@_salesDate", salesDate)
        cmd.Parameters.AddWithValue("@_custCode", custcode)
        cmd.Parameters.AddWithValue("@_prodCode", prodcode)

        cmd.ExecuteNonQuery()

        cmd.Dispose()
        conn.Close()
        conn.Dispose()

        ' 

        'clearFields()
    End Sub

    Private Sub Search_SalesAdjustment_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub dtpInvDate_KeyDown(sender As Object, e As KeyEventArgs) Handles dtpInvDate.KeyDown
        If e.KeyCode = Keys.Enter And txtPoNumber.Text <> "" Then

            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            load_summary_by_SalesInVoice()

        ElseIf e.KeyCode = Keys.Enter And CsCode.Text <> "" Then

            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            load_summary_by_CustomerCode()

        End If

    End Sub


    Private Sub update_AR(salesInv As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHIST  WHERE SALES_INV = '" & salesInv & "' ", CommandType.Text)

        Dim arAmount As Decimal = 0

        For Each row In dt.Rows
            arAmount = (arAmount) + (row("SALES_AMT"))
        Next

        con.ExecuteNonQuery("UPDATE AR SET AR_AMOUNT = '" & arAmount & "' ,AR_BALANCE =  '" & arAmount & "' WHERE AR_INVNO = '" & salesInv & "'", CommandType.Text)

    End Sub



End Class