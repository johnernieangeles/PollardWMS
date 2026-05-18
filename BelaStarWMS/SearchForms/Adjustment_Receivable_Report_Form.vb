Imports System.Data.OleDb
Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Adjustment_Receivable_Report_Form
    Private Sub Adjustment_Receivable_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInventoryReport()
        Me.rvAR.RefreshReport()
    End Sub

    Private Sub LoadInventoryReport()

        Try
            Dim connString As String = My.Settings.ConnString

            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Using cmd As New OleDbCommand("sp_Select_AR", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Adjustment_Receivable_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            rvAR.Reset()

            rvAR.LocalReport.ReportPath = reportPath
            rvAR.LocalReport.DataSources.Clear()

            rvAR.LocalReport.DataSources.Add(
    New ReportDataSource("ds_AR", dt)
)

            rvAR.RefreshReport()

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        End Try

    End Sub
End Class