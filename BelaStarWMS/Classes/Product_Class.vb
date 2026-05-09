Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports Windows.Win32.System
Public Class Product_Class

    Public Sub Load_Product(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT ORDER BY PRO_DES", CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Sub loadBySearch(dgv As DataGridView, search As String)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT WHERE PROD_CODE LIKE '%" & search & "%' OR PRO_DES LIKE '%" & search & "%' ORDER BY PRO_DES", CommandType.Text)
        dgv.DataSource = dt
    End Sub

    Public Function loadBycode(search As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT WHERE PROD_CODE = '" & search & "' ", CommandType.Text)
        Return dt
    End Function

    Public Sub update_product_inv(productCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PRODUCT SET Stock_Case = Stock_Case - " & qtyCase & ", Stock_Pack = Stock_Pack - " & qtyPack & " WHERE PROD_CODE = '" & productCode & "'", CommandType.Text)
    End Sub
    Public Sub update_product_inv_add(productCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PRODUCT SET Stock_Case = Stock_Case + " & qtyCase & ", Stock_Pack = Stock_Pack + " & qtyPack & " WHERE PROD_CODE = '" & productCode & "'", CommandType.Text)
    End Sub

End Class
