Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports Microsoft.Reporting.WinForms

Public Class Total_Per_Invoice_Report

    Public _fromTotalPerInvoiceReport As Boolean
    Public _fromTotalPerItemReport As Boolean

    Private Sub Total_Per_Invoice_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ReportViewer1.RefreshReport()
        Dim DBClass As New DB_Class
        DBClass.Load_to_combo(cboSupplier, "SELECT CLASS, LEFT(CLASS + SPACE(8), 8) + CLASSNAME AS 'aCLASSNAME' FROM DISCOUNT ORDER BY CLASSNAME")
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        If _fromTotalPerInvoiceReport = True Then
            loadreport_perInvoice()
        ElseIf _fromTotalPerItemReport = True Then
            loadreport_per_Items()
        End If

    End Sub
    Public Sub loadreport_perInvoice()
        Dim con As New DB_Class
        Try
            Dim SuppliercodeQuery As String
            If cboSupplier.Text <> "" Then
                If cboSupplier.SelectedIndex = -1 Then
                    MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                SuppliercodeQuery = "AND PURHIST.PROD_CLASS = '" & cboSupplier.SelectedValue & "' "
            Else
                SuppliercodeQuery = " "
            End If
            Dim dt As DataTable = con.ExecuteReader("
                    SELECT PURHIST.PO_DATE,PO_NO,PURHIST.RRNO,DISCOUNT.CLASSNAME,(SUM(PURHIST.AMOUNT) - (PURHIST.FREIGHT))as purchase,(SUM(PURHIST.AMOUNT)- (PURHIST.FREIGHT)) - ((SUM(PURHIST.AMOUNT) - (PURHIST.FREIGHT)) / 1.12) as VAT 
                    FROM PURHIST INNER JOIN DISCOUNT ON PURHIST.PROD_CLASS = DISCOUNT.CLASS
	                INNER JOIN PRODUCT ON PURHIST.PRODUCTCOD = PRODUCT.PROD_CODE WHERE (CONVERT(DATE,PURHIST.PO_DATE) BETWEEN '" & datefrom.Value.ToString("MM-dd-yyyy") & "' and '" & dateto.Value.ToString("MM-dd-yyyy") & "') " & SuppliercodeQuery & "
	                GROUP BY PURHIST.PO_DATE,PO_NO,PURHIST.RRNO,DISCOUNT.CLASSNAME,PURHIST.FREIGHT
                    ORDER BY CLASSNAME
            ", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Total_per_Invoice_Report2.rdlc")


            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("datefrom", CDate(datefrom.Value).ToString("MM - dd - yyyy")))
            params.Add(New ReportParameter("dateto", CDate(dateto.Value).ToString("MM - dd - yyyy")))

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

    Public Sub loadreport_per_Items()
        Dim con As New DB_Class
        Try
            Dim SuppliercodeQuery As String
            If cboSupplier.Text <> "" Then
                If cboSupplier.SelectedIndex = -1 Then
                    MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                SuppliercodeQuery = "AND PURHIST.PROD_CLASS = '" & cboSupplier.SelectedValue & "' "
            Else
                SuppliercodeQuery = " "
            End If
            Dim dt As DataTable = con.ExecuteReader("
                  WITH CTE AS
(
    SELECT
        PURHIST.PO_NO,
        DISCOUNT.CLASSNAME,
        PRODUCTCOD,
        PRODUCT.PRO_DES,
        PURHIST.PER_CASE,
        PURHIST.QUANTITY,
        PURHIST.QTY_PC,
        PURHIST.AMOUNT,
        PURHIST.FREIGHT,
        ROW_NUMBER() OVER (PARTITION BY PURHIST.PO_NO ORDER BY PRODUCTCOD) AS rn
    FROM PURHIST
    INNER JOIN DISCOUNT
        ON PURHIST.PROD_CLASS = DISCOUNT.CLASS
    INNER JOIN PRODUCT
        ON PURHIST.PRODUCTCOD = PRODUCT.PROD_CODE WHERE
    (CONVERT(DATE,PURHIST.PO_DATE) BETWEEN '" & datefrom.Value.ToString("MM-dd-yyyy") & "' and '" & dateto.Value.ToString("MM-dd-yyyy") & "') " & SuppliercodeQuery & "
)
SELECT
    CLASSNAME,
    PRODUCTCOD,
    PRO_DES,
    PER_CASE as 'PER_CASE',
    SUM(QUANTITY) as 'QUANTITY',
    Sum(QTY_PC) as 'QTY_PC',
    SUM(AMOUNT)as 'AMOUNT',
	SUM(AMOUNT-
    CASE
        WHEN rn = 1 THEN FREIGHT
        ELSE 0
    END) AS NET_TOTAL
FROM CTE
GROUP BY CLASSNAME,PRODUCTCOD,PRO_DES,PER_CASE
ORDER BY CLASSNAME;
            ", CommandType.Text)

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Total_Purchase_per_Item_Report2.rdlc")


            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            ReportViewer1.Reset()

            Dim params As New List(Of ReportParameter)
            params.Add(New ReportParameter("datefrom", CDate(datefrom.Value).ToString("MM - dd - yyyy")))
            params.Add(New ReportParameter("dateto", CDate(dateto.Value).ToString("MM - dd - yyyy")))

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
    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Try
            ReportViewer1.PrintDialog()
        Catch ex As Exception
            MessageBox.Show("Unable to print report." & vbCrLf &
                            ex.Message,
                            "Print Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Total_per_Invoice_Report(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub KryptonButton2_Click(sender As Object, e As EventArgs) Handles KryptonButton2.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub Total_Per_Invoice_Report_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Total_Per_Invoice_Report_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Enter Then
            If _fromTotalPerInvoiceReport = True Then
                loadreport_perInvoice()
            ElseIf _fromTotalPerItemReport = True Then
                loadreport_per_Items()
            End If
        End If
        If e.KeyCode = Keys.Escape Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub
End Class