Public Class CreateCollection

    Private Sub CreateCollection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim con As New DB_Class
        con.Load_to_combo(cboCustCode, "SELECT C_NAME, C_CODE FROM CUSTOMER")

    End Sub

    Private Sub cboCustCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCustCode.SelectedIndexChanged
        txtCustName.Text = cboCustCode.SelectedValue
        txtPROR.Enabled = True
        btnSelectAR.Visible = True
        txtPROR.Focus()
    End Sub

    Private Sub btnSelectAR_Click(sender As Object, e As EventArgs) Handles btnSelectAR.Click
        With SelectAccountReceivables
            .ShowDialog()
            .StartPosition = FormStartPosition.CenterScreen
        End With
    End Sub
End Class