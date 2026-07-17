Imports System.Data.OleDb
Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001

Public Class Report_SalesHistory
    Dim SManName As String
    Private Sub Report_SalesHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Center_Label()
        Me.ReportViewer1.RefreshReport()
        Dim DBClass As New DB_Class
        DBClass.Load_to_combo(cbSalesman, "SELECT ACODE, LEFT(ACODE + SPACE(8), 8) + ASALESMAN AS SALESNAME FROM AGENT ORDER BY ASALESMAN")
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub Report_SalesHistory_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            cbSalesman.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Function CheckCustCode(Custcode As String)
        Dim isExist As Boolean = False
        Dim DB As New DB_Class
        Dim sql As String = "SELECT TOP 1 C_CODE, C_NAME FROM CUSTOMER WHERE C_CODE = ?"
        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@CustCode", txtCustCode.Text)
        }
        Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)
        If dt.Rows.Count > 0 Then
            For Each row In dt.Rows
                isExist = True
                SManName = row("C_CODE") + "  " + row("C_NAME")
            Next
        Else
            MessageBox.Show("Customer does not exist.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustCode.Focus()
        End If
        Return isExist
    End Function

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            SManName = ""
            Dim SmancodeQuery As String = ""
            If txtCustCode.Text <> "" Then
                If CheckCustCode(txtCustCode.Text) Then
                    SmancodeQuery = " AND SALEHIST.CUSTCODE = '" & txtCustCode.Text & "' "
                Else
                    txtCustCode.Focus()
                    Exit Sub
                End If
            End If


            If cbSalesman.Text <> "" Then
                If cbSalesman.SelectedIndex = -1 Then
                    MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If SManName = "" Then
                    SManName = cbSalesman.GetItemText(cbSalesman.SelectedItem)
                Else
                    SManName = SManName + "  |  " + cbSalesman.GetItemText(cbSalesman.SelectedItem)
                End If
                SmancodeQuery = SmancodeQuery + "AND SALEHIST.S_SRCODE = '" & cbSalesman.SelectedValue & "' "
            Else
                If SManName = "" Then
                    SManName = " "
                End If
            End If

            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT SALEHIST.CUSTCODE, CUSTOMER.C_NAME, SALES_INV,CAST(SALES_DATE AS DATE) as SalesDate, SALEHIST.SCODE_PROD, S_DESC,SALES_CASE, SALES_PACK, SALES_AMT
            FROM SALEHIST
            INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
            INNER JOIN PRODUCT ON SALEHIST.SCODE_PROD = PRODUCT.PROD_CODE
            WHERE (CAST(SALES_DATE AS DATE) BETWEEN '" & dtpDateFrom.Value.Date & "' AND '" & dtpDateTo.Value.Date & "') " & SmancodeQuery & "
            ORDER BY  SALES_DATE, SALES_INV ,CUSTOMER.C_NAME, S_DESC", CommandType.Text)


            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_SalesHistory.rdlc")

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
End Class