Imports System.Drawing.Drawing2D
Imports System.Reflection

Public Class LogIn
    Public Sub RoundForm(radius As Integer)
        Dim path As New GraphicsPath()
        Dim rect As Rectangle = Me.ClientRectangle

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        Me.Region = New Region(path)
    End Sub

    Private Sub LogIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoundForm(50)
        RoundPanel(Panel1, 20)

    End Sub
    Public Sub New()
        InitializeComponent()
        Me.DoubleBuffered = True
        EnablePanelDoubleBuffering(Panel1) ' for panel
    End Sub
    'Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
    '    Dim pnl As Panel = CType(sender, Panel)
    '    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

    '    Dim highlightColor As Color = Color.FromArgb(30, 100, 105)
    '    Dim thickness As Integer = 3

    '    Dim rect As Rectangle = pnl.ClientRectangle
    '    rect.Inflate(-thickness, -thickness) ' so border is inside

    '    Using pen As New Pen(highlightColor, thickness)
    '        Dim path As GraphicsPath = GetRoundedRect(rect, 20) ' radius must match panel rounding
    '        e.Graphics.DrawPath(pen, path)
    '    End Using
    'End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Dim pnl As Panel = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim radius As Integer = 20
        Dim thickness As Integer = 3
        Dim highlightColor As Color = Color.FromArgb(30, 100, 105)

        Dim shadowOffset As Integer = 5
        Dim shadowRect As Rectangle = pnl.ClientRectangle
        shadowRect.Offset(shadowOffset, shadowOffset)
        Using shadowBrush As New SolidBrush(Color.FromArgb(50, 0, 0, 0))
            Dim shadowPath As GraphicsPath = GetRoundedRect(shadowRect, radius)
            e.Graphics.FillPath(shadowBrush, shadowPath)
        End Using

        Dim rect As Rectangle = pnl.ClientRectangle
        rect.Inflate(-thickness, -thickness)
        Using pen As New Pen(highlightColor, thickness)
            Dim path As GraphicsPath = GetRoundedRect(rect, radius)
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Function GetRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim diameter As Integer = radius * 2

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90)
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()

        Return path
    End Function

    Private Sub RoundPanel(panel As Panel, radius As Integer)
        Dim path As GraphicsPath = GetRoundedRect(panel.ClientRectangle, radius)
        panel.Region = New Region(path)
    End Sub

    Private Sub EnablePanelDoubleBuffering(pnl As Panel)
        Dim dblBufferProperty As PropertyInfo = pnl.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        dblBufferProperty.SetValue(pnl, True, Nothing)
    End Sub

    Private Sub KryptonButton1_Click(sender As Object, e As EventArgs) Handles KryptonButton1.Click
        Dim UC As New User_Class
        If UC.User_Login(Trim(Me.txtUsername.Text), UC.HashMD5(Trim(Me.txtPassword.Text))) Then

            With Menu_Form
                .Load_MDI(DashBoard)
            End With
            Menu_Form.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub KryptonButton3_Click(sender As Object, e As EventArgs) Handles KryptonButton3.Click
        Me.Close()
    End Sub

    Private Sub LogIn_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.Enter Then
            Dim UC As New User_Class
            If UC.User_Login(Trim(Me.txtUsername.Text), UC.HashMD5(Trim(Me.txtPassword.Text))) Then

                With Menu_Form
                    .Load_MDI(DashBoard)
                End With
                Menu_Form.Show()
                Me.Hide()
            End If
        End If
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.Enter Then
            Dim UC As New User_Class
            If UC.User_Login(Trim(Me.txtUsername.Text), UC.HashMD5(Trim(Me.txtPassword.Text))) Then

                With Menu_Form
                    .Load_MDI(DashBoard)
                End With
                Menu_Form.Show()
                Me.Hide()
            End If
        End If
    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.Enter Then
            'Dim UC As New User_Class
            'If UC.User_Login(Trim(Me.txtUsername.Text), UC.HashMD5(Trim(Me.txtPassword.Text))) Then

            '    With Menu_Form
            '        .Load_MDI(DashBoard)
            '    End With
            '    Menu_Form.Show()
            '    Me.Hide()
            'End If
            txtPassword.Focus()
        End If
    End Sub
End Class