Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Purchase_Report_per_Year
    Private Sub Purchase_Report_per_Year_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ReportViewer1.RefreshReport()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        loadreport()
    End Sub

    Public Sub loadreport()
        Dim con As New DB_Class
        Try

            Dim dt As DataTable = con.ExecuteReader("
                 SELECT DATENAME(MONTH,PURHIST.PO_DATE) as date,DATENAME(YEAR,PURHIST.PO_DATE) as _year,PURHIST.PER_CASE,PURHIST.QUANTITY,PURHIST.QTY_PC,PURHIST.AMOUNT FROM PURHIST INNER JOIN DISCOUNT ON PURHIST.PROD_CLASS = DISCOUNT.CLASS
            	INNER JOIN PRODUCT ON PURHIST.PRODUCTCOD = PRODUCT.PROD_CODE  WHERE DATENAME(YEAR,PURHIST.PO_DATE) = '" & year.Text & "' 	ORDER BY DATEPART(MONTH,PURHIST.PO_DATE)
            ", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Purchase_Report_per_Year.rdlc")


            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("year", year.Text))


            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )
            ReportViewer1.LocalReport.SetParameters(params)


            ReportViewer1.RefreshReport()



        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
End Class