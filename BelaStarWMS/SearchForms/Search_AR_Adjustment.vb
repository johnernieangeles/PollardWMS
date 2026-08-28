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

                Dim query As String = "SELECT " & "ACODE, " & "ASALESMAN, " & "ACODE + ' - ' + ASALESMAN AS DisplayText " & "FROM AGENT"

                Using cmd As New OleDbCommand(query, conn)

                    Dim dt As New DataTable()
                    Dim da As New OleDbDataAdapter(cmd)

                    da.Fill(dt)

                    cboAgent.DataSource = dt
                    cboAgent.DisplayMember = "DisplayText"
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
                agent = cboAgent.SelectedValue.Trim()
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

            For Each row As DataGridViewRow In DataGridView1.Rows

                If row.IsNewRow Then Continue For

                row.Cells("RC_REMARK").Tag = If(row.Cells("RC_REMARK").Value, "").ToString()

            Next

            For Each col As DataGridViewColumn In DataGridView1.Columns
                col.ReadOnly = True
            Next

            If DataGridView1.Columns.Contains("RC_REMARK") Then
                DataGridView1.Columns("RC_REMARK").ReadOnly = False
                DataGridView1.Columns("RC_REMARK").DefaultCellStyle.BackColor = Color.LightYellow
                DataGridView1.Columns("RC_REMARK").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            End If

            If DataGridView1.Columns.Contains("AR_AMOUNT") Then
                DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Format = "N2"
                DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If

            If DataGridView1.Columns.Contains("AR_BALANCE") Then
                DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Format = "N2"
                DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If

            If DataGridView1.Columns.Contains("AR_CNAME") Then
                DataGridView1.Columns("AR_CNAME").Width = 400
            End If

            DataGridView1.EnableHeadersVisualStyles = False

            With DataGridView1

                .ColumnHeadersHeight = 35
                .ColumnHeadersDefaultCellStyle.Font = New Font(.Font, FontStyle.Bold)
                .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .ColumnHeadersDefaultCellStyle.BackColor = Color.SeaGreen
                .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

                For Each col As DataGridViewColumn In .Columns

                    If col.Name <> "RC_REMARK" AndAlso
                       col.Name <> "AR_AMOUNT" AndAlso
                       col.Name <> "AR_BALANCE" Then

                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                    End If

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

                Dim deleteSql As String = "DELETE FROM AR WHERE AR_INVNO = ?"

                Using cmd As New OleDbCommand(deleteSql, conn)

                    cmd.Parameters.AddWithValue("@AR_INVNO", arCode)

                    If cmd.ExecuteNonQuery() > 0 Then

                        SaveLog(
                            "DELETE",
                            gUsersId,
                            gUserName,
                            "Deleted AR_INVNO. " & arCode)

                    End If

                End Using

            End Using

            MessageBox.Show("Record deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

            LoadAR()

        Catch ex As Exception

            MessageBox.Show("Error deleting record: " & ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub SaveLog(logType As String,
                    userID As Integer,
                    userName As String,
                    description As String)

        Try

            Using conn As New OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;" + My.Settings.AuditTrailConnection.ToString)

                conn.Open()

                Dim sql As String =
                "INSERT INTO AR_Adjustment_Logs " &
                "(LogsType, UserID, UserName, Description, LogDate) " &
                "VALUES (?, ?, ?, ?, ?)"

                Using cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@LogsType", logType)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    cmd.Parameters.AddWithValue("@UserName", userName)
                    cmd.Parameters.AddWithValue("@Description", description)
                    cmd.Parameters.AddWithValue("@LogDate", DateTime.Now)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        End Try

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Menu_Form.Load_MDI(DashBoard)
    End Sub

    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown

        If e.KeyCode = Keys.Delete Then

            e.SuppressKeyPress = True
            DeleteSelectedAR()

        End If

    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object,
                                          e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick

        If e.RowIndex >= 0 AndAlso
           DataGridView1.Columns(e.ColumnIndex).Name = "RC_REMARK" Then

            DataGridView1.BeginEdit(True)

        End If

    End Sub

    Private Sub DataGridView1_EditingControlShowing(sender As Object,
                                                e As DataGridViewEditingControlShowingEventArgs) _
                                                Handles DataGridView1.EditingControlShowing

        If DataGridView1.CurrentCell Is Nothing Then Exit Sub

        If DataGridView1.CurrentCell.OwningColumn.Name = "RC_REMARK" Then

            Dim tb As TextBox = TryCast(e.Control, TextBox)

            If tb IsNot Nothing Then
                RemoveHandler tb.KeyDown, AddressOf Remark_KeyDown
                AddHandler tb.KeyDown, AddressOf Remark_KeyDown
            End If

        End If

    End Sub


    Private Sub Remark_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.F1 Then

            Try

                DataGridView1.EndEdit()

                SaveAllRemarks()

                e.SuppressKeyPress = True
                e.Handled = True

            Catch ex As Exception

                MessageBox.Show(ex.Message)

            End Try

        End If

    End Sub

    'Private Sub SaveAllRemarks()

    '    Dim result As DialogResult = MessageBox.Show(
    '        "Do you want to save all remarks?",
    '        "Confirm Save",
    '        MessageBoxButtons.YesNo,
    '        MessageBoxIcon.Question)

    '    If result = DialogResult.No Then Exit Sub

    '    Try

    '        Using conn As New OleDbConnection(My.Settings.ConnString)

    '            conn.Open()

    '            Dim trans As OleDbTransaction = conn.BeginTransaction()

    '            Try

    '                Dim sql As String =
    '                    "UPDATE AR SET RC_REMARK=? WHERE AR_INVNO=?"

    '                Using cmd As New OleDbCommand(sql, conn, trans)

    '                    cmd.Parameters.Add("@Remark", OleDbType.VarChar)
    '                    cmd.Parameters.Add("@InvNo", OleDbType.VarChar)

    '                    Dim updated As Integer = 0

    '                    For Each row As DataGridViewRow In DataGridView1.Rows

    '                        If row.IsNewRow Then Continue For

    '                        Dim arInv As String =
    '                            row.Cells("AR_INVNO").Value.ToString()

    '                        Dim remark As String = ""

    '                        If row.Cells("RC_REMARK").Value IsNot Nothing Then
    '                            remark = row.Cells("RC_REMARK").Value.ToString().Trim()
    '                        End If

    '                        cmd.Parameters(0).Value = remark
    '                        cmd.Parameters(1).Value = arInv

    '                        updated += cmd.ExecuteNonQuery()

    '                    Next

    '                End Using

    '                trans.Commit()

    '                MessageBox.Show(" remarks saved successfully.",
    '                                "Success",
    '                                MessageBoxButtons.OK,
    '                                MessageBoxIcon.Information)

    '            Catch ex As Exception

    '                trans.Rollback()

    '                Throw

    '            End Try

    '        End Using

    '    Catch ex As Exception

    '        MessageBox.Show(ex.Message,
    '                        "Error",
    '                        MessageBoxButtons.OK,
    '                        MessageBoxIcon.Error)

    '    End Try

    'End Sub

    Private Sub SaveAllRemarks()

        Dim result As DialogResult = MessageBox.Show(
            "Do you want to save all remarks?",
            "Confirm Save",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.No Then Exit Sub

        Try

            Using conn As New OleDbConnection(My.Settings.ConnString)

                conn.Open()

                Dim trans As OleDbTransaction = conn.BeginTransaction()

                Try

                    Dim sql As String =
                        "UPDATE AR SET RC_REMARK=? WHERE AR_INVNO=?"

                    Using cmd As New OleDbCommand(sql, conn, trans)

                        cmd.Parameters.Add("@Remark", OleDbType.VarChar)
                        cmd.Parameters.Add("@InvNo", OleDbType.VarChar)

                        Dim updated As Integer = 0

                        For Each row As DataGridViewRow In DataGridView1.Rows

                            If row.IsNewRow Then Continue For

                            Dim arInv As String = row.Cells("AR_INVNO").Value.ToString()

                            Dim remark As String = If(row.Cells("RC_REMARK").Value, "").ToString().Trim()

                            Dim oldRemark As String = If(row.Cells("RC_REMARK").Tag, "").ToString()

                            If remark = oldRemark Then Continue For

                            cmd.Parameters(0).Value = remark
                            cmd.Parameters(1).Value = arInv

                            Dim affected As Integer = cmd.ExecuteNonQuery()

                            If affected > 0 Then

                                updated += affected

                                SaveLog(
                                    "UPDATE",
                                    gUsersId,
                                    gUserName,
                                    "Updated AR_INVNO. " & arInv &
                                    " (Remark: " & oldRemark & " To: " & remark & ")")

                                row.Cells("RC_REMARK").Tag = remark

                            End If

                        Next

                    End Using

                    trans.Commit()

                    MessageBox.Show(" remarks saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception

                    trans.Rollback()
                    Throw

                End Try

            End Using

        Catch ex As Exception

            MessageBox.Show(ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub

    'Private Sub LoadAR()

    '    Try

    '        Dim dt As New DataTable()
    '        Dim agent As String = ""

    '        If cboAgent.SelectedIndex <> -1 Then
    '            agent = cboAgent.SelectedValue.Trim()
    '        End If

    '        Using conn As New OleDbConnection(My.Settings.ConnString)

    '            Using cmd As New OleDbCommand("sp_Select_AR", conn)

    '                cmd.CommandType = CommandType.StoredProcedure

    '                cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date)
    '                cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date)
    '                cmd.Parameters.AddWithValue("@Agent", agent)

    '                Dim da As New OleDbDataAdapter(cmd)
    '                da.Fill(dt)

    '            End Using

    '        End Using

    '        DataGridView1.AutoGenerateColumns = True
    '        DataGridView1.DataSource = dt

    '        For Each col As DataGridViewColumn In DataGridView1.Columns
    '            col.ReadOnly = True
    '        Next

    '        If DataGridView1.Columns.Contains("RC_REMARK") Then
    '            DataGridView1.Columns("RC_REMARK").ReadOnly = False
    '            DataGridView1.Columns("RC_REMARK").DefaultCellStyle.BackColor = Color.LightYellow
    '            DataGridView1.Columns("RC_REMARK").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
    '        End If

    '        If DataGridView1.Columns.Contains("AR_AMOUNT") Then
    '            DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Format = "N2"
    '            DataGridView1.Columns("AR_AMOUNT").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    '        End If

    '        If DataGridView1.Columns.Contains("AR_BALANCE") Then
    '            DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Format = "N2"
    '            DataGridView1.Columns("AR_BALANCE").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    '        End If

    '        If DataGridView1.Columns.Contains("AR_CNAME") Then
    '            DataGridView1.Columns("AR_CNAME").Width = 400
    '        End If

    '        DataGridView1.EnableHeadersVisualStyles = False

    '        With DataGridView1

    '            .ColumnHeadersHeight = 35
    '            .ColumnHeadersDefaultCellStyle.Font = New Font(.Font, FontStyle.Bold)
    '            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    '            .ColumnHeadersDefaultCellStyle.BackColor = Color.SeaGreen
    '            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

    '            For Each col As DataGridViewColumn In .Columns

    '                If col.Name <> "RC_REMARK" Then
    '                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    '                End If

    '            Next

    '            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
    '            .MultiSelect = False
    '            .DefaultCellStyle.SelectionBackColor = Color.Gold
    '            .DefaultCellStyle.SelectionForeColor = Color.Black

    '            .AllowUserToAddRows = False

    '        End With

    '        If DataGridView1.Rows.Count > 0 Then

    '            DataGridView1.ClearSelection()
    '            DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)
    '            DataGridView1.Rows(0).Selected = True
    '            DataGridView1.Focus()

    '        End If

    '    Catch ex As Exception

    '        MessageBox.Show("Error loading AR: " & ex.Message,
    '                    "Error",
    '                    MessageBoxButtons.OK,
    '                    MessageBoxIcon.Error)

    '    End Try

    'End Sub

End Class