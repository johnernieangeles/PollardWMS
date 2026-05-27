<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateProductCategory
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
        Me.KryptonButton1 = New Krypton.Toolkit.KryptonButton()
        Me.KryptonButton3 = New Krypton.Toolkit.KryptonButton()
        Me.txtcatDes = New System.Windows.Forms.TextBox()
        Me.txtcatCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnDelete = New Krypton.Toolkit.KryptonButton()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Controls.Add(Me.KryptonButton1)
        Me.GroupBox1.Controls.Add(Me.KryptonButton3)
        Me.GroupBox1.Controls.Add(Me.txtcatDes)
        Me.GroupBox1.Controls.Add(Me.txtcatCode)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(13, 12)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(505, 183)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Product Category"
        '
        'KryptonButton1
        '
        Me.KryptonButton1.Location = New System.Drawing.Point(368, 133)
        Me.KryptonButton1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.KryptonButton1.Name = "KryptonButton1"
        Me.KryptonButton1.Size = New System.Drawing.Size(105, 39)
        Me.KryptonButton1.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton1.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonButton1.StateNormal.Border.Rounding = 20.0!
        Me.KryptonButton1.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton1.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton1.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton1.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.KryptonButton1.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton1.StatePressed.Border.Rounding = 15.0!
        Me.KryptonButton1.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton1.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton1.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.KryptonButton1.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.KryptonButton1.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton1.StateTracking.Border.Rounding = 15.0!
        Me.KryptonButton1.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton1.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton1.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton1.TabIndex = 13
        Me.KryptonButton1.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton1.Values.Text = "Cancel"
        '
        'KryptonButton3
        '
        Me.KryptonButton3.Location = New System.Drawing.Point(255, 133)
        Me.KryptonButton3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.KryptonButton3.Name = "KryptonButton3"
        Me.KryptonButton3.Size = New System.Drawing.Size(105, 39)
        Me.KryptonButton3.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton3.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonButton3.StateNormal.Border.Rounding = 20.0!
        Me.KryptonButton3.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton3.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton3.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton3.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.KryptonButton3.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton3.StatePressed.Border.Rounding = 15.0!
        Me.KryptonButton3.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton3.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton3.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.KryptonButton3.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.KryptonButton3.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.KryptonButton3.StateTracking.Border.Rounding = 15.0!
        Me.KryptonButton3.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.KryptonButton3.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.KryptonButton3.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton3.TabIndex = 12
        Me.KryptonButton3.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton3.Values.Text = "Add"
        '
        'txtcatDes
        '
        Me.txtcatDes.Location = New System.Drawing.Point(136, 85)
        Me.txtcatDes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtcatDes.Name = "txtcatDes"
        Me.txtcatDes.Size = New System.Drawing.Size(321, 27)
        Me.txtcatDes.TabIndex = 5
        '
        'txtcatCode
        '
        Me.txtcatCode.Enabled = False
        Me.txtcatCode.Location = New System.Drawing.Point(136, 44)
        Me.txtcatCode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtcatCode.Name = "txtcatCode"
        Me.txtcatCode.Size = New System.Drawing.Size(320, 27)
        Me.txtcatCode.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 84)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "CAT_DES"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 44)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 25)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "CAT_CODE"
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(8, 133)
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
        'CreateProductCategory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(532, 209)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateProductCategory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreateProductCategory"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtcatDes As TextBox
    Friend WithEvents txtcatCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton3 As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnDelete As Krypton.Toolkit.KryptonButton
End Class
