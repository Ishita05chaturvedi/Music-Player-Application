
Imports System.Data.OleDb
Public Class UBts
    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Select * from BtsMusic where bMusic=v1", con)
        cmd.Parameters.AddWithValue("v1", TB1.Text)
        con.Open()
        Dim dr As OleDbDataReader = cmd.ExecuteReader()
        Dim f As Integer = 0
        While (dr.Read())
            TB2.Text = dr.GetString(1)
            ' TB3.Text = dr.GetString(2)

            f = 1
        End While
        If f = 0 Then
            MsgBox("NO MUSIC FOUND ")
        Else
            MsgBox("Music is found...Play and Listen")

        End If

        con.Close()
    End Sub
    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim da As New OleDbDataAdapter("Select * from BtsMusic", con)
        con.Open()
        Dim ds As New DataSet
        da.Fill(ds)
        DataGridView1.DataSource = ds.Tables(0)

        con.Close()
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Me.Hide()
        UCategories.Show()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim cmd As New OleDbCommand
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        con.Open()
        If ComboBox1.SelectedItem.ToString() = "Butter" Then

            cmd.CommandText = "Select * from BtsMusic where bMusic='Butter'"

            cmd.Connection = con

            Dim dr As OleDb.OleDbDataReader

            dr = cmd.ExecuteReader
            TB1.Clear()
            While dr.Read
                TB1.Text = CStr(dr.GetValue(0))
                TB2.Text = dr.GetValue(1)
                ' TB3.Text = dr.GetValue(2)
                PictureBox1.Image = New Bitmap(dr.GetString(3))
            End While
            dr.Close()


        End If
        If ComboBox1.SelectedItem.ToString() = "Dynamite" Then
            cmd.CommandText = "select * from BtsMusic where bMusic='Dynamite'"
            cmd.Connection = con
            Dim dr As OleDb.OleDbDataReader
            dr = cmd.ExecuteReader
            TB1.Clear()
            While dr.Read
                TB1.Text = CStr(dr.GetValue(0))
                TB2.Text = dr.GetValue(1)
                ' TB3.Text = dr.GetValue(2)
                PictureBox1.Image = New Bitmap(dr.GetString(3))
            End While
            dr.Close()
        End If
        If ComboBox1.SelectedItem.ToString() = "Wild Flower" Then
            cmd.CommandText = "select * from BtsMusic where bMusic ='Wild Flower'"
            cmd.Connection = con
            Dim dr As OleDb.OleDbDataReader
            dr = cmd.ExecuteReader
            TB1.Clear()
            While dr.Read
                TB1.Text = CStr(dr.GetValue(0))
                TB2.Text = dr.GetValue(1)
                'TB3.Text = dr.GetValue(2)
                PictureBox1.Image = New Bitmap(dr.GetString(3))
            End While
            dr.Close()

        End If
        con.Close()

    End Sub

    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        If ComboBox1.SelectedItem.ToString() = "Butter" Then
            My.Computer.Audio.Play("C:\IshitaProject\Butter-Bts(MrSong.In).wav")
        End If
        If ComboBox1.SelectedItem.ToString() = "Dynamite" Then
            My.Computer.Audio.Play("C:\IshitaProject\Dynamite-BTS(Pagal-World.Com.In).wav")
        End If
        If ComboBox1.SelectedItem.ToString() = "Wild Flower" Then
            My.Computer.Audio.Play("C:\IshitaProject\RM - Wild Flower(pagalsongi.com).wav")
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem.ToString() = "Butter" Then
            My.Computer.Audio.Stop()
        End If
        If ComboBox1.SelectedItem.ToString() = "Dynamite" Then
            My.Computer.Audio.Stop()
        End If
        If ComboBox1.SelectedItem.ToString() = "Wild Flower" Then
            My.Computer.Audio.Stop()
        End If
    End Sub
End Class