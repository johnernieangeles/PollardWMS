<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Search_Customer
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
        Me.KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        Me.dgvCustomer = New Krypton.Toolkit.KryptonDataGridView()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.KryptonLabel2 = New Krypton.Toolkit.KryptonLabel()
        Me.cboSalesMan = New System.Windows.Forms.ComboBox()
        Me.btnExit = New Krypton.Toolkit.KryptonButton()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        CType(Me.dgvCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.dgvCustomer)
        Me.KryptonPanel1.Controls.Add(Me.KryptonPanel2)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(1341, 616)
        Me.KryptonPanel1.TabIndex = 0
        '
        'dgvCustomer
        '
        Me.dgvCustomer.AllowUserToAddRows = False
        Me.dgvCustomer.AllowUserToDeleteRows = False
        Me.dgvCustomer.AllowUserToOrderColumns = True
        Me.dgvCustomer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.dgvCustomer.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvCustomer.ColumnHeadersHeight = 36
        Me.dgvCustomer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvCustomer.Location = New System.Drawing.Point(0, 36)
        Me.dgvCustomer.MultiSelect = False
        Me.dgvCustomer.Name = "dgvCustomer"
        Me.dgvCustomer.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvCustomer.ReadOnly = True
        Me.dgvCustomer.RowHeadersWidth = 51
        Me.dgvCustomer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCustomer.Size = New System.Drawing.Size(1341, 580)
        Me.dgvCustomer.TabIndex = 0
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.KryptonLabel2)
        Me.KryptonPanel2.Controls.Add(Me.cboSalesMan)
        Me.KryptonPanel2.Controls.Add(Me.btnExit)
        Me.KryptonPanel2.Controls.Add(Me.btnNew)
        Me.KryptonPanel2.Controls.Add(Me.txtSearch)
        Me.KryptonPanel2.Controls.Add(Me.KryptonLabel1)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(1341, 36)
        Me.KryptonPanel2.TabIndex = 1
        '
        'KryptonLabel2
        '
        Me.KryptonLabel2.Location = New System.Drawing.Point(418, 9)
        Me.KryptonLabel2.Name = "KryptonLabel2"
        Me.KryptonLabel2.Size = New System.Drawing.Size(113, 24)
        Me.KryptonLabel2.TabIndex = 8
        Me.KryptonLabel2.Values.Text = "SALESMAN CODE : "
        '
        'cboSalesMan
        '
        Me.cboSalesMan.FormattingEnabled = True
        Me.cboSalesMan.Location = New System.Drawing.Point(533, 10)
        Me.cboSalesMan.Name = "cboSalesMan"
        Me.cboSalesMan.Size = New System.Drawing.Size(267, 21)
        Me.cboSalesMan.TabIndex = 7
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Location = New System.Drawing.Point(1132, 8)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnExit.Size = New System.Drawing.Size(77, 22)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnExit.Values.Text = "EXIT"
        '
        'btnNew
        '
        Me.btnNew.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNew.Location = New System.Drawing.Point(1216, 8)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnNew.Size = New System.Drawing.Size(77, 22)
        Me.btnNew.TabIndex = 3
        Me.btnNew.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnNew.Values.Text = "NEW"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(54, 10)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(259, 20)
        Me.txtSearch.TabIndex = 2
        '
        'KryptonLabel1
        '
        Me.KryptonLabel1.Location = New System.Drawing.Point(0, 10)
        Me.KryptonLabel1.Name = "KryptonLabel1"
        Me.KryptonLabel1.Size = New System.Drawing.Size(77, 24)
        Me.KryptonLabel1.TabIndex = 1
        Me.KryptonLabel1.Values.Text = "SEARCH : "
        '
        'Search_Customer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1341, 616)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.Name = "Search_Customer"
        Me.Text = "Search_Customer"
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        CType(Me.dgvCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        Me.KryptonPanel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents dgvCustomer As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnExit As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonLabel2 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents cboSalesMan As ComboBox
End Class
