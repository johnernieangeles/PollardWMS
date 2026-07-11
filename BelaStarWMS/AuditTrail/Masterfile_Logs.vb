Imports System.Data.OleDb
Public Class Masterfile_Logs

    Public Shared Sub AddLog(ModuleName As String,
                             ActionName As String,
                             Description As String)

        Try

            Using conn As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)

                Dim sql As String =
                    "INSERT INTO Masterfile_Logs " &
                    "(UserID, UserName, Module, Action, Description, LogDate) " &
                    "VALUES (?, ?, ?, ?, ?, ?)"

                Using cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@UserID", gUsersId)
                    cmd.Parameters.AddWithValue("@UserName", gUserName)
                    cmd.Parameters.AddWithValue("@Module", ModuleName)
                    cmd.Parameters.AddWithValue("@Action", ActionName)
                    cmd.Parameters.AddWithValue("@Description", Description)
                    cmd.Parameters.AddWithValue("@LogDate", DateTime.Now)

                    conn.Open()
                    cmd.ExecuteNonQuery()

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Log Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try

    End Sub
End Class
