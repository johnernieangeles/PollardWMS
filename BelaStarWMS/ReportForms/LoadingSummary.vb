Imports Microsoft.Reporting.WinForms

Public Class LoadingSummary

    Private Sub LoadingSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
    End Sub

    Private Sub LoadingSummary_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F1 Then

            Dim dt As New DataTable()
            Dim con As New DB_Class

            Dim dateFrom As Date = dtDateFrom.Value.Date
            Dim dateTo As Date = dtDateTo.Value.Date

            dt = con.ExecuteReader(
                "EXEC sp_select_laodingsummary '" &
                dateFrom.ToString("yyyy-MM-dd") & "','" &
                dateTo.ToString("yyyy-MM-dd") & "'",
                CommandType.Text
            )

            Dim frm As New Form()
            Dim rpt As New ReportViewer()

            rpt.Dock = DockStyle.Fill
            rpt.ProcessingMode = ProcessingMode.Local

            Dim reportPath As String =
                Application.StartupPath & "\Reports\LoadingSummary.rdlc"

            rpt.LocalReport.ReportPath = reportPath
            rpt.LocalReport.DataSources.Clear()

            Dim rds As New ReportDataSource("dsLoadingSummary", dt)
            rpt.LocalReport.DataSources.Add(rds)

            Dim parameters As New List(Of ReportParameter)

            parameters.Add(New ReportParameter("dateFrom", dateFrom))
            parameters.Add(New ReportParameter("dateTo", dateTo))

            rpt.LocalReport.SetParameters(parameters)

            rpt.RefreshReport()

            frm.Controls.Add(rpt)
            frm.WindowState = FormWindowState.Maximized
            frm.ShowDialog()


        End If
    End Sub
End Class