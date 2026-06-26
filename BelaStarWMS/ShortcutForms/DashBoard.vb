Public Class DashBoard
    Private Sub DashBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadSalesHist()
        LoadMonthlySales()
        load_Critical_Product()
        ComboBox1.Text = Date.Now.ToString("MMMM")
        load_top_Agent()
    End Sub





    Private Sub loadSalesHist()
        Dim con As New DB_Class

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SET DATEFIRST 1
                            SELECT SALES_DATE,SUM(SALES_AMT) as SALES_AMT FROM SALEHIST WHERE (CONVERT(DATE,SALES_DATE) BETWEEN DATEADD(DAY,-7,'" & Date.Now.ToString("MM-dd-yyyy") & "') AND '" & Date.Now.ToString("MM-dd-yyyy") & "'  )

                            GROUP BY SALES_DATE
                            ORDER BY SALES_DATE ASC
                            ", CommandType.Text)

        Dim dt2 As DataTable = con.ExecuteReader("
                            SELECT PO_DATE,SUM(AMOUNT) as AMT FROM PURHIST WHERE (CONVERT(DATE,PO_DATE) BETWEEN DATEADD(DAY,-7,'" & Date.Now.ToString("MM-dd-yyyy") & "') AND '" & Date.Now.ToString("MM-dd-yyyy") & "'  )

                            GROUP BY PO_DATE
                            ORDER BY PO_DATE
                            ", CommandType.Text)

        'Chart1.Series.Clear()
        ''    Chart1.Series("SALES").ChartType = DataVisualization.Charting.SeriesChartType.Column
        ''Chart1.Series("PURCHASE").ChartType = DataVisualization.Charting.SeriesChartType.Column

        For Each row As DataRow In dt.Rows
            Chart1.Series("SALES").Points.AddXY(CDate(row("SALES_DATE")).ToString("MMM,dd"), CDec(row("SALES_AMT")).ToString("N2"))
        Next
        For Each row2 As DataRow In dt2.Rows
            Chart1.Series("PURCHASE").Points.AddXY(CDate(row2("PO_DATE")).ToString("MMM,dd"), CDec(row2("AMT")).ToString("N2"))
        Next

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

        Dim conn As New OleDb.OleDbConnection(My.Settings.ConnString)
        Dim dt As DataTable = con.ExecuteReader("SELECT PROD_CODE,PRO_DES,MIN_STOCKS,STOCK_CASE FROM PRODUCT WHERE MIN_STOCKS > STOCK_CASE 
                                                    order by PROD_CODE
                                                  ", CommandType.Text)

        For Each row In dt.Rows
            DataGridView1.Rows.Add(row("PROD_CODE"), row("PRO_DES"), CDec(row("MIN_STOCKS")).ToString("n2"), CDec(row("STOCK_CASE")).ToString("n2"))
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
End Class