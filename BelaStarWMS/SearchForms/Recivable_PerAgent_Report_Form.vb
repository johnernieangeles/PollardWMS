Imports System.Data.OleDb
Imports System.IO
Imports Microsoft.Reporting.WinForms

Public Class Recivable_PerAgent_Report_Form

    Private Sub Recivable_PerAgent_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSalemanCode()
    End Sub

    Private Sub LoadSalemanCode()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT ACODE FROM AGENT"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cboAgent.DataSource = dt
                    cboAgent.DisplayMember = "ACODE"
                    cboAgent.ValueMember = "ACODE"

                    cboAgent.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub LoadInventoryReport()

        Try

            If cboAgent.SelectedIndex = -1 Then
                MessageBox.Show("Please select an agent.")
                Exit Sub
            End If

            Dim connString As String = My.Settings.ConnString

            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Using cmd As New OleDbCommand("sp_Select_AR_PerAgent", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@Agent", cboAgent.Text)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Receivable_PerAgent_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            rvReceivable.Reset()

            rvReceivable.LocalReport.ReportPath = reportPath
            rvReceivable.LocalReport.DataSources.Clear()

            rvReceivable.LocalReport.DataSources.Add(
                New ReportDataSource("DataSet1", dt)
            )

            ' OPTIONAL: PASS PARAMETER TO RDLC TEXTBOX
            Dim rptParam As New ReportParameter("Agent", cboAgent.Text)
            rvReceivable.LocalReport.SetParameters(rptParam)

            rvReceivable.RefreshReport()

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        End Try


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadInventoryReport()
        Me.rvReceivable.RefreshReport()
    End Sub

End Class