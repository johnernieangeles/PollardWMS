Public Class Search_SalesAdjustment
    Private Sub Search_SalesAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Public Function load_summary_by_SalesInVoice() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHISTTEMP WHERE SALES_INV = '" & txtPoNumber.Text & "' and SALES_DATE = '" & CDate(dtpInvDate.Value).ToString("MM-dd-yyyy") & "'", CommandType.Text)
        Return dt
    End Function
    Public Function load_summary_by_CustomerCode() As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM SALEHISTTEMP WHERE CUSTCODE = '" & CsCode.Text & "' and SALES_DATE = '" & CDate(dtpInvDate.Value).ToString("MM-dd-yyyy") & "'", CommandType.Text)
        Return dt
    End Function

    Private Sub txtPoNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPoNumber.KeyDown
        If e.KeyCode = Keys.Enter Then

            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            Dim dt As DataTable = load_summary_by_SalesInVoice()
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
        End If


    End Sub

    Private Sub CsCode_KeyDown(sender As Object, e As KeyEventArgs) Handles CsCode.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            Dim dt As DataTable = load_summary_by_SalesInVoice()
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
        End If
    End Sub

    Private Sub Search_SalesAdjustment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            If MsgBox("Are you sure you want to Cancel Sales Adjustment ?", MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.Yes Then
                Me.Close()
                Me.Dispose()
            End If
        End If

        If e.KeyCode = Keys.F1 Then
            If MsgBox("Are you sure you want to Save Sales Data Entry ?", MsgBoxStyle.YesNo, "Confirm Receive") = MsgBoxResult.Yes Then
                If KryptonDataGridView1.Rows.Count > 0 Then
                    For Each row In KryptonDataGridView1.Rows
                        If row.cells("SALES_INV").value = "" Then Continue For
                        Save_transaction(CInt(txtPoNumber.Text), dtpInvDate.Value, CsCode.Text, KryptonDataGridView1.Rows(0).Cells("SCODE_PROD").Value)
                        Dim prodClass As New Product_Class
                        prodClass.update_product_inv(row.cells("SCODE_PROD").Value, row.cells("SALES_CASE").Value, row.cells("SALES_PACKS").Value)
                    Next
                    KryptonDataGridView1.Rows.Clear()
                    txtPoNumber.Enabled = True
                    CsCode.Enabled = True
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
                        Cancel_Adjustment(txtPoNumber.Text, dtpInvDate.Value, CsCode.Text, KryptonDataGridView1.Rows(0).Cells("SCODE_PROD").Value)

                    Next
                    KryptonDataGridView1.Rows.Clear()
                    txtPoNumber.Enabled = True
                    CsCode.Enabled = True
                Else
                    MessageBox.Show("No data to cancel", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If
    End Sub

    Private Sub Cancel_Adjustment(salesInv As String, invDate As Date, custNo As String, prodCode As String)
        Dim con As New DB_Class
        con.ExecuteNonQuery("DELETE FROM SALEHISTTEMP  WHERE SALES_INV = '" & salesInv & "'  and CUSTCODE =  '" & custNo & "' and SCODE_PROD =  '" & prodCode & "'", CommandType.Text)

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
            Dim dt As DataTable = load_summary_by_SalesInVoice()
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

        Else

            txtPoNumber.Enabled = False
            CsCode.Enabled = False
            KryptonDataGridView1.Rows.Clear()
            Dim dt As DataTable = load_summary_by_SalesInVoice()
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

        End If




    End Sub
End Class