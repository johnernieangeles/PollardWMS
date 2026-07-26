Imports Microsoft.Reporting.WinForms
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Public Class Invoice_Print
    'Public Property InvoiceNo As Integer
    'Public Property isreturn As Boolean
    'Public Property InvoiceDate As Date

    Private m_streams As IList(Of Stream)
    Private m_currentPageIndex As Integer
    Private Sub Invoice_Print_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        'CheckBox1.Checked = isreturn
        'dtpDateFrom.Value = InvoiceDate
        Center_Label()
        'LoadReport()
        'txtInvoice.Text = InvoiceNo
        'Me.ReportViewer1.RefreshReport()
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
        Dim invoiceNo As Integer = Val(txtInvoice.Text)
        Dim invoiceDate As String = dtpDateFrom.Value.ToString("yyyy-MM-dd")
        Dim dt As DataTable =
        con.ExecuteReader($"EXEC sp_select_invoice {invoiceNo}, '{invoiceDate}', {CheckBox1.Checked}",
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
        If Not CheckInvoice() Then
            Exit Sub
        End If

        LoadReport()
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        If Not CheckInvoice() Then
            Exit Sub
        End If

        LoadReport()
        Application.DoEvents()
        PrintReport()
        txtInvoice.Text = (CInt(txtInvoice.Text) + 1).ToString()
        LoadReport()

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Function CreateStream(name As String,
                              extension As String,
                              encoding As System.Text.Encoding,
                              mimeType As String,
                              willSeek As Boolean) As Stream

        Dim stream As Stream = New MemoryStream()
        m_streams.Add(stream)
        Return stream

    End Function

    Private Sub ExportReport()

        Dim deviceInfo As String =
"<DeviceInfo>
    <OutputFormat>EMF</OutputFormat>
    <PageWidth>8.5in</PageWidth>
    <PageHeight>11in</PageHeight>
    <MarginTop>0in</MarginTop>
    <MarginLeft>0in</MarginLeft>
    <MarginRight>0in</MarginRight>
    <MarginBottom>2.5in</MarginBottom>
</DeviceInfo>"

        m_streams = New List(Of Stream)

        ReportViewer1.LocalReport.Render(
        "Image",
        deviceInfo,
        AddressOf CreateStream,
        Nothing)

        For Each s As Stream In m_streams
            s.Position = 0
        Next

    End Sub

    Private Sub PrintPage(sender As Object, e As PrintPageEventArgs)

        Using pageImage As New Metafile(m_streams(m_currentPageIndex))
            e.Graphics.DrawImage(pageImage, e.PageBounds)
        End Using

        m_currentPageIndex += 1
        e.HasMorePages = (m_currentPageIndex < m_streams.Count)

    End Sub

    Private Sub PrintReport()

        ExportReport()

        Dim pd As New PrintDocument()

        AddHandler pd.PrintPage, AddressOf PrintPage

        m_currentPageIndex = 0

        pd.Print()

        RemoveHandler pd.PrintPage, AddressOf PrintPage


    End Sub


    Private Function CheckInvoice() As Boolean

        If txtInvoice.Text = "" Then
            MessageBox.Show("No invoice number found!", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtInvoice.Focus()
            Return False
        End If

        Dim con As New DB_Class

        Dim dt As DataTable = con.ExecuteReader(
            $"EXEC sp_select_invoice {txtInvoice.Text}, '{dtpDateFrom.Value:yyyy-MM-dd}', {CheckBox1.Checked}",
            CommandType.Text)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            MessageBox.Show("Receipt number does not exist!", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtInvoice.Focus()
            Return False
        End If

        Return True

    End Function
End Class