Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class Salesman_Class
    Public Sub Load_Salesman(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM AGENT ORDER BY ACODE", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM AGENT WHERE ASALESMAN LIKE '%" & search & "%' OR ACODE LIKE '%" & search & "%' ORDER BY ACODE", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function getSalesmanByCode(code As String) As DataTable
        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("SELECT * FROM AGENT WHERE ACODE = ?", conn)

                cmd.Parameters.AddWithValue("@p1", code)

                Dim dt As New DataTable
                Dim da As New OleDbDataAdapter(cmd)

                da.Fill(dt)
                Return dt

            End Using
        End Using
    End Function
    Public Function addNewSalesman(code As String, name As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
            "INSERT INTO AGENT (ACODE, ASALESMAN) " &
            "VALUES (?, ?)"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@ACODE", code)
                cmd.Parameters.AddWithValue("@ASALESMAN", name)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function

    Public Function UpdateSalesman(oldCode As String,
                               newCode As String,
                               salesmanName As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
            "UPDATE AGENT " &
            "SET ACODE = ?, " &
            "    ASALESMAN = ? " &
            "WHERE ACODE = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@ACODE", newCode)
                cmd.Parameters.AddWithValue("@ASALESMAN", salesmanName)
                cmd.Parameters.AddWithValue("@OLDCODE", oldCode)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function
    Public Function GenerateSalesmanCode() As String

        Dim newCode As String = "SM1"

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim query As String = "SELECT TOP 1 ACODE FROM AGENT ORDER BY CAST(SUBSTRING(ACODE,3,LEN(ACODE)) AS INT) DESC"

            Using cmd As New OleDbCommand(query, conn)

                conn.Open()

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then

                    Dim lastCode As String = result.ToString()

                    Dim numberPart As Integer = CInt(lastCode.Replace("SM", ""))

                    numberPart += 1

                    newCode = "SM" & numberPart.ToString()

                End If

            End Using

        End Using

        Return newCode

    End Function

    Public Function deleteSalesMan(acode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM AGENT WHERE ACODE = '" & acode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function

    Public Function SalesmanExists(code As String) As Boolean
        Using conn As New OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDbCommand("SELECT COUNT(*) FROM AGENT WHERE ACODE = ?", conn)

                cmd.Parameters.AddWithValue("@ACODE", code)

                conn.Open()

                Return CInt(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function
End Class
