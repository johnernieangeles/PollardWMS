Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Receivable_PerAgent_PDC_Report_Form
    Private Sub Receivable_PerAgent_PDC_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

                Using cmd As New OleDbCommand("sp_Select_AR_PDC", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@Agent", agent)
                    cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date)
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date)
                    cmd.Parameters.AddWithValue("@ExcludeBadDebt", cbBadDebt.Checked)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Receivable_PerAgent__PDC_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            rvReceivable.Reset()

            rvReceivable.LocalReport.ReportPath = reportPath
            rvReceivable.LocalReport.DataSources.Clear()

            rvReceivable.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )

            Dim rptParam As New ReportParameter("Agent",
    If(String.IsNullOrEmpty(agent), "All Agents", agent))
            rvReceivable.LocalReport.SetParameters(rptParam)

            Dim pgSettings As New PageSettings()

            pgSettings.Margins = New Margins(0, 0, 0, 0)


            Dim isLetterFound As Boolean = False

            For Each ps As Printing.PaperSize In pgSettings.PrinterSettings.PaperSizes
                If ps.PaperName.ToUpper().Contains("LETTER") Then
                    pgSettings.PaperSize = ps
                    isLetterFound = True
                    Exit For
                End If
            Next

            If Not isLetterFound Then
                pgSettings.PaperSize = New Printing.PaperSize("Short Bond", 850, 1100)
            End If

            rvReceivable.SetPageSettings(pgSettings)

            rvReceivable.RefreshReport()

            rvReceivable.SetDisplayMode(DisplayMode.PrintLayout)

            rvReceivable.ZoomMode = ZoomMode.Percent
            rvReceivable.ZoomPercent = 100

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadInventoryReport()
        Me.rvReceivable.RefreshReport()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class