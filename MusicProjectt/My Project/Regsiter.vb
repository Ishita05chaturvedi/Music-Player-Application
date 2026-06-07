Imports System.Data.OleDb
Public Class Regsiter
    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Me.Hide()
        ULogin.Show()
    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Insert into ULogin values(UserName,Password,Email,PhoneNo)", con)
        cmd.Parameters.AddWithValue("UserName", TB1.Text)
        cmd.Parameters.AddWithValue("Password", TB2.Text)
        cmd.Parameters.AddWithValue("Email", TB3.Text)
        cmd.Parameters.AddWithValue("PhoneNo", TB4.Text)
        con.Open()
        Dim v = cmd.ExecuteNonQuery()
        MsgBox("Successfull")
        con.Close()
    End Sub

End Class