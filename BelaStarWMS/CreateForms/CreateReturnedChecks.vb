Imports System.ComponentModel
Imports System.Data.Common
Imports System.Data.OleDb

Public Class CreateReturnedChecks

    Public Route As String
    Private Sub CreateReturnedChecks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMemoNum.Focus()
        txtMemoNum.Text = Select_NewAR()
        CenterContent()
    End Sub

    Private Sub txtMemoNum_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMemoNum.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            dtpTransDate.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtCustCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCustCode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            txtScode.Focus()
        ElseIf Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Select_Customer()
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT TOP 1 C_NAME, C_SRCODE, C_SRNAME, C_TERMS, C_ROUTECOD FROM CUSTOMER WHERE C_CODE = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@CustCode", txtCustCode.Text)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    txtCustName.Text = row("C_NAME")
                    txtScode.Text = row("C_SRCODE")
                    txtSname.Text = row("C_SRNAME")
                    txtTerm.Text = row("C_TERMS")
                    dtpDue.Value = dtpTransDate.Value.AddDays(CInt(row("C_TERMS")) - 1)
                    Route = row("C_ROUTECOD")
                Next
            Else
                MessageBox.Show("Customer does not exist.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCustName.Text = ""
                txtScode.Text = ""
                txtSname.Text = ""
                txtTerm.Text = ""
                dtpDue.Value = Date.Now
                Route = ""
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
            txtScode.Text = ""
            txtSname.Text = ""
            txtTerm.Text = ""
            dtpDue.Value = Date.Now
            txtCustCode.Focus()
        End If
    End Sub

    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress

        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            btnSave.Focus()
        ElseIf Char.IsDigit(e.KeyChar) OrElse e.KeyChar = ChrW(Keys.Back) Then
            e.Handled = False

        ElseIf e.KeyChar = "."c Then

            ' allow only one decimal point
            If txtAmount.Text.Contains(".") Then
                e.Handled = True
            End If

        Else
            e.Handled = True
        End If
    End Sub


    Private Sub Select_Salesman()
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT TOP 1 ASALESMAN FROM AGENT WHERE ACODE = ?"
            Dim params As New List(Of OleDbParameter) From {
                New OleDbParameter("@SCode", txtScode.Text)
            }
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text, params)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    txtSname.Text = row("ASALESMAN")
                Next
            Else
                MessageBox.Show("Salesman does not exist.", "Salesman Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtSname.Text = ""
                txtScode.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub txtScode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtScode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            txtAmount.Focus()
        ElseIf Not Char.IsLetterOrDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtScode_Validating(sender As Object, e As CancelEventArgs) Handles txtScode.Validating
        If txtScode.Text <> "" Then
            Select_Salesman()
        Else
            txtSname.Text = ""
        End If
    End Sub

    Private Function Select_NewAR()
        Dim LastInvno As Integer
        Try
            Dim DB As New DB_Class
            Dim sql As String = "SELECT ISNULL(MAX(AR_INVNO), 0) AS LastInvNo FROM AR"
            Dim dt As DataTable = DB.ExecuteReader(sql, CommandType.Text)

            If dt.Rows.Count > 0 Then
                For Each row In dt.Rows
                    LastInvno = CInt(row("LastInvNo")) + 1
                Next
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
        Return LastInvno
    End Function

    Private Sub txtAmount_Validating(sender As Object, e As CancelEventArgs) Handles txtAmount.Validating
        If txtAmount.Text <> "" Then
            txtAmount.Text = CDbl(txtAmount.Text.Replace(",", "")).ToString("N2")
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Reset_RC()
    End Sub

    Private Sub Reset_RC()
        txtMemoNum.Text = Select_NewAR()
        dtpTransDate.Value = Date.Now
        txtCustCode.Text = ""
        txtCustName.Text = ""
        txtScode.Text = ""
        txtSname.Text = ""
        txtTerm.Text = ""
        txtAmount.Text = ""
        txtRemark.Text = "RC"
        Route = ""
        txtMemoNum.Focus()
    End Sub

    Private Sub dtpTransDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpTransDate.ValueChanged
        If txtTerm.Text <> "" Then
            dtpDue.Value = dtpTransDate.Value.AddDays(CInt(txtTerm.Text))
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtMemoNum.Text = "" Then
            MessageBox.Show("Please enter a Memo Number.", "Memo Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMemoNum.Focus()
            Exit Sub
        End If

        If txtCustName.Text = "" Then
            MessageBox.Show("Please enter a Customer.", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustCode.Focus()
            Exit Sub
        End If

        If txtSname.Text = "" Then
            MessageBox.Show("Please enter a Salesman.", "Salesman", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtScode.Focus()
            Exit Sub
        End If

        If CDbl(txtAmount.Text).ToString("N2") = 0 Then
            MessageBox.Show("Please enter a valid collection amount greater than zero.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmount.Focus()
            Exit Sub
        End If

        If txtRemark.Text = "" Then
            MessageBox.Show("Please enter a Remark.", "Remark", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtScode.Focus()
            Exit Sub
        End If

        If MessageBox.Show("All entries are correct. Continue saving?", "Returned Checks", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        txtMemoNum.Text = Select_NewAR()

        Try
            Dim objCollection As New Collection_Class

            objCollection.Insert_Returned_Check(
                txtMemoNum.Text,
                dtpTransDate.Value,
                txtCustCode.Text,
                txtCustName.Text,
                txtScode.Text,
                CInt(txtTerm.Text),
                dtpDue.Value,
                CDbl(txtAmount.Text),
                CDbl(txtAmount.Text),
                txtRemark.Text,
                Route
            )
            MessageBox.Show("Collection saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Reset_RC()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
        End Try
    End Sub

    Private Sub CreateReturnedChecks_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub CenterContent()

        Panel1.Left = (Me.ClientSize.Width - Panel1.Width) \ 2
        Panel1.Top = (Me.ClientSize.Height - Panel1.Height) \ 2

    End Sub

    Private Sub CreateReturnedChecks_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        CenterContent()
    End Sub

    Private Sub btnCancel_Click_1(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim parent As Menu_Form = CType(Me.MdiParent, Menu_Form)
        parent.Load_MDI(New DashBoard())
    End Sub

    Private Sub dtpTransDate_KeyDown(sender As Object, e As KeyEventArgs) Handles dtpTransDate.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtCustCode.Focus()
        End If
    End Sub
End Class