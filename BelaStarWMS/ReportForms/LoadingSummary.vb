Imports Microsoft.Reporting.WinForms

Public Class LoadingSummary

    Private Sub LoadingSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True

    End Sub

    Private Sub LoadingSummary_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        'If e.KeyCode = Keys.F1 Then

        '    Dim dt As New DataTable()
        '    Dim con As New DB_Class

        '    Dim dateFrom As Date = dtDateFrom.Value.Date
        '    Dim dateTo As Date = dtDateTo.Value.Date

        '    dt = con.ExecuteReader(
        '        "EXEC sp_select_laodingsummary '" &
        '        dateFrom.ToString("yyyy-MM-dd") & "','" &
        '        dateTo.ToString("yyyy-MM-dd") & "'",
        '        CommandType.Text
        '    )

        '    Dim frm As New Form()
        '    Dim rpt As New ReportViewer()

        '    rpt.Dock = DockStyle.Fill
        '    rpt.ProcessingMode = ProcessingMode.Local

        '    Dim reportPath As String =
        '        Application.StartupPath & "\Reports\LoadingSummary.rdlc"

        '    rpt.LocalReport.ReportPath = reportPath
        '    rpt.LocalReport.DataSources.Clear()

        '    Dim rds As New ReportDataSource("dsLoadingSummary", dt)
        '    rpt.LocalReport.DataSources.Add(rds)

        '    Dim parameters As New List(Of ReportParameter)

        '    parameters.Add(New ReportParameter("dateFrom", dateFrom))
        '    parameters.Add(New ReportParameter("dateTo", dateTo))

        '    rpt.LocalReport.SetParameters(parameters)

        '    rpt.RefreshReport()

        '    frm.Controls.Add(rpt)
        '    frm.WindowState = FormWindowState.Maximized
        '    frm.ShowDialog()


        'End If

        If e.KeyCode = Keys.Enter Then
            Dim dt As New DataTable()

            dt = GetLoadingSummaryData(dtDateFrom.Value.ToString("MM-dd-yyyy"), dtDateTo.Value.ToString("MM-dd-yyyy"))

            If dt.Rows.Count > 0 Then
                With SearchLoadingSummary
                    For Each row As DataRow In dt.Rows
                        .DataGridView1.Rows.Add(
                            row("CS_INVNO"),
                            CDate(row("CS_DATE")).ToString("MM - dd - yyyy"),
                            row("CS_CODE"),
                            row("CS_NAME"),
                            row("CS_AMOUNT"),
                            row("CS_REMARKS"),
                            row("CS_SRCODE")
                            )

                    Next
                    ._dateFrom = dtDateFrom.Value.ToString("MM-dd-yyyy")
                    ._dateTo = dtDateTo.Value.ToString("MM-dd-yyyy")

                End With
                Menu_Form.Load_MDI(SearchLoadingSummary)
                Me.Close()
            Else
                MsgBox("No data found for the selected date range.", MsgBoxStyle.Information)
            End If
        End If

        If e.KeyCode = Keys.Escape Then
            Me.Close()
            Me.Dispose()
        End If

    End Sub

    Private Function GetLoadingSummaryData(dateFrom As Date, dateTo As Date) As DataTable
        Dim dt As New DataTable()
        Dim con As New DB_Class
        dt = con.ExecuteReader(
            "
            SELECT DISTINCT SALES_INV as CS_INVNO,SALES_DATE as CS_DATE,CUSTCODE as CS_CODE,CUSTOMER.C_NAME as CS_NAME,SUM(SALEHIST.SALES_AMT) as CS_AMOUNT,'' as CS_REMARKS,CUSTOMER.C_SRCODE as CS_SRCODE 
                FROM SALEHIST INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE =  CUSTOMER.C_CODE
            WHERE (SALEHIST.SALES_DATE BETWEEN '" & dateFrom & "' and '" & dateTo & "')
            GROUP BY SALES_INV,SALES_DATE,CUSTCODE,CUSTOMER.C_NAME,CUSTOMER.C_SRCODE
			ORDER BY SALES_DATE,SALES_INV,CUSTOMER.C_NAME
            ", CommandType.Text
        )
        Return dt
    End Function

    Private Sub LoadingSummary_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub
End Class