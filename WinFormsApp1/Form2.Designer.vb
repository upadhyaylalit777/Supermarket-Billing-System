<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form2))
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        Button3 = New Button()
        Label6 = New Label()
        Label5 = New Label()
        Button2 = New Button()
        Btnadd = New Button()
        proddgv = New DataGridView()
        Catcb = New ComboBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtprodprice = New TextBox()
        txtprodname = New TextBox()
        txtprodid = New TextBox()
        Button1 = New Button()
        Labe6 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(proddgv, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-13, 5)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(801, 441)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Btnadd)
        Panel1.Controls.Add(proddgv)
        Panel1.Controls.Add(Catcb)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txtprodprice)
        Panel1.Controls.Add(txtprodname)
        Panel1.Controls.Add(txtprodid)
        Panel1.Location = New Point(273, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(530, 451)
        Panel1.TabIndex = 2
        ' 
        ' Button3
        ' 
        Button3.BackColor = SystemColors.ActiveCaption
        Button3.ForeColor = SystemColors.ControlText
        Button3.Location = New Point(420, 407)
        Button3.Name = "Button3"
        Button3.Size = New Size(95, 34)
        Button3.TabIndex = 11
        Button3.Text = "BILLING PAGE"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(226, 39)
        Label6.Name = "Label6"
        Label6.Size = New Size(65, 15)
        Label6.TabIndex = 10
        Label6.Text = "CATEGORY"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point)
        Label5.Location = New Point(131, 7)
        Label5.Name = "Label5"
        Label5.Size = New Size(242, 20)
        Label5.TabIndex = 4
        Label5.Text = "DATABASE MANAGEMENT PAGE"
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ActiveCaption
        Button2.Location = New Point(131, 220)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 4
        Button2.Text = "REMOVE"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Btnadd
        ' 
        Btnadd.BackColor = SystemColors.ActiveCaption
        Btnadd.Location = New Point(24, 220)
        Btnadd.Name = "Btnadd"
        Btnadd.Size = New Size(75, 23)
        Btnadd.TabIndex = 9
        Btnadd.Text = "ADD"
        Btnadd.UseVisualStyleBackColor = False
        ' 
        ' proddgv
        ' 
        proddgv.BackgroundColor = SystemColors.ActiveCaption
        proddgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        proddgv.Location = New Point(6, 249)
        proddgv.Name = "proddgv"
        proddgv.RowTemplate.Height = 25
        proddgv.Size = New Size(452, 150)
        proddgv.TabIndex = 7
        ' 
        ' Catcb
        ' 
        Catcb.FormattingEnabled = True
        Catcb.Items.AddRange(New Object() {"BEVERAGES", "FRUITS", "HOUSEHOLD RATION", "FURNITURE", "SNACKS", "GROOMING"})
        Catcb.Location = New Point(297, 36)
        Catcb.Name = "Catcb"
        Catcb.Size = New Size(121, 23)
        Catcb.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(13, 149)
        Label4.Name = "Label4"
        Label4.Size = New Size(38, 15)
        Label4.TabIndex = 5
        Label4.Text = "PRICE"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(13, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 15)
        Label3.TabIndex = 4
        Label3.Text = "PRODUCT NAME"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(13, 39)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 15)
        Label2.TabIndex = 3
        Label2.Text = "PRODUCT ID"
        ' 
        ' txtprodprice
        ' 
        txtprodprice.Location = New Point(116, 146)
        txtprodprice.Name = "txtprodprice"
        txtprodprice.Size = New Size(100, 23)
        txtprodprice.TabIndex = 2
        ' 
        ' txtprodname
        ' 
        txtprodname.Location = New Point(116, 90)
        txtprodname.Name = "txtprodname"
        txtprodname.Size = New Size(100, 23)
        txtprodname.TabIndex = 1
        ' 
        ' txtprodid
        ' 
        txtprodid.Location = New Point(116, 39)
        txtprodid.Name = "txtprodid"
        txtprodid.Size = New Size(100, 23)
        txtprodid.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaption
        Button1.Location = New Point(12, 415)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 1
        Button1.Text = "Log Out"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Labe6
        ' 
        Labe6.AutoSize = True
        Labe6.Location = New Point(12, 9)
        Labe6.Name = "Labe6"
        Labe6.Size = New Size(41, 15)
        Labe6.TabIndex = 3
        Labe6.Text = "Label1"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(800, 450)
        Controls.Add(Labe6)
        Controls.Add(Button1)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form2"
        Text = "HOME"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(proddgv, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtprodid As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtprodprice As TextBox
    Friend WithEvents txtprodname As TextBox
    Friend WithEvents Catcb As ComboBox
    Friend WithEvents proddgv As DataGridView
    Friend WithEvents Btnadd As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Labe6 As Label
End Class
