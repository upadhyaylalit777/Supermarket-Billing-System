<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form3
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(form3))
        PictureBox1 = New PictureBox()
        Label5 = New Label()
        Label3 = New Label()
        Txtusername = New TextBox()
        Txtid = New TextBox()
        Label2 = New Label()
        Txtpassword = New TextBox()
        Label1 = New Label()
        Label4 = New Label()
        Txtname = New TextBox()
        Button1 = New Button()
        registerbtn = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(800, 445)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(428, 448)
        Label5.Name = "Label5"
        Label5.Size = New Size(126, 15)
        Label5.TabIndex = 8
        Label5.Text = "REGISTERATION FORM"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Label3.Location = New Point(146, 241)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 17)
        Label3.TabIndex = 16
        Label3.Text = "USERNAME"
        ' 
        ' Txtusername
        ' 
        Txtusername.Location = New Point(265, 233)
        Txtusername.Name = "Txtusername"
        Txtusername.Size = New Size(258, 23)
        Txtusername.TabIndex = 11
        ' 
        ' Txtid
        ' 
        Txtid.Location = New Point(265, 135)
        Txtid.Name = "Txtid"
        Txtid.Size = New Size(258, 23)
        Txtid.TabIndex = 12
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Label2.Location = New Point(146, 191)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 17)
        Label2.TabIndex = 15
        Label2.Text = "NAME"
        ' 
        ' Txtpassword
        ' 
        Txtpassword.Location = New Point(265, 288)
        Txtpassword.Name = "Txtpassword"
        Txtpassword.Size = New Size(258, 23)
        Txtpassword.TabIndex = 13
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Label1.Location = New Point(146, 143)
        Label1.Name = "Label1"
        Label1.Size = New Size(69, 17)
        Label1.TabIndex = 14
        Label1.Text = "ADMIN ID"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        Label4.Location = New Point(146, 291)
        Label4.Name = "Label4"
        Label4.Size = New Size(78, 17)
        Label4.TabIndex = 17
        Label4.Text = "PASSWORD"
        ' 
        ' Txtname
        ' 
        Txtname.Location = New Point(265, 183)
        Txtname.Name = "Txtname"
        Txtname.Size = New Size(258, 23)
        Txtname.TabIndex = 10
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaption
        Button1.Location = New Point(12, 415)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 18
        Button1.Text = "Log Out"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' registerbtn
        ' 
        registerbtn.BackColor = Color.MediumOrchid
        registerbtn.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        registerbtn.ForeColor = SystemColors.ButtonHighlight
        registerbtn.Location = New Point(337, 343)
        registerbtn.Name = "registerbtn"
        registerbtn.Size = New Size(97, 32)
        registerbtn.TabIndex = 19
        registerbtn.Text = "REGISTER"
        registerbtn.UseVisualStyleBackColor = False
        ' 
        ' form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(registerbtn)
        Controls.Add(Button1)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Txtpassword)
        Controls.Add(Txtid)
        Controls.Add(Txtusername)
        Controls.Add(Txtname)
        Controls.Add(PictureBox1)
        Controls.Add(Label5)
        MaximizeBox = False
        MinimizeBox = False
        Name = "form3"
        Text = "Form3"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Txtusername As TextBox
    Friend WithEvents Txtid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Txtpassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Txtname As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents registerbtn As Button
End Class
