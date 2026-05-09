Imports System.Windows.Forms
Imports System.Drawing

Public Class Renderer
    Inherits ToolStripProfessionalRenderer

    Private normalFont As New Font("Segoe UI", 11, FontStyle.Regular)
    Private boldFont As New Font("Segoe UI", 11, FontStyle.Bold)

    Protected Overrides Sub OnRenderMenuItemBackground(e As ToolStripItemRenderEventArgs)
        Dim rect As New Rectangle(Point.Empty, e.Item.Size)

        ' Apply ONLY to menu items (safe)
        If TypeOf e.Item Is ToolStripMenuItem Then

            If e.Item.Selected Then
                e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(30, 90, 120)), rect)
                e.Item.ForeColor = Color.White
                e.Item.Font = boldFont
            Else
                e.Graphics.FillRectangle(Brushes.White, rect)
                e.Item.ForeColor = Color.Black
                e.Item.Font = normalFont
            End If

        End If
    End Sub
End Class