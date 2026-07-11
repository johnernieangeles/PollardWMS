Imports System.Data.SqlClient

Public Class Restore_DB
    Dim conn As New SqlConnection("Persist Security Info=FalSe;Data Source=.\BelaStarWMS;Initial Catalog=master;User ID=aerrbusers;Password=aerrb;TrustServerCertificate=True")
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

        Try

            conn.Open()

            Dim dt As New DataTable()

            Using da As New SqlDataAdapter(
            "RESTORE HEADERONLY FROM DISK = '" & txtLocation.Text & "'", conn)

                da.Fill(dt)

            End Using

            If dt.Rows.Count = 0 Then
                MessageBox.Show("The selected backup file is invalid.",
                            "Restore Database",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim dbName As String = dt.Rows(0)("DatabaseName").ToString()

            Dim result As DialogResult =
            MessageBox.Show(
                "Are you sure you want to restore the database '" & dbName & "'?" &
                vbCrLf & vbCrLf &
                "This operation will overwrite the existing database and cannot be undone.",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                Exit Sub
            End If

            Dim sql As String =
            "ALTER DATABASE [" & dbName & "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;" &
            "RESTORE DATABASE [" & dbName & "] FROM DISK = '" & txtLocation.Text & "' WITH REPLACE;" &
            "ALTER DATABASE [" & dbName & "] SET MULTI_USER;"

            Using cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("The database was restored successfully.",
                        "Restore Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
            txtLocation.Text = ""

        Catch ex As Exception

            MessageBox.Show("Restore failed." & vbCrLf & ex.Message,
                        "Restore Database",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

        Finally

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub
End Class