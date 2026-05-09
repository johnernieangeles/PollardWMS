<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateProduct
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
        Panel3 = New Panel()
        GroupBox4 = New GroupBox()
        Label15 = New Label()
        GroupBox2 = New GroupBox()
        Label17 = New Label()
        Label16 = New Label()
        Label13 = New Label()
        txtProdMinStock = New TextBox()
        Label12 = New Label()
        txtProdDTG = New TextBox()
        Label11 = New Label()
        txtProdKoP = New TextBox()
        Label10 = New Label()
        txtProdSOHperPack = New TextBox()
        Label9 = New Label()
        txtProdSOHperCase = New TextBox()
        Label8 = New Label()
        txtProdCostperCase = New TextBox()
        Label7 = New Label()
        txtProdPriceperPack = New TextBox()
        Label6 = New Label()
        txtProdPriceperCase = New TextBox()
        Label5 = New Label()
        txtProdQtyperCase = New TextBox()
        Label4 = New Label()
        txtProdClass = New TextBox()
        Label3 = New Label()
        txtProdCat = New TextBox()
        Label2 = New Label()
        txtProdDesc = New TextBox()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        btnExit = New Button()
        btnInquire = New Button()
        btnDelete = New Button()
        btnChange = New Button()
        btnAdd = New Button()
        GroupBox3 = New GroupBox()
        Label14 = New Label()
        txtProdCode = New TextBox()
        Panel3.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        Panel3.Controls.Add(GroupBox4)
        Panel3.Controls.Add(GroupBox2)
        Panel3.Controls.Add(Label13)
        Panel3.Controls.Add(txtProdMinStock)
        Panel3.Controls.Add(Label12)
        Panel3.Controls.Add(txtProdDTG)
        Panel3.Controls.Add(Label11)
        Panel3.Controls.Add(txtProdKoP)
        Panel3.Controls.Add(Label10)
        Panel3.Controls.Add(txtProdSOHperPack)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(txtProdSOHperCase)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(txtProdCostperCase)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(txtProdPriceperPack)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(txtProdPriceperCase)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(txtProdQtyperCase)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(txtProdClass)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(txtProdCat)
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(txtProdDesc)
        Panel3.Controls.Add(Label1)
        Panel3.Controls.Add(GroupBox1)
        Panel3.Controls.Add(txtProdCode)
        Panel3.Dock = DockStyle.Fill
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(775, 488)
        Panel3.TabIndex = 3
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(Label15)
        GroupBox4.Location = New Point(10, 9)
        GroupBox4.Margin = New Padding(3, 2, 3, 2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 2, 3, 2)
        GroupBox4.Size = New Size(746, 50)
        GroupBox4.TabIndex = 0
        GroupBox4.TabStop = False
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.ForeColor = Color.White
        Label15.Location = New Point(244, 17)
        Label15.Name = "Label15"
        Label15.Size = New Size(271, 15)
        Label15.TabIndex = 0
        Label15.Text = "◆◆◆◆◆◆◆◆Edit    Maintenance ◆◆◆◆◆◆◆◆"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(Label17)
        GroupBox2.Controls.Add(Label16)
        GroupBox2.Location = New Point(10, 398)
        GroupBox2.Margin = New Padding(3, 2, 3, 2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 2, 3, 2)
        GroupBox2.Size = New Size(746, 78)
        GroupBox2.TabIndex = 13
        GroupBox2.TabStop = False
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.ForeColor = Color.White
        Label17.Location = New Point(421, 18)
        Label17.Name = "Label17"
        Label17.Size = New Size(186, 45)
        Label17.TabIndex = 0
        Label17.Text = "DELETE - Remove Data in a record" & vbCrLf & "INQUIRE - Display Data Record" & vbCrLf & "Exit - Return Previous Menu"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.ForeColor = Color.White
        Label16.Location = New Point(15, 18)
        Label16.Name = "Label16"
        Label16.Size = New Size(211, 45)
        Label16.TabIndex = 0
        Label16.Text = "ADD - Input Additional Data" & vbCrLf & "CHANGE - Input Additional Data" & vbCrLf & "Note : (Use Arrow Key to Move Cursor)"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.ForeColor = Color.White
        Label13.Location = New Point(10, 228)
        Label13.Name = "Label13"
        Label13.Size = New Size(87, 15)
        Label13.TabIndex = 0
        Label13.Text = "Price Per Pack :"
        ' 
        ' txtProdMinStock
        ' 
        txtProdMinStock.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdMinStock.BorderStyle = BorderStyle.FixedSingle
        txtProdMinStock.ForeColor = SystemColors.Control
        txtProdMinStock.Location = New Point(165, 374)
        txtProdMinStock.Margin = New Padding(3, 2, 3, 2)
        txtProdMinStock.Name = "txtProdMinStock"
        txtProdMinStock.Size = New Size(267, 23)
        txtProdMinStock.TabIndex = 13
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.ForeColor = Color.White
        Label12.Location = New Point(10, 376)
        Label12.Name = "Label12"
        Label12.Size = New Size(74, 15)
        Label12.TabIndex = 0
        Label12.Text = "Min. Stocks :"
        ' 
        ' txtProdDTG
        ' 
        txtProdDTG.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdDTG.BorderStyle = BorderStyle.FixedSingle
        txtProdDTG.ForeColor = SystemColors.Control
        txtProdDTG.Location = New Point(165, 350)
        txtProdDTG.Margin = New Padding(3, 2, 3, 2)
        txtProdDTG.Name = "txtProdDTG"
        txtProdDTG.Size = New Size(267, 23)
        txtProdDTG.TabIndex = 12
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.ForeColor = Color.White
        Label11.Location = New Point(10, 352)
        Label11.Name = "Label11"
        Label11.Size = New Size(119, 15)
        Label11.TabIndex = 0
        Label11.Text = "Discount Rate Given :"
        ' 
        ' txtProdKoP
        ' 
        txtProdKoP.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdKoP.BorderStyle = BorderStyle.FixedSingle
        txtProdKoP.ForeColor = SystemColors.Control
        txtProdKoP.Location = New Point(165, 325)
        txtProdKoP.Margin = New Padding(3, 2, 3, 2)
        txtProdKoP.Name = "txtProdKoP"
        txtProdKoP.Size = New Size(267, 23)
        txtProdKoP.TabIndex = 11
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.ForeColor = Color.White
        Label10.Location = New Point(10, 327)
        Label10.Name = "Label10"
        Label10.Size = New Size(96, 15)
        Label10.TabIndex = 0
        Label10.Text = "Kind of Product :"
        ' 
        ' txtProdSOHperPack
        ' 
        txtProdSOHperPack.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdSOHperPack.BorderStyle = BorderStyle.FixedSingle
        txtProdSOHperPack.ForeColor = SystemColors.Control
        txtProdSOHperPack.Location = New Point(165, 300)
        txtProdSOHperPack.Margin = New Padding(3, 2, 3, 2)
        txtProdSOHperPack.Name = "txtProdSOHperPack"
        txtProdSOHperPack.Size = New Size(267, 23)
        txtProdSOHperPack.TabIndex = 10
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.ForeColor = Color.White
        Label9.Location = New Point(10, 302)
        Label9.Name = "Label9"
        Label9.Size = New Size(131, 15)
        Label9.TabIndex = 0
        Label9.Text = "Stock on Hand - PACK :"
        ' 
        ' txtProdSOHperCase
        ' 
        txtProdSOHperCase.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdSOHperCase.BorderStyle = BorderStyle.FixedSingle
        txtProdSOHperCase.ForeColor = SystemColors.Control
        txtProdSOHperCase.Location = New Point(165, 275)
        txtProdSOHperCase.Margin = New Padding(3, 2, 3, 2)
        txtProdSOHperCase.Name = "txtProdSOHperCase"
        txtProdSOHperCase.Size = New Size(267, 23)
        txtProdSOHperCase.TabIndex = 9
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.ForeColor = Color.White
        Label8.Location = New Point(10, 278)
        Label8.Name = "Label8"
        Label8.Size = New Size(130, 15)
        Label8.TabIndex = 0
        Label8.Text = "Stock on Hand - CASE :"
        ' 
        ' txtProdCostperCase
        ' 
        txtProdCostperCase.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdCostperCase.BorderStyle = BorderStyle.FixedSingle
        txtProdCostperCase.ForeColor = SystemColors.Control
        txtProdCostperCase.Location = New Point(165, 250)
        txtProdCostperCase.Margin = New Padding(3, 2, 3, 2)
        txtProdCostperCase.Name = "txtProdCostperCase"
        txtProdCostperCase.Size = New Size(267, 23)
        txtProdCostperCase.TabIndex = 8
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = Color.White
        Label7.Location = New Point(10, 253)
        Label7.Name = "Label7"
        Label7.Size = New Size(85, 15)
        Label7.TabIndex = 0
        Label7.Text = "Cost Per Case :"
        ' 
        ' txtProdPriceperPack
        ' 
        txtProdPriceperPack.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdPriceperPack.BorderStyle = BorderStyle.FixedSingle
        txtProdPriceperPack.ForeColor = SystemColors.Control
        txtProdPriceperPack.Location = New Point(165, 226)
        txtProdPriceperPack.Margin = New Padding(3, 2, 3, 2)
        txtProdPriceperPack.Name = "txtProdPriceperPack"
        txtProdPriceperPack.Size = New Size(267, 23)
        txtProdPriceperPack.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.ForeColor = Color.White
        Label6.Location = New Point(10, 203)
        Label6.Name = "Label6"
        Label6.Size = New Size(87, 15)
        Label6.TabIndex = 0
        Label6.Text = "Price Per Case :"
        ' 
        ' txtProdPriceperCase
        ' 
        txtProdPriceperCase.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdPriceperCase.BorderStyle = BorderStyle.FixedSingle
        txtProdPriceperCase.ForeColor = SystemColors.Control
        txtProdPriceperCase.Location = New Point(165, 201)
        txtProdPriceperCase.Margin = New Padding(3, 2, 3, 2)
        txtProdPriceperCase.Name = "txtProdPriceperCase"
        txtProdPriceperCase.Size = New Size(267, 23)
        txtProdPriceperCase.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = Color.White
        Label5.Location = New Point(10, 178)
        Label5.Name = "Label5"
        Label5.Size = New Size(107, 15)
        Label5.TabIndex = 0
        Label5.Text = "Quantity Per Case :"
        ' 
        ' txtProdQtyperCase
        ' 
        txtProdQtyperCase.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdQtyperCase.BorderStyle = BorderStyle.FixedSingle
        txtProdQtyperCase.ForeColor = SystemColors.Control
        txtProdQtyperCase.Location = New Point(165, 176)
        txtProdQtyperCase.Margin = New Padding(3, 2, 3, 2)
        txtProdQtyperCase.Name = "txtProdQtyperCase"
        txtProdQtyperCase.Size = New Size(267, 23)
        txtProdQtyperCase.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = Color.White
        Label4.Location = New Point(10, 154)
        Label4.Name = "Label4"
        Label4.Size = New Size(128, 15)
        Label4.TabIndex = 0
        Label4.Text = "Product Classification :"
        ' 
        ' txtProdClass
        ' 
        txtProdClass.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdClass.BorderStyle = BorderStyle.FixedSingle
        txtProdClass.ForeColor = SystemColors.Control
        txtProdClass.Location = New Point(165, 152)
        txtProdClass.Margin = New Padding(3, 2, 3, 2)
        txtProdClass.Name = "txtProdClass"
        txtProdClass.Size = New Size(267, 23)
        txtProdClass.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = Color.White
        Label3.Location = New Point(10, 129)
        Label3.Name = "Label3"
        Label3.Size = New Size(106, 15)
        Label3.TabIndex = 0
        Label3.Text = "Product Category :"
        ' 
        ' txtProdCat
        ' 
        txtProdCat.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdCat.BorderStyle = BorderStyle.FixedSingle
        txtProdCat.ForeColor = SystemColors.Control
        txtProdCat.Location = New Point(165, 127)
        txtProdCat.Margin = New Padding(3, 2, 3, 2)
        txtProdCat.Name = "txtProdCat"
        txtProdCat.Size = New Size(267, 23)
        txtProdCat.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.White
        Label2.Location = New Point(10, 104)
        Label2.Name = "Label2"
        Label2.Size = New Size(118, 15)
        Label2.TabIndex = 0
        Label2.Text = "Product Description :"
        ' 
        ' txtProdDesc
        ' 
        txtProdDesc.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdDesc.BorderStyle = BorderStyle.FixedSingle
        txtProdDesc.ForeColor = SystemColors.Control
        txtProdDesc.Location = New Point(165, 102)
        txtProdDesc.Margin = New Padding(3, 2, 3, 2)
        txtProdDesc.Name = "txtProdDesc"
        txtProdDesc.Size = New Size(267, 23)
        txtProdDesc.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.White
        Label1.Location = New Point(10, 80)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 15)
        Label1.TabIndex = 0
        Label1.Text = "Product Code :"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnExit)
        GroupBox1.Controls.Add(btnInquire)
        GroupBox1.Controls.Add(btnDelete)
        GroupBox1.Controls.Add(btnChange)
        GroupBox1.Controls.Add(btnAdd)
        GroupBox1.Controls.Add(GroupBox3)
        GroupBox1.Location = New Point(494, 77)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(242, 314)
        GroupBox1.TabIndex = 14
        GroupBox1.TabStop = False
        ' 
        ' btnExit
        ' 
        btnExit.ForeColor = Color.White
        btnExit.Location = New Point(9, 266)
        btnExit.Margin = New Padding(3, 2, 3, 2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(228, 43)
        btnExit.TabIndex = 5
        btnExit.Text = "&EXIT"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnInquire
        ' 
        btnInquire.ForeColor = Color.White
        btnInquire.Location = New Point(9, 218)
        btnInquire.Margin = New Padding(3, 2, 3, 2)
        btnInquire.Name = "btnInquire"
        btnInquire.Size = New Size(228, 43)
        btnInquire.TabIndex = 4
        btnInquire.Text = "&INQUIRE"
        btnInquire.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(9, 171)
        btnDelete.Margin = New Padding(3, 2, 3, 2)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(228, 43)
        btnDelete.TabIndex = 3
        btnDelete.Text = "&DELETE"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnChange
        ' 
        btnChange.ForeColor = Color.White
        btnChange.Location = New Point(9, 124)
        btnChange.Margin = New Padding(3, 2, 3, 2)
        btnChange.Name = "btnChange"
        btnChange.Size = New Size(228, 43)
        btnChange.TabIndex = 2
        btnChange.Text = "&CHANGE"
        btnChange.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(9, 76)
        btnAdd.Margin = New Padding(3, 2, 3, 2)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(228, 43)
        btnAdd.TabIndex = 1
        btnAdd.Text = "&ADD"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Location = New Point(9, 10)
        GroupBox3.Margin = New Padding(3, 2, 3, 2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 2, 3, 2)
        GroupBox3.Size = New Size(228, 58)
        GroupBox3.TabIndex = 0
        GroupBox3.TabStop = False
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.ForeColor = Color.White
        Label14.Location = New Point(5, 17)
        Label14.Name = "Label14"
        Label14.Size = New Size(69, 15)
        Label14.TabIndex = 0
        Label14.Text = "Record No :"
        ' 
        ' txtProdCode
        ' 
        txtProdCode.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtProdCode.BorderStyle = BorderStyle.FixedSingle
        txtProdCode.Cursor = Cursors.IBeam
        txtProdCode.ForeColor = SystemColors.Control
        txtProdCode.Location = New Point(165, 77)
        txtProdCode.Margin = New Padding(3, 2, 3, 2)
        txtProdCode.Name = "txtProdCode"
        txtProdCode.Size = New Size(267, 23)
        txtProdCode.TabIndex = 1
        ' 
        ' CreateProduct
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(775, 488)
        Controls.Add(Panel3)
        ForeColor = SystemColors.Control
        KeyPreview = True
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CreateProduct"
        StartPosition = FormStartPosition.CenterScreen
        Text = "0"
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtProdCode As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtProdDesc As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtProdMinStock As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtProdDTG As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtProdKoP As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtProdSOHperPack As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtProdSOHperCase As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtProdCostperCase As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtProdPriceperPack As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtProdPriceperCase As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtProdQtyperCase As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtProdClass As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtProdCat As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnChange As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label15 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnInquire As Button
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
End Class
