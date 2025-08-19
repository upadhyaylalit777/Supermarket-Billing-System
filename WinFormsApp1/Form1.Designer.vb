<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(form1))
        PictureBoxbacgroundsuper = New PictureBox()
        Panel1 = New Panel()
        CheckBox1 = New CheckBox()
        Label3 = New Label()
        Btnru = New Button()
        Buttonlg = New Button()
        Label2 = New Label()
        Label1 = New Label()
        Txtpasswordlg = New TextBox()
        Txtusernamelg = New TextBox()
        PictureBoxadminpicture = New PictureBox()
        CType(PictureBoxbacgroundsuper, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBoxadminpicture, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBoxbacgroundsuper
        ' 
        PictureBoxbacgroundsuper.Image = CType(resources.GetObject("PictureBoxbacgroundsuper.Image"), Image)
        PictureBoxbacgroundsuper.Location = New Point(4, 2)
        PictureBoxbacgroundsuper.Name = "PictureBoxbacgroundsuper"
        PictureBoxbacgroundsuper.Size = New Size(798, 525)
        PictureBoxbacgroundsuper.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBoxbacgroundsuper.TabIndex = 0
        PictureBoxbacgroundsuper.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(CheckBox1)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Btnru)
        Panel1.Controls.Add(Buttonlg)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Txtpasswordlg)
        Panel1.Controls.Add(Txtusernamelg)
        Panel1.Controls.Add(PictureBoxadminpicture)
        Panel1.Location = New Point(255, 52)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(310, 427)
        Panel1.TabIndex = 1
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(246, 233)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(15, 14)
        CheckBox1.TabIndex = 7
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point)
        Label3.ForeColor = Color.Blue
        Label3.Location = New Point(15, 372)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 15)
        Label3.TabIndex = 6
        Label3.Text = "NEW USER? -->"
        ' 
        ' Btnru
        ' 
        Btnru.BackColor = Color.NavajoWhite
        Btnru.Location = New Point(110, 363)
        Btnru.Name = "Btnru"
        Btnru.Size = New Size(105, 32)
        Btnru.TabIndex = 2
        Btnru.Text = "SIGN UP"
        Btnru.UseVisualStyleBackColor = False
        ' 
        ' Buttonlg
        ' 
        Buttonlg.BackColor = Color.MediumOrchid
        Buttonlg.ForeColor = SystemColors.ButtonHighlight
        Buttonlg.Location = New Point(110, 310)
        Buttonlg.Name = "Buttonlg"
        Buttonlg.Size = New Size(105, 35)
        Buttonlg.TabIndex = 5
        Buttonlg.Text = "SIGN IN"
        Buttonlg.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label2.Location = New Point(15, 237)
        Label2.Name = "Label2"
        Label2.Size = New Size(71, 15)
        Label2.TabIndex = 4
        Label2.Text = "PASSWORD"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label1.Location = New Point(15, 192)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 15)
        Label1.TabIndex = 3
        Label1.Text = "USERNAME"
        ' 
        ' Txtpasswordlg
        ' 
        Txtpasswordlg.Location = New Point(89, 229)
        Txtpasswordlg.Name = "Txtpasswordlg"
        Txtpasswordlg.Size = New Size(151, 23)
        Txtpasswordlg.TabIndex = 2
        ' 
        ' Txtusernamelg
        ' 
        Txtusernamelg.Location = New Point(89, 189)
        Txtusernamelg.Name = "Txtusernamelg"
        Txtusernamelg.Size = New Size(151, 23)
        Txtusernamelg.TabIndex = 1
        ' 
        ' PictureBoxadminpicture
        ' 
        PictureBoxadminpicture.BackColor = Color.White
        PictureBoxadminpicture.Image = CType(resources.GetObject("PictureBoxadminpicture.Image"), Image)
        PictureBoxadminpicture.Location = New Point(103, 14)
        PictureBoxadminpicture.Name = "PictureBoxadminpicture"
        PictureBoxadminpicture.Size = New Size(112, 109)
        PictureBoxadminpicture.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBoxadminpicture.TabIndex = 0
        PictureBoxadminpicture.TabStop = False
        ' 
        ' form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 529)
        Controls.Add(Panel1)
        Controls.Add(PictureBoxbacgroundsuper)
        MaximizeBox = False
        MinimizeBox = False
        Name = "form1"
        Text = "LOGIN"
        CType(PictureBoxbacgroundsuper, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBoxadminpicture, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBoxbacgroundsuper As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Buttonlg As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtpasswordlg As TextBox
    Friend WithEvents Txtusernamelg As TextBox
    Friend WithEvents PictureBoxadminpicture As PictureBox
    Friend WithEvents Btnru As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckBox1 As CheckBox
End Class
