Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports Microsoft.Reporting.WinForms

Public Class Report_perProductCategory
    Dim SCategory As String
    Private Sub Report_perProductCategory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Center_Label()
        Me.ReportViewer1.RefreshReport()
        Dim DBClass As New DB_Class
        DBClass.Load_to_combo(cbCategory, "SELECT K_CODE, LEFT(K_CODE + SPACE(8), 8) + K_DES AS SALESNAME FROM CATEGORY ORDER BY K_DES")
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try

            Dim CategoryQuery As String = ""
            If cbCategory.Text <> "" Then
                If cbCategory.SelectedIndex = -1 Then
                    MessageBox.Show("Category does not exist.", "Category Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                SCategory = cbCategory.GetItemText(cbCategory.SelectedItem)
                CategoryQuery = "AND CATEGORY.K_CODE = '" & cbCategory.SelectedValue & "' "
            Else
                SCategory = " "
            End If

            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT CATEGORY.K_CODE, CATEGORY.K_DES, SALEHIST.SCODE_PROD, PRODUCT.PRO_DES,
            SUM(SALES_CASE) + FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) AS 'CASE', 
            SUM(SALES_PACK)- (FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) * PRODUCT.QTY_CASE) AS 'PACK', 
            SUM(SALES_AMT) AS 'AMOUNT' FROM SALEHIST
            INNER JOIN PRODUCT ON SALEHIST.SCODE_PROD = PRODUCT.PROD_CODE
            INNER JOIN CATEGORY ON SALEHIST.SALE_CAT = CATEGORY.K_CODE
            WHERE (CAST(SALES_DATE AS DATE) BETWEEN CAST('" & dtpDateFrom.Value.Date & "' AS DATE) AND CAST('" & dtpDateTo.Value.Date & "' AS DATE)) " & CategoryQuery & "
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
            params.Add(New ReportParameter("SCategory", SCategory))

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

    Private Sub Report_perProductCategory_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub
End Class