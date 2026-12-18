Imports Microsoft.Reporting.WinForms
Public Class CreateSalesDataEntry
    Dim itemcode As String = ""
    Dim currentprice As Decimal = 0
    Dim currentdiscount As Decimal
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerCode.KeyDown


        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
            Dim geCustomer As New CustomerClass
            Dim dt As DataTable = geCustomer.loadByCode(txtCustomerCode.Text)

            If dt.Rows.Count = 0 Then
                MsgBox("No Customer Found! Please Enter Valid Customer Code.", MsgBoxStyle.Critical, "ERROR")
                txtCustomerCode.Focus()
                clearFields()
                Exit Sub
            End If

            For Each row In dt.Rows
                txtCustomerName.Text = row("C_Name").ToString()
                txtAreaName.Text = row("C_AreaName").ToString()
                txtRoute.Text = row("C_RouteNam").ToString()
                txtSalesmanCode.Text = row("C_SRCode").ToString()
                txtCRLimit.Text = CDbl(row("C_Crlimit").ToString()).ToString("N2")
                txtAr.Text = CDbl(load_Balance(txtCustomerCode.Text)).ToString("N2")
                txtPdc.Text = CDbl(load_PDC(txtCustomerCode.Text)).ToString("N2")
                txtCRLbal.Text = CDbl(CDbl(CDec(txtCRLimit.Text) - CDec(txtAr.Text)).ToString("N2") - CDec(txtPdc.Text).ToString("N2")).ToString("N2")
                txtSalesInvoice.Text = ""
                txtDiscountRate.Text = IIf(IsDBNull(row("s_Discount").ToString()), 0, row("s_Discount").ToString())
                txtTerms.Text = row("C_Terms").ToString()
                txtDueDate.Value = InvoiceDate.Value.AddDays(CInt(txtTerms.Text))
                txtCustomerName.Enabled = False
            Next



        End If
    End Sub


    Private Sub txtCustomerName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerName.KeyDown
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
            Dim geCustomer As New CustomerClass
            Dim dt As DataTable = geCustomer.loadByName(txtCustomerName.Text)

            If dt.Rows.Count = 0 Then
                MsgBox("No Customer Found! Please Enter Valid Customer Name.", MsgBoxStyle.Critical, "ERROR")
                txtCustomerName.Focus()
                clearFields()
                Exit Sub
            End If

            For Each row In dt.Rows
                txtCustomerCode.Text = row("C_Code").ToString()
                txtAreaName.Text = row("C_AreaName").ToString()
                txtRoute.Text = row("C_RouteNam").ToString()
                txtSalesmanCode.Text = row("C_SRCode").ToString()
                txtCRLimit.Text = CDbl(row("C_Crlimit").ToString()).ToString("N2")
                txtAr.Text = CDbl(load_Balance(txtCustomerCode.Text)).ToString("N2")
                txtPdc.Text = CDbl(load_PDC(txtCustomerCode.Text)).ToString("N2")
                txtCRLbal.Text = CDbl(CDbl(CDec(txtCRLimit.Text) - CDec(txtAr.Text)).ToString("N2") - CDec(txtPdc.Text).ToString("N2")).ToString("N2")
                txtSalesInvoice.Text = ""
                txtDiscountRate.Text = IIf(IsDBNull(row("s_Discount").ToString()), 0, row("s_Discount").ToString())
                txtTerms.Text = row("C_Terms").ToString()
                txtDueDate.Value = InvoiceDate.Value.AddDays(CInt(txtTerms.Text))
                txtCustomerCode.Enabled = False
            Next



        End If
    End Sub


    Private Function load_Balance(custcode As String) As Decimal
        Dim con As New DB_Class
        Dim balance As Decimal = 0
        Dim dt As DataTable = con.ExecuteReader("SELECT AR_BALANCE FROM AR WHERE AR_CODE = '" & custcode & "' AND AR_BALANCE <> 0", CommandType.Text)
        If dt.Rows.Count > 0 Then

            For Each row In dt.Rows
                balance = balance + row("AR_BALANCE").ToString()
            Next

        Else
            balance = 0
        End If
        Return balance

    End Function
    Private Function load_PDC(custcode As String) As Decimal
        Dim con As New DB_Class
        Dim PDC As Decimal = 0
        Dim dt As DataTable = con.ExecuteReader("SELECT        INV_DATE, COL_DATE, DAYS, SMANCODE, COL_INVNO, COL_CODE, COL_NAME, COL_ORNO, COL_AMT, COL_STAT, COL_TYPE, CHECKNO, CHECKDATE, BANK
                                                FROM            COLLECT
                                                WHERE        (COL_CODE = '" & txtCustomerCode.Text & "') AND (CONVERT(date, CHECKDATE) >= '" & Date.Now.ToString("MM-dd-yyyy") & "')
                                                ORDER BY INV_DATE DESC ", CommandType.Text)
        If dt.Rows.Count > 0 Then

            For Each row In dt.Rows
                Dim amount As Decimal = row("COL_AMT").ToString()
                PDC = PDC + amount
            Next

        Else
            PDC = 0
        End If
        Return PDC

    End Function

    Private Sub KryptonDataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles KryptonDataGridView1.KeyDown
        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            e.Handled = True


            KryptonDataGridView1.EndEdit()
            ' For Each row In KryptonDataGridView1.Columns
            If KryptonDataGridView1.CurrentCell.ColumnIndex < 6 Then
                If KryptonDataGridView1.CurrentCell.ColumnIndex >= 0 Then

                    Me.BeginInvoke(Sub()

                                       Dim nextCol As Integer = KryptonDataGridView1.CurrentCell.ColumnIndex + 1

                                       If nextCol < KryptonDataGridView1.ColumnCount Then
                                           KryptonDataGridView1.CurrentCell = KryptonDataGridView1.CurrentRow.Cells(nextCol)
                                       End If
                                       KryptonDataGridView1.BeginEdit(True)

                                   End Sub)

                End If
            Else
                Dim _row As Integer = KryptonDataGridView1.CurrentCell.RowIndex
                Dim col As Integer = KryptonDataGridView1.CurrentCell.ColumnIndex

                Dim nextCol As Integer = col + 1
                Dim nextRow As Integer = _row

                'If last column, move to next row first column
                If nextCol >= KryptonDataGridView1.ColumnCount Then
                    nextCol = 0
                    nextRow += 1


                End If

                Me.BeginInvoke(Sub()

                                   KryptonDataGridView1.CurrentCell = KryptonDataGridView1.Rows(nextRow).Cells(nextCol)
                                   KryptonDataGridView1.BeginEdit(True)


                               End Sub)

            End If
            ' Next
        End If
    End Sub

    Private Sub KryptonDataGridView1_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles KryptonDataGridView1.EditingControlShowing

        RemoveHandler e.Control.KeyDown, AddressOf Editing_KeyDown
        AddHandler e.Control.KeyDown, AddressOf Editing_KeyDown

    End Sub

    Private Sub Editing_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            e.Handled = True


            KryptonDataGridView1.EndEdit()

        End If

    End Sub




    Private Sub KryptonDataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellEndEdit

        If KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = "" Then Exit Sub

        If checkproductexists(KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value) = False Then
            With SelectProductForm
                .ComboBox1.SelectedIndex = -1
                .rowindex = e.RowIndex
                .isFromSales = True
                .ShowDialog()
            End With
            Exit Sub
        End If



        Dim cellValue As String = KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value.ToString.ToUpper
        KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = cellValue
        Dim getProduct As New Product_Class
        Dim dt As DataTable = getProduct.loadBycode(cellValue)
        Dim price_packs As Decimal
        Dim price_case As Decimal
        Dim adjusted_price_case As Decimal
        Dim adjusted_price_packs As Decimal
        Dim qtyCase As Decimal


        For Each row In dt.Rows
            KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductDescription").Value = row("PRO_DES").ToString()


            If itemcode = KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductDescription").Value Then
                If KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = 0 Then
                    KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = CDbl(row("PRICE_CASE").ToString()).ToString("N2")
                Else

                    KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value).ToString("N2")
                End If
            Else

                    If KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = "" Or KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = 0 Then

                    KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = CDbl(row("PRICE_CASE").ToString()).ToString("N2")
                Else
                    KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = CDbl(row("PRICE_CASE").ToString()).ToString("N2")
                End If


            End If
            'If KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = "" Or KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = 0 Then

            '    KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = 0.00

            'End If
            price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
            price_case = CDbl(row("PRICE_CASE").ToString()).ToString("N2")
            qtyCase = CDbl(row("QTY_CASE").ToString()).ToString("N2")
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(0.00).ToString("N2")
            lblQuantityCase.Text = CDbl(row("Stock_Case").ToString()).ToString("N2")
            lblQuantityPacks.Text = CDbl(row("Stock_Pack").ToString()).ToString("N2")
            itemcode = KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductDescription").Value

        Next



        If CheckIfDefaultDiscount(KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value) = True Then
            'KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = 0
            Dim prodCategory As String = Check_Product_Category(KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value)
            Dim discount As Decimal = Check_Discount(txtCustomerCode.Text, prodCategory)
            If (CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value).ToString("N2") = "" Or IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value)) = False Then

                KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value * discount

            Else
                If currentprice <> KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value Then
                    KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value * discount
                End If
            End If
            currentprice = KryptonDataGridView1.Rows(e.RowIndex).Cells("PRICE").Value
            adjusted_price_case = KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value - KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value
            adjusted_price_packs = adjusted_price_case / qtyCase

        Else
            adjusted_price_case = KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value - KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value
            adjusted_price_packs = adjusted_price_case / qtyCase
        End If



        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value) = False Then
            KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value = "0"
            'Exit Sub
        Else
            If KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value > CDbl(lblQuantityCase.Text) Then

                MsgBox("Input Case is Greater Than Inventory Qty ?", MsgBoxStyle.Critical, "ERROR")
                KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value = "0"
                Exit Sub
            Else

                Dim grossTotalCase As Decimal = KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value * adjusted_price_case

                'KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(grossTotalCase - (grossTotalCase * txtDiscountRate.Text)).ToString("N2")
                If (CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value).ToString("N2") <> "" Or IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value)) = True Then
                    KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = grossTotalCase
                End If
            End If
            '     KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value).ToString("N2")
        End If

        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value) = False Then
            KryptonDataGridView1.Rows(e.RowIndex).Cells("Packs").Value = "0"
            ' Exit Sub
        Else
            If (KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value > CDbl(lblQuantityPacks.Text)) And (KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value > (CDbl(lblQuantityCase.Text) * qtyCase)) Then

                MsgBox("Input Packs is Greater Than Inventory Qty ?", MsgBoxStyle.Critical, "ERROR")
                KryptonDataGridView1.Rows(e.RowIndex).Cells("Packs").Value = "0"
                Exit Sub
            Else



                Dim grossTotalPacks As Decimal = KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value * adjusted_price_packs


                KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value + grossTotalPacks) ' CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value + (grossTotalPacks - (grossTotalPacks * txtDiscountRate.Text))).ToString("N2")
            End If
            '     KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value).ToString("N2")

        End If




        KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value).ToString("N2")
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        Dim totalAmount As Decimal = 0.00
        Dim totalDiscount As Decimal = 0.00
        For Each rowAmount In KryptonDataGridView1.Rows
            If rowAmount.Cells("code").Value = "" Then Continue For
            totalAmount = totalAmount + rowAmount.Cells("amount").Value
        Next


        For Each row2 In KryptonDataGridView1.Rows
            If row2.Cells("code").Value = "" Then Continue For
            Dim prodDt As DataTable = getProduct.loadBycode(row2.Cells("code").Value)
            For Each row In prodDt.Rows
                price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
                price_case = CDbl(row("PRICE_CASE").ToString()).ToString("N2")
                lblGrossTotal.Text = CDbl(CDbl(lblGrossTotal.Text) + CDbl((row2.cells("ProductCase").value * price_case) + (row2.cells("packs").value * price_packs)).ToString("N2")).ToString("N2")

            Next

        Next
        totalDiscount = totalDiscount + (lblGrossTotal.Text - totalAmount)
        lblDiscount.Text = CDbl(CDbl(lblDiscount.Text) + (totalAmount * txtDiscountRate.Text) + totalDiscount).ToString("N2")
        lblNetTotal.Text = CDbl(CDbl(lblGrossTotal.Text - lblDiscount.Text).ToString("N2")).ToString("N2")
        If (KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value > CDbl(lblQuantityPacks.Text)) Then
            lblQuantityCase.Text = (CDbl(lblQuantityCase.Text - CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value)).ToString("N2")) - 1.0
            lblQuantityPacks.Text = (CDbl(lblQuantityPacks.Text + CDbl(qtyCase)) - CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value)).ToString("N2")
        Else
            lblQuantityCase.Text = CDbl(lblQuantityCase.Text - CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductCase").Value)).ToString("N2")
            lblQuantityPacks.Text = CDbl(lblQuantityPacks.Text - CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("packs").Value)).ToString("N2")
        End If
        itemcode = KryptonDataGridView1.Rows(e.RowIndex).Cells("ProductDescription").Value
        If e.ColumnIndex >= 0 Then

            Me.BeginInvoke(Sub()

                               Dim nextCol As Integer = e.ColumnIndex + 1

                               If nextCol < KryptonDataGridView1.ColumnCount Then
                                   KryptonDataGridView1.CurrentCell = KryptonDataGridView1.Rows(e.RowIndex).Cells(nextCol)
                               End If
                               KryptonDataGridView1.BeginEdit(True)

                           End Sub)

        End If


    End Sub

    Private Sub CreateSalesDataEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'RadieDataset.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter1.Fill(Me.RadieDataset.PRODUCT)
        'TODO: This line of code loads data into the 'BelastarDataSet.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter.Fill(Me.BelastarDataSet.PRODUCT)
        clearFields()
        Dim csclass As New CustomerClass
        csclass.load_area(txtAreaName)
        csclass.load_route(txtRoute)
        csclass.load_Agent(txtSalesmanCode)
        csclass.loadCustomerCode(txtCustomerCode)
        csclass.loadCustomerName(txtCustomerName)

        KryptonDataGridView1.StandardTab = False
    End Sub

    Private Sub CreateSalesDataEntry_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Sales Entry ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                clearFields()
                Me.Close()
                Me.Dispose()
            End If
        End If
        If e.KeyCode = Keys.F1 Then
            If MsgBox("Are you sure you want to Save Sales Entry ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then

                If KryptonDataGridView1.Rows.Count > 0 Then
                    Dim newid As Integer = get_lastId()
                    If txtSalesInvoice.Text = "" Then
                        MessageBox.Show("Please enter sales invoice number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                    'If CheckSalesInvoice(txtSalesInvoice.Text) = True Then
                    '    MessageBox.Show("Sales Invoice number Already Exists. Please Enter New Sales Invoice", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    '    Exit Sub
                    'End If

                    Dim dtsales As DataTable = CheckSalesInvoiceDetails(txtSalesInvoice.Text)
                    Dim salesInvoiceNo As String = ""
                    Dim salesInvoiceDate As Date = Date.Now
                    Dim customercode As String = ""


                    If dtsales.Rows.Count <> 0 Then
                        For Each rows In dtsales.Rows
                            salesInvoiceNo = rows("SALES_INV")
                            salesInvoiceDate = rows("SALES_DATE")
                            customercode = rows("CUSTCODE")
                        Next
                    End If

                    If salesInvoiceNo = txtSalesInvoice.Text And CDate(salesInvoiceDate).ToString("MM-dd-yyyy") = CDate(InvoiceDate.Value).ToString("MM-dd-yyyy") And customercode = txtCustomerCode.Text Then
                        If MsgBox("Sales Invoice No. Already Exists in this Customers Order Today." &
                                             vbCrLf &
                                         "Do you want to proceed add Item? ", MsgBoxStyle.YesNo, "Confirm Save?") = MsgBoxResult.No Then Exit Sub
                    ElseIf salesInvoiceNo = txtSalesInvoice.Text Then
                        MessageBox.Show("Sales Invoice number Already Exists. Please Enter New Sales Invoice", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If


                    If CDbl(txtCRLimit.Text).ToString("N2") > CDbl(txtCRLbal.Text).ToString("N2") Then
                        If MsgBox("The customer's credit limit will be exceeded by this transaction." &
                                             vbCrLf &
                                         "Do you want to proceed anyway?", MsgBoxStyle.YesNo, "Confirm Save?") = MsgBoxResult.No Then Exit Sub

                    End If



                    For Each row In KryptonDataGridView1.Rows
                        Dim adjusted_price_case As Decimal = 0
                        Dim adjusted_price_packs As Decimal = 0
                        Dim getProduct As New Product_Class
                        If row.cells("code").Value = "" Then Continue For
                        Dim dt As DataTable = getProduct.loadBycode(row.cells("code").Value)
                        Dim salesCat As Integer = dt.Rows(0)("PROD_CAT").ToString()
                        Dim salesClass As String = dt.Rows(0)("PROD_CLAS").ToString()
                        Dim pricepack As Decimal = dt.Rows(0)("PRICE_PACK").ToString()
                        Dim qtyCase As Decimal = CDbl(dt.Rows(0)("QTY_CASE").ToString())
                        Dim invcase As Decimal = CDbl(dt.Rows(0)("STOCK_CASE").ToString())
                        Dim invpack As Decimal = CDbl(dt.Rows(0)("STOCK_PACK").ToString())
                        adjusted_price_case = row.cells("Price").value - CDbl(row.cells("discount").Value).ToString("N2")
                        adjusted_price_packs = adjusted_price_case / qtyCase
                        If row.cells("ProductCase").Value = 0 And row.cells("packs").value = 0 Then Continue For

                        Dim netTotalProduct As Decimal = 0


                        Dim netamount As Decimal = 0
                        netamount = row.cells("amount").Value - (row.cells("amount").Value * txtDiscountRate.Text)
                        netTotalProduct = (row.cells("amount").Value * txtDiscountRate.Text) + (row.cells("discount").Value * row.cells("ProductCase").Value) + (row.cells("packs").Value * (pricepack - adjusted_price_packs))

                        Save_transaction(txtSalesInvoice.Text, InvoiceDate.Value, txtCustomerCode.Text, txtSalesmanCode.SelectedValue, txtAreaName.SelectedValue, txtRoute.SelectedValue, row.cells("code").Value, row.cells("ProductDescription").Value,
                                     row.cells("ProductCase").Value, row.cells("packs").Value, netamount, row.cells("price").Value, row.cells("discount").Value, salesCat, salesClass, netTotalProduct)

                        Dim qtypack As Decimal = row.cells("packs").Value

                        If (qtypack > invpack) Then
                            Dim qtycasetoupdate As Decimal = (invcase - row.cells("ProductCase").Value) - 1
                            Dim qtypackstoupdate As Decimal = (invpack + qtyCase) - row.cells("packs").Value
                            getProduct.update_product_inv_new(row.cells("code").Value, qtycasetoupdate, qtypackstoupdate)

                        Else

                            getProduct.update_product_inv(row.cells("code").Value, row.cells("ProductCase").Value, row.cells("packs").Value)

                        End If

                        Dim insertlogs As New SalesEntry_Logs
                        insertlogs.insertlogs("ADD", txtSalesInvoice.Text, txtCustomerCode.Text, row.cells("code").Value, row.cells("ProductCase").Value, row.cells("packs").Value, row.cells("price").Value, netamount, gUsersId, DateTime.Now, row.Cells("ProductDescription").Value, txtCustomerName.Text,
                                              String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                    Next
                    MessageBox.Show("Transaction saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        clearFields()
                    Else
                        MessageBox.Show("No data to save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If
        If e.Control AndAlso e.KeyCode = Keys.P Then

            If txtSalesInvoice.Text = "" Then
                MessageBox.Show("No invoice number found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim dt As New DataTable()
            Dim con As New DB_Class

            dt = con.ExecuteReader("EXEC sp_select_invoice " & txtSalesInvoice.Text, CommandType.Text)

            Dim frm As New Form()
            Dim rpt As New Microsoft.Reporting.WinForms.ReportViewer()

            rpt.Dock = DockStyle.Fill
            rpt.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local

            Dim reportPath As String =
                    Application.StartupPath & "\Reports\Invoice.rdlc"

            rpt.LocalReport.ReportPath = reportPath

            rpt.LocalReport.DataSources.Clear()

            Dim rds As New Microsoft.Reporting.WinForms.ReportDataSource("dsInvoice", dt)
            rpt.LocalReport.DataSources.Add(rds)

            If rpt.LocalReport.GetParameters().Count > 0 Then
                Dim param As New Microsoft.Reporting.WinForms.ReportParameter("SALES_INV", txtSalesInvoice.Text)
                rpt.LocalReport.SetParameters(param)
            End If

            rpt.RefreshReport()

            frm.Controls.Add(rpt)
            frm.WindowState = FormWindowState.Maximized
            frm.ShowDialog()

        End If


    End Sub

    Public Sub clearFields()
        txtCustomerCode.SelectedIndex = -1
        txtCustomerName.SelectedIndex = -1
        txtAreaName.Text = ""
        txtRoute.Text = ""
        txtSalesmanCode.Text = ""
        txtCRLimit.Text = "0.00"
        txtAr.Text = "0.00"
        txtPdc.Text = "0.00"
        txtCRLbal.Text = "0.00"
        txtSalesInvoice.Text = ""
        txtDiscountRate.Text = "0.00"
        txtTerms.Text = ""
        txtDueDate.Text = DateTime.Now
        lblQuantityCase.Text = "0.00"
        lblQuantityPacks.Text = "0.00"
        lblGrossTotal.Text = "0.00"
        lblDiscount.Text = "0.00"
        lblNetTotal.Text = "0.00"
        txtSalesman.Text = ""
        KryptonDataGridView1.Rows.Clear()
        txtCustomerName.Enabled = True
        txtCustomerCode.Enabled = True
    End Sub
    Public Sub Save_transaction(salesInv As Integer, salesDate As Date, custcode As String, srcode As String, areacode As String, routecode As String, prodcode As String,
                                    prodDesc As String, qtycase As Decimal, qtypack As Decimal, salesamt As Decimal, pricecase As Decimal, discase As Decimal, salescat As Integer, sclass As String, discount As Decimal)

        Dim con As New DB_Class
        'con.TimeBomb()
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


    Public Function CheckIfDefaultDiscount(productid As String) As Boolean
        Dim con As New DB_Class
        Dim isExist As Boolean = False
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT WHERE PRODUCT.PROD_CAT IN('01','02','03','04') and PRODUCT.PROD_CODE = '" & productid & "' ORDER BY PROD_CODE", CommandType.Text)
        If dt.Rows.Count > 0 Then

            isExist = True

        Else
            isExist = False
        End If
        Return isExist
    End Function

    Public Function Check_Product_Category(productid As String) As String
        Dim con As New DB_Class
        Dim productcat As String = ""
        Dim dt As DataTable = con.ExecuteReader("SELECT PRODUCT.PROD_CAT FROM PRODUCT  WHERE PRODUCT.PROD_CODE = '" & productid & "'", CommandType.Text)
        If dt.Rows.Count > 0 Then

            productcat = dt.Rows(0)("PROD_CAT").ToString()

        Else
            productcat = ""
        End If
        Return productcat
    End Function

    Public Function Check_Discount(CustomerCode As String, category As String) As Decimal
        Dim con As New DB_Class
        Dim discount As Decimal = 0.00
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer WHERE C_Code = '" & CustomerCode & "'", CommandType.Text)
        If dt.Rows.Count > 0 Then

            If category = "01" Then
                discount = dt.Rows(0)("C_Flour").ToString()
            ElseIf category = "02" Then
                discount = dt.Rows(0)("C_Sugar").ToString()
            ElseIf category = "03" Then
                discount = dt.Rows(0)("C_Oil").ToString()
            Else
                discount = dt.Rows(0)("C_Ing").ToString()

            End If

        Else
            discount = 0.00
        End If
        Return discount
    End Function


    Private Sub InvoiceDate_ValueChanged(sender As Object, e As EventArgs) Handles InvoiceDate.ValueChanged
        txtDueDate.Value = InvoiceDate.Value.AddDays(CInt(txtTerms.Text))
    End Sub



    Private Function CheckSalesInvoice(search As String) As Boolean
        Dim con As New DB_Class
        Dim isExist = False

        Dim dt As DataTable = con.ExecuteReader("Select * FROM SALEHIST WHERE SALES_INV = '" & search & "'", CommandType.Text)

        If dt.Rows.Count <> 0 Then

            isExist = True

        End If
        Return isExist
    End Function

    Private Function CheckSalesInvoiceDetails(search As String) As DataTable
        Dim con As New DB_Class


        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHIST WHERE SALES_INV = '" & search & "'", CommandType.Text)

        Return dt
    End Function

    Private Sub KryptonDataGridView1_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles KryptonDataGridView1.CurrentCellDirtyStateChanged
        If KryptonDataGridView1.IsCurrentCellDirty Then
            KryptonDataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)
            If KryptonDataGridView1.CurrentRow.Cells("code").Value = "" Then Exit Sub
            Dim cellValue As String = KryptonDataGridView1.CurrentRow.Cells("code").Value

            Dim getProduct As New Product_Class
            Dim dt As DataTable = getProduct.loadBycode(cellValue)
            For Each row In dt.Rows
                KryptonDataGridView1.CurrentRow.Cells("ProductDescription").Value = row("PRO_DES").ToString()
            Next

        End If

    End Sub

    Private Sub txtSalesmanCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtSalesmanCode.SelectedIndexChanged
        If txtSalesmanCode.Text = "" Or txtSalesmanCode.SelectedIndex = -1 Then
            txtSalesman.Text = ""
        Else
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT TOP 1 ACODE,ASALESMAN  FROM AGENT  WHERE ACODE = '" & txtSalesmanCode.Text & "'", CommandType.Text)

            For Each row In dt.Rows
                txtSalesman.Text = row("ASALESMAN").ToString()
            Next
        End If
    End Sub

    Private Sub txtCustomerCode_Leave(sender As Object, e As EventArgs) Handles txtCustomerCode.Leave
        If txtCustomerCode.Text = "" Then Exit Sub
        Dim geCustomer As New CustomerClass
        Dim dt As DataTable = geCustomer.loadByCode(txtCustomerCode.Text)
        If dt.Rows.Count = 0 Then
            MsgBox("No Customer Found! Please Enter Valid Customer Code.", MsgBoxStyle.Critical, "ERROR")
            txtCustomerCode.Focus()
            clearFields()
            Exit Sub
        End If
        For Each row In dt.Rows
            txtCustomerName.Text = row("C_Name").ToString()
            txtAreaName.Text = row("C_AreaName").ToString()
            txtRoute.Text = row("C_RouteNam").ToString()
            txtSalesmanCode.Text = row("C_SRCode").ToString()
            txtCRLimit.Text = CDbl(row("C_Crlimit").ToString()).ToString("N2")
            txtAr.Text = CDbl(load_Balance(txtCustomerCode.Text)).ToString("N2")
            txtPdc.Text = CDbl(load_PDC(txtCustomerCode.Text)).ToString("N2")
            txtCRLbal.Text = CDbl(CDec(txtCRLimit.Text) - CDec(txtAr.Text)).ToString("N2") - CDec(txtPdc.Text).ToString("N2")
            txtSalesInvoice.Text = ""
            txtDiscountRate.Text = IIf(IsDBNull(row("s_Discount").ToString()), 0, row("s_Discount").ToString())
            txtTerms.Text = row("C_Terms").ToString()
            txtDueDate.Value = InvoiceDate.Value.AddDays(CInt(txtTerms.Text))
        Next

    End Sub

    Private Sub txtCustomerName_Leave(sender As Object, e As EventArgs) Handles txtCustomerName.Leave
        If txtCustomerName.Text = "" Then Exit Sub
        Dim geCustomer As New CustomerClass
        Dim dt As DataTable = geCustomer.loadByName(txtCustomerName.Text)

        If dt.Rows.Count = 0 Then
            MsgBox("No Customer Found! Please Enter Valid Customer Name.", MsgBoxStyle.Critical, "ERROR")
            txtCustomerName.Focus()
            clearFields()
            Exit Sub
        End If

        For Each row In dt.Rows
            txtCustomerCode.Text = row("C_code").ToString()
            txtAreaName.Text = row("C_AreaName").ToString()
            txtRoute.Text = row("C_RouteNam").ToString()
            txtSalesmanCode.Text = row("C_SRCode").ToString()
            txtCRLimit.Text = CDbl(row("C_Crlimit").ToString()).ToString("N2")
            txtAr.Text = CDbl(load_Balance(txtCustomerCode.Text)).ToString("N2")
            txtPdc.Text = CDbl(load_PDC(txtCustomerCode.Text)).ToString("N2")
            txtCRLbal.Text = CDbl(CDbl(CDec(txtCRLimit.Text) - CDec(txtAr.Text)).ToString("N2") - CDec(txtPdc.Text).ToString("N2")).ToString("N2")
            txtSalesInvoice.Text = ""
            txtDiscountRate.Text = IIf(IsDBNull(row("s_Discount").ToString()), 0, row("s_Discount").ToString())
            txtTerms.Text = row("C_Terms").ToString()
            txtDueDate.Value = InvoiceDate.Value.AddDays(CInt(txtTerms.Text))
        Next

    End Sub

    Private Sub CreateSalesDataEntry_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub txtCustomerName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtCustomerName.SelectedIndexChanged
        If txtCustomerName.Text = "" Or txtCustomerName.SelectedIndex = -1 Then
            txtSalesman.Text = ""
        Else
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT TOP 1 ACODE,ASALESMAN  FROM AGENT  WHERE ACODE = '" & txtCustomerName.Text & "'", CommandType.Text)

            For Each row In dt.Rows
                txtSalesman.Text = row("ASALESMAN").ToString()
            Next
        End If
    End Sub


    Private Function checkproductexists(productId As String) As Boolean
        Dim con As New DB_Class
        Dim isExist As Boolean = False
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT WHERE  PRODUCT.PROD_CODE = '" & productId & "' ORDER BY PROD_CODE", CommandType.Text)
        If dt.Rows.Count > 0 Then

            isExist = True

        Else
            isExist = False
        End If
        Return isExist
    End Function


End Class