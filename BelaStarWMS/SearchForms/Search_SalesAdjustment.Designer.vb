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
        KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Panel1 = New Panel()
        Label1 = New Label()
        Panel2 = New Panel()
        txtPoNumber = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        DateTimePicker1 = New DateTimePicker()
        TextBox1 = New TextBox()
        Label4 = New Label()
        SALES_INV = New DataGridViewTextBoxColumn()
        SALES_DATE = New DataGridViewTextBoxColumn()
        CUSTCODE = New DataGridViewTextBoxColumn()
        S_SRCODE = New DataGridViewTextBoxColumn()
        S_AREACODE = New DataGridViewTextBoxColumn()
        S_ROUTCODE = New DataGridViewTextBoxColumn()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' KryptonDataGridView1
        ' 
        KryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        KryptonDataGridView1.BorderStyle = BorderStyle.None
        KryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        KryptonDataGridView1.Columns.AddRange(New DataGridViewColumn() {SALES_INV, SALES_DATE, CUSTCODE, S_SRCODE, S_AREACODE, S_ROUTCODE})
        KryptonDataGridView1.Location = New Point(3, 105)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.RowHeadersWidth = 51
        KryptonDataGridView1.Size = New Size(1043, 409)
        KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonDataGridView1.TabIndex = 6
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1048, 53)
        Panel1.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(426, 8)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 32)
        Label1.TabIndex = 0
        Label1.Text = "Sales Adjustment"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(TextBox1)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(DateTimePicker1)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(txtPoNumber)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(3, 59)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1043, 41)
        Panel2.TabIndex = 8
        ' 
        ' txtPoNumber
        ' 
        txtPoNumber.Location = New Point(95, 8)
        txtPoNumber.Name = "txtPoNumber"
        txtPoNumber.Size = New Size(166, 25)
        txtPoNumber.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 12)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 15)
        Label2.TabIndex = 0
        Label2.Text = "Invoice No. :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(288, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 15)
        Label3.TabIndex = 2
        Label3.Text = "Transaction Date :"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(405, 8)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(236, 25)
        DateTimePicker1.TabIndex = 3
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(787, 7)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(244, 25)
        TextBox1.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(676, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(94, 15)
        Label4.TabIndex = 4
        Label4.Text = "Customer Code :"
        ' 
        ' SALES_INV
        ' 
        SALES_INV.HeaderText = "SALES_INV"
        SALES_INV.MinimumWidth = 6
        SALES_INV.Name = "SALES_INV"
        ' 
        ' SALES_DATE
        ' 
        SALES_DATE.HeaderText = "SALES_DATE"
        SALES_DATE.MinimumWidth = 6
        SALES_DATE.Name = "SALES_DATE"
        ' 
        ' CUSTCODE
        ' 
        CUSTCODE.HeaderText = "CUSTCODE"
        CUSTCODE.MinimumWidth = 6
        CUSTCODE.Name = "CUSTCODE"
        ' 
        ' S_SRCODE
        ' 
        S_SRCODE.HeaderText = "S_SRCODE"
        S_SRCODE.MinimumWidth = 6
        S_SRCODE.Name = "S_SRCODE"
        ' 
        ' S_AREACODE
        ' 
        S_AREACODE.HeaderText = "S_AREACODE"
        S_AREACODE.MinimumWidth = 6
        S_AREACODE.Name = "S_AREACODE"
        ' 
        ' S_ROUTCODE
        ' 
        S_ROUTCODE.HeaderText = "S_ROUTCODE"
        S_ROUTCODE.MinimumWidth = 6
        S_ROUTCODE.Name = "S_ROUTCODE"
        ' 
        ' Search_SalesAdjustment
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1048, 514)
        Controls.Add(KryptonDataGridView1)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Name = "Search_SalesAdjustment"
        Text = "Search_SalesAdjustment"
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPoNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents SALES_INV As DataGridViewTextBoxColumn
    Friend WithEvents SALES_DATE As DataGridViewTextBoxColumn
    Friend WithEvents CUSTCODE As DataGridViewTextBoxColumn
    Friend WithEvents S_SRCODE As DataGridViewTextBoxColumn
    Friend WithEvents S_AREACODE As DataGridViewTextBoxColumn
    Friend WithEvents S_ROUTCODE As DataGridViewTextBoxColumn
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
End Class
