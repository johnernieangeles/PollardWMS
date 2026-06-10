Public Class UserModule_Access
    Public Property UserCode As Integer
    Private Sub UserModule_Access_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
End Class