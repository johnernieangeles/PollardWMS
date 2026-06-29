Public Class SearchLoadingSummary
    Public _dateFrom As Date
    Public _dateTo As Date
    Private Sub SearchLoadingSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Label1.Text = "RECORD : " & DataGridView1.Rows.Count & " / " & DataGridView1.Rows.Count
    End Sub

    Private Sub SearchLoadingSummary_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub DataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        Dim count As Integer = 0
        For Each row In DataGridView1.Rows

            If row.cells("cs_remarks").value <> "" Then
                count += 1
            End If
        Next
        Label1.Text = "RECORD : " & DataGridView1.Rows.Count - count & " / " & DataGridView1.Rows.Count
    End Sub

    Private Sub SearchLoadingSummary_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If


        If e.KeyCode = Keys.F1 Then

            DataGridView1.EndEdit()
            DataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)

            Dim dt As New DataTable()
            dt.Columns.Add("CS_INV")
            For Each row In DataGridView1.Rows

                If row.Cells("cs_remarks").Value = "C" Or row.Cells("cs_remarks").Value = "c" Then

                    dt.Rows.Add(row.Cells("CS_INV").Value)

                End If


            Next
            If dt.Rows.Count = 0 Then
                MsgBox("No record selected. Please select at least one record to view the summary.", MsgBoxStyle.Information)
                Exit Sub
            End If
            Dim dt2 As New DataTable()

            dt2 = load_Summary(dt)

            For i As Integer = DataGridView1.Rows.Count - 1 To 0 Step -1
                If Not DataGridView1.Rows(i).IsNewRow Then
                    If DataGridView1.Rows(i).Cells("cs_remarks").Value Is Nothing Then Continue For
                    Dim val As String = DataGridView1.Rows(i).Cells("cs_remarks").Value.ToString()

                    If val.ToUpper() = "C" Or val.ToLower = "C" Then
                        DataGridView1.Rows.RemoveAt(i)
                    End If

                End If
            Next
            With TruckLoadingSummary
                ' .DataGridView1.DataSource = dt2
                ._dt = dt
                ._datefrom = _dateFrom
                ._dateto = _dateTo
                .ShowDialog()
            End With

        End If
    End Sub

    Private Function load_Summary(dt As DataTable) As DataTable

        Dim dt2 As New DataTable()
        Dim con As New DB_Class

        Dim invoices = dt.AsEnumerable().
                  Select(Function(r) "'" & r("CS_INV").ToString().Replace("'", "''") & "'")
        If dt.Rows.Count > 0 Then

            dt2 = con.ExecuteReader(
            "
            
                     SELECT SCODE_PROD , S_DESC,sum(SALES_CASE) as SALES_CASE,sum(SALES_PACK) as  SALES_PACK FROM SALEHIST WHERE SALES_INV IN (" & String.Join(",", invoices) & ")
                     GROUP BY SCODE_PROD,S_DESC ORDER BY SCODE_PROD
            ", CommandType.Text
        )

        End If
        Return dt2
    End Function

    Private Sub SearchLoadingSummary_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub
End Class