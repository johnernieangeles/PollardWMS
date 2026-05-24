
Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class CollectionAdjutment_Logs
    Public Sub InsertCollection_Logs(INV_DATE As Date, COL_DATE As Date, SMANCODE As String, INV_NO As String, CUST_CODE As String,
                                     COL_ORNO As String, COL_AMT As Double, COL_TYPE As String, CHECKNO As String, CHECKDATE As Date, BANK As String, UserID As Integer)
        Dim con As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)
        con.Open()

        Dim sql As String = "INSERT INTO COL_ADJUST_LOGS (INV_DATE,COL_DATE,SMANCODE,INV_NO,CUST_CODE,COL_ORNO,COL_AMT,COL_TYPE,CHECKNO,CHECKDATE,BANK,USERID,DELETESTAMP)
                            VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)"

        Dim cmd As New OleDbCommand(sql, con)
        cmd.Parameters.AddWithValue("@INV_DATE", INV_DATE)
        cmd.Parameters.AddWithValue("@COL_DATE", COL_DATE)
        cmd.Parameters.AddWithValue("@SMANCODE", SMANCODE)
        cmd.Parameters.AddWithValue("@INV_NO", INV_NO)
        cmd.Parameters.AddWithValue("@CUST_CODE", CUST_CODE)
        cmd.Parameters.AddWithValue("@COL_ORNO", COL_ORNO)
        cmd.Parameters.AddWithValue("@COL_AMT", COL_AMT)
        cmd.Parameters.AddWithValue("@COL_TYPE", COL_TYPE)
        cmd.Parameters.AddWithValue("@CHECKNO", CHECKNO)
        cmd.Parameters.AddWithValue("@CHECKDATE", CHECKDATE)
        cmd.Parameters.AddWithValue("@BANK", BANK)
        cmd.Parameters.AddWithValue("@USERID", UserID)
        cmd.Parameters.AddWithValue("@DELETESTAMP", DateTime.Now)

        cmd.ExecuteNonQuery()
    End Sub

End Class
