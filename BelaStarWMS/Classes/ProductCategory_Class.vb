Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class ProductCategory_Class
    Public Sub Load_ProductCategory(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM CATEGORY ORDER BY K_CODE", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM CATEGORY WHERE K_DES LIKE '%" & search & "%' OR K_CODE LIKE '%" & search & "%' ORDER BY K_CODE", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function get_last_category_code() As Integer
        Dim lastCode As Integer = 0
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP 1 MAX(CAST(K_CODE AS INT)) AS K_CODE FROM CATEGORY ORDER BY K_CODE DESC", CommandType.Text)
        If dt.Rows.Count > 0 Then
            lastCode = Convert.ToInt32(dt.Rows(0)("K_CODE"))
        End If
        Return lastCode
    End Function

    Public Function addNewCategory(catCode As String, catDes As String) As Boolean
        Dim isOkay As Boolean = False

        Try
            Using conn As New OleDb.OleDbConnection(My.Settings.ConnString)
                Using cmd As New OleDb.OleDbCommand("sp_insert_Update_Category", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.Add("@K_CODE", OleDbType.VarWChar, 6).Value = catCode
                    cmd.Parameters.Add("@K_DES", OleDbType.VarWChar, 25).Value = catDes

                    conn.Open()
                    cmd.ExecuteNonQuery()

                    isOkay = True

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            isOkay = False
        End Try

        Return isOkay
    End Function

    Public Function deleteProductCat(kcode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM CATEGORY WHERE K_CODE = '" & kcode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function
    Public Function getCategoryByCode(code As String) As DataTable
        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("SELECT * FROM CATEGORY WHERE K_CODE = ?", conn)

                cmd.Parameters.AddWithValue("@p1", code)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)
                Return dt

            End Using
        End Using
    End Function

    Public Function CheckIfExists(code As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String = "SELECT * FROM CATEGORY WHERE K_CODE = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", code)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)

                Return dt.Rows.Count > 0

            End Using

        End Using

    End Function
    Public Function InsertCategory(catCode As String,
                               catDes As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "INSERT INTO CATEGORY (K_CODE, K_DES) " &
                "VALUES (?, ?)"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", catCode)
                cmd.Parameters.AddWithValue("@p2", catDes)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    Public Function UpdateCategory(oldCode As String,
                               newCode As String,
                               catDes As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "UPDATE CATEGORY " &
                "SET K_CODE = ?, K_DES = ? " &
                "WHERE K_CODE = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", newCode)
                cmd.Parameters.AddWithValue("@p2", catDes)
                cmd.Parameters.AddWithValue("@p3", oldCode)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function
End Class
