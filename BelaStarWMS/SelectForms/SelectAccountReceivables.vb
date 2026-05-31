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

    Private parentFormS As CreateCollection

    Public Sub New(parent As CreateCollection)

        InitializeComponent()
        parentFormS = parent

    End Sub

    Private Sub SelectAccountReceivables_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim objCollection As New Collection_Class
            objCollection.Load_AR_by_Custcode(dgvARList, _CustCode)
            formatDGV()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub formatDGV()
        With dgvARList
            For i As Integer = 0 To .ColumnCount - 1
                Select Case .Columns(i).Name.ToString
                    Case "AR_INVNO", "AR_DATE", "AR_CODE", "AR_DATE", "AR_CNAME", "AR_DUEDATE", "AR_BALANCE"
                        .Columns(i).Visible = True
                    Case Else
                        .Columns(i).Visible = False
                End Select
            Next
            .Columns("AR_BALANCE").DefaultCellStyle.Format = "N2"
        End With
    End Sub
    Private Sub SelectAccountReceivables_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress
        If e.KeyChar = ChrW(Keys.Escape) Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub

    Private Sub dgvARList_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dgvARList.KeyPress
        If e.KeyChar = ChrW(Keys.Escape) Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub

    Private Sub dgvARList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvARList.CellClick
        SelectRowAndReturn()
    End Sub
    Private Sub dgvARList_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvARList.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SelectRowAndReturn()
        End If

    End Sub

    Private Sub SelectRowAndReturn()

        If dgvARList.SelectedRows.Count = 0 Then Exit Sub

        With parentFormS
            .txtTerms.Text = dgvARList.SelectedRows(0).Cells("AR_TERMS").Value.ToString()
            .dtpDue.Value = CDate(dgvARList.SelectedRows(0).Cells("AR_DUEDATE").Value)
            .txtInvoiceno.Text = dgvARList.SelectedRows(0).Cells("AR_INVNO").Value.ToString()
            .txtInvoiceAmount.Text = CDbl(dgvARList.SelectedRows(0).Cells("AR_AMOUNT").Value).ToString("N2")
            .txtPrevBalance.Text = CDbl(dgvARList.SelectedRows(0).Cells("AR_BALANCE").Value).ToString("N2")
            .txtAmountCollected.Enabled = True
            .cboFormPayment.Enabled = True
            .dtpCheck.Enabled = True
            '.txtCheckNum.Enabled = True
            '.txtBankName.Enabled = True
            .btnSave.Enabled = True
            .txtCustCode.Enabled = False
            '.cboFormPayment.Focus()
            .SManCode = dgvARList.SelectedRows(0).Cells("AR_SRCODE").Value.ToString()
            .InvDate = CDate(dgvARList.SelectedRows(0).Cells("AR_DATE").Value)
        End With

        Me.Close()
        Me.Dispose()
    End Sub
End Class