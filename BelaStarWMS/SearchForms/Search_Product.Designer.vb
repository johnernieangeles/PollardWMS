<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Search_Product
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
        dgvProduct = New Krypton.Toolkit.KryptonDataGridView()
        KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        btnNew = New Krypton.Toolkit.KryptonButton()
        txtSearch = New TextBox()
        KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(dgvProduct, ComponentModel.ISupportInitialize).BeginInit()
        CType(KryptonPanel1, ComponentModel.ISupportInitialize).BeginInit()
        KryptonPanel1.SuspendLayout()
        CType(KryptonPanel2, ComponentModel.ISupportInitialize).BeginInit()
        KryptonPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvProduct
        ' 
        dgvProduct.AllowUserToAddRows = False
        dgvProduct.AllowUserToDeleteRows = False
        dgvProduct.AllowUserToOrderColumns = True
        dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        dgvProduct.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedHeaders
        dgvProduct.BorderStyle = BorderStyle.None
        dgvProduct.Dock = DockStyle.Fill
        dgvProduct.Location = New Point(0, 42)
        dgvProduct.MultiSelect = False
        dgvProduct.Name = "dgvProduct"
        dgvProduct.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        dgvProduct.ReadOnly = True
        dgvProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProduct.Size = New Size(1564, 669)
        dgvProduct.TabIndex = 0
        ' 
        ' KryptonPanel1
        ' 
        KryptonPanel1.Controls.Add(dgvProduct)
        KryptonPanel1.Controls.Add(KryptonPanel2)
        KryptonPanel1.Dock = DockStyle.Fill
        KryptonPanel1.Location = New Point(0, 0)
        KryptonPanel1.Name = "KryptonPanel1"
        KryptonPanel1.Size = New Size(1564, 711)
        KryptonPanel1.TabIndex = 1
        ' 
        ' KryptonPanel2
        ' 
        KryptonPanel2.Controls.Add(btnNew)
        KryptonPanel2.Controls.Add(txtSearch)
        KryptonPanel2.Controls.Add(KryptonLabel1)
        KryptonPanel2.Dock = DockStyle.Top
        KryptonPanel2.Location = New Point(0, 0)
        KryptonPanel2.Name = "KryptonPanel2"
        KryptonPanel2.Size = New Size(1564, 42)
        KryptonPanel2.TabIndex = 1
        ' 
        ' btnNew
        ' 
        btnNew.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnNew.Location = New Point(1419, 9)
        btnNew.Name = "btnNew"
        btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        btnNew.Size = New Size(90, 25)
        btnNew.TabIndex = 3
        btnNew.Values.DropDownArrowColor = Color.Empty
        btnNew.Values.Text = "NEW"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(63, 11)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(301, 23)
        txtSearch.TabIndex = 2
        ' 
        ' KryptonLabel1
        ' 
        KryptonLabel1.Location = New Point(0, 12)
        KryptonLabel1.Name = "KryptonLabel1"
        KryptonLabel1.Size = New Size(90, 25)
        KryptonLabel1.TabIndex = 1
        KryptonLabel1.Values.Text = "SEARCH : "
        ' 
        ' Search_Product
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1564, 711)
        Controls.Add(KryptonPanel1)
        Name = "Search_Product"
        Text = "Search_Product"
        CType(dgvProduct, ComponentModel.ISupportInitialize).EndInit()
        CType(KryptonPanel1, ComponentModel.ISupportInitialize).EndInit()
        KryptonPanel1.ResumeLayout(False)
        CType(KryptonPanel2, ComponentModel.ISupportInitialize).EndInit()
        KryptonPanel2.ResumeLayout(False)
        KryptonPanel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvProduct As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
End Class
