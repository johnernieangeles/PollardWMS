
Imports System.Data.OleDb
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Public Class User_Logs
    Public Sub InsertUser_Logs(UserLogsType As String, UserName As String, Password As String, UserLname As String, UserFname As String,
                                     UserMname As String, isActive As Boolean, PerformBy As Integer)
        Dim con As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)
        con.Open()

        Dim sql As String = "INSERT INTO User_Logs(UserLogsType,UserName,Password,UserLname,UserFname,UserMname,isActive,PerformBy)
                            VALUES (?,?,?,?,?,?,?,?)"

        Dim cmd As New OleDbCommand(sql, con)
        cmd.Parameters.AddWithValue("@UserLogsType", UserLogsType)
        cmd.Parameters.AddWithValue("@UserName", UserName)
        cmd.Parameters.AddWithValue("@Password", Password)
        cmd.Parameters.AddWithValue("@UserLname", UserLname)
        cmd.Parameters.AddWithValue("@UserFname", UserFname)
        cmd.Parameters.AddWithValue("@UserMname", UserMname)
        cmd.Parameters.AddWithValue("@isActive", isActive)
        cmd.Parameters.AddWithValue("@PerformBy", PerformBy)

        cmd.ExecuteNonQuery()
    End Sub

    Public Sub InsertUserAccess_Logs(UserID As Integer, ModuleID As Integer, UpdatedBy As Integer, UpdateType As String)
        Dim con As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)
        con.Open()

        Dim sql As String = "INSERT INTO UserAccess_Logs(UsersId,UsersModuleId,UpdateBy,UpdateType)
                            VALUES (?,?,?,?)"

        Dim cmd As New OleDbCommand(sql, con)
        cmd.Parameters.AddWithValue("@UsersId", UserID)
        cmd.Parameters.AddWithValue("@UsersModuleId", ModuleID)
        cmd.Parameters.AddWithValue("@UpdateBy", UpdatedBy)
        cmd.Parameters.AddWithValue("@UpdateType", UpdateType)

        cmd.ExecuteNonQuery()
    End Sub

End Class
