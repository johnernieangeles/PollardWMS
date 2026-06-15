<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserModule_Access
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnsync = New System.Windows.Forms.Button()
        Me.cboxUserSync = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dgvUsersModuleAccess = New Krypton.Toolkit.KryptonDataGridView()
        Me.btnRemoveAll = New System.Windows.Forms.Button()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.btnAddAll = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvUsersModuleSelection = New Krypton.Toolkit.KryptonDataGridView()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvUsersModuleAccess, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvUsersModuleSelection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnsync
        '
        Me.btnsync.Location = New System.Drawing.Point(515, 64)
        Me.btnsync.Name = "btnsync"
        Me.btnsync.Size = New System.Drawing.Size(54, 23)
        Me.btnsync.TabIndex = 23
        Me.btnsync.Text = "Sync"
        Me.btnsync.UseVisualStyleBackColor = True
        '
        'cboxUserSync
        '
        Me.cboxUserSync.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboxUserSync.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboxUserSync.DisplayMember = "UsersFullName"
        Me.cboxUserSync.FormattingEnabled = True
        Me.cboxUserSync.Location = New System.Drawing.Point(246, 64)
        Me.cboxUserSync.Name = "cboxUserSync"
        Me.cboxUserSync.Size = New System.Drawing.Size(260, 21)
        Me.cboxUserSync.TabIndex = 22
        Me.cboxUserSync.ValueMember = "UsersId"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvUsersModuleAccess)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(435, 102)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(376, 536)
        Me.GroupBox2.TabIndex = 17
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "USERS ACCESS"
        '
        'dgvUsersModuleAccess
        '
        Me.dgvUsersModuleAccess.AllowUserToAddRows = False
        Me.dgvUsersModuleAccess.AllowUserToDeleteRows = False
        Me.dgvUsersModuleAccess.AllowUserToOrderColumns = True
        Me.dgvUsersModuleAccess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUsersModuleAccess.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvUsersModuleAccess.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvUsersModuleAccess.Location = New System.Drawing.Point(0, 20)
        Me.dgvUsersModuleAccess.MultiSelect = False
        Me.dgvUsersModuleAccess.Name = "dgvUsersModuleAccess"
        Me.dgvUsersModuleAccess.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvUsersModuleAccess.ReadOnly = True
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvUsersModuleAccess.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvUsersModuleAccess.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsersModuleAccess.Size = New System.Drawing.Size(376, 514)
        Me.dgvUsersModuleAccess.StateCommon.Background.Color1 = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.StateCommon.Background.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.dgvUsersModuleAccess.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.dgvUsersModuleAccess.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.StateCommon.HeaderColumn.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvUsersModuleAccess.StateCommon.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dgvUsersModuleAccess.StateCommon.HeaderRow.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dgvUsersModuleAccess.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.TabIndex = 4
        '
        'btnRemoveAll
        '
        Me.btnRemoveAll.Location = New System.Drawing.Point(394, 330)
        Me.btnRemoveAll.Name = "btnRemoveAll"
        Me.btnRemoveAll.Size = New System.Drawing.Size(38, 29)
        Me.btnRemoveAll.TabIndex = 21
        Me.btnRemoveAll.Text = "<<"
        Me.btnRemoveAll.UseVisualStyleBackColor = True
        '
        'btnRemove
        '
        Me.btnRemove.Location = New System.Drawing.Point(394, 295)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(38, 29)
        Me.btnRemove.TabIndex = 20
        Me.btnRemove.Text = "<"
        Me.btnRemove.UseVisualStyleBackColor = True
        '
        'btnAddAll
        '
        Me.btnAddAll.Location = New System.Drawing.Point(394, 229)
        Me.btnAddAll.Name = "btnAddAll"
        Me.btnAddAll.Size = New System.Drawing.Size(38, 29)
        Me.btnAddAll.TabIndex = 19
        Me.btnAddAll.Text = ">>"
        Me.btnAddAll.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvUsersModuleSelection)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 102)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(376, 536)
        Me.GroupBox1.TabIndex = 16
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "USERS MODULE SELECTION"
        '
        'dgvUsersModuleSelection
        '
        Me.dgvUsersModuleSelection.AllowUserToAddRows = False
        Me.dgvUsersModuleSelection.AllowUserToDeleteRows = False
        Me.dgvUsersModuleSelection.AllowUserToOrderColumns = True
        Me.dgvUsersModuleSelection.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUsersModuleSelection.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedHeaders
        Me.dgvUsersModuleSelection.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvUsersModuleSelection.Location = New System.Drawing.Point(0, 20)
        Me.dgvUsersModuleSelection.MultiSelect = False
        Me.dgvUsersModuleSelection.Name = "dgvUsersModuleSelection"
        Me.dgvUsersModuleSelection.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Blue
        Me.dgvUsersModuleSelection.ReadOnly = True
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvUsersModuleSelection.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvUsersModuleSelection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsersModuleSelection.Size = New System.Drawing.Size(376, 514)
        Me.dgvUsersModuleSelection.StateCommon.Background.Color1 = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.StateCommon.Background.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        Me.dgvUsersModuleSelection.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.dgvUsersModuleSelection.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.StateCommon.HeaderColumn.Content.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvUsersModuleSelection.StateCommon.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.dgvUsersModuleSelection.StateCommon.HeaderRow.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.dgvUsersModuleSelection.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.TabIndex = 3
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(394, 194)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(38, 29)
        Me.btnAdd.TabIndex = 18
        Me.btnAdd.Text = ">"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(177, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(440, 29)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "USERS MODULE ACCESS INFORMATION"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(123, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(123, 20)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Reference User :"
        '
        'UserModule_Access
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(824, 647)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnsync)
        Me.Controls.Add(Me.cboxUserSync)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.btnRemoveAll)
        Me.Controls.Add(Me.btnRemove)
        Me.Controls.Add(Me.btnAddAll)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnAdd)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UserModule_Access"
        Me.Text = "UserModule_Access"
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvUsersModuleAccess, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvUsersModuleSelection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnsync As Button
    Friend WithEvents cboxUserSync As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnRemoveAll As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnAddAll As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvUsersModuleSelection As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents dgvUsersModuleAccess As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents Label2 As Label
End Class
