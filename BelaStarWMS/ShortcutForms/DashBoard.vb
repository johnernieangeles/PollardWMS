Public Class DashBoard
    Private Sub DashBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadSalesHist()
        LoadMonthlySales()
        ComboBox3.Text = Date.Now.ToString("MMMM")
        ComboBox2.Text = 10
        load_Critical_Product()
        ComboBox1.Text = Date.Now.ToString("MMMM")
        load_top_Agent()
    End Sub





    Private Sub loadSalesHist()
        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SET DATEFIRST 1
                            SELECT CONVERT(DATE,SALES_DATE) AS SALES_DATE,SUM(SALES_AMT) as SALES_AMT FROM SALEHIST WHERE (CONVERT(DATE,SALES_DATE) BETWEEN DATEADD(DAY,-7,'" & Date.Now.ToString("MM-dd-yyyy") & "') AND '" & Date.Now.ToString("MM-dd-yyyy") & "'  )

                            GROUP BY SALES_DATE
                            ORDER BY SALES_DATE ASC
                            ", CommandType.Text)

        Dim dt2 As DataTable = con.ExecuteReader("
                              
                             WITH CTE AS(
                             SELECT CONVERT(DATE,PO_DATE) AS  PO_DATE ,SUM(AMOUNT) as AMT,FREIGHT,
                             ROW_NUMBER() OVER (PARTITION BY PURHIST.PO_NO ORDER BY PURHIST.PO_DATE) AS rn
                             FROM PURHIST WHERE (CONVERT(DATE,PO_DATE) BETWEEN DATEADD(DAY,-7,'" & Date.Now.ToString("MM-dd-yyyy") & "') AND '" & Date.Now.ToString("MM-dd-yyyy") & "'  )

                              GROUP BY PO_DATE,FREIGHT,PO_NO
                             )
                             SELECT PO_DATE,SUM(AMT) - CASE
                                    WHEN rn = 1 THEN SUM(FREIGHT)
                                    ELSE 0
                                END AS AMT  FROM CTE
                             GROUP BY PO_DATE,rn
                             ORDER BY PO_DATE

                            ", CommandType.Text)

        'Chart1.Series.Clear()
        ''    Chart1.Series("SALES").ChartType = DataVisualization.Charting.SeriesChartType.Column
        ''Chart1.Series("PURCHASE").ChartType = DataVisualization.Charting.SeriesChartType.Column
        Chart1.Series("SALES").Points.Clear()
        Chart1.Series("PURCHASE").Points.Clear()

        Chart1.Series("SALES").ChartType =
    DataVisualization.Charting.SeriesChartType.Column

        Chart1.Series("PURCHASE").ChartType =
    DataVisualization.Charting.SeriesChartType.Column


        '========================================
        ' ADD 8 DAYS
        '========================================
        For d As Integer = 7 To 0 Step -1

            Dim currentDate As Date = Date.Today.AddDays(-d)
            Dim label As String = currentDate.ToString("MMM dd")

            Dim salesAmount As Double = 0
            Dim purchaseAmount As Double = 0


            'SALES
            For Each row As DataRow In dt.Rows

                If CDate(row("SALES_DATE")).Date = currentDate.Date Then

                    salesAmount = CDbl(row("SALES_AMT"))
                    Exit For

                End If

            Next


            'PURCHASE
            For Each row As DataRow In dt2.Rows

                If CDate(row("PO_DATE")).Date = currentDate.Date Then

                    purchaseAmount = CDbl(row("AMT"))
                    Exit For

                End If

            Next


            'Add same X category to both series
            Chart1.Series("SALES").Points.AddXY(label, salesAmount)
            Chart1.Series("PURCHASE").Points.AddXY(label, purchaseAmount)

        Next


        '========================================
        ' FORMAT VALUES
        '========================================
        Chart1.Series("SALES").LabelFormat = "N2"
        Chart1.Series("PURCHASE").LabelFormat = "N2"


        '========================================
        ' X AXIS
        '========================================
        With Chart1.ChartAreas("ChartArea1").AxisX

            .Enabled = DataVisualization.Charting.AxisEnabled.True

            .CustomLabels.Clear()

            .Minimum = 0.5
            .Maximum = 8.5

            .Interval = 1

            .MajorTickMark.Enabled = True
            .MajorGrid.Enabled = True

            .LabelStyle.Enabled = True
            .LabelStyle.ForeColor = Color.Black
            .LabelStyle.Font =
        New Font("Microsoft Sans Serif", 8)

            .IsMarginVisible = False

        End With


        '========================================
        ' FORCE X AXIS LABELS
        '========================================
        For i As Integer = 0 To 7

            Dim currentDate As Date =
        Date.Today.AddDays(i - 7)

            Dim lbl As New DataVisualization.Charting.CustomLabel()

            lbl.FromPosition = i + 0.5
            lbl.ToPosition = i + 1.5
            lbl.Text = currentDate.ToString("MMM dd")

            Chart1.ChartAreas("ChartArea1").AxisX.CustomLabels.Add(lbl)

        Next


        Chart1.Invalidate()
        Chart1.Update()
    End Sub

    Private Sub LoadMonthlySales()
        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SET DATEFIRST 1
                            
                                                SELECT 
                                                DATENAME(MONTH, SALES_DATE) AS MONTHS,
                                                SUM(SALES_AMT) AS SALES_AMT
                                                FROM SALEHIST
                                                WHERE SALES_DATE BETWEEN DATEADD(MONTH, -3, GETDATE()) AND GETDATE()
                                                GROUP BY DATENAME(MONTH, SALES_DATE), MONTH(SALES_DATE)
                                                ORDER BY MONTH(SALES_DATE)
                                                  ", CommandType.Text)

        Dim dt2 As DataTable = con.ExecuteReader("SELECT 
                                                DATENAME(MONTH, PO_DATE) AS MONTHS,
                                                SUM(AMOUNT) AS PO_AMT
                                                FROM PURHIST
                                                WHERE PO_DATE BETWEEN DATEADD(MONTH, -3, GETDATE()) AND GETDATE()
                                                GROUP BY DATENAME(MONTH, PO_DATE), MONTH(PO_DATE)
                                                ORDER BY MONTH(PO_DATE)", CommandType.Text)



        'Chart1.Series.Clear()
        ''    Chart1.Series("SALES").ChartType = DataVisualization.Charting.SeriesChartType.Column
        ''Chart1.Series("PURCHASE").ChartType = DataVisualization.Charting.SeriesChartType.Column

        For Each row As DataRow In dt.Rows
            Chart2.Series("MONTHLY_SALES").Points.AddXY(row("MONTHS"), CDec(row("SALES_AMT")).ToString("N2"))
        Next
        For Each row2 As DataRow In dt2.Rows
            Chart2.Series("MONTHLY_PURCHASE").Points.AddXY(row2("MONTHS"), CDec(row2("PO_AMT")).ToString("N2"))
        Next
    End Sub



    Private Sub load_Critical_Product()
        Dim con As New DB_Class
        DataGridView1.Rows.Clear()
        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP " & ComboBox2.Text & " DENSE_RANK() OVER (ORDER BY SUM(SALES_AMT) DESC) AS RankNo, SALEHIST.CUSTCODE, CUSTOMER.C_NAME, CUSTOMER.C_ADDRESS , SUM(SALES_AMT) AS 'AMOUNT'
                                                    FROM SALEHIST
                                                    INNER JOIN CUSTOMER ON SALEHIST.CUSTCODE = CUSTOMER.C_CODE
                                                    WHERE (DATENAME(MONTH, SALES_DATE) = '" & ComboBox3.Text & "' AND DATEPART(YEAR,SALES_DATE) =  '" & Date.Now.ToString("yyyy") & "')
                                                    GROUP BY CUSTCODE,C_NAME,C_ADDRESS
                                                    ORDER BY SUM(SALES_AMT)  DESC
                                                  ", CommandType.Text)

        For Each row In dt.Rows
            DataGridView1.Rows.Add(row("RankNo"), row("CUSTCODE"), row("C_NAME"), row("C_ADDRESS"), CDec(row("AMOUNT")).ToString("n2"))
        Next

    End Sub


    Private Sub load_top_Agent()
        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SELECT TOP 10 DATENAME(MONTH, SALES_DATE) AS MONTHS,AGENT.ASALESMAN,SUM(SALES_AMT) as SALES_AMT
                                FROM SALEHIST INNER JOIN AGENT ON  SALEHIST.S_SRCODE = AGENT.ACODE

                                WHERE DATENAME(MONTH, SALES_DATE)  = '" & ComboBox1.Text & "' and DATEPART(YEAR,SALES_DATE) = '" & Date.Now.ToString("yyyy") & "'

                                GROUP BY DATENAME(MONTH, SALES_DATE),AGENT.ASALESMAN
                                ORDER BY SUM(SALES_AMT) DESC
                            ", CommandType.Text)

        'Dim dt2 As DataTable = con.ExecuteReader("
        '                    SELECT PO_DATE,SUM(AMOUNT) as AMT FROM PURHIST WHERE (PO_DATE BETWEEN DATEADD(DAY,-7,'05/31/26') AND '05/31/26'  )

        '                    GROUP BY PO_DATE
        '                    ORDER BY PO_DATE
        '                    ", CommandType.Text)


        ''    Chart1.Series("SALES").ChartType = DataVisualization.Charting.SeriesChartType.Column
        ''Chart1.Series("PURCHASE").ChartType = DataVisualization.Charting.SeriesChartType.Column
        Chart3.Series("SALES").Points.Clear()

        For Each row As DataRow In dt.Rows
            Chart3.Series("SALES").Points.AddXY(row("ASALESMAN"), CDec(row("SALES_AMT")).ToString("N2"))
        Next
        'For Each row2 As DataRow In dt2.Rows
        '    Chart1.Series("PURCHASE").Points.AddXY(CDate(row2("PO_DATE")).ToString("MMM,dd"), CDec(row2("AMT")).ToString("N2"))
        'Next
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedValueChanged
        load_top_Agent()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.Text = "" Or ComboBox3.Text = "" Then Exit Sub
        load_Critical_Product()
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.Text = "" Or ComboBox2.Text = "" Then Exit Sub
        load_Critical_Product()
    End Sub


End Class