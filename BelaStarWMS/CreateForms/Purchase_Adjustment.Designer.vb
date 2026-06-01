<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Purchase_Adjustment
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
        Me.components = New System.ComponentModel.Container()
        Me.KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.KryptonLabel2 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel3 = New Krypton.Toolkit.KryptonLabel()
        Me.BelastarDataSet = New BelaStarWMS.BelastarDataSet()
        Me.PRODUCT1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCT1TableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.PRODUCT1TableAdapter()
        Me.code = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.productdesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pricecase = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pack = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.amount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCT1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'KryptonDataGridView1
        '
        Me.KryptonDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.KryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.KryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KryptonDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.code, Me.productdesc, Me.pricecase, Me.cse, Me.pack, Me.amount})
        Me.KryptonDataGridView1.Location = New System.Drawing.Point(3, 2)
        Me.KryptonDataGridView1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.KryptonDataGridView1.Name = "KryptonDataGridView1"
        Me.KryptonDataGridView1.RowHeadersWidth = 51
        Me.KryptonDataGridView1.Size = New System.Drawing.Size(716, 183)
        Me.KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.TabIndex = 2
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.KryptonDataGridView1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(722, 263)
        Me.Panel1.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel2.Controls.Add(Me.KryptonLabel2)
        Me.Panel2.Controls.Add(Me.KryptonLabel3)
        Me.Panel2.Location = New System.Drawing.Point(3, 190)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(716, 65)
        Me.Panel2.TabIndex = 3
        '
        'KryptonLabel2
        '
        Me.KryptonLabel2.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel2.Location = New System.Drawing.Point(3, 16)
        Me.KryptonLabel2.Name = "KryptonLabel2"
        Me.KryptonLabel2.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel2.TabIndex = 8
        Me.KryptonLabel2.Values.Text = "F1 : UPDATE ITEM"
        '
        'KryptonLabel3
        '
        Me.KryptonLabel3.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel3.Location = New System.Drawing.Point(135, 16)
        Me.KryptonLabel3.Name = "KryptonLabel3"
        Me.KryptonLabel3.Size = New System.Drawing.Size(126, 25)
        Me.KryptonLabel3.TabIndex = 7
        Me.KryptonLabel3.Values.Text = "ESC : CLOSE FORM"
        '
        'BelastarDataSet
        '
        Me.BelastarDataSet.DataSetName = "BelastarDataSet"
        Me.BelastarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PRODUCT1BindingSource
        '
        Me.PRODUCT1BindingSource.DataMember = "PRODUCT1"
        Me.PRODUCT1BindingSource.DataSource = Me.BelastarDataSet
        '
        'PRODUCT1TableAdapter
        '
        Me.PRODUCT1TableAdapter.ClearBeforeFill = True
        '
        'code
        '
        Me.code.DataSource = Me.PRODUCT1BindingSource
        Me.code.DisplayMember = "PROD_CODE"
        Me.code.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.code.HeaderText = "Code"
        Me.code.MinimumWidth = 6
        Me.code.Name = "code"
        Me.code.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.code.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.code.ValueMember = "PROD_CODE"
        '
        'productdesc
        '
        Me.productdesc.HeaderText = "Product Description"
        Me.productdesc.MinimumWidth = 6
        Me.productdesc.Name = "productdesc"
        Me.productdesc.ReadOnly = True
        '
        'pricecase
        '
        Me.pricecase.HeaderText = "Price / Case"
        Me.pricecase.MinimumWidth = 6
        Me.pricecase.Name = "pricecase"
        '
        'cse
        '
        Me.cse.HeaderText = "Case"
        Me.cse.MinimumWidth = 6
        Me.cse.Name = "cse"
        '
        'pack
        '
        Me.pack.HeaderText = "Pack"
        Me.pack.MinimumWidth = 6
        Me.pack.Name = "pack"
        '
        'amount
        '
        Me.amount.HeaderText = "Amount"
        Me.amount.MinimumWidth = 6
        Me.amount.Name = "amount"
        Me.amount.ReadOnly = True
        '
        'Purchase_Adjustment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(722, 263)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Purchase_Adjustment"
        Me.Text = "Purchase_Adjustment"
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCT1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents KryptonLabel2 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel3 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents BelastarDataSet As BelastarDataSet
    Friend WithEvents PRODUCT1BindingSource As BindingSource
    Friend WithEvents PRODUCT1TableAdapter As BelastarDataSetTableAdapters.PRODUCT1TableAdapter
    Friend WithEvents code As DataGridViewComboBoxColumn
    Friend WithEvents productdesc As DataGridViewTextBoxColumn
    Friend WithEvents pricecase As DataGridViewTextBoxColumn
    Friend WithEvents cse As DataGridViewTextBoxColumn
    Friend WithEvents pack As DataGridViewTextBoxColumn
    Friend WithEvents amount As DataGridViewTextBoxColumn
End Class
