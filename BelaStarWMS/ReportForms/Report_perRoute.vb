Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports Microsoft.Reporting.WinForms

Public Class Report_perRoute
    Dim SManName As String
    Private Sub Report_perRoute_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Center_Label()
        Me.ReportViewer1.RefreshReport()
        Dim DBClass As New DB_Class
        DBClass.Load_to_combo(cbSalesman, "SELECT ACODE, LEFT(ACODE + SPACE(8), 8) + ASALESMAN AS SALESNAME FROM AGENT ORDER BY ASALESMAN")
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            Dim SmancodeQuery As String = ""
            If cbSalesman.Text <> "" Then
                If cbSalesman.SelectedIndex = -1 Then
                    MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                SManName = cbSalesman.GetItemText(cbSalesman.SelectedItem)
                SmancodeQuery = "AND SALEHIST.S_SRCODE = '" & cbSalesman.SelectedValue & "' "
            Else
                SManName = " "
            End If

            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT SALEHIST.S_ROUTCODE, ROUTE.ROUTE_NAME, SUM(SALES_CASE) AS 'CASE', SUM(SALES_PACK) AS 'PACK', SUM(SALES_AMT) AS 'AMOUNT'
            FROM SALEHIST
            INNER JOIN ROUTE ON SALEHIST.S_ROUTCODE = ROUTE.ROUTE_CODE
            WHERE (CAST(SALES_DATE AS DATE) BETWEEN CAST('" & dtpDateFrom.Value.Date & "' AS DATE) AND CAST('" & dtpDateTo.Value.Date & "' AS DATE)) " & SmancodeQuery & "
            GROUP BY S_ROUTCODE, ROUTE_NAME
            ORDER BY S_ROUTCODE", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerRoute.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("DateTo", dtpDateTo.Value.Date))
            params.Add(New ReportParameter("DateFrom", dtpDateFrom.Value.Date))
            params.Add(New ReportParameter("Sname", SManName))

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

    Private Sub Report_perRoute_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub
End Class