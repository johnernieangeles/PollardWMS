Imports Microsoft.Reporting.WinForms
Imports System.IO

Public Class Report_perProductCategory
    Private Sub Report_perProductCategory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            Dim dt As DataTable = con.ExecuteReader("SELECT CATEGORY.K_CODE, CATEGORY.K_DES, SALEHIST.SCODE_PROD, PRODUCT.PRO_DES,
            SUM(SALES_CASE) + FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) AS 'CASE', 
            SUM(SALES_PACK)- (FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) * PRODUCT.QTY_CASE) AS 'PACK', 
            SUM(SALES_AMT) AS 'AMOUNT' FROM SALEHIST
            INNER JOIN PRODUCT ON SALEHIST.SCODE_PROD = PRODUCT.PROD_CODE
            INNER JOIN CATEGORY ON SALEHIST.SALE_CAT = CATEGORY.K_CODE
            WHERE (SALES_DATE BETWEEN '" & dtpDateFrom.Value.Date & "' AND '" & dtpDateTo.Value.Date & "')
            GROUP BY K_CODE, K_DES, SCODE_PROD, PRO_DES, QTY_CASE
            ORDER BY K_CODE, SCODE_PROD", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerProductCateg.rdlc")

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