Public Class CreateDiscount
    Public isNew As Boolean
    Public ClassCode As String

    Private Sub CreateDiscount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If isNew = False Then
            LoadDiscount()

            btnSave.Text = "Update"
            txtClass.Enabled = False
            Me.Text = "Update Discount"

        Else
            btnSave.Text = "Add"
            Me.Text = "Add Discount"
            btnDelete.Visible = False
        End If
    End Sub
    Private Sub LoadDiscount()
        Dim obj As New Discount_Class
        Dim dt As DataTable = obj.getDiscountByClass(ClassCode)

        If dt.Rows.Count > 0 Then
            txtClass.Text = dt.Rows(0)("CLASS").ToString()
            txtClassname.Text = dt.Rows(0)("CLASSNAME").ToString()
            txtDiscount.Text = dt.Rows(0)("DISCOUNT").ToString()
        End If
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim obj As New Discount_Class


        If obj.CheckIfExists(txtClass.Text) AndAlso isNew = True Then
            MessageBox.Show("Class id already exists.")
            Exit Sub
        End If

        If txtClass.Text = "" Or txtClassname.Text = "" Or txtDiscount.Text = "" Then
            MessageBox.Show("Please fill all fields.")
            Exit Sub
        End If

        Dim discountValue As Double

        If Not Double.TryParse(txtDiscount.Text, discountValue) Then
            MessageBox.Show("Invalid discount value.")
            Exit Sub
        End If

        If obj.addUpdateDiscount(txtClass.Text, txtClassname.Text, discountValue) Then
            MessageBox.Show("Saved successfully.")
            Me.Close()
        Else
            MessageBox.Show("Failed to save.")
        End If
    End Sub

    Private Sub txtDiscount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscount.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtDiscount.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
"Are you sure you want to delete this discount?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New Discount_Class

            If obj.deleteDiscount(ClassCode) Then
                MessageBox.Show("discount deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete discount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub
End Class