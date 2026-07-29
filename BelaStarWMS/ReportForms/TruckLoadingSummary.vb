Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class TruckLoadingSummary


    Public _dt As DataTable
    Public _datefrom As Date
    Public _dateto As Date
    Private Sub TruckLoadingSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.ReportViewer1.RefreshReport()
        loadreport()
    End Sub


    Public Sub loadreport()
        Dim con As New DB_Class
        Try
            Dim invoices = _dt.AsEnumerable().
                  Select(Function(r) "'" & r("CS_INV").ToString().Replace("'", "''") & "'")
            Dim dt As DataTable = con.ExecuteReader("           
                    SELECT SALEHIST.SALES_INV,SALEHIST.SALES_DATE,CUSTOMER.C_CODE,CUSTOMER.C_NAME,SCODE_PROD , S_DESC,PRODUCT.QTY_CASE,
					sum(SALES_CASE) as SALES_CASE,SUM(SALES_PACK) as SALES_PACK,			
					 SALEHIST.SALES_AMT 
					 FROM SALEHIST INNER JOIN
                     CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
					 INNER JOIN PRODUCT ON PRODUCT.PROD_CODE = SALEHIST.SCODE_PROD
                     WHERE SALES_INV IN (" & String.Join(",", invoices) & ")
                     GROUP BY SALEHIST.SALES_INV,SALEHIST.SALES_DATE,CUSTOMER.C_CODE,CUSTOMER.C_NAME,SCODE_PROD,S_DESC,SALEHIST.SALES_AMT,PRODUCT.QTY_CASE,SALES_PACK ORDER BY SCODE_PROD
            ", CommandType.Text)


            Dim dt2 As DataTable = con.ExecuteReader("           
                    SELECT SCODE_PROD, SUM(SALES_CASE) + FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) as TOTAL_SALES_CASE,
					 CAST(SUM(SALES_PACK) as int) % CAST(PRODUCT.QTY_CASE AS INT) as  TOAL_SALES_PACK
					 FROM SALEHIST INNER JOIN
                     CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
					 INNER JOIN PRODUCT ON PRODUCT.PROD_CODE = SALEHIST.SCODE_PROD
                     WHERE SALES_INV IN (" & String.Join(",", invoices) & ")
                     GROUP BY SCODE_PROD,S_DESC,PRODUCT.QTY_CASE ORDER BY SCODE_PROD
            ", CommandType.Text)



            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "TruckLoadingSummary.rdlc")


            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("datefrom", CDate(_datefrom).ToString("MM - dd - yyyy")))
            params.Add(New ReportParameter("dateto", CDate(_dateto).ToString("MM - dd - yyyy")))


            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet2", dt2)
            )
            ReportViewer1.LocalReport.SetParameters(params)

            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()



        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub TruckLoadingSummary_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Close()
        Me.Dispose()
    End Sub
End Class