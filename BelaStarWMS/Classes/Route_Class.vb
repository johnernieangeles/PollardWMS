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
End Class
