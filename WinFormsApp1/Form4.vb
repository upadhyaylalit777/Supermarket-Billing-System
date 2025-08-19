Imports System.Data.SqlClient
Imports System.Text
Imports System.Drawing.Printing
Public Class Form4
    Dim con As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\ankita.R. upadhyay\Documents\spprosys.mdf;Integrated Security=True;Connect Timeout=30")
    Private Sub fillcombo()
        con.Open()
        Dim sql = "select * from prodtable"
        Dim cmd As New SqlCommand(sql, con)
        Dim adapter As New SqlDataAdapter
        adapter = New SqlDataAdapter(cmd)
        Dim tb1 As New DataTable()
        adapter.Fill(tb1)
        prodnamecb.DataSource = tb1
        prodnamecb.DisplayMember = "prodname"
        prodnamecb.ValueMember = "prodname"
        con.Close()




    End Sub
    Dim price As Integer = 0

    Private Sub fetchprice()
        con.Open()
        Dim sql = "select * from prodtable where prodname= '" & prodnamecb.SelectedValue.ToString & "' "
        Dim cmd As New SqlCommand(sql, con)
        Dim rdr As SqlDataReader
        Dim tb1 As New DataTable()
        rdr = cmd.ExecuteReader()
        While rdr.Read
            price = rdr(2)
            txtprodprice.Text = price
        End While
        con.Close()




    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillcombo()

    End Sub


    Dim i = 0, grdtotal = 0
    Private Sub Btnbilladd_Click(sender As Object, e As EventArgs) Handles Btnbilladd.Click
        If txtprodprice.Text = "" Or prodqty.Text = "" Then
            MsgBox("enter the quantity")
        ElseIf price = 0 Then
            MsgBox("select the product")
        Else
            Dim rnum As Integer = billdgv.Rows.Add()
            i = i + 1
            billdgv.Rows.Item(rnum).Cells("column1").Value = i
            billdgv.Rows.Item(rnum).Cells("column2").Value = prodnamecb.SelectedValue.ToString()
            billdgv.Rows.Item(rnum).Cells("column3").Value = price
            billdgv.Rows.Item(rnum).Cells("column4").Value = prodqty.Text
            billdgv.Rows.Item(rnum).Cells("column5").Value = price * Integer.Parse(prodqty.Text)
            grdtotal = grdtotal + (price * Integer.Parse(prodqty.Text))
            grdlbl.Text = "GRAND TOTAL=" + "Rs" + grdtotal.ToString()

        End If
    End Sub
    Private Sub prodnamecb_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles prodnamecb.SelectionChangeCommitted
        fetchprice()

    End Sub



    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        e.Graphics.DrawString("VB MART", New Font("century gothic", 16), Brushes.Black, 335, 20)
        e.Graphics.DrawString("****BILL****", New Font("century gothic", 16), Brushes.Black, 330, 55)
        Dim Line As String = "
--------------------------------------------------------------------------------------------------------------"
        e.Graphics.DrawString(Line, New Font("century gothic", 16), Brushes.Black, 20, 50)
        Dim bm As New Bitmap(Me.billdgv.Width, Me.billdgv.Height)
        billdgv.DrawToBitmap(bm, New Rectangle(0, 0, Me.billdgv.Width, Me.billdgv.Height))
        e.Graphics.DrawImage(bm, 160, 110)

        e.Graphics.DrawString("GRAND TOTAL = '" & grdtotal & "'", New Font("century gothic", 19), Brushes.Black, 150, 275)

        e.Graphics.DrawString("DATE: " + Dtp1.Value, New Font("century gothic", 16), Brushes.Black, 20, 10)
        Dim CASH As String = form1.Txtusernamelg.Text
        Dim Line1 As String = "
--------------------------------------------------------------------------------------------------------------"
        e.Graphics.DrawString(Line1, New Font("century gothic", 16), Brushes.Black, 20, 300)
        e.Graphics.DrawString("THANKS FOR SHOPPING !", New Font("century gothic", 16), Brushes.Black, 270, 360)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PrintPreviewDialog1.Show()

    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        form1.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form2.Show()
        Me.Hide()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim index As Integer
        index = billdgv.CurrentCell.RowIndex
        billdgv.Rows.RemoveAt(index)
        MessageBox.Show("data removed")

    End Sub
End Class



















