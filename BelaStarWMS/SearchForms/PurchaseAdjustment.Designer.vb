<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PurchaseAdjustment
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
        poNo = New DataGridViewTextBoxColumn()
        poDate = New DataGridViewTextBoxColumn()
        productCod = New DataGridViewTextBoxColumn()
        prodClass = New DataGridViewTextBoxColumn()
        quantity = New DataGridViewTextBoxColumn()
        qtyPc = New DataGridViewTextBoxColumn()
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
        KryptonDataGridView1.Columns.AddRange(New DataGridViewColumn() {poNo, poDate, productCod, prodClass, quantity, qtyPc})
        KryptonDataGridView1.Location = New Point(3, 92)
        KryptonDataGridView1.Margin = New Padding(3, 2, 3, 2)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.RowHeadersWidth = 51
        KryptonDataGridView1.Size = New Size(1043, 361)
        KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonDataGridView1.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1048, 47)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(395, 7)
        Label1.Name = "Label1"
        Label1.Size = New Size(257, 32)
        Label1.TabIndex = 0
        Label1.Text = "Purchase Adjustment"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(txtPoNumber)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(332, 51)
        Panel2.Margin = New Padding(3, 2, 3, 2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(416, 36)
        Panel2.TabIndex = 0
        ' 
        ' txtPoNumber
        ' 
        txtPoNumber.Location = New Point(156, 8)
        txtPoNumber.Margin = New Padding(3, 2, 3, 2)
        txtPoNumber.Name = "txtPoNumber"
        txtPoNumber.Size = New Size(244, 23)
        txtPoNumber.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(16, 10)
        Label2.Name = "Label2"
        Label2.Size = New Size(106, 15)
        Label2.TabIndex = 0
        Label2.Text = "Enter PO Number :"
        ' 
        ' poNo
        ' 
        poNo.HeaderText = "PO_NO"
        poNo.MinimumWidth = 6
        poNo.Name = "poNo"
        poNo.ReadOnly = True
        ' 
        ' poDate
        ' 
        poDate.HeaderText = "PO_DATE"
        poDate.MinimumWidth = 6
        poDate.Name = "poDate"
        poDate.ReadOnly = True
        ' 
        ' productCod
        ' 
        productCod.HeaderText = "PRODUCT COD"
        productCod.MinimumWidth = 6
        productCod.Name = "productCod"
        productCod.ReadOnly = True
        ' 
        ' prodClass
        ' 
        prodClass.HeaderText = "PROD_CLASS"
        prodClass.MinimumWidth = 6
        prodClass.Name = "prodClass"
        prodClass.ReadOnly = True
        ' 
        ' quantity
        ' 
        quantity.HeaderText = "Quantity"
        quantity.MinimumWidth = 6
        quantity.Name = "quantity"
        ' 
        ' qtyPc
        ' 
        qtyPc.HeaderText = "QTY_PC"
        qtyPc.MinimumWidth = 6
        qtyPc.Name = "qtyPc"
        ' 
        ' PurchaseAdjustment
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1048, 454)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(KryptonDataGridView1)
        KeyPreview = True
        Margin = New Padding(3, 2, 3, 2)
        Name = "PurchaseAdjustment"
        Text = "PurchaseAdjustment"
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
    Friend WithEvents txtPoNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents poNo As DataGridViewTextBoxColumn
    Friend WithEvents poDate As DataGridViewTextBoxColumn
    Friend WithEvents productCod As DataGridViewTextBoxColumn
    Friend WithEvents prodClass As DataGridViewTextBoxColumn
    Friend WithEvents quantity As DataGridViewTextBoxColumn
    Friend WithEvents qtyPc As DataGridViewTextBoxColumn
End Class
