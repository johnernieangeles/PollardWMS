Public Class CreateSalesman
    Public isNew As Boolean
    Public Acode As String
    Private Sub CreateSalesman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If isNew = False Then
            LoadSalesman()

            btnSave.Text = "Update"
            txtAcode.Enabled = False
            Me.Text = "Update Salesman"
        Else
            Dim obj As New Salesman_Class
            Dim newCode As String = obj.GenerateSalesmanCode()

            btnSave.Text = "Add"
            Me.Text = "Add Salesman"
            txtAcode.Text = newCode
            btnDelete.Visible = False
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtAcode.Text = "" Or txtAsalesman.Text = "" Then
            MessageBox.Show("Please fill all fields.")
            Exit Sub
        End If

        Dim obj As New Salesman_Class

        If obj.addNewSalesman(txtAcode.Text, txtAsalesman.Text) Then
            MessageBox.Show("Saved successfully.")
            Me.Close()
        Else
            MessageBox.Show("Failed.")
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub LoadSalesman()
        Dim obj As New Salesman_Class
        Dim dt As DataTable = obj.getSalesmanByCode(Acode)

        If dt.Rows.Count > 0 Then
            txtAcode.Text = dt.Rows(0)("ACODE").ToString()
            txtAsalesman.Text = dt.Rows(0)("ASALESMAN").ToString()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
"Are you sure you want to delete this Salesman?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New Salesman_Class

            If obj.deleteSalesMan(Acode) Then
                MessageBox.Show("Salesman deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete Salesman.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub
End Class