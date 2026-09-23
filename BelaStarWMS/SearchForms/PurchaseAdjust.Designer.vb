<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PurchaseAdjust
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
        Me.poNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.poDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.productCod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prodClass = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.qtyPc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtPoNumber = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.KryptonLabel4 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel2 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel3 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'KryptonDataGridView1
        '
        Me.KryptonDataGridView1.AllowUserToDeleteRows = False
        Me.KryptonDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.KryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.KryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KryptonDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.poNo, Me.poDate, Me.productCod, Me.prodClass, Me.quantity, Me.qtyPc})
        Me.KryptonDataGridView1.Location = New System.Drawing.Point(0, 89)
        Me.KryptonDataGridView1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.KryptonDataGridView1.Name = "KryptonDataGridView1"
        Me.KryptonDataGridView1.ReadOnly = True
        Me.KryptonDataGridView1.RowHeadersWidth = 51
        Me.KryptonDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.KryptonDataGridView1.Size = New System.Drawing.Size(854, 313)
        Me.KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.TabIndex = 2
        '
        'poNo
        '
        Me.poNo.HeaderText = "PO_NO"
        Me.poNo.MinimumWidth = 6
        Me.poNo.Name = "poNo"
        Me.poNo.ReadOnly = True
        '
        'poDate
        '
        Me.poDate.HeaderText = "PO_DATE"
        Me.poDate.MinimumWidth = 6
        Me.poDate.Name = "poDate"
        Me.poDate.ReadOnly = True
        '
        'productCod
        '
        Me.productCod.HeaderText = "PRODUCT COD"
        Me.productCod.MinimumWidth = 6
        Me.productCod.Name = "productCod"
        Me.productCod.ReadOnly = True
        '
        'prodClass
        '
        Me.prodClass.HeaderText = "PROD_CLASS"
        Me.prodClass.MinimumWidth = 6
        Me.prodClass.Name = "prodClass"
        Me.prodClass.ReadOnly = True
        '
        'quantity
        '
        Me.quantity.HeaderText = "Quantity"
        Me.quantity.MinimumWidth = 6
        Me.quantity.Name = "quantity"
        Me.quantity.ReadOnly = True
        '
        'qtyPc
        '
        Me.qtyPc.HeaderText = "QTY_PC"
        Me.qtyPc.MinimumWidth = 6
        Me.qtyPc.Name = "qtyPc"
        Me.qtyPc.ReadOnly = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(854, 41)
        Me.Panel1.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(283, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(257, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Purchase Adjustment"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtPoNumber)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(237, 44)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(357, 31)
        Me.Panel2.TabIndex = 4
        '
        'txtPoNumber
        '
        Me.txtPoNumber.Location = New System.Drawing.Point(126, 7)
        Me.txtPoNumber.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPoNumber.Name = "txtPoNumber"
        Me.txtPoNumber.Size = New System.Drawing.Size(210, 20)
        Me.txtPoNumber.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(14, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Enter PO Number :"
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.KryptonLabel4)
        Me.Panel3.Controls.Add(Me.KryptonLabel2)
        Me.Panel3.Controls.Add(Me.KryptonLabel3)
        Me.Panel3.Controls.Add(Me.KryptonLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 407)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(854, 40)
        Me.Panel3.TabIndex = 5
        '
        'KryptonLabel4
        '
        Me.KryptonLabel4.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel4.Location = New System.Drawing.Point(132, 3)
        Me.KryptonLabel4.Name = "KryptonLabel4"
        Me.KryptonLabel4.Size = New System.Drawing.Size(157, 25)
        Me.KryptonLabel4.TabIndex = 7
        Me.KryptonLabel4.Values.Text = "F2 : CANCEL PURCHASED"
        '
        'KryptonLabel2
        '
        Me.KryptonLabel2.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel2.Location = New System.Drawing.Point(11, 3)
        Me.KryptonLabel2.Name = "KryptonLabel2"
        Me.KryptonLabel2.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel2.TabIndex = 6
        Me.KryptonLabel2.Values.Text = "F1 : UPDATE ITEM"
        '
        'KryptonLabel3
        '
        Me.KryptonLabel3.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel3.Location = New System.Drawing.Point(427, 3)
        Me.KryptonLabel3.Name = "KryptonLabel3"
        Me.KryptonLabel3.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel3.TabIndex = 5
        Me.KryptonLabel3.Values.Text = "ESC : CLOSE FORM"
        '
        'KryptonLabel1
        '
        Me.KryptonLabel1.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel1.Location = New System.Drawing.Point(295, 3)
        Me.KryptonLabel1.Name = "KryptonLabel1"
        Me.KryptonLabel1.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel1.TabIndex = 0
        Me.KryptonLabel1.Values.Text = "DEL : DELETE ITEM"
        '
        'PurchaseAdjust
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 447)
        Me.Controls.Add(Me.KryptonDataGridView1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.KeyPreview = True
        Me.Name = "PurchaseAdjust"
        Me.Text = "Purchased Adjustment"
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
    Friend WithEvents poNo As DataGridViewTextBoxColumn
    Friend WithEvents poDate As DataGridViewTextBoxColumn
    Friend WithEvents productCod As DataGridViewTextBoxColumn
    Friend WithEvents prodClass As DataGridViewTextBoxColumn
    Friend WithEvents quantity As DataGridViewTextBoxColumn
    Friend WithEvents qtyPc As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtPoNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents KryptonLabel3 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel2 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel4 As Krypton.Toolkit.KryptonLabel
End Class
