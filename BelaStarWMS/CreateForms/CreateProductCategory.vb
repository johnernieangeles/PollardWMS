Public Class CreateProductCategory

    Public isNewCategory As Boolean
    Public CategoryCode As String
    Private Sub CreateProductCategory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        If isNewCategory = False Then
            LoadCategory()
            KryptonButton3.Text = "Update"
            txtcatCode.Enabled = False
        Else
            Dim objCategoryClass As New ProductCategory_Class
            Dim lastCode As Integer = objCategoryClass.get_last_category_code + 1
            txtcatCode.Text = lastCode
            btnDelete.Visible = False
        End If
    End Sub

    Private Sub LoadCategory()
        Dim obj As New ProductCategory_Class
        Dim dt As DataTable = obj.getCategoryByCode(CategoryCode)

        If dt.Rows.Count > 0 Then
            txtcatCode.Text = dt.Rows(0)("K_CODE").ToString()
            txtcatDes.Text = dt.Rows(0)("K_DES").ToString()
        End If
    End Sub



    Private Sub KryptonButton3_Click(sender As Object, e As EventArgs) Handles KryptonButton3.Click
        If txtcatCode.Text.Trim = "" OrElse
       txtcatDes.Text.Trim = "" Then

            MessageBox.Show("Please fill all fields.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)

            Exit Sub

        End If

        Dim obj As New ProductCategory_Class
        Dim success As Boolean = False

        If isNewCategory Then

            If obj.CheckIfExists(txtcatCode.Text.Trim) Then

                MessageBox.Show("Category Code already exists.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

                Exit Sub

            End If

            success = obj.InsertCategory(
            txtcatCode.Text.Trim,
            txtcatDes.Text.Trim)

        Else

            If txtcatCode.Text.Trim <> CategoryCode Then

                If obj.CheckIfExists(txtcatCode.Text.Trim) Then

                    MessageBox.Show("Category Code already exists.",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)

                    Exit Sub

                End If

            End If

            success = obj.UpdateCategory(
            CategoryCode,
            txtcatCode.Text.Trim,
            txtcatDes.Text.Trim)

        End If

        If success Then

            MessageBox.Show("Category saved successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

            If isNewCategory Then

                Masterfile_Logs.AddLog(
            "Product Category",
            "Add",
            "Added Product Category: " & txtcatCode.Text.Trim &
            " - " & txtcatDes.Text.Trim)

            Else

                Masterfile_Logs.AddLog(
            "Product Category",
            "Update",
            "Updated Product Category: " & txtcatCode.Text.Trim &
            " - " & txtcatDes.Text.Trim)

            End If

            Me.Close()

        Else

            MessageBox.Show("Failed to save.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

        End If
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Me.Close()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim result As DialogResult = MessageBox.Show(
"Are you sure you want to delete this product category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Dim obj As New ProductCategory_Class

            If obj.deleteProductCat(CategoryCode) Then
                MessageBox.Show("category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Masterfile_Logs.AddLog(
            "Product Category",
            "Delete",
            "Deleted Product Category: " & txtcatCode.Text.Trim &
            " - " & txtcatDes.Text.Trim)
                Me.Close()
            Else
                MessageBox.Show("Failed to delete category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End If
    End Sub
    Private Sub CreateProductCategory_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            e.SuppressKeyPress = True
        End If
    End Sub
End Class