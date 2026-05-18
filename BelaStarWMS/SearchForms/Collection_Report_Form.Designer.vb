<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Collection_Report_Form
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
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnView = New System.Windows.Forms.Button()
        Me.cbCustomerAll = New System.Windows.Forms.CheckBox()
        Me.rbAll = New System.Windows.Forms.RadioButton()
        Me.rbEWT = New System.Windows.Forms.RadioButton()
        Me.rbBO = New System.Windows.Forms.RadioButton()
        Me.rbDiscount = New System.Windows.Forms.RadioButton()
        Me.rbCash = New System.Windows.Forms.RadioButton()
        Me.rbCheck = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.tbCustomerName = New System.Windows.Forms.TextBox()
        Me.cbCustomeCode = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpDateTo = New System.Windows.Forms.DateTimePicker()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.White
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.btnView)
        Me.GroupBox1.Controls.Add(Me.cbCustomerAll)
        Me.GroupBox1.Controls.Add(Me.rbAll)
        Me.GroupBox1.Controls.Add(Me.rbEWT)
        Me.GroupBox1.Controls.Add(Me.rbBO)
        Me.GroupBox1.Controls.Add(Me.rbDiscount)
        Me.GroupBox1.Controls.Add(Me.rbCash)
        Me.GroupBox1.Controls.Add(Me.rbCheck)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.tbCustomerName)
        Me.GroupBox1.Controls.Add(Me.cbCustomeCode)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.dtpDateTo)
        Me.GroupBox1.Controls.Add(Me.dtpDateFrom)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(21, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(471, 300)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Collection Report"
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(382, 265)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 23)
        Me.btnCancel.TabIndex = 17
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnView
        '
        Me.btnView.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnView.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnView.Location = New System.Drawing.Point(297, 265)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(75, 23)
        Me.btnView.TabIndex = 16
        Me.btnView.Text = "View"
        Me.btnView.UseVisualStyleBackColor = False
        '
        'cbCustomerAll
        '
        Me.cbCustomerAll.AutoSize = True
        Me.cbCustomerAll.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbCustomerAll.Location = New System.Drawing.Point(157, 158)
        Me.cbCustomerAll.Name = "cbCustomerAll"
        Me.cbCustomerAll.Size = New System.Drawing.Size(109, 20)
        Me.cbCustomerAll.TabIndex = 15
        Me.cbCustomerAll.Text = "ALL Customer"
        Me.cbCustomerAll.UseVisualStyleBackColor = True
        '
        'rbAll
        '
        Me.rbAll.AutoSize = True
        Me.rbAll.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbAll.Location = New System.Drawing.Point(336, 224)
        Me.rbAll.Name = "rbAll"
        Me.rbAll.Size = New System.Drawing.Size(48, 20)
        Me.rbAll.TabIndex = 14
        Me.rbAll.TabStop = True
        Me.rbAll.Text = "ALL"
        Me.rbAll.UseVisualStyleBackColor = True
        '
        'rbEWT
        '
        Me.rbEWT.AutoSize = True
        Me.rbEWT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbEWT.Location = New System.Drawing.Point(259, 224)
        Me.rbEWT.Name = "rbEWT"
        Me.rbEWT.Size = New System.Drawing.Size(56, 20)
        Me.rbEWT.TabIndex = 13
        Me.rbEWT.TabStop = True
        Me.rbEWT.Text = "EWT"
        Me.rbEWT.UseVisualStyleBackColor = True
        '
        'rbBO
        '
        Me.rbBO.AutoSize = True
        Me.rbBO.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbBO.Location = New System.Drawing.Point(170, 224)
        Me.rbBO.Name = "rbBO"
        Me.rbBO.Size = New System.Drawing.Size(50, 20)
        Me.rbBO.TabIndex = 12
        Me.rbBO.TabStop = True
        Me.rbBO.Text = "B.O."
        Me.rbBO.UseVisualStyleBackColor = True
        '
        'rbDiscount
        '
        Me.rbDiscount.AutoSize = True
        Me.rbDiscount.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbDiscount.Location = New System.Drawing.Point(336, 198)
        Me.rbDiscount.Name = "rbDiscount"
        Me.rbDiscount.Size = New System.Drawing.Size(95, 20)
        Me.rbDiscount.TabIndex = 11
        Me.rbDiscount.TabStop = True
        Me.rbDiscount.Text = "DISCOUNT"
        Me.rbDiscount.UseVisualStyleBackColor = True
        '
        'rbCash
        '
        Me.rbCash.AutoSize = True
        Me.rbCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbCash.Location = New System.Drawing.Point(259, 198)
        Me.rbCash.Name = "rbCash"
        Me.rbCash.Size = New System.Drawing.Size(62, 20)
        Me.rbCash.TabIndex = 10
        Me.rbCash.TabStop = True
        Me.rbCash.Text = "CASH"
        Me.rbCash.UseVisualStyleBackColor = True
        '
        'rbCheck
        '
        Me.rbCheck.AutoSize = True
        Me.rbCheck.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbCheck.Location = New System.Drawing.Point(170, 198)
        Me.rbCheck.Name = "rbCheck"
        Me.rbCheck.Size = New System.Drawing.Size(70, 20)
        Me.rbCheck.TabIndex = 9
        Me.rbCheck.TabStop = True
        Me.rbCheck.Text = "CHECK"
        Me.rbCheck.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(19, 208)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(118, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Collection type:"
        '
        'tbCustomerName
        '
        Me.tbCustomerName.BackColor = System.Drawing.Color.DarkGray
        Me.tbCustomerName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbCustomerName.Location = New System.Drawing.Point(157, 130)
        Me.tbCustomerName.Name = "tbCustomerName"
        Me.tbCustomerName.ReadOnly = True
        Me.tbCustomerName.Size = New System.Drawing.Size(273, 22)
        Me.tbCustomerName.TabIndex = 7
        '
        'cbCustomeCode
        '
        Me.cbCustomeCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbCustomeCode.FormattingEnabled = True
        Me.cbCustomeCode.Location = New System.Drawing.Point(157, 98)
        Me.cbCustomeCode.Name = "cbCustomeCode"
        Me.cbCustomeCode.Size = New System.Drawing.Size(273, 24)
        Me.cbCustomeCode.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(19, 132)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(121, 16)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Customer Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(118, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Customer Code"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Date To:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Date From:"
        '
        'dtpDateTo
        '
        Me.dtpDateTo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateTo.Location = New System.Drawing.Point(157, 63)
        Me.dtpDateTo.Name = "dtpDateTo"
        Me.dtpDateTo.Size = New System.Drawing.Size(273, 22)
        Me.dtpDateTo.TabIndex = 1
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.Location = New System.Drawing.Point(157, 34)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(273, 22)
        Me.dtpDateFrom.TabIndex = 0
        '
        'Collection_Report_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(513, 316)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Collection_Report_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Collection_Report_Form"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpDateTo As DateTimePicker
    Friend WithEvents dtpDateFrom As DateTimePicker
    Friend WithEvents rbCheck As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents tbCustomerName As TextBox
    Friend WithEvents cbCustomeCode As ComboBox
    Friend WithEvents cbCustomerAll As CheckBox
    Friend WithEvents rbAll As RadioButton
    Friend WithEvents rbEWT As RadioButton
    Friend WithEvents rbBO As RadioButton
    Friend WithEvents rbDiscount As RadioButton
    Friend WithEvents rbCash As RadioButton
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnView As Button
End Class
