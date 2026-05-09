<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LogIn
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Panel1 = New Panel()
        KryptonButton3 = New Krypton.Toolkit.KryptonButton()
        KryptonButton1 = New Krypton.Toolkit.KryptonButton()
        txtPassword = New Krypton.Toolkit.KryptonTextBox()
        txtUsername = New Krypton.Toolkit.KryptonTextBox()
        Label3 = New Label()
        USERNAME = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(89, 104)
        Label1.Name = "Label1"
        Label1.Size = New Size(208, 38)
        Label1.TabIndex = 2
        Label1.Text = "User Login"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(KryptonButton3)
        Panel1.Controls.Add(KryptonButton1)
        Panel1.Controls.Add(txtPassword)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(USERNAME)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(437, 41)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(375, 481)
        Panel1.TabIndex = 3
        ' 
        ' KryptonButton3
        ' 
        KryptonButton3.Location = New Point(122, 360)
        KryptonButton3.Name = "KryptonButton3"
        KryptonButton3.Size = New Size(146, 29)
        KryptonButton3.StateNormal.Back.Color1 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton3.StateNormal.Back.Color2 = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        KryptonButton3.StateNormal.Border.Rounding = 20F
        KryptonButton3.StateNormal.Content.ShortText.Color1 = Color.White
        KryptonButton3.StateNormal.Content.ShortText.Color2 = Color.White
        KryptonButton3.StateNormal.Content.ShortText.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KryptonButton3.StatePressed.Back.Color1 = Color.FromArgb(CByte(22), CByte(97), CByte(102))
        KryptonButton3.StatePressed.Back.Color2 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton3.StatePressed.Border.Rounding = 15F
        KryptonButton3.StatePressed.Content.ShortText.Color1 = Color.White
        KryptonButton3.StatePressed.Content.ShortText.Color2 = Color.White
        KryptonButton3.StatePressed.Content.ShortText.Font = New Font("Arial", 12F, FontStyle.Bold)
        KryptonButton3.StateTracking.Back.Color1 = Color.FromArgb(CByte(22), CByte(97), CByte(102))
        KryptonButton3.StateTracking.Back.Color2 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton3.StateTracking.Border.Rounding = 15F
        KryptonButton3.StateTracking.Content.ShortText.Color1 = Color.White
        KryptonButton3.StateTracking.Content.ShortText.Color2 = Color.White
        KryptonButton3.StateTracking.Content.ShortText.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KryptonButton3.TabIndex = 12
        KryptonButton3.Values.DropDownArrowColor = Color.Empty
        KryptonButton3.Values.Text = "CANCEL"
        ' 
        ' KryptonButton1
        ' 
        KryptonButton1.Location = New Point(122, 323)
        KryptonButton1.Name = "KryptonButton1"
        KryptonButton1.Size = New Size(146, 29)
        KryptonButton1.StateNormal.Back.Color1 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton1.StateNormal.Back.Color2 = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        KryptonButton1.StateNormal.Border.Rounding = 20F
        KryptonButton1.StateNormal.Content.ShortText.Color1 = Color.White
        KryptonButton1.StateNormal.Content.ShortText.Color2 = Color.White
        KryptonButton1.StateNormal.Content.ShortText.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KryptonButton1.StatePressed.Back.Color1 = Color.FromArgb(CByte(22), CByte(97), CByte(102))
        KryptonButton1.StatePressed.Back.Color2 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton1.StatePressed.Border.Rounding = 15F
        KryptonButton1.StatePressed.Content.ShortText.Color1 = Color.White
        KryptonButton1.StatePressed.Content.ShortText.Color2 = Color.White
        KryptonButton1.StatePressed.Content.ShortText.Font = New Font("Arial", 12F, FontStyle.Bold)
        KryptonButton1.StateTracking.Back.Color1 = Color.FromArgb(CByte(22), CByte(97), CByte(102))
        KryptonButton1.StateTracking.Back.Color2 = Color.FromArgb(CByte(18), CByte(85), CByte(90))
        KryptonButton1.StateTracking.Border.Rounding = 15F
        KryptonButton1.StateTracking.Content.ShortText.Color1 = Color.White
        KryptonButton1.StateTracking.Content.ShortText.Color2 = Color.White
        KryptonButton1.StateTracking.Content.ShortText.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KryptonButton1.TabIndex = 11
        KryptonButton1.Values.DropDownArrowColor = Color.Empty
        KryptonButton1.Values.Text = "LOG IN"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(99, 270)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(188, 40)
        txtPassword.StateCommon.Border.Rounding = 15F
        txtPassword.StateCommon.Content.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold)
        txtPassword.TabIndex = 8
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(99, 194)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(188, 40)
        txtUsername.StateCommon.Border.Rounding = 15F
        txtUsername.StateCommon.Content.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtUsername.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Constantia", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(99, 237)
        Label3.Name = "Label3"
        Label3.Size = New Size(106, 26)
        Label3.TabIndex = 6
        Label3.Text = "Password"
        ' 
        ' USERNAME
        ' 
        USERNAME.AutoSize = True
        USERNAME.Font = New Font("Constantia", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        USERNAME.ForeColor = Color.White
        USERNAME.Location = New Point(99, 160)
        USERNAME.Name = "USERNAME"
        USERNAME.Size = New Size(113, 26)
        USERNAME.TabIndex = 5
        USERNAME.Text = "Username"
        ' 
        ' LogIn
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        'BackgroundImage = My.Resources.Resources.ChatGPT_Image_Mar_26__2026__04_52_29_PM
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(914, 564)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "LogIn"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LogIn"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents USERNAME As Label
    Friend WithEvents txtPassword As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents txtUsername As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents KryptonButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton3 As Krypton.Toolkit.KryptonButton
End Class
