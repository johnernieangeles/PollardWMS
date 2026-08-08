Imports System.Data.SqlClient

Public Class Restore_DB
    Dim conn As New SqlConnection("Persist Security Info=FalSe;Data Source=BelaStarWMS;Initial Catalog=master;User ID=aerrbusers;Password=aerrb;TrustServerCertificate=True")
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Dim dlg As OpenFileDialog = New OpenFileDialog
        dlg.Filter = "SQL SERVER BACKUP FILE|*.bak"
        dlg.Title = "RESTORE DATABA"
        If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtLocation.Text = dlg.FileName
        End If
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click

        If String.IsNullOrWhiteSpace(txtLocation.Text) Then
            MessageBox.Show("Please select a backup file before proceeding.",
                        "Restore Database",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            txtLocation.Focus()
            Exit Sub
        End If

        Dim backupFile As String = txtLocation.Text.Trim()

        Try

            '=========================================================
            ' CONNECT TO MASTER DATABASE
            '=========================================================
            Dim csb As New SqlConnectionStringBuilder(conn.ConnectionString)
            csb.InitialCatalog = "master"

            Using restoreConn As New SqlConnection(csb.ConnectionString)

                restoreConn.Open()

                '=========================================================
                ' GET DATABASE NAME FROM BACKUP
                '=========================================================
                Dim dtHeader As New DataTable()

                Dim backupPathSql As String =
                backupFile.Replace("'", "''")

                Using cmdHeader As New SqlCommand(
                "RESTORE HEADERONLY FROM DISK = N'" & backupPathSql & "'",
                restoreConn)

                    cmdHeader.CommandTimeout = 0

                    Using da As New SqlDataAdapter(cmdHeader)
                        da.Fill(dtHeader)
                    End Using

                End Using

                If dtHeader.Rows.Count = 0 Then
                    MessageBox.Show(
                    "The selected backup file is invalid.",
                    "Restore Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim dbName As String =
                dtHeader.Rows(0)("DatabaseName").ToString()

                '=========================================================
                ' CONFIRM RESTORE
                '=========================================================
                Dim result As DialogResult =
                MessageBox.Show(
                    "Are you sure you want to restore the database '" &
                    dbName & "'?" &
                    vbCrLf & vbCrLf &
                    "This operation will overwrite the existing database " &
                    "and cannot be undone.",
                    "Confirm Restore",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

                If result = DialogResult.No Then
                    Exit Sub
                End If

                '=========================================================
                ' GET LOGICAL FILE NAMES FROM BACKUP
                '=========================================================
                Dim dtFiles As New DataTable()

                Using cmdFileList As New SqlCommand(
                "RESTORE FILELISTONLY FROM DISK = N'" &
                backupPathSql & "'",
                restoreConn)

                    cmdFileList.CommandTimeout = 0

                    Using da As New SqlDataAdapter(cmdFileList)
                        da.Fill(dtFiles)
                    End Using

                End Using

                If dtFiles.Rows.Count = 0 Then
                    MessageBox.Show(
                    "Unable to read the database files from the backup.",
                    "Restore Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
                    Exit Sub
                End If

                '=========================================================
                ' GET SQL SERVER DEFAULT DATA / LOG PATH
                '=========================================================
                Dim dataPath As String = ""
                Dim logPath As String = ""

                Using cmdPath As New SqlCommand(
                "SELECT " &
                "SERVERPROPERTY('InstanceDefaultDataPath') AS DataPath, " &
                "SERVERPROPERTY('InstanceDefaultLogPath') AS LogPath",
                restoreConn)

                    Using reader As SqlDataReader = cmdPath.ExecuteReader()

                        If reader.Read() Then
                            dataPath = reader("DataPath").ToString()
                            logPath = reader("LogPath").ToString()
                        End If

                    End Using

                End Using

                If String.IsNullOrWhiteSpace(dataPath) Then
                    Throw New Exception(
                    "Unable to determine the SQL Server DATA folder.")
                End If

                If String.IsNullOrWhiteSpace(logPath) Then
                    logPath = dataPath
                End If

                '=========================================================
                ' BUILD RESTORE COMMAND
                '=========================================================
                Dim sql As New Text.StringBuilder()

                ' Check if database already exists
                sql.AppendLine(
                "IF DB_ID(N'" & dbName.Replace("'", "''") & "') IS NOT NULL")
                sql.AppendLine("BEGIN")
                sql.AppendLine(
                "    ALTER DATABASE [" &
                dbName.Replace("]", "]]") &
                "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;")
                sql.AppendLine("END")

                sql.AppendLine()

                sql.AppendLine(
                "RESTORE DATABASE [" &
                dbName.Replace("]", "]]") &
                "]")

                sql.AppendLine(
                "FROM DISK = N'" &
                backupPathSql &
                "'")

                sql.AppendLine("WITH")

                '=========================================================
                ' ADD MOVE FOR EVERY DATABASE FILE
                '=========================================================
                Dim moveStatements As New List(Of String)

                For Each row As DataRow In dtFiles.Rows

                    Dim logicalName As String =
                    row("LogicalName").ToString()

                    Dim fileType As String =
                    row("Type").ToString()

                    Dim physicalName As String =
                    System.IO.Path.GetFileName(
                        row("PhysicalName").ToString())

                    Dim destinationPath As String

                    If fileType = "L" Then
                        destinationPath =
                        System.IO.Path.Combine(logPath, physicalName)
                    Else
                        destinationPath =
                        System.IO.Path.Combine(dataPath, physicalName)
                    End If

                    Dim moveStatement As String =
                    "    MOVE N'" &
                    logicalName.Replace("'", "''") &
                    "' TO N'" &
                    destinationPath.Replace("'", "''") &
                    "'"

                    moveStatements.Add(moveStatement)

                Next

                sql.AppendLine(
                String.Join("," & Environment.NewLine,
                            moveStatements))

                sql.AppendLine(",")
                sql.AppendLine("    REPLACE,")
                sql.AppendLine("    RECOVERY;")

                '=========================================================
                ' SET DATABASE BACK TO MULTI USER
                '=========================================================
                sql.AppendLine()

                sql.AppendLine(
                "ALTER DATABASE [" &
                dbName.Replace("]", "]]") &
                "] SET MULTI_USER;")

                '=========================================================
                ' EXECUTE RESTORE
                '=========================================================
                Using cmdRestore As New SqlCommand(
                sql.ToString(),
                restoreConn)

                    cmdRestore.CommandTimeout = 0
                    cmdRestore.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show(
            "The database '" & "BelaStar2" & "' was restored successfully.",
            "Restore Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

            txtLocation.Clear()

        Catch ex As Exception

            MessageBox.Show(
            "Restore failed." &
            vbCrLf & vbCrLf &
            ex.Message,
            "Restore Database",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        End Try

    End Sub
End Class