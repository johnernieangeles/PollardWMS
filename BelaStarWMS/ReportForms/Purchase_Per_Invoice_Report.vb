Imports System.IO
Imports Microsoft.Reporting.WinForms
Public Class Purchase_Per_Invoice_Report
    Private Sub Purchase_Per_Invoice_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        loadreport()
    End Sub
    Public Sub loadreport()
        Dim con As New DB_Class
        Try

            Dim dt As DataTable = con.ExecuteReader("
                     SELECT DISCOUNT.CLASSNAME,PRODUCTCOD,PRODUCT.PRO_DES,PURHIST.QUANTITY,PURHIST.QTY_PC, PURHIST.AMOUNT ,PURHIST.FREIGHT  FROM PURHIST INNER JOIN DISCOUNT ON PURHIST.PROD_CLASS = DISCOUNT.CLASS
	                    INNER JOIN PRODUCT ON PURHIST.PRODUCTCOD = PRODUCT.PROD_CODE WHERE PURHIST.PO_NO = '" & txtSalesInv.Text & "'
            ", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Purchase_per_Invoice_Report2.rdlc")


            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("salesinv", txtSalesInv.Text))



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

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Try
            ReportViewer1.PrintDialog()
        Catch ex As Exception
            MessageBox.Show("Unable to print report." & vbCrLf &
                            ex.Message,
                            "Print Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Purchase_Per_Invoice_Report_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub KryptonButton2_Click(sender As Object, e As EventArgs) Handles KryptonButton2.Click
        Me.Close()
        Me.Dispose()

    End Sub

    Private Sub Purchase_Per_Invoice_Report_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Purchase_Per_Invoice_Report_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Enter Then
            loadreport()
        End If
        If e.KeyCode = Keys.Escape Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub
End Class