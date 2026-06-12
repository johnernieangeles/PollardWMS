Imports Microsoft.Reporting.WinForms
Imports System.IO

Public Class Report_SalesPerDay
    Private Sub Report_SalesPerDay_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Center_Label()
        Me.ReportViewer1.RefreshReport()
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT
            CAST(SALES_DATE AS DATE) AS 'SALESDATE',
            DATENAME(WEEKDAY, SALES_DATE) AS DayName,
            SUM(SALES_CASE) AS 'CASE',
            SUM(SALES_PACK) AS 'PACK',
            SUM(SALES_AMT) AS 'AMOUNT',
            COUNT(DISTINCT CUSTCODE) AS 'CustomerCount'
            FROM SALEHIST
            WHERE (SALES_DATE BETWEEN  '" & dtpDateFrom.Value.Date & "' AND '" & dtpDateTo.Value.Date & "')
            GROUP BY SALES_DATE
            ORDER BY SALES_DATE ASC", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerDay.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("DateTo", dtpDateTo.Value.Date))
            params.Add(New ReportParameter("DateFrom", dtpDateFrom.Value.Date))

            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )
            ReportViewer1.LocalReport.SetParameters(params)

            ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)

            ' Centers the report within the viewer
            ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth

            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


End Class