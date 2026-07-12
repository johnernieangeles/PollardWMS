<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreatePurchaseOrder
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Me.PRODUCTBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BelastarDataSet = New BelaStarWMS.BelastarDataSet()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.KryptonLabel2 = New Krypton.Toolkit.KryptonLabel()
        Me.KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        Me.lblNetTotal = New System.Windows.Forms.Label()
        Me.lblGrossTotal = New System.Windows.Forms.Label()
        Me.lblFreight = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label135 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboSupplier = New System.Windows.Forms.ComboBox()
        Me.dtppodate = New System.Windows.Forms.DateTimePicker()
        Me.txtTotalCase = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtReceiptNo = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtFreight = New System.Windows.Forms.TextBox()
        Me.txtRrno = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PRODUCTTableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.PRODUCTTableAdapter()
        Me.RicDataSet = New BelaStarWMS.RicDataSet()
        Me.RicDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RadieDataset = New BelaStarWMS.radieDataset()
        Me.RadieDatasetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCTBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCTTableAdapter1 = New BelaStarWMS.radieDatasetTableAdapters.PRODUCTTableAdapter()
        Me.code = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.productdesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pricecase = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pack = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.amount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.RicDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RicDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadieDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadieDatasetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(908, 541)
        Me.Panel1.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.KryptonDataGridView1)
        Me.Panel2.Controls.Add(Me.GroupBox1)
        Me.Panel2.Controls.Add(Me.GroupBox2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(908, 541)
        Me.Panel2.TabIndex = 16
        '
        'KryptonDataGridView1
        '
        Me.KryptonDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.KryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.KryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KryptonDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.code, Me.productdesc, Me.pricecase, Me.cse, Me.pack, Me.amount})
        Me.KryptonDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.KryptonDataGridView1.Location = New System.Drawing.Point(0, 128)
        Me.KryptonDataGridView1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.KryptonDataGridView1.Name = "KryptonDataGridView1"
        Me.KryptonDataGridView1.RowHeadersWidth = 51
        Me.KryptonDataGridView1.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.White
        Me.KryptonDataGridView1.Size = New System.Drawing.Size(908, 301)
        Me.KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.KryptonDataGridView1.StateCommon.DataCell.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.TabIndex = 1
        '
        'PRODUCTBindingSource
        '
        Me.PRODUCTBindingSource.DataMember = "PRODUCT"
        Me.PRODUCTBindingSource.DataSource = Me.BelastarDataSet
        '
        'BelastarDataSet
        '
        Me.BelastarDataSet.DataSetName = "BelastarDataSet"
        Me.BelastarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.KryptonLabel2)
        Me.GroupBox1.Controls.Add(Me.KryptonLabel1)
        Me.GroupBox1.Controls.Add(Me.lblNetTotal)
        Me.GroupBox1.Controls.Add(Me.lblGrossTotal)
        Me.GroupBox1.Controls.Add(Me.lblFreight)
        Me.GroupBox1.Controls.Add(Me.lblDiscount)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label135)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GroupBox1.Location = New System.Drawing.Point(0, 429)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(908, 112)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'KryptonLabel2
        '
        Me.KryptonLabel2.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel2.Location = New System.Drawing.Point(8, 58)
        Me.KryptonLabel2.Name = "KryptonLabel2"
        Me.KryptonLabel2.Size = New System.Drawing.Size(127, 25)
        Me.KryptonLabel2.StateCommon.ShortText.Color1 = System.Drawing.Color.Black
        Me.KryptonLabel2.StateCommon.ShortText.Color2 = System.Drawing.Color.Black
        Me.KryptonLabel2.StateCommon.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonLabel2.TabIndex = 9
        Me.KryptonLabel2.Values.Text = "ESC : CLOSE FORM"
        '
        'KryptonLabel1
        '
        Me.KryptonLabel1.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl
        Me.KryptonLabel1.Location = New System.Drawing.Point(8, 27)
        Me.KryptonLabel1.Name = "KryptonLabel1"
        Me.KryptonLabel1.Size = New System.Drawing.Size(198, 25)
        Me.KryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.Color.Black
        Me.KryptonLabel1.StateCommon.ShortText.Color2 = System.Drawing.Color.Black
        Me.KryptonLabel1.StateCommon.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonLabel1.TabIndex = 8
        Me.KryptonLabel1.Values.Text = "F1 : SAVE PURCHASED ENTRY"
        '
        'lblNetTotal
        '
        Me.lblNetTotal.AutoSize = True
        Me.lblNetTotal.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetTotal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblNetTotal.Location = New System.Drawing.Point(756, 84)
        Me.lblNetTotal.Name = "lblNetTotal"
        Me.lblNetTotal.Size = New System.Drawing.Size(33, 17)
        Me.lblNetTotal.TabIndex = 7
        Me.lblNetTotal.Text = "0.00"
        '
        'lblGrossTotal
        '
        Me.lblGrossTotal.AutoSize = True
        Me.lblGrossTotal.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrossTotal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblGrossTotal.Location = New System.Drawing.Point(756, 15)
        Me.lblGrossTotal.Name = "lblGrossTotal"
        Me.lblGrossTotal.Size = New System.Drawing.Size(33, 17)
        Me.lblGrossTotal.TabIndex = 4
        Me.lblGrossTotal.Text = "0.00"
        '
        'lblFreight
        '
        Me.lblFreight.AutoSize = True
        Me.lblFreight.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFreight.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblFreight.Location = New System.Drawing.Point(756, 60)
        Me.lblFreight.Name = "lblFreight"
        Me.lblFreight.Size = New System.Drawing.Size(33, 17)
        Me.lblFreight.TabIndex = 6
        Me.lblFreight.Text = "0.00"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiscount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblDiscount.Location = New System.Drawing.Point(756, 37)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(33, 17)
        Me.lblDiscount.TabIndex = 5
        Me.lblDiscount.Text = "0.00"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label8.Location = New System.Drawing.Point(646, 84)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 17)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Net Total :"
        '
        'Label135
        '
        Me.Label135.AutoSize = True
        Me.Label135.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label135.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label135.Location = New System.Drawing.Point(646, 15)
        Me.Label135.Name = "Label135"
        Me.Label135.Size = New System.Drawing.Size(85, 17)
        Me.Label135.TabIndex = 0
        Me.Label135.Text = "Gross Total :"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label13.Location = New System.Drawing.Point(646, 60)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(60, 17)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Freight :"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label14.Location = New System.Drawing.Point(646, 37)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(71, 17)
        Me.Label14.TabIndex = 1
        Me.Label14.Text = "Discount :"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboSupplier)
        Me.GroupBox2.Controls.Add(Me.dtppodate)
        Me.GroupBox2.Controls.Add(Me.txtTotalCase)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.txtDiscount)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtReceiptNo)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.txtFreight)
        Me.GroupBox2.Controls.Add(Me.txtRrno)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(908, 128)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Purchase Order"
        '
        'cboSupplier
        '
        Me.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSupplier.FormattingEnabled = True
        Me.cboSupplier.Location = New System.Drawing.Point(141, 50)
        Me.cboSupplier.Name = "cboSupplier"
        Me.cboSupplier.Size = New System.Drawing.Size(367, 27)
        Me.cboSupplier.TabIndex = 2
        '
        'dtppodate
        '
        Me.dtppodate.CalendarFont = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtppodate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtppodate.Location = New System.Drawing.Point(649, 18)
        Me.dtppodate.Name = "dtppodate"
        Me.dtppodate.Size = New System.Drawing.Size(229, 25)
        Me.dtppodate.TabIndex = 4
        '
        'txtTotalCase
        '
        Me.txtTotalCase.BackColor = System.Drawing.Color.White
        Me.txtTotalCase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalCase.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtTotalCase.Enabled = False
        Me.txtTotalCase.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtTotalCase.Location = New System.Drawing.Point(649, 83)
        Me.txtTotalCase.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTotalCase.Name = "txtTotalCase"
        Me.txtTotalCase.ReadOnly = True
        Me.txtTotalCase.Size = New System.Drawing.Size(229, 26)
        Me.txtTotalCase.TabIndex = 8
        Me.txtTotalCase.Text = "0.00"
        Me.txtTotalCase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label1.Location = New System.Drawing.Point(14, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Receipt No :"
        '
        'txtDiscount
        '
        Me.txtDiscount.BackColor = System.Drawing.Color.White
        Me.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscount.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtDiscount.Enabled = False
        Me.txtDiscount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtDiscount.Location = New System.Drawing.Point(649, 51)
        Me.txtDiscount.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.Size = New System.Drawing.Size(229, 26)
        Me.txtDiscount.TabIndex = 5
        Me.txtDiscount.Text = "0.00"
        Me.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label2.Location = New System.Drawing.Point(14, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Supplier :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label3.Location = New System.Drawing.Point(14, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 15)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Freight / Case :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label5.Location = New System.Drawing.Point(520, 24)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 15)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "P.O Date :"
        '
        'txtReceiptNo
        '
        Me.txtReceiptNo.BackColor = System.Drawing.Color.White
        Me.txtReceiptNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReceiptNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtReceiptNo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtReceiptNo.Location = New System.Drawing.Point(141, 19)
        Me.txtReceiptNo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtReceiptNo.Name = "txtReceiptNo"
        Me.txtReceiptNo.Size = New System.Drawing.Size(367, 26)
        Me.txtReceiptNo.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label6.Location = New System.Drawing.Point(520, 83)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 15)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Total Cases :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label7.Location = New System.Drawing.Point(520, 52)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(86, 15)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Discount Rate :"
        '
        'txtFreight
        '
        Me.txtFreight.BackColor = System.Drawing.Color.White
        Me.txtFreight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFreight.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFreight.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtFreight.Location = New System.Drawing.Point(141, 83)
        Me.txtFreight.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtFreight.Name = "txtFreight"
        Me.txtFreight.Size = New System.Drawing.Size(229, 26)
        Me.txtFreight.TabIndex = 3
        Me.txtFreight.Text = "0.00"
        Me.txtFreight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRrno
        '
        Me.txtRrno.BackColor = System.Drawing.Color.White
        Me.txtRrno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRrno.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRrno.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtRrno.Location = New System.Drawing.Point(429, 83)
        Me.txtRrno.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtRrno.Name = "txtRrno"
        Me.txtRrno.Size = New System.Drawing.Size(79, 26)
        Me.txtRrno.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label4.Location = New System.Drawing.Point(381, 87)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 15)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "RR No :"
        '
        'PRODUCTTableAdapter
        '
        Me.PRODUCTTableAdapter.ClearBeforeFill = True
        '
        'RicDataSet
        '
        Me.RicDataSet.DataSetName = "RicDataSet"
        Me.RicDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RicDataSetBindingSource
        '
        Me.RicDataSetBindingSource.DataSource = Me.RicDataSet
        Me.RicDataSetBindingSource.Position = 0
        '
        'RadieDataset
        '
        Me.RadieDataset.DataSetName = "radieDataset"
        Me.RadieDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RadieDatasetBindingSource
        '
        Me.RadieDatasetBindingSource.DataSource = Me.RadieDataset
        Me.RadieDatasetBindingSource.Position = 0
        '
        'PRODUCTBindingSource1
        '
        Me.PRODUCTBindingSource1.DataMember = "PRODUCT"
        Me.PRODUCTBindingSource1.DataSource = Me.RadieDatasetBindingSource
        '
        'PRODUCTTableAdapter1
        '
        Me.PRODUCTTableAdapter1.ClearBeforeFill = True
        '
        'code
        '
        Me.code.DataSource = Me.PRODUCTBindingSource1
        Me.code.DisplayMember = "ProdCode"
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
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "n2"
        Me.pricecase.DefaultCellStyle = DataGridViewCellStyle1
        Me.pricecase.HeaderText = "Price / Case"
        Me.pricecase.MinimumWidth = 6
        Me.pricecase.Name = "pricecase"
        Me.pricecase.ReadOnly = True
        '
        'cse
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N"
        Me.cse.DefaultCellStyle = DataGridViewCellStyle2
        Me.cse.HeaderText = "Case"
        Me.cse.MinimumWidth = 6
        Me.cse.Name = "cse"
        '
        'pack
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N"
        Me.pack.DefaultCellStyle = DataGridViewCellStyle3
        Me.pack.HeaderText = "Pack"
        Me.pack.MinimumWidth = 6
        Me.pack.Name = "pack"
        '
        'amount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "n2"
        Me.amount.DefaultCellStyle = DataGridViewCellStyle4
        Me.amount.HeaderText = "Amount"
        Me.amount.MinimumWidth = 6
        Me.amount.Name = "amount"
        Me.amount.ReadOnly = True
        '
        'CreatePurchaseOrder
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(908, 541)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreatePurchaseOrder"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreatePurchaseOrder"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.RicDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RicDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadieDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadieDatasetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTotalCase As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtRrno As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFreight As TextBox
    Friend WithEvents txtReceiptNo As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Label135 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblNetTotal As Label
    Friend WithEvents lblGrossTotal As Label
    Friend WithEvents lblFreight As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents dtppodate As DateTimePicker
    Friend WithEvents cboSupplier As ComboBox
    Friend WithEvents BelastarDataSet As BelastarDataSet
    Friend WithEvents PRODUCTBindingSource As BindingSource
    Friend WithEvents PRODUCTTableAdapter As BelastarDataSetTableAdapters.PRODUCTTableAdapter
    Friend WithEvents KryptonLabel2 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents RicDataSet As RicDataSet
    Friend WithEvents RicDataSetBindingSource As BindingSource
    Friend WithEvents RadieDataset As radieDataset
    Friend WithEvents RadieDatasetBindingSource As BindingSource
    Friend WithEvents PRODUCTBindingSource1 As BindingSource
    Friend WithEvents PRODUCTTableAdapter1 As radieDatasetTableAdapters.PRODUCTTableAdapter
    Friend WithEvents code As DataGridViewComboBoxColumn
    Friend WithEvents productdesc As DataGridViewTextBoxColumn
    Friend WithEvents pricecase As DataGridViewTextBoxColumn
    Friend WithEvents cse As DataGridViewTextBoxColumn
    Friend WithEvents pack As DataGridViewTextBoxColumn
    Friend WithEvents amount As DataGridViewTextBoxColumn
End Class
