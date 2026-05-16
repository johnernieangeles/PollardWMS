<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateDiscount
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
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnCancel = New Krypton.Toolkit.KryptonButton()
        Me.btnSave = New Krypton.Toolkit.KryptonButton()
        Me.txtClassname = New System.Windows.Forms.TextBox()
        Me.txtClass = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtDiscount)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.txtClassname)
        Me.GroupBox1.Controls.Add(Me.txtClass)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(379, 176)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Discount"
        '
        'txtDiscount
        '
        Me.txtDiscount.Location = New System.Drawing.Point(117, 102)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(242, 23)
        Me.txtDiscount.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(11, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 20)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "DISCOUNT"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(280, 131)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 32)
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
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(193, 131)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(79, 32)
        Me.btnSave.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSave.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnSave.StateNormal.Border.Rounding = 20.0!
        Me.btnSave.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSave.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSave.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSave.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSave.StatePressed.Border.Rounding = 15.0!
        Me.btnSave.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSave.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSave.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSave.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSave.StateTracking.Border.Rounding = 15.0!
        Me.btnSave.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSave.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSave.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.TabIndex = 12
        Me.btnSave.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnSave.Values.Text = "Add"
        '
        'txtClassname
        '
        Me.txtClassname.Location = New System.Drawing.Point(117, 69)
        Me.txtClassname.Name = "txtClassname"
        Me.txtClassname.Size = New System.Drawing.Size(242, 23)
        Me.txtClassname.TabIndex = 5
        '
        'txtClass
        '
        Me.txtClass.Location = New System.Drawing.Point(117, 36)
        Me.txtClass.Name = "txtClass"
        Me.txtClass.Size = New System.Drawing.Size(241, 23)
        Me.txtClass.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(11, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(98, 20)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "CLASSNAME"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "CLASS"
        '
        'CreateDiscount
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(399, 197)
        Me.Controls.Add(Me.GroupBox1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateDiscount"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreateDiscount"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCancel As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnSave As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtClassname As TextBox
    Friend WithEvents txtClass As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
