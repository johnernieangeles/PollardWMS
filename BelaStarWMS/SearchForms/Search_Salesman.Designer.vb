<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Search_Salesman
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
        dgvSalesman = New Krypton.Toolkit.KryptonDataGridView()
        KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        btnNew = New Krypton.Toolkit.KryptonButton()
        txtSearch = New TextBox()
        KryptonLabel1 = New Krypton.Toolkit.KryptonLabel()
        CType(dgvSalesman, ComponentModel.ISupportInitialize).BeginInit()
        CType(KryptonPanel1, ComponentModel.ISupportInitialize).BeginInit()
        KryptonPanel1.SuspendLayout()
        CType(KryptonPanel2, ComponentModel.ISupportInitialize).BeginInit()
        KryptonPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvSalesman
        ' 
        dgvSalesman.AllowUserToAddRows = False
        dgvSalesman.AllowUserToDeleteRows = False
        dgvSalesman.AllowUserToOrderColumns = True
        dgvSalesman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        dgvSalesman.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedHeaders
        dgvSalesman.BorderStyle = BorderStyle.None
        dgvSalesman.Dock = DockStyle.Fill
        dgvSalesman.Location = New Point(0, 42)
        dgvSalesman.MultiSelect = False
        dgvSalesman.Name = "dgvSalesman"
        dgvSalesman.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        dgvSalesman.ReadOnly = True
        dgvSalesman.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSalesman.Size = New Size(1564, 669)
        dgvSalesman.StateCommon.Background.Color1 = Color.White
        dgvSalesman.StateCommon.Background.Color2 = Color.White
        dgvSalesman.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        dgvSalesman.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(CByte(98), CByte(168), CByte(126))
        dgvSalesman.StateCommon.HeaderColumn.Back.Color2 = Color.White
        dgvSalesman.StateCommon.HeaderColumn.Content.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dgvSalesman.StateCommon.HeaderRow.Back.Color1 = Color.FromArgb(CByte(210), CByte(240), CByte(225))
        dgvSalesman.StateCommon.HeaderRow.Back.Color2 = Color.White
        dgvSalesman.StateSelected.DataCell.Back.Color1 = Color.FromArgb(CByte(210), CByte(240), CByte(225))
        dgvSalesman.StateSelected.DataCell.Back.Color2 = Color.White
        dgvSalesman.TabIndex = 0
        ' 
        ' KryptonPanel1
        ' 
        KryptonPanel1.Controls.Add(dgvSalesman)
        KryptonPanel1.Controls.Add(KryptonPanel2)
        KryptonPanel1.Dock = DockStyle.Fill
        KryptonPanel1.Location = New Point(0, 0)
        KryptonPanel1.Name = "KryptonPanel1"
        KryptonPanel1.Size = New Size(1564, 711)
        KryptonPanel1.TabIndex = 3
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
        KryptonPanel2.StateCommon.Color1 = Color.FromArgb(CByte(210), CByte(240), CByte(225))
        KryptonPanel2.TabIndex = 1
        ' 
        ' btnNew
        ' 
        btnNew.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnNew.Location = New Point(1419, 9)
        btnNew.Name = "btnNew"
        btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        btnNew.Size = New Size(90, 25)
        btnNew.StateCommon.Back.Color1 = Color.White
        btnNew.StateCommon.Back.Color2 = Color.White
        btnNew.StateCommon.Border.Color1 = Color.FromArgb(CByte(180), CByte(220), CByte(200))
        btnNew.StateCommon.Border.Color2 = Color.FromArgb(CByte(180), CByte(220), CByte(200))
        btnNew.StateCommon.Border.Rounding = 8F
        btnNew.StateCommon.Content.ShortText.Color1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        btnNew.StateCommon.Content.ShortText.Color2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        btnNew.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNew.StatePressed.Back.Color1 = Color.FromArgb(CByte(220), CByte(240), CByte(230))
        btnNew.StatePressed.Back.Color2 = Color.FromArgb(CByte(220), CByte(240), CByte(230))
        btnNew.StateTracking.Back.Color1 = Color.FromArgb(CByte(245), CByte(252), CByte(248))
        btnNew.StateTracking.Back.Color2 = Color.FromArgb(CByte(245), CByte(252), CByte(248))
        btnNew.TabIndex = 3
        btnNew.Values.DropDownArrowColor = Color.Empty
        btnNew.Values.Text = "NEW"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(73, 12)
        txtSearch.Name = "txtSearch"
        'txtSearch.PlaceholderText = "SEARCH"
        txtSearch.Size = New Size(301, 23)
        txtSearch.TabIndex = 2
        ' 
        ' KryptonLabel1
        ' 
        KryptonLabel1.Location = New Point(0, 12)
        KryptonLabel1.Name = "KryptonLabel1"
        KryptonLabel1.Size = New Size(90, 25)
        KryptonLabel1.StateCommon.ShortText.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        KryptonLabel1.TabIndex = 1
        KryptonLabel1.Values.Text = "SEARCH : "
        ' 
        ' Search_Salesman
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1564, 711)
        Controls.Add(KryptonPanel1)
        Name = "Search_Salesman"
        Text = "Search_Salesman"
        CType(dgvSalesman, ComponentModel.ISupportInitialize).EndInit()
        CType(KryptonPanel1, ComponentModel.ISupportInitialize).EndInit()
        KryptonPanel1.ResumeLayout(False)
        CType(KryptonPanel2, ComponentModel.ISupportInitialize).EndInit()
        KryptonPanel2.ResumeLayout(False)
        KryptonPanel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvSalesman As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents KryptonLabel1 As Krypton.Toolkit.KryptonLabel
End Class
