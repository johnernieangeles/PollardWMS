Imports System.IO
Imports Microsoft.Reporting.WinForms
Public Class Report_Category

    Private Sub Report_Category_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        load()
        Center_Label()
        Me.ReportViewer1.RefreshReport()
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        load()
    End Sub
    Private Sub load()
        Try
            Dim con As New DB_Class

            Dim sql As String = "
                SELECT K_CODE, K_DES
                FROM CATEGORY order by K_DES asc
            "

            Dim dt As DataTable = con.ExecuteReader(sql, CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Category_List.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)



            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )

            ReportViewer1.LocalReport.SetParameters(params)

            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub KryptonPanel1_Paint(sender As Object, e As PaintEventArgs) Handles KryptonPanel1.Paint

    End Sub

    Private Sub ReportViewer1_Load(sender As Object, e As EventArgs) Handles ReportViewer1.Load

    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub CATEGORYBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles CATEGORYBindingSource.CurrentChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub KryptonPanel2_Paint(sender As Object, e As PaintEventArgs) Handles KryptonPanel2.Paint

    End Sub

    Private Sub Report_Category_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub
End Class