Imports System.Data.OleDb

Public Class ATaylor

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        con.Open()
        Dim cmd As New OleDbCommand
        cmd.CommandText = "Insert into TaylorSwiftMusic(tMusic,tAlbum) values(@v1,@v2)"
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
        Dim cmd As New OleDbCommand("Delete from TaylorSwiftMusic where tMusic=v1", con)
        cmd.Parameters.AddWithValue("v1", TB1.Text)
        con.Open()
        Dim i As Integer
        i = cmd.ExecuteNonQuery()
        MsgBox(i.ToString() + "Deleted")
        con.Close()
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        Dim cmd As New OleDbCommand("Update TaylorSwiftMusic set tMusic=v1 ,tAlbum=v2 where tMusic=v1", con)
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
        Dim da As New OleDbDataAdapter("Select * from TaylorSwiftMusic", con)
        con.Open()
        Dim ds As New DataSet
        da.Fill(ds)
        DataGridView1.DataSource = ds.Tables(0)

        con.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox2.SelectedItem.ToString() = "Gorgeous" Then
            My.Computer.Audio.Play("C:\IshitaProject\Gorgeous(PagalWorld).wav")

        End If
        If ComboBox2.SelectedItem.ToString() = "Enchanted" Then
            My.Computer.Audio.Play("C:\IshitaProject\pagalworld.com.mx-Enchanted.wav")
        End If
        If ComboBox2.SelectedItem.ToString() = "Cardigan" Then
            My.Computer.Audio.Play("C:\IshitaProject\Taylor Swift - cardigan [TubeRipper.com].wav")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox2.SelectedItem.ToString() = "Gorgeous" Then
            My.Computer.Audio.Stop()

        End If
        If ComboBox2.SelectedItem.ToString() = "Enchanted" Then
            My.Computer.Audio.Stop()
        End If
        If ComboBox2.SelectedItem.ToString() = "Cardigan" Then
            My.Computer.Audio.Stop()
        End If
    End Sub
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Dim cmd As New OleDbCommand
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\IshitaProject\IshitaMusic.accdb")
        con.Open()
        If ComboBox2.SelectedItem.ToString() = "Enchanted" Then

            cmd.CommandText = "Select * from TaylorSwiftMusic where tMusic='Enchanted'"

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
        If ComboBox2.SelectedItem.ToString() = "Gorgeous" Then
            cmd.CommandText = "select * from TaylorSwiftMusic where tMusic='Gorgeous'"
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
        If ComboBox2.SelectedItem.ToString() = "Cardigan" Then
            cmd.CommandText = "select * from TaylorSwiftMusic where tMusic ='Cardigan'"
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

End Class