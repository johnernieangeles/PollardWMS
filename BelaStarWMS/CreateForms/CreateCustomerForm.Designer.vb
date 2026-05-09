<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateCustomerForm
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
        cboRouteName = New ComboBox()
        cboAreaName = New ComboBox()
        GroupBox2 = New GroupBox()
        Label21 = New Label()
        Label22 = New Label()
        txtCSTelNo = New TextBox()
        txtCustomerContact = New TextBox()
        txtCSing = New TextBox()
        txtCSCreditLimit = New TextBox()
        txtCSOil = New TextBox()
        txtCSSugar = New TextBox()
        txtCSFlour = New TextBox()
        txtCSTerms = New TextBox()
        txtCSDiscount = New TextBox()
        txtCSSRName = New TextBox()
        txtCSSRCode = New TextBox()
        txtCSRouteCode = New TextBox()
        txtCSAreaCode = New TextBox()
        txtCSAddress = New TextBox()
        GroupBox1 = New GroupBox()
        btnExit = New Button()
        btnInquire = New Button()
        btnDelete = New Button()
        btnChange = New Button()
        btnAdd = New Button()
        GroupBox3 = New GroupBox()
        Label20 = New Label()
        txtCSName = New TextBox()
        txtCSCode = New TextBox()
        GroupBox4 = New GroupBox()
        Label19 = New Label()
        Label18 = New Label()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        Label14 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Panel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        Panel1.Controls.Add(cboRouteName)
        Panel1.Controls.Add(cboAreaName)
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(txtCSTelNo)
        Panel1.Controls.Add(txtCustomerContact)
        Panel1.Controls.Add(txtCSing)
        Panel1.Controls.Add(txtCSCreditLimit)
        Panel1.Controls.Add(txtCSOil)
        Panel1.Controls.Add(txtCSSugar)
        Panel1.Controls.Add(txtCSFlour)
        Panel1.Controls.Add(txtCSTerms)
        Panel1.Controls.Add(txtCSDiscount)
        Panel1.Controls.Add(txtCSSRName)
        Panel1.Controls.Add(txtCSSRCode)
        Panel1.Controls.Add(txtCSRouteCode)
        Panel1.Controls.Add(txtCSAreaCode)
        Panel1.Controls.Add(txtCSAddress)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(txtCSName)
        Panel1.Controls.Add(txtCSCode)
        Panel1.Controls.Add(GroupBox4)
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(Label16)
        Panel1.Controls.Add(Label15)
        Panel1.Controls.Add(Label14)
        Panel1.Controls.Add(Label13)
        Panel1.Controls.Add(Label12)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(895, 678)
        Panel1.TabIndex = 18
        ' 
        ' cboRouteName
        ' 
        cboRouteName.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        cboRouteName.FormattingEnabled = True
        cboRouteName.Location = New Point(212, 232)
        cboRouteName.Name = "cboRouteName"
        cboRouteName.Size = New Size(358, 23)
        cboRouteName.TabIndex = 37
        ' 
        ' cboAreaName
        ' 
        cboAreaName.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        cboAreaName.FormattingEnabled = True
        cboAreaName.Location = New Point(212, 174)
        cboAreaName.Name = "cboAreaName"
        cboAreaName.Size = New Size(358, 23)
        cboAreaName.TabIndex = 36
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(Label21)
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Dock = DockStyle.Bottom
        GroupBox2.Location = New Point(0, 600)
        GroupBox2.Margin = New Padding(3, 2, 3, 2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 2, 3, 2)
        GroupBox2.Size = New Size(895, 78)
        GroupBox2.TabIndex = 35
        GroupBox2.TabStop = False
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.ForeColor = Color.White
        Label21.Location = New Point(421, 17)
        Label21.Name = "Label21"
        Label21.Size = New Size(186, 45)
        Label21.TabIndex = 0
        Label21.Text = "DELETE - Remove Data in a record" & vbCrLf & "INQUIRE - Display Data Record" & vbCrLf & "Exit - Return Previous Menu"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.ForeColor = Color.White
        Label22.Location = New Point(15, 17)
        Label22.Name = "Label22"
        Label22.Size = New Size(211, 45)
        Label22.TabIndex = 0
        Label22.Text = "ADD - Input Additional Data" & vbCrLf & "CHANGE - Input Additional Data" & vbCrLf & "Note : (Use Arrow Key to Move Cursor)"
        ' 
        ' txtCSTelNo
        ' 
        txtCSTelNo.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSTelNo.Location = New Point(212, 550)
        txtCSTelNo.Name = "txtCSTelNo"
        txtCSTelNo.Size = New Size(358, 23)
        txtCSTelNo.TabIndex = 34
        ' 
        ' txtCustomerContact
        ' 
        txtCustomerContact.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCustomerContact.Location = New Point(212, 521)
        txtCustomerContact.Name = "txtCustomerContact"
        txtCustomerContact.Size = New Size(358, 23)
        txtCustomerContact.TabIndex = 33
        ' 
        ' txtCSing
        ' 
        txtCSing.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSing.Location = New Point(212, 463)
        txtCSing.Name = "txtCSing"
        txtCSing.Size = New Size(358, 23)
        txtCSing.TabIndex = 32
        ' 
        ' txtCSCreditLimit
        ' 
        txtCSCreditLimit.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSCreditLimit.Location = New Point(212, 492)
        txtCSCreditLimit.Name = "txtCSCreditLimit"
        txtCSCreditLimit.Size = New Size(358, 23)
        txtCSCreditLimit.TabIndex = 32
        ' 
        ' txtCSOil
        ' 
        txtCSOil.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSOil.Location = New Point(212, 434)
        txtCSOil.Name = "txtCSOil"
        txtCSOil.Size = New Size(358, 23)
        txtCSOil.TabIndex = 31
        ' 
        ' txtCSSugar
        ' 
        txtCSSugar.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSSugar.Location = New Point(212, 405)
        txtCSSugar.Name = "txtCSSugar"
        txtCSSugar.Size = New Size(358, 23)
        txtCSSugar.TabIndex = 30
        ' 
        ' txtCSFlour
        ' 
        txtCSFlour.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSFlour.Location = New Point(212, 376)
        txtCSFlour.Name = "txtCSFlour"
        txtCSFlour.Size = New Size(358, 23)
        txtCSFlour.TabIndex = 29
        ' 
        ' txtCSTerms
        ' 
        txtCSTerms.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSTerms.Location = New Point(212, 347)
        txtCSTerms.Name = "txtCSTerms"
        txtCSTerms.Size = New Size(358, 23)
        txtCSTerms.TabIndex = 28
        ' 
        ' txtCSDiscount
        ' 
        txtCSDiscount.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSDiscount.Location = New Point(212, 319)
        txtCSDiscount.Name = "txtCSDiscount"
        txtCSDiscount.Size = New Size(358, 23)
        txtCSDiscount.TabIndex = 27
        ' 
        ' txtCSSRName
        ' 
        txtCSSRName.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSSRName.Location = New Point(212, 290)
        txtCSSRName.Name = "txtCSSRName"
        txtCSSRName.Size = New Size(358, 23)
        txtCSSRName.TabIndex = 26
        ' 
        ' txtCSSRCode
        ' 
        txtCSSRCode.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSSRCode.Location = New Point(212, 261)
        txtCSSRCode.Name = "txtCSSRCode"
        txtCSSRCode.Size = New Size(358, 23)
        txtCSSRCode.TabIndex = 25
        ' 
        ' txtCSRouteCode
        ' 
        txtCSRouteCode.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSRouteCode.Location = New Point(212, 203)
        txtCSRouteCode.Name = "txtCSRouteCode"
        txtCSRouteCode.ReadOnly = True
        txtCSRouteCode.Size = New Size(358, 23)
        txtCSRouteCode.TabIndex = 23
        ' 
        ' txtCSAreaCode
        ' 
        txtCSAreaCode.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSAreaCode.Location = New Point(212, 145)
        txtCSAreaCode.Name = "txtCSAreaCode"
        txtCSAreaCode.ReadOnly = True
        txtCSAreaCode.Size = New Size(358, 23)
        txtCSAreaCode.TabIndex = 21
        ' 
        ' txtCSAddress
        ' 
        txtCSAddress.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSAddress.Location = New Point(212, 116)
        txtCSAddress.Name = "txtCSAddress"
        txtCSAddress.Size = New Size(358, 23)
        txtCSAddress.TabIndex = 20
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnExit)
        GroupBox1.Controls.Add(btnInquire)
        GroupBox1.Controls.Add(btnDelete)
        GroupBox1.Controls.Add(btnChange)
        GroupBox1.Controls.Add(btnAdd)
        GroupBox1.Controls.Add(GroupBox3)
        GroupBox1.Location = New Point(618, 58)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(242, 314)
        GroupBox1.TabIndex = 19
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
        GroupBox3.Controls.Add(Label20)
        GroupBox3.Location = New Point(9, 10)
        GroupBox3.Margin = New Padding(3, 2, 3, 2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 2, 3, 2)
        GroupBox3.Size = New Size(228, 58)
        GroupBox3.TabIndex = 0
        GroupBox3.TabStop = False
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.ForeColor = Color.White
        Label20.Location = New Point(5, 16)
        Label20.Name = "Label20"
        Label20.Size = New Size(69, 15)
        Label20.TabIndex = 0
        Label20.Text = "Record No :"
        ' 
        ' txtCSName
        ' 
        txtCSName.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSName.Location = New Point(212, 87)
        txtCSName.Name = "txtCSName"
        txtCSName.Size = New Size(358, 23)
        txtCSName.TabIndex = 18
        ' 
        ' txtCSCode
        ' 
        txtCSCode.BackColor = Color.FromArgb(CByte(12), CByte(70), CByte(74))
        txtCSCode.Location = New Point(212, 58)
        txtCSCode.Name = "txtCSCode"
        txtCSCode.Size = New Size(358, 23)
        txtCSCode.TabIndex = 17
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(Label19)
        GroupBox4.Dock = DockStyle.Top
        GroupBox4.Location = New Point(0, 0)
        GroupBox4.Margin = New Padding(3, 2, 3, 2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 2, 3, 2)
        GroupBox4.Size = New Size(895, 50)
        GroupBox4.TabIndex = 16
        GroupBox4.TabStop = False
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.ForeColor = Color.White
        Label19.Location = New Point(299, 18)
        Label19.Name = "Label19"
        Label19.Size = New Size(271, 15)
        Label19.TabIndex = 0
        Label19.Text = "◆◆◆◆◆◆◆◆Edit    Maintenance ◆◆◆◆◆◆◆◆"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.ForeColor = SystemColors.ControlLightLight
        Label18.Location = New Point(34, 553)
        Label18.Name = "Label18"
        Label18.Size = New Size(108, 15)
        Label18.TabIndex = 15
        Label18.Text = "Customer Tel.No. : "
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.ForeColor = SystemColors.ControlLightLight
        Label17.Location = New Point(34, 524)
        Label17.Name = "Label17"
        Label17.Size = New Size(113, 15)
        Label17.TabIndex = 14
        Label17.Text = "Customer Contact : "
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.ForeColor = SystemColors.ControlLightLight
        Label16.Location = New Point(34, 495)
        Label16.Name = "Label16"
        Label16.Size = New Size(130, 15)
        Label16.TabIndex = 13
        Label16.Text = "Customer Credit Lmit : "
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.ForeColor = SystemColors.ControlLightLight
        Label15.Location = New Point(34, 437)
        Label15.Name = "Label15"
        Label15.Size = New Size(86, 15)
        Label15.TabIndex = 12
        Label15.Text = "Customer Oil : "
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.ForeColor = SystemColors.ControlLightLight
        Label14.Location = New Point(34, 466)
        Label14.Name = "Label14"
        Label14.Size = New Size(88, 15)
        Label14.TabIndex = 12
        Label14.Text = "Customer Ing : "
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.ForeColor = SystemColors.ControlLightLight
        Label13.Location = New Point(34, 379)
        Label13.Name = "Label13"
        Label13.Size = New Size(98, 15)
        Label13.TabIndex = 11
        Label13.Text = "Customer Flour : "
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.ForeColor = SystemColors.ControlLightLight
        Label12.Location = New Point(34, 408)
        Label12.Name = "Label12"
        Label12.Size = New Size(101, 15)
        Label12.TabIndex = 11
        Label12.Text = "Customer Sugar : "
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.ForeColor = SystemColors.ControlLightLight
        Label11.Location = New Point(34, 350)
        Label11.Name = "Label11"
        Label11.Size = New Size(103, 15)
        Label11.TabIndex = 10
        Label11.Text = "Customer Terms : "
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.ForeColor = SystemColors.ControlLightLight
        Label10.Location = New Point(34, 322)
        Label10.Name = "Label10"
        Label10.Size = New Size(118, 15)
        Label10.TabIndex = 9
        Label10.Text = "Customer Discount : "
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.ForeColor = SystemColors.ControlLightLight
        Label9.Location = New Point(34, 290)
        Label9.Name = "Label9"
        Label9.Size = New Size(119, 15)
        Label9.TabIndex = 8
        Label9.Text = "Customer SR Name : "
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.ForeColor = SystemColors.ControlLightLight
        Label8.Location = New Point(34, 264)
        Label8.Name = "Label8"
        Label8.Size = New Size(115, 15)
        Label8.TabIndex = 7
        Label8.Text = "Customer SR Code : "
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = SystemColors.ControlLightLight
        Label7.Location = New Point(34, 235)
        Label7.Name = "Label7"
        Label7.Size = New Size(137, 15)
        Label7.TabIndex = 6
        Label7.Text = "Customer Route Name : "
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.ForeColor = SystemColors.ControlLightLight
        Label6.Location = New Point(34, 206)
        Label6.Name = "Label6"
        Label6.Size = New Size(133, 15)
        Label6.TabIndex = 5
        Label6.Text = "Customer Route Code : "
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = SystemColors.ControlLightLight
        Label5.Location = New Point(34, 177)
        Label5.Name = "Label5"
        Label5.Size = New Size(130, 15)
        Label5.TabIndex = 4
        Label5.Text = "Customer Area Name : "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = SystemColors.ControlLightLight
        Label4.Location = New Point(34, 148)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 15)
        Label4.TabIndex = 3
        Label4.Text = "Customer Area Code : "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(34, 119)
        Label3.Name = "Label3"
        Label3.Size = New Size(113, 15)
        Label3.TabIndex = 2
        Label3.Text = "Customer Address : "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(34, 90)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 15)
        Label2.TabIndex = 1
        Label2.Text = "Customer Name : "
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(34, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 15)
        Label1.TabIndex = 0
        Label1.Text = "Customer Code : "
        ' 
        ' CreateCustomerForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(895, 678)
        Controls.Add(Panel1)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CreateCustomerForm"
        Text = "CreateCustomerForm"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtCSName As TextBox
    Friend WithEvents txtCSCode As TextBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtCSCreditLimit As TextBox
    Friend WithEvents txtCSOil As TextBox
    Friend WithEvents txtCSSugar As TextBox
    Friend WithEvents txtCSFlour As TextBox
    Friend WithEvents txtCSTerms As TextBox
    Friend WithEvents txtCSDiscount As TextBox
    Friend WithEvents txtCSSRName As TextBox
    Friend WithEvents txtCSSRCode As TextBox
    Friend WithEvents txtCSRouteCode As TextBox
    Friend WithEvents txtCSAreaCode As TextBox
    Friend WithEvents txtCSAddress As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnInquire As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnChange As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label20 As Label
    Friend WithEvents txtCSing As TextBox
    Friend WithEvents txtCSTelNo As TextBox
    Friend WithEvents txtCustomerContact As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents cboRouteName As ComboBox
    Friend WithEvents cboAreaName As ComboBox
End Class
