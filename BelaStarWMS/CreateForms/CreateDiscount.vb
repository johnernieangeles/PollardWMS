Imports System.Data.OleDb

Public Class CreateDiscount
    Public isNew As Boolean
    Public ClassCode As String

    Private Sub CreateDiscount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        If isNew = False Then
            LoadDiscount()
            txtClass.Enabled = False
            btnSave.Text = "Update"
            Me.Text = "Update Discount"

        Else
            btnSave.Text = "Add"
            Me.Text = "Add Discount"
            btnDelete.Visible = False
        End If
    End Sub
    Private Sub LoadDiscount()
        Dim obj As New Discount_Class
        Dim dt As DataTable = obj.getDiscountByClass(ClassCode)

        If dt.Rows.Count > 0 Then
            txtClass.Text = dt.Rows(0)("CLASS").ToString()
            txtClassname.Text = dt.Rows(0)("CLASSNAME").ToString()
            txtDiscount.Text = dt.Rows(0)("DISCOUNT").ToString()
        End If
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim obj As New Discount_Class

        If txtClass.Text.Trim = "" OrElse
           txtClassname.Text.Trim = "" Then

            MessageBox.Show("Please fill all fields.")
            Exit Sub

        End If

        Dim discountValue As Double

        If Not Double.TryParse(txtDiscount.Text, discountValue) Then
            MessageBox.Show("Invalid discount value.")
            Exit Sub
        End If

        Dim success As Boolean = False

        If isNew Then

            ' ADD

            If obj.CheckIfExists(txtClass.Text.Trim) Then
                MessageBox.Show("Class ID already exists.")
                Exit Sub
            End If

            success = obj.InsertDiscount(
                txtClass.Text.Trim,
                txtClassname.Text.Trim,
                discountValue)
        Else

            If txtClass.Text.Trim <> ClassCode Then

                If obj.CheckIfExists(txtClass.Text.Trim) Then
                    MessageBox.Show("Class ID already exists.")
                    Exit Sub
                End If

            End If

            success = obj.UpdateDiscount(
                ClassCode,
                txtClass.Text.Trim,
                txtClassname.Text.Trim,
                discountValue)

        End If

        If success Then
            If isNew Then

                Masterfile_Logs.AddLog(
            "Discount",
            "Add",
            "Added Discount: " & txtClass.Text.Trim &
            " - " & txtClassname.Text.Trim)

            Else

                Masterfile_Logs.AddLog(
            "Discount",
            "Update",
            "Updated Discount: " & txtClass.Text.Trim &
            " - " & txtClassname.Text.Trim)

            End If

            Me.Close()

        Else

            MessageBox.Show("Failed to save.")

        End If

    End Sub

    Private Sub txtDiscount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscount.KeyPress
        If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) Then
            Exit Sub
        End If
        If e.KeyChar = "."c AndAlso Not txtDiscount.Text.Contains(".") Then
            Exit Sub
        End If
        e.Handled = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
"Are you sure you want to delete this discount?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New Discount_Class

            If obj.deleteDiscount(ClassCode) Then
                MessageBox.Show("discount deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)


                Masterfile_Logs.AddLog(
                "Discount",
                "Delete",
                "Deleted Discount: " & txtClass.Text.Trim &
                " - " & txtClassname.Text.Trim)


                Me.Close()
            Else
                MessageBox.Show("Failed to delete discount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub

    Public Function InsertDiscount(cls As String,
                               className As String,
                               discount As Double) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "INSERT INTO DISCOUNT (CLASS, CLASSNAME, DISCOUNT) " &
                "VALUES (?, ?, ?)"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@CLASS", cls)
                cmd.Parameters.AddWithValue("@CLASSNAME", className)
                cmd.Parameters.AddWithValue("@DISCOUNT", discount)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function

    Public Function UpdateDiscount(cls As String,
                               className As String,
                               discount As Double) As Boolean

        Using conn As New OleDbConnection(My.Settings.ConnString)

            Dim sql As String =
                "UPDATE DISCOUNT " &
                "SET CLASSNAME = ?, DISCOUNT = ? " &
                "WHERE CLASS = ?"

            Using cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("@CLASSNAME", className)
                cmd.Parameters.AddWithValue("@DISCOUNT", discount)
                cmd.Parameters.AddWithValue("@CLASS", cls)

                conn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using
        End Using

    End Function
    Private Sub CreateDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            e.SuppressKeyPress = True
        End If
    End Sub
End Class