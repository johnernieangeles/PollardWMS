Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class Product_Class

    Public Sub Load_Product(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT  ORDER BY PRO_DES", CommandType.Text)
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

    Public Function addProduct(
    code As String,
    des As String,
    cat As String,
    clas As String,
    kind As String,
    priceCase As Decimal,
    qtyCase As Decimal,
    pricePack As Decimal,
    costCase As Decimal,
    stockCase As Decimal,
    stockPack As Decimal,
    disc As Decimal,
    minStock As Decimal
) As Boolean

        Dim sql As String =
        "INSERT INTO PRODUCT " &
        "(PROD_CODE, PRO_DES, PROD_CAT, PROD_CLAS, PROD_KIND, PRICE_CASE, QTY_CASE, PRICE_PACK, COST_CASE, STOCK_CASE, STOCK_PACK, DISC, MIN_STOCKS) " &
        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

        Using conn As New OleDb.OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDb.OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", code)
                cmd.Parameters.AddWithValue("@p2", des)
                cmd.Parameters.AddWithValue("@p3", cat)
                cmd.Parameters.AddWithValue("@p4", clas)
                cmd.Parameters.AddWithValue("@p5", kind)
                cmd.Parameters.AddWithValue("@p6", priceCase)
                cmd.Parameters.AddWithValue("@p7", qtyCase)
                cmd.Parameters.AddWithValue("@p8", pricePack)
                cmd.Parameters.AddWithValue("@p9", costCase)
                cmd.Parameters.AddWithValue("@p10", stockCase)
                cmd.Parameters.AddWithValue("@p11", stockPack)
                cmd.Parameters.AddWithValue("@p12", disc)
                cmd.Parameters.AddWithValue("@p13", minStock)

                conn.Open()
                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function
    Public Function updateProduct(
    code As String,
    des As String,
    cat As String,
    clas As String,
    kind As String,
    priceCase As Decimal,
    qtyCase As Decimal,
    pricePack As Decimal,
    costCase As Decimal,
    stockCase As Decimal,
    stockPack As Decimal,
    disc As Decimal,
    minStock As Decimal,
    prodcode As String
) As Boolean

        Dim sql As String =
        "UPDATE PRODUCT SET " &
        "PROD_CODE=?, PRO_DES=?, PROD_CAT=?, PROD_CLAS=?, PROD_KIND=?," &
        "PRICE_CASE=?, QTY_CASE=?, PRICE_PACK=?, COST_CASE=?," &
        "STOCK_CASE=?, STOCK_PACK=?, DISC=?, MIN_STOCKS=? " &
        "WHERE PROD_CODE=?"

        Using conn As New OleDb.OleDbConnection(My.Settings.ConnString)
            Using cmd As New OleDb.OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@p1", code)
                cmd.Parameters.AddWithValue("@p2", des)
                cmd.Parameters.AddWithValue("@p3", cat)
                cmd.Parameters.AddWithValue("@p4", clas)
                cmd.Parameters.AddWithValue("@p5", kind)
                cmd.Parameters.AddWithValue("@p6", priceCase)
                cmd.Parameters.AddWithValue("@p7", qtyCase)
                cmd.Parameters.AddWithValue("@p8", pricePack)
                cmd.Parameters.AddWithValue("@p9", costCase)
                cmd.Parameters.AddWithValue("@p10", stockCase)
                cmd.Parameters.AddWithValue("@p11", stockPack)
                cmd.Parameters.AddWithValue("@p12", disc)
                cmd.Parameters.AddWithValue("@p13", minStock)
                cmd.Parameters.AddWithValue("@p14", prodcode)

                conn.Open()
                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function

    Public Function deleteProduct(prodCode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM PRODUCT WHERE PROD_CODE = '" & prodCode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function
    Public Sub update_product_inv(productCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PRODUCT SET Stock_Case = Stock_Case - " & qtyCase & ", Stock_Pack = Stock_Pack - " & qtyPack & " WHERE PROD_CODE = '" & productCode & "'", CommandType.Text)
    End Sub



    Public Sub update_product_inv_add(productCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PRODUCT SET Stock_Case = Stock_Case + " & qtyCase & ", Stock_Pack = Stock_Pack + " & qtyPack & " WHERE PROD_CODE = '" & productCode & "'", CommandType.Text)
    End Sub




    Public Sub update_product_inv_new(productCode As String, qtyCase As Decimal, qtyPack As Decimal)
        Dim con As New DB_Class
        con.ExecuteNonQuery("UPDATE PRODUCT SET Stock_Case = " & qtyCase & ", Stock_Pack =  " & qtyPack & " WHERE PROD_CODE = '" & productCode & "'", CommandType.Text)
    End Sub

    Public Function CheckIfExists(code As String) As Boolean

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM PRODUCT WHERE PROD_CODE = '" & code & "'", CommandType.Text)

        Return dt.Rows.Count > 0

    End Function

    Public Sub load_productcategory(cbo As ComboBox)

        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader(
        "SELECT K_CODE, K_DES, (K_CODE + ' - ' + K_DES) AS DISPLAY FROM CATEGORY order by K_DES",
        CommandType.Text)

        With cbo
            .DataSource = dt
            .DisplayMember = "DISPLAY"
            .ValueMember = "K_CODE"
            .SelectedIndex = -1
        End With

    End Sub

End Class
