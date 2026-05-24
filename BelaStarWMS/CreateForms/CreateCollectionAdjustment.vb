Public Class CreateCollectionAdjustment
    Public Property InvoiceDate As Date
    Public Property InvoiceNumber As String
    Public Property CustomerCode As String

    Private Sub CreateCollectionAdjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpInvDate.Focus()
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnSearch.PerformClick()
        ElseIf e.KeyChar = ChrW(Keys.Escape) Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtInvNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtInvNo.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnSearch.PerformClick()
        ElseIf e.KeyChar = ChrW(Keys.Escape) Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If txtCustCode.Text = "" Then
            MessageBox.Show("Please enter a Customer Code.", "CustomerCode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustCode.Focus()
            Exit Sub
        End If

        If txtInvNo.Text = "" Then
            MessageBox.Show("Please enter a Invoice Number.", "InvoiceNumber", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtInvNo.Focus()
            Exit Sub
        End If

        InvoiceDate = dtpInvDate.Value
        InvoiceNumber = txtInvNo.Text
        CustomerCode = txtCustCode.Text

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub dtpInvDate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dtpInvDate.KeyPress
        If e.KeyChar = ChrW(Keys.Escape) Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End If

    End Sub
End Class