<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SearchLoadingSummary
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.cs_Inv = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cs_date = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cs_code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cs_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cs_remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cs_srcode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.DataGridView1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1410, 642)
        Me.Panel1.TabIndex = 0
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cs_Inv, Me.cs_date, Me.cs_code, Me.cs_name, Me.cs_remarks, Me.cs_srcode})
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 33)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1410, 609)
        Me.DataGridView1.TabIndex = 2
        '
        'cs_Inv
        '
        Me.cs_Inv.FillWeight = 2.601361!
        Me.cs_Inv.HeaderText = "CS_INVNO"
        Me.cs_Inv.Name = "cs_Inv"
        Me.cs_Inv.ReadOnly = True
        Me.cs_Inv.Width = 150
        '
        'cs_date
        '
        Me.cs_date.FillWeight = 5.215431!
        Me.cs_date.HeaderText = "CS_DATE"
        Me.cs_date.Name = "cs_date"
        Me.cs_date.ReadOnly = True
        Me.cs_date.Width = 125
        '
        'cs_code
        '
        Me.cs_code.FillWeight = 10.52442!
        Me.cs_code.HeaderText = "CS_CODE"
        Me.cs_code.Name = "cs_code"
        Me.cs_code.ReadOnly = True
        '
        'cs_name
        '
        Me.cs_name.FillWeight = 127.0917!
        Me.cs_name.HeaderText = "CS_NAME"
        Me.cs_name.Name = "cs_name"
        Me.cs_name.ReadOnly = True
        Me.cs_name.Width = 300
        '
        'cs_remarks
        '
        Me.cs_remarks.FillWeight = 149.9986!
        Me.cs_remarks.HeaderText = "CS_REMARKS"
        Me.cs_remarks.Name = "cs_remarks"
        '
        'cs_srcode
        '
        Me.cs_srcode.FillWeight = 304.5686!
        Me.cs_srcode.HeaderText = "CS_SRCODE"
        Me.cs_srcode.Name = "cs_srcode"
        Me.cs_srcode.ReadOnly = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1410, 33)
        Me.Panel2.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(191, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "ESC : CLOSE FORM"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(162, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "F1 : VIEW MARK INVOICE"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(698, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(74, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "RECORD : "
        '
        'SearchLoadingSummary
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1410, 642)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SearchLoadingSummary"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SearchLoadingSummary"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cs_Inv As DataGridViewTextBoxColumn
    Friend WithEvents cs_date As DataGridViewTextBoxColumn
    Friend WithEvents cs_code As DataGridViewTextBoxColumn
    Friend WithEvents cs_name As DataGridViewTextBoxColumn
    Friend WithEvents cs_remarks As DataGridViewTextBoxColumn
    Friend WithEvents cs_srcode As DataGridViewTextBoxColumn
End Class
