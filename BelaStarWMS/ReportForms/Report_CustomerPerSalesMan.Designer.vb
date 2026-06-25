<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Report_CustomerPerSalesMan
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
        Me.components = New System.ComponentModel.Container()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.KryptonPanel1 = New Krypton.Toolkit.KryptonPanel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboRouteCode = New System.Windows.Forms.ComboBox()
        Me.cboSalesMan = New System.Windows.Forms.ComboBox()
        Me.btnNew = New Krypton.Toolkit.KryptonButton()
        Me.KryptonButton1 = New Krypton.Toolkit.KryptonButton()
        Me.ROUTEBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BelastarDataSet = New BelaStarWMS.BelastarDataSet()
        Me.AGENTBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CATEGORYBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.KryptonPanel2 = New Krypton.Toolkit.KryptonPanel()
        Me.CATEGORYTableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.CATEGORYTableAdapter()
        Me.AGENTTableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.AGENTTableAdapter()
        Me.AGENTBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.RicDataSet = New BelaStarWMS.RicDataSet()
        Me.AREABindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AREATableAdapter = New BelaStarWMS.RicDataSetTableAdapters.AREATableAdapter()
        Me.ROUTETableAdapter = New BelaStarWMS.BelastarDataSetTableAdapters.ROUTETableAdapter()
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel1.SuspendLayout()
        CType(Me.ROUTEBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AGENTBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CATEGORYBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KryptonPanel2.SuspendLayout()
        CType(Me.AGENTBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RicDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AREABindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 66)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(1330, 503)
        Me.ReportViewer1.TabIndex = 14
        '
        'KryptonPanel1
        '
        Me.KryptonPanel1.Controls.Add(Me.Label3)
        Me.KryptonPanel1.Controls.Add(Me.Label2)
        Me.KryptonPanel1.Controls.Add(Me.cboRouteCode)
        Me.KryptonPanel1.Controls.Add(Me.cboSalesMan)
        Me.KryptonPanel1.Controls.Add(Me.btnNew)
        Me.KryptonPanel1.Controls.Add(Me.KryptonButton1)
        Me.KryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel1.Location = New System.Drawing.Point(0, 33)
        Me.KryptonPanel1.Name = "KryptonPanel1"
        Me.KryptonPanel1.Size = New System.Drawing.Size(1330, 33)
        Me.KryptonPanel1.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel1.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(489, 4)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(167, 25)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "ROUTE CODE: "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(3, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(212, 25)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "SALESMAN CODE: "
        '
        'cboRouteCode
        '
        Me.cboRouteCode.FormattingEnabled = True
        Me.cboRouteCode.Location = New System.Drawing.Point(650, 4)
        Me.cboRouteCode.Name = "cboRouteCode"
        Me.cboRouteCode.Size = New System.Drawing.Size(267, 24)
        Me.cboRouteCode.TabIndex = 5
        '
        'cboSalesMan
        '
        Me.cboSalesMan.FormattingEnabled = True
        Me.cboSalesMan.Location = New System.Drawing.Point(216, 4)
        Me.cboSalesMan.Name = "cboSalesMan"
        Me.cboSalesMan.Size = New System.Drawing.Size(267, 24)
        Me.cboSalesMan.TabIndex = 4
        '
        'btnNew
        '
        Me.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnNew.Location = New System.Drawing.Point(923, 6)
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
        Me.btnNew.TabIndex = 2
        Me.btnNew.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.btnNew.Values.Text = "LOAD"
        '
        'KryptonButton1
        '
        Me.KryptonButton1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.KryptonButton1.Location = New System.Drawing.Point(1018, 6)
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
        Me.KryptonButton1.TabIndex = 3
        Me.KryptonButton1.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.KryptonButton1.Values.Text = "PRINT"
        Me.KryptonButton1.Visible = False
        '
        'ROUTEBindingSource
        '
        Me.ROUTEBindingSource.DataMember = "ROUTE"
        Me.ROUTEBindingSource.DataSource = Me.BelastarDataSet
        '
        'BelastarDataSet
        '
        Me.BelastarDataSet.DataSetName = "BelastarDataSet"
        Me.BelastarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AGENTBindingSource
        '
        Me.AGENTBindingSource.DataMember = "AGENT"
        Me.AGENTBindingSource.DataSource = Me.BelastarDataSet
        '
        'CATEGORYBindingSource
        '
        Me.CATEGORYBindingSource.DataMember = "CATEGORY"
        Me.CATEGORYBindingSource.DataSource = Me.BelastarDataSet
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(560, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(173, 29)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Customer List"
        '
        'KryptonPanel2
        '
        Me.KryptonPanel2.Controls.Add(Me.Label1)
        Me.KryptonPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.KryptonPanel2.Location = New System.Drawing.Point(0, 0)
        Me.KryptonPanel2.Name = "KryptonPanel2"
        Me.KryptonPanel2.Size = New System.Drawing.Size(1330, 33)
        Me.KryptonPanel2.StateCommon.Color1 = System.Drawing.Color.White
        Me.KryptonPanel2.TabIndex = 13
        '
        'CATEGORYTableAdapter
        '
        Me.CATEGORYTableAdapter.ClearBeforeFill = True
        '
        'AGENTTableAdapter
        '
        Me.AGENTTableAdapter.ClearBeforeFill = True
        '
        'AGENTBindingSource1
        '
        Me.AGENTBindingSource1.DataMember = "AGENT"
        Me.AGENTBindingSource1.DataSource = Me.BelastarDataSet
        '
        'RicDataSet
        '
        Me.RicDataSet.DataSetName = "RicDataSet"
        Me.RicDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AREABindingSource
        '
        Me.AREABindingSource.DataMember = "AREA"
        Me.AREABindingSource.DataSource = Me.RicDataSet
        '
        'AREATableAdapter
        '
        Me.AREATableAdapter.ClearBeforeFill = True
        '
        'ROUTETableAdapter
        '
        Me.ROUTETableAdapter.ClearBeforeFill = True
        '
        'Report_CustomerPerSalesMan
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1330, 569)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.KryptonPanel1)
        Me.Controls.Add(Me.KryptonPanel2)
        Me.Name = "Report_CustomerPerSalesMan"
        Me.Text = "Report_CustomerPerSalesMan"
        CType(Me.KryptonPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel1.ResumeLayout(False)
        Me.KryptonPanel1.PerformLayout()
        CType(Me.ROUTEBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BelastarDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AGENTBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CATEGORYBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KryptonPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KryptonPanel2.ResumeLayout(False)
        Me.KryptonPanel2.PerformLayout()
        CType(Me.AGENTBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RicDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AREABindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents KryptonPanel1 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents cboRouteCode As ComboBox
    Friend WithEvents CATEGORYBindingSource As BindingSource
    Friend WithEvents BelastarDataSet As BelastarDataSet
    Friend WithEvents cboSalesMan As ComboBox
    Friend WithEvents btnNew As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonPanel2 As Krypton.Toolkit.KryptonPanel
    Friend WithEvents CATEGORYTableAdapter As BelastarDataSetTableAdapters.CATEGORYTableAdapter
    Friend WithEvents AGENTBindingSource As BindingSource
    Friend WithEvents AGENTTableAdapter As BelastarDataSetTableAdapters.AGENTTableAdapter
    Friend WithEvents AGENTBindingSource1 As BindingSource
    Friend WithEvents RicDataSet As RicDataSet
    Friend WithEvents AREABindingSource As BindingSource
    Friend WithEvents AREATableAdapter As RicDataSetTableAdapters.AREATableAdapter
    Friend WithEvents ROUTEBindingSource As BindingSource
    Friend WithEvents ROUTETableAdapter As BelastarDataSetTableAdapters.ROUTETableAdapter
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
End Class
