Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Public Class Collection_Class
    Public Sub Load_AR_by_Custcode(dgv As DataGridView, CustCode As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT AR_INVNO, AR_DATE, AR_CODE, AR_CNAME, AR_SRCODE, AR_TERMS, ISNULL(CAST(AR_DUEDATE AS DATE), CAST( DATEADD(DAY, AR_TERMS, AR_DATE) AS DATE)) AS AR_DUEDATE, AR_AMOUNT, AR_BALANCE, AR_ROUTE FROM AR WHERE AR_BALANCE <> 0 AND AR_CODE = '" & CustCode & "'", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Sub Insert_Collection(Invdate As Date, Coldate As Date, Days As Integer, Smancode As String, InvNo As Double, CustCode As String, CustName As String,
                                 ORnum As Double, ColAmount As Double, ColType As String, CheckNo As String, Checkdate As Date, Bank As String)

        Try
            Dim objColectionLogs As New Collection_Logs
            objColectionLogs.InsertCollection_Logs(Invdate.Date, Coldate.Date, Smancode, InvNo, CustCode, ORnum, ColAmount, ColType, CheckNo, Checkdate.Date, Bank, gUsersId)
        Catch ex As Exception
            'Do Nothing muna
        End Try

        Dim con As New DB_Class
        Dim sql As String = "INSERT INTO COLLECT " &
"(INV_DATE, COL_DATE, DAYS, SMANCODE, COL_INVNO, COL_CODE, COL_NAME, COL_ORNO, COL_AMT, COL_TYPE, CHECKNO, CHECKDATE, BANK) " &
"VALUES " &
"(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@INV_DATE", Invdate.Date),
            New OleDbParameter("@COL_DATE", Coldate.Date),
            New OleDbParameter("@DAYS", Days),
            New OleDbParameter("@SMANCODE", Smancode),
            New OleDbParameter("@COL_INVNO", InvNo),
            New OleDbParameter("@COL_CODE", CustCode),
            New OleDbParameter("@COL_NAME", CustName),
            New OleDbParameter("@COL_ORNO", ORnum),
            New OleDbParameter("@COL_AMT", ColAmount),
            New OleDbParameter("@COL_TYPE", ColType),
            New OleDbParameter("@CHECKNO", CheckNo),
            New OleDbParameter("@CHECKDATE", Checkdate.Date),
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
            New OleDbParameter("@AR_DATE", AR_DATE.Date),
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

    Public Sub Load_Collection_Adjustment(dgv As DataGridView, invdate As Date, invNo As String, custcode As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT 
        COL_INVNO AS 'Invoice No',
        COL_ORNO AS 'OR No',
        FORMAT(INV_DATE,'MM/dd/yyyy') AS 'Invoice Date',
        FORMAT(COL_DATE,'MM/dd/yyyy') AS 'Collection Date',
        COL_CODE AS 'Customer Code',
        COL_NAME AS 'Customer Name',
        COL_AMT as 'Amount',
        COL_TYPE as 'Collect Type',
        ISNULL(CHECKNO,'') AS 'Check No',
        ISNULL(BANK, '') AS 'Bank',
        FORMAT(CAST(CHECKDATE AS DATE),'MM/dd/yyyy') AS 'Check Date',
        SMANCODE AS 'Salesman Code',
        ISNULL(AGENT.ASALESMAN,'') AS 'Salesman Name'
        FROM COLLECT
        LEFT JOIN AGENT ON COLLECT.SMANCODE = AGENT.ACODE
        WHERE CAST(INV_DATE AS DATE) = CAST('" & invdate.ToString("MM/dd/yyyy") & "' AS DATE) AND COL_INVNO = " & invNo & " AND COL_CODE = '" & custcode & "'", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function Remove_Collection(InvDate As Date, ColDate As Date, InvNo As String, CustCode As String, ColORno As String, colAmount As Double, ColType As String)
        Dim isSuccess As Boolean
        Try
            Dim con As New DB_Class
            Dim sql As String = "DELETE FROM COLLECT WHERE CAST(INV_DATE AS DATE) = '" & InvDate.ToString("MM/dd/yyyy") & "' 
            AND CAST(COL_DATE AS DATE) = '" & ColDate.ToString("MM/dd/yyyy") & "' 
            AND COL_INVNO =" & InvNo & " AND COL_CODE = '" & CustCode & "' 
            AND COL_ORNO =" & ColORno & " AND COL_AMT = " & colAmount & "
            AND COL_TYPE = '" & ColType & "'; 

            UPDATE AR SET AR_BALANCE = AR_BALANCE + " & colAmount & " WHERE AR_INVNO = " & InvNo & " 
            AND CAST(AR_DATE AS DATE) = '" & InvDate.ToString("MM/dd/yyyy") & "' 
            AND AR_CODE = '" & CustCode & "';"
            con.ExecuteNonQuery(sql, CommandType.Text)
            isSuccess = True
        Catch ex As Exception
            isSuccess = False
        End Try
        Return isSuccess
    End Function
End Class
