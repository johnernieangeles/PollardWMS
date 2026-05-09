<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreatePurchaseOrder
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
        Panel1 = New Panel()
        Panel2 = New Panel()
        KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        code = New DataGridViewTextBoxColumn()
        productdesc = New DataGridViewTextBoxColumn()
        pricecase = New DataGridViewTextBoxColumn()
        cse = New DataGridViewTextBoxColumn()
        pack = New DataGridViewTextBoxColumn()
        amount = New DataGridViewTextBoxColumn()
        GroupBox1 = New GroupBox()
        Button2 = New Button()
        Button1 = New Button()
        Label9 = New Label()
        lblNetTotal = New Label()
        lblGrossTotal = New Label()
        lblFreight = New Label()
        lblDiscount = New Label()
        Label8 = New Label()
        Label135 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        GroupBox2 = New GroupBox()
        dtppodate = New DateTimePicker()
        txtTotalCase = New TextBox()
        Label1 = New Label()
        txtDiscount = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        txtReceiptNo = New TextBox()
        Label6 = New Label()
        txtSupplier = New TextBox()
        Label7 = New Label()
        txtFreight = New TextBox()
        txtRrno = New TextBox()
        Label4 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1059, 470)
        Panel1.TabIndex = 3
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(KryptonDataGridView1)
        Panel2.Controls.Add(GroupBox1)
        Panel2.Controls.Add(GroupBox2)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 0)
        Panel2.Margin = New Padding(3, 2, 3, 2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1059, 470)
        Panel2.TabIndex = 16
        ' 
        ' KryptonDataGridView1
        ' 
        KryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        KryptonDataGridView1.BorderStyle = BorderStyle.None
        KryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        KryptonDataGridView1.Columns.AddRange(New DataGridViewColumn() {code, productdesc, pricecase, cse, pack, amount})
        KryptonDataGridView1.Location = New Point(5, 134)
        KryptonDataGridView1.Margin = New Padding(3, 2, 3, 2)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.RowHeadersWidth = 51
        KryptonDataGridView1.Size = New Size(1048, 213)
        KryptonDataGridView1.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(CByte(17), CByte(70), CByte(74))
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.Color2 = Color.White
        KryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonDataGridView1.TabIndex = 16
        ' 
        ' code
        ' 
        code.HeaderText = "Code"
        code.MinimumWidth = 6
        code.Name = "code"
        ' 
        ' productdesc
        ' 
        productdesc.HeaderText = "Product Description"
        productdesc.MinimumWidth = 6
        productdesc.Name = "productdesc"
        ' 
        ' pricecase
        ' 
        pricecase.HeaderText = "Price / Case"
        pricecase.MinimumWidth = 6
        pricecase.Name = "pricecase"
        ' 
        ' cse
        ' 
        cse.HeaderText = "Case"
        cse.MinimumWidth = 6
        cse.Name = "cse"
        ' 
        ' pack
        ' 
        pack.HeaderText = "Pack"
        pack.MinimumWidth = 6
        pack.Name = "pack"
        ' 
        ' amount
        ' 
        amount.HeaderText = "Amount"
        amount.MinimumWidth = 6
        amount.Name = "amount"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Button2)
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(lblNetTotal)
        GroupBox1.Controls.Add(lblGrossTotal)
        GroupBox1.Controls.Add(lblFreight)
        GroupBox1.Controls.Add(lblDiscount)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label135)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Location = New Point(5, 340)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(1048, 129)
        GroupBox1.TabIndex = 15
        GroupBox1.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(165, 76)
        Button2.Margin = New Padding(3, 2, 3, 2)
        Button2.Name = "Button2"
        Button2.Size = New Size(178, 22)
        Button2.TabIndex = 10
        Button2.Text = "No More"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(165, 48)
        Button1.Margin = New Padding(3, 2, 3, 2)
        Button1.Name = "Button1"
        Button1.Size = New Size(178, 22)
        Button1.TabIndex = 9
        Button1.Text = "Add More"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(165, 31)
        Label9.Name = "Label9"
        Label9.Size = New Size(168, 15)
        Label9.TabIndex = 8
        Label9.Text = "Add more Record on the list?"
        ' 
        ' lblNetTotal
        ' 
        lblNetTotal.AutoSize = True
        lblNetTotal.Font = New Font("Segoe UI", 9F)
        lblNetTotal.ForeColor = SystemColors.ActiveCaptionText
        lblNetTotal.Location = New Point(799, 97)
        lblNetTotal.Name = "lblNetTotal"
        lblNetTotal.Size = New Size(28, 15)
        lblNetTotal.TabIndex = 7
        lblNetTotal.Text = "0.00"
        ' 
        ' lblGrossTotal
        ' 
        lblGrossTotal.AutoSize = True
        lblGrossTotal.Font = New Font("Segoe UI", 9F)
        lblGrossTotal.ForeColor = SystemColors.ActiveCaptionText
        lblGrossTotal.Location = New Point(799, 17)
        lblGrossTotal.Name = "lblGrossTotal"
        lblGrossTotal.Size = New Size(28, 15)
        lblGrossTotal.TabIndex = 4
        lblGrossTotal.Text = "0.00"
        ' 
        ' lblFreight
        ' 
        lblFreight.AutoSize = True
        lblFreight.Font = New Font("Segoe UI", 9F)
        lblFreight.ForeColor = SystemColors.ActiveCaptionText
        lblFreight.Location = New Point(799, 69)
        lblFreight.Name = "lblFreight"
        lblFreight.Size = New Size(28, 15)
        lblFreight.TabIndex = 6
        lblFreight.Text = "0.00"
        ' 
        ' lblDiscount
        ' 
        lblDiscount.AutoSize = True
        lblDiscount.Font = New Font("Segoe UI", 9F)
        lblDiscount.ForeColor = SystemColors.ActiveCaptionText
        lblDiscount.Location = New Point(799, 43)
        lblDiscount.Name = "lblDiscount"
        lblDiscount.Size = New Size(28, 15)
        lblDiscount.TabIndex = 5
        lblDiscount.Text = "0.00"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9F)
        Label8.ForeColor = SystemColors.ActiveCaptionText
        Label8.Location = New Point(671, 97)
        Label8.Name = "Label8"
        Label8.Size = New Size(60, 15)
        Label8.TabIndex = 3
        Label8.Text = "Net Total :"
        ' 
        ' Label135
        ' 
        Label135.AutoSize = True
        Label135.Font = New Font("Segoe UI", 9F)
        Label135.ForeColor = SystemColors.ActiveCaptionText
        Label135.Location = New Point(671, 17)
        Label135.Name = "Label135"
        Label135.Size = New Size(70, 15)
        Label135.TabIndex = 0
        Label135.Text = "Gross Total :"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 9F)
        Label13.ForeColor = SystemColors.ActiveCaptionText
        Label13.Location = New Point(671, 69)
        Label13.Name = "Label13"
        Label13.Size = New Size(50, 15)
        Label13.TabIndex = 2
        Label13.Text = "Freight :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9F)
        Label14.ForeColor = SystemColors.ActiveCaptionText
        Label14.Location = New Point(671, 43)
        Label14.Name = "Label14"
        Label14.Size = New Size(60, 15)
        Label14.TabIndex = 1
        Label14.Text = "Discount :"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(dtppodate)
        GroupBox2.Controls.Add(txtTotalCase)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(txtDiscount)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(txtReceiptNo)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtSupplier)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtFreight)
        GroupBox2.Controls.Add(txtRrno)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox2.Location = New Point(5, 9)
        GroupBox2.Margin = New Padding(3, 2, 3, 2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 2, 3, 2)
        GroupBox2.Size = New Size(1048, 121)
        GroupBox2.TabIndex = 8
        GroupBox2.TabStop = False
        GroupBox2.Text = "Purchase Order"
        ' 
        ' dtppodate
        ' 
        dtppodate.CalendarFont = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtppodate.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtppodate.Location = New Point(757, 21)
        dtppodate.Name = "dtppodate"
        dtppodate.Size = New Size(267, 27)
        dtppodate.TabIndex = 15
        ' 
        ' txtTotalCase
        ' 
        txtTotalCase.BackColor = Color.White
        txtTotalCase.BorderStyle = BorderStyle.FixedSingle
        txtTotalCase.Cursor = Cursors.IBeam
        txtTotalCase.Enabled = False
        txtTotalCase.ForeColor = SystemColors.ActiveCaptionText
        txtTotalCase.Location = New Point(757, 86)
        txtTotalCase.Margin = New Padding(3, 2, 3, 2)
        txtTotalCase.Name = "txtTotalCase"
        txtTotalCase.ReadOnly = True
        txtTotalCase.Size = New Size(267, 26)
        txtTotalCase.TabIndex = 14
        txtTotalCase.Text = "0.00"
        txtTotalCase.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 9F)
        Label1.ForeColor = SystemColors.ActiveCaptionText
        Label1.Location = New Point(16, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(71, 15)
        Label1.TabIndex = 0
        Label1.Text = "Receipt No :"
        ' 
        ' txtDiscount
        ' 
        txtDiscount.BackColor = Color.White
        txtDiscount.BorderStyle = BorderStyle.FixedSingle
        txtDiscount.Cursor = Cursors.IBeam
        txtDiscount.ForeColor = SystemColors.ActiveCaptionText
        txtDiscount.Location = New Point(757, 55)
        txtDiscount.Margin = New Padding(3, 2, 3, 2)
        txtDiscount.Name = "txtDiscount"
        txtDiscount.Size = New Size(267, 26)
        txtDiscount.TabIndex = 13
        txtDiscount.Text = "0.00"
        txtDiscount.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 9F)
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(16, 52)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 15)
        Label2.TabIndex = 1
        Label2.Text = "Supplier :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 9F)
        Label3.ForeColor = SystemColors.ActiveCaptionText
        Label3.Location = New Point(16, 82)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 15)
        Label3.TabIndex = 2
        Label3.Text = "Freight / Case :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F)
        Label5.ForeColor = SystemColors.ActiveCaptionText
        Label5.Location = New Point(607, 28)
        Label5.Name = "Label5"
        Label5.Size = New Size(59, 15)
        Label5.TabIndex = 9
        Label5.Text = "P.O Date :"
        ' 
        ' txtReceiptNo
        ' 
        txtReceiptNo.BackColor = Color.White
        txtReceiptNo.BorderStyle = BorderStyle.FixedSingle
        txtReceiptNo.Cursor = Cursors.IBeam
        txtReceiptNo.ForeColor = SystemColors.ActiveCaptionText
        txtReceiptNo.Location = New Point(165, 22)
        txtReceiptNo.Margin = New Padding(3, 2, 3, 2)
        txtReceiptNo.Name = "txtReceiptNo"
        txtReceiptNo.Size = New Size(428, 26)
        txtReceiptNo.TabIndex = 4
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F)
        Label6.ForeColor = SystemColors.ActiveCaptionText
        Label6.Location = New Point(607, 86)
        Label6.Name = "Label6"
        Label6.Size = New Size(71, 15)
        Label6.TabIndex = 11
        Label6.Text = "Total Cases :"
        ' 
        ' txtSupplier
        ' 
        txtSupplier.BackColor = Color.White
        txtSupplier.BorderStyle = BorderStyle.FixedSingle
        txtSupplier.Cursor = Cursors.IBeam
        txtSupplier.ForeColor = SystemColors.ActiveCaptionText
        txtSupplier.Location = New Point(165, 51)
        txtSupplier.Margin = New Padding(3, 2, 3, 2)
        txtSupplier.Name = "txtSupplier"
        txtSupplier.Size = New Size(428, 26)
        txtSupplier.TabIndex = 5
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F)
        Label7.ForeColor = SystemColors.ActiveCaptionText
        Label7.Location = New Point(607, 56)
        Label7.Name = "Label7"
        Label7.Size = New Size(86, 15)
        Label7.TabIndex = 10
        Label7.Text = "Discount Rate :"
        ' 
        ' txtFreight
        ' 
        txtFreight.BackColor = Color.White
        txtFreight.BorderStyle = BorderStyle.FixedSingle
        txtFreight.Cursor = Cursors.IBeam
        txtFreight.ForeColor = SystemColors.ActiveCaptionText
        txtFreight.Location = New Point(165, 82)
        txtFreight.Margin = New Padding(3, 2, 3, 2)
        txtFreight.Name = "txtFreight"
        txtFreight.Size = New Size(267, 26)
        txtFreight.TabIndex = 6
        txtFreight.Text = "0.00"
        txtFreight.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRrno
        ' 
        txtRrno.BackColor = Color.White
        txtRrno.BorderStyle = BorderStyle.FixedSingle
        txtRrno.Cursor = Cursors.IBeam
        txtRrno.ForeColor = SystemColors.ActiveCaptionText
        txtRrno.Location = New Point(500, 82)
        txtRrno.Margin = New Padding(3, 2, 3, 2)
        txtRrno.Name = "txtRrno"
        txtRrno.Size = New Size(92, 26)
        txtRrno.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F)
        Label4.ForeColor = SystemColors.ActiveCaptionText
        Label4.Location = New Point(445, 87)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 15)
        Label4.TabIndex = 7
        Label4.Text = "RR No :"
        ' 
        ' CreatePurchaseOrder
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1059, 470)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.Fixed3D
        KeyPreview = True
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CreatePurchaseOrder"
        SizeGripStyle = SizeGripStyle.Hide
        StartPosition = FormStartPosition.CenterScreen
        Text = "CreatePurchaseOrder"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTotalCase As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtRrno As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFreight As TextBox
    Friend WithEvents txtSupplier As TextBox
    Friend WithEvents txtReceiptNo As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Label135 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblNetTotal As Label
    Friend WithEvents lblGrossTotal As Label
    Friend WithEvents lblFreight As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents productdesc As DataGridViewTextBoxColumn
    Friend WithEvents pricecase As DataGridViewTextBoxColumn
    Friend WithEvents cse As DataGridViewTextBoxColumn
    Friend WithEvents pack As DataGridViewTextBoxColumn
    Friend WithEvents amount As DataGridViewTextBoxColumn
    Friend WithEvents dtppodate As DateTimePicker
End Class
