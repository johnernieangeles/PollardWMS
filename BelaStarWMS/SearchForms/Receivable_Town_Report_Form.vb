Imports System.Data.OleDb

Public Class Receivable_Town_Report_Form
    Private Sub Receivable_Town_Report_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSalemanCode()
        LoadRoute()
        Me.rvTown.RefreshReport()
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

    Private Sub LoadRoute()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT ROUTE_CODE FROM ROUTE"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cbTown1.DataSource = dt.Copy()
                    cbTown1.DisplayMember = "ROUTE_CODE"
                    cbTown1.ValueMember = "ROUTE_CODE"

                    cbTown2.DataSource = dt.Copy()
                    cbTown2.DisplayMember = "ROUTE_CODE"
                    cbTown2.ValueMember = "ROUTE_CODE"

                    cbTown3.DataSource = dt.Copy()
                    cbTown3.DisplayMember = "ROUTE_CODE"
                    cbTown3.ValueMember = "ROUTE_CODE"

                    cbTown1.SelectedIndex = -1
                    cbTown2.SelectedIndex = -1
                    cbTown3.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

End Class