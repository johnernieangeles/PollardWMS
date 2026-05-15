Imports System.Data.OleDb
Imports System.Reflection

Public Class SelectAccountReceivables
#Region "Private Variables"
    Dim _CustCode As String
#End Region
    Public WriteOnly Property CustomerCode As String
        Set(ByVal value As String)
            _CustCode = value
        End Set
    End Property
    Private Sub SelectAccountReceivables_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim objCollection As New Collection_Class
            objCollection.Load_AR_by_Custcode(dgvARList, _CustCode)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub formatDGV()
        With dgvARList
            For i As Integer = 0 To .ColumnCount - 1
                'Select Case .Columns(i).Name.ToString
                '    Case "OrdersDispatchDetailId", "OrdersId"
                '        .Columns(i).IsVisible = False
                '    Case "BarCodeId", "Product Id", "Product Name", "Pack", "Net Kg(s)", "Scan By", "Date Scanned"
                '        .Columns(i).TextAlignment = ContentAlignment.MiddleCenter
                '    Case "Production Date"
                '        .Columns(i).FormatString = "{0:MM/dd/yyyy}"
                '        .Columns(i).TextAlignment = ContentAlignment.MiddleCenter
                'End Select
                '.Columns(i).BestFit()
            Next
        End With
    End Sub
End Class