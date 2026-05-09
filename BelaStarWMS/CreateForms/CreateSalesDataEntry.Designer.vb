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
        GroupBox1 = New GroupBox()
        txtSalesmanCode = New ComboBox()
        txtRoute = New ComboBox()
        txtAreaName = New ComboBox()
        txtDueDate = New DateTimePicker()
        txtTerms = New TextBox()
        txtDiscountRate = New TextBox()
        txtInvoiceDate = New TextBox()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        txtSalesInvoice = New TextBox()
        Label15 = New Label()
        txtCRLbal = New TextBox()
        txtPdc = New TextBox()
        txtAr = New TextBox()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txtCRLimit = New TextBox()
        Label10 = New Label()
        txtCustomerName = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtCustomerCode = New TextBox()
        Label1 = New Label()
        KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        Code = New DataGridViewTextBoxColumn()
        ProductDescription = New DataGridViewTextBoxColumn()
        ProductCase = New DataGridViewTextBoxColumn()
        Packs = New DataGridViewTextBoxColumn()
        Price = New DataGridViewTextBoxColumn()
        Discount = New DataGridViewTextBoxColumn()
        Amount = New DataGridViewTextBoxColumn()
        Panel1 = New Panel()
        Panel4 = New Panel()
        btnAddMore = New Button()
        btnNoMore = New Button()
        Label21 = New Label()
        Panel3 = New Panel()
        Label27 = New Label()
        Label26 = New Label()
        lblGrossTotal = New Label()
        lblNetTotal = New Label()
        lblDiscount = New Label()
        Label22 = New Label()
        Panel2 = New Panel()
        Label20 = New Label()
        Label19 = New Label()
        lblQuantityPacks = New Label()
        lblQuantityCase = New Label()
        Label16 = New Label()
        GroupBox1.SuspendLayout()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtSalesmanCode)
        GroupBox1.Controls.Add(txtRoute)
        GroupBox1.Controls.Add(txtAreaName)
        GroupBox1.Controls.Add(txtDueDate)
        GroupBox1.Controls.Add(txtTerms)
        GroupBox1.Controls.Add(txtDiscountRate)
        GroupBox1.Controls.Add(txtInvoiceDate)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(txtSalesInvoice)
        GroupBox1.Controls.Add(Label15)
        GroupBox1.Controls.Add(txtCRLbal)
        GroupBox1.Controls.Add(txtPdc)
        GroupBox1.Controls.Add(txtAr)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(txtCRLimit)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(txtCustomerName)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(txtCustomerCode)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(1, 10)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(963, 174)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Sales Data Entry"
        ' 
        ' txtSalesmanCode
        ' 
        txtSalesmanCode.Enabled = False
        txtSalesmanCode.FormattingEnabled = True
        txtSalesmanCode.Location = New Point(116, 138)
        txtSalesmanCode.Name = "txtSalesmanCode"
        txtSalesmanCode.Size = New Size(206, 28)
        txtSalesmanCode.TabIndex = 32
        ' 
        ' txtRoute
        ' 
        txtRoute.Enabled = False
        txtRoute.FormattingEnabled = True
        txtRoute.Location = New Point(116, 109)
        txtRoute.Name = "txtRoute"
        txtRoute.Size = New Size(206, 28)
        txtRoute.TabIndex = 31
        ' 
        ' txtAreaName
        ' 
        txtAreaName.Enabled = False
        txtAreaName.FormattingEnabled = True
        txtAreaName.Location = New Point(116, 80)
        txtAreaName.Name = "txtAreaName"
        txtAreaName.Size = New Size(206, 28)
        txtAreaName.TabIndex = 30
        ' 
        ' txtDueDate
        ' 
        txtDueDate.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDueDate.Location = New Point(739, 141)
        txtDueDate.Name = "txtDueDate"
        txtDueDate.Size = New Size(207, 25)
        txtDueDate.TabIndex = 29
        ' 
        ' txtTerms
        ' 
        txtTerms.Location = New Point(739, 110)
        txtTerms.Name = "txtTerms"
        txtTerms.Size = New Size(207, 27)
        txtTerms.TabIndex = 28
        ' 
        ' txtDiscountRate
        ' 
        txtDiscountRate.Location = New Point(739, 81)
        txtDiscountRate.Name = "txtDiscountRate"
        txtDiscountRate.Size = New Size(207, 27)
        txtDiscountRate.TabIndex = 27
        ' 
        ' txtInvoiceDate
        ' 
        txtInvoiceDate.Location = New Point(739, 50)
        txtInvoiceDate.Name = "txtInvoiceDate"
        txtInvoiceDate.Size = New Size(207, 27)
        txtInvoiceDate.TabIndex = 26
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9.75F)
        Label11.Location = New Point(639, 143)
        Label11.Name = "Label11"
        Label11.Size = New Size(65, 17)
        Label11.TabIndex = 25
        Label11.Text = "Due Date:"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 9.75F)
        Label12.Location = New Point(639, 115)
        Label12.Name = "Label12"
        Label12.Size = New Size(46, 17)
        Label12.TabIndex = 24
        Label12.Text = "Terms:"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 9.75F)
        Label13.Location = New Point(639, 86)
        Label13.Name = "Label13"
        Label13.Size = New Size(91, 17)
        Label13.TabIndex = 23
        Label13.Text = "Discount Rate:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9.75F)
        Label14.Location = New Point(638, 55)
        Label14.Name = "Label14"
        Label14.Size = New Size(82, 17)
        Label14.TabIndex = 22
        Label14.Text = "Invoice Date:"
        ' 
        ' txtSalesInvoice
        ' 
        txtSalesInvoice.Location = New Point(739, 21)
        txtSalesInvoice.Name = "txtSalesInvoice"
        txtSalesInvoice.Size = New Size(207, 27)
        txtSalesInvoice.TabIndex = 21
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9.75F)
        Label15.Location = New Point(638, 26)
        Label15.Name = "Label15"
        Label15.Size = New Size(85, 17)
        Label15.TabIndex = 20
        Label15.Text = "Sales Invoice:"
        ' 
        ' txtCRLbal
        ' 
        txtCRLbal.Location = New Point(412, 110)
        txtCRLbal.Name = "txtCRLbal"
        txtCRLbal.Size = New Size(207, 27)
        txtCRLbal.TabIndex = 18
        ' 
        ' txtPdc
        ' 
        txtPdc.Location = New Point(412, 81)
        txtPdc.Name = "txtPdc"
        txtPdc.Size = New Size(207, 27)
        txtPdc.TabIndex = 17
        ' 
        ' txtAr
        ' 
        txtAr.Location = New Point(412, 50)
        txtAr.Name = "txtAr"
        txtAr.Size = New Size(207, 27)
        txtAr.TabIndex = 16
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.75F)
        Label6.Location = New Point(336, 143)
        Label6.Name = "Label6"
        Label6.Size = New Size(97, 17)
        Label6.TabIndex = 15
        Label6.Text = "MAI QUIRANTE"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9.75F)
        Label7.Location = New Point(336, 115)
        Label7.Name = "Label7"
        Label7.Size = New Size(59, 17)
        Label7.TabIndex = 14
        Label7.Text = "CR/L Bal:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9.75F)
        Label8.Location = New Point(336, 86)
        Label8.Name = "Label8"
        Label8.Size = New Size(35, 17)
        Label8.TabIndex = 13
        Label8.Text = "PDC:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.75F)
        Label9.Location = New Point(335, 55)
        Label9.Name = "Label9"
        Label9.Size = New Size(32, 17)
        Label9.TabIndex = 12
        Label9.Text = "A/R:"
        ' 
        ' txtCRLimit
        ' 
        txtCRLimit.Location = New Point(412, 21)
        txtCRLimit.Name = "txtCRLimit"
        txtCRLimit.Size = New Size(207, 27)
        txtCRLimit.TabIndex = 11
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9.75F)
        Label10.Location = New Point(335, 26)
        Label10.Name = "Label10"
        Label10.Size = New Size(58, 17)
        Label10.TabIndex = 10
        Label10.Text = "CR Limit:"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Location = New Point(116, 51)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(207, 27)
        txtCustomerName.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.75F)
        Label5.Location = New Point(9, 144)
        Label5.Name = "Label5"
        Label5.Size = New Size(101, 17)
        Label5.TabIndex = 5
        Label5.Text = "Salesman Code:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.75F)
        Label4.Location = New Point(9, 116)
        Label4.Name = "Label4"
        Label4.Size = New Size(45, 17)
        Label4.TabIndex = 4
        Label4.Text = "Route:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.75F)
        Label3.Location = New Point(9, 86)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 17)
        Label3.TabIndex = 3
        Label3.Text = "Area Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F)
        Label2.Location = New Point(8, 56)
        Label2.Name = "Label2"
        Label2.Size = New Size(106, 17)
        Label2.TabIndex = 2
        Label2.Text = "Customer Name:"
        ' 
        ' txtCustomerCode
        ' 
        txtCustomerCode.Location = New Point(116, 22)
        txtCustomerCode.Name = "txtCustomerCode"
        txtCustomerCode.Size = New Size(207, 27)
        txtCustomerCode.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.75F)
        Label1.Location = New Point(8, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(102, 17)
        Label1.TabIndex = 0
        Label1.Text = "Customer Code:"
        ' 
        ' KryptonDataGridView1
        ' 
        KryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        KryptonDataGridView1.BorderStyle = BorderStyle.None
        KryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        KryptonDataGridView1.Columns.AddRange(New DataGridViewColumn() {Code, ProductDescription, ProductCase, Packs, Price, Discount, Amount})
        KryptonDataGridView1.Location = New Point(2, 189)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.Size = New Size(963, 176)
        KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonDataGridView1.TabIndex = 1
        ' 
        ' Code
        ' 
        Code.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        Code.HeaderText = "Code"
        Code.Name = "Code"
        Code.Width = 64
        ' 
        ' ProductDescription
        ' 
        ProductDescription.HeaderText = "Product Description"
        ProductDescription.Name = "ProductDescription"
        ' 
        ' ProductCase
        ' 
        ProductCase.HeaderText = "Case"
        ProductCase.Name = "ProductCase"
        ' 
        ' Packs
        ' 
        Packs.HeaderText = "Packs"
        Packs.Name = "Packs"
        ' 
        ' Price
        ' 
        Price.HeaderText = "Price"
        Price.Name = "Price"
        ' 
        ' Discount
        ' 
        Discount.HeaderText = "Discount"
        Discount.Name = "Discount"
        ' 
        ' Amount
        ' 
        Amount.HeaderText = "Amount"
        Amount.Name = "Amount"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Panel4)
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(2, 366)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(963, 94)
        Panel1.TabIndex = 2
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(btnAddMore)
        Panel4.Controls.Add(btnNoMore)
        Panel4.Controls.Add(Label21)
        Panel4.Dock = DockStyle.Fill
        Panel4.Location = New Point(321, 0)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(321, 94)
        Panel4.TabIndex = 2
        ' 
        ' btnAddMore
        ' 
        btnAddMore.BackColor = SystemColors.ActiveCaption
        btnAddMore.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddMore.Location = New Point(116, 32)
        btnAddMore.Name = "btnAddMore"
        btnAddMore.Size = New Size(87, 26)
        btnAddMore.TabIndex = 3
        btnAddMore.Text = "Add More"
        btnAddMore.UseVisualStyleBackColor = False
        ' 
        ' btnNoMore
        ' 
        btnNoMore.BackColor = SystemColors.ActiveCaption
        btnNoMore.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNoMore.Location = New Point(116, 60)
        btnNoMore.Name = "btnNoMore"
        btnNoMore.Size = New Size(87, 26)
        btnNoMore.TabIndex = 2
        btnNoMore.Text = "No More"
        btnNoMore.UseVisualStyleBackColor = False
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(89, 11)
        Label21.Name = "Label21"
        Label21.Size = New Size(139, 20)
        Label21.TabIndex = 0
        Label21.Text = "Add More Record?"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label27)
        Panel3.Controls.Add(Label26)
        Panel3.Controls.Add(lblGrossTotal)
        Panel3.Controls.Add(lblNetTotal)
        Panel3.Controls.Add(lblDiscount)
        Panel3.Controls.Add(Label22)
        Panel3.Dock = DockStyle.Right
        Panel3.Location = New Point(642, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(321, 94)
        Panel3.TabIndex = 1
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.Location = New Point(88, 37)
        Label27.Name = "Label27"
        Label27.Size = New Size(64, 17)
        Label27.TabIndex = 5
        Label27.Text = "Discount:"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(89, 63)
        Label26.Name = "Label26"
        Label26.Size = New Size(66, 17)
        Label26.TabIndex = 4
        Label26.Text = "Net Total:"
        ' 
        ' lblGrossTotal
        ' 
        lblGrossTotal.AutoSize = True
        lblGrossTotal.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblGrossTotal.Location = New Point(205, 13)
        lblGrossTotal.Name = "lblGrossTotal"
        lblGrossTotal.Size = New Size(32, 17)
        lblGrossTotal.TabIndex = 3
        lblGrossTotal.Text = "0.00"
        ' 
        ' lblNetTotal
        ' 
        lblNetTotal.AutoSize = True
        lblNetTotal.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNetTotal.Location = New Point(205, 63)
        lblNetTotal.Name = "lblNetTotal"
        lblNetTotal.Size = New Size(32, 17)
        lblNetTotal.TabIndex = 2
        lblNetTotal.Text = "0.00"
        ' 
        ' lblDiscount
        ' 
        lblDiscount.AutoSize = True
        lblDiscount.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDiscount.Location = New Point(205, 37)
        lblDiscount.Name = "lblDiscount"
        lblDiscount.Size = New Size(32, 17)
        lblDiscount.TabIndex = 1
        lblDiscount.Text = "0.00"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(87, 12)
        Label22.Name = "Label22"
        Label22.Size = New Size(78, 17)
        Label22.TabIndex = 0
        Label22.Text = "Gross Total:"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Label20)
        Panel2.Controls.Add(Label19)
        Panel2.Controls.Add(lblQuantityPacks)
        Panel2.Controls.Add(lblQuantityCase)
        Panel2.Controls.Add(Label16)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(321, 94)
        Panel2.TabIndex = 0
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(81, 39)
        Label20.Name = "Label20"
        Label20.Size = New Size(96, 17)
        Label20.TabIndex = 4
        Label20.Text = "Quantity Case:"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(80, 63)
        Label19.Name = "Label19"
        Label19.Size = New Size(102, 17)
        Label19.TabIndex = 3
        Label19.Text = "Quantity Packs:"
        ' 
        ' lblQuantityPacks
        ' 
        lblQuantityPacks.AutoSize = True
        lblQuantityPacks.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblQuantityPacks.Location = New Point(208, 63)
        lblQuantityPacks.Name = "lblQuantityPacks"
        lblQuantityPacks.Size = New Size(32, 17)
        lblQuantityPacks.TabIndex = 2
        lblQuantityPacks.Text = "0.00"
        ' 
        ' lblQuantityCase
        ' 
        lblQuantityCase.AutoSize = True
        lblQuantityCase.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblQuantityCase.Location = New Point(208, 39)
        lblQuantityCase.Name = "lblQuantityCase"
        lblQuantityCase.Size = New Size(32, 17)
        lblQuantityCase.TabIndex = 1
        lblQuantityCase.Text = "0.00"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(90, 11)
        Label16.Name = "Label16"
        Label16.Size = New Size(136, 20)
        Label16.TabIndex = 0
        Label16.Text = "Warehouse Stocks"
        ' 
        ' CreateSalesDataEntry
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(966, 461)
        Controls.Add(Panel1)
        Controls.Add(KryptonDataGridView1)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.Fixed3D
        KeyPreview = True
        MaximizeBox = False
        MinimizeBox = False
        Name = "CreateSalesDataEntry"
        SizeGripStyle = SizeGripStyle.Hide
        StartPosition = FormStartPosition.CenterScreen
        Text = "CreateSalesDataEntry"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerCode As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtTerms As TextBox
    Friend WithEvents txtDiscountRate As TextBox
    Friend WithEvents txtInvoiceDate As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtSalesInvoice As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtCRLbal As TextBox
    Friend WithEvents txtPdc As TextBox
    Friend WithEvents txtAr As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCRLimit As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Code As DataGridViewTextBoxColumn
    Friend WithEvents ProductDescription As DataGridViewTextBoxColumn
    Friend WithEvents ProductCase As DataGridViewTextBoxColumn
    Friend WithEvents Packs As DataGridViewTextBoxColumn
    Friend WithEvents Price As DataGridViewTextBoxColumn
    Friend WithEvents Discount As DataGridViewTextBoxColumn
    Friend WithEvents Amount As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents lblQuantityPacks As Label
    Friend WithEvents lblQuantityCase As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents btnAddMore As Button
    Friend WithEvents btnNoMore As Button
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
End Class
