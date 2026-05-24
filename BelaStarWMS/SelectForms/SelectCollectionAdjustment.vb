Imports System.Reflection.Emit

Public Class SelectCollectionAdjustment
    Private Sub SelectCollectionAdjustmen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterLabel()
        Dim frm As New CreateCollectionAdjustment()

        If frm.ShowDialog() = DialogResult.OK Then

            Dim invDate As Date = frm.InvoiceDate
            Dim invNo As String = frm.InvoiceNumber
            Dim custCode As String = frm.CustomerCode

            Try
                Dim objCollection As New Collection_Class
                objCollection.Load_Collection_Adjustment(dgvColAdj, invDate, invNo, custCode)
                If dgvColAdj.Rows.Count > 0 Then
                    btnDELETE.Enabled = True
                Else
                    btnDELETE.Enabled = False
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
            End Try

        End If
    End Sub
    Private Sub CenterLabel()
        Label1.Left = (KryptonPanel1.Width - Label1.Width) \ 2
        Label1.Top = (KryptonPanel1.Height - Label1.Height) \ 2

        Dim spacing As Integer = 10

        Dim totalWidth As Integer =
            btnDELETE.Width + btnFIND.Width + spacing

        Dim startX As Integer =
            (KryptonPanel2.ClientSize.Width - totalWidth) \ 2

        btnDELETE.Left = startX
        btnFIND.Left = btnDELETE.Right + spacing

        btnDELETE.Top = (KryptonPanel2.ClientSize.Height - btnDELETE.Height) \ 2
        btnFIND.Top = btnDELETE.Top

    End Sub

    Private Sub btnFIND_Click(sender As Object, e As EventArgs) Handles btnFIND.Click
        Dim frm As New CreateCollectionAdjustment()

        If frm.ShowDialog() = DialogResult.OK Then

            Dim invDate As Date = frm.InvoiceDate
            Dim invNo As String = frm.InvoiceNumber
            Dim custCode As String = frm.CustomerCode

            Try
                Dim objCollection As New Collection_Class
                objCollection.Load_Collection_Adjustment(dgvColAdj, invDate, invNo, custCode)
                If dgvColAdj.Rows.Count > 0 Then
                    btnDELETE.Enabled = True
                Else
                    btnDELETE.Enabled = False
                End If

            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "ERROR")
            End Try

        End If
    End Sub

    Private Sub btnDELETE_Click(sender As Object, e As EventArgs) Handles btnDELETE.Click

        If MessageBox.Show("Are you sure you want to delete the selected collection record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Dim objCollection As New Collection_Class
        With dgvColAdj.SelectedRows(0)
            If objCollection.Remove_Collection(CDate(.Cells("Invoice Date").Value), CDate(.Cells("Collection Date").Value), .Cells("Invoice No").Value.ToString(), .Cells("Customer Code").Value.ToString(),
                .Cells("OR No").Value.ToString(), CDbl(.Cells("Amount").Value.ToString()), .Cells("Collect Type").Value.ToString()) Then
                'Logs
                Try
                    Dim objColectionLogs As New CollectionAdjutment_Logs
                    objColectionLogs.InsertCollection_Logs(
                        CDate(.Cells("Invoice Date").Value),
                        CDate(.Cells("Collection Date").Value),
                        .Cells("Salesman Code").Value.ToString(),
                        .Cells("Invoice No").Value.ToString(),
                        .Cells("Customer Code").Value.ToString(),
                        .Cells("OR No").Value.ToString(),
                        CDbl(.Cells("Amount").Value.ToString()),
                        .Cells("Collect Type").Value.ToString(),
                        .Cells("Check No").Value.ToString(),
                        CDate(.Cells("Check Date").Value),
                        .Cells("Bank").Value.ToString(),
                        gUsersId)
                Catch ex As Exception
                    'Do Nothing muna
                End Try

                MessageBox.Show("Collection record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                dgvColAdj.Rows.Remove(dgvColAdj.SelectedRows(0))
                If dgvColAdj.Rows.Count > 0 Then
                    btnDELETE.Enabled = True
                Else
                    btnDELETE.Enabled = False
                End If
            Else

            End If
        End With

    End Sub
End Class