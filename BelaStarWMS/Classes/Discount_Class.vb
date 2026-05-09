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
End Class
