
Imports System.Data.OleDb
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Public Class SalesEntry_Logs


    Public Sub insertlogs(action As Integer, salesinvoive As String, customerid As String, productid As String, salescase As Decimal, salespack As Decimal, price As Decimal, totalamount As Decimal, usersid As Integer, timestamp As DateTime)
        Dim con As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)
        con.Open()

        Dim sql As String = "
            INSERT INTO [dbo].[SalesEntryLogs]
           ([Actions]
           ,[SalesInvoiceNo]
           ,[CustomerId]
           ,[Product]
           ,[SalesCase]
           ,[SalesPack]
           ,[Price]
           ,[TotalAmount]
           ,[UserId]
           ,[TimeStamp])

            VALUES

           ('" & action & "','" & salesinvoive & "','" & customerid & "','" & productid & "','" & salescase & "','" & salespack & "','" & price & "','" & totalamount & "','" & usersid & "','" & timestamp & "'
           )
            "

        Dim cmd As New OleDbCommand(sql, con)

        cmd.ExecuteNonQuery()
        con.Close()
        con.Dispose()
    End Sub

End Class
