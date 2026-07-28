Imports System.Drawing.Printing
Imports Microsoft.Reporting.WinForms

Public Class Collection_Report_Viewer_Form
    Public DateFrom As String
    Public DateTo As String
    Public SalesCode As String
    Public CollectType As String
    Private Sub Collection_Report_Viewer_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim paramList As New List(Of ReportParameter)

        paramList.Add(New ReportParameter("DateFrom", DateFrom))
        paramList.Add(New ReportParameter("DateTo", DateTo))
        paramList.Add(New ReportParameter("SalesCode", SalesCode))
        paramList.Add(New ReportParameter("CollectType", CollectType))

        rvCollection.LocalReport.SetParameters(paramList)

        Dim pgSettings As New PageSettings()

        pgSettings.Margins = New Margins(0, 0, 0, 0)

        For Each ps As Printing.PaperSize In pgSettings.PrinterSettings.PaperSizes
            If ps.PaperName.ToUpper().Contains("LETTER") Then
                pgSettings.PaperSize = ps
                Exit For
            End If
        Next

        rvCollection.SetPageSettings(pgSettings)

        rvCollection.RefreshReport()

        rvCollection.SetDisplayMode(DisplayMode.PrintLayout)

        rvCollection.ZoomMode = ZoomMode.Percent
        rvCollection.ZoomPercent = 100
    End Sub
End Class