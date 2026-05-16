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
            btnSave.Text = "Add"
            Me.Text = "Add Salesman"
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

End Class