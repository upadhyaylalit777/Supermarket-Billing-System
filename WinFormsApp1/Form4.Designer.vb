<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form4))
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        Label5 = New Label()
        Dtp1 = New DateTimePicker()
        Button1 = New Button()
        grdlbl = New Label()
        Label1 = New Label()
        Btnbilladd = New Button()
        Button2 = New Button()
        billdgv = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        prodnamecb = New ComboBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        prodqty = New TextBox()
        txtprodprice = New TextBox()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        Button3 = New Button()
        Button4 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(billdgv, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Fuchsia
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(694, 450)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Dtp1)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(grdlbl)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Btnbilladd)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(billdgv)
        Panel1.Controls.Add(prodnamecb)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(prodqty)
        Panel1.Controls.Add(txtprodprice)
        Panel1.Location = New Point(274, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(525, 450)
        Panel1.TabIndex = 1
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(313, 58)
        Label5.Name = "Label5"
        Label5.Size = New Size(34, 15)
        Label5.TabIndex = 23
        Label5.Text = "DATE"
        ' 
        ' Dtp1
        ' 
        Dtp1.Location = New Point(373, 52)
        Dtp1.Name = "Dtp1"
        Dtp1.Size = New Size(141, 23)
        Dtp1.TabIndex = 4
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaption
        Button1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Button1.Location = New Point(408, 395)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 29)
        Button1.TabIndex = 22
        Button1.Text = "PRINT"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' grdlbl
        ' 
        grdlbl.AutoSize = True
        grdlbl.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point)
        grdlbl.Location = New Point(38, 399)
        grdlbl.Name = "grdlbl"
        grdlbl.Size = New Size(113, 20)
        grdlbl.TabIndex = 21
        grdlbl.Text = "GRAND TOTAL"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point)
        Label1.Location = New Point(161, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(110, 20)
        Label1.TabIndex = 20
        Label1.Text = "BILLING PAGE"
        ' 
        ' Btnbilladd
        ' 
        Btnbilladd.BackColor = SystemColors.ActiveCaption
        Btnbilladd.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Btnbilladd.Location = New Point(54, 180)
        Btnbilladd.Name = "Btnbilladd"
        Btnbilladd.Size = New Size(100, 32)
        Btnbilladd.TabIndex = 19
        Btnbilladd.Text = "ADD TO BILL"
        Btnbilladd.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ActiveCaption
        Button2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Button2.Location = New Point(178, 180)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 32)
        Button2.TabIndex = 14
        Button2.Text = "REMOVE"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' billdgv
        ' 
        billdgv.BackgroundColor = SystemColors.ActiveCaption
        billdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        billdgv.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        billdgv.GridColor = Color.Black
        billdgv.Location = New Point(38, 218)
        billdgv.Name = "billdgv"
        billdgv.RowTemplate.Height = 25
        billdgv.Size = New Size(435, 150)
        billdgv.TabIndex = 18
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "PRODID"
        Column1.Name = "Column1"
        Column1.Width = 75
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "PRODNAME"
        Column2.Name = "Column2"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "PRICE"
        Column3.Name = "Column3"
        Column3.Width = 65
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "QTY"
        Column4.Name = "Column4"
        Column4.Width = 75
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "TOTAL"
        Column5.Name = "Column5"
        Column5.Width = 75
        ' 
        ' prodnamecb
        ' 
        prodnamecb.FormattingEnabled = True
        prodnamecb.Items.AddRange(New Object() {"BEVERAGES", "FRUITS", "HOUSEHOLD RATION", "FURNITURE"})
        prodnamecb.Location = New Point(102, 57)
        prodnamecb.Name = "prodnamecb"
        prodnamecb.Size = New Size(121, 23)
        prodnamecb.TabIndex = 17
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(313, 102)
        Label4.Name = "Label4"
        Label4.Size = New Size(38, 15)
        Label4.TabIndex = 16
        Label4.Text = "PRICE"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(17, 60)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 15)
        Label3.TabIndex = 15
        Label3.Text = "PRODUCT"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(14, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 13
        Label2.Text = "QUANTITY"
        ' 
        ' prodqty
        ' 
        prodqty.Location = New Point(102, 94)
        prodqty.Name = "prodqty"
        prodqty.Size = New Size(121, 23)
        prodqty.TabIndex = 12
        ' 
        ' txtprodprice
        ' 
        txtprodprice.Location = New Point(373, 94)
        txtprodprice.Name = "txtprodprice"
        txtprodprice.Size = New Size(100, 23)
        txtprodprice.TabIndex = 11
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' Button3
        ' 
        Button3.BackColor = SystemColors.ActiveCaption
        Button3.Location = New Point(12, 415)
        Button3.Name = "Button3"
        Button3.Size = New Size(75, 23)
        Button3.TabIndex = 2
        Button3.Text = "Log Out"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = SystemColors.ActiveCaption
        Button4.Location = New Point(0, 0)
        Button4.Name = "Button4"
        Button4.Size = New Size(99, 41)
        Button4.TabIndex = 3
        Button4.Text = "MANAGEMENT PAGE"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form4"
        Text = "BILLING FORM"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(billdgv, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents billdgv As DataGridView
    Friend WithEvents prodnamecb As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents prodqty As TextBox
    Friend WithEvents txtprodprice As TextBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Btnbilladd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents grdlbl As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Dtp1 As DateTimePicker
    Friend WithEvents Label5 As Label
End Class
