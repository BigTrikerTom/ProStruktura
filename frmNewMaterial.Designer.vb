<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNewMaterial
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNewMaterial))
        Me.Btn_close = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_Group = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Bezeichnung = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Beschreibung1 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Beschreibung2 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Comment = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_Units = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.Di_Price = New DevComponents.Editors.DoubleInput()
        Me.SwBtn_Employees = New DevComponents.DotNetBar.Controls.SwitchButton()
        Me.SwBtn_Active = New DevComponents.DotNetBar.Controls.SwitchButton()
        Me.Tb_SkuIntern = New DevComponents.DotNetBar.Controls.MaskedTextBoxAdv()
        Me.Tb_SkuExtern = New DevComponents.DotNetBar.Controls.MaskedTextBoxAdv()
        Me.Btn_SaveClose = New DevComponents.DotNetBar.ButtonX()
        CType(Me.Di_Price, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Btn_close
        '
        Me.Btn_close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_close.Location = New System.Drawing.Point(693, 165)
        Me.Btn_close.Name = "Btn_close"
        Me.Btn_close.Size = New System.Drawing.Size(89, 23)
        Me.Btn_close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_close.TabIndex = 20
        Me.Btn_close.Text = "schliessen"
        '
        'Cbb_Group
        '
        Me.Cbb_Group.DisplayMember = "Text"
        Me.Cbb_Group.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Group.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_Group.FormattingEnabled = True
        Me.Cbb_Group.ItemHeight = 15
        Me.Cbb_Group.Location = New System.Drawing.Point(92, 9)
        Me.Cbb_Group.Name = "Cbb_Group"
        Me.Cbb_Group.Size = New System.Drawing.Size(178, 21)
        Me.Cbb_Group.Sorted = True
        Me.Cbb_Group.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Group.TabIndex = 1
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Location = New System.Drawing.Point(6, 9)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(85, 20)
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Gruppe:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Location = New System.Drawing.Point(476, 9)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(71, 20)
        Me.LabelX2.TabIndex = 4
        Me.LabelX2.Text = "int. Nummer:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Location = New System.Drawing.Point(276, 9)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(71, 20)
        Me.LabelX3.TabIndex = 2
        Me.LabelX3.Text = "ext. Nummer:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.Location = New System.Drawing.Point(6, 35)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(85, 20)
        Me.LabelX4.TabIndex = 6
        Me.LabelX4.Text = "Bezeichnung:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Bezeichnung
        '
        '
        '
        '
        Me.Tb_Bezeichnung.Border.Class = "TextBoxBorder"
        Me.Tb_Bezeichnung.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Bezeichnung.Location = New System.Drawing.Point(92, 35)
        Me.Tb_Bezeichnung.Name = "Tb_Bezeichnung"
        Me.Tb_Bezeichnung.PreventEnterBeep = True
        Me.Tb_Bezeichnung.Size = New System.Drawing.Size(690, 20)
        Me.Tb_Bezeichnung.TabIndex = 7
        '
        'Tb_Beschreibung1
        '
        '
        '
        '
        Me.Tb_Beschreibung1.Border.Class = "TextBoxBorder"
        Me.Tb_Beschreibung1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Beschreibung1.Location = New System.Drawing.Point(92, 61)
        Me.Tb_Beschreibung1.Name = "Tb_Beschreibung1"
        Me.Tb_Beschreibung1.PreventEnterBeep = True
        Me.Tb_Beschreibung1.Size = New System.Drawing.Size(690, 20)
        Me.Tb_Beschreibung1.TabIndex = 9
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.Location = New System.Drawing.Point(6, 61)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(85, 20)
        Me.LabelX5.TabIndex = 8
        Me.LabelX5.Text = "Beschreibung 1:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Beschreibung2
        '
        '
        '
        '
        Me.Tb_Beschreibung2.Border.Class = "TextBoxBorder"
        Me.Tb_Beschreibung2.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Beschreibung2.Location = New System.Drawing.Point(92, 87)
        Me.Tb_Beschreibung2.Name = "Tb_Beschreibung2"
        Me.Tb_Beschreibung2.PreventEnterBeep = True
        Me.Tb_Beschreibung2.Size = New System.Drawing.Size(690, 20)
        Me.Tb_Beschreibung2.TabIndex = 11
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Location = New System.Drawing.Point(6, 87)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(85, 20)
        Me.LabelX6.TabIndex = 10
        Me.LabelX6.Text = "Beschreibung 2:"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Comment
        '
        '
        '
        '
        Me.Tb_Comment.Border.Class = "TextBoxBorder"
        Me.Tb_Comment.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Comment.Location = New System.Drawing.Point(92, 113)
        Me.Tb_Comment.Name = "Tb_Comment"
        Me.Tb_Comment.PreventEnterBeep = True
        Me.Tb_Comment.Size = New System.Drawing.Size(690, 20)
        Me.Tb_Comment.TabIndex = 13
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.Location = New System.Drawing.Point(6, 113)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(85, 20)
        Me.LabelX7.TabIndex = 12
        Me.LabelX7.Text = "Kommentar:"
        Me.LabelX7.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Cbb_Units
        '
        Me.Cbb_Units.DisplayMember = "Text"
        Me.Cbb_Units.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Units.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_Units.FormattingEnabled = True
        Me.Cbb_Units.ItemHeight = 15
        Me.Cbb_Units.Location = New System.Drawing.Point(92, 139)
        Me.Cbb_Units.Name = "Cbb_Units"
        Me.Cbb_Units.Size = New System.Drawing.Size(91, 21)
        Me.Cbb_Units.Sorted = True
        Me.Cbb_Units.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Units.TabIndex = 15
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Location = New System.Drawing.Point(6, 139)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(85, 20)
        Me.LabelX8.TabIndex = 14
        Me.LabelX8.Text = "Einheit:"
        Me.LabelX8.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.Location = New System.Drawing.Point(189, 139)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(35, 20)
        Me.LabelX9.TabIndex = 16
        Me.LabelX9.Text = "Preis:"
        Me.LabelX9.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Di_Price
        '
        Me.Di_Price.AllowEmptyState = False
        '
        '
        '
        Me.Di_Price.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Di_Price.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Di_Price.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Di_Price.DisplayFormat = "#,##0.00 €"
        Me.Di_Price.Increment = 1.0R
        Me.Di_Price.Location = New System.Drawing.Point(225, 139)
        Me.Di_Price.MinValue = 0R
        Me.Di_Price.Name = "Di_Price"
        Me.Di_Price.ShowUpDown = True
        Me.Di_Price.Size = New System.Drawing.Size(91, 20)
        Me.Di_Price.TabIndex = 17
        '
        'SwBtn_Employees
        '
        '
        '
        '
        Me.SwBtn_Employees.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.SwBtn_Employees.Location = New System.Drawing.Point(322, 139)
        Me.SwBtn_Employees.Name = "SwBtn_Employees"
        Me.SwBtn_Employees.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SwBtn_Employees.OffText = "ohne Personal"
        Me.SwBtn_Employees.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SwBtn_Employees.OnText = "mit Personal"
        Me.SwBtn_Employees.Size = New System.Drawing.Size(125, 20)
        Me.SwBtn_Employees.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.SwBtn_Employees.SwitchClickTogglesValue = True
        Me.SwBtn_Employees.TabIndex = 18
        Me.SwBtn_Employees.Value = True
        Me.SwBtn_Employees.ValueObject = "Y"
        '
        'SwBtn_Active
        '
        '
        '
        '
        Me.SwBtn_Active.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.SwBtn_Active.Location = New System.Drawing.Point(657, 139)
        Me.SwBtn_Active.Name = "SwBtn_Active"
        Me.SwBtn_Active.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SwBtn_Active.OffText = "inaktiv"
        Me.SwBtn_Active.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SwBtn_Active.OnText = "aktiv"
        Me.SwBtn_Active.Size = New System.Drawing.Size(125, 20)
        Me.SwBtn_Active.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.SwBtn_Active.SwitchClickTogglesValue = True
        Me.SwBtn_Active.TabIndex = 19
        Me.SwBtn_Active.Value = True
        Me.SwBtn_Active.ValueObject = "Y"
        '
        'Tb_SkuIntern
        '
        '
        '
        '
        Me.Tb_SkuIntern.BackgroundStyle.Class = "TextBoxBorder"
        Me.Tb_SkuIntern.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_SkuIntern.ButtonClear.Visible = True
        Me.Tb_SkuIntern.Location = New System.Drawing.Point(548, 9)
        Me.Tb_SkuIntern.Mask = "####.##.##"
        Me.Tb_SkuIntern.Name = "Tb_SkuIntern"
        Me.Tb_SkuIntern.Size = New System.Drawing.Size(91, 19)
        Me.Tb_SkuIntern.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Tb_SkuIntern.TabIndex = 5
        Me.Tb_SkuIntern.Text = ""
        '
        'Tb_SkuExtern
        '
        Me.Tb_SkuExtern.AllowPromptAsInput = False
        '
        '
        '
        Me.Tb_SkuExtern.BackgroundStyle.Class = "TextBoxBorder"
        Me.Tb_SkuExtern.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_SkuExtern.ButtonClear.Visible = True
        Me.Tb_SkuExtern.Location = New System.Drawing.Point(348, 9)
        Me.Tb_SkuExtern.Mask = "###.####.##.##"
        Me.Tb_SkuExtern.Name = "Tb_SkuExtern"
        Me.Tb_SkuExtern.Size = New System.Drawing.Size(122, 19)
        Me.Tb_SkuExtern.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Tb_SkuExtern.TabIndex = 3
        Me.Tb_SkuExtern.Text = ""
        '
        'Btn_SaveClose
        '
        Me.Btn_SaveClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveClose.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_SaveClose.Location = New System.Drawing.Point(539, 165)
        Me.Btn_SaveClose.Name = "Btn_SaveClose"
        Me.Btn_SaveClose.Size = New System.Drawing.Size(148, 23)
        Me.Btn_SaveClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveClose.TabIndex = 21
        Me.Btn_SaveClose.Text = "speichern && schliessen"
        '
        'frmNewMaterial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(789, 193)
        Me.ControlBox = False
        Me.Controls.Add(Me.Btn_SaveClose)
        Me.Controls.Add(Me.Tb_SkuExtern)
        Me.Controls.Add(Me.Tb_SkuIntern)
        Me.Controls.Add(Me.SwBtn_Active)
        Me.Controls.Add(Me.SwBtn_Employees)
        Me.Controls.Add(Me.Di_Price)
        Me.Controls.Add(Me.Tb_Comment)
        Me.Controls.Add(Me.LabelX9)
        Me.Controls.Add(Me.LabelX7)
        Me.Controls.Add(Me.Tb_Beschreibung2)
        Me.Controls.Add(Me.LabelX6)
        Me.Controls.Add(Me.Tb_Beschreibung1)
        Me.Controls.Add(Me.LabelX5)
        Me.Controls.Add(Me.Tb_Bezeichnung)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.LabelX8)
        Me.Controls.Add(Me.LabelX1)
        Me.Controls.Add(Me.Cbb_Units)
        Me.Controls.Add(Me.Cbb_Group)
        Me.Controls.Add(Me.Btn_close)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmNewMaterial"
        Me.ShowIcon = False
        CType(Me.Di_Price, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Btn_close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Cbb_Group As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Beschreibung1 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Beschreibung2 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Bezeichnung As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Comment As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Cbb_Units As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Di_Price As DevComponents.Editors.DoubleInput
    Friend WithEvents SwBtn_Employees As DevComponents.DotNetBar.Controls.SwitchButton
    Friend WithEvents SwBtn_Active As DevComponents.DotNetBar.Controls.SwitchButton
    Friend WithEvents Tb_SkuIntern As DevComponents.DotNetBar.Controls.MaskedTextBoxAdv
    Friend WithEvents Tb_SkuExtern As DevComponents.DotNetBar.Controls.MaskedTextBoxAdv
    Friend WithEvents Btn_SaveClose As DevComponents.DotNetBar.ButtonX
End Class
