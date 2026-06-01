Public Class SelectInvoice
    Private Sub txtReceiptNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtReceiptNo.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.P Then

            If txtReceiptNo.Text = "" Then
                MessageBox.Show("No invoice number found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim dt As New DataTable()
            Dim con As New DB_Class

            dt = con.ExecuteReader("EXEC sp_select_invoice " & txtReceiptNo.Text, CommandType.Text)

            Dim frm As New Form()
            Dim rpt As New Microsoft.Reporting.WinForms.ReportViewer()

            rpt.Dock = DockStyle.Fill
            rpt.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local

            Dim reportPath As String =
                    Application.StartupPath & "\Reports\Invoice.rdlc"

            rpt.LocalReport.ReportPath = reportPath

            rpt.LocalReport.DataSources.Clear()

            Dim rds As New Microsoft.Reporting.WinForms.ReportDataSource("dsInvoice", dt)
            rpt.LocalReport.DataSources.Add(rds)

            If rpt.LocalReport.GetParameters().Count > 0 Then
                Dim param As New Microsoft.Reporting.WinForms.ReportParameter("SALES_INV", txtReceiptNo.Text)
                rpt.LocalReport.SetParameters(param)
            End If

            rpt.RefreshReport()

            frm.Controls.Add(rpt)
            frm.WindowState = FormWindowState.Maximized
            frm.ShowDialog()

        End If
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
End Class