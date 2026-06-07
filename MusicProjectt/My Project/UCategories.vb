Public Class UCategories
    Private Sub BtsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BtsToolStripMenuItem.Click
        UBts.Show()

    End Sub

    Private Sub TaylorSwiftToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TaylorSwiftToolStripMenuItem.Click
        UTaylorvb.Show()
    End Sub

    Private Sub BlackPinkToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BlackPinkToolStripMenuItem.Click
        UBlack.Show()
        Me.Hide()
    End Sub

    Private Sub SelenaGomezToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelenaGomezToolStripMenuItem.Click
        USelena.Show()
        Me.Hide()
    End Sub

    Private Sub FeedbackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FeedbackToolStripMenuItem.Click
        Feedback.Show()
        Me.Hide()
    End Sub

    Private Sub UCategories_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        About.Show()
        Me.Hide()
    End Sub
End Class