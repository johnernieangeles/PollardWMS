Public Class CreateSalesman
    Public isNew As Boolean
    Public Acode As String
    Private Sub CreateSalesman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        If isNew = False Then
            LoadSalesman()

            btnSave.Text = "Update"
            Me.Text = "Update Salesman"
            txtAcode.Enabled = False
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

        If isNew Then

            If obj.SalesmanExists(txtAcode.Text) Then
                MessageBox.Show("Salesman code already exists.")
                Exit Sub
            End If

            If obj.addNewSalesman(txtAcode.Text, txtAsalesman.Text) Then

                MessageBox.Show("Salesman added successfully.")

                Masterfile_Logs.AddLog(
                "Salesman",
                "Add",
                "Added Salesman: " & txtAcode.Text.Trim &
                " - " & txtAsalesman.Text.Trim)

                Me.Close()

            Else

                MessageBox.Show("Failed to add salesman.")

            End If

        Else

            If txtAcode.Text <> Acode Then

                If obj.SalesmanExists(txtAcode.Text) Then

                    MessageBox.Show("Salesman code already exists.")
                    Exit Sub

                End If

            End If

            If obj.UpdateSalesman(
            Acode,
            txtAcode.Text,
            txtAsalesman.Text) Then

                MessageBox.Show("Salesman updated successfully.")
                Masterfile_Logs.AddLog(
                "Salesman",
                "Update",
                "Updated Salesman: " & txtAcode.Text.Trim &
                " - " & txtAsalesman.Text.Trim)
                Me.Close()

            Else

                MessageBox.Show("Failed to update salesman.")

            End If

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
                Masterfile_Logs.AddLog(
                "Salesman",
                "Delete",
                "Deleted Salesman: " & txtAcode.Text.Trim &
                " - " & txtAsalesman.Text.Trim)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete Salesman.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub
    Private Sub CreateSalesman_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            e.SuppressKeyPress = True
        End If
    End Sub
End Class