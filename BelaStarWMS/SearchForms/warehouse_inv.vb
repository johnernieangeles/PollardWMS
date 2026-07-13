Imports System.Data.OleDb
Imports Microsoft.Reporting.WinForms
Imports System.IO

Public Class warehouse_inv

    Private Sub warehouse_inv_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadProductCatehory()
    End Sub

    Private Sub LoadProductCatehory()

        Try

            Dim connString As String = My.Settings.ConnString

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Dim query As String = "SELECT " & "K_CODE, " & "K_DES, " & "K_CODE + ' - ' + K_DES AS DisplayText " & "FROM CATEGORY order by K_CODE asc"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cboCategory.DataSource = dt
                    cboCategory.DisplayMember = "DisplayText"
                    cboCategory.ValueMember = "K_CODE"

                    cboCategory.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub LoadInventoryReport()

        Try
            Dim Category As String = ""
            If cboCategory.SelectedIndex <> -1 Then
                Category = cboCategory.SelectedValue.Trim()
            End If

            Dim connString As String = My.Settings.ConnString

            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connString)

                conn.Open()

                Using cmd As New OleDbCommand("sp_Select_Inventory_Report", conn)

                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Category", Category)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            Dim reportPath As String = Path.Combine(Application.StartupPath, "Reports", "Inventory_Report.rdlc")

            If Not File.Exists(reportPath) Then
                MessageBox.Show("RDLC file not found: " & reportPath)
                Exit Sub
            End If

            rvInventory.Reset()

            Dim ps As New System.Drawing.Printing.PageSettings()

            ps.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)

            Dim paperFound As Boolean = False

            For Each paper As System.Drawing.Printing.PaperSize In ps.PrinterSettings.PaperSizes
                If paper.PaperName.ToUpper().Contains("LETTER") Then
                    ps.PaperSize = paper
                    paperFound = True
                    Exit For
                End If
            Next

            If Not paperFound Then

                ps.PaperSize = New System.Drawing.Printing.PaperSize("Letter", 850, 1100)
            End If

            rvInventory.SetPageSettings(ps)

            rvInventory.LocalReport.ReportPath = reportPath
            rvInventory.LocalReport.DataSources.Clear()

            rvInventory.LocalReport.DataSources.Add(
    New ReportDataSource("ds_Inventory", dt)
)

            rvInventory.RefreshReport()
            rvInventory.SetDisplayMode(DisplayMode.PrintLayout)
            rvInventory.ZoomMode = ZoomMode.Percent
            rvInventory.ZoomPercent = 100

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        End Try

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Menu_Form.Load_MDI(DashBoard)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadInventoryReport()
        Me.rvInventory.RefreshReport()
    End Sub
End Class