Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Public Class Collection_Class
    Public Sub Load_AR_by_Custcode(dgv As DataGridView, CustCode As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT AR_INVNO, AR_DATE, AR_CODE, AR_CNAME, AR_SRCODE, AR_TERMS, AR_DUEDATE, AR_AMOUNT, AR_BALANCE, AR_ROUTE FROM AR WHERE AR_BALANCE <> 0 AND AR_CODE = '" & CustCode & "'", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Sub Insert_Collection(Invdate As Date, Coldate As Date, Days As Integer, Smancode As String, InvNo As Double, CustCode As String, CustName As String,
                                 ORnum As Double, ColAmount As Double, ColType As String, CheckNo As String, Checkdate As Date, Bank As String)
        Dim con As New DB_Class
        Dim sql As String = "INSERT INTO COLLECT " &
"(INV_DATE, COL_DATE, DAYS, SMANCODE, COL_INVNO, COL_CODE, COL_NAME, COL_ORNO, COL_AMT, COL_TYPE, CHECKNO, CHECKDATE, BANK) " &
"VALUES " &
"(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@INV_DATE", Invdate),
            New OleDbParameter("@COL_DATE", Coldate),
            New OleDbParameter("@DAYS", Days),
            New OleDbParameter("@SMANCODE", Smancode),
            New OleDbParameter("@COL_INVNO", InvNo),
            New OleDbParameter("@COL_CODE", CustCode),
            New OleDbParameter("@COL_NAME", CustName),
            New OleDbParameter("@COL_ORNO", ORnum),
            New OleDbParameter("@COL_AMT", ColAmount),
            New OleDbParameter("@COL_TYPE", ColType),
            New OleDbParameter("@CHECKNO", CheckNo),
            New OleDbParameter("@CHECKDATE", Checkdate),
            New OleDbParameter("@BANK", Bank)
        }
        con.ExecuteNonQuery(sql, CommandType.Text, params)
    End Sub

    Public Sub Update_AR_Balance(Invno As Double, Balance As Double)
        Dim con As New DB_Class
        Dim sql As String = "UPDATE AR SET AR_BALANCE = ? WHERE AR_INVNO = ?"
        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@ARBALANCE", Balance),
            New OleDbParameter("@INVNO", Invno)
        }
        con.ExecuteNonQuery(sql, CommandType.Text, params)
    End Sub


    Public Sub Insert_Returned_Check(AR_INVNO As Double, AR_DATE As Date, AR_CODE As String, AR_CNAME As String, AR_SRCODE As String, AR_TERMS As Integer, AR_DUEDATE As Date,
                                     AR_AMOUNT As Double, AR_BALANCE As Double, RC_REMARK As String, AR_ROUTE As String)
        Dim con As New DB_Class
        Dim sql As String = "INSERT INTO AR " &
"(AR_INVNO, AR_DATE, AR_CODE, AR_CNAME, AR_SRCODE, AR_TERMS, AR_DUEDATE, AR_AMOUNT, AR_BALANCE, RC_REMARK, AR_ROUTE) " &
"VALUES " &
"(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@AR_INVNO", AR_INVNO),
            New OleDbParameter("@AR_DATE", AR_DATE),
            New OleDbParameter("@AR_CODE", AR_CODE),
            New OleDbParameter("@AR_CNAME", AR_CNAME),
            New OleDbParameter("@AR_SRCODE", AR_SRCODE),
            New OleDbParameter("@AR_TERMS", AR_TERMS),
            New OleDbParameter("@AR_DUEDATE", AR_DUEDATE),
            New OleDbParameter("@AR_AMOUNT", AR_AMOUNT),
            New OleDbParameter("@AR_BALANCE", AR_BALANCE),
            New OleDbParameter("@RC_REMARK", RC_REMARK),
            New OleDbParameter("@AR_ROUTE", AR_ROUTE)
        }
        con.ExecuteNonQuery(sql, CommandType.Text, params)
    End Sub
End Class
