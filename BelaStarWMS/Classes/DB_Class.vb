Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Diagnostics
Imports System.Data.SqlClient
Public Class DB_Class

    Private ReadOnly _connectionString As String = "Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.ConnString.ToString


    Private Function CreateConnection() As OleDbConnection
        Return New OleDbConnection(_connectionString)
    End Function

    Private Function CreateCommand(conn As OleDbConnection,
                                   commandText As String,
                                   commandType As CommandType,
                                   Optional parameters As List(Of OleDbParameter) = Nothing) As OleDbCommand

        Dim cmd As New OleDbCommand(commandText, conn)
        cmd.CommandType = commandType

        If parameters IsNot Nothing Then
            cmd.Parameters.AddRange(parameters.ToArray())
        End If

        Return cmd
    End Function

    '===============================
    ' EXECUTE READER (SELECT)
    '===============================
    Public Function ExecuteReader(commandText As String,
                                  commandType As CommandType,
                                  Optional parameters As List(Of OleDbParameter) = Nothing) As DataTable

        Dim dt As New DataTable()

        Using conn = CreateConnection()
            Using cmd = CreateCommand(conn, commandText, commandType, parameters)
                conn.Open()

                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using

        Return dt
    End Function

    '===============================
    ' EXECUTE NON QUERY (INSERT/UPDATE/DELETE)
    '===============================
    Public Function ExecuteNonQuery(commandText As String,
                                    commandType As CommandType,
                                    Optional parameters As List(Of OleDbParameter) = Nothing) As Integer

        Using conn = CreateConnection()
            Using cmd = CreateCommand(conn, commandText, commandType, parameters)
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using

    End Function

End Class
