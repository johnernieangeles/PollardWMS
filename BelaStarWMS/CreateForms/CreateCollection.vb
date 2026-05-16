Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Reflection

Public Class CreateCollection

    Private Sub CreateCollection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim con As New DB_Class
        'con.Load_to_combo(cboCustCode, "SELECT C_NAME, C_CODE FROM CUSTOMER")

    End Sub

    'Private Sub cboCustCode_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    txtCustName.Text = cboCustCode.SelectedValue
    '    txtPROR.Enabled = True
    '    btnSelectAR.Visible = True
    '    txtPROR.Focus()
    'End Sub

    Private Sub btnSelectAR_Click(sender As Object, e As EventArgs) Handles btnSelectAR.Click
        Dim frm As New SelectAccountReceivables(Me)
        With frm
            .CustomerCode = txtCustCode.Text
            .StartPosition = FormStartPosition.CenterParent
            .ShowDialog()

        End With
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            txtPROR.Enabled = True
            txtPROR.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If

    End Sub

    Private Sub Select_Customer()
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT TOP 1 C_NAME FROM CUSTOMER WHERE C_CODE = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@CustCode", txtCustCode.Text)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    txtCustName.Text = row("C_NAME")
                Next
                txtPROR.Enabled = True
                btnSelectAR.Visible = True
                txtPROR.Focus()
            Else
                MessageBox.Show("Customer does not exist.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPROR.Enabled = False
                txtCustCode.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub txtCustCode_Validating(sender As Object, e As CancelEventArgs) Handles txtCustCode.Validating
        If txtCustCode.Text <> "" Then
            Select_Customer()
        End If
    End Sub

    Private Sub txtAmountCollected_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountCollected.KeyPress
        If Char.IsDigit(e.KeyChar) OrElse
       e.KeyChar = ChrW(Keys.Back) Then
            e.Handled = False

        ElseIf e.KeyChar = "."c Then

            ' allow only one decimal point
            If txtAmountCollected.Text.Contains(".") Then
                e.Handled = True
            End If

        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txtAmountCollected_Validating(sender As Object, e As CancelEventArgs) Handles txtAmountCollected.Validating
        If txtAmountCollected.Text <> "" Then
            txtAmountCollected.Text = CDbl(txtAmountCollected.Text.Replace(",", "")).ToString("N2")
            txtEndingBalance.Text = (CDbl(txtPrevBalance.Text).ToString("N2") - CDbl(txtAmountCollected.Text).ToString("N2")).ToString("N2")
        End If
    End Sub
End Class