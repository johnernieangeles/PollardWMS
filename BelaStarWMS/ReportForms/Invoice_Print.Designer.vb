<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Invoice_Print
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
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtInvoice = New System.Windows.Forms.TextBox()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.btnClose = New Krypton.Toolkit.KryptonButton()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.KryptonButton1 = New Krypton.Toolkit.KryptonButton()
        Me.KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 66)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(1330, 503)
        Me.ReportViewer1.TabIndex = 13
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(4, 5)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(132, 25)
        Me.Label5.TabIndex = 19
        Me.Label5.Text = "Invoice NO: "
        '
        'txtInvoice
        '
        Me.txtInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInvoice.Location = New System.Drawing.Point(148, 3)
        Me.txtInvoice.Name = "txtInvoice"
        Me.txtInvoice.Size = New System.Drawing.Size(238, 30)
        Me.txtInvoice.TabIndex = 20
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.CustomFormat = "MMMM dd, yyyy"
        Me.dtpDateFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateFrom.Location = New System.Drawing.Point(804, 5)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(158, 24)
        Me.dtpDateFrom.TabIndex = 2
        '
        'btnClose
        '
        Me.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnClose.Location = New System.Drawing.Point(1229, 6)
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
        Me.btnNew.Location = New System.Drawing.Point(1060, 7)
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
        Me.Label2.Size = New System.Drawing.Size(70, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Date: "
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.CheckBox1)
        Me.KryptonPanel2.Controls.Add(Me.KryptonButton1)
        Me.KryptonPanel2.Controls.Add(Me.Label5)
        Me.KryptonPanel2.Controls.Add(Me.txtInvoice)
        Me.KryptonPanel2.Controls.Add(Me.dtpDateFrom)
        Me.KryptonPanel2.Controls.Add(Me.btnClose)
        Me.KryptonPanel2.Controls.Add(Me.btnNew)
        Me.KryptonPanel2.Controls.Add(Me.Label2)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 33)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(1330, 33)
        Me.KryptonPanel2.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel2.TabIndex = 12
        '
        'KryptonButton1
        '
        Me.KryptonButton1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.KryptonButton1.Location = New System.Drawing.Point(1145, 6)
        Me.KryptonButton1.Name = "KryptonButton1"
        Me.KryptonButton1.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.KryptonButton1.Size = New System.Drawing.Size(77, 22)
        Me.KryptonButton1.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.KryptonButton1.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.KryptonButton1.StateCommon.Border.Color1 = System.Drawing.Color.Black
        Me.KryptonButton1.StateCommon.Border.Color2 = System.Drawing.Color.Black
        Me.KryptonButton1.StateCommon.Border.Rounding = 8.0!
        Me.KryptonButton1.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.KryptonButton1.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.KryptonButton1.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton1.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.KryptonButton1.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.KryptonButton1.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.KryptonButton1.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.KryptonButton1.TabIndex = 21
        Me.KryptonButton1.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton1.Values.Text = "PRINT"
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.Label1)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(1330, 33)
        Me.KryptonPanel1.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel1.TabIndex = 11
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(473, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(193, 29)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Invoice Printing"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox1.Location = New System.Drawing.Point(392, 2)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(128, 28)
        Me.CheckBox1.TabIndex = 19
        Me.CheckBox1.Text = "is Returned"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'Invoice_Print
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1330, 569)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.KryptonPanel2)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Invoice_Print"
        Me.Text = "Invoice_Print"
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        Me.KryptonPanel2.PerformLayout()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        Me.KryptonPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents Label5 As Label
    Friend WithEvents txtInvoice As TextBox
    Friend WithEvents dtpDateFrom As DateTimePicker
    Friend WithEvents btnClose As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label2 As Label
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents CheckBox1 As CheckBox
End Class
