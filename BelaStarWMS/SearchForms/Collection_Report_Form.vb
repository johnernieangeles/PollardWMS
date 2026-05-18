Imports System.Data.OleDb
Imports Microsoft.Reporting.WinForms

Public Class Collection_Report_Form
    Private Sub Collection_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomerCode()
    End Sub
    Private Sub LoadCustomerCode()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT COL_CODE FROM COLLECT"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cbCustomeCode.DataSource = dt
                    cbCustomeCode.DisplayMember = "COL_CODE"
                    cbCustomeCode.ValueMember = "COL_CODE"

                    cbCustomeCode.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub cbCustomeCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbCustomeCode.SelectedIndexChanged

        Try

            If cbCustomeCode.SelectedIndex <> -1 Then

                Dim connString As String = My.Settings.ConnString

                Using conn As New OleDbConnection(connString)

                    conn.Open()

                    Dim query As String = "SELECT COL_NAME FROM COLLECT WHERE COL_CODE = ?"

                    Using cmd As New OleDbCommand(query, conn)

                        cmd.Parameters.AddWithValue("@COL_CODE", cbCustomeCode.Text)

                        Dim result = cmd.ExecuteScalar()

                        If result IsNot Nothing Then
                            tbCustomerName.Text = result.ToString()
                        Else
                            tbCustomerName.Clear()
                        End If

                    End Using

                End Using

            Else
                tbCustomerName.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try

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

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
        Dispose()
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        Try

            Dim CustomerCode As String = ""
            Dim CollectType As String = "ALL"

            If cbCustomerAll.Checked = False Then
                CustomerCode = cbCustomeCode.Text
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

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim frm As New Collection_Report_Viewer_Form

            frm.rvCollection.LocalReport.ReportPath = Application.StartupPath & "\Reports\Collection_Report.rdlc"

            frm.rvCollection.LocalReport.DataSources.Clear()

            frm.rvCollection.LocalReport.DataSources.Add(
            New ReportDataSource("DataSet1", dt)
        )

            frm.rvCollection.RefreshReport()

            frm.ShowDialog()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class