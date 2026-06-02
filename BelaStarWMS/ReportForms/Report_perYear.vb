Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Report_perYear
    Private Sub Report_perYear_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            Dim dt As DataTable = con.ExecuteReader("SELECT DATENAME(MONTH, SALES_DATE) AS monthName, SUM(SALES_CASE) AS 'CASE',SUM(SALES_PACK) AS 'PACK',SUM(SALES_AMT) AS 'AMOUNT'
            FROM SALEHIST
            WHERE YEAR(SALES_DATE) = '" & dtpDateTo.Value.Year.ToString & "'
            GROUP BY MONTH(SALES_DATE),
            DATENAME(MONTH, SALES_DATE)
            ORDER BY MONTH(SALES_DATE)", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerYear.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("Year", dtpDateTo.Value.Date))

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