<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateSalesDataEntry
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtSalesman = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCustomerName = New System.Windows.Forms.ComboBox()
        Me.txtCustomerCode = New System.Windows.Forms.ComboBox()
        Me.InvoiceDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSalesmanCode = New System.Windows.Forms.ComboBox()
        Me.txtRoute = New System.Windows.Forms.ComboBox()
        Me.txtAreaName = New System.Windows.Forms.ComboBox()
        Me.txtDueDate = New System.Windows.Forms.DateTimePicker()
        Me.txtTerms = New System.Windows.Forms.TextBox()
        Me.txtDiscountRate = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtSalesInvoice = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtCRLbal = New System.Windows.Forms.TextBox()
        Me.txtPdc = New System.Windows.Forms.TextBox()
        Me.txtAr = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtCRLimit = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Me.PRODUCTBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BelastarDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BelastarDataSet = New BelaStarWMS.BelastarDataSet()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.lblGrossTotal = New System.Windows.Forms.Label()
        Me.lblNetTotal = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.lblQuantityPacks = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.lblQuantityCase = New System.Windows.Forms.Label()
        Me.PRODUCTTableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.PRODUCTTableAdapter()
        Me.RadieDataset = New BelaStarWMS.radieDataset()
        Me.RadieDatasetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCTBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PRODUCTTableAdapter1 = New BelaStarWMS.radieDatasetTableAdapters.PRODUCTTableAdapter()
        Me.Code = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProductDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCase = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Packs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Discount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BelastarDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.RadieDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadieDatasetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PRODUCTBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtSalesman)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtCustomerName)
        Me.GroupBox1.Controls.Add(Me.txtCustomerCode)
        Me.GroupBox1.Controls.Add(Me.InvoiceDate)
        Me.GroupBox1.Controls.Add(Me.txtSalesmanCode)
        Me.GroupBox1.Controls.Add(Me.txtRoute)
        Me.GroupBox1.Controls.Add(Me.txtAreaName)
        Me.GroupBox1.Controls.Add(Me.txtDueDate)
        Me.GroupBox1.Controls.Add(Me.txtTerms)
        Me.GroupBox1.Controls.Add(Me.txtDiscountRate)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.txtSalesInvoice)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.txtCRLbal)
        Me.GroupBox1.Controls.Add(Me.txtPdc)
        Me.GroupBox1.Controls.Add(Me.txtAr)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtCRLimit)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1325, 195)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Sales Data Entry"
        '
        'txtSalesman
        '
        Me.txtSalesman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesman.Enabled = False
        Me.txtSalesman.Location = New System.Drawing.Point(519, 158)
        Me.txtSalesman.Name = "txtSalesman"
        Me.txtSalesman.Size = New System.Drawing.Size(273, 27)
        Me.txtSalesman.TabIndex = 34
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label6.Location = New System.Drawing.Point(432, 163)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 17)
        Me.Label6.TabIndex = 35
        Me.Label6.Text = "Salesman : "
        '
        'txtCustomerName
        '
        Me.txtCustomerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtCustomerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.txtCustomerName.FormattingEnabled = True
        Me.txtCustomerName.Location = New System.Drawing.Point(116, 55)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(286, 28)
        Me.txtCustomerName.TabIndex = 2
        '
        'txtCustomerCode
        '
        Me.txtCustomerCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtCustomerCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.txtCustomerCode.FormattingEnabled = True
        Me.txtCustomerCode.Location = New System.Drawing.Point(116, 22)
        Me.txtCustomerCode.Name = "txtCustomerCode"
        Me.txtCustomerCode.Size = New System.Drawing.Size(286, 28)
        Me.txtCustomerCode.TabIndex = 1
        '
        'InvoiceDate
        '
        Me.InvoiceDate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InvoiceDate.Location = New System.Drawing.Point(939, 60)
        Me.InvoiceDate.Name = "InvoiceDate"
        Me.InvoiceDate.Size = New System.Drawing.Size(266, 25)
        Me.InvoiceDate.TabIndex = 33
        '
        'txtSalesmanCode
        '
        Me.txtSalesmanCode.FormattingEnabled = True
        Me.txtSalesmanCode.Location = New System.Drawing.Point(115, 157)
        Me.txtSalesmanCode.Name = "txtSalesmanCode"
        Me.txtSalesmanCode.Size = New System.Drawing.Size(286, 28)
        Me.txtSalesmanCode.TabIndex = 5
        '
        'txtRoute
        '
        Me.txtRoute.Enabled = False
        Me.txtRoute.FormattingEnabled = True
        Me.txtRoute.Location = New System.Drawing.Point(115, 123)
        Me.txtRoute.Name = "txtRoute"
        Me.txtRoute.Size = New System.Drawing.Size(286, 28)
        Me.txtRoute.TabIndex = 4
        '
        'txtAreaName
        '
        Me.txtAreaName.Enabled = False
        Me.txtAreaName.FormattingEnabled = True
        Me.txtAreaName.Location = New System.Drawing.Point(115, 89)
        Me.txtAreaName.Name = "txtAreaName"
        Me.txtAreaName.Size = New System.Drawing.Size(286, 28)
        Me.txtAreaName.TabIndex = 3
        '
        'txtDueDate
        '
        Me.txtDueDate.Enabled = False
        Me.txtDueDate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDueDate.Location = New System.Drawing.Point(939, 162)
        Me.txtDueDate.Name = "txtDueDate"
        Me.txtDueDate.Size = New System.Drawing.Size(266, 25)
        Me.txtDueDate.TabIndex = 29
        '
        'txtTerms
        '
        Me.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTerms.Enabled = False
        Me.txtTerms.Location = New System.Drawing.Point(939, 125)
        Me.txtTerms.Name = "txtTerms"
        Me.txtTerms.Size = New System.Drawing.Size(266, 27)
        Me.txtTerms.TabIndex = 28
        '
        'txtDiscountRate
        '
        Me.txtDiscountRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountRate.Enabled = False
        Me.txtDiscountRate.Location = New System.Drawing.Point(939, 92)
        Me.txtDiscountRate.Name = "txtDiscountRate"
        Me.txtDiscountRate.Size = New System.Drawing.Size(266, 27)
        Me.txtDiscountRate.TabIndex = 27
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label11.Location = New System.Drawing.Point(839, 164)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(65, 17)
        Me.Label11.TabIndex = 14
        Me.Label11.Text = "Due Date:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label12.Location = New System.Drawing.Point(839, 130)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(46, 17)
        Me.Label12.TabIndex = 13
        Me.Label12.Text = "Terms:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label13.Location = New System.Drawing.Point(839, 97)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(91, 17)
        Me.Label13.TabIndex = 12
        Me.Label13.Text = "Discount Rate:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label14.Location = New System.Drawing.Point(838, 63)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(82, 17)
        Me.Label14.TabIndex = 11
        Me.Label14.Text = "Invoice Date:"
        '
        'txtSalesInvoice
        '
        Me.txtSalesInvoice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesInvoice.Location = New System.Drawing.Point(939, 24)
        Me.txtSalesInvoice.Name = "txtSalesInvoice"
        Me.txtSalesInvoice.Size = New System.Drawing.Size(266, 27)
        Me.txtSalesInvoice.TabIndex = 21
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label15.Location = New System.Drawing.Point(838, 29)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(85, 17)
        Me.Label15.TabIndex = 10
        Me.Label15.Text = "Sales Invoice:"
        '
        'txtCRLbal
        '
        Me.txtCRLbal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCRLbal.Enabled = False
        Me.txtCRLbal.Location = New System.Drawing.Point(519, 128)
        Me.txtCRLbal.Name = "txtCRLbal"
        Me.txtCRLbal.Size = New System.Drawing.Size(273, 27)
        Me.txtCRLbal.TabIndex = 9
        '
        'txtPdc
        '
        Me.txtPdc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPdc.Enabled = False
        Me.txtPdc.Location = New System.Drawing.Point(519, 91)
        Me.txtPdc.Name = "txtPdc"
        Me.txtPdc.Size = New System.Drawing.Size(273, 27)
        Me.txtPdc.TabIndex = 8
        '
        'txtAr
        '
        Me.txtAr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAr.Enabled = False
        Me.txtAr.Location = New System.Drawing.Point(519, 57)
        Me.txtAr.Name = "txtAr"
        Me.txtAr.Size = New System.Drawing.Size(273, 27)
        Me.txtAr.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label7.Location = New System.Drawing.Point(447, 132)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 17)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "CR/L Bal:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label8.Location = New System.Drawing.Point(450, 97)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(35, 17)
        Me.Label8.TabIndex = 13
        Me.Label8.Text = "PDC:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label9.Location = New System.Drawing.Point(450, 64)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(32, 17)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "A/R:"
        '
        'txtCRLimit
        '
        Me.txtCRLimit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCRLimit.Enabled = False
        Me.txtCRLimit.Location = New System.Drawing.Point(519, 23)
        Me.txtCRLimit.Name = "txtCRLimit"
        Me.txtCRLimit.Size = New System.Drawing.Size(273, 27)
        Me.txtCRLimit.TabIndex = 6
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label10.Location = New System.Drawing.Point(446, 30)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(58, 17)
        Me.Label10.TabIndex = 10
        Me.Label10.Text = "CR Limit:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label5.Location = New System.Drawing.Point(8, 158)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 17)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Salesman Code:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label4.Location = New System.Drawing.Point(8, 126)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 17)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Route:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label3.Location = New System.Drawing.Point(8, 94)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 17)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Area Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label2.Location = New System.Drawing.Point(8, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Customer Name:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label1.Location = New System.Drawing.Point(7, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Customer Code:"
        '
        'KryptonDataGridView1
        '
        Me.KryptonDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.KryptonDataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.KryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.KryptonDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KryptonDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Code, Me.ProductDescription, Me.ProductCase, Me.Packs, Me.Price, Me.Discount, Me.Amount})
        Me.KryptonDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.KryptonDataGridView1.Location = New System.Drawing.Point(0, 195)
        Me.KryptonDataGridView1.Name = "KryptonDataGridView1"
        Me.KryptonDataGridView1.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.White
        Me.KryptonDataGridView1.Size = New System.Drawing.Size(1325, 394)
        Me.KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.KryptonDataGridView1.StateCommon.DataCell.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = System.Drawing.Color.White
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center
        Me.KryptonDataGridView1.TabIndex = 1
        '
        'PRODUCTBindingSource
        '
        Me.PRODUCTBindingSource.DataMember = "PRODUCT"
        Me.PRODUCTBindingSource.DataSource = Me.BelastarDataSetBindingSource
        '
        'BelastarDataSetBindingSource
        '
        Me.BelastarDataSetBindingSource.DataSource = Me.BelastarDataSet
        Me.BelastarDataSetBindingSource.Position = 0
        '
        'BelastarDataSet
        '
        Me.BelastarDataSet.DataSetName = "BelastarDataSet"
        Me.BelastarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 508)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1325, 81)
        Me.Panel1.TabIndex = 2
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.Label27)
        Me.Panel3.Controls.Add(Me.Label26)
        Me.Panel3.Controls.Add(Me.lblGrossTotal)
        Me.Panel3.Controls.Add(Me.lblNetTotal)
        Me.Panel3.Controls.Add(Me.lblDiscount)
        Me.Panel3.Controls.Add(Me.Label22)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(609, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(716, 81)
        Me.Panel3.TabIndex = 1
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(15, 28)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(80, 18)
        Me.Label27.TabIndex = 5
        Me.Label27.Text = "Discount:"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(16, 51)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(82, 18)
        Me.Label26.TabIndex = 4
        Me.Label26.Text = "Net Total:"
        '
        'lblGrossTotal
        '
        Me.lblGrossTotal.AutoSize = True
        Me.lblGrossTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrossTotal.Location = New System.Drawing.Point(142, 6)
        Me.lblGrossTotal.Name = "lblGrossTotal"
        Me.lblGrossTotal.Size = New System.Drawing.Size(40, 18)
        Me.lblGrossTotal.TabIndex = 3
        Me.lblGrossTotal.Text = "0.00"
        '
        'lblNetTotal
        '
        Me.lblNetTotal.AutoSize = True
        Me.lblNetTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetTotal.Location = New System.Drawing.Point(142, 50)
        Me.lblNetTotal.Name = "lblNetTotal"
        Me.lblNetTotal.Size = New System.Drawing.Size(40, 18)
        Me.lblNetTotal.TabIndex = 2
        Me.lblNetTotal.Text = "0.00"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiscount.Location = New System.Drawing.Point(142, 27)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(40, 18)
        Me.lblDiscount.TabIndex = 1
        Me.lblDiscount.Text = "0.00"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(15, 6)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(103, 18)
        Me.Label22.TabIndex = 0
        Me.Label22.Text = "Gross Total:"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label18)
        Me.Panel4.Controls.Add(Me.Label17)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel4.Location = New System.Drawing.Point(292, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(317, 81)
        Me.Panel4.TabIndex = 2
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(6, 49)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(241, 16)
        Me.Label18.TabIndex = 6
        Me.Label18.Text = "ESC : CLOSE PURCHASE ENTRY"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(6, 17)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(219, 16)
        Me.Label17.TabIndex = 5
        Me.Label17.Text = "F1 : SAVE PURCHASE ENTRY"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label20)
        Me.Panel2.Controls.Add(Me.Label19)
        Me.Panel2.Controls.Add(Me.lblQuantityPacks)
        Me.Panel2.Controls.Add(Me.Label16)
        Me.Panel2.Controls.Add(Me.lblQuantityCase)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(292, 81)
        Me.Panel2.TabIndex = 0
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(11, 29)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(119, 18)
        Me.Label20.TabIndex = 4
        Me.Label20.Text = "Quantity Case:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(11, 50)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(127, 18)
        Me.Label19.TabIndex = 3
        Me.Label19.Text = "Quantity Packs:"
        '
        'lblQuantityPacks
        '
        Me.lblQuantityPacks.AutoSize = True
        Me.lblQuantityPacks.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQuantityPacks.Location = New System.Drawing.Point(158, 50)
        Me.lblQuantityPacks.Name = "lblQuantityPacks"
        Me.lblQuantityPacks.Size = New System.Drawing.Size(40, 18)
        Me.lblQuantityPacks.TabIndex = 2
        Me.lblQuantityPacks.Text = "0.00"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(60, 6)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(152, 18)
        Me.Label16.TabIndex = 0
        Me.Label16.Text = "Warehouse Stocks"
        '
        'lblQuantityCase
        '
        Me.lblQuantityCase.AutoSize = True
        Me.lblQuantityCase.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQuantityCase.Location = New System.Drawing.Point(158, 29)
        Me.lblQuantityCase.Name = "lblQuantityCase"
        Me.lblQuantityCase.Size = New System.Drawing.Size(40, 18)
        Me.lblQuantityCase.TabIndex = 1
        Me.lblQuantityCase.Text = "0.00"
        '
        'PRODUCTTableAdapter
        '
        Me.PRODUCTTableAdapter.ClearBeforeFill = True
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
        'Code
        '
        Me.Code.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Code.DataSource = Me.PRODUCTBindingSource1
        Me.Code.DisplayMember = "ProdCode"
        Me.Code.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Code.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Code.ValueMember = "PROD_CODE"
        '
        'ProductDescription
        '
        Me.ProductDescription.HeaderText = "Product Description"
        Me.ProductDescription.Name = "ProductDescription"
        Me.ProductDescription.ReadOnly = True
        '
        'ProductCase
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N"
        Me.ProductCase.DefaultCellStyle = DataGridViewCellStyle1
        Me.ProductCase.HeaderText = "Case"
        Me.ProductCase.Name = "ProductCase"
        '
        'Packs
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N"
        Me.Packs.DefaultCellStyle = DataGridViewCellStyle2
        Me.Packs.HeaderText = "Packs"
        Me.Packs.Name = "Packs"
        '
        'Price
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.Price.DefaultCellStyle = DataGridViewCellStyle3
        Me.Price.HeaderText = "Price"
        Me.Price.Name = "Price"
        Me.Price.ReadOnly = True
        '
        'Discount
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        Me.Discount.DefaultCellStyle = DataGridViewCellStyle4
        Me.Discount.HeaderText = "Discount"
        Me.Discount.Name = "Discount"
        '
        'Amount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle5
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        '
        'CreateSalesDataEntry
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1325, 589)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.KryptonDataGridView1)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateSalesDataEntry"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CreateSalesDataEntry"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.KryptonDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BelastarDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.RadieDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadieDatasetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PRODUCTBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTerms As TextBox
    Friend WithEvents txtDiscountRate As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtSalesInvoice As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtCRLbal As TextBox
    Friend WithEvents txtPdc As TextBox
    Friend WithEvents txtAr As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCRLimit As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents lblQuantityPacks As Label
    Friend WithEvents lblQuantityCase As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents lblGrossTotal As Label
    Friend WithEvents lblNetTotal As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents txtDueDate As DateTimePicker
    Friend WithEvents txtSalesmanCode As ComboBox
    Friend WithEvents txtRoute As ComboBox
    Friend WithEvents txtAreaName As ComboBox
    Friend WithEvents InvoiceDate As DateTimePicker
    Friend WithEvents txtCustomerCode As ComboBox
    Friend WithEvents txtCustomerName As ComboBox
    Friend WithEvents BelastarDataSet As BelastarDataSet
    Friend WithEvents BelastarDataSetBindingSource As BindingSource
    Friend WithEvents PRODUCTBindingSource As BindingSource
    Friend WithEvents PRODUCTTableAdapter As BelastarDataSetTableAdapters.PRODUCTTableAdapter
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtSalesman As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents RadieDataset As radieDataset
    Friend WithEvents RadieDatasetBindingSource As BindingSource
    Friend WithEvents PRODUCTBindingSource1 As BindingSource
    Friend WithEvents PRODUCTTableAdapter1 As radieDatasetTableAdapters.PRODUCTTableAdapter
    Friend WithEvents Code As DataGridViewComboBoxColumn
    Friend WithEvents ProductDescription As DataGridViewTextBoxColumn
    Friend WithEvents ProductCase As DataGridViewTextBoxColumn
    Friend WithEvents Packs As DataGridViewTextBoxColumn
    Friend WithEvents Price As DataGridViewTextBoxColumn
    Friend WithEvents Discount As DataGridViewTextBoxColumn
    Friend WithEvents Amount As DataGridViewTextBoxColumn
End Class
