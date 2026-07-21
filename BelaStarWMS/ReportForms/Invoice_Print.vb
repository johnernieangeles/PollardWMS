Imports Microsoft.Reporting.WinForms

Public Class Invoice_Print
    Public Property InvoiceNo As Integer
    Public Property isreturn As Boolean
    Public Property InvoiceDate As Date
    Private Sub Invoice_Print_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        CheckBox1.Checked = isreturn
        dtpDateFrom.Value = InvoiceDate
        Center_Label()
        LoadReport()
        txtInvoice.Text = InvoiceNo
        Me.ReportViewer1.RefreshReport()
    End Sub
    Private Sub Center_Label()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2
    End Sub
    Private Sub txtInvoice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtInvoice.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtInvoice.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub LoadReport()

        Dim con As New DB_Class

        Dim dt As DataTable =
        con.ExecuteReader($"EXEC sp_select_invoice {InvoiceNo}, '{InvoiceDate:yyyy-MM-dd}', {CheckBox1.Checked}",
            CommandType.Text)

        ReportViewer1.ProcessingMode = ProcessingMode.Local
        ReportViewer1.LocalReport.ReportPath =
        Application.StartupPath & "\Reports\Invoice.rdlc"

        ReportViewer1.LocalReport.DataSources.Clear()

        ReportViewer1.LocalReport.DataSources.Add(
        New ReportDataSource("dsInvoice", dt))

        If ReportViewer1.LocalReport.GetParameters().Count > 0 Then
            ReportViewer1.LocalReport.SetParameters(
            New ReportParameter("SALES_INV", InvoiceNo.ToString()))
        End If

        Dim ps As New Printing.PageSettings()
        ps.PaperSize = New Printing.PaperSize("Letter", 850, 1100)
        ps.Margins = New Printing.Margins(0, 0, 0, 250)

        ReportViewer1.SetPageSettings(ps)

        ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = ZoomMode.Percent
        ReportViewer1.ZoomPercent = 100

        ReportViewer1.LocalReport.Refresh()
        ReportViewer1.RefreshReport()

    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        LoadReport()
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        PrintReportDirect()
        InvoiceNo += 1
        txtInvoice.Text = InvoiceNo.ToString()

        LoadReport()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub PrintReportDirect()
        Dim rvType As Type = GetType(ReportViewer)

        Dim mi = rvType.GetMethod("Print", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)

        If mi IsNot Nothing Then
            mi.Invoke(ReportViewer1, Nothing)
        End If
    End Sub
End Class