Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class Route_Class
    Public Sub Load_Route(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM ROUTE ORDER BY ROUTE_NAME", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM ROUTE WHERE ROUTE_NAME LIKE '%" & search & "%' OR ROUTE_CODE LIKE '%" & search & "%' ORDER BY ROUTE_NAME", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function addUpdateRoute(code As String, name As String) As Boolean
        Dim isOkay As Boolean = False

        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("sp_insert_Update_Route", conn)

                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.Add("@ROUTE_CODE", OleDbType.VarWChar, 3).Value = code
                cmd.Parameters.Add("@ROUTE_NAME", OleDbType.VarWChar, 20).Value = name

                conn.Open()
                cmd.ExecuteNonQuery()

                isOkay = True

            End Using
        End Using

        Return isOkay
    End Function

    Public Function CheckIfExists(code As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String = "SELECT * FROM ROUTE WHERE ROUTE_CODE = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", code)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)

                Return dt.Rows.Count > 0

            End Using

        End Using

    End Function

    Public Function deleteRoute(routecode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM ROUTE WHERE ROUTE_CODE = '" & routecode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function

    Public Function getRouteByCode(code As String) As DataTable
        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("SELECT * FROM ROUTE WHERE ROUTE_CODE = ?", conn)

                cmd.Parameters.AddWithValue("@p1", code)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)
                Return dt

            End Using
        End Using
    End Function

    Public Function InsertRoute(routeCode As String,
                            routeName As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "INSERT INTO ROUTE (ROUTE_CODE, ROUTE_NAME) " &
                "VALUES (?, ?)"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", routeCode)
                cmd.Parameters.AddWithValue("@p2", routeName)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    Public Function UpdateRoute(oldCode As String,
                            newCode As String,
                            routeName As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "UPDATE ROUTE " &
                "SET ROUTE_CODE = ?, ROUTE_NAME = ? " &
                "WHERE ROUTE_CODE = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", newCode)
                cmd.Parameters.AddWithValue("@p2", routeName)
                cmd.Parameters.AddWithValue("@p3", oldCode)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function
End Class
