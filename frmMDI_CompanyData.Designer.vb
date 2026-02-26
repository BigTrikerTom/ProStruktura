<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_CompanyData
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_CompanyData))
        Me.GroupPanel16 = New DevComponents.DotNetBar.Controls.GroupPanel()
        Tb_Ci_CompanyName = New DevComponents.DotNetBar.Controls.TextBoxX()
        Tb_Ci_MailOffice = New DevComponents.DotNetBar.Controls.TextBoxX()
        Tb_Ci_City = New DevComponents.DotNetBar.Controls.TextBoxX()
        Cbb_CompanyCountry = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Tb_Ci_PostalCode = New DevComponents.DotNetBar.Controls.TextBoxX()
        Tb_Ci_Phone = New DevComponents.DotNetBar.Controls.TextBoxX()
        Tb_Ci_Street = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX79 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX80 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX81 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX82 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX83 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX84 = New DevComponents.DotNetBar.LabelX()
        LabelX56 = New DevComponents.DotNetBar.LabelX()
        Me.GroupPanel17 = New DevComponents.DotNetBar.Controls.GroupPanel()
        Editor2 = New LiveSwitch.TextControl.Editor()
        CircularProgress4 = New DevComponents.DotNetBar.Controls.CircularProgress()
        Lbl_HeadCustomize = New DevComponents.DotNetBar.LabelX()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.SuperValidator1 = New DevComponents.DotNetBar.Validator.SuperValidator()
        Me.RegularExpressionValidator2 = New DevComponents.DotNetBar.Validator.RegularExpressionValidator()
        Me.RegularExpressionValidator1 = New DevComponents.DotNetBar.Validator.RegularExpressionValidator()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.GroupPanel1 = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_CompanyDeleteLogo = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_CompanyLoadLogo = New DevComponents.DotNetBar.ButtonX()
        PictureBox_Logo = New System.Windows.Forms.PictureBox()
        Me.SuperTooltip1 = New DevComponents.DotNetBar.SuperTooltip()
        Btn_SaveCompanyData = New DevComponents.DotNetBar.ButtonX()
        Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.GroupPanel16.SuspendLayout()
        Me.GroupPanel17.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupPanel1.SuspendLayout()
        CType(PictureBox_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupPanel16
        '
        Me.GroupPanel16.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupPanel16.BackColor = System.Drawing.Color.Transparent
        Me.GroupPanel16.CanvasColor = System.Drawing.SystemColors.Control
        Me.GroupPanel16.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.GroupPanel16.Controls.Add(Tb_Ci_CompanyName)
        Me.GroupPanel16.Controls.Add(Tb_Ci_MailOffice)
        Me.GroupPanel16.Controls.Add(Tb_Ci_City)
        Me.GroupPanel16.Controls.Add(Cbb_CompanyCountry)
        Me.GroupPanel16.Controls.Add(Tb_Ci_PostalCode)
        Me.GroupPanel16.Controls.Add(Tb_Ci_Phone)
        Me.GroupPanel16.Controls.Add(Tb_Ci_Street)
        Me.GroupPanel16.Controls.Add(Me.LabelX79)
        Me.GroupPanel16.Controls.Add(Me.LabelX80)
        Me.GroupPanel16.Controls.Add(Me.LabelX81)
        Me.GroupPanel16.Controls.Add(Me.LabelX82)
        Me.GroupPanel16.Controls.Add(Me.LabelX83)
        Me.GroupPanel16.Controls.Add(Me.LabelX84)
        Me.GroupPanel16.DisabledBackColor = System.Drawing.Color.Empty
        Me.GroupPanel16.Location = New System.Drawing.Point(8, 36)
        Me.GroupPanel16.Name = "GroupPanel16"
        Me.GroupPanel16.Size = New System.Drawing.Size(515, 116)
        '
        '
        '
        Me.GroupPanel16.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GroupPanel16.Style.BackColorGradientAngle = 90
        Me.GroupPanel16.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GroupPanel16.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel16.Style.BorderBottomWidth = 1
        Me.GroupPanel16.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GroupPanel16.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel16.Style.BorderLeftWidth = 1
        Me.GroupPanel16.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel16.Style.BorderRightWidth = 1
        Me.GroupPanel16.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel16.Style.BorderTopWidth = 1
        Me.GroupPanel16.Style.CornerDiameter = 4
        Me.GroupPanel16.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GroupPanel16.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GroupPanel16.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GroupPanel16.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GroupPanel16.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GroupPanel16.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GroupPanel16.TabIndex = 0
        Me.GroupPanel16.Text = "Firmendaten"
        '
        'Tb_Ci_CompanyName
        '
        Tb_Ci_CompanyName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Tb_Ci_CompanyName.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_CompanyName.Border.Class = "TextBoxBorder"
        Tb_Ci_CompanyName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_CompanyName.Location = New System.Drawing.Point(70, 3)
        Tb_Ci_CompanyName.Name = "Tb_Ci_CompanyName"
        Tb_Ci_CompanyName.PreventEnterBeep = True
        Tb_Ci_CompanyName.Size = New System.Drawing.Size(439, 20)
        Tb_Ci_CompanyName.TabIndex = 1
        Tb_Ci_CompanyName.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_CompanyName.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Tb_Ci_CompanyName.WatermarkText = "Firmenname"
        '
        'Tb_Ci_MailOffice
        '
        Tb_Ci_MailOffice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Tb_Ci_MailOffice.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_MailOffice.Border.Class = "TextBoxBorder"
        Tb_Ci_MailOffice.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_MailOffice.Location = New System.Drawing.Point(314, 69)
        Tb_Ci_MailOffice.Name = "Tb_Ci_MailOffice"
        Tb_Ci_MailOffice.PreventEnterBeep = True
        Tb_Ci_MailOffice.Size = New System.Drawing.Size(195, 20)
        Me.SuperTooltip1.SetSuperTooltip(Tb_Ci_MailOffice, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Emailadresse, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Tb_Ci_MailOffice.TabIndex = 12
        Me.SuperValidator1.SetValidator1(Tb_Ci_MailOffice, Me.RegularExpressionValidator2)
        Tb_Ci_MailOffice.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_MailOffice.WatermarkText = "Email (Zentrale)"
        '
        'Tb_Ci_City
        '
        Tb_Ci_City.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_City.Border.Class = "TextBoxBorder"
        Tb_Ci_City.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_City.Location = New System.Drawing.Point(144, 47)
        Tb_Ci_City.Name = "Tb_Ci_City"
        Tb_Ci_City.PreventEnterBeep = True
        Tb_Ci_City.Size = New System.Drawing.Size(160, 20)
        Tb_Ci_City.TabIndex = 6
        Tb_Ci_City.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_City.WatermarkText = "Ort"
        '
        'Cbb_CompanyCountry
        '
        Cbb_CompanyCountry.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Cbb_CompanyCountry.DisplayMember = "Text"
        Cbb_CompanyCountry.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Cbb_CompanyCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Cbb_CompanyCountry.FormattingEnabled = True
        Cbb_CompanyCountry.ItemHeight = 15
        Cbb_CompanyCountry.Location = New System.Drawing.Point(343, 46)
        Cbb_CompanyCountry.Name = "Cbb_CompanyCountry"
        Cbb_CompanyCountry.Size = New System.Drawing.Size(166, 21)
        Cbb_CompanyCountry.Sorted = True
        Cbb_CompanyCountry.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Cbb_CompanyCountry.TabIndex = 8
        Cbb_CompanyCountry.WatermarkText = "Land"
        '
        'Tb_Ci_PostalCode
        '
        Tb_Ci_PostalCode.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_PostalCode.Border.Class = "TextBoxBorder"
        Tb_Ci_PostalCode.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_PostalCode.Location = New System.Drawing.Point(70, 47)
        Tb_Ci_PostalCode.Name = "Tb_Ci_PostalCode"
        Tb_Ci_PostalCode.PreventEnterBeep = True
        Tb_Ci_PostalCode.Size = New System.Drawing.Size(73, 20)
        Tb_Ci_PostalCode.TabIndex = 5
        Tb_Ci_PostalCode.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_PostalCode.WatermarkText = "PLZ"
        '
        'Tb_Ci_Phone
        '
        Tb_Ci_Phone.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_Phone.Border.Class = "TextBoxBorder"
        Tb_Ci_Phone.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_Phone.Location = New System.Drawing.Point(70, 69)
        Tb_Ci_Phone.Name = "Tb_Ci_Phone"
        Tb_Ci_Phone.PreventEnterBeep = True
        Tb_Ci_Phone.Size = New System.Drawing.Size(171, 20)
        Me.SuperTooltip1.SetSuperTooltip(Tb_Ci_Phone, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Telefonnummer, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Tb_Ci_Phone.TabIndex = 10
        Me.SuperValidator1.SetValidator1(Tb_Ci_Phone, Me.RegularExpressionValidator1)
        Tb_Ci_Phone.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_Phone.WatermarkText = "Telefon (Zentrale)"
        '
        'Tb_Ci_Street
        '
        Tb_Ci_Street.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Tb_Ci_Street.AutoSelectAll = True
        '
        '
        '
        Tb_Ci_Street.Border.Class = "TextBoxBorder"
        Tb_Ci_Street.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Tb_Ci_Street.Location = New System.Drawing.Point(70, 25)
        Tb_Ci_Street.Name = "Tb_Ci_Street"
        Tb_Ci_Street.PreventEnterBeep = True
        Tb_Ci_Street.Size = New System.Drawing.Size(439, 20)
        Tb_Ci_Street.TabIndex = 3
        Tb_Ci_Street.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Tb_Ci_Street.WatermarkText = "Strasse"
        '
        'LabelX79
        '
        Me.LabelX79.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX79.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX79.ForeColor = System.Drawing.Color.Red
        Me.LabelX79.Location = New System.Drawing.Point(0, 3)
        Me.LabelX79.Name = "LabelX79"
        Me.LabelX79.Size = New System.Drawing.Size(68, 20)
        Me.LabelX79.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX79.TabIndex = 0
        Me.LabelX79.Text = "Firmenname:"
        Me.LabelX79.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX80
        '
        Me.LabelX80.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX80.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX80.Location = New System.Drawing.Point(310, 47)
        Me.LabelX80.Name = "LabelX80"
        Me.LabelX80.Size = New System.Drawing.Size(29, 20)
        Me.LabelX80.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX80.TabIndex = 7
        Me.LabelX80.Text = "Land"
        Me.LabelX80.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX81
        '
        Me.LabelX81.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX81.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX81.Location = New System.Drawing.Point(244, 69)
        Me.LabelX81.Name = "LabelX81"
        Me.LabelX81.Size = New System.Drawing.Size(68, 20)
        Me.LabelX81.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX81.TabIndex = 11
        Me.LabelX81.Text = "Email:"
        Me.LabelX81.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX82
        '
        Me.LabelX82.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX82.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX82.Location = New System.Drawing.Point(0, 47)
        Me.LabelX82.Name = "LabelX82"
        Me.LabelX82.Size = New System.Drawing.Size(68, 20)
        Me.LabelX82.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX82.TabIndex = 4
        Me.LabelX82.Text = "PLZ / Ort:"
        Me.LabelX82.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX83
        '
        Me.LabelX83.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX83.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX83.Location = New System.Drawing.Point(0, 25)
        Me.LabelX83.Name = "LabelX83"
        Me.LabelX83.Size = New System.Drawing.Size(68, 20)
        Me.LabelX83.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX83.TabIndex = 2
        Me.LabelX83.Text = "Strasse:"
        Me.LabelX83.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX84
        '
        Me.LabelX84.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX84.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX84.Location = New System.Drawing.Point(0, 69)
        Me.LabelX84.Name = "LabelX84"
        Me.LabelX84.Size = New System.Drawing.Size(68, 20)
        Me.LabelX84.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX84.TabIndex = 9
        Me.LabelX84.Text = "Telefon:"
        Me.LabelX84.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX56
        '
        LabelX56.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        LabelX56.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        LabelX56.Dock = System.Windows.Forms.DockStyle.Bottom
        LabelX56.ForeColor = System.Drawing.Color.Red
        LabelX56.Location = New System.Drawing.Point(2, 151)
        LabelX56.Name = "LabelX56"
        LabelX56.Size = New System.Drawing.Size(258, 20)
        LabelX56.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        LabelX56.TabIndex = 1
        LabelX56.Text = "Firmenlogo"
        LabelX56.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'GroupPanel17
        '
        Me.GroupPanel17.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupPanel17.BackColor = System.Drawing.Color.Transparent
        Me.GroupPanel17.CanvasColor = System.Drawing.SystemColors.Control
        Me.GroupPanel17.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.GroupPanel17.Controls.Add(Editor2)
        Me.GroupPanel17.DisabledBackColor = System.Drawing.Color.Empty
        Me.GroupPanel17.Location = New System.Drawing.Point(8, 156)
        Me.GroupPanel17.Name = "GroupPanel17"
        Me.GroupPanel17.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupPanel17.Size = New System.Drawing.Size(515, 232)
        '
        '
        '
        Me.GroupPanel17.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GroupPanel17.Style.BackColorGradientAngle = 90
        Me.GroupPanel17.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GroupPanel17.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel17.Style.BorderBottomWidth = 1
        Me.GroupPanel17.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GroupPanel17.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel17.Style.BorderLeftWidth = 1
        Me.GroupPanel17.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel17.Style.BorderRightWidth = 1
        Me.GroupPanel17.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel17.Style.BorderTopWidth = 1
        Me.GroupPanel17.Style.CornerDiameter = 4
        Me.GroupPanel17.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GroupPanel17.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GroupPanel17.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GroupPanel17.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GroupPanel17.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GroupPanel17.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GroupPanel17.TabIndex = 2
        Me.GroupPanel17.Text = "Email-Signatur"
        '
        'Editor2
        '
        Editor2.AutoScroll = True
        Editor2.BodyBackgroundColor = System.Drawing.Color.White
        Editor2.BodyHtml = Nothing
        Editor2.BodyText = Nothing
        Editor2.Dock = System.Windows.Forms.DockStyle.Fill
        Editor2.DocumentText = resources.GetString("Editor2.DocumentText")
        Editor2.EditorBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Editor2.EditorForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Editor2.FontSize = LiveSwitch.TextControl.FontSize.Three
        Editor2.Html = Nothing
        Editor2.Location = New System.Drawing.Point(2, 2)
        Editor2.Name = "Editor2"
        Editor2.Size = New System.Drawing.Size(505, 207)
        Editor2.TabIndex = 0
        '
        'CircularProgress4
        '
        CircularProgress4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        '
        '
        CircularProgress4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        CircularProgress4.Location = New System.Drawing.Point(538, 236)
        CircularProgress4.Name = "CircularProgress4"
        CircularProgress4.ProgressColor = System.Drawing.Color.DarkBlue
        CircularProgress4.Size = New System.Drawing.Size(258, 122)
        CircularProgress4.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP
        CircularProgress4.TabIndex = 0
        CircularProgress4.Visible = False
        '
        'Lbl_HeadCustomize
        '
        Lbl_HeadCustomize.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Lbl_HeadCustomize.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Lbl_HeadCustomize.Dock = System.Windows.Forms.DockStyle.Top
        Lbl_HeadCustomize.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Lbl_HeadCustomize.Location = New System.Drawing.Point(0, 0)
        Lbl_HeadCustomize.Name = "Lbl_HeadCustomize"
        Lbl_HeadCustomize.Size = New System.Drawing.Size(806, 30)
        Lbl_HeadCustomize.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Lbl_HeadCustomize.TabIndex = 3
        Lbl_HeadCustomize.Text = "Firmendaten"
        Lbl_HeadCustomize.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'SuperValidator1
        '
        Me.SuperValidator1.ContainerControl = Me
        Me.SuperValidator1.ErrorProvider = Me.ErrorProvider1
        Me.SuperValidator1.Highlighter = Me.Highlighter1
        Me.SuperValidator1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.SuperValidator1.ValidationType = DevComponents.DotNetBar.Validator.eValidationType.ValidatingEventPerControl
        '
        'RegularExpressionValidator2
        '
        Me.RegularExpressionValidator2.EmptyValueIsValid = True
        Me.RegularExpressionValidator2.ErrorMessage = "Your error message here."
        Me.RegularExpressionValidator2.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RegularExpressionValidator2.ValidationExpression = "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9" &
    "})$"
        '
        'RegularExpressionValidator1
        '
        Me.RegularExpressionValidator1.EmptyValueIsValid = True
        Me.RegularExpressionValidator1.ErrorMessage = "Your error message here."
        Me.RegularExpressionValidator1.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RegularExpressionValidator1.ValidationExpression = "[+]{1}[0-9]{1,4} {1}[0-9]{1,5} {1}[-\s\./0-9- ]*"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        Me.ErrorProvider1.Icon = CType(resources.GetObject("ErrorProvider1.Icon"), System.Drawing.Icon)
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'GroupPanel1
        '
        Me.GroupPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupPanel1.CanvasColor = System.Drawing.SystemColors.Control
        Me.GroupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GroupPanel1.Controls.Add(Me.Btn_CompanyDeleteLogo)
        Me.GroupPanel1.Controls.Add(Me.Btn_CompanyLoadLogo)
        Me.GroupPanel1.Controls.Add(PictureBox_Logo)
        Me.GroupPanel1.Controls.Add(LabelX56)
        Me.GroupPanel1.DisabledBackColor = System.Drawing.Color.Empty
        Me.GroupPanel1.Location = New System.Drawing.Point(530, 36)
        Me.GroupPanel1.Name = "GroupPanel1"
        Me.GroupPanel1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupPanel1.Size = New System.Drawing.Size(268, 194)
        '
        '
        '
        Me.GroupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GroupPanel1.Style.BackColorGradientAngle = 90
        Me.GroupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GroupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderBottomWidth = 1
        Me.GroupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GroupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderLeftWidth = 1
        Me.GroupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderRightWidth = 1
        Me.GroupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderTopWidth = 1
        Me.GroupPanel1.Style.CornerDiameter = 4
        Me.GroupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GroupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GroupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GroupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GroupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GroupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GroupPanel1.TabIndex = 16
        Me.GroupPanel1.Text = "Firmenlogo"
        '
        'Btn_CompanyDeleteLogo
        '
        Me.Btn_CompanyDeleteLogo.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_CompanyDeleteLogo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_CompanyDeleteLogo.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_CompanyDeleteLogo.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_CompanyDeleteLogo.Location = New System.Drawing.Point(234, 148)
        Me.Btn_CompanyDeleteLogo.Name = "Btn_CompanyDeleteLogo"
        Me.Btn_CompanyDeleteLogo.Size = New System.Drawing.Size(23, 23)
        Me.Btn_CompanyDeleteLogo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_CompanyDeleteLogo.TabIndex = 2
        '
        'Btn_CompanyLoadLogo
        '
        Me.Btn_CompanyLoadLogo.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_CompanyLoadLogo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_CompanyLoadLogo.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_CompanyLoadLogo.Image = CType(resources.GetObject("Btn_CompanyLoadLogo.Image"), System.Drawing.Image)
        Me.Btn_CompanyLoadLogo.Location = New System.Drawing.Point(5, 148)
        Me.Btn_CompanyLoadLogo.Name = "Btn_CompanyLoadLogo"
        Me.Btn_CompanyLoadLogo.Size = New System.Drawing.Size(23, 23)
        Me.Btn_CompanyLoadLogo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_CompanyLoadLogo.TabIndex = 0
        '
        'PictureBox_Logo
        '
        PictureBox_Logo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        PictureBox_Logo.BackColor = System.Drawing.Color.Transparent
        PictureBox_Logo.Image = Global.ProStruktura.My.Resources.Resources.Person_Undefined
        PictureBox_Logo.Location = New System.Drawing.Point(2, 2)
        PictureBox_Logo.Name = "PictureBox_Logo"
        PictureBox_Logo.Size = New System.Drawing.Size(258, 142)
        PictureBox_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        PictureBox_Logo.TabIndex = 0
        PictureBox_Logo.TabStop = False
        '
        'SuperTooltip1
        '
        Me.SuperTooltip1.DefaultTooltipSettings = New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Nothing, Nothing, DevComponents.DotNetBar.eTooltipColor.Gray)
        Me.SuperTooltip1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'Btn_SaveCompanyData
        '
        Btn_SaveCompanyData.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Btn_SaveCompanyData.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Btn_SaveCompanyData.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Btn_SaveCompanyData.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Btn_SaveCompanyData.Location = New System.Drawing.Point(535, 362)
        Btn_SaveCompanyData.Name = "Btn_SaveCompanyData"
        Btn_SaveCompanyData.Size = New System.Drawing.Size(258, 24)
        Btn_SaveCompanyData.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Btn_SaveCompanyData.TabIndex = 1
        Btn_SaveCompanyData.Text = "speichern"
        '
        'Btn_Close
        '
        Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Btn_Close.Location = New System.Drawing.Point(711, 4)
        Btn_Close.Name = "Btn_Close"
        Btn_Close.Size = New System.Drawing.Size(91, 23)
        Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Btn_Close.TabIndex = 15
        Btn_Close.Text = "schliessen"
        '
        'frmMDI_Customize
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(806, 394)
        Me.ControlBox = False
        Me.Controls.Add(Btn_SaveCompanyData)
        Me.Controls.Add(CircularProgress4)
        Me.Controls.Add(Me.GroupPanel1)
        Me.Controls.Add(Me.GroupPanel16)
        Me.Controls.Add(Btn_Close)
        Me.Controls.Add(Me.GroupPanel17)
        Me.Controls.Add(Lbl_HeadCustomize)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMDI_Customize"
        Me.ShowInTaskbar = False
        Me.Text = "Firmendaten"
        Me.GroupPanel16.ResumeLayout(False)
        Me.GroupPanel17.ResumeLayout(False)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupPanel1.ResumeLayout(False)
        CType(PictureBox_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupPanel16 As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Tb_Ci_CompanyName As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Ci_MailOffice As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Ci_City As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Cbb_CompanyCountry As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Tb_Ci_PostalCode As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Ci_Phone As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Ci_Street As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX79 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX80 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX81 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX82 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX83 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX84 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX56 As DevComponents.DotNetBar.LabelX
    Friend WithEvents PictureBox_Logo As PictureBox
    Friend WithEvents Btn_CompanyDeleteLogo As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_CompanyLoadLogo As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GroupPanel17 As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Editor2 As LiveSwitch.TextControl.Editor
    Friend WithEvents CircularProgress4 As DevComponents.DotNetBar.Controls.CircularProgress
    Friend WithEvents Btn_SaveCompanyData As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_HeadCustomize As DevComponents.DotNetBar.LabelX
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SuperValidator1 As DevComponents.DotNetBar.Validator.SuperValidator
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents RegularExpressionValidator1 As DevComponents.DotNetBar.Validator.RegularExpressionValidator
    Friend WithEvents RegularExpressionValidator2 As DevComponents.DotNetBar.Validator.RegularExpressionValidator
    Friend WithEvents GroupPanel1 As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents SuperTooltip1 As DevComponents.DotNetBar.SuperTooltip
End Class
