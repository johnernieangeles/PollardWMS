Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Receivable_Town_Report_Form
    Private Sub Receivable_Town_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadSalemanCode()
        LoadRoute()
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

    Private Sub LoadRoute()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT " & "ROUTE_CODE, " & "ROUTE_NAME, " & "ROUTE_CODE + ' - ' + ROUTE_NAME AS DisplayText " & "FROM ROUTE order by ROUTE_CODE asc"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cbTown1.DataSource = dt.Copy()
                    cbTown1.DisplayMember = "DisplayText"
                    cbTown1.ValueMember = "ROUTE_CODE"

                    cbTown2.DataSource = dt.Copy()
                    cbTown2.DisplayMember = "DisplayText"
                    cbTown2.ValueMember = "ROUTE_CODE"

                    cbTown3.DataSource = dt.Copy()
                    cbTown3.DisplayMember = "DisplayText"
                    cbTown3.ValueMember = "ROUTE_CODE"

                    cbTown1.SelectedIndex = -1
                    cbTown2.SelectedIndex = -1
                    cbTown3.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadInventoryReport()
        Me.rvTown.RefreshReport()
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

                Using cmd As New OleDbCommand("sp_Select_AR_PerRoute", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date)
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date)
                    cmd.Parameters.AddWithValue("@Agent", agent)


                    cmd.Parameters.AddWithValue("@Route1",
                    If(cbTown1.SelectedIndex = -1,
                       DBNull.Value,
                       cbTown1.SelectedValue.ToString()))

                    cmd.Parameters.AddWithValue("@Route2",
                    If(cbTown2.SelectedIndex = -1,
                       DBNull.Value,
                       cbTown2.SelectedValue.ToString()))

                    cmd.Parameters.AddWithValue("@Route3",
                    If(cbTown3.SelectedIndex = -1,
                       DBNull.Value,
                       cbTown3.SelectedValue.ToString()))

                    cmd.Parameters.AddWithValue("@ExcludeBadDebt", cbBadDebt.Checked)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Receivable_PerRoute_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            rvTown.Reset()

            rvTown.LocalReport.ReportPath = reportPath
            rvTown.LocalReport.DataSources.Clear()

            rvTown.LocalReport.DataSources.Add(
            New ReportDataSource("DataSet1", dt)
        )

            Dim params As ReportParameter() = {
            New ReportParameter("Agent", If(String.IsNullOrEmpty(agent), "All Agents", agent)),
            New ReportParameter("DateFrom", dtpDateFrom.Value.ToString("MM/dd/yyyy")),
            New ReportParameter("DateTo", dtpDateTo.Value.ToString("MM/dd/yyyy")),
            New ReportParameter("Route1", cbTown1.Text),
            New ReportParameter("Route2", cbTown2.Text),
            New ReportParameter("Route3", cbTown3.Text)
        }

            rvTown.LocalReport.SetParameters(params)

            rvTown.LocalReport.SetParameters(params)

            Dim pgSettings As New Printing.PageSettings()

            pgSettings.Landscape = True
            pgSettings.Margins = New Printing.Margins(0, 0, 0, 0)

            Dim folioFound As Boolean = False

            For Each ps As Printing.PaperSize In pgSettings.PrinterSettings.PaperSizes
                If ps.PaperName.ToUpper().Contains("FOLIO") Then
                    pgSettings.PaperSize = ps
                    folioFound = True
                    Exit For
                End If
            Next

            If Not folioFound Then
                Try
                    pgSettings.PaperSize = New Printing.PaperSize("Folio", 850, 1300)
                Catch ex As Exception
                    MessageBox.Show("Folio paper size is not available on this printer.")
                End Try
            End If

            rvTown.SetPageSettings(pgSettings)

            rvTown.RefreshReport()

            rvTown.SetDisplayMode(DisplayMode.PrintLayout)
            rvTown.ZoomMode = ZoomMode.Percent
            rvTown.ZoomPercent = 100

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Menu_Form.Load_MDI(DashBoard)
    End Sub
End Class