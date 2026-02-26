<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPasswordInput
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
        Me.Tb_InputPasswort = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_PasswortOk = New DevComponents.DotNetBar.ButtonX()
        Me.Lbl_InfoText = New DevComponents.DotNetBar.LabelX()
        Me.BtnPasswordCancel = New DevComponents.DotNetBar.ButtonX()
        Me.ReflectionImage_CompanyLogo = New DevComponents.DotNetBar.Controls.ReflectionImage()
        Me.SuspendLayout()
        '
        'Tb_InputPasswort
        '
        Me.Tb_InputPasswort.AutoSelectAll = True
        Me.Tb_InputPasswort.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Tb_InputPasswort.Border.Class = "TextBoxBorder"
        Me.Tb_InputPasswort.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_InputPasswort.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tb_InputPasswort.Location = New System.Drawing.Point(158, 41)
        Me.Tb_InputPasswort.MaxLength = 32
        Me.Tb_InputPasswort.Name = "Tb_InputPasswort"
        Me.Tb_InputPasswort.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Tb_InputPasswort.PreventEnterBeep = True
        Me.Tb_InputPasswort.Size = New System.Drawing.Size(165, 20)
        Me.Tb_InputPasswort.TabIndex = 13
        Me.Tb_InputPasswort.WatermarkText = "**********"
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.FontBold = True
        Me.LabelX4.Location = New System.Drawing.Point(98, 41)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(59, 20)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 12
        Me.LabelX4.Text = "Passwort:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Btn_PasswortOk
        '
        Me.Btn_PasswortOk.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PasswortOk.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PasswortOk.Image = Global.ProStruktura.My.Resources.Resources.check_16
        Me.Btn_PasswortOk.Location = New System.Drawing.Point(115, 67)
        Me.Btn_PasswortOk.Name = "Btn_PasswortOk"
        Me.Btn_PasswortOk.Size = New System.Drawing.Size(101, 25)
        Me.Btn_PasswortOk.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PasswortOk.TabIndex = 14
        Me.Btn_PasswortOk.Text = "Übernehmen"
        '
        'Lbl_InfoText
        '
        Me.Lbl_InfoText.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_InfoText.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_InfoText.FontBold = True
        Me.Lbl_InfoText.Location = New System.Drawing.Point(95, 3)
        Me.Lbl_InfoText.Name = "Lbl_InfoText"
        Me.Lbl_InfoText.Size = New System.Drawing.Size(228, 30)
        Me.Lbl_InfoText.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_InfoText.TabIndex = 16
        Me.Lbl_InfoText.Text = "Bitte geben sie hier das Passwort für die digitale Signatur ein:"
        Me.Lbl_InfoText.TextLineAlignment = System.Drawing.StringAlignment.Near
        Me.Lbl_InfoText.WordWrap = True
        '
        'BtnPasswordCancel
        '
        Me.BtnPasswordCancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.BtnPasswordCancel.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.BtnPasswordCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnPasswordCancel.Image = Global.ProStruktura.My.Resources.Resources.cancel_16
        Me.BtnPasswordCancel.Location = New System.Drawing.Point(222, 67)
        Me.BtnPasswordCancel.Name = "BtnPasswordCancel"
        Me.BtnPasswordCancel.Size = New System.Drawing.Size(101, 25)
        Me.BtnPasswordCancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.BtnPasswordCancel.TabIndex = 17
        Me.BtnPasswordCancel.Text = "Abbrechen"
        '
        'ReflectionImage_CompanyLogo
        '
        '
        '
        '
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ReflectionImage_CompanyLogo.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.ReflectionImage_CompanyLogo.Image = Global.ProStruktura.My.Resources.Resources.felbermayr_85
        Me.ReflectionImage_CompanyLogo.Location = New System.Drawing.Point(4, 3)
        Me.ReflectionImage_CompanyLogo.Name = "ReflectionImage_CompanyLogo"
        Me.ReflectionImage_CompanyLogo.Size = New System.Drawing.Size(85, 63)
        Me.ReflectionImage_CompanyLogo.TabIndex = 18
        '
        'frmPasswordInput
        '
        Me.AcceptButton = Me.Btn_PasswortOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.BtnPasswordCancel
        Me.ClientSize = New System.Drawing.Size(328, 101)
        Me.ControlBox = False
        Me.Controls.Add(Me.ReflectionImage_CompanyLogo)
        Me.Controls.Add(Me.BtnPasswordCancel)
        Me.Controls.Add(Me.Lbl_InfoText)
        Me.Controls.Add(Me.Tb_InputPasswort)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.Btn_PasswortOk)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPasswordInput"
        Me.Text = "Passworteingabe"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Tb_InputPasswort As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_PasswortOk As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_InfoText As DevComponents.DotNetBar.LabelX
    Friend WithEvents BtnPasswordCancel As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ReflectionImage_CompanyLogo As DevComponents.DotNetBar.Controls.ReflectionImage
End Class
