<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePassword
    Inherits DevComponents.DotNetBar.OfficeForm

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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangePassword))
        Me.Tb_NewPassword = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Username = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_NewPasswordRepeat = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_ChangePassword = New DevComponents.DotNetBar.ButtonX()
        Me.TB_OldPassword = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.Timer_ChangePassword = New System.Windows.Forms.Timer(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ReflectionImage_CompanyLogo = New DevComponents.DotNetBar.Controls.ReflectionImage()
        Me.SuspendLayout()
        '
        'Tb_NewPassword
        '
        Me.Tb_NewPassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_NewPassword.AutoSelectAll = True
        Me.Tb_NewPassword.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Tb_NewPassword.Border.Class = "TextBoxBorder"
        Me.Tb_NewPassword.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_NewPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tb_NewPassword.Location = New System.Drawing.Point(179, 57)
        Me.Tb_NewPassword.MaxLength = 32
        Me.Tb_NewPassword.Name = "Tb_NewPassword"
        Me.Tb_NewPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Tb_NewPassword.PreventEnterBeep = True
        Me.Tb_NewPassword.Size = New System.Drawing.Size(171, 20)
        Me.Tb_NewPassword.TabIndex = 5
        Me.ToolTip1.SetToolTip(Me.Tb_NewPassword, "Feld zur Eingabe des neuen Passworts. " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Bitte beachten: " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- Das neue Passwort mus" &
        "s eine Länge von mindestens 4 und maximal 32 Zeichen haben." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- Es muss sich vom " &
        "alten Passwort unterscheiden.")
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.FontBold = True
        Me.LabelX2.Location = New System.Drawing.Point(92, 57)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(86, 22)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 4
        Me.LabelX2.Text = "neues Passwort:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Username
        '
        Me.Tb_Username.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_Username.AutoSelectAll = True
        '
        '
        '
        Me.Tb_Username.Border.Class = "TextBoxBorder"
        Me.Tb_Username.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Username.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tb_Username.Location = New System.Drawing.Point(179, 5)
        Me.Tb_Username.Name = "Tb_Username"
        Me.Tb_Username.PreventEnterBeep = True
        Me.Tb_Username.ReadOnly = True
        Me.Tb_Username.Size = New System.Drawing.Size(171, 20)
        Me.Tb_Username.TabIndex = 1
        Me.Tb_Username.TabStop = False
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.FontBold = True
        Me.LabelX1.Location = New System.Drawing.Point(92, 5)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(86, 20)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Benutzername:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_NewPasswordRepeat
        '
        Me.Tb_NewPasswordRepeat.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_NewPasswordRepeat.AutoSelectAll = True
        Me.Tb_NewPasswordRepeat.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Tb_NewPasswordRepeat.Border.Class = "TextBoxBorder"
        Me.Tb_NewPasswordRepeat.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_NewPasswordRepeat.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tb_NewPasswordRepeat.Location = New System.Drawing.Point(179, 80)
        Me.Tb_NewPasswordRepeat.MaxLength = 32
        Me.Tb_NewPasswordRepeat.Name = "Tb_NewPasswordRepeat"
        Me.Tb_NewPasswordRepeat.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Tb_NewPasswordRepeat.PreventEnterBeep = True
        Me.Tb_NewPasswordRepeat.Size = New System.Drawing.Size(171, 20)
        Me.Tb_NewPasswordRepeat.TabIndex = 7
        Me.ToolTip1.SetToolTip(Me.Tb_NewPasswordRepeat, resources.GetString("Tb_NewPasswordRepeat.ToolTip"))
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.FontBold = True
        Me.LabelX3.Location = New System.Drawing.Point(54, 80)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(124, 22)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 6
        Me.LabelX3.Text = "Passwort wiederholen:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Btn_ChangePassword
        '
        Me.Btn_ChangePassword.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ChangePassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_ChangePassword.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ChangePassword.DisabledImage = Global.ProStruktura.My.Resources.Resources.Logout_16
        Me.Btn_ChangePassword.DisabledImagesGrayScale = False
        Me.Btn_ChangePassword.Enabled = False
        Me.Btn_ChangePassword.Image = Global.ProStruktura.My.Resources.Resources.Login_16
        Me.Btn_ChangePassword.Location = New System.Drawing.Point(179, 103)
        Me.Btn_ChangePassword.Name = "Btn_ChangePassword"
        Me.Btn_ChangePassword.Size = New System.Drawing.Size(171, 25)
        Me.Btn_ChangePassword.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ChangePassword.TabIndex = 8
        Me.Btn_ChangePassword.Text = "jetzt ändern"
        '
        'TB_OldPassword
        '
        Me.TB_OldPassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TB_OldPassword.AutoSelectAll = True
        Me.TB_OldPassword.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.TB_OldPassword.Border.Class = "TextBoxBorder"
        Me.TB_OldPassword.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TB_OldPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_OldPassword.Location = New System.Drawing.Point(179, 31)
        Me.TB_OldPassword.MaxLength = 32
        Me.TB_OldPassword.Name = "TB_OldPassword"
        Me.TB_OldPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB_OldPassword.PreventEnterBeep = True
        Me.TB_OldPassword.Size = New System.Drawing.Size(171, 20)
        Me.TB_OldPassword.TabIndex = 3
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.FontBold = True
        Me.LabelX4.Location = New System.Drawing.Point(92, 31)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(86, 20)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 2
        Me.LabelX4.Text = "altes Passwort:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Timer_ChangePassword
        '
        Me.Timer_ChangePassword.Interval = 500
        '
        'ReflectionImage_CompanyLogo
        '
        '
        '
        '
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.ReflectionImage_CompanyLogo.Image = Global.ProStruktura.My.Resources.Resources.felbermayr_85
        Me.ReflectionImage_CompanyLogo.Location = New System.Drawing.Point(3, 5)
        Me.ReflectionImage_CompanyLogo.Name = "ReflectionImage_CompanyLogo"
        Me.ReflectionImage_CompanyLogo.Size = New System.Drawing.Size(85, 63)
        Me.ReflectionImage_CompanyLogo.TabIndex = 12
        '
        'frmChangePassword
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(355, 135)
        Me.Controls.Add(Me.ReflectionImage_CompanyLogo)
        Me.Controls.Add(Me.TB_OldPassword)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.Tb_NewPasswordRepeat)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.Btn_ChangePassword)
        Me.Controls.Add(Me.Tb_NewPassword)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.Tb_Username)
        Me.Controls.Add(Me.LabelX1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmChangePassword"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Passwort ändern"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Btn_ChangePassword As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Tb_NewPassword As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Username As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_NewPasswordRepeat As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TB_OldPassword As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Timer_ChangePassword As Timer
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents ReflectionImage_CompanyLogo As DevComponents.DotNetBar.Controls.ReflectionImage
End Class
