Imports System.Data.OleDb
Imports Microsoft.Reporting.WinForms
Imports System.IO

Public Class SOA_Report
    Private Sub SOA_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Center_Label()
        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnNew.PerformClick()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Dim custcode As String
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT TOP 1 C_CODE FROM CUSTOMER WHERE C_CODE = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@CustCode", txtCustCode.Text)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    custcode = row("C_CODE")
                    Load_Report(custcode)
                Next
            Else
                MessageBox.Show("Customer does not exist.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCustCode.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub Load_Report(CustCode As String)
        Try
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT C.C_CODE AS AR_CODE,C.C_NAME AS AR_CNAME,C.C_ADDRESS,ISNULL(C.C_TELNO, '--') AS TELNO,ISNULL(CAST(AR.AR_DATE AS DATE), '') AS AR_DATE,ISNULL(AR.AR_INVNO, '') AS AR_INVNO,ISNULL(CAST(AR.AR_DUEDATE AS DATE), CAST( DATEADD(DAY, AR.AR_TERMS, AR.AR_DATE) AS DATE)) AS AR_DUEDATE,ISNULL(AR.AR_AMOUNT, 0) AS AR_AMOUNT,ISNULL(SUM(COLLECT.COL_AMT), 0) AS PAYMENT,ISNULL(AR.AR_BALANCE, 0) AS AR_BALANCE
            FROM CUSTOMER C
            LEFT JOIN AR ON C.C_CODE = AR.AR_CODE AND AR.AR_BALANCE <> 0
            LEFT JOIN COLLECT ON AR.AR_INVNO = COLLECT.COL_INVNO AND AR.AR_CODE = COLLECT.COL_CODE
            WHERE C.C_CODE = '" & CustCode & "' 
            " & IIf(CbBadDebts.Checked, "AND (AR.RC_REMARK IS NULL OR AR.RC_REMARK <> 'B')", "") & "
            GROUP BY C.C_CODE,C.C_NAME,C.C_ADDRESS,C.C_TELNO,AR.AR_DATE,AR.AR_INVNO,AR.AR_DUEDATE,AR.AR_AMOUNT,AR.AR_BALANCE,AR.AR_TERMS", CommandType.Text)

            Dim dt2 As DataTable = con.ExecuteReader("SELECT COL_INVNO,CHECKNO,BANK,FORMAT(CHECKDATE,'MM/dd/yyyy') AS CHECKDATE,COL_AMT
            FROM COLLECT
            WHERE COL_TYPE = 'CHECK'
            AND COL_CODE = '" & CustCode & "'
            AND CAST(CHECKDATE AS DATE) >= CAST(GETDATE() AS DATE)

            UNION ALL

            SELECT '' AS COL_INVNO,'' AS CHECKNO,'' AS BANK,'' AS CHECKDATE,0 AS COL_AMT
            WHERE NOT EXISTS (
            SELECT 1
            FROM COLLECT
            WHERE COL_TYPE = 'CHECK'
            AND COL_CODE = '" & CustCode & "'
            AND CAST(CHECKDATE AS DATE) >= CAST(GETDATE() AS DATE))", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "SOA_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )
            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet2", dt2)
            )
            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        'Try
        '    ReportViewer1.PrintDialog()
        'Catch ex As Exception
        '    MessageBox.Show("Unable to print report." & vbCrLf &
        '                    ex.Message,
        '                    "Print Error",
        '                    MessageBoxButtons.OK,
        '                    MessageBoxIcon.Error)
        'End Try
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub SOA_Report_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub
End Class