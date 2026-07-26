Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text

Public Class User_Class
    Dim _isactive As Boolean
    Dim DB As New DB_Class
    Public Function User_Login(Username As String, Password As String) As Boolean
        Dim success As Boolean = False

        If Checkusername(Username) Then
            If _isactive Then
                If Login_Password(Username, Password) Then
                    success = True
                Else
                    MessageBox.Show("Failed, password does not match!",
                    "Invalid Password ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("The User: " & Username & " you entered is already inactive.",
               "Inactive User",
               MessageBoxButtons.OK,
               MessageBoxIcon.Warning)
            End If
        Else
            MessageBox.Show("The username you entered does not exist. Please check and try again.",
            "Login Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning)
        End If

        Return success
    End Function

    Private Function Checkusername(Username As String) As Boolean
        Dim exist As Boolean = False
        Try
            Dim sql As String = "SELECT isActive FROM Users WHERE UserName = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@Username", Username)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                exist = True
                For Each row In dt.Rows
                    _isactive = row("isActive")
                Next
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try

        Return exist
    End Function

    Private Function Login_Password(Username As String, Password As String) As Boolean
        Dim success As Boolean = False
        Try
            Dim sql As String = "SELECT * FROM Users WHERE UserName = ? AND Password = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@Username", Username),
                New OleDbParameter("@Password", Password)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                success = True
                For Each row In dt.Rows
                    gUsersId = row("UserID")
                    gUserName = Username
                    gUsersFName = row("UserFname")
                    gUsersLName = row("UserLname")
                    gUsersMName = row("UserMname")
                Next
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try

        Return success
    End Function

    Public Function HashMD5(text As String) As String
        Dim md5 As MD5 = MD5.Create()

        Dim bytes As Byte() = Encoding.UTF8.GetBytes(text)
        Dim hash As Byte() = md5.ComputeHash(bytes)

        Return BitConverter.ToString(hash).Replace("-", "").ToLower()
    End Function

    Public Function SaveUser(UserName As String, Password As String, UserLName As String, UserFName As String, UserMName As String, CreatedBy As Integer, isActive As Boolean, isNew As Boolean, UserID As Integer) As Boolean

        Try

            If isNew Then

                Dim sql As String = "INSERT INTO Users " &
                                "(UserName, Password, UserLname, UserFname, UserMname, CreatedBy, isActive, UpdatedBy) " &
                                "VALUES (?, ?, ?, ?, ?, ?, ?,?)"

                Dim params As New List(Of OleDbParameter) From {
                    New OleDbParameter("@UserName", UserName),
                    New OleDbParameter("@Password", HashMD5(Password)),
                    New OleDbParameter("@UserLname", UserLName),
                    New OleDbParameter("@UserFname", UserFName),
                    New OleDbParameter("@UserMname", UserMName),
                    New OleDbParameter("@CreatedBy", CreatedBy),
                    New OleDbParameter("@isActive", isActive),
                    New OleDbParameter("@UpdatedBy", CreatedBy)
                }

                DB.ExecuteNonQuery(sql, CommandType.Text, params)

            Else
                Dim sql As String

                If Password = "" Then
                    sql = "UPDATE USERS SET UserName = '" & UserName & "',
                UserFname = '" & UserFName & "',
                UserMname = '" & UserMName & "',
                UserLname ='" & UserLName & "',
                isActive = " & IIf(isActive, 1, 0) & ",
                UpdatedBy = " & CreatedBy & ",
                UpdatedStamp = '" & DateTime.Now & "'
                WHERE UserID = " & UserID & ""

                Else
                    sql = "UPDATE USERS SET UserName = '" & UserName & "',
                UserFname = '" & UserFName & "',
                UserMname = '" & UserMName & "',
                UserLname ='" & UserLName & "',
                Password = '" & HashMD5(Password) & "',
                isActive = " & IIf(isActive, 1, 0) & ",
                UpdatedBy = " & CreatedBy & ",
                UpdatedStamp = '" & DateTime.Now & "'
                WHERE UserID = " & UserID & ""
                End If


                DB.ExecuteNonQuery(sql, CommandType.Text)
            End If


            Return True

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try

    End Function

    Public Sub Load_Users(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT USERS.UserId as 'User ID',
        USERS.UserName,
        CONCAT(USERS.UserFname, ' ', USERS.UserMname, ' ', USERS.UserLname) as 'User Full Name',
        USERS.isActive,
        CONCAT(U1.UserFname, ' ', U1.UserMname, ' ', U1.UserLname) as 'Creted By',
        USERS.CreatedStamp,
        CONCAT(U2.UserFname, ' ', U2.UserMname, ' ', U2.UserLname) as 'Updated By',
        USERS.UpdatedStamp
        FROM USERS
        INNER JOIN USERS U1 ON USERS.CreatedBy = U1.UserID
        INNER JOIN USERS U2 ON USERS.UpdatedBy = U2.UserID
        ORDER BY USERS.UserName", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT USERS.UserId as 'User ID',
        USERS.UserName,
        CONCAT(USERS.UserFname, ' ', USERS.UserMname, ' ', USERS.UserLname) as 'User Full Name',
        USERS.isActive,
        CONCAT(U1.UserFname, ' ', U1.UserMname, ' ', U1.UserLname) as 'Creted By',
        USERS.CreatedStamp,
        CONCAT(U2.UserFname, ' ', U2.UserMname, ' ', U2.UserLname) as 'Updated By',
        USERS.UpdatedStamp
        FROM USERS
        INNER JOIN USERS U1 ON USERS.CreatedBy = U1.UserID
        INNER JOIN USERS U2 ON USERS.UpdatedBy = U2.UserID
        WHERE USERS.UserId LIKE '%" & search & "%' OR USERS.UserName LIKE '%" & search & "%'
        OR CONCAT(USERS.UserFname, ' ', USERS.UserMname, ' ', USERS.UserLname) LIKE '%" & search & "%'
        ORDER BY USERS.UserName", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Function Load_Selected_User(UserID As Integer)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT UserID,UserName,UserFname,UserMname, UserLname, isActive FROM USERS
        WHERE UserID = " & UserID & " ", CommandType.Text)
        Return dt

    End Function

    Public Function CheckUsername_Availablity(Username As String) As Boolean
        Dim exist As Boolean = False
        Try
            Dim sql As String = "SELECT isActive FROM Users WHERE UserName = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@Username", Username)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                exist = True

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try

        Return exist
    End Function

    Public Function CheckUserAccess(UserID As Integer, ModuleAccess As String) As Boolean
        Dim exist As Boolean = False
        Try
            Dim sql As String = "SELECT USERMODULE_ACCESS.UsersModuleAccessId FROM USERMODULE_ACCESS
            INNER JOIN USERMODULE ON USERMODULE_ACCESS.UsersModuleId = USERMODULE.UsersModuleId
            WHERE USERMODULE_ACCESS.UsersId = " & UserID & " AND USERMODULE.UsersModuleName='" & ModuleAccess & "'"
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text)

            If dt.Rows.Count > 0 Then
                exist = True

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try

        Return exist
    End Function

    Public Function ChangePassword(UserID As Integer, NewPassword As String) As Boolean

        Try
            Dim sql As String = "UPDATE Users SET [Password] = ? WHERE UserID = ?"

            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@Password", HashMD5(NewPassword)),
                New OleDbParameter("@UserID", UserID)
            }

            DB.ExecuteNonQuery(sql, CommandType.Text, params)

            Return True

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try

    End Function
End Class
