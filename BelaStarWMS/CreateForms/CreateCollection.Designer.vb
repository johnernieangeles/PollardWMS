<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CreateCollection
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
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtCustCode = New System.Windows.Forms.TextBox()
        Me.txtPROR = New System.Windows.Forms.TextBox()
        Me.dtpDue = New System.Windows.Forms.DateTimePicker()
        Me.txtTerms = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dtpCollection = New System.Windows.Forms.DateTimePicker()
        Me.txtCustName = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSelectAR = New System.Windows.Forms.Button()
        Me.txtAmountCollected = New System.Windows.Forms.TextBox()
        Me.txtInvoiceno = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cboFormPayment = New System.Windows.Forms.ComboBox()
        Me.dtpCheck = New System.Windows.Forms.DateTimePicker()
        Me.txtBankName = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCheckNum = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtInvoiceAmount = New System.Windows.Forms.TextBox()
        Me.txtEndingBalance = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtPrevBalance = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel5.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Panel5.Controls.Add(Me.btnCancel)
        Me.Panel5.Controls.Add(Me.Panel2)
        Me.Panel5.Controls.Add(Me.Panel1)
        Me.Panel5.Controls.Add(Me.Panel3)
        Me.Panel5.Controls.Add(Me.Panel4)
        Me.Panel5.Controls.Add(Me.btnSave)
        Me.Panel5.Controls.Add(Me.btnReset)
        Me.Panel5.Controls.Add(Me.Label1)
        Me.Panel5.Location = New System.Drawing.Point(12, 29)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(1366, 620)
        Me.Panel5.TabIndex = 33
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.Color.White
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnCancel.Location = New System.Drawing.Point(781, 558)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(195, 37)
        Me.btnCancel.TabIndex = 35
        Me.btnCancel.Text = "CANCEL"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.txtCustCode)
        Me.Panel2.Controls.Add(Me.txtPROR)
        Me.Panel2.Controls.Add(Me.dtpDue)
        Me.Panel2.Controls.Add(Me.txtTerms)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.dtpCollection)
        Me.Panel2.Controls.Add(Me.txtCustName)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(3, 84)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1360, 145)
        Me.Panel2.TabIndex = 36
        '
        'txtCustCode
        '
        Me.txtCustCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustCode.Location = New System.Drawing.Point(217, 51)
        Me.txtCustCode.Name = "txtCustCode"
        Me.txtCustCode.Size = New System.Drawing.Size(355, 30)
        Me.txtCustCode.TabIndex = 2
        '
        'txtPROR
        '
        Me.txtPROR.Enabled = False
        Me.txtPROR.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPROR.Location = New System.Drawing.Point(1000, 96)
        Me.txtPROR.Name = "txtPROR"
        Me.txtPROR.Size = New System.Drawing.Size(346, 30)
        Me.txtPROR.TabIndex = 3
        '
        'dtpDue
        '
        Me.dtpDue.Checked = False
        Me.dtpDue.Enabled = False
        Me.dtpDue.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDue.Location = New System.Drawing.Point(1000, 53)
        Me.dtpDue.Name = "dtpDue"
        Me.dtpDue.Size = New System.Drawing.Size(346, 30)
        Me.dtpDue.TabIndex = 12
        Me.dtpDue.TabStop = False
        '
        'txtTerms
        '
        Me.txtTerms.Enabled = False
        Me.txtTerms.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTerms.Location = New System.Drawing.Point(1000, 9)
        Me.txtTerms.Name = "txtTerms"
        Me.txtTerms.Size = New System.Drawing.Size(225, 30)
        Me.txtTerms.TabIndex = 11
        Me.txtTerms.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(833, 100)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(166, 23)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "PR# / OR#   :"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(833, 55)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(166, 23)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Due Date    :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(833, 11)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(166, 23)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Terms       :"
        '
        'dtpCollection
        '
        Me.dtpCollection.Checked = False
        Me.dtpCollection.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpCollection.Location = New System.Drawing.Point(217, 9)
        Me.dtpCollection.Name = "dtpCollection"
        Me.dtpCollection.Size = New System.Drawing.Size(355, 30)
        Me.dtpCollection.TabIndex = 1
        '
        'txtCustName
        '
        Me.txtCustName.Enabled = False
        Me.txtCustName.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustName.Location = New System.Drawing.Point(217, 96)
        Me.txtCustName.Name = "txtCustName"
        Me.txtCustName.Size = New System.Drawing.Size(599, 30)
        Me.txtCustName.TabIndex = 0
        Me.txtCustName.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(7, 100)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(214, 23)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Customer Name   :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(7, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(214, 23)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Customer Code   :"
        '
        'Label2
        '
        Me.Label2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(7, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(214, 23)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Collection Date :"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.btnSelectAR)
        Me.Panel1.Controls.Add(Me.txtAmountCollected)
        Me.Panel1.Controls.Add(Me.txtInvoiceno)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Location = New System.Drawing.Point(3, 242)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1360, 110)
        Me.Panel1.TabIndex = 37
        '
        'btnSelectAR
        '
        Me.btnSelectAR.BackColor = System.Drawing.Color.White
        Me.btnSelectAR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectAR.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnSelectAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelectAR.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectAR.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnSelectAR.Location = New System.Drawing.Point(826, 6)
        Me.btnSelectAR.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSelectAR.Name = "btnSelectAR"
        Me.btnSelectAR.Size = New System.Drawing.Size(110, 31)
        Me.btnSelectAR.TabIndex = 4
        Me.btnSelectAR.Text = "SELECT"
        Me.btnSelectAR.UseVisualStyleBackColor = False
        Me.btnSelectAR.Visible = False
        '
        'txtAmountCollected
        '
        Me.txtAmountCollected.Enabled = False
        Me.txtAmountCollected.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmountCollected.Location = New System.Drawing.Point(492, 50)
        Me.txtAmountCollected.Name = "txtAmountCollected"
        Me.txtAmountCollected.Size = New System.Drawing.Size(324, 30)
        Me.txtAmountCollected.TabIndex = 5
        '
        'txtInvoiceno
        '
        Me.txtInvoiceno.Enabled = False
        Me.txtInvoiceno.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInvoiceno.Location = New System.Drawing.Point(492, 7)
        Me.txtInvoiceno.Name = "txtInvoiceno"
        Me.txtInvoiceno.Size = New System.Drawing.Size(324, 30)
        Me.txtInvoiceno.TabIndex = 4
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(7, 54)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(250, 23)
        Me.Label12.TabIndex = 3
        Me.Label12.Text = "Amount Collected   :"
        '
        'Label13
        '
        Me.Label13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(7, 11)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(478, 23)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Partial / Full settlement of INVOICE# :"
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.cboFormPayment)
        Me.Panel3.Controls.Add(Me.dtpCheck)
        Me.Panel3.Controls.Add(Me.txtBankName)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.txtCheckNum)
        Me.Panel3.Controls.Add(Me.Label11)
        Me.Panel3.Controls.Add(Me.Label14)
        Me.Panel3.Controls.Add(Me.Label15)
        Me.Panel3.Location = New System.Drawing.Point(3, 370)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(653, 167)
        Me.Panel3.TabIndex = 38
        '
        'cboFormPayment
        '
        Me.cboFormPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFormPayment.Enabled = False
        Me.cboFormPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFormPayment.FormattingEnabled = True
        Me.cboFormPayment.Items.AddRange(New Object() {"CHECK", "CASH", "DISCOUNT", "B.O.", "EWT"})
        Me.cboFormPayment.Location = New System.Drawing.Point(222, 6)
        Me.cboFormPayment.Name = "cboFormPayment"
        Me.cboFormPayment.Size = New System.Drawing.Size(414, 33)
        Me.cboFormPayment.TabIndex = 6
        '
        'dtpCheck
        '
        Me.dtpCheck.Checked = False
        Me.dtpCheck.Enabled = False
        Me.dtpCheck.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpCheck.Location = New System.Drawing.Point(222, 47)
        Me.dtpCheck.Name = "dtpCheck"
        Me.dtpCheck.Size = New System.Drawing.Size(350, 30)
        Me.dtpCheck.TabIndex = 7
        '
        'txtBankName
        '
        Me.txtBankName.Enabled = False
        Me.txtBankName.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankName.Location = New System.Drawing.Point(222, 123)
        Me.txtBankName.Name = "txtBankName"
        Me.txtBankName.Size = New System.Drawing.Size(414, 30)
        Me.txtBankName.TabIndex = 9
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(7, 127)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(214, 23)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Bank Name       :"
        '
        'txtCheckNum
        '
        Me.txtCheckNum.Enabled = False
        Me.txtCheckNum.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCheckNum.Location = New System.Drawing.Point(222, 85)
        Me.txtCheckNum.Name = "txtCheckNum"
        Me.txtCheckNum.Size = New System.Drawing.Size(414, 30)
        Me.txtCheckNum.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(7, 89)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(214, 23)
        Me.Label11.TabIndex = 4
        Me.Label11.Text = "Check Number    :"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(7, 51)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(214, 23)
        Me.Label14.TabIndex = 3
        Me.Label14.Text = "Date of Check   :"
        '
        'Label15
        '
        Me.Label15.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(7, 11)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(214, 23)
        Me.Label15.TabIndex = 2
        Me.Label15.Text = "Form of Payment :"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel4.Controls.Add(Me.txtInvoiceAmount)
        Me.Panel4.Controls.Add(Me.txtEndingBalance)
        Me.Panel4.Controls.Add(Me.Label9)
        Me.Panel4.Controls.Add(Me.txtPrevBalance)
        Me.Panel4.Controls.Add(Me.Label10)
        Me.Panel4.Controls.Add(Me.Label16)
        Me.Panel4.Location = New System.Drawing.Point(690, 369)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(673, 168)
        Me.Panel4.TabIndex = 39
        '
        'txtInvoiceAmount
        '
        Me.txtInvoiceAmount.Enabled = False
        Me.txtInvoiceAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInvoiceAmount.Location = New System.Drawing.Point(281, 25)
        Me.txtInvoiceAmount.Name = "txtInvoiceAmount"
        Me.txtInvoiceAmount.Size = New System.Drawing.Size(378, 30)
        Me.txtInvoiceAmount.TabIndex = 0
        Me.txtInvoiceAmount.TabStop = False
        '
        'txtEndingBalance
        '
        Me.txtEndingBalance.Enabled = False
        Me.txtEndingBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEndingBalance.Location = New System.Drawing.Point(281, 106)
        Me.txtEndingBalance.Name = "txtEndingBalance"
        Me.txtEndingBalance.Size = New System.Drawing.Size(378, 30)
        Me.txtEndingBalance.TabIndex = 0
        Me.txtEndingBalance.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(32, 106)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(250, 23)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Ending Balance     :"
        '
        'txtPrevBalance
        '
        Me.txtPrevBalance.Enabled = False
        Me.txtPrevBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrevBalance.Location = New System.Drawing.Point(281, 65)
        Me.txtPrevBalance.Name = "txtPrevBalance"
        Me.txtPrevBalance.Size = New System.Drawing.Size(378, 30)
        Me.txtPrevBalance.TabIndex = 0
        Me.txtPrevBalance.TabStop = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(32, 69)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(250, 23)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "Previous Balance   :"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Lucida Sans Typewriter", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.White
        Me.Label16.Location = New System.Drawing.Point(32, 29)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(250, 23)
        Me.Label16.TabIndex = 3
        Me.Label16.Text = "Invoice Amount     :"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.White
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.Enabled = False
        Me.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnSave.Location = New System.Drawing.Point(353, 558)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(195, 37)
        Me.btnSave.TabIndex = 33
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.White
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 17.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.btnReset.Location = New System.Drawing.Point(568, 558)
        Me.btnReset.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(195, 37)
        Me.btnReset.TabIndex = 34
        Me.btnReset.Text = "RESET"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Lucida Sans Typewriter", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(452, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(375, 34)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Record of Collection"
        '
        'CreateCollection
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1406, 661)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel5)
        Me.Name = "CreateCollection"
        Me.Text = "CreateCollection"
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnCancel As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtCustCode As TextBox
    Friend WithEvents txtPROR As TextBox
    Friend WithEvents dtpDue As DateTimePicker
    Friend WithEvents txtTerms As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents dtpCollection As DateTimePicker
    Friend WithEvents txtCustName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSelectAR As Button
    Friend WithEvents txtAmountCollected As TextBox
    Friend WithEvents txtInvoiceno As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents cboFormPayment As ComboBox
    Friend WithEvents dtpCheck As DateTimePicker
    Friend WithEvents txtBankName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCheckNum As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txtInvoiceAmount As TextBox
    Friend WithEvents txtEndingBalance As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtPrevBalance As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents Label1 As Label
End Class
