Imports System.Data.OleDb
Public Class ULogin
    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Me.Hide()
        Regsiter.Show()
    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Select * from ULogin where UserName=v1 And Password=v2", con)
        cmd.Parameters.AddWithValue("v1", TB1.Text)
        cmd.Parameters.AddWithValue("v1", TB2.Text)
        con.Open()

        Dim dr As OleDbDataReader
        dr = cmd.ExecuteReader()
        If dr.Read Then
            UWelcome.Show()
            Me.Hide()
        Else
            MsgBox("username or password is invalid")
        End If
        dr.Close()

    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Me.Hide()
        Intro.Show()
    End Sub
End Class