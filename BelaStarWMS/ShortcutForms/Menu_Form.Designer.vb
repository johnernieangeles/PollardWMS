<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Menu_Form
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
        MenuStrip1 = New MenuStrip()
        FILEToolStripMenuItem = New ToolStripMenuItem()
        ProductToolStripMenuItem = New ToolStripMenuItem()
        CustomerToolStripMenuItem = New ToolStripMenuItem()
        CategoryToolStripMenuItem = New ToolStripMenuItem()
        SalesmanToolStripMenuItem = New ToolStripMenuItem()
        DiscountToolStripMenuItem = New ToolStripMenuItem()
        RouteToolStripMenuItem = New ToolStripMenuItem()
        TransactionToolStripMenuItem = New ToolStripMenuItem()
        PurchaseOrderToolStripMenuItem = New ToolStripMenuItem()
        WarehouseReceivingToolStripMenuItem = New ToolStripMenuItem()
        PurchaseAdjustmentToolStripMenuItem = New ToolStripMenuItem()
        SalesDataEntryToolStripMenuItem = New ToolStripMenuItem()
        InvoicingPrintingToolStripMenuItem = New ToolStripMenuItem()
        SalesAdjustmentToolStripMenuItem = New ToolStripMenuItem()
        LoadingSummaryToolStripMenuItem = New ToolStripMenuItem()
        ReceivablesToolStripMenuItem = New ToolStripMenuItem()
        Report1ToolStripMenuItem = New ToolStripMenuItem()
        Report2ToolStripMenuItem = New ToolStripMenuItem()
        InventoryToolStripMenuItem = New ToolStripMenuItem()
        WAREHOUSEINVENTORYToolStripMenuItem = New ToolStripMenuItem()
        MasterfileToolStripMenuItem = New ToolStripMenuItem()
        UsersToolStripMenuItem = New ToolStripMenuItem()
        Panel1 = New Panel()
        UserLabel = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        MenuStrip1.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.White
        MenuStrip1.Dock = DockStyle.Fill
        MenuStrip1.Font = New Font("Segoe UI", 9F)
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FILEToolStripMenuItem, TransactionToolStripMenuItem, ReceivablesToolStripMenuItem, Report1ToolStripMenuItem, Report2ToolStripMenuItem, InventoryToolStripMenuItem, MasterfileToolStripMenuItem, UsersToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(8, 3, 0, 3)
        MenuStrip1.Size = New Size(1346, 47)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FILEToolStripMenuItem
        ' 
        FILEToolStripMenuItem.BackColor = Color.White
        FILEToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ProductToolStripMenuItem, CustomerToolStripMenuItem, CategoryToolStripMenuItem, SalesmanToolStripMenuItem, DiscountToolStripMenuItem, RouteToolStripMenuItem})
        FILEToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FILEToolStripMenuItem.ForeColor = Color.Black
        FILEToolStripMenuItem.Name = "FILEToolStripMenuItem"
        FILEToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        FILEToolStripMenuItem.Size = New Size(53, 41)
        FILEToolStripMenuItem.Text = "File"
        ' 
        ' ProductToolStripMenuItem
        ' 
        ProductToolStripMenuItem.BackColor = Color.White
        ProductToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ProductToolStripMenuItem.ForeColor = Color.Black
        ProductToolStripMenuItem.Name = "ProductToolStripMenuItem"
        ProductToolStripMenuItem.Size = New Size(149, 24)
        ProductToolStripMenuItem.Text = "Product"
        ' 
        ' CustomerToolStripMenuItem
        ' 
        CustomerToolStripMenuItem.BackColor = Color.White
        CustomerToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CustomerToolStripMenuItem.ForeColor = Color.Black
        CustomerToolStripMenuItem.Name = "CustomerToolStripMenuItem"
        CustomerToolStripMenuItem.Size = New Size(149, 24)
        CustomerToolStripMenuItem.Text = "Customer"
        ' 
        ' CategoryToolStripMenuItem
        ' 
        CategoryToolStripMenuItem.BackColor = Color.White
        CategoryToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CategoryToolStripMenuItem.ForeColor = Color.Black
        CategoryToolStripMenuItem.Name = "CategoryToolStripMenuItem"
        CategoryToolStripMenuItem.Size = New Size(149, 24)
        CategoryToolStripMenuItem.Text = "Category"
        ' 
        ' SalesmanToolStripMenuItem
        ' 
        SalesmanToolStripMenuItem.BackColor = Color.White
        SalesmanToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SalesmanToolStripMenuItem.ForeColor = Color.Black
        SalesmanToolStripMenuItem.Name = "SalesmanToolStripMenuItem"
        SalesmanToolStripMenuItem.Size = New Size(149, 24)
        SalesmanToolStripMenuItem.Text = "Salesman"
        ' 
        ' DiscountToolStripMenuItem
        ' 
        DiscountToolStripMenuItem.BackColor = Color.White
        DiscountToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DiscountToolStripMenuItem.ForeColor = Color.Black
        DiscountToolStripMenuItem.Name = "DiscountToolStripMenuItem"
        DiscountToolStripMenuItem.Size = New Size(149, 24)
        DiscountToolStripMenuItem.Text = "Discount"
        ' 
        ' RouteToolStripMenuItem
        ' 
        RouteToolStripMenuItem.BackColor = Color.White
        RouteToolStripMenuItem.Font = New Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RouteToolStripMenuItem.ForeColor = Color.Black
        RouteToolStripMenuItem.Name = "RouteToolStripMenuItem"
        RouteToolStripMenuItem.Size = New Size(149, 24)
        RouteToolStripMenuItem.Text = "Route"
        ' 
        ' TransactionToolStripMenuItem
        ' 
        TransactionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {PurchaseOrderToolStripMenuItem, WarehouseReceivingToolStripMenuItem, PurchaseAdjustmentToolStripMenuItem, SalesDataEntryToolStripMenuItem, InvoicingPrintingToolStripMenuItem, SalesAdjustmentToolStripMenuItem, LoadingSummaryToolStripMenuItem})
        TransactionToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TransactionToolStripMenuItem.ForeColor = Color.Black
        TransactionToolStripMenuItem.Name = "TransactionToolStripMenuItem"
        TransactionToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        TransactionToolStripMenuItem.Size = New Size(111, 41)
        TransactionToolStripMenuItem.Text = "Transaction"
        ' 
        ' PurchaseOrderToolStripMenuItem
        ' 
        PurchaseOrderToolStripMenuItem.Name = "PurchaseOrderToolStripMenuItem"
        PurchaseOrderToolStripMenuItem.Size = New Size(236, 26)
        PurchaseOrderToolStripMenuItem.Text = "Purchase Order"
        ' 
        ' WarehouseReceivingToolStripMenuItem
        ' 
        WarehouseReceivingToolStripMenuItem.Name = "WarehouseReceivingToolStripMenuItem"
        WarehouseReceivingToolStripMenuItem.Size = New Size(236, 26)
        WarehouseReceivingToolStripMenuItem.Text = "Warehouse Receiving"
        ' 
        ' PurchaseAdjustmentToolStripMenuItem
        ' 
        PurchaseAdjustmentToolStripMenuItem.Name = "PurchaseAdjustmentToolStripMenuItem"
        PurchaseAdjustmentToolStripMenuItem.Size = New Size(236, 26)
        PurchaseAdjustmentToolStripMenuItem.Text = "Purchase Adjustment"
        ' 
        ' SalesDataEntryToolStripMenuItem
        ' 
        SalesDataEntryToolStripMenuItem.Name = "SalesDataEntryToolStripMenuItem"
        SalesDataEntryToolStripMenuItem.Size = New Size(236, 26)
        SalesDataEntryToolStripMenuItem.Text = "Sales Data Entry"
        ' 
        ' InvoicingPrintingToolStripMenuItem
        ' 
        InvoicingPrintingToolStripMenuItem.Name = "InvoicingPrintingToolStripMenuItem"
        InvoicingPrintingToolStripMenuItem.Size = New Size(236, 26)
        InvoicingPrintingToolStripMenuItem.Text = "Invoicing/Printing"
        ' 
        ' SalesAdjustmentToolStripMenuItem
        ' 
        SalesAdjustmentToolStripMenuItem.Name = "SalesAdjustmentToolStripMenuItem"
        SalesAdjustmentToolStripMenuItem.Size = New Size(236, 26)
        SalesAdjustmentToolStripMenuItem.Text = "Sales Adjustment"
        ' 
        ' LoadingSummaryToolStripMenuItem
        ' 
        LoadingSummaryToolStripMenuItem.Name = "LoadingSummaryToolStripMenuItem"
        LoadingSummaryToolStripMenuItem.Size = New Size(236, 26)
        LoadingSummaryToolStripMenuItem.Text = "Loading Summary"
        ' 
        ' ReceivablesToolStripMenuItem
        ' 
        ReceivablesToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ReceivablesToolStripMenuItem.ForeColor = Color.Black
        ReceivablesToolStripMenuItem.Name = "ReceivablesToolStripMenuItem"
        ReceivablesToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        ReceivablesToolStripMenuItem.Size = New Size(114, 41)
        ReceivablesToolStripMenuItem.Text = "Receivables"
        ' 
        ' Report1ToolStripMenuItem
        ' 
        Report1ToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Report1ToolStripMenuItem.ForeColor = Color.Black
        Report1ToolStripMenuItem.Name = "Report1ToolStripMenuItem"
        Report1ToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        Report1ToolStripMenuItem.Size = New Size(85, 41)
        Report1ToolStripMenuItem.Text = "Report1"
        ' 
        ' Report2ToolStripMenuItem
        ' 
        Report2ToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Report2ToolStripMenuItem.ForeColor = Color.Black
        Report2ToolStripMenuItem.Name = "Report2ToolStripMenuItem"
        Report2ToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        Report2ToolStripMenuItem.Size = New Size(88, 41)
        Report2ToolStripMenuItem.Text = "Report2"
        ' 
        ' InventoryToolStripMenuItem
        ' 
        InventoryToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {WAREHOUSEINVENTORYToolStripMenuItem})
        InventoryToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        InventoryToolStripMenuItem.ForeColor = Color.Black
        InventoryToolStripMenuItem.Name = "InventoryToolStripMenuItem"
        InventoryToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        InventoryToolStripMenuItem.Size = New Size(99, 41)
        InventoryToolStripMenuItem.Text = "Inventory"
        ' 
        ' WAREHOUSEINVENTORYToolStripMenuItem
        ' 
        WAREHOUSEINVENTORYToolStripMenuItem.Name = "WAREHOUSEINVENTORYToolStripMenuItem"
        WAREHOUSEINVENTORYToolStripMenuItem.Size = New Size(236, 26)
        WAREHOUSEINVENTORYToolStripMenuItem.Text = "Warehouse Inventory"
        ' 
        ' MasterfileToolStripMenuItem
        ' 
        MasterfileToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        MasterfileToolStripMenuItem.ForeColor = Color.Black
        MasterfileToolStripMenuItem.Name = "MasterfileToolStripMenuItem"
        MasterfileToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        MasterfileToolStripMenuItem.Size = New Size(102, 41)
        MasterfileToolStripMenuItem.Text = "Masterfile"
        ' 
        ' UsersToolStripMenuItem
        ' 
        UsersToolStripMenuItem.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UsersToolStripMenuItem.ForeColor = Color.Black
        UsersToolStripMenuItem.Name = "UsersToolStripMenuItem"
        UsersToolStripMenuItem.Padding = New Padding(4, 0, 10, 0)
        UsersToolStripMenuItem.Size = New Size(68, 41)
        UsersToolStripMenuItem.Text = "Users"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MediumSlateBlue
        Panel1.Controls.Add(UserLabel)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(4)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 5, 30, 0)
        Panel1.Size = New Size(1346, 29)
        Panel1.TabIndex = 3
        ' 
        ' UserLabel
        ' 
        UserLabel.AutoSize = True
        UserLabel.BackColor = Color.Transparent
        UserLabel.Dock = DockStyle.Right
        UserLabel.Font = New Font("Century Gothic", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UserLabel.ForeColor = Color.White
        UserLabel.Location = New Point(1246, 5)
        UserLabel.Margin = New Padding(4, 0, 4, 0)
        UserLabel.Name = "UserLabel"
        UserLabel.Size = New Size(70, 16)
        UserLabel.TabIndex = 4
        UserLabel.Text = "Welcome, "
        UserLabel.TextAlign = ContentAlignment.TopRight
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Dock = DockStyle.Left
        Label1.Font = New Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 5)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(152, 16)
        Label1.TabIndex = 3
        Label1.Text = "BELA STAR SYSTEM INC"
        Label1.TextAlign = ContentAlignment.TopRight
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(MenuStrip1)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 29)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1346, 47)
        Panel2.TabIndex = 5
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Gray
        Panel3.Controls.Add(Panel4)
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(0, 686)
        Panel3.Margin = New Padding(4)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1346, 39)
        Panel3.TabIndex = 9
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.Controls.Add(PictureBox2)
        Panel4.Controls.Add(Label3)
        Panel4.Location = New Point(370, 3)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(357, 36)
        Panel4.TabIndex = 2
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        PictureBox2.BackColor = Color.Transparent
        'PictureBox2.Image = My.Resources.Resources.Gemini_Generated_Image_wbccq5wbccq5wbcc_removebg_preview
        PictureBox2.Location = New Point(186, -1)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(108, 39)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(63, 10)
        Label3.Name = "Label3"
        Label3.Size = New Size(112, 16)
        Label3.TabIndex = 2
        Label3.Text = "POWERED BY:"
        ' 
        ' Menu_Form
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 18.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1346, 725)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Font = New Font("Microsoft Sans Serif", 11.25F)
        FormBorderStyle = FormBorderStyle.Fixed3D
        IsMdiContainer = True
        Margin = New Padding(4)
        MaximizeBox = False
        'MdiChildrenMinimizedAnchorBottom = False
        MinimizeBox = False
        Name = "Menu_Form"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Bela Star Menu"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FILEToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProductToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CustomerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CategoryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesmanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DiscountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RouteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TransactionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReceivablesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Report1ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Report2ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InventoryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MasterfileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UsersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PurchaseOrderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WarehouseReceivingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PurchaseAdjustmentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesDataEntryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InvoicingPrintingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalesAdjustmentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoadingSummaryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents UserLabel As Label
    Friend WithEvents WAREHOUSEINVENTORYToolStripMenuItem As ToolStripMenuItem
End Class
