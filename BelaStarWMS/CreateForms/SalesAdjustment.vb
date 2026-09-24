Public Class SalesAdjustment
    Public _salesInv As String
    Public _salesDate As Date
    Public _custCode As String
    Public _prodCode As String
    Public _areacode As String
    Public _case As Decimal
    Public _pack As Decimal
    Public _custName As String


    Private Sub SalesAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'BelastarDataSet.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter.Fill(Me.BelastarDataSet.PRODUCT)

        Dim dt As DataTable = load_summary_by_SalesInVoice()
        For Each row In dt.Rows
            _case = row("SALES_CASE")
            _pack = row("SALES_PACK")
            KryptonDataGridView1.Rows.Add(_prodCode, row("S_DESC"), row("SALES_CASE"), row("SALES_PACK"), 0, row("DISC_CASE"), row("SALES_AMT"))
        Next

    End Sub

    Private Sub SalesAdjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Sales Entry ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                Me.Close()
                Me.Dispose()
            End If
        End If
        If e.KeyCode = Keys.F1 Then
            If MsgBox("Are you sure you want to Update Sales Entry ?", MsgBoxStyle.YesNo, "Confirm Update") = MsgBoxResult.Yes Then

                Update_Sales_Adjustment()
                update_AR(_salesInv)
                With Search_SalesAdjustment
                    .KryptonDataGridView1.Rows.Clear()
                    .load_summary_by_SalesInVoice()
                End With
                Me.Close()
                Me.Dispose()
            End If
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
            If KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = 0 Then
                KryptonDataGridView1.Rows(e.RowIndex).Cells("price").Value = row("PRICE_CASE").ToString()
            End If
            If KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = 0 Then
                KryptonDataGridView1.Rows(e.RowIndex).Cells("discount").Value = row("DISC").ToString()
            End If
            price_packs = CDbl(row("Price_Pack").ToString()).ToString("N2")
            KryptonDataGridView1.Rows(e.RowIndex).Cells("amount").Value = 0.00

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

    End Sub

    Public Function load_summary_by_SalesInVoice() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP (1) * FROM SALEHIST WHERE SALES_INV = '" & _salesInv & "' and SALES_DATE = '" & _salesDate & "' and SCODE_PROD = '" & _prodCode & "' and SALES_CASE =" & _case & " and SALES_PACK = " & _pack & " ", CommandType.Text)
        Return dt
    End Function

    Private Sub Update_Sales_Adjustment()
        Dim getProduct As New Product_Class
        For Each row In KryptonDataGridView1.Rows
            If row.Cells("code").Value = "" Then Continue For
            Dim amount As Decimal
            Dim price_packs As Decimal = CDbl(row.Cells("price").Value).ToString("N2")
            amount = CDbl(((row.Cells("ProductCase").Value * row.Cells("price").Value) + (row.Cells("packs").Value * price_packs))).ToString("N2")
            Dim discount As Decimal = (row.Cells("ProductCase").Value * row.Cells("discount").Value)
            update_adjustment(_salesInv, _salesDate, row.Cells("code").Value, row.Cells("ProductCase").Value, row.Cells("packs").Value, amount, row.Cells("discount").Value, discount)
            getProduct.update_product_inv(row.Cells("code").Value, row.Cells("ProductCase").Value, row.Cells("packs").Value)
            getProduct.update_product_inv_add(_prodCode, _case, _pack)

            Dim insertlogs As New SalesEntry_Logs
            insertlogs.insertlogs("ADJUST", _salesInv, _custCode, row.Cells("code").Value, row.Cells("ProductCase").Value, row.Cells("packs").Value, row.Cells("price").Value, amount, gUsersId, DateTime.Now, row.Cells("ProductDescription").Value,
                                                        _custName, String.Concat(gUsersFName, " ", gUsersMName, ". ", gUsersLName))
        Next
    End Sub

    Private Sub update_adjustment(salesInv As String, salesDate As Date, prodCode As String, qtyCase As Decimal, qtyPack As Decimal, amount As Decimal, discase As Decimal, discount As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE TOP (1)SALEHIST SET SCODE_PROD = '" & prodCode & "', SALES_CASE = " & qtyCase & ", SALES_PACK = " & qtyPack & ", 
                                SALES_AMT = " & amount & " ,DISC_CASE = '" & discase & "', DISCOUNT = '" & discount & "'
                                WHERE SALES_INV = '" & salesInv & "' and cast(SALES_DATE as date) = '" & salesDate.Date.ToString("yyyy-MM-dd") & "' and SCODE_PROD = '" & _prodCode & "'and SALES_CASE = " & _case & " and SALES_PACK = " & _pack & "", CommandType.Text)
    End Sub

    Private Sub SalesAdjustment_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub update_AR(salesInv As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHIST  WHERE SALES_INV = '" & salesInv & "' ", CommandType.Text)

        Dim arAmount As Decimal = 0

        For Each row In dt.Rows
            arAmount = (arAmount) + row("SALES_AMT")
        Next

        con.ExecuteNonQuery("UPDATE AR SET AR_AMOUNT = '" & arAmount & "' ,AR_BALANCE =  '" & arAmount & "' WHERE AR_INVNO = '" & salesInv & "'", CommandType.Text)

    End Sub

End Class