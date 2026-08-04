Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Reflection
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class CreateCollection
    Public SManCode As String
    Public InvDate As Date

    Private Sub CreateCollection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpCollection.Focus()
        CenterContent()
    End Sub

    Private Sub btnSelectAR_Click(sender As Object, e As EventArgs) Handles btnSelectAR.Click
        Dim frm As New SelectAccountReceivables(Me)
        With frm
            .CustomerCode = txtCustCode.Text
            .StartPosition = FormStartPosition.CenterParent
            .ShowDialog()

        End With
        txtAmountCollected.Focus()
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            txtPROR.Enabled = True
            txtPROR.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If

    End Sub


    Private Sub Select_Customer()
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT TOP 1 C_NAME FROM CUSTOMER WHERE C_CODE = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@CustCode", txtCustCode.Text)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    txtCustName.Text = row("C_NAME")
                Next
                txtPROR.Enabled = True
                btnSelectAR.Visible = True
                txtPROR.Focus()
            Else
                MessageBox.Show("Customer does not exist.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPROR.Enabled = False
                txtCustName.Text = ""
                txtCustCode.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub txtCustCode_Validating(sender As Object, e As CancelEventArgs) Handles txtCustCode.Validating
        If txtCustCode.Text <> "" Then
            Select_Customer()
        Else
            txtCustName.Text = ""
        End If
    End Sub


    Private Sub txtAmountCollected_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountCollected.KeyPress
        If Char.IsDigit(e.KeyChar) OrElse
       e.KeyChar = ChrW(Keys.Back) Then
            e.Handled = False

        ElseIf e.KeyChar = "."c Then

            ' allow only one decimal point
            If txtAmountCollected.Text.Contains(".") Then
                e.Handled = True
            End If

        Else
            e.Handled = True
        End If
    End Sub


    Private Sub txtAmountCollected_Validating(sender As Object, e As CancelEventArgs) Handles txtAmountCollected.Validating
        If txtAmountCollected.Text <> "" Then
            txtAmountCollected.Text = CDbl(txtAmountCollected.Text.Replace(",", "")).ToString("N2")
            txtEndingBalance.Text = (CDbl(txtPrevBalance.Text).ToString("N2") - CDbl(txtAmountCollected.Text).ToString("N2")).ToString("N2")
        End If
    End Sub


    Private Sub cboFormPayment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFormPayment.SelectedIndexChanged
        If cboFormPayment.Text <> "CHECK" Then
            txtCheckNum.Text = ""
            txtBankName.Text = ""
            txtCheckNum.Enabled = False
            txtBankName.Enabled = False
        Else
            txtCheckNum.Enabled = True
            txtBankName.Enabled = True
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If CDbl(txtAmountCollected.Text).ToString("N2") = 0 Then
            MessageBox.Show("Please enter a valid collection amount greater than zero.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountCollected.Focus()
            Exit Sub
        ElseIf CDbl(txtEndingBalance.Text).ToString("N2") < 0 Then
            MessageBox.Show("Collection amount exceeds the invoice balance amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountCollected.Focus()
            Exit Sub
        End If

        If cboFormPayment.Text = "CHECK" Then
            If txtCheckNum.Text = "" Then
                MessageBox.Show("Please enter a Check Number.", "Check Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCheckNum.Focus()
                Exit Sub
            ElseIf txtBankName.Text = "" Then
                MessageBox.Show("Please enter a Bank Name.", "Bank Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtBankName.Focus()
                Exit Sub
            End If
        End If

        If txtPROR.Text = "" Then
            MessageBox.Show("Please enter a PR/OR Number.", "PR OR Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPROR.Focus()
            Exit Sub
        End If
        If cboFormPayment.Text = "" Then
            MessageBox.Show("Please select form of payment.", "Form Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboFormPayment.Focus()
            Exit Sub
        End If

        If MessageBox.Show("All entries are correct. Continue saving?", "COLLECTION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        Try
            Dim objCollection As New Collection_Class

            objCollection.Insert_Collection(
                InvDate,
                dtpCollection.Value,
                CInt(txtTerms.Text),
                SManCode,
                CDbl(txtInvoiceno.Text),
                txtCustCode.Text,
                txtCustName.Text,
                CDbl(txtPROR.Text),
                CDbl(txtAmountCollected.Text),
                cboFormPayment.Text,
                txtCheckNum.Text,
                dtpCheck.Value,
                txtBankName.Text
                )
            objCollection.Update_AR_Balance(CDbl(txtInvoiceno.Text), CDbl(txtEndingBalance.Text))

            MessageBox.Show("Collection saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Reset_Collection()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try


    End Sub

    Private Sub txtPROR_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPROR.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            btnSelectAR.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub


    Private Sub Reset_Collection()
        dtpCollection.Value = DateTime.Now
        txtCustCode.Enabled = True
        txtCustCode.Text = ""
        txtCustName.Text = ""
        txtTerms.Text = ""
        dtpDue.Value = DateTime.Now
        txtPROR.Enabled = False
        txtPROR.Text = ""
        txtInvoiceno.Text = ""
        btnSelectAR.Visible = False
        txtAmountCollected.Text = ""
        txtAmountCollected.Enabled = False
        cboFormPayment.SelectedIndex = -1
        cboFormPayment.Enabled = False
        dtpCheck.Value = DateTime.Now
        dtpCheck.Enabled = False
        txtCheckNum.Text = ""
        txtCheckNum.Enabled = False
        txtBankName.Text = ""
        txtBankName.Enabled = False
        txtInvoiceAmount.Text = ""
        txtPrevBalance.Text = ""
        txtEndingBalance.Text = ""
        btnSave.Enabled = False
        dtpCollection.Focus()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Reset_Collection()
    End Sub

    Private Sub CenterContent()

        Panel5.Left = (Me.ClientSize.Width - Panel5.Width) \ 2
        Panel5.Top = (Me.ClientSize.Height - Panel5.Height) \ 2

    End Sub

    Private Sub CreateCollection_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub CreateCollection_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        CenterContent()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub dtpCollection_KeyDown(sender As Object, e As KeyEventArgs) Handles dtpCollection.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtCustCode.Focus()
        End If
    End Sub

    'Private Sub txtCustCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustCode.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        e.SuppressKeyPress = True
    '        txtPROR.Focus()
    '    End If
    'End Sub

    'Private Sub txtPROR_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPROR.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        e.SuppressKeyPress = True
    '        txtInvoiceno.Focus()
    '    End If
    'End Sub

    Private Sub txtAmountCollected_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmountCollected.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            cboFormPayment.Focus()
        End If
    End Sub

    Private Sub txtInvoiceno_KeyDown(sender As Object, e As KeyEventArgs) Handles txtInvoiceno.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim frm As New SelectAccountReceivables(Me)
            With frm
                .CustomerCode = txtCustCode.Text
                .StartPosition = FormStartPosition.CenterParent
                .ShowDialog()

            End With
            txtAmountCollected.Focus()
        End If
    End Sub

    Private Sub cboFormPayment_KeyDown(sender As Object, e As KeyEventArgs) Handles cboFormPayment.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            dtpCheck.Focus()
        End If
    End Sub

    Private Sub dtpCheck_KeyDown(sender As Object, e As KeyEventArgs) Handles dtpCheck.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtCheckNum.Focus()
        End If
    End Sub

    Private Sub txtCheckNum_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCheckNum.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtBankName.Focus()
        End If
    End Sub

    Private Sub txtBankName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBankName.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnSave.Focus()
        End If
    End Sub
End Class