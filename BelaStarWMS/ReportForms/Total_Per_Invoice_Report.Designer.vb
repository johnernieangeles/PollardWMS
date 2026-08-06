<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Total_Per_Invoice_Report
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
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.KryptonButton2 = New Krypton.Toolkit.KryptonButton()
        Me.dateto = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.datefrom = New System.Windows.Forms.DateTimePicker()
        Me.KryptonButton1 = New Krypton.Toolkit.KryptonButton()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.KryptonContextMenu1 = New Krypton.Toolkit.KryptonContextMenu()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboSupplier = New System.Windows.Forms.ComboBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ReportViewer1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1396, 639)
        Me.Panel1.TabIndex = 1
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 57)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(1396, 582)
        Me.ReportViewer1.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.cboSupplier)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.KryptonButton2)
        Me.Panel2.Controls.Add(Me.dateto)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.datefrom)
        Me.Panel2.Controls.Add(Me.KryptonButton1)
        Me.Panel2.Controls.Add(Me.btnNew)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1396, 57)
        Me.Panel2.TabIndex = 0
        '
        'KryptonButton2
        '
        Me.KryptonButton2.Location = New System.Drawing.Point(1227, 21)
        Me.KryptonButton2.Name = "KryptonButton2"
        Me.KryptonButton2.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.KryptonButton2.Size = New System.Drawing.Size(88, 22)
        Me.KryptonButton2.StateCommon.Back.Color1 = System.Drawing.Color.White
        Me.KryptonButton2.StateCommon.Back.Color2 = System.Drawing.Color.White
        Me.KryptonButton2.StateCommon.Border.Color1 = System.Drawing.Color.Black
        Me.KryptonButton2.StateCommon.Border.Color2 = System.Drawing.Color.Black
        Me.KryptonButton2.StateCommon.Border.Rounding = 8.0!
        Me.KryptonButton2.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.KryptonButton2.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.KryptonButton2.StateCommon.Content.ShortText.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KryptonButton2.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.KryptonButton2.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.KryptonButton2.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.KryptonButton2.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.KryptonButton2.TabIndex = 9
        Me.KryptonButton2.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton2.Values.Text = "EXIT"
        '
        'dateto
        '
        Me.dateto.CustomFormat = "MMMM dd, yyyy"
        Me.dateto.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dateto.Location = New System.Drawing.Point(836, 21)
        Me.dateto.Name = "dateto"
        Me.dateto.Size = New System.Drawing.Size(179, 20)
        Me.dateto.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(736, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 16)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "DATE TO   : "
        '
        'datefrom
        '
        Me.datefrom.CustomFormat = "MMMM dd, yyyy"
        Me.datefrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.datefrom.Location = New System.Drawing.Point(526, 21)
        Me.datefrom.Name = "datefrom"
        Me.datefrom.Size = New System.Drawing.Size(179, 20)
        Me.datefrom.TabIndex = 6
        '
        'KryptonButton1
        '
        Me.KryptonButton1.Location = New System.Drawing.Point(1133, 21)
        Me.KryptonButton1.Name = "KryptonButton1"
        Me.KryptonButton1.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.KryptonButton1.Size = New System.Drawing.Size(88, 22)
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
        Me.KryptonButton1.TabIndex = 5
        Me.KryptonButton1.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton1.Values.Text = "PRINT"
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(1038, 21)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007SilverLightMode
        Me.btnNew.Size = New System.Drawing.Size(88, 22)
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(407, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(111, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DATE FROM  : "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(3, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 16)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "SUPPLIER  : "
        '
        'cboSupplier
        '
        Me.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSupplier.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSupplier.FormattingEnabled = True
        Me.cboSupplier.Location = New System.Drawing.Point(106, 20)
        Me.cboSupplier.Name = "cboSupplier"
        Me.cboSupplier.Size = New System.Drawing.Size(295, 24)
        Me.cboSupplier.TabIndex = 19
        '
        'Total_Per_Invoice_Report
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1396, 639)
        Me.Controls.Add(Me.Panel1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Total_Per_Invoice_Report"
        Me.Text = "Total_Per_Invoice_Report"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dateto As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents datefrom As DateTimePicker
    Friend WithEvents KryptonButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonContextMenu1 As Krypton.Toolkit.KryptonContextMenu
    Friend WithEvents KryptonButton2 As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label3 As Label
    Friend WithEvents cboSupplier As ComboBox
End Class
