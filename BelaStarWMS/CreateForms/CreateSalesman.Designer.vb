<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateSalesman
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
        Me.btnSave = New Krypton.Toolkit.KryptonButton()
        Me.txtAsalesman = New System.Windows.Forms.TextBox()
        Me.txtAcode = New System.Windows.Forms.TextBox()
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
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.txtAsalesman)
        Me.GroupBox1.Controls.Add(Me.txtAcode)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(13, 12)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(505, 183)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Salesman"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(368, 133)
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
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(255, 133)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(105, 39)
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
        'txtAsalesman
        '
        Me.txtAsalesman.Location = New System.Drawing.Point(157, 85)
        Me.txtAsalesman.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAsalesman.Name = "txtAsalesman"
        Me.txtAsalesman.Size = New System.Drawing.Size(300, 27)
        Me.txtAsalesman.TabIndex = 5
        '
        'txtAcode
        '
        Me.txtAcode.Location = New System.Drawing.Point(157, 44)
        Me.txtAcode.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAcode.Name = "txtAcode"
        Me.txtAcode.ReadOnly = True
        Me.txtAcode.Size = New System.Drawing.Size(299, 27)
        Me.txtAcode.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 84)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "ASALESMAN"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 44)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 25)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "ACODE"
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
        Me.btnDelete.TabIndex = 14
        Me.btnDelete.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnDelete.Values.Text = "Delete"
        '
        'CreateSalesman
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(532, 209)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateSalesman"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreateSalesman"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnCancel As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnSave As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtAsalesman As TextBox
    Friend WithEvents txtAcode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDelete As Krypton.Toolkit.KryptonButton
End Class
