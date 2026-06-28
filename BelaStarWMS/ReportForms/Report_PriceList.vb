Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms
Public Class Report_PriceList
    Private Sub Report_PriceList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Center_Label()

        Dim obj As New Product_Class
        obj.load_productcategory(cboProductType)

        cboProductType.SelectedIndex = -1

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

        Try
            Dim con As New DB_Class

            Dim sql As String = "
                    SELECT PROD_CAT,
                            K_DES,
                           PROD_CODE,
                           PRO_DES,
                           QTY_CASE,
                           PRICE_PACK,
                           PRICE_CASE
                    FROM PRODUCT inner join CATEGORY on PRODUCT.PROD_CAT = CATEGORY.K_CODE 
                    where MIN_STOCKS <> 0 AND MIN_STOCKS <> ''
                "

            If Not String.IsNullOrWhiteSpace(cboProductType.SelectedValue) Then
                sql &= " AND PROD_CAT = '" & cboProductType.SelectedValue.Replace("'", "''") & "'"
            End If

            sql &= " ORDER BY PROD_CAT, PRO_DES"

            Dim dt As DataTable = con.ExecuteReader(sql, CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Price_List.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)

            Dim categoryText As String

            categoryText = GetCategoryDescription(cboProductType.Text)
            params.Add(New ReportParameter("ProductCategory", categoryText))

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

    Private Sub KryptonPanel1_Paint(sender As Object, e As PaintEventArgs) Handles KryptonPanel1.Paint

    End Sub

    Private Sub cboProductType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProductType.SelectedIndexChanged

    End Sub

    Private Sub CATEGORYBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles CATEGORYBindingSource.CurrentChanged

    End Sub

    Private Sub ReportViewer1_Load(sender As Object, e As EventArgs) Handles ReportViewer1.Load

    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub KryptonPanel2_Paint(sender As Object, e As PaintEventArgs) Handles KryptonPanel2.Paint

    End Sub

    Private Function GetCategoryDescription(kCode As String) As String
        Try
            Dim con As New DB_Class

            Dim sql As String = "SELECT K_DES FROM CATEGORY WHERE K_CODE = '" &
                            kCode.Replace("'", "''") & "'"

            Dim dt As DataTable = con.ExecuteReader(sql, CommandType.Text)

            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("K_DES")) Then
                Return dt.Rows(0)("K_DES").ToString()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Return "ALL PRODUCTS"
    End Function

End Class