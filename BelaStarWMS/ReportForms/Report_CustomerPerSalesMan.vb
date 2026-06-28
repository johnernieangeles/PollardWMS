Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Report_CustomerPerSalesMan
    Private Sub Report_CustomerPerSalesMan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboRouteCode.DrawMode = DrawMode.OwnerDrawFixed
        cboSalesMan.DrawMode = DrawMode.OwnerDrawFixed
        cboRouteCode.DropDownStyle = ComboBoxStyle.DropDown
        cboSalesMan.DropDownStyle = ComboBoxStyle.DropDown
        Dim obj As New CustomerClass
        obj.load_Agent(cboSalesMan)
        obj.load_route(cboRouteCode)

        Center_Label()
        Me.ReportViewer1.RefreshReport()
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

        Try
            Dim con As New DB_Class

            Dim salesMan As String = ""
            Dim routeCode As String = ""

            If cboSalesMan.SelectedValue IsNot Nothing Then
                salesMan = cboSalesMan.SelectedValue.ToString().Trim()
            End If

            If cboRouteCode.SelectedValue IsNot Nothing Then
                routeCode = cboRouteCode.SelectedValue.ToString().Trim()
            End If

            Dim params As New List(Of OleDbParameter)

            params.Add(New OleDbParameter("@SalesMan",
            If(String.IsNullOrWhiteSpace(salesMan), DBNull.Value, CType(salesMan, Object))))

            params.Add(New OleDbParameter("@RouteCode",
            If(String.IsNullOrWhiteSpace(routeCode), DBNull.Value, CType(routeCode, Object))))

            Dim dt As DataTable = con.ExecuteReader(
            "sp_CustomerPerSalesMan",
            CommandType.StoredProcedure,
            params)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No records found.")
                Exit Sub
            End If

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Customer_List.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim paramss As New List(Of ReportParameter)

            paramss.Add(New ReportParameter("salesRep",
            If(String.IsNullOrEmpty(salesMan), "ALL SALESMEN", salesMan)))

            ReportViewer1.LocalReport.ReportPath = reportPath
            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(
            New ReportDataSource("DataSet1", dt)
        )

            ReportViewer1.LocalReport.SetParameters(paramss)

            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub DrawCodeNameCombo(sender As Object, e As DrawItemEventArgs, codeField As String, nameField As String)

        If e.Index < 0 Then Exit Sub

        Dim cbo As ComboBox = CType(sender, ComboBox)
        Dim row As DataRowView = CType(cbo.Items(e.Index), DataRowView)

        Dim code As String = row(codeField).ToString()
        Dim name As String = row(nameField).ToString()

        Dim textToShow As String

        textToShow = code & " - " & name

        e.DrawBackground()
        Using b As New SolidBrush(e.ForeColor)
            e.Graphics.DrawString(textToShow, e.Font, b, e.Bounds)
        End Using
        e.DrawFocusRectangle()

    End Sub

    Private Sub cboSalesMan_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboSalesMan.DrawItem
        DrawCodeNameCombo(sender, e, "ACODE", "ASALESMAN")
    End Sub

    Private Sub cboRouteCode_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboRouteCode.DrawItem
        DrawCodeNameCombo(sender, e, "Route_Code", "Route_Name")
    End Sub

    Private Sub Report_CustomerPerSalesMan_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub
End Class