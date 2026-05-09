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
End Class
