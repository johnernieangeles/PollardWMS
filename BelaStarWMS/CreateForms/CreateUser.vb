Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Public Class CreateUser
    Public Property isNewUser As Boolean
    Public Property UserCode As Integer
    Private Sub CreateUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not isNewUser Then
            Dim User As New User_Class
            Dim dt As DataTable = User.Load_Selected_User(UserCode)
            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    txtUserID.Text = row("UserID")
                    txtUsername.Text = row("UserName")
                    txtFName.Text = row("UserFname")
                    txtMName.Text = row("UserMname")
                    txtLName.Text = row("UserLname")
                    CbActive.Checked = Convert.ToBoolean(row("isActive"))
                Next
            End If
        Else
            txtUserID.Enabled = False
            KryptonButton1.Visible = False
            'CbActive.Enabled = False
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim User As New User_Class
        Dim ModuleName As String = "USER ACCOUNT MANAGEMENT"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        End If

        If Trim(txtUsername.Text) = "" Then
            MessageBox.Show("Please enter your Username.", "Username Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        ElseIf Trim(txtFName.Text) = "" Then
            MessageBox.Show("Please enter your First Name.", "First Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFName.Focus()
            Exit Sub
        ElseIf Trim(txtLName.Text) = "" Then
            MessageBox.Show("Please enter your Last Name.", "Last Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLName.Focus()
            Exit Sub
        End If
        If isNewUser Then
            If User.CheckUsername_Availablity(Trim(txtUsername.Text)) Then
                MessageBox.Show("The username already exists. Please choose a different username.", "Username Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUsername.Focus()
                Exit Sub
            ElseIf txtPassword.Text = "" Then
                MessageBox.Show("Please enter your Password.", "Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Exit Sub
            End If
        End If

        If MessageBox.Show("All entries are correct. Continue saving?", "USER", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        If User.SaveUser(
            txtUsername.Text.Trim,
            txtPassword.Text,
            txtLName.Text.Trim,
            txtFName.Text.Trim,
            txtMName.Text.Trim,
            gUsersId,
            CbActive.Checked,
            isNewUser,
            UserCode) Then

            MessageBox.Show("User successfully saved.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
            Dim objUserLogs As New User_Logs
            objUserLogs.InsertUser_Logs(IIf(isNewUser, "ENROLL", "UPDATE"), txtUsername.Text.Trim, User.HashMD5(txtPassword.Text), txtLName.Text.Trim, txtFName.Text.Trim, txtMName.Text.Trim, CbActive.Checked, gUsersId)

            Search_User.LoadUser()
            Me.Close()
            Me.Dispose()
        End If
    End Sub

    Private Sub btnSHOW_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar

        If txtPassword.UseSystemPasswordChar Then
            btnShow.Text = "SHOW"
        Else
            btnShow.Text = "HIDE"
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        If MessageBox.Show("Are you sure you want to cancel? Any unsaved changes will be lost.", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub
        Me.Close()
        Me.Dispose()
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Dim User As New User_Class
        Dim ModuleName As String = "USER MODULE ACCESS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        End If
        With UserModule_Access
            .UserCode = UserCode
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub
End Class