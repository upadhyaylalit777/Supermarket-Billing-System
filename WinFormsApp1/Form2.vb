
Imports System.Data.SqlClient
Public Class Form2

    Dim con As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\ankita.R. upadhyay\Documents\spprosys.mdf;Integrated Security=True;Connect Timeout=30")

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Labe6.Text = "WELCOME "

        populate()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        form1.Show()
        Me.Hide()

    End Sub
    Public Sub populate()
        con.Open()
        Dim sql = "Select * from prodtable"
        Dim adapter As New SqlDataAdapter
        adapter = New SqlDataAdapter(sql, con)
        Dim builder As SqlCommandBuilder
        builder = New SqlCommandBuilder(adapter)
        Dim ds As New DataSet
        ds = New DataSet
        adapter.Fill(ds)
        proddgv.DataSource = ds.Tables(0)
        con.Close()

    End Sub
    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        con.Open()
        Dim q As String
        q = "insert into prodtable values('" & txtprodid.Text & "','" & txtprodname.Text & "','" & txtprodprice.Text & "','" & Catcb.SelectedItem.ToString() & "')"
        Dim cmd As New SqlCommand
        cmd = New SqlCommand(q, con)
        cmd.ExecuteNonQuery()
        MsgBox("product added succesfully")

        con.Close()
        populate()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If txtprodid.Text = "" Then
            MsgBox("Select The Product to Be Deleted ")
        Else
            con.Open()
            Dim query As String
            query = "delete from prodtable where prodid ='" & txtprodid.Text & "' "
            Dim cmd As New SqlCommand
            cmd = New SqlCommand(query, con)
            cmd.ExecuteNonQuery()
            MsgBox("Product Removed Successfully ")
            con.Close()
            populate()


        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form4.Show()
        Me.Hide()
    End Sub


End Class
