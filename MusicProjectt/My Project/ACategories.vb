Public Class ACategories
    Private Sub BtsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BtsToolStripMenuItem.Click
        ABts.Show()
        Me.Hide()
    End Sub

    Private Sub TaylorSwiftToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TaylorSwiftToolStripMenuItem.Click
        ATaylor.Show()
        Me.Hide()
    End Sub

    Private Sub BlackPinkToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BlackPinkToolStripMenuItem.Click
        ABlack.Show()
        Me.Hide()
    End Sub

    Private Sub SelenaGomezToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelenaGomezToolStripMenuItem.Click
        ASelena.Show()
        Me.Hide()
    End Sub
End Class