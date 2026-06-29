Imports Microsoft.Reporting.WinForms
Imports System.IO

Public Class Report_SummaryPerInvoice
    Private Sub Report_SummaryPerInvoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
            Dim dt As DataTable = con.ExecuteReader("SELECT CAST(SALES_DATE AS DATE) AS 'SALESDATE', SALES_INV, CUSTCODE, S_ROUTCODE , CUSTOMER.C_NAME, SUM(SALES_CASE) AS 'CASE', SUM(SALES_PACK) AS 'PACK', SUM(SALES_AMT) AS 'AMOUNT'
            FROM SALEHIST 
            INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
            WHERE (CAST(SALES_DATE AS DATE) BETWEEN CAST('" & dtpDateFrom.Value.Date & "' AS DATE) AND CAST('" & dtpDateTo.Value.Date & "' AS DATE))
            GROUP BY SALES_DATE, SALES_INV, CUSTCODE, S_ROUTCODE, C_NAME
            ORDER BY SALES_DATE", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Summary_PerInvoice.rdlc")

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

            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Report_SummaryPerInvoice_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub
End Class