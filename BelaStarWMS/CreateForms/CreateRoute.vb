Public Class CreateRoute
    Public isNew As Boolean
    Public RouteCode As String


    Private Sub CreateRoute_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If isNew = False Then
            LoadRoute()

            btnsave.Text = "Update"
            txtRouteCode.Enabled = False
            Me.Text = "Update"

        Else
            btnsave.Text = "Add"
            Me.Text = "Add Route"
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
        If txtRouteCode.Text = "" Or txtRoutename.Text = "" Then
            MessageBox.Show("Please fill all fields.")
            Exit Sub
        End If

        Dim obj As New Route_Class

        If obj.addUpdateRoute(txtRouteCode.Text, txtRoutename.Text) Then
            MessageBox.Show("Saved successfully.")
            Me.Close()
        Else
            MessageBox.Show("Failed to save.")
        End If
    End Sub
    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class