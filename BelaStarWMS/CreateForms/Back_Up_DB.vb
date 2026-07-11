Public Class Back_Up_DB
    Dim conn As New OleDb.OleDbConnection("Provider=SQLOLEDB.1;Persist Security Info=FalSe;Data Source=.\BelaStarWMS;Initial Catalog=master;User ID=aerrbusers;Password=aerrb;TrustServerCertificate=True")
    Private Sub Back_Up_DB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDbList()
    End Sub
    Private Sub LoadDbList()
        Try

            Dim cmd As OleDb.OleDbCommand
            Dim ad As OleDb.OleDbDataAdapter
            Dim dt As New DataTable

            conn.Open()

            cmd = New OleDb.OleDbCommand
            cmd.Connection = conn
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "Select * from sysdatabases WHERE name NOT IN ('master', 'model', 'msdb', 'tempdb') order by name"
            ad = New OleDb.OleDbDataAdapter(cmd)
            ad.Fill(dt)

            cbDatabase.Items.Clear()
            With cbDatabase
                .DataSource = Nothing
                .ValueMember = dt.Columns(0).ColumnName.ToString
                .DisplayMember = dt.Columns(0).ColumnName.ToString
                .DataSource = dt
                .SelectedIndex = -1
            End With

            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            conn.Close()
        End Try

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Dim dlg As New FolderBrowserDialog
        If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtLocation.Text = dlg.SelectedPath
        End If
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        If cbDatabase.SelectedIndex = -1 Then
            MessageBox.Show("Please select a database to back up.", "Backup Database", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbDatabase.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtLocation.Text) Then
            MessageBox.Show("Please select a backup location before proceeding.", "Backup Database", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLocation.Focus()
            Exit Sub
        End If

        Try
            Dim cmd As OleDb.OleDbCommand
            conn.Open()
            cmd = New OleDb.OleDbCommand
            cmd.Connection = conn
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "BACKUP DATABASE [" + cbDatabase.SelectedValue.ToString() + "] TO DISK ='" + txtLocation.Text + "\" & cbDatabase.SelectedValue.ToString() + "-" + DateTime.Now.ToString("yyyy-MM-dd") + ".bak'"
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("The database backup was completed successfully.", "Backup Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Backup Database", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            conn.Close()
        End Try
    End Sub
End Class