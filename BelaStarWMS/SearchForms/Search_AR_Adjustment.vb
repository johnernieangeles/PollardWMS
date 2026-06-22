Imports System.Data.OleDb

Public Class Search_AR_Adjustment
    Private Sub Search_AR_Adjustment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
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

    Private Sub LoadAR()

        Try

            Dim dt As New DataTable()
            Dim agent As String = ""

            If cboAgent.SelectedIndex <> -1 Then
                agent = cboAgent.Text.Trim()
            End If

            Using conn As New OleDbConnection(My.Settings.ConnString)

                Using cmd As New OleDbCommand("sp_Select_AR", conn)

                    cmd.CommandType = CommandType.StoredProcedure

                    cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date)
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date)
                    cmd.Parameters.AddWithValue("@Agent", agent)

                    Dim da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)

                End Using

            End Using

            DataGridView1.AutoGenerateColumns = True
            DataGridView1.DataSource = dt

            DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Format = "N2"
            DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Format = "N2"

            DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridView1.Columns("AR_CNAME").Width = 400


            DataGridView1.EnableHeadersVisualStyles = False

            With DataGridView1
                .ColumnHeadersHeight = 35
                .ColumnHeadersDefaultCellStyle.Font = New Font(.Font, FontStyle.Bold)
                .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .ColumnHeadersDefaultCellStyle.BackColor = Color.SeaGreen
                .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

                For Each col As DataGridViewColumn In .Columns
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                Next

                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .MultiSelect = False
                .DefaultCellStyle.SelectionBackColor = Color.Gold
                .DefaultCellStyle.SelectionForeColor = Color.Black

                .AllowUserToAddRows = False
            End With

            If DataGridView1.Rows.Count > 0 Then
                DataGridView1.ClearSelection()
                DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
                DataGridView1.Rows(0).Selected = True
                DataGridView1.Focus()
            End If

        Catch ex As Exception

            MessageBox.Show("Error loading AR: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadAR()
    End Sub

    Private Sub DeleteSelectedAR()

        If DataGridView1.CurrentRow Is Nothing Then Exit Sub

        Dim arCode As String = DataGridView1.CurrentRow.Cells("AR_INVNO").Value.ToString()

        If MessageBox.Show(
            "Do you want to delete AR No. " & arCode & "?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) = DialogResult.No Then

            Exit Sub

        End If

        Try

            Using conn As New OleDbConnection(My.Settings.ConnString)

                conn.Open()

                Dim sql As String = "DELETE FROM AR WHERE AR_INVNO = ?"

                Using cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@AR_INVNO", arCode)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Record deleted successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            LoadAR()

        Catch ex As Exception

            MessageBox.Show("Error deleting record: " & ex.Message)

        End Try

    End Sub

    Private Sub DataGridView1_CellDoubleClick(
    sender As Object,
    e As DataGridViewCellEventArgs) _
    Handles DataGridView1.CellDoubleClick

        If e.RowIndex >= 0 Then
            DeleteSelectedAR()
        End If

    End Sub

    Private Sub DataGridView1_KeyDown(
    sender As Object,
    e As KeyEventArgs) _
    Handles DataGridView1.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            DeleteSelectedAR()

        End If

    End Sub
End Class