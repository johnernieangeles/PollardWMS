<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Search_ProductCategory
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
        Me.dgvProductCategory = New Krypton.Toolkit.KryptonDataGridView()
        Me.KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.btnExit = New Krypton.Toolkit.KryptonButton()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(Me.dgvProductCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvProductCategory
        '
        Me.dgvProductCategory.AllowUserToAddRows = False
        Me.dgvProductCategory.AllowUserToDeleteRows = False
        Me.dgvProductCategory.AllowUserToOrderColumns = True
        Me.dgvProductCategory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.dgvProductCategory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvProductCategory.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvProductCategory.ColumnHeadersHeight = 36
        Me.dgvProductCategory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvProductCategory.Location = New System.Drawing.Point(0, 44)
        Me.dgvProductCategory.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvProductCategory.MultiSelect = False
        Me.dgvProductCategory.Name = "dgvProductCategory"
        Me.dgvProductCategory.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvProductCategory.ReadOnly = True
        Me.dgvProductCategory.RowHeadersWidth = 51
        Me.dgvProductCategory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProductCategory.Size = New System.Drawing.Size(1788, 714)
        Me.dgvProductCategory.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.dgvProductCategory.StateCommon.HeaderColumn.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvProductCategory.TabIndex = 0
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.dgvProductCategory)
        Me.KryptonPanel1.Controls.Add(Me.KryptonPanel2)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel1.Margin = New System.Windows.Forms.Padding(4)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(1788, 758)
        Me.KryptonPanel1.TabIndex = 2
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.btnExit)
        Me.KryptonPanel2.Controls.Add(Me.btnNew)
        Me.KryptonPanel2.Controls.Add(Me.txtSearch)
        Me.KryptonPanel2.Controls.Add(Me.KryptonLabel1)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel2.Margin = New System.Windows.Forms.Padding(4)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(1788, 44)
        Me.KryptonPanel2.TabIndex = 1
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Location = New System.Drawing.Point(1510, 10)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnExit.Size = New System.Drawing.Size(103, 27)
        Me.btnExit.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.btnExit.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.btnExit.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnExit.StateCommon.Border.Color2 = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnExit.StateCommon.Border.Rounding = 8.0!
        Me.btnExit.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnExit.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnExit.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnExit.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnExit.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnExit.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnExit.TabIndex = 5
        Me.btnExit.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnExit.Values.Text = "EXIT"
        '
        'btnNew
        '
        Me.btnNew.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNew.Location = New System.Drawing.Point(1621, 10)
        Me.btnNew.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnNew.Size = New System.Drawing.Size(103, 27)
        Me.btnNew.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.btnNew.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.btnNew.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnNew.StateCommon.Border.Color2 = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnNew.StateCommon.Border.Rounding = 8.0!
        Me.btnNew.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNew.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNew.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNew.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNew.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnNew.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnNew.TabIndex = 3
        Me.btnNew.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnNew.Values.Text = "NEW"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(105, 11)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(344, 22)
        Me.txtSearch.TabIndex = 2
        '
        'KryptonLabel1
        '
        Me.KryptonLabel1.Location = New System.Drawing.Point(5, 9)
        Me.KryptonLabel1.Margin = New System.Windows.Forms.Padding(4)
        Me.KryptonLabel1.Name = "KryptonLabel1"
        Me.KryptonLabel1.Size = New System.Drawing.Size(115, 27)
        Me.KryptonLabel1.StateCommon.ShortText.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonLabel1.TabIndex = 1
        Me.KryptonLabel1.Values.Text = "SEARCH : "
        '
        'Search_ProductCategory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1788, 758)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Search_ProductCategory"
        Me.Text = "SearchProductCategory"
        CType(Me.dgvProductCategory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        Me.KryptonPanel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvProductCategory As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents btnExit As Krypton.Toolkit.KryptonButton
End Class
