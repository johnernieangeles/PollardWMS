Imports Microsoft.Reporting.WinForms
Imports System.Data.OleDb
Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001

Public Class Report_TopAccount
    Dim SManName As String
    Private Sub Report_TopAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            Dim dt As DataTable = con.ExecuteReader("SELECT " & IIf(txtRows.Text = "", "", "TOP(" & txtRows.Text & ")") & " SALEHIST.CUSTCODE, CUSTOMER.C_NAME, ROUTE.ROUTE_NAME AS 'C_ADDRESS' , SUM(SALES_CASE) AS 'CASE', SUM(SALES_PACK) AS 'PACK', SUM(SALES_AMT) AS 'AMOUNT'
            FROM SALEHIST
            INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
            INNER JOIN ROUTE ON SALEHIST.S_ROUTCODE = ROUTE.ROUTE_CODE
            WHERE (CAST(SALES_DATE AS DATE) BETWEEN CAST('" & dtpDateFrom.Value.Date & "' AS DATE) AND CAST('" & dtpDateTo.Value.Date & "' AS DATE)) " & SmancodeQuery & "
            GROUP BY CUSTCODE,C_NAME,ROUTE.ROUTE_NAME
            ORDER BY " & IIf(rbAmount.Checked, "'AMOUNT' DESC, 'CASE' DESC, 'PACK'", "'CASE' DESC, 'PACK' DESC, 'AMOUNT'") & " DESC", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Sales_TopAccounts.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()
            Dim numRow As String = IIf(txtRows.Text = "", "0", txtRows.Text)
            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("DateTo", dtpDateTo.Value.Date))
            params.Add(New ReportParameter("DateFrom", dtpDateFrom.Value.Date))
            params.Add(New ReportParameter("Rows", numRow))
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

    Private Sub txtSmanCode_KeyPress(sender As Object, e As KeyPressEventArgs)
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnNew.Focus()
        ElseIf e.KeyChar = ChrW(Keys.Space) Then
            e.Handled = True
        End If
    End Sub
    'Private Function Salesman_Exist(SalesmanCode As String) As Boolean
    '    Dim isExist As Boolean = False
    '    Dim DB As New DB_Class
    '    Dim sql As String = "SELECT TOP 1 ACODE, ASALESMAN FROM AGENT WHERE ACODE = ?"
    '    Dim params As New List(Of OleDbParameter) From {
    '        New OleDbParameter("@SalesManCode", txtSmanCode.Text)
    '    }
    '    Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

    '    If dt.Rows.Count > 0 Then
    '        isExist = True
    '        For Each row In dt.Rows
    '            SmanCode = row("ACODE")
    '            SManName = row("ASALESMAN")
    '        Next
    '    Else
    '        MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        txtSmanCode.Focus()
    '    End If
    '    Return isExist
    'End Function



    Private Sub txtRows_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRows.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub rbVolume_CheckedChanged(sender As Object, e As EventArgs) Handles rbVolume.CheckedChanged
        If rbVolume.Checked Then
            rbAmount.Checked = False
        End If
    End Sub

    Private Sub rbAmount_CheckedChanged(sender As Object, e As EventArgs) Handles rbAmount.CheckedChanged
        If rbAmount.Checked Then
            rbVolume.Checked = False
        End If
    End Sub

    Private Sub Report_TopAccount_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub
End Class