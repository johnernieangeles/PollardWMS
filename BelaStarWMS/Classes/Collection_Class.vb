Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class Collection_Class
    Public Sub Load_AR_by_Custcode(dgv As DataGridView, CustCode As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT top 3 AR_INVNO, AR_DATE, AR_CODE, AR_CNAME, AR_SRCODE, AR_TERMS, AR_DUEDATE, AR_AMOUNT, AR_BALANCE, AR_ROUTE FROM AR WHERE AR_BALANCE <> 0 AND AR_CODE = '" & CustCode & "'", CommandType.Text)
        dgv.DataSource = dt

    End Sub
End Class
