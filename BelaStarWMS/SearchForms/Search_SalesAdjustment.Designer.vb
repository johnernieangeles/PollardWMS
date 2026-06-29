<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Search_SalesAdjustment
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
        Me.KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Me.SALES_INV = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SALES_DATE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CUSTCODE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.S_SRCODE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.S_AREACODE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.S_ROUTCODE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SCODE_PROD = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.S_DESC = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SALES_CASE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SALES_PACK = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SALES_AMT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.CsCode = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpInvDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtPoNumber = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.KryptonLabel4 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel3 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel2 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'KryptonDataGridView1
        '
        Me.KryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.KryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KryptonDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SALES_INV, Me.SALES_DATE, Me.CUSTCODE, Me.S_SRCODE, Me.S_AREACODE, Me.S_ROUTCODE, Me.SCODE_PROD, Me.S_DESC, Me.SALES_CASE, Me.SALES_PACK, Me.SALES_AMT})
        Me.KryptonDataGridView1.Location = New System.Drawing.Point(3, 80)
        Me.KryptonDataGridView1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.KryptonDataGridView1.MultiSelect = False
        Me.KryptonDataGridView1.Name = "KryptonDataGridView1"
        Me.KryptonDataGridView1.ReadOnly = True
        Me.KryptonDataGridView1.RowHeadersWidth = 51
        Me.KryptonDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.KryptonDataGridView1.Size = New System.Drawing.Size(1178, 427)
        Me.KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.TabIndex = 6
        '
        'SALES_INV
        '
        Me.SALES_INV.FillWeight = 9.148726!
        Me.SALES_INV.HeaderText = "SALES_INV"
        Me.SALES_INV.MinimumWidth = 6
        Me.SALES_INV.Name = "SALES_INV"
        Me.SALES_INV.ReadOnly = True
        '
        'SALES_DATE
        '
        Me.SALES_DATE.FillWeight = 9.148726!
        Me.SALES_DATE.HeaderText = "SALES_DATE"
        Me.SALES_DATE.MinimumWidth = 6
        Me.SALES_DATE.Name = "SALES_DATE"
        Me.SALES_DATE.ReadOnly = True
        Me.SALES_DATE.Width = 150
        '
        'CUSTCODE
        '
        Me.CUSTCODE.FillWeight = 9.148726!
        Me.CUSTCODE.HeaderText = "CUSTCODE"
        Me.CUSTCODE.MinimumWidth = 6
        Me.CUSTCODE.Name = "CUSTCODE"
        Me.CUSTCODE.ReadOnly = True
        Me.CUSTCODE.Width = 150
        '
        'S_SRCODE
        '
        Me.S_SRCODE.FillWeight = 9.148726!
        Me.S_SRCODE.HeaderText = "S_SRCODE"
        Me.S_SRCODE.MinimumWidth = 6
        Me.S_SRCODE.Name = "S_SRCODE"
        Me.S_SRCODE.ReadOnly = True
        '
        'S_AREACODE
        '
        Me.S_AREACODE.FillWeight = 9.148726!
        Me.S_AREACODE.HeaderText = "S_AREACODE"
        Me.S_AREACODE.MinimumWidth = 6
        Me.S_AREACODE.Name = "S_AREACODE"
        Me.S_AREACODE.ReadOnly = True
        '
        'S_ROUTCODE
        '
        Me.S_ROUTCODE.FillWeight = 9.148726!
        Me.S_ROUTCODE.HeaderText = "S_ROUTCODE"
        Me.S_ROUTCODE.MinimumWidth = 6
        Me.S_ROUTCODE.Name = "S_ROUTCODE"
        Me.S_ROUTCODE.ReadOnly = True
        '
        'SCODE_PROD
        '
        Me.SCODE_PROD.FillWeight = 230.3518!
        Me.SCODE_PROD.HeaderText = "SCODE_PROD"
        Me.SCODE_PROD.Name = "SCODE_PROD"
        Me.SCODE_PROD.ReadOnly = True
        Me.SCODE_PROD.Width = 150
        '
        'S_DESC
        '
        Me.S_DESC.FillWeight = 787.3096!
        Me.S_DESC.HeaderText = "S_DESC"
        Me.S_DESC.Name = "S_DESC"
        Me.S_DESC.ReadOnly = True
        Me.S_DESC.Width = 200
        '
        'SALES_CASE
        '
        Me.SALES_CASE.FillWeight = 9.148726!
        Me.SALES_CASE.HeaderText = "SALES_CASE"
        Me.SALES_CASE.Name = "SALES_CASE"
        Me.SALES_CASE.ReadOnly = True
        '
        'SALES_PACK
        '
        Me.SALES_PACK.FillWeight = 9.148726!
        Me.SALES_PACK.HeaderText = "SALES_PACK"
        Me.SALES_PACK.Name = "SALES_PACK"
        Me.SALES_PACK.ReadOnly = True
        '
        'SALES_AMT
        '
        Me.SALES_AMT.FillWeight = 9.148726!
        Me.SALES_AMT.HeaderText = "SALES_AMT"
        Me.SALES_AMT.Name = "SALES_AMT"
        Me.SALES_AMT.ReadOnly = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1181, 41)
        Me.Panel1.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(485, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(212, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sales Adjustment"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.CsCode)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.dtpInvDate)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.txtPoNumber)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(3, 45)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1178, 32)
        Me.Panel2.TabIndex = 8
        '
        'CsCode
        '
        Me.CsCode.Location = New System.Drawing.Point(820, 5)
        Me.CsCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CsCode.Name = "CsCode"
        Me.CsCode.Size = New System.Drawing.Size(210, 20)
        Me.CsCode.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(724, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 15)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Customer Code :"
        '
        'dtpInvDate
        '
        Me.dtpInvDate.Location = New System.Drawing.Point(401, 5)
        Me.dtpInvDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpInvDate.Name = "dtpInvDate"
        Me.dtpInvDate.Size = New System.Drawing.Size(203, 20)
        Me.dtpInvDate.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(301, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 15)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Transaction Date :"
        '
        'txtPoNumber
        '
        Me.txtPoNumber.Location = New System.Drawing.Point(81, 6)
        Me.txtPoNumber.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPoNumber.Name = "txtPoNumber"
        Me.txtPoNumber.Size = New System.Drawing.Size(143, 20)
        Me.txtPoNumber.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(10, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Invoice No. :"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.KryptonLabel4)
        Me.Panel3.Controls.Add(Me.KryptonLabel3)
        Me.Panel3.Controls.Add(Me.KryptonLabel2)
        Me.Panel3.Controls.Add(Me.KryptonLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 512)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1181, 55)
        Me.Panel3.TabIndex = 9
        '
        'KryptonLabel4
        '
        Me.KryptonLabel4.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel4.Location = New System.Drawing.Point(150, 18)
        Me.KryptonLabel4.Name = "KryptonLabel4"
        Me.KryptonLabel4.Size = New System.Drawing.Size(127, 25)
        Me.KryptonLabel4.TabIndex = 5
        Me.KryptonLabel4.Values.Text = "F2 : CANCEL ORDER"
        '
        'KryptonLabel3
        '
        Me.KryptonLabel3.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel3.Location = New System.Drawing.Point(415, 18)
        Me.KryptonLabel3.Name = "KryptonLabel3"
        Me.KryptonLabel3.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel3.TabIndex = 4
        Me.KryptonLabel3.Values.Text = "ESC : CLOSE FORM"
        '
        'KryptonLabel2
        '
        Me.KryptonLabel2.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel2.Location = New System.Drawing.Point(283, 18)
        Me.KryptonLabel2.Name = "KryptonLabel2"
        Me.KryptonLabel2.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel2.TabIndex = 3
        Me.KryptonLabel2.Values.Text = "DEL : DELETE ITEM"
        '
        'KryptonLabel1
        '
        Me.KryptonLabel1.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel1.Location = New System.Drawing.Point(17, 18)
        Me.KryptonLabel1.Name = "KryptonLabel1"
        Me.KryptonLabel1.Size = New System.Drawing.Size(127, 25)
        Me.KryptonLabel1.TabIndex = 2
        Me.KryptonLabel1.Values.Text = "F1 : UPDATE ORDER"
        '
        'Search_SalesAdjustment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1181, 567)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.KryptonDataGridView1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Search_SalesAdjustment"
        Me.Text = "Search_SalesAdjustment"
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPoNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents CsCode As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpInvDate As DateTimePicker
    Friend WithEvents SALES_INV As DataGridViewTextBoxColumn
    Friend WithEvents SALES_DATE As DataGridViewTextBoxColumn
    Friend WithEvents CUSTCODE As DataGridViewTextBoxColumn
    Friend WithEvents S_SRCODE As DataGridViewTextBoxColumn
    Friend WithEvents S_AREACODE As DataGridViewTextBoxColumn
    Friend WithEvents S_ROUTCODE As DataGridViewTextBoxColumn
    Friend WithEvents SCODE_PROD As DataGridViewTextBoxColumn
    Friend WithEvents S_DESC As DataGridViewTextBoxColumn
    Friend WithEvents SALES_CASE As DataGridViewTextBoxColumn
    Friend WithEvents SALES_PACK As DataGridViewTextBoxColumn
    Friend WithEvents SALES_AMT As DataGridViewTextBoxColumn
    Friend WithEvents Panel3 As Panel
    Friend WithEvents KryptonLabel3 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel2 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel4 As Krypton.Toolkit.KryptonLabel
End Class
