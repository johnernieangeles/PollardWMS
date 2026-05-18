<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SelectAccountReceivables
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvARList = New Krypton.Toolkit.KryptonDataGridView()
        CType(Me.dgvARList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvARList
        '
        Me.dgvARList.AllowUserToAddRows = False
        Me.dgvARList.AllowUserToDeleteRows = False
        Me.dgvARList.AllowUserToOrderColumns = True
        Me.dgvARList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvARList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvARList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvARList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvARList.Location = New System.Drawing.Point(0, 0)
        Me.dgvARList.MultiSelect = False
        Me.dgvARList.Name = "dgvARList"
        Me.dgvARList.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvARList.ReadOnly = True
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvARList.RowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvARList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvARList.Size = New System.Drawing.Size(910, 450)
        Me.dgvARList.StateCommon.Background.Color1 = System.Drawing.Color.White
        Me.dgvARList.StateCommon.Background.Color2 = System.Drawing.Color.White
        Me.dgvARList.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.dgvARList.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.dgvARList.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.White
        Me.dgvARList.StateCommon.HeaderColumn.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvARList.StateCommon.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dgvARList.StateCommon.HeaderRow.Back.Color2 = System.Drawing.Color.White
        Me.dgvARList.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dgvARList.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.White
        Me.dgvARList.TabIndex = 1
        '
        'SelectAccountReceivables
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(910, 450)
        Me.Controls.Add(Me.dgvARList)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SelectAccountReceivables"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "SelectAccountReceivables"
        CType(Me.dgvARList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvARList As Krypton.Toolkit.KryptonDataGridView
End Class
