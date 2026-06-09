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
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim User As New User_Class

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

        If isNewUser And User.CheckUsername_Availablity(Trim(txtUsername.Text)) Then
            MessageBox.Show("The username already exists. Please choose a different username.", "Username Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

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

            Me.Close()

        End If
    End Sub

    Private Sub btnSHOW_Click(sender As Object, e As EventArgs) Handles btnSHOW.Click
        If txtPassword.UseSystemPasswordChar Then
            txtPassword.PasswordChar = "*"c
            txtPassword.UseSystemPasswordChar = False
            btnSHOW.Text = "HIDE"
        Else
            txtPassword.PasswordChar = ControlChars.NullChar
            txtPassword.UseSystemPasswordChar = True
            btnSHOW.Text = "SHOW"
        End If
    End Sub
End Class