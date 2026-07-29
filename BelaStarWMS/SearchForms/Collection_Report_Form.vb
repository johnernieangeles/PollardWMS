Imports System.Data.OleDb
Imports Microsoft.Reporting.WinForms

Public Class Collection_Report_Form
    Private Sub Collection_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomerCode()
        LoadSalesmanCode()
    End Sub
    Private Sub LoadCustomerCode()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT DISTINCT " & "COL_CODE, " & "COL_NAME, " & "COL_CODE + ' - ' + COL_NAME AS DisplayText " & "FROM COLLECT order by COL_NAME asc"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cbCustomeCode.DataSource = dt
                    cbCustomeCode.DisplayMember = "DisplayText"
                    cbCustomeCode.ValueMember = "COL_CODE"

                    cbCustomeCode.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub LoadSalesmanCode()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT " & "ACODE, " & "ASALESMAN, " & "ACODE + ' - ' + ASALESMAN AS DisplayText " & "FROM AGENT"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cbSalesmanCode.DataSource = dt
                    cbSalesmanCode.DisplayMember = "DisplayText"
                    cbSalesmanCode.ValueMember = "ACODE"

                    cbSalesmanCode.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub cbCustomeCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbCustomeCode.SelectedIndexChanged

        If cbCustomeCode.SelectedIndex <> -1 Then

            Dim drv As DataRowView = CType(cbCustomeCode.SelectedItem, DataRowView)

            tbCustomerName.Text = drv("COL_NAME").ToString()

        Else
            tbCustomerName.Clear()
        End If

    End Sub

    Private Sub cbCustomerAll_CheckedChanged(sender As Object, e As EventArgs) Handles cbCustomerAll.CheckedChanged

        If cbCustomerAll.Checked Then

            cbCustomeCode.SelectedIndex = -1
            cbCustomeCode.Text = ""
            tbCustomerName.Clear()
            cbCustomeCode.Enabled = False

        Else
            cbCustomeCode.Enabled = True

        End If

    End Sub
    Private Sub cbAllSalesCode_CheckedChanged(sender As Object, e As EventArgs) Handles cbAllSalesCode.CheckedChanged

        If cbAllSalesCode.Checked Then

            cbSalesmanCode.SelectedIndex = -1
            cbSalesmanCode.Text = ""
            cbSalesmanCode.Enabled = False

        Else
            cbSalesmanCode.Enabled = True
        End If

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
        Dispose()
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        Try
            'If cbCustomeCode.SelectedIndex = -1 And cbCustomerAll.Checked = False Then
            '    MessageBox.Show("Please select a customer or check the 'All Customers' option.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Exit Sub
            'End If

            If cbSalesmanCode.SelectedIndex = -1 And cbAllSalesCode.Checked = False Then
                MessageBox.Show("Please select a Salesman or check the 'All Salesman Code' option.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim CustomerCode As String = ""
            Dim SalesCode As String = ""
            Dim CollectType As String = "ALL"

            'Dim CustomerCode As String = ""

            If Not cbCustomerAll.Checked Then

                If cbCustomeCode.SelectedIndex >= 0 Then
                    ' User selected from the dropdown
                    CustomerCode = cbCustomeCode.SelectedValue.ToString()

                Else
                    ' User typed a customer code
                    Dim dtCustomer As DataTable = CType(cbCustomeCode.DataSource, DataTable)

                    Dim rows = dtCustomer.Select("COL_CODE = '" &
                                     cbCustomeCode.Text.Trim().Replace("'", "''") &
                                     "'")

                    If rows.Length > 0 Then
                        CustomerCode = rows(0)("COL_CODE").ToString()
                    Else
                        MessageBox.Show("Customer code does not exist.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        cbCustomeCode.Focus()
                        Exit Sub
                    End If

                End If

            End If

            'If cbCustomerAll.Checked = False Then
            '    CustomerCode = cbCustomeCode.SelectedValue
            'End If

            If cbAllSalesCode.Checked = False Then
                SalesCode = cbSalesmanCode.SelectedValue
            End If

            If rbCheck.Checked Then
                CollectType = "CHECK"

            ElseIf rbCash.Checked Then
                CollectType = "CASH"

            ElseIf rbDiscount.Checked Then
                CollectType = "DISCOUNT"

            ElseIf rbBO.Checked Then
                CollectType = "B.O."

            ElseIf rbEWT.Checked Then
                CollectType = "EWT"

            ElseIf rbAll.Checked Then
                CollectType = "ALL"
            End If

            Dim dt As New DataTable()

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Using cmd As New OleDbCommand("sp_Select_Collect", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@CustomersCode", CustomerCode)
                    cmd.Parameters.AddWithValue("@CollectType", CollectType)
                    cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date)
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date)
                    cmd.Parameters.AddWithValue("@SalesCode", SalesCode)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim frm As New Collection_Report_Viewer_Form

            frm.DateFrom = dtpDateFrom.Value.ToString("MM/dd/yyyy")
            frm.DateTo = dtpDateTo.Value.ToString("MM/dd/yyyy")

            If cbAllSalesCode.Checked Then
                frm.SalesCode = "ALL"
            Else
                frm.SalesCode = cbSalesmanCode.Text
            End If

            frm.CollectType = CollectType

            frm.rvCollection.LocalReport.ReportPath = Application.StartupPath & "\Reports\Collection_Report.rdlc"

            frm.rvCollection.LocalReport.DataSources.Clear()

            frm.rvCollection.LocalReport.DataSources.Add(New ReportDataSource("DataSet1", dt))

            frm.ShowDialog()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub
    Private Sub Collection_Report_Viewer_Form_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub cbCustomeCode_KeyDown(sender As Object, e As KeyEventArgs) Handles cbCustomeCode.KeyDown

        If e.KeyCode <> Keys.Enter Then Exit Sub

        e.SuppressKeyPress = True

        Dim customerCode As String = cbCustomeCode.Text.Trim()

        If customerCode = "" Then Exit Sub

        Try

            Using conn As New OleDbConnection(My.Settings.ConnString)

                conn.Open()

                Dim sql As String = "SELECT COL_NAME FROM COLLECT WHERE COL_CODE = ?"

                Using cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@COL_CODE", customerCode)

                    Dim result = cmd.ExecuteScalar()

                    If result IsNot Nothing Then

                        tbCustomerName.Text = result.ToString()

                    Else

                        tbCustomerName.Clear()

                        MessageBox.Show("Customer Code does not exist.",
                                        "Invalid Customer",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error)

                        cbCustomeCode.Focus()
                        cbCustomeCode.SelectAll()

                    End If

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class