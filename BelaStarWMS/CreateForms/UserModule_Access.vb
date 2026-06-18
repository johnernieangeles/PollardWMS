Imports System.Data.OleDb

Public Class UserModule_Access
    Public Property UserCode As Integer
    Private Sub UserModule_Access_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Objuser As New DB_Class

        Objuser.Load_to_combo(cboxUserSync, "SELECT UserID , CONCAT(USERS.UserFname, ' ', USERS.UserMname, ' ', USERS.UserLname) as 'FullName' FROM USERS
        WHERE UserID <> " & UserCode & " AND isActive = 1")
        LoadUsersModuleSelection()
        LoadUsersModuleAccess()
    End Sub

    Private Sub LoadUsersModuleSelection()
        Try
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT UsersModuleId, UsersModuleName FROM  USERMODULE
	        WHERE    (UsersModuleId NOT IN
            (SELECT     UsersModuleId FROM USERMODULE_ACCESS AS USERMODULE_ACCESS_1	WHERE (UsersId IN (" & UserCode & " ))))
            ORDER BY UsersModuleName", CommandType.Text)
            dgvUsersModuleSelection.DataSource = dt

            With dgvUsersModuleSelection
                For i As Integer = 0 To .ColumnCount - 1
                    Select Case .Columns(i).Name.ToString
                        Case "UsersModuleId"
                            .Columns(i).Visible = False
                        Case Else
                            .Columns(i).Visible = True
                    End Select
                Next
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub LoadUsersModuleAccess()
        Try
            Dim con As New DB_Class
            Dim dt As DataTable = con.ExecuteReader("SELECT USERMODULE.UsersModuleId, USERMODULE.UsersModuleName FROM  USERMODULE_ACCESS 
			INNER JOIN USERMODULE ON USERMODULE_ACCESS.UsersModuleId = USERMODULE.UsersModuleId WHERE     
			(USERMODULE_ACCESS.UsersId = " & UserCode & ")", CommandType.Text)
            dgvUsersModuleAccess.DataSource = dt

            With dgvUsersModuleAccess
                For i As Integer = 0 To .ColumnCount - 1
                    Select Case .Columns(i).Name.ToString
                        Case "UsersModuleId"
                            .Columns(i).Visible = False
                        Case Else
                            .Columns(i).Visible = True
                    End Select
                Next
            End With
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim dtSource As DataTable = CType(dgvUsersModuleSelection.DataSource, DataTable)
            Dim dtDestination As DataTable = CType(dgvUsersModuleAccess.DataSource, DataTable)

            If dgvUsersModuleSelection.SelectedRows.Count > 0 Then

                Dim dgvRow As DataGridViewRow = dgvUsersModuleSelection.SelectedRows(0)

                'Add to destination
                Dim newRow As DataRow = dtDestination.NewRow()
                newRow(0) = dgvRow.Cells(0).Value
                newRow(1) = dgvRow.Cells(1).Value
                AddAccess(newRow(0), UserCode)
                dtDestination.Rows.Add(newRow)

                'Remove from source
                dtSource.Rows.RemoveAt(dgvRow.Index)

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try


            Dim dtSource As DataTable = CType(dgvUsersModuleAccess.DataSource, DataTable)
            Dim dtDestination As DataTable = CType(dgvUsersModuleSelection.DataSource, DataTable)

            If dgvUsersModuleAccess.SelectedRows.Count > 0 Then

                Dim dgvRow As DataGridViewRow = dgvUsersModuleAccess.SelectedRows(0)

                'Add to destination
                Dim newRow As DataRow = dtDestination.NewRow()
                newRow(0) = dgvRow.Cells(0).Value
                newRow(1) = dgvRow.Cells(1).Value
                RemoveAccess(newRow(0), UserCode)
                dtDestination.Rows.Add(newRow)

                'Remove from source
                dtSource.Rows.RemoveAt(dgvRow.Index)

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub btnAddAll_Click(sender As Object, e As EventArgs) Handles btnAddAll.Click
        Try
            Dim dtSource As DataTable = CType(dgvUsersModuleSelection.DataSource, DataTable)
            Dim dtDest As DataTable = CType(dgvUsersModuleAccess.DataSource, DataTable)

            For i As Integer = dtSource.Rows.Count - 1 To 0 Step -1
                AddAccess(dtSource.Rows(i)(0), UserCode)
                Dim newRow As DataRow = dtDest.NewRow()
                newRow.ItemArray = dtSource.Rows(i).ItemArray.Clone()

                dtDest.Rows.Add(newRow)

                dtSource.Rows(i).Delete()

            Next

            dtSource.AcceptChanges()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub btnRemoveAll_Click(sender As Object, e As EventArgs) Handles btnRemoveAll.Click
        Try

            Dim dtSource As DataTable = CType(dgvUsersModuleAccess.DataSource, DataTable)
            Dim dtDest As DataTable = CType(dgvUsersModuleSelection.DataSource, DataTable)

            For i As Integer = dtSource.Rows.Count - 1 To 0 Step -1
                RemoveAccess(dtSource.Rows(i)(0), UserCode)
                Dim newRow As DataRow = dtDest.NewRow()
                newRow.ItemArray = dtSource.Rows(i).ItemArray.Clone()

                dtDest.Rows.Add(newRow)

                dtSource.Rows(i).Delete()

            Next

            dtSource.AcceptChanges()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub AddAccess(UserModuleID As Integer, UserID As Integer)
        Dim con As New DB_Class
        Dim sql As String = "INSERT INTO USERMODULE_ACCESS " &
                                "(UsersModuleId, UsersId) " &
                                "VALUES (?, ?)"
        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@UserModuleID", UserModuleID),
            New OleDbParameter("@UsersId", UserID)}

        con.ExecuteNonQuery(sql, CommandType.Text, params)
        Dim objUserLogs As New User_Logs
        objUserLogs.InsertUserAccess_Logs(UserID, UserModuleID, gUsersId, "ADD")
    End Sub

    Private Sub RemoveAccess(UserModuleID As Integer, UserID As Integer)
        Dim con As New DB_Class
        Dim sql As String = "DELETE USERMODULE_ACCESS WHERE UsersId = ? AND UsersModuleId = ?"
        Dim params As New List(Of OleDbParameter) From {
            New OleDbParameter("@UsersId", UserID),
            New OleDbParameter("@UserModuleID", UserModuleID)}

        con.ExecuteNonQuery(sql, CommandType.Text, params)
        Dim objUserLogs As New User_Logs
        objUserLogs.InsertUserAccess_Logs(UserID, UserModuleID, gUsersId, "REMOVE")
    End Sub

    Private Sub btnsync_Click(sender As Object, e As EventArgs) Handles btnsync.Click
        Dim User As New User_Class
        Dim ModuleName As String = "COPY USER ACCESS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        End If

        If cboxUserSync.SelectedIndex = -1 Then
            MessageBox.Show("Please select a reference user to copy access from.", "Reference User Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim UserSync As Integer = cboxUserSync.SelectedValue
        Dim con As New DB_Class
        Dim sql As String = "DECLARE @module int
	DECLARE Ref_Module CURSOR 
	FOR SELECT UsersModuleId FROM USERMODULE_ACCESS WHERE UsersId = " & UserSync & ";

	OPEN Ref_Module
	FETCH Ref_Module INTO @module

		WHILE @@FETCH_STATUS = 0
		BEGIN
			IF NOT EXISTS (SELECT * FROM USERMODULE_ACCESS WHERE UsersId = " & UserCode & " AND UsersModuleId = @module)
				INSERT INTO USERMODULE_ACCESS(UsersId, UsersModuleId)
				VALUES (" & UserCode & ", @module)

			FETCH Ref_Module INTO @module
		END

	CLOSE Ref_Module;
	DEALLOCATE Ref_Module;"

        con.ExecuteNonQuery(sql, CommandType.Text)

        MessageBox.Show("Access permissions have been synchronized successfully.", "Synchronization Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadUsersModuleSelection()
        LoadUsersModuleAccess()
    End Sub
End Class