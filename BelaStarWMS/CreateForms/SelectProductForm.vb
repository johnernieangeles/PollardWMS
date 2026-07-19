Public Class SelectProductForm
    Public rowindex As Integer
    Public isFromSales As Boolean
    Private Sub SelectProductForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'RadieDataset.PRODUCT' table. You can move, or remove it, as needed.
        Me.PRODUCTTableAdapter.Fill(Me.RadieDataset.PRODUCT)
        ComboBox1.SelectedIndex = -1
    End Sub

    Private Sub SelectProductForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Enter Then
            If ComboBox1.Text = "" Then Exit Sub
            Dim parts() As String = ComboBox1.Text.Split(New String() {" - "}, StringSplitOptions.None)

            Dim code As String = parts(0)
            Dim description As String = parts(1)
            If isFromSales = True Then
                With CreateSalesDataEntry
                    .KryptonDataGridView1.Rows(rowindex).Cells(0).Value = code
                    .KryptonDataGridView1.BeginEdit(True)
                    Me.Close()
                    Me.Dispose()
                End With
            Else
                With CreatePurchaseOrder
                    .KryptonDataGridView1.Rows(rowindex).Cells(0).Value = code
                    .KryptonDataGridView1.BeginEdit(True)
                    Me.Close()
                    Me.Dispose()
                End With
            End If
        End If
            If e.KeyCode = Keys.Escape Then
            Me.Close()
            Me.Dispose()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.Text = "" Then Exit Sub
        Dim parts() As String = ComboBox1.Text.Split(New String() {" - "}, StringSplitOptions.None)

        Dim code As String = parts(0)
        Dim description As String = parts(1)

        If isFromSales = True Then
            With CreateSalesDataEntry
                .KryptonDataGridView1.Rows(rowindex).Cells(0).Value = code
                .KryptonDataGridView1.BeginEdit(True)
                Me.Close()
                Me.Dispose()
            End With
        Else
            With CreatePurchaseOrder
                .KryptonDataGridView1.Rows(rowindex).Cells(0).Value = code
                .KryptonDataGridView1.BeginEdit(True)
                Me.Close()
                Me.Dispose()
            End With
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        Me.Dispose()
    End Sub


End Class