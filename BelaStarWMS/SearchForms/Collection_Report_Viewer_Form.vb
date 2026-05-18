Public Class Collection_Report_Viewer_Form
    Private Sub Collection_Report_Viewer_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.rvCollection.RefreshReport()
    End Sub
End Class