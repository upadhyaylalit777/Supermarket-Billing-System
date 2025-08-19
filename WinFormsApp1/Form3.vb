
Imports System.Data.SqlClient


Public Class form3
    Dim con As New SqlConnection("data source=ANKITA\SQLEXPRESS ; initial catalog=supersys ;integrated security= TRUE")

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Hide()

    End Sub

    Private Sub registerbtn_Click(sender As Object, e As EventArgs) Handles registerbtn.Click
        con.open()
        Dim q As String
        q = "insert into logcred values ('" & Txtid.Text & "','" & Txtname.Text & "','" & Txtusername.Text & "','" & Txtpassword.Text & "')"
        Dim cmd As New SqlCommand
        cmd = New SqlCommand(q, con)
        cmd.ExecuteNonQuery()
        MsgBox("user added")
        con.close()
    End Sub


End Class