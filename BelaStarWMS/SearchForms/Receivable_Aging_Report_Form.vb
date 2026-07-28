Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox
Imports Microsoft.Reporting.WinForms

Public Class Receivable_Aging_Report_Form
    Private Sub Receivable_Aging_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadSalemanCode()
    End Sub

    Private Sub LoadSalemanCode()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT " & "ACODE, " & "ASALESMAN, " & "ACODE + ' - ' + ASALESMAN AS DisplayText " & "FROM AGENT"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cboAgent.DataSource = dt
                    cboAgent.DisplayMember = "DisplayText"
                    cboAgent.ValueMember = "ACODE"

                    cboAgent.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub LoadInventoryReport()

        Try

            Dim agent As String = ""
            If cboAgent.SelectedIndex <> -1 Then
                agent = cboAgent.SelectedValue.Trim()
            End If

            Dim connString As String = My.Settings.ConnString

            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Using cmd As New OleDbCommand("sp_Select_AgingSummary_PerSalesman", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@Salesman", agent)
                    cmd.Parameters.AddWithValue("DateFrom", dtpDateFrom.Value)
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value)
                    cmd.Parameters.AddWithValue("@ExcludeBadDebt", cbBadDebt.Checked)


                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "AgingSummary_PerSalesman.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            rvCollectionAging.Reset()

            rvCollectionAging.LocalReport.ReportPath = reportPath
            rvCollectionAging.LocalReport.DataSources.Clear()

            rvCollectionAging.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )

            Dim params As ReportParameter() = {
                New ReportParameter("Salesman",
    If(String.IsNullOrEmpty(agent), "All Agents", agent)),
    New ReportParameter("DateFrom", dtpDateFrom.Value.ToString("MM/dd/yyyy")),
    New ReportParameter("DateTo", dtpDateTo.Value.ToString("MM/dd/yyyy")),
    New ReportParameter("DueDate", cbDueDate.Checked)
}

            rvCollectionAging.LocalReport.SetParameters(params)

            Dim pgSettings As New PageSettings()

            pgSettings.Margins = New Margins(0, 0, 0, 0)

            For Each ps As Printing.PaperSize In pgSettings.PrinterSettings.PaperSizes
                If ps.PaperName.ToUpper().Contains("LETTER") Then
                    pgSettings.PaperSize = ps
                    Exit For
                End If
            Next

            rvCollectionAging.SetPageSettings(pgSettings)

            rvCollectionAging.RefreshReport()

            rvCollectionAging.SetDisplayMode(DisplayMode.PrintLayout)

            rvCollectionAging.ZoomMode = ZoomMode.Percent
            rvCollectionAging.ZoomPercent = 100

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadInventoryReport()
        Me.rvCollectionAging.RefreshReport()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class