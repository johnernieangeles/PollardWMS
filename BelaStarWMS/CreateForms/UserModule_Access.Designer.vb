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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnsync = New System.Windows.Forms.Button()
        Me.dgvUsersModuleAccess = New System.Windows.Forms.DataGridView()
        Me.cboxUserSync = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnRemoveAll = New System.Windows.Forms.Button()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.btnAddAll = New System.Windows.Forms.Button()
        Me.dgvUsersModuleSelection = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.dgvUsersModuleAccess, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvUsersModuleSelection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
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
        'dgvUsersModuleAccess
        '
        Me.dgvUsersModuleAccess.AllowUserToAddRows = False
        Me.dgvUsersModuleAccess.AllowUserToDeleteRows = False
        Me.dgvUsersModuleAccess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUsersModuleAccess.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvUsersModuleAccess.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvUsersModuleAccess.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvUsersModuleAccess.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsersModuleAccess.GridColor = System.Drawing.Color.White
        Me.dgvUsersModuleAccess.Location = New System.Drawing.Point(0, 22)
        Me.dgvUsersModuleAccess.Name = "dgvUsersModuleAccess"
        Me.dgvUsersModuleAccess.ReadOnly = True
        Me.dgvUsersModuleAccess.RowHeadersWidth = 10
        Me.dgvUsersModuleAccess.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsersModuleAccess.Size = New System.Drawing.Size(376, 514)
        Me.dgvUsersModuleAccess.TabIndex = 0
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
        'dgvUsersModuleSelection
        '
        Me.dgvUsersModuleSelection.AllowUserToAddRows = False
        Me.dgvUsersModuleSelection.AllowUserToDeleteRows = False
        Me.dgvUsersModuleSelection.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUsersModuleSelection.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvUsersModuleSelection.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvUsersModuleSelection.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvUsersModuleSelection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsersModuleSelection.GridColor = System.Drawing.Color.White
        Me.dgvUsersModuleSelection.Location = New System.Drawing.Point(0, 22)
        Me.dgvUsersModuleSelection.Name = "dgvUsersModuleSelection"
        Me.dgvUsersModuleSelection.ReadOnly = True
        Me.dgvUsersModuleSelection.RowHeadersWidth = 10
        Me.dgvUsersModuleSelection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsersModuleSelection.Size = New System.Drawing.Size(376, 514)
        Me.dgvUsersModuleSelection.TabIndex = 0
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
        'UserModule_Access
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(824, 647)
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
        CType(Me.dgvUsersModuleAccess, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvUsersModuleSelection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnsync As Button
    Friend WithEvents dgvUsersModuleAccess As DataGridView
    Friend WithEvents cboxUserSync As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnRemoveAll As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnAddAll As Button
    Friend WithEvents dgvUsersModuleSelection As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents Label1 As Label
End Class
