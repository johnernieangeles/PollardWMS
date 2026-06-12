Imports Microsoft.Reporting.WinForms
Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.IO

Public Class Report_perCustomerSKU
    Dim SmanCode As String
    Dim SManName As String
    Private Sub Report_perCustomerSKU_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            If txtSmanCode.Text = "" Then
                MessageBox.Show("Please enter a Salesman Code.", "Salesman Code Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtSmanCode.Focus()
                Exit Sub
            ElseIf Not Salesman_Exist(txtSmanCode.Text) Then
                Exit Sub
            End If
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT SALEHIST.CUSTCODE, CUSTOMER.C_NAME, SALEHIST.SCODE_PROD, S_DESC,
            SUM(SALES_CASE) + FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) AS 'CASE', 
            SUM(SALES_PACK)- (FLOOR(SUM(SALES_PACK) / PRODUCT.QTY_CASE) * PRODUCT.QTY_CASE) AS 'PACK', 
            SUM(SALES_AMT) AS 'AMOUNT'
            FROM SALEHIST
            INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
            INNER JOIN PRODUCT ON SALEHIST.SCODE_PROD = PRODUCT.PROD_CODE
            WHERE (SALES_DATE BETWEEN '" & dtpDateFrom.Value.Date & "' AND '" & dtpDateTo.Value.Date & "') AND S_SRCODE = '" & txtSmanCode.Text & "'
            GROUP BY CUSTCODE, C_NAME, SCODE_PROD, S_DESC, QTY_CASE
            ORDER BY CUSTCODE ASC", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_PerCustomerSKU.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("DateTo", dtpDateTo.Value.Date))
            params.Add(New ReportParameter("DateFrom", dtpDateFrom.Value.Date))
            params.Add(New ReportParameter("Scode", SmanCode))
            params.Add(New ReportParameter("Sname", SManName))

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

    Private Sub txtSmanCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSmanCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            dtpDateFrom.Focus()
        ElseIf e.KeyChar = ChrW(Keys.Space) Then
            e.Handled = True
        End If
    End Sub

    Private Function Salesman_Exist(SalesmanCode As String) As Boolean
        Dim isExist As Boolean = False
        Dim DB As New DB_Class
        Dim sql As String = "SELECT TOP 1 ACODE, ASALESMAN FROM AGENT WHERE ACODE = ?"
        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@SalesManCode", txtSmanCode.Text)
        }
        Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

        If dt.Rows.Count > 0 Then
            isExist = True
            For Each row In dt.Rows
                SmanCode = row("ACODE")
                SManName = row("ASALESMAN")
            Next
        Else
            MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSmanCode.Focus()
        End If
        Return isExist
    End Function

End Class