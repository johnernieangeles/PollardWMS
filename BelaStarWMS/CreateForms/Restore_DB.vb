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
        Dim dbName As String = ""

        Try

            '=========================================================
            ' CONNECT TO MASTER
            '=========================================================
            Dim csb As New SqlConnectionStringBuilder(conn.ConnectionString)
            csb.InitialCatalog = "master"

            Using restoreConn As New SqlConnection(csb.ConnectionString)

                restoreConn.Open()

                '=========================================================
                ' GET DATABASE NAME FROM BACKUP
                '=========================================================
                Dim dtHeader As New DataTable()

                Dim escapedBackupPath As String =
                    backupFile.Replace("'", "''")

                Using cmd As New SqlCommand(
                    "RESTORE HEADERONLY FROM DISK = N'" &
                    escapedBackupPath & "'",
                    restoreConn)

                    cmd.CommandTimeout = 0

                    Using da As New SqlDataAdapter(cmd)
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

                dbName = dtHeader.Rows(0)("DatabaseName").ToString().Trim()

                If String.IsNullOrWhiteSpace(dbName) Then
                    MessageBox.Show(
                        "The backup does not contain a valid database name.",
                        "Restore Database",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                    Exit Sub
                End If

                '=========================================================
                ' CONFIRM
                '=========================================================
                Dim result As DialogResult =
                    MessageBox.Show(
                        "Are you sure you want to restore the database '" &
                        dbName & "'?" &
                        vbCrLf & vbCrLf &
                        "The existing database will be overwritten.",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning)

                If result = DialogResult.No Then
                    Exit Sub
                End If

                '=========================================================
                ' GET FILE INFORMATION FROM BACKUP
                '=========================================================
                Dim dtFiles As New DataTable()

                Using cmd As New SqlCommand(
                    "RESTORE FILELISTONLY FROM DISK = N'" &
                    escapedBackupPath & "'",
                    restoreConn)

                    cmd.CommandTimeout = 0

                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dtFiles)
                    End Using

                End Using

                If dtFiles.Rows.Count = 0 Then
                    Throw New Exception(
                        "No database files were found in the backup.")
                End If

                '=========================================================
                ' GET CURRENT SQL SERVER DATA / LOG PATH
                '=========================================================
                Dim dataPath As String = ""
                Dim logPath As String = ""

                Using cmd As New SqlCommand(
                    "SELECT " &
                    "CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(500)) AS DataPath, " &
                    "CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS nvarchar(500)) AS LogPath",
                    restoreConn)

                    Using reader As SqlDataReader = cmd.ExecuteReader()

                        If reader.Read() Then

                            If Not IsDBNull(reader("DataPath")) Then
                                dataPath = reader("DataPath").ToString()
                            End If

                            If Not IsDBNull(reader("LogPath")) Then
                                logPath = reader("LogPath").ToString()
                            End If

                        End If

                    End Using

                End Using

                If String.IsNullOrWhiteSpace(dataPath) Then
                    Throw New Exception(
                        "SQL Server DATA path could not be determined.")
                End If

                If String.IsNullOrWhiteSpace(logPath) Then
                    logPath = dataPath
                End If

                '=========================================================
                ' BUILD MOVE COMMANDS
                '=========================================================
                Dim moveList As New List(Of String)

                For Each row As DataRow In dtFiles.Rows

                    Dim logicalName As String =
                        row("LogicalName").ToString().Trim()

                    Dim physicalName As String =
                        row("PhysicalName").ToString().Trim()

                    Dim fileType As String =
                        row("Type").ToString().Trim()

                    If String.IsNullOrWhiteSpace(logicalName) Then
                        Throw New Exception(
                            "A database file in the backup has an empty LogicalName.")
                    End If

                    Dim fileName As String =
                        IO.Path.GetFileName(physicalName)

                    If String.IsNullOrWhiteSpace(fileName) Then
                        Throw New Exception(
                            "A database file in the backup has an invalid physical file name.")
                    End If

                    Dim destination As String

                    If fileType = "L" Then
                        destination = IO.Path.Combine(logPath, fileName)
                    Else
                        destination = IO.Path.Combine(dataPath, fileName)
                    End If

                    moveList.Add(
                        "MOVE N'" &
                        logicalName.Replace("'", "''") &
                        "' TO N'" &
                        destination.Replace("'", "''") &
                        "'"
                    )

                Next

                If moveList.Count = 0 Then
                    Throw New Exception(
                        "No valid database files were found in the backup.")
                End If

                '=========================================================
                ' DATABASE NAME SAFE FOR [DATABASE]
                '=========================================================
                Dim safeDbName As String =
                    dbName.Replace("]", "]]")

                '=========================================================
                ' SET SINGLE USER IF DATABASE EXISTS
                '=========================================================
                Dim sql As New Text.StringBuilder()

                sql.AppendLine(
                    "IF DB_ID(N'" &
                    dbName.Replace("'", "''") &
                    "') IS NOT NULL")

                sql.AppendLine("BEGIN")

                sql.AppendLine(
                    "    ALTER DATABASE [" &
                    safeDbName &
                    "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;")

                sql.AppendLine("END;")

                sql.AppendLine()

                '=========================================================
                ' RESTORE
                '=========================================================
                sql.AppendLine(
                    "RESTORE DATABASE [" &
                    safeDbName &
                    "]")

                sql.AppendLine(
                    "FROM DISK = N'" &
                    escapedBackupPath &
                    "'")

                sql.AppendLine("WITH")

                ' Add MOVE statements
                For i As Integer = 0 To moveList.Count - 1

                    If i < moveList.Count - 1 Then
                        sql.AppendLine(
                            "    " & moveList(i) & ",")
                    Else
                        sql.AppendLine(
                            "    " & moveList(i) & ",")
                    End If

                Next

                sql.AppendLine("    REPLACE,")
                sql.AppendLine("    RECOVERY;")

                sql.AppendLine()

                '=========================================================
                ' SET MULTI USER
                '=========================================================
                sql.AppendLine(
                    "IF DB_ID(N'" &
                    dbName.Replace("'", "''") &
                    "') IS NOT NULL")

                sql.AppendLine("BEGIN")

                sql.AppendLine(
                    "    ALTER DATABASE [" &
                    safeDbName &
                    "] SET MULTI_USER;")

                sql.AppendLine("END;")

                '=========================================================
                ' EXECUTE
                '=========================================================
                Using cmdRestore As New SqlCommand(
                    sql.ToString(),
                    restoreConn)

                    cmdRestore.CommandTimeout = 0

                    cmdRestore.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show(
                "The database '" & dbName &
                "' was restored successfully.",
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