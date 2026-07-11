Public Class CreateRoute
    Public isNew As Boolean
    Public RouteCode As String


    Private Sub CreateRoute_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        If isNew = False Then
            LoadRoute()
            btnsave.Text = "Update"
            Me.Text = "Update"
            txtRouteCode.Enabled = False
        Else
            btnsave.Text = "Add"
            Me.Text = "Add Route"
            btnDelete.Visible = False
        End If
    End Sub
    Private Sub LoadRoute()
        Dim obj As New Route_Class
        Dim dt As DataTable = obj.getRouteByCode(RouteCode)

        If dt.Rows.Count > 0 Then
            txtRouteCode.Text = dt.Rows(0)("ROUTE_CODE").ToString()
            txtRoutename.Text = dt.Rows(0)("ROUTE_NAME").ToString()
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click


        If txtRouteCode.Text.Trim = "" OrElse
       txtRoutename.Text.Trim = "" Then

            MessageBox.Show("Please fill all fields.")
            Exit Sub

        End If

        Dim obj As New Route_Class
        Dim success As Boolean = False

        If isNew Then
            If obj.CheckIfExists(txtRouteCode.Text.Trim) Then

                MessageBox.Show("Route ID already exists.")
                Exit Sub

            End If

            success = obj.InsertRoute(
            txtRouteCode.Text.Trim,
            txtRoutename.Text.Trim)

        Else
            If txtRouteCode.Text.Trim <> RouteCode Then

                If obj.CheckIfExists(txtRouteCode.Text.Trim) Then

                    MessageBox.Show("Route ID already exists.")
                    Exit Sub

                End If

            End If

            success = obj.UpdateRoute(
            RouteCode,
            txtRouteCode.Text.Trim,
            txtRoutename.Text.Trim)

        End If
        If success Then
            MessageBox.Show("Saved successfully.")

            If isNew Then

                Masterfile_Logs.AddLog(
            "Route",
            "Add",
            "Added Route: " & txtRouteCode.Text.Trim &
            " - " & txtRoutename.Text.Trim)

            Else

                Masterfile_Logs.AddLog(
            "Route",
            "Update",
            "Updated Route: " & txtRouteCode.Text.Trim &
            " - " & txtRoutename.Text.Trim)

            End If

            Me.Close()
        Else
            MessageBox.Show("Failed to save.")
        End If
    End Sub
    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
"Are you sure you want to delete this Route?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New Route_Class

            If obj.deleteRoute(RouteCode) Then
                MessageBox.Show("Route deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Masterfile_Logs.AddLog(
                "Route",
                "Delete",
                "Deleted Route: " & txtRouteCode.Text.Trim &
            " - " & txtRoutename.Text.Trim)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete Route.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub

    Private Sub CreateRoute_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            e.SuppressKeyPress = True
        End If
    End Sub
End Class