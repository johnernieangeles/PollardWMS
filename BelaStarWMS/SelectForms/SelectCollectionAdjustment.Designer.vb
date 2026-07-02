<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SelectCollectionAdjustment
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvColAdj = New Krypton.Toolkit.KryptonDataGridView()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.btnDELETE = New System.Windows.Forms.Button()
        Me.btnFIND = New System.Windows.Forms.Button()
        Me.KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnCancel = New System.Windows.Forms.Button()
        CType(Me.dgvColAdj, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvColAdj
        '
        Me.dgvColAdj.AllowUserToAddRows = False
        Me.dgvColAdj.AllowUserToDeleteRows = False
        Me.dgvColAdj.AllowUserToOrderColumns = True
        Me.dgvColAdj.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvColAdj.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvColAdj.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvColAdj.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvColAdj.Location = New System.Drawing.Point(0, 33)
        Me.dgvColAdj.MultiSelect = False
        Me.dgvColAdj.Name = "dgvColAdj"
        Me.dgvColAdj.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvColAdj.ReadOnly = True
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvColAdj.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvColAdj.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvColAdj.Size = New System.Drawing.Size(994, 361)
        Me.dgvColAdj.StateCommon.Background.Color1 = System.Drawing.Color.White
        Me.dgvColAdj.StateCommon.Background.Color2 = System.Drawing.Color.White
        Me.dgvColAdj.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.dgvColAdj.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.dgvColAdj.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.White
        Me.dgvColAdj.StateCommon.HeaderColumn.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvColAdj.StateCommon.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dgvColAdj.StateCommon.HeaderRow.Back.Color2 = System.Drawing.Color.White
        Me.dgvColAdj.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dgvColAdj.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.White
        Me.dgvColAdj.TabIndex = 2
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.btnCancel)
        Me.KryptonPanel2.Controls.Add(Me.btnDELETE)
        Me.KryptonPanel2.Controls.Add(Me.btnFIND)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 394)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(994, 56)
        Me.KryptonPanel2.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel2.TabIndex = 3
        '
        'btnDELETE
        '
        Me.btnDELETE.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnDELETE.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnDELETE.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDELETE.Enabled = False
        Me.btnDELETE.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnDELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDELETE.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDELETE.ForeColor = System.Drawing.Color.White
        Me.btnDELETE.Location = New System.Drawing.Point(187, 10)
        Me.btnDELETE.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnDELETE.Name = "btnDELETE"
        Me.btnDELETE.Size = New System.Drawing.Size(195, 37)
        Me.btnDELETE.TabIndex = 12
        Me.btnDELETE.Text = "DELETE"
        Me.btnDELETE.UseVisualStyleBackColor = False
        '
        'btnFIND
        '
        Me.btnFIND.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnFIND.BackColor = System.Drawing.Color.White
        Me.btnFIND.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFIND.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnFIND.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFIND.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFIND.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnFIND.Location = New System.Drawing.Point(404, 10)
        Me.btnFIND.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnFIND.Name = "btnFIND"
        Me.btnFIND.Size = New System.Drawing.Size(195, 37)
        Me.btnFIND.TabIndex = 13
        Me.btnFIND.Text = "FIND"
        Me.btnFIND.UseVisualStyleBackColor = False
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.Label1)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(994, 33)
        Me.KryptonPanel1.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel1.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(386, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(213, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Collection Adjustment"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(620, 10)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(195, 37)
        Me.btnCancel.TabIndex = 14
        Me.btnCancel.Text = "CANCEL"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'SelectCollectionAdjustment
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(994, 450)
        Me.ControlBox = False
        Me.Controls.Add(Me.dgvColAdj)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.Controls.Add(Me.KryptonPanel2)
        Me.Name = "SelectCollectionAdjustment"
        Me.Text = "SelectCollectionAdjustmen"
        CType(Me.dgvColAdj, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        Me.KryptonPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvColAdj As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDELETE As Button
    Friend WithEvents btnFIND As Button
    Friend WithEvents btnCancel As Button
End Class
