Imports System.Data
Imports System.Data.SqlClient

Public Class form1
    Dim connection As New SqlConnection("data source= ANKITA\SQLEXPRESS ;initial catalog= supersys ;integrated security= TRUE")
    Private Sub Buttonlg_Click(sender As Object, e As EventArgs) Handles Buttonlg.Click


        Dim cmd As New SqlCommand("select username,Lpassword from logcred where username='" & Txtusernamelg.Text & "' and Lpassword='" & Txtpasswordlg.Text & "' ", connection)

        Dim usernameparam As New SqlParameter("@username", Me.Txtusernamelg.Text)
        Dim passwordparam As New SqlParameter("@Lpassword", Me.Txtpasswordlg.Text)

        cmd.Parameters.Add(usernameparam)
        cmd.Parameters.Add(passwordparam)


        cmd.Connection.Open()
        Dim reader As SqlDataReader = cmd.ExecuteReader()
        If (Txtusernamelg.Text.Length = 0) Then
            MsgBox("username cannot be left blank", MsgBoxStyle.Exclamation)
        ElseIf (Txtpasswordlg.Text.Length = 0) Then
            MsgBox("password cannot be left blank", MsgBoxStyle.Exclamation)
        ElseIf reader.HasRows Then
            MsgBox("LOGIN SUCCESSFUL")
            Txtpasswordlg.Clear()
            Txtusernamelg.Clear()

            Form2.Show()
            Me.Hide()



        Else
            MessageBox.Show("USERNAME OR PASSWORD NOT FOUND")
            Txtpasswordlg.Clear()
            Txtusernamelg.Clear()

        End If
        cmd.Connection.Close()



    End Sub

    Private Sub Btnru_Click(sender As Object, e As EventArgs) Handles Btnru.Click
        form3.Show()
        Me.Hide()


    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            Txtpasswordlg.UseSystemPasswordChar = False
        Else
            Txtpasswordlg.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Txtpasswordlg.UseSystemPasswordChar = True
    End Sub
End Class
