Public Class CreatePurchaseOrder
    Public is_new As Boolean
    Public itemcode As String = ""
    Private enterPressed As Boolean = False

    Private Sub CreatePurchaseOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'RadieDataset.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter1.Fill(Me.RadieDataset.PRODUCT)
        'TODO: This line of code loads data into the 'BelastarDataSet.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter.Fill(Me.BelastarDataSet.PRODUCT)
        Dim dt As DataTable = load_Supplier()
        With cboSupplier
            .DataSource = Nothing
            .ValueMember = "CLASS"
            .DisplayMember = "DISPLAY"
            .DataSource = dt
            .SelectedIndex = -1
        End With

    End Sub

    Private Function load_Supplier() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT CLASS,CLASSNAME,CONCAT(CLASS,' - ',CLASSNAME) as DISPLAY FROM DISCOUNT ", CommandType.Text)
        Return dt
    End Function
    Private Function load_Supplier_by_cbo(supplier As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM DISCOUNT where CLASS = '" & supplier & "'", CommandType.Text)
        Return dt
    End Function


    Private Sub KryptonDataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles KryptonDataGridView1.KeyDown
        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            e.Handled = True


            KryptonDataGridView1.EndEdit()
            ' For Each row In KryptonDataGridView1.Columns
            If KryptonDataGridView1.CurrentCell.ColumnIndex < 5 Then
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
                .isFromSales = False
                .ShowDialog()
            End With
            Exit Sub
        End If


        Dim cellValue As String = KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value.ToString.ToUpper
        KryptonDataGridView1.Rows(e.RowIndex).Cells("code").Value = cellValue
        Dim getProduct As New Product_Class
        Dim dt As DataTable = getProduct.loadBycode(cellValue)
        Dim price_packs As Decimal
        For Each row In dt.Rows
            KryptonDataGridView1.Rows(e.RowIndex).Cells("productdesc").Value = row("PRO_DES").ToString()
            If itemcode = KryptonDataGridView1.Rows(e.RowIndex).Cells("productdesc").Value Then
                KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value).ToString("N2")
            Else

                If KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = "" Then
                    KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = CDbl(row("COST_CASE").ToString()).ToString("N2")
                Else

                    KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = CDbl(row("COST_CASE").ToString()).ToString("N2")
                End If
            End If
            If KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value = 0 Then
                price_packs = 0.00
            Else

                price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
            End If

            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = 0.00

            itemcode = KryptonDataGridView1.Rows(e.RowIndex).Cells("productdesc").Value
            'KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value = "0.00"
            'KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value = "0.00"
        Next


        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value) = False Then
            KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value = "0.00"
            ' Exit Sub
        Else
            Dim discount As Decimal = 0
            discount = (CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value * KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value).ToString("N2")) * CDbl(txtDiscount.Text)

            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl((CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value * KryptonDataGridView1.Rows(e.RowIndex).Cells("pricecase").Value).ToString("N2")) - discount).ToString("N2")
            '     KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("cse").Value).ToString("N2")
        End If

        If IsNumeric(KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value) = False Then
            KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value = "0.00"
            '  Exit Sub
        Else
            Dim discountpacks As Decimal = 0
            discountpacks = (CDbl(price_packs * KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value).ToString("N2")) * CDbl(txtDiscount.Text)
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = CDbl((CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value + ((price_packs * KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value)) - discountpacks))).ToString("N2")
            '      KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value = CDbl(KryptonDataGridView1.Rows(e.RowIndex).Cells("pack").Value).ToString("N2")
        End If
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        lblFreight.Text = 0.00
        txtTotalCase.Text = 0.00
        For Each row2 In KryptonDataGridView1.Rows
            If row2.cells("code").value = "" Then Continue For
            txtTotalCase.Text = CDbl(CDbl(txtTotalCase.Text) + CDbl(row2.cells("cse").Value).ToString("N2")).ToString("N2")
            lblGrossTotal.Text = CDbl((((row2.Cells("cse").Value * row2.Cells("pricecase").Value) + (price_packs * row2.Cells("pack").Value)) + lblGrossTotal.Text)).ToString("N2")
            lblDiscount.Text = CDbl(CDbl(lblDiscount.Text).ToString("N2") + CDbl(txtDiscount.Text).ToString("N2") * ((row2.Cells("cse").Value * row2.Cells("pricecase").Value) + (price_packs * row2.Cells("pack").Value))).ToString("N2")
            lblNetTotal.Text = CDbl(lblGrossTotal.Text + (CDbl(row2.cells("amount").Value))).ToString("N2")
        Next
        lblFreight.Text = CDbl(CDbl(txtFreight.Text).ToString("N2") * (txtTotalCase.Text)).ToString("N2")
        lblNetTotal.Text = CDbl(lblGrossTotal.Text - lblFreight.Text - lblDiscount.Text).ToString("N2")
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

    Private Sub CreatePurchaseOrder_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Purchase Order ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                clearFields()
                Me.Close()
                Me.Dispose()
            End If
        End If
        If e.KeyCode = Keys.F1 Then
            If MsgBox("Are you sure you want to Save Purchase Order ?", MsgBoxStyle.YesNo, "Confirm Saved") = MsgBoxResult.Yes Then
                If KryptonDataGridView1.Rows.Count = 0 Then
                    MessageBox.Show("Please Add Product To Continue", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)


                ElseIf txtReceiptNo.Text = "" Then
                    MessageBox.Show("Please enter receipt number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtReceiptNo.Focus()
                    Exit Sub
                ElseIf cboSupplier.Text = "" Then

                    MessageBox.Show("Please enter supplier code", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    cboSupplier.Focus()
                    Exit Sub
                ElseIf txtRrno.Text = "" Then
                    MessageBox.Show("Please enter RR number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtRrno.Focus()
                    Exit Sub


                Else
                    Dim dtpurchase As New DataTable
                    If Check_PoNumber(txtReceiptNo.Text) = True Then
                        MessageBox.Show("PO Number Already Exist in Transaction.Please Enter New PO Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtReceiptNo.Focus()
                        Exit Sub
                    End If
                    dtpurchase = Check_PoNumber_From_Purchase(txtReceiptNo.Text)
                    Dim po_number As String = ""
                    Dim po_date As Date = Date.Now
                    Dim supplier As String = ""

                    For Each Row In dtpurchase.Rows
                        po_number = Row("PO_NO")
                        po_date = Row("PO_DATE")
                        supplier = Row("PROD_CLASS")

                    Next

                    If po_number = txtReceiptNo.Text And CDate(po_date).ToString("MM-dd-yyyy") = dtppodate.Value.ToString("MM-dd-yyyy") And supplier = cboSupplier.SelectedValue Then
                        If MsgBox("PO Number Already Exist in Warehouse Receiving . Are you sure you want to add additional item in PO Number?", MsgBoxStyle.YesNo, "Confirm Add Item") = MsgBoxResult.No Then
                            txtReceiptNo.Focus()
                            Exit Sub
                        End If
                    End If
                    If po_number = txtReceiptNo.Text And CDate(po_date).ToString("MM-dd-yyyy") = dtppodate.Value.ToString("MM-dd-yyyy") And supplier <> cboSupplier.SelectedValue Then
                        MessageBox.Show("PO Number Already Exist in  Warehouse Receiving used by another Customer .Please Enter New PO Number or Delete the Existing PO Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtReceiptNo.Focus()
                        Exit Sub
                    End If

                    If po_number = txtReceiptNo.Text And CDate(po_date).ToString("MM-dd-yyyy") <> dtppodate.Value.ToString("MM-dd-yyyy") Then
                        MessageBox.Show("PO Number Already Exist in  Warehouse Receiving used in different Date .Please Enter New PO Number or Delete the Existing PO Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtReceiptNo.Focus()
                        Exit Sub
                    End If

                    'If Check_PoNumber_From_Purchase(txtReceiptNo.Text) = True Then
                    '    MessageBox.Show("PO Number Already Exist in Warehouse Receiving.Please Enter New PO Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    '    txtReceiptNo.Focus()
                    '    Exit Sub
                    'End If

                    If KryptonDataGridView1.Rows.Count > 0 Then
                        Dim getProduct As New Product_Class
                        For Each row In KryptonDataGridView1.Rows
                            Dim dt As DataTable = getProduct.loadBycode(row.cells("code").Value)
                            If row.cells("code").Value = "" Then Continue For
                            Insert_update_purchase_order(txtReceiptNo.Text, dtppodate.Value, row.Cells("Code").Value, cboSupplier.SelectedValue, row.Cells("cse").Value, row.Cells("pack").Value, lblFreight.Text, txtDiscount.Text, row.Cells("amount").Value, row.Cells("pricecase").Value, txtRrno.Text)
                            Dim insertlogs As New SalesEntry_Logs
                            insertlogs.insertPurchaselogs("ADD", txtReceiptNo.Text, cboSupplier.SelectedValue, row.Cells("Code").Value, row.Cells("cse").Value, row.Cells("pack").Value, row.Cells("pricecase").Value, row.Cells("amount").Value, gUsersId, DateTime.Now,
                                                          row.Cells("productdesc").Value, cboSupplier.Text, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
                        Next
                        MessageBox.Show("Transaction saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        clearFields()
                    End If
                End If
            End If
        End If

    End Sub
    Public Sub clearFields()
        txtReceiptNo.Text = ""
        cboSupplier.SelectedIndex = -1
        txtRrno.Text = ""
        dtppodate.Value = DateTime.Now
        txtFreight.Text = 0.00
        txtDiscount.Text = 0.00
        lblGrossTotal.Text = 0.00
        lblDiscount.Text = 0.00
        lblNetTotal.Text = 0.00
        txtTotalCase.Text = 0.00
        lblFreight.Text = 0.00
        KryptonDataGridView1.Rows.Clear()
    End Sub

    Private Function Check_PoNumber(search As String) As Boolean
        Dim con As New DB_Class
        Dim isExist = False

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURHIST WHERE PO_NO = '" & search & "'", CommandType.Text)

        If dt.Rows.Count <> 0 Then

            isExist = True

        End If
        Return isExist
    End Function
    Private Function Check_PoNumber_From_Purchase(search As String) As DataTable
        Dim con As New DB_Class
        Dim isExist = False

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PURCHASE WHERE PO_NO = '" & search & "'", CommandType.Text)


        Return dt
    End Function

    Public Sub Insert_update_purchase_order(receiptno As String, podate As Date, prodcode As String, supplier As String, qtycase As Decimal, qtypck As Decimal, freight As Decimal,
                                            disrate As Decimal, amount As Decimal, pricecase As Decimal, rrno As String)
        Dim con As New DB_Class
        'con.TimeBomb()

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

    Private Sub cboSupplier_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSupplier.SelectedValueChanged

        If cboSupplier.SelectedIndex = -1 Then
            txtDiscount.Text = 0
        Else
            Dim dt As DataTable = load_Supplier_by_cbo(cboSupplier.SelectedValue)
            For Each row In dt.Rows
                If Not IsDBNull(row("DISCOUNT")) Then
                    txtDiscount.Text = CDbl(row("DISCOUNT").ToString).ToString("N2")
                Else
                    txtDiscount.Text = CDbl(0.00).ToString("N2")
                End If
            Next
        End If
    End Sub

    Private Sub txtFreight_Leave(sender As Object, e As EventArgs) Handles txtFreight.Leave
        txtFreight.Text = CDbl(txtFreight.Text).ToString("N2")
    End Sub

    Private Sub KryptonDataGridView1_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles KryptonDataGridView1.CurrentCellDirtyStateChanged
        If KryptonDataGridView1.IsCurrentCellDirty Then
            KryptonDataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)
            If KryptonDataGridView1.CurrentRow.Cells("code").Value = "" Then Exit Sub
            Dim cellValue As String = KryptonDataGridView1.CurrentRow.Cells("code").Value

            Dim getProduct As New Product_Class
            Dim dt As DataTable = getProduct.loadBycode(cellValue)
            For Each row In dt.Rows
                KryptonDataGridView1.CurrentRow.Cells("productdesc").Value = row("PRO_DES").ToString()
            Next
        End If

    End Sub

    Private Sub CreatePurchaseOrder_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        Me.WindowState = FormWindowState.Maximized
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