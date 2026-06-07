Imports System.Data.OleDb

Public Class ABlack

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        con.Open()
        Dim cmd As New OleDbCommand
        cmd.CommandText = "Insert into BlackPinkMusic(pMusic,pAlbum) values(@v1,@v2)"
        cmd.Parameters.AddWithValue("@v1", TB1.Text)
        cmd.Parameters.AddWithValue("@v2", TB2.Text)
        ' cmd.Parameters.AddWithValue("@v3", TB3.Text)
        cmd.Connection = con
        If cmd.ExecuteNonQuery() > 0 Then
            MsgBox("inserted successfully!!")
        End If

        con.Close()
    End Sub

    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Delete from BlackPinkMusic where pMusic=v1", con)
        cmd.Parameters.AddWithValue("v1", TB1.Text)
        con.Open()
        Dim i As Integer
        i = cmd.ExecuteNonQuery()
        MsgBox(i.ToString() + "Deleted")
        con.Close()
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Update BlackPinkMusic set pMusic=v1 ,pAlbum=v2 where pMusic=v1", con)
        cmd.Parameters.AddWithValue("v1", TB1.Text)
        cmd.Parameters.AddWithValue("v2", TB2.Text)
        con.Open()
        Dim i As Integer
        i = cmd.ExecuteNonQuery()
        MsgBox(i.ToString() + "Records Updated")
        con.Close()
    End Sub



    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        Me.Hide()
        ACategories.Show()
    End Sub

    Private Sub B5_Click(sender As Object, e As EventArgs) Handles B5.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim da As New OleDbDataAdapter("Select * from BlackPinkMusic", con)
        con.Open()
        Dim ds As New DataSet
        da.Fill(ds)
        DataGridView1.DataSource = ds.Tables(0)

        con.Close()
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim cmd As New OleDbCommand

        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        con.Open()
        If ComboBox1.SelectedItem.ToString() = "Pink Venom" Then

            cmd.CommandText = "Select * from BlackPinkMusic where pMusic='Pink Venom'"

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
        If ComboBox1.SelectedItem.ToString() = "Stay" Then

            cmd.CommandText = "select * from BlackPinkMusic where pMusic='Stay'"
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
        If ComboBox1.SelectedItem.ToString() = "How You Like That" Then
            cmd.CommandText = "select * from BlackPinkMusic where pMusic ='How You Like That'"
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem.ToString() = "Pink Venom" Then
            My.Computer.Audio.Play("C:\IshitaProject\Pink Venom-(PagalSongs.Com.IN).wav")
        End If
        If ComboBox1.SelectedItem.ToString() = "Stay" Then
            My.Computer.Audio.Play("C:\IshitaProject\BLACKPINK STAY.wav")
        End If
        If ComboBox1.SelectedItem.ToString() = "How You Like That" Then
            My.Computer.Audio.Play("C:\IshitaProject\how-you-like-that-56106.wav")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.SelectedItem.ToString() = "Pink Venom" Then
            My.Computer.Audio.Stop()

        End If
        If ComboBox1.SelectedItem.ToString() = "Stay" Then
            My.Computer.Audio.Stop()
        End If
        If ComboBox1.SelectedItem.ToString() = "How You Like That" Then
            My.Computer.Audio.Stop()
        End If
    End Sub
End Class