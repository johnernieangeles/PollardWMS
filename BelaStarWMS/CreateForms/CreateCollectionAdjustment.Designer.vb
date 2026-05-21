<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateCollectionAdjustment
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
        Me.txtInvNo = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtpInvDate = New System.Windows.Forms.DateTimePicker()
        Me.txtCustCode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnCancel = New Krypton.Toolkit.KryptonButton()
        Me.btnSearch = New Krypton.Toolkit.KryptonButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtInvNo
        '
        Me.txtInvNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInvNo.Location = New System.Drawing.Point(220, 75)
        Me.txtInvNo.Name = "txtInvNo"
        Me.txtInvNo.Size = New System.Drawing.Size(277, 26)
        Me.txtInvNo.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpInvDate)
        Me.GroupBox1.Controls.Add(Me.txtCustCode)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.btnSearch)
        Me.GroupBox1.Controls.Add(Me.txtInvNo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(518, 196)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Collection Adjustment"
        '
        'dtpInvDate
        '
        Me.dtpInvDate.Checked = False
        Me.dtpInvDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpInvDate.Location = New System.Drawing.Point(220, 31)
        Me.dtpInvDate.Name = "dtpInvDate"
        Me.dtpInvDate.Size = New System.Drawing.Size(277, 26)
        Me.dtpInvDate.TabIndex = 16
        '
        'txtCustCode
        '
        Me.txtCustCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustCode.Location = New System.Drawing.Point(220, 119)
        Me.txtCustCode.Name = "txtCustCode"
        Me.txtCustCode.Size = New System.Drawing.Size(277, 26)
        Me.txtCustCode.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(11, 122)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(170, 20)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "CUSTOMER CODE    :"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(432, 155)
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
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(345, 155)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(79, 32)
        Me.btnSearch.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSearch.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnSearch.StateNormal.Border.Rounding = 20.0!
        Me.btnSearch.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSearch.StateNormal.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSearch.StateNormal.Content.ShortText.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSearch.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSearch.StatePressed.Border.Rounding = 15.0!
        Me.btnSearch.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSearch.StatePressed.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSearch.StatePressed.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSearch.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSearch.StateTracking.Border.Rounding = 15.0!
        Me.btnSearch.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White
        Me.btnSearch.StateTracking.Content.ShortText.Color2 = System.Drawing.Color.White
        Me.btnSearch.StateTracking.Content.ShortText.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.TabIndex = 12
        Me.btnSearch.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnSearch.Values.Text = "Search"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(11, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(170, 20)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "INOVICE NO                :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(170, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "INVOICE DATE           :"
        '
        'CreateCollectionAdjustment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(538, 216)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateCollectionAdjustment"
        Me.Padding = New System.Windows.Forms.Padding(10)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Search Collection Adjustment"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txtInvNo As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCustCode As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCancel As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnSearch As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpInvDate As DateTimePicker
End Class
