<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Report_perCustomerSKU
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.cbSalesman = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDateTo = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.btnClose = New Krypton.Toolkit.KryptonButton()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtCustCode = New System.Windows.Forms.TextBox()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.Label1)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(1494, 33)
        Me.KryptonPanel1.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel1.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(555, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(308, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sales Report Per Customer/SKU"
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.Label5)
        Me.KryptonPanel2.Controls.Add(Me.txtCustCode)
        Me.KryptonPanel2.Controls.Add(Me.cbSalesman)
        Me.KryptonPanel2.Controls.Add(Me.Label4)
        Me.KryptonPanel2.Controls.Add(Me.dtpDateTo)
        Me.KryptonPanel2.Controls.Add(Me.Label3)
        Me.KryptonPanel2.Controls.Add(Me.dtpDateFrom)
        Me.KryptonPanel2.Controls.Add(Me.btnClose)
        Me.KryptonPanel2.Controls.Add(Me.btnNew)
        Me.KryptonPanel2.Controls.Add(Me.Label2)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 33)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(1494, 33)
        Me.KryptonPanel2.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel2.TabIndex = 9
        '
        'cbSalesman
        '
        Me.cbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbSalesman.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbSalesman.FormattingEnabled = True
        Me.cbSalesman.Location = New System.Drawing.Point(390, 4)
        Me.cbSalesman.Name = "cbSalesman"
        Me.cbSalesman.Size = New System.Drawing.Size(273, 24)
        Me.cbSalesman.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(297, 5)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(98, 20)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Salesman: "
        '
        'dtpDateTo
        '
        Me.dtpDateTo.CustomFormat = "MMMM dd, yyyy"
        Me.dtpDateTo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateTo.Location = New System.Drawing.Point(1057, 6)
        Me.dtpDateTo.Name = "dtpDateTo"
        Me.dtpDateTo.Size = New System.Drawing.Size(159, 21)
        Me.dtpDateTo.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(976, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 20)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Date To:"
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.CustomFormat = "MMMM dd, yyyy"
        Me.dtpDateFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateFrom.Location = New System.Drawing.Point(804, 5)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(158, 21)
        Me.dtpDateFrom.TabIndex = 2
        '
        'btnClose
        '
        Me.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnClose.Location = New System.Drawing.Point(1329, 6)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnClose.Size = New System.Drawing.Size(77, 22)
        Me.btnClose.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.btnClose.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.btnClose.StateCommon.Border.Color1 = System.Drawing.Color.Black
        Me.btnClose.StateCommon.Border.Color2 = System.Drawing.Color.Black
        Me.btnClose.StateCommon.Border.Rounding = 8.0!
        Me.btnClose.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnClose.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnClose.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnClose.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnClose.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnClose.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnClose.TabIndex = 5
        Me.btnClose.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnClose.Values.Text = "CLOSE"
        '
        'btnNew
        '
        Me.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnNew.Location = New System.Drawing.Point(1236, 6)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnNew.Size = New System.Drawing.Size(77, 22)
        Me.btnNew.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.btnNew.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.btnNew.StateCommon.Border.Color1 = System.Drawing.Color.Black
        Me.btnNew.StateCommon.Border.Color2 = System.Drawing.Color.Black
        Me.btnNew.StateCommon.Border.Rounding = 8.0!
        Me.btnNew.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNew.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNew.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNew.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnNew.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnNew.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnNew.TabIndex = 4
        Me.btnNew.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnNew.Values.Text = "LOAD"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(693, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Date From: "
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 66)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(1494, 503)
        Me.ReportViewer1.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(4, 5)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(143, 20)
        Me.Label5.TabIndex = 19
        Me.Label5.Text = "Customer Code: "
        '
        'txtCustCode
        '
        Me.txtCustCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustCode.Location = New System.Drawing.Point(148, 3)
        Me.txtCustCode.Name = "txtCustCode"
        Me.txtCustCode.Size = New System.Drawing.Size(137, 26)
        Me.txtCustCode.TabIndex = 20
        '
        'Report_perCustomerSKU
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1494, 569)
        Me.ControlBox = False
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.KryptonPanel2)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Report_perCustomerSKU"
        Me.Text = "Report_perCustomerSKU"
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        Me.KryptonPanel1.PerformLayout()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        Me.KryptonPanel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents dtpDateTo As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpDateFrom As DateTimePicker
    Friend WithEvents btnClose As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label2 As Label
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents Label4 As Label
    Friend WithEvents cbSalesman As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtCustCode As TextBox
End Class
