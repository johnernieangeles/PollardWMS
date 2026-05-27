<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateRoute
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnCancel = New Krypton.Toolkit.KryptonButton()
        Me.btnsave = New Krypton.Toolkit.KryptonButton()
        Me.txtRoutename = New System.Windows.Forms.TextBox()
        Me.txtRouteCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnDelete = New Krypton.Toolkit.KryptonButton()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.btnsave)
        Me.GroupBox1.Controls.Add(Me.txtRoutename)
        Me.GroupBox1.Controls.Add(Me.txtRouteCode)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(13, 12)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(505, 182)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Route"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(373, 135)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(105, 39)
        Me.btnCancel.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnCancel.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnCancel.StateNormal.Border.Rounding = 20.0!
        Me.btnCancel.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnCancel.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnCancel.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnCancel.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnCancel.StatePressed.Border.Rounding = 15.0!
        Me.btnCancel.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnCancel.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnCancel.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnCancel.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnCancel.StateTracking.Border.Rounding = 15.0!
        Me.btnCancel.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnCancel.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnCancel.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.TabIndex = 13
        Me.btnCancel.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnCancel.Values.Text = "Cancel"
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(260, 135)
        Me.btnsave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(105, 39)
        Me.btnsave.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnsave.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnsave.StateNormal.Border.Rounding = 20.0!
        Me.btnsave.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnsave.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnsave.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnsave.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnsave.StatePressed.Border.Rounding = 15.0!
        Me.btnsave.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnsave.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnsave.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnsave.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnsave.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnsave.StateTracking.Border.Rounding = 15.0!
        Me.btnsave.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnsave.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnsave.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.TabIndex = 12
        Me.btnsave.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnsave.Values.Text = "Add"
        '
        'txtRoutename
        '
        Me.txtRoutename.Location = New System.Drawing.Point(177, 85)
        Me.txtRoutename.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRoutename.Name = "txtRoutename"
        Me.txtRoutename.Size = New System.Drawing.Size(300, 27)
        Me.txtRoutename.TabIndex = 5
        '
        'txtRouteCode
        '
        Me.txtRouteCode.Location = New System.Drawing.Point(177, 44)
        Me.txtRouteCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRouteCode.MaxLength = 3
        Me.txtRouteCode.Name = "txtRouteCode"
        Me.txtRouteCode.Size = New System.Drawing.Size(299, 27)
        Me.txtRouteCode.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 84)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(145, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "ROUTE__NAME"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 44)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 25)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "ROUTE_CODE"
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(8, 135)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(105, 39)
        Me.btnDelete.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnDelete.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnDelete.StateNormal.Border.Rounding = 20.0!
        Me.btnDelete.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnDelete.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnDelete.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnDelete.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnDelete.StatePressed.Border.Rounding = 15.0!
        Me.btnDelete.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnDelete.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnDelete.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnDelete.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnDelete.StateTracking.Border.Rounding = 15.0!
        Me.btnDelete.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnDelete.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnDelete.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.TabIndex = 15
        Me.btnDelete.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnDelete.Values.Text = "Delete"
        '
        'CreateRoute
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(532, 209)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateRoute"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreateRoute"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnCancel As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnsave As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtRoutename As TextBox
    Friend WithEvents txtRouteCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDelete As Krypton.Toolkit.KryptonButton
End Class
