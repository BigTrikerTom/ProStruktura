<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits DevComponents.DotNetBar.OfficeForm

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
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_LoginUsername = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_LoginPassword = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.Btn_DoLogin = New DevComponents.DotNetBar.ButtonX()
        Me.ReflectionImage_CompanyLogo = New DevComponents.DotNetBar.Controls.ReflectionImage()
        Me.CheckBoxX1 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.SuspendLayout
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.FontBold = true
        Me.LabelX1.Location = New System.Drawing.Point(99, 4)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(79, 20)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Benutzername:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_LoginUsername
        '
        Me.Tb_LoginUsername.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Tb_LoginUsername.AutoSelectAll = true
        '
        '
        '
        Me.Tb_LoginUsername.Border.Class = "TextBoxBorder"
        Me.Tb_LoginUsername.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_LoginUsername.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Tb_LoginUsername.Location = New System.Drawing.Point(179, 4)
        Me.Tb_LoginUsername.Name = "Tb_LoginUsername"
        Me.Tb_LoginUsername.PreventEnterBeep = true
        Me.Tb_LoginUsername.Size = New System.Drawing.Size(171, 20)
        Me.Tb_LoginUsername.TabIndex = 1
        '
        'Tb_LoginPassword
        '
        Me.Tb_LoginPassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Tb_LoginPassword.AutoSelectAll = true
        Me.Tb_LoginPassword.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Tb_LoginPassword.Border.Class = "TextBoxBorder"
        Me.Tb_LoginPassword.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_LoginPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Tb_LoginPassword.Location = New System.Drawing.Point(179, 30)
        Me.Tb_LoginPassword.Name = "Tb_LoginPassword"
        Me.Tb_LoginPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Tb_LoginPassword.PreventEnterBeep = true
        Me.Tb_LoginPassword.Size = New System.Drawing.Size(171, 20)
        Me.Tb_LoginPassword.TabIndex = 3
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.FontBold = true
        Me.LabelX2.Location = New System.Drawing.Point(99, 30)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(79, 20)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 2
        Me.LabelX2.Text = "Passwort:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'Btn_DoLogin
        '
        Me.Btn_DoLogin.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DoLogin.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_DoLogin.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DoLogin.Image = Global.ProStruktura.My.Resources.Resources.Login_16
        Me.Btn_DoLogin.Location = New System.Drawing.Point(179, 56)
        Me.Btn_DoLogin.Name = "Btn_DoLogin"
        Me.Btn_DoLogin.Size = New System.Drawing.Size(171, 23)
        Me.Btn_DoLogin.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DoLogin.TabIndex = 5
        Me.Btn_DoLogin.Text = "anmelden"
        '
        'ReflectionImage_CompanyLogo
        '
        '
        '
        '
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.ReflectionImage_CompanyLogo.Image = Global.ProStruktura.My.Resources.Resources.felbermayr_85
        Me.ReflectionImage_CompanyLogo.Location = New System.Drawing.Point(8, 4)
        Me.ReflectionImage_CompanyLogo.Name = "ReflectionImage_CompanyLogo"
        Me.ReflectionImage_CompanyLogo.Size = New System.Drawing.Size(85, 63)
        Me.ReflectionImage_CompanyLogo.TabIndex = 6
        '
        'CheckBoxX1
        '
        Me.CheckBoxX1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.CheckBoxX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.CheckBoxX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CheckBoxX1.CheckBoxImageChecked = Global.ProStruktura.My.Resources.Resources.checkbox_13
        Me.CheckBoxX1.CheckBoxImageUnChecked = Global.ProStruktura.My.Resources.Resources.checkbox_leer_13
        Me.CheckBoxX1.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.CheckBoxX1.Location = New System.Drawing.Point(226, 82)
        Me.CheckBoxX1.Name = "CheckBoxX1"
        Me.CheckBoxX1.Size = New System.Drawing.Size(124, 23)
        Me.CheckBoxX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.CheckBoxX1.TabIndex = 4
        Me.CheckBoxX1.Text = "Anmeldung merken"
        '
        'frmLogin
        '
        Me.AcceptButton = Me.Btn_DoLogin
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(355, 109)
        Me.Controls.Add(Me.ReflectionImage_CompanyLogo)
        Me.Controls.Add(Me.CheckBoxX1)
        Me.Controls.Add(Me.Btn_DoLogin)
        Me.Controls.Add(Me.Tb_LoginPassword)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.Tb_LoginUsername)
        Me.Controls.Add(Me.LabelX1)
        Me.DoubleBuffered = true
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmLogin"
        Me.ShowIcon = false
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "ProStruktura Login"
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_LoginUsername As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_LoginPassword As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_DoLogin As DevComponents.DotNetBar.ButtonX
    Friend WithEvents CheckBoxX1 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents ReflectionImage_CompanyLogo As DevComponents.DotNetBar.Controls.ReflectionImage
End Class
