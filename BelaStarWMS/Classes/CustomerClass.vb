Imports System.Data.OleDb
Imports System.Data.SqlClient
Public Class CustomerClass



    Public Sub Load_Customers(dgv As DataGridView)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer", CommandType.Text)
        dgv.DataSource = dt

    End Sub
    Public Sub loadCustomerCode(cboCustomer As ComboBox)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer", CommandType.Text)
        With cboCustomer
            .DataSource = Nothing
            .DisplayMember = "C_Code"
            .ValueMember = "C_Name"
            .DataSource = dt
            .SelectedIndex = -1
        End With
    End Sub
    Public Sub loadCustomerName(cboCustomer As ComboBox)

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer", CommandType.Text)
        With cboCustomer
            .DataSource = Nothing
            .DisplayMember = "C_Name"
            .ValueMember = "C_Code"
            .DataSource = dt
            .SelectedIndex = -1
        End With
    End Sub
    Public Sub loadBySearch(dgv As DataGridView, search As String, Optional salesmanCode As String = "")

        Dim con As New DB_Class

        Dim sql As String = "SELECT * FROM Customer WHERE C_Name LIKE '%" & search & "%'"

        If salesmanCode <> "" Then
            sql &= " AND C_SRCODE = '" & salesmanCode & "'"
        End If

        Dim dt As DataTable = con.ExecuteReader(sql, CommandType.Text)
        dgv.DataSource = dt

    End Sub

    Public Function loadByCode(search As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer WHERE C_Code = '" & search & "'", CommandType.Text)

        Return dt
    End Function
    Public Function loadByName(search As String) As DataTable
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT * FROM Customer WHERE C_Name = '" & search & "'", CommandType.Text)

        Return dt
    End Function

    Public Sub load_area(cboArea As ComboBox)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT Area_Code,Area_Name FROM AREA order by Area_Name", CommandType.Text)

        With cboArea
            .DataSource = dt
            .DisplayMember = "Area_Name"
            .ValueMember = "Area_Code"
            .SelectedIndex = -1
        End With

    End Sub
    Public Sub load_route(cboRoute As ComboBox)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT Route_Code,Route_Name FROM ROUTE order by Route_Name", CommandType.Text)
        With cboRoute
            .DataSource = dt
            .DisplayMember = "Route_Name"
            .ValueMember = "Route_Code"
            .SelectedIndex = -1
        End With
    End Sub
    Public Sub load_Agent(cboAgent As ComboBox)
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT ACODE,ASALESMAN  FROM AGENT order by ASALESMAN", CommandType.Text)
        With cboAgent
            .DataSource = dt
            .DisplayMember = "ACODE"
            .ValueMember = "ACODE"
            .SelectedIndex = -1
        End With
    End Sub

    Public Function get_last_customer_code() As Integer
        Dim lastCode As Integer = 0
        Dim con As New DB_Class
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP 1 MAX(CAST(c_code AS INT)) AS C_Code FROM CUSTOMER ORDER BY C_Code DESC", CommandType.Text)
        If dt.Rows.Count > 0 Then
            lastCode = Convert.ToInt32(dt.Rows(0)("C_Code"))
        End If
        Return lastCode
    End Function

    Public Function deleteCustomer(cusCode As String) As Boolean

        Dim isDeleted As Boolean = False
        Dim con As New DB_Class

        Dim query As String = "DELETE FROM CUSTOMER WHERE C_Code = '" & cusCode & "'"

        If con.ExecuteNonQuery(query, CommandType.Text) > 0 Then
            isDeleted = True
        End If

        Return isDeleted

    End Function

    Public Function addNewCustomer(cuscode As Integer,
                                   custName As String,
                                   custaddress As String,
                                   custareacode As String,
                                   custareaname As String,
                                   custroutecode As String,
                                   custroutename As String,
                                   custSRcode As String,
                                   cusrSRName As String,
                                   custdiscount As Decimal,
                                   custterms As Decimal,
                                   custFlour As Decimal,
                                   custsugar As Decimal,
                                   custoil As Decimal,
                                   custing As Decimal,
                                   custcreditlimit As Decimal,
                                   custcontact As String,
                                   custTelNo As String) As Boolean
        Dim isokay As Boolean = False
        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim cmd As OleDb.OleDbCommand
        conn.Open()
        cmd = New OleDb.OleDbCommand("sp_insert_Update_Customer", conn)
        cmd.CommandType = CommandType.StoredProcedure

        cmd.Parameters.AddWithValue("@cuscode", cuscode)
        cmd.Parameters.AddWithValue("@custName", custName)
        cmd.Parameters.AddWithValue("@custaddress", custaddress)
        cmd.Parameters.AddWithValue("@custareacode", custareacode)
        cmd.Parameters.AddWithValue("@custareaname", custareaname)
        cmd.Parameters.AddWithValue("@custroutecode", custroutecode)
        cmd.Parameters.AddWithValue("@custroutename", custroutename)
        cmd.Parameters.AddWithValue("@custSRcode", custSRcode)
        cmd.Parameters.AddWithValue("@cusrSRName", cusrSRName)
        cmd.Parameters.AddWithValue("@custdiscount", custdiscount)
        cmd.Parameters.AddWithValue("@custterms", custterms)
        cmd.Parameters.AddWithValue("@custFlour", custFlour)
        cmd.Parameters.AddWithValue("@custsugar", custsugar)
        cmd.Parameters.AddWithValue("@custoil", custoil)
        cmd.Parameters.AddWithValue("@custing", custing)
        cmd.Parameters.AddWithValue("@custcreditlimit", custcreditlimit)
        cmd.Parameters.AddWithValue("@custcontact", custcontact)
        cmd.Parameters.AddWithValue("@custTelNo", custTelNo)

        cmd.CommandType = CommandType.StoredProcedure

        If cmd.ExecuteNonQuery() > 0 Then
            isokay = True
        End If


        cmd.Dispose()
        conn.Close()
        conn.Dispose()

        Return isokay
    End Function

    Public Function UpdateCustomer(
    oldCode As Integer,
    newCode As Integer,
    custName As String,
    custaddress As String,
    custareacode As String,
    custareaname As String,
    custroutecode As String,
    custroutename As String,
    custSRcode As String,
    cusrSRName As String,
    custdiscount As Decimal,
    custterms As Decimal,
    custFlour As Decimal,
    custsugar As Decimal,
    custoil As Decimal,
    custing As Decimal,
    custcreditlimit As Decimal,
    custcontact As String,
    custTelNo As String) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
        "UPDATE CUSTOMER SET " &
        "C_CODE=?, " &
        "C_NAME=?, " &
        "C_ADDRESS=?, " &
        "C_AREACODE=?, " &
        "C_AREANAME=?, " &
        "C_ROUTECOD=?, " &
        "C_ROUTENAM=?, " &
        "C_SRCODE=?, " &
        "C_SRNAME=?, " &
        "S_DISCOUNT=?, " &
        "C_TERMS=?, " &
        "C_FLOUR=?, " &
        "C_SUGAR=?, " &
        "C_OIL=?, " &
        "C_ING=?, " &
        "C_CRLIMIT=?, " &
        "C_CONTACT=?, " &
        "C_TELNO=? " &
        "WHERE C_CODE=?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@C_CODE", newCode)
                cmd.Parameters.AddWithValue("@C_NAME", custName)
                cmd.Parameters.AddWithValue("@C_ADDRESS", custaddress)
                cmd.Parameters.AddWithValue("@C_AREACODE", custareacode)
                cmd.Parameters.AddWithValue("@C_AREANAME", custareaname)
                cmd.Parameters.AddWithValue("@C_ROUTECOD", custroutecode)
                cmd.Parameters.AddWithValue("@C_ROUTENAM", custroutename)
                cmd.Parameters.AddWithValue("@C_SRCODE", custSRcode)
                cmd.Parameters.AddWithValue("@C_SRNAME", cusrSRName)
                cmd.Parameters.AddWithValue("@S_DISCOUNT", custdiscount)
                cmd.Parameters.AddWithValue("@C_TERMS", custterms)
                cmd.Parameters.AddWithValue("@C_FLOUR", custFlour)
                cmd.Parameters.AddWithValue("@C_SUGAR", custsugar)
                cmd.Parameters.AddWithValue("@C_OIL", custoil)
                cmd.Parameters.AddWithValue("@C_ING", custing)
                cmd.Parameters.AddWithValue("@C_CRLIMIT", custcreditlimit)
                cmd.Parameters.AddWithValue("@C_CONTACT", custcontact)
                cmd.Parameters.AddWithValue("@C_TELNO", custTelNo)

                cmd.Parameters.AddWithValue("@OLD_CODE", oldCode)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function

    Public Function CustomerExists(cuscode As Integer) As Boolean
        Using conn As New OleDb.OleDbConnection(My.Settings.ConnString)
            conn.Open()

            Dim sql As String = "SELECT COUNT(*) FROM Customer WHERE C_CODE = ?"

            Using cmd As New OleDb.OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@CusCode", cuscode)

                Return CInt(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Public Function load_AR(customerCode As String) As DataTable
        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader("SELECT * from AR Where  ", CommandType.Text)

    End Function
    Public Sub Load_CustomerswithAcode(dgv As DataGridView, Optional salesmanCode As String = "")

        Dim con As New DB_Class

        Dim sql As String = "SELECT * FROM Customer"

        If salesmanCode <> "" Then
            sql &= " WHERE C_SRCODE = '" & salesmanCode & "'"
        End If

        Dim dt As DataTable = con.ExecuteReader(sql, CommandType.Text)
        dgv.DataSource = dt

    End Sub
End Class
