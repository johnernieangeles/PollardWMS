Imports System.Drawing.Drawing2D
Imports System.Runtime.Intrinsics

Public Interface ChildClass
    Sub commandPass()
End Interface
Public Class Menu_Form

    'Protected Overrides Sub WndProc(ByRef m As Message)
    '    Const WM_NCLBUTTONDOWN As Integer = &HA1
    '    Const HTCAPTION As Integer = 2

    '    If m.Msg = WM_NCLBUTTONDOWN AndAlso m.WParam.ToInt32() = HTCAPTION Then
    '        Return ' block moving
    '    End If

    '    MyBase.WndProc(m)
    'End Sub
    Private Sub Menu_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UserLabel.Text = UserLabel.Text + gUsersFName.ToUpper + " " + gUsersLName.ToUpper
        MenuStrip1.Renderer = New Renderer()
        'Load_MDI(ChartDashboard)
        Panel4.Left = (Panel3.Width - Panel4.Width) \ 2
        Me.MainMenuStrip = MenuStrip1

    End Sub
    Private Sub DrawGradient(pnl As Panel, e As PaintEventArgs)
        If pnl.Width <= 0 Or pnl.Height <= 0 Then Exit Sub

        Dim rect As Rectangle = pnl.ClientRectangle

        Using brush As New LinearGradientBrush(
            rect,
            Color.FromArgb(40, 63, 87),
            Color.FromArgb(140, 139, 115),
            LinearGradientMode.Horizontal)

            Dim blend As New ColorBlend()
            blend.Colors = {
                Color.FromArgb(40, 63, 87),
                Color.FromArgb(98, 168, 126),
                Color.FromArgb(140, 139, 115)
            }

            blend.Positions = {0.0F, 0.85F, 1.0F}
            brush.InterpolationColors = blend

            e.Graphics.FillRectangle(brush, rect)
        End Using

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        DrawGradient(Panel1, e)
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint
        DrawGradient(Panel3, e)
    End Sub

    Private Sub ProductToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProductToolStripMenuItem.Click
        Load_MDI(Search_Product)
    End Sub

    Private Sub CustomerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerToolStripMenuItem.Click
        Load_MDI(Search_Customer)
    End Sub


    Public Sub Load_MDI(ByVal Search_FORM As Form)
        For Each frm As Form In Me.MdiChildren
            If frm.Name = Search_FORM.Name Then
                frm.Activate()
                Return
            End If
        Next
        If Me.ActiveMdiChild IsNot Nothing Then
            Me.ActiveMdiChild.Close()
        End If
        Search_FORM.MdiParent = Me

        Search_FORM.WindowState = FormWindowState.Normal
        Search_FORM.StartPosition = FormStartPosition.CenterScreen
        Search_FORM.FormBorderStyle = FormBorderStyle.None
        Search_FORM.Dock = DockStyle.Top
        Search_FORM.Show()
    End Sub

    Private Sub Menu_Form_Closed(sender As Object, e As EventArgs) Handles MyBase.Closed
        Application.Exit
    End Sub

    'Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    '    Load_MDI(ChartDashboard)
    'End Sub

    Private Sub CategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CategoryToolStripMenuItem.Click
        Load_MDI(Search_ProductCategory)
    End Sub

    Private Sub SalesmanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesmanToolStripMenuItem.Click
        Load_MDI(Search_Salesman)
    End Sub

    Private Sub DiscountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DiscountToolStripMenuItem.Click
        Load_MDI(Search_Discount)
    End Sub

    Private Sub RouteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RouteToolStripMenuItem.Click
        Load_MDI(Search_Route)
    End Sub

    Private Sub SalesDataEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesDataEntryToolStripMenuItem.Click
        Load_MDI(DashBoard)
        With CreateSalesDataEntry
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With

    End Sub

    Private Sub PurchaseOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseOrderToolStripMenuItem.Click
        Load_MDI(DashBoard)
        With CreatePurchaseOrder
            .StartPosition = FormStartPosition.CenterScreen

            .ShowDialog()
        End With

    End Sub

    Private Sub PurchaseAdjustmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseAdjustmentToolStripMenuItem.Click
        Load_MDI(DashBoard)
        With PurchaseAdjust
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub WAREHOUSEINVENTORYToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WAREHOUSEINVENTORYToolStripMenuItem.Click
        Load_MDI(warehouse_inv)
    End Sub

    Private Sub COLLECTIONToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONToolStripMenuItem.Click
        Load_MDI(CreateCollection)
    End Sub

    Private Sub SalesAdjustmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesAdjustmentToolStripMenuItem.Click
        Load_MDI(DashBoard)
        With Search_SalesAdjustment
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub
    Private Sub ADJUSTRECEIVABLESToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ADJUSTRECEIVABLESToolStripMenuItem.Click
        Load_MDI(Adjustment_Receivable_Report_Form)
    End Sub

    Private Sub COLLECTIONREPORTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONREPORTToolStripMenuItem.Click
        With Collection_Report_Form
            .StartPosition = FormStartPosition.CenterScreen
            If Me.ActiveMdiChild IsNot Nothing Then
                Load_MDI(DashBoard)
            End If
            .ShowDialog()
        End With
    End Sub

    Private Sub RETURNEDCHECKSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RETURNEDCHECKSToolStripMenuItem.Click
        Load_MDI(CreateReturnedChecks)
    End Sub

    Private Sub RECEIVABLEREPORTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLEREPORTToolStripMenuItem.Click
        Load_MDI(Recivable_PerAgent_Report_Form)
    End Sub

    Private Sub RECEIVABLEPDCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLEPDCToolStripMenuItem.Click
        Load_MDI(Receivable_PerAgent_PDC_Report_Form)
    End Sub

    Private Sub COLLECTIONADJUSTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONADJUSTToolStripMenuItem.Click
        Load_MDI(SelectCollectionAdjustment)
    End Sub

    Private Sub STATEMENTOFACCOUNTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles STATEMENTOFACCOUNTToolStripMenuItem.Click
        Load_MDI(SOA_Report)
    End Sub

    Private Sub LoadingSummaryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadingSummaryToolStripMenuItem.Click
        Load_MDI(DashBoard)
        With LoadingSummary
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub WarehouseReceivingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WarehouseReceivingToolStripMenuItem.Click
        With WareHouseReceiving
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub


    Private Sub BADDEBTSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BADDEBTSToolStripMenuItem.Click
        Load_MDI(BadDebts_Report_Form)
    End Sub

    Private Sub COLLECTIONAGINGToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONAGINGToolStripMenuItem.Click
        Load_MDI(Collection_Aging_Report_Form)
    End Sub

    Private Sub RECEIVABLESPERTOWNToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLESPERTOWNToolStripMenuItem.Click
        Load_MDI(Receivable_Town_Report_Form)
    End Sub
    Private Sub SalesSummaryPerInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesSummaryPerInvoiceToolStripMenuItem.Click
        Load_MDI(Report_SummaryPerInvoice)
    End Sub

    Private Sub SalesReportPerProductCategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerProductCategoryToolStripMenuItem.Click
        Load_MDI(Report_perProductCategory)
    End Sub

    Private Sub SalesSummaryPerDayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesSummaryPerDayToolStripMenuItem.Click
        Load_MDI(Report_SalesPerDay)
    End Sub

    Private Sub SalesReportPerCustomerSKUToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerCustomerSKUToolStripMenuItem.Click
        Load_MDI(Report_perCustomerSKU)
    End Sub

    Private Sub SalesReportPerRouteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerRouteToolStripMenuItem.Click
        Load_MDI(Report_perRoute)
    End Sub
    Private Sub InvoicingPrintingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InvoicingPrintingToolStripMenuItem.Click
        With SelectInvoice
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub UsersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UsersToolStripMenuItem.Click
        Load_MDI(Search_User)
    End Sub

    Private Sub PurchasePerInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs)
        With Purchase_Per_Invoice_Report
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub TotalPerInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs)
        With Total_Per_Invoice_Report
            .StartPosition = FormStartPosition.CenterScreen
            ._fromTotalPerInvoiceReport = True
            .ShowDialog()
        End With
    End Sub

    Private Sub PurchaseReportPerItemToolStripMenuItem_Click(sender As Object, e As EventArgs)
        With Total_Per_Invoice_Report
            .StartPosition = FormStartPosition.CenterScreen
            ._fromTotalPerItemReport = True
            .ShowDialog()
        End With
    End Sub

    Private Sub MonthlyPurchasedSummaryToolStripMenuItem_Click(sender As Object, e As EventArgs)
        With Purchase_Report_per_Year
            .StartPosition = FormStartPosition.CenterScreen

            .ShowDialog()
        End With
    End Sub
    Private Sub SalesReportPerSalesmanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerSalesmanToolStripMenuItem.Click
        Load_MDI(Report_perSalesman)
    End Sub

    Private Sub SalesReportPerYearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerYearToolStripMenuItem.Click
        Load_MDI(Report_perYear)
    End Sub

    Private Sub TopAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TopAccountsToolStripMenuItem.Click
        Load_MDI(Report_TopAccount)
    End Sub

    Private Sub PurchasePerInvoiceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PurchasePerInvoiceToolStripMenuItem1.Click
        Load_MDI(Purchase_Per_Invoice_Report)
    End Sub

    Private Sub TotalPerInvoiceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles TotalPerInvoiceToolStripMenuItem1.Click
        With Total_Per_Invoice_Report

            ._fromTotalPerInvoiceReport = True
            Load_MDI(Total_Per_Invoice_Report)
        End With
    End Sub

    Private Sub PurchaseReportPerItemToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PurchaseReportPerItemToolStripMenuItem1.Click
        With Total_Per_Invoice_Report

            ._fromTotalPerItemReport = True
            Load_MDI(Total_Per_Invoice_Report)
        End With
    End Sub

    Private Sub MonthlyPurchasedSummaryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MonthlyPurchasedSummaryToolStripMenuItem1.Click
        Load_MDI(Purchase_Report_per_Year)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        If Me.ActiveMdiChild IsNot Nothing Then
            Load_MDI(DashBoard)
        End If
    End Sub

    Private Sub PriceListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PriceListToolStripMenuItem.Click
        Load_MDI(Report_PriceList)
    End Sub

    Private Sub CustomerListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerListToolStripMenuItem.Click
        Load_MDI(Report_CustomerPerSalesMan)
    End Sub

    Private Sub SalesmanToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SalesmanToolStripMenuItem1.Click
        Load_MDI(Report_salesmanList)
    End Sub

    Private Sub CategoryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CategoryToolStripMenuItem1.Click
        Load_MDI(Report_Category)
    End Sub

    Private Sub RouteToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles RouteToolStripMenuItem1.Click
        Load_MDI(Report_routeList)
    End Sub
End Class