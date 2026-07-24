Imports System.Drawing.Printing
Imports Microsoft.Reporting.WinForms

Public Class SelectInvoice
    Private Sub txtReceiptNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtReceiptNo.KeyDown

    End Sub

    Private Sub txtReceiptNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtReceiptNo.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtReceiptNo.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtReceiptNo.Text = "" Then
            MessageBox.Show("No invoice number found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dt As New DataTable()
        Dim con As New DB_Class

        dt = con.ExecuteReader(
    $"EXEC sp_select_invoice {txtReceiptNo.Text}, '{DateTimePicker1.Value:yyyy-MM-dd}', {CheckBox1.Checked}",
    CommandType.Text)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            MessageBox.Show("Receipt number does not exist!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtReceiptNo.Focus()
            Exit Sub
        End If


        Dim frm As New Invoice_Print

        'frm.InvoiceNo = CInt(txtReceiptNo.Text)
        'frm.isreturn = CheckBox1.Checked
        'frm.InvoiceDate = DateTimePicker1.Value.Date
        Menu_Form.Load_MDI(frm)
        Me.Close()

        'Dim frm As New Form()
        'Dim rpt As New Microsoft.Reporting.WinForms.ReportViewer()

        'rpt.Dock = DockStyle.Fill
        'rpt.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local

        'Dim reportPath As String =
        '        Application.StartupPath & "\Reports\Invoice.rdlc"

        'rpt.LocalReport.ReportPath = reportPath

        'rpt.LocalReport.DataSources.Clear()

        'Dim rds As New Microsoft.Reporting.WinForms.ReportDataSource("dsInvoice", dt)
        'rpt.LocalReport.DataSources.Add(rds)

        'If rpt.LocalReport.GetParameters().Count > 0 Then
        '    Dim param As New Microsoft.Reporting.WinForms.ReportParameter("SALES_INV", txtReceiptNo.Text)
        '    rpt.LocalReport.SetParameters(param)
        'End If

        'rpt.RefreshReport()

        'rpt.SetDisplayMode(DisplayMode.PrintLayout)
        'rpt.ZoomMode = ZoomMode.Percent
        'rpt.ZoomPercent = 100
        'Dim ps As New Printing.PaperSize("Custom", 650, 850) ' Hundredths of an inch

        'Dim pd As New Printing.PrintDocument()
        'pd.DefaultPageSettings.PaperSize = ps
        'Dim pgSettings As New PageSettings()
        'pgSettings.Margins = New Margins(0, 0, 0, 0)

        'rpt.SetPageSettings(pgSettings)

        'frm.Controls.Add(rpt)
        'frm.WindowState = FormWindowState.Maximized
        'frm.ShowDialog()

        'txtReceiptNo.Text = (Val(txtReceiptNo.Text) + 1).ToString()


    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class