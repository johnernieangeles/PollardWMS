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
End Class
