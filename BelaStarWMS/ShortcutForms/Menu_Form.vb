Imports System.Drawing.Drawing2D
Imports System.Runtime.Intrinsics

Public Interface ChildClass
    Sub commandPass()
End Interface
Public Class Menu_Form

    Dim ModuleName As String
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
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_Product)
        End If
    End Sub

    Private Sub CustomerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_Customer)
        End If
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
        Application.Exit()
    End Sub

    'Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    '    Load_MDI(ChartDashboard)
    'End Sub

    Private Sub CategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CategoryToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_ProductCategory)
        End If
    End Sub

    Private Sub SalesmanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesmanToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_Salesman)
        End If
    End Sub

    Private Sub DiscountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DiscountToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_Discount)
        End If
    End Sub

    Private Sub RouteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RouteToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERDATA LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_Route)
        End If
    End Sub

    Private Sub SalesDataEntryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesDataEntryToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES ENTRY"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(CreateSalesDataEntry)
            With CreateSalesDataEntry
                .StartPosition = FormStartPosition.CenterScreen
                '    .ShowDialog()
            End With
        End If

    End Sub

    Private Sub PurchaseOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseOrderToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(CreatePurchaseOrder)
            With CreatePurchaseOrder
                .StartPosition = FormStartPosition.CenterScreen

                ' .ShowDialog()
            End With
        End If
    End Sub

    Private Sub PurchaseAdjustmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseAdjustmentToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE ADJUSTMENT"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(DashBoard)
            With PurchaseAdjust
                .StartPosition = FormStartPosition.CenterScreen
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub WAREHOUSEINVENTORYToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WAREHOUSEINVENTORYToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "INVENTORY"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(warehouse_inv)
        End If
    End Sub

    Private Sub COLLECTIONToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "COLLECTION"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(CreateCollection)
        End If

    End Sub

    Private Sub SalesAdjustmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesAdjustmentToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES ADJUSTMENT"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(DashBoard)
            With Search_SalesAdjustment
                .StartPosition = FormStartPosition.CenterScreen
                .ShowDialog()
            End With
        End If
    End Sub
    Private Sub ADJUSTRECEIVABLESToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ADJUSTRECEIVABLESToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "ADJUST RECEIVABLES"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_AR_Adjustment)
        End If
    End Sub

    Private Sub COLLECTIONREPORTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONREPORTToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "COLLECTION"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            With Collection_Report_Form
                .StartPosition = FormStartPosition.CenterScreen
                If Me.ActiveMdiChild IsNot Nothing Then
                    Load_MDI(DashBoard)
                End If
                .ShowDialog()
            End With
        End If

    End Sub

    Private Sub RETURNEDCHECKSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RETURNEDCHECKSToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RETURNED CHECKS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(CreateReturnedChecks)
        End If

    End Sub

    Private Sub RECEIVABLEREPORTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLEREPORTToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RECEIVABLES"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Recivable_PerAgent_Report_Form)
        End If
    End Sub

    Private Sub RECEIVABLEPDCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLEPDCToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RECEIVABLES"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Receivable_PerAgent_PDC_Report_Form)
        End If
    End Sub

    Private Sub COLLECTIONADJUSTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONADJUSTToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "COLLECTION ADJUSTMENT"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(SelectCollectionAdjustment)
        End If
    End Sub

    Private Sub STATEMENTOFACCOUNTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles STATEMENTOFACCOUNTToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "STATEMENT OF ACCOUNT"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(SOA_Report)
        End If
    End Sub

    Private Sub LoadingSummaryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadingSummaryToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "LOADING SUMMARY"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(DashBoard)
            With LoadingSummary
                .StartPosition = FormStartPosition.CenterScreen
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub WarehouseReceivingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WarehouseReceivingToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "WAREHOUSE RECEIVING"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            With WareHouseReceiving
                .StartPosition = FormStartPosition.CenterScreen
                .ShowDialog()
            End With
        End If
    End Sub


    Private Sub BADDEBTSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BADDEBTSToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "BAD DEBTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(BadDebts_Report_Form)
        End If
    End Sub

    Private Sub COLLECTIONAGINGToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles COLLECTIONAGINGToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "COLLECTION"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Collection_Aging_Report_Form)
        End If
    End Sub

    Private Sub RECEIVABLESPERTOWNToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLESPERTOWNToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RECEIVABLES"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Receivable_Town_Report_Form)
        End If

    End Sub
    Private Sub SalesSummaryPerInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesSummaryPerInvoiceToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_SummaryPerInvoice)
        End If
    End Sub

    Private Sub SalesReportPerProductCategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerProductCategoryToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_perProductCategory)
        End If
    End Sub

    Private Sub SalesSummaryPerDayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesSummaryPerDayToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_SalesPerDay)
        End If
    End Sub

    Private Sub SalesReportPerCustomerSKUToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerCustomerSKUToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_perCustomerSKU)
        End If
    End Sub

    Private Sub SalesReportPerRouteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerRouteToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_perRoute)
        End If
    End Sub
    Private Sub InvoicingPrintingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InvoicingPrintingToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES ENTRY"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            With SelectInvoice
                .StartPosition = FormStartPosition.CenterScreen
                .ShowDialog()
            End With
        End If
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
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_perSalesman)
        End If

    End Sub

    Private Sub SalesReportPerYearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalesReportPerYearToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_perYear)
        End If

    End Sub

    Private Sub TopAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TopAccountsToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_TopAccount)
        End If
    End Sub

    Private Sub PurchasePerInvoiceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PurchasePerInvoiceToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Purchase_Per_Invoice_Report)
        End If
    End Sub

    Private Sub TotalPerInvoiceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles TotalPerInvoiceToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE REPORTS"

        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            With Total_Per_Invoice_Report
                .ReportViewer1.Clear()
                ._fromTotalPerItemReport = False
                ._fromTotalPerInvoiceReport = True
                Load_MDI(Total_Per_Invoice_Report)
            End With
        End If

    End Sub

    Private Sub PurchaseReportPerItemToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PurchaseReportPerItemToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            With Total_Per_Invoice_Report
                .ReportViewer1.Clear()
                ._fromTotalPerItemReport = True
                ._fromTotalPerInvoiceReport = False
                Load_MDI(Total_Per_Invoice_Report)
            End With
        End If
    End Sub

    Private Sub MonthlyPurchasedSummaryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MonthlyPurchasedSummaryToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "PURCHASE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Purchase_Report_per_Year)
        End If

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        If Me.ActiveMdiChild IsNot Nothing Then
            Load_MDI(DashBoard)
        End If
    End Sub

    Private Sub PriceListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PriceListToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERFILE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_PriceList)
        End If
    End Sub

    Private Sub CustomerListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerListToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "MASTERFILE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_CustomerPerSalesMan)
        End If
    End Sub

    Private Sub SalesmanToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SalesmanToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "MASTERFILE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_salesmanList)
        End If
    End Sub

    Private Sub CategoryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CategoryToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "MASTERFILE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_Category)
        End If
    End Sub

    Private Sub RouteToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles RouteToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "MASTERFILE REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_routeList)
        End If
    End Sub

    Private Sub RECEIVABLEAGINGToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RECEIVABLEAGINGToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RECEIVABLES"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Receivable_Aging_Report_Form)
        End If
    End Sub

    Private Sub UserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "USERS LIST"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Search_User)
        End If

    End Sub

    Private Sub BackUpDatabaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackUpDatabaseToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "BACKUP DATABASE"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            For Each frm As Form In Me.MdiChildren
                If frm.Name = Back_Up_DB.Name Then
                    frm.Activate()
                    Return
                End If
            Next

            If Me.ActiveMdiChild IsNot Nothing Then
                Me.ActiveMdiChild.Close()
            End If

            Back_Up_DB.MdiParent = Me
            Back_Up_DB.Show()

            'Center inside the MDI client
            Dim mdiClient As MdiClient = Nothing

            For Each c As Control In Me.Controls
                If TypeOf c Is MdiClient Then
                    mdiClient = CType(c, MdiClient)
                    Exit For
                End If
            Next

            If mdiClient IsNot Nothing Then
                Back_Up_DB.Location = New Point(
            (mdiClient.ClientSize.Width - Back_Up_DB.Width) \ 2,
            (mdiClient.ClientSize.Height - Back_Up_DB.Height) \ 2)
            End If
        End If
    End Sub

    Private Sub RestoreDatabaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RestoreDatabaseToolStripMenuItem.Click
        Dim User As New User_Class
        ModuleName = "RESTORE DATABASE"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            For Each frm As Form In Me.MdiChildren
                If frm.Name = Restore_DB.Name Then
                    frm.Activate()
                    Return
                End If
            Next

            If Me.ActiveMdiChild IsNot Nothing Then
                Me.ActiveMdiChild.Close()
            End If

            Restore_DB.MdiParent = Me
            Restore_DB.Show()

            'Center inside the MDI client
            Dim mdiClient As MdiClient = Nothing

            For Each c As Control In Me.Controls
                If TypeOf c Is MdiClient Then
                    mdiClient = CType(c, MdiClient)
                    Exit For
                End If
            Next

            If mdiClient IsNot Nothing Then
                Restore_DB.Location = New Point(
            (mdiClient.ClientSize.Width - Restore_DB.Width) \ 2,
            (mdiClient.ClientSize.Height - Restore_DB.Height) \ 2)
            End If
        End If
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Dim result As DialogResult = MessageBox.Show(
    "Are you sure you want to log out?",
    "Log Out",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            ''Close all MDI child forms
            'For Each child As Form In Me.MdiChildren
            '    child.Close()
            'Next
            ''Close the MDI Parent
            'Me.Hide()
            ''Show Login Form
            'LogIn.txtPassword.Text = ""
            'LogIn.Show()
            Application.Exit()
        End If
    End Sub

    Private Sub ChangePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangePasswordToolStripMenuItem.Click
        With ChangePassword
            .StartPosition = FormStartPosition.CenterScreen
            .ShowDialog()
        End With
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        Dim User As New User_Class
        ModuleName = "SALES REPORTS"
        If Not User.CheckUserAccess(gUsersId, ModuleName) Then
            MsgBox("You're not authorized to do this task.", vbExclamation, ModuleName)
            Exit Sub
        Else
            Load_MDI(Report_SalesHistory)
        End If
    End Sub
End Class