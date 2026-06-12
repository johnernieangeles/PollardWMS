Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Report_perYear
    Private Sub Report_perYear_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            Dim dt As DataTable = con.ExecuteReader("WITH Months AS
(
    SELECT 1 AS MonthNo, 'January' AS MonthName
    UNION ALL SELECT 2, 'February'
    UNION ALL SELECT 3, 'March'
    UNION ALL SELECT 4, 'April'
    UNION ALL SELECT 5, 'May'
    UNION ALL SELECT 6, 'June'
    UNION ALL SELECT 7, 'July'
    UNION ALL SELECT 8, 'August'
    UNION ALL SELECT 9, 'September'
    UNION ALL SELECT 10, 'October'
    UNION ALL SELECT 11, 'November'
    UNION ALL SELECT 12, 'December'
)
SELECT
    M.MonthName AS monthName,
    ISNULL(SUM(S.SALES_CASE), 0) AS [CASE],
    ISNULL(SUM(S.SALES_PACK), 0) AS [PACK],
    ISNULL(SUM(S.SALES_AMT), 0) AS [AMOUNT]
FROM Months M
LEFT JOIN SALEHIST S
    ON MONTH(S.SALES_DATE) = M.MonthNo
    AND YEAR(S.SALES_DATE) = '" & dtpDateTo.Value.Year.ToString & "'
GROUP BY
    M.MonthNo,
    M.MonthName
ORDER BY
    M.MonthNo;", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerYear.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("Year", dtpDateTo.Value.Date.Year))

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