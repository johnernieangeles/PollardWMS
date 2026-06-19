Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class Discount_Class
    Public Sub Load_Discount(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM DISCOUNT ORDER BY CLASSNAME", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM DISCOUNT WHERE CLASS LIKE '%" & search & "%' OR CLASSNAME LIKE '%" & search & "%' ORDER BY CLASSNAME", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function addUpdateDiscount(cls As String, className As String, discount As Double) As Boolean
        Dim isOkay As Boolean = False

        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("sp_insert_Update_Discount", conn)

                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.Add("@CLASS", OleDbType.VarWChar, 3).Value = cls
                cmd.Parameters.Add("@CLASSNAME", OleDbType.VarWChar, 20).Value = className
                cmd.Parameters.Add("@DISCOUNT", OleDbType.Double).Value = discount

                conn.Open()
                cmd.ExecuteNonQuery()

                isOkay = True

            End Using
        End Using

        Return isOkay
    End Function

    Public Function CheckIfExists(code As String) As Boolean

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM DISCOUNT WHERE CLASS = '" & code & "'", CommandType.Text)

        Return dt.Rows.Count > 0

    End Function
    Public Function getDiscountByClass(cls As String) As DataTable
        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("SELECT * FROM DISCOUNT WHERE CLASS = ?", conn)

                cmd.Parameters.AddWithValue("@p1", cls)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)
                Return dt

            End Using
        End Using
    End Function

    Public Function deleteDiscount(classcode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM DISCOUNT WHERE CLASS = '" & classcode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function

    Public Function UpdateDiscount(oldClass As String,
                               newClass As String,
                               className As String,
                               discount As Double) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "UPDATE DISCOUNT " &
                "SET CLASS = ?, CLASSNAME = ?, DISCOUNT = ? " &
                "WHERE CLASS = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", newClass)
                cmd.Parameters.AddWithValue("@p2", className)
                cmd.Parameters.AddWithValue("@p3", discount)
                cmd.Parameters.AddWithValue("@p4", oldClass)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    Public Function InsertDiscount(cls As String,
                               className As String,
                               discount As Double) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "INSERT INTO DISCOUNT (CLASS, CLASSNAME, DISCOUNT) " &
                "VALUES (?, ?, ?)"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@CLASS", cls)
                cmd.Parameters.AddWithValue("@CLASSNAME", className)
                cmd.Parameters.AddWithValue("@DISCOUNT", discount)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function
End Class
