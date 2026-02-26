<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_Employees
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Employees))
        Me.TableLayoutPanel8 = New System.Windows.Forms.TableLayoutPanel()
        Me.Gp_EmployeeGroups = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Rlb_AdminEmployee_Groups = New ProStruktura.RadioListBox()
        Me.Gp_EmployeeOffice = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Lba_AdminEmployee_Offices = New DevComponents.DotNetBar.ListBoxAdv()
        Me.Gp_EmployeeRelation = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Rlb_AdminEmployee_Employment = New ProStruktura.RadioListBox()
        Me.GrpPan_EmployeePersonalData = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.LabelX19 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_FullName = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_EmailPrivate = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_PhoneWork = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_PhoneMobile2 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Firstname = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX73 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Surename = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_EmailWork = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX72 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX71 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_PhoneMobile1 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX74 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_PhonePrivate = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.PanelEx2 = New DevComponents.DotNetBar.PanelEx()
        Me.CircularProgress1 = New DevComponents.DotNetBar.Controls.CircularProgress()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Btn_EmployeeLoadPicture = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_EmployeeDeletePicture = New DevComponents.DotNetBar.ButtonX()
        Me.SwBtn_EmployeeActive = New DevComponents.DotNetBar.Controls.SwitchButton()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_SaveEmployeeData = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_SelectEmployee = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.SuperValidator1 = New DevComponents.DotNetBar.Validator.SuperValidator()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.SuperValidator2 = New DevComponents.DotNetBar.Validator.SuperValidator()
        Me.RegularExpressionValidator1 = New DevComponents.DotNetBar.Validator.RegularExpressionValidator()
        Me.RegularExpressionValidator2 = New DevComponents.DotNetBar.Validator.RegularExpressionValidator()
        Me.ErrorProvider2 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Highlighter2 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.SuperTooltip1 = New DevComponents.DotNetBar.SuperTooltip()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DeleteEmployee = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_NewEmployee = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel8.SuspendLayout()
        Me.Gp_EmployeeGroups.SuspendLayout()
        Me.Gp_EmployeeOffice.SuspendLayout()
        Me.Gp_EmployeeRelation.SuspendLayout()
        Me.GrpPan_EmployeePersonalData.SuspendLayout()
        Me.PanelEx2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel8
        '
        Me.TableLayoutPanel8.ColumnCount = 3
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel8.Controls.Add(Me.Gp_EmployeeGroups, 0, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.Gp_EmployeeOffice, 1, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.Gp_EmployeeRelation, 2, 0)
        Me.TableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel8.Location = New System.Drawing.Point(5, 166)
        Me.TableLayoutPanel8.Name = "TableLayoutPanel8"
        Me.TableLayoutPanel8.Padding = New System.Windows.Forms.Padding(5)
        Me.TableLayoutPanel8.RowCount = 1
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 211.0!))
        Me.TableLayoutPanel8.Size = New System.Drawing.Size(640, 221)
        Me.TableLayoutPanel8.TabIndex = 23
        '
        'Gp_EmployeeGroups
        '
        Me.Gp_EmployeeGroups.BackColor = System.Drawing.Color.Transparent
        Me.Gp_EmployeeGroups.CanvasColor = System.Drawing.SystemColors.Control
        Me.Gp_EmployeeGroups.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Gp_EmployeeGroups.Controls.Add(Me.Rlb_AdminEmployee_Groups)
        Me.Gp_EmployeeGroups.DisabledBackColor = System.Drawing.Color.Empty
        Me.Gp_EmployeeGroups.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Gp_EmployeeGroups.Location = New System.Drawing.Point(8, 8)
        Me.Gp_EmployeeGroups.Name = "Gp_EmployeeGroups"
        Me.Gp_EmployeeGroups.Padding = New System.Windows.Forms.Padding(5)
        Me.Gp_EmployeeGroups.Size = New System.Drawing.Size(203, 205)
        '
        '
        '
        Me.Gp_EmployeeGroups.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Gp_EmployeeGroups.Style.BackColorGradientAngle = 90
        Me.Gp_EmployeeGroups.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Gp_EmployeeGroups.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeGroups.Style.BorderBottomWidth = 1
        Me.Gp_EmployeeGroups.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Gp_EmployeeGroups.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeGroups.Style.BorderLeftWidth = 1
        Me.Gp_EmployeeGroups.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeGroups.Style.BorderRightWidth = 1
        Me.Gp_EmployeeGroups.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeGroups.Style.BorderTopWidth = 1
        Me.Gp_EmployeeGroups.Style.CornerDiameter = 4
        Me.Gp_EmployeeGroups.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Gp_EmployeeGroups.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Gp_EmployeeGroups.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Gp_EmployeeGroups.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Gp_EmployeeGroups.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Gp_EmployeeGroups.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Gp_EmployeeGroups.TabIndex = 2
        Me.Gp_EmployeeGroups.Text = "Mitarbeitergruppen"
        '
        'Rlb_AdminEmployee_Groups
        '
        Me.Rlb_AdminEmployee_Groups.BackColor = System.Drawing.SystemColors.Window
        Me.Rlb_AdminEmployee_Groups.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Rlb_AdminEmployee_Groups.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Rlb_AdminEmployee_Groups.FormattingEnabled = True
        Me.Rlb_AdminEmployee_Groups.IntegralHeight = False
        Me.Rlb_AdminEmployee_Groups.Items.AddRange(New Object() {"Test 1", "Test 2", "Test 3", "Test 4"})
        Me.Rlb_AdminEmployee_Groups.Location = New System.Drawing.Point(5, 5)
        Me.Rlb_AdminEmployee_Groups.Name = "Rlb_AdminEmployee_Groups"
        Me.Rlb_AdminEmployee_Groups.Size = New System.Drawing.Size(187, 174)
        Me.Rlb_AdminEmployee_Groups.TabIndex = 0
        '
        'Gp_EmployeeOffice
        '
        Me.Gp_EmployeeOffice.BackColor = System.Drawing.Color.Transparent
        Me.Gp_EmployeeOffice.CanvasColor = System.Drawing.SystemColors.Control
        Me.Gp_EmployeeOffice.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Gp_EmployeeOffice.Controls.Add(Me.Lba_AdminEmployee_Offices)
        Me.Gp_EmployeeOffice.DisabledBackColor = System.Drawing.Color.Empty
        Me.Gp_EmployeeOffice.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Gp_EmployeeOffice.Location = New System.Drawing.Point(217, 8)
        Me.Gp_EmployeeOffice.Name = "Gp_EmployeeOffice"
        Me.Gp_EmployeeOffice.Padding = New System.Windows.Forms.Padding(5)
        Me.Gp_EmployeeOffice.Size = New System.Drawing.Size(204, 205)
        '
        '
        '
        Me.Gp_EmployeeOffice.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Gp_EmployeeOffice.Style.BackColorGradientAngle = 90
        Me.Gp_EmployeeOffice.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Gp_EmployeeOffice.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeOffice.Style.BorderBottomWidth = 1
        Me.Gp_EmployeeOffice.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Gp_EmployeeOffice.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeOffice.Style.BorderLeftWidth = 1
        Me.Gp_EmployeeOffice.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeOffice.Style.BorderRightWidth = 1
        Me.Gp_EmployeeOffice.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeOffice.Style.BorderTopWidth = 1
        Me.Gp_EmployeeOffice.Style.CornerDiameter = 4
        Me.Gp_EmployeeOffice.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Gp_EmployeeOffice.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Gp_EmployeeOffice.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Gp_EmployeeOffice.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Gp_EmployeeOffice.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Gp_EmployeeOffice.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Gp_EmployeeOffice.TabIndex = 3
        Me.Gp_EmployeeOffice.Text = "Niederlassungen"
        '
        'Lba_AdminEmployee_Offices
        '
        Me.Lba_AdminEmployee_Offices.AutoScroll = True
        Me.Lba_AdminEmployee_Offices.BackColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(221, Byte), Integer), CType(CType(238, Byte), Integer))
        '
        '
        '
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.Class = "ListBoxAdv"
        Me.Lba_AdminEmployee_Offices.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lba_AdminEmployee_Offices.CheckBoxesVisible = True
        Me.Lba_AdminEmployee_Offices.CheckStateMember = Nothing
        Me.Lba_AdminEmployee_Offices.ContainerControlProcessDialogKey = True
        Me.Lba_AdminEmployee_Offices.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lba_AdminEmployee_Offices.DragDropSupport = True
        Me.Lba_AdminEmployee_Offices.Items.Add("Niederlassung 1")
        Me.Lba_AdminEmployee_Offices.Items.Add("Niederlassung 2")
        Me.Lba_AdminEmployee_Offices.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.Lba_AdminEmployee_Offices.Location = New System.Drawing.Point(5, 5)
        Me.Lba_AdminEmployee_Offices.Name = "Lba_AdminEmployee_Offices"
        Me.Lba_AdminEmployee_Offices.SelectionMode = DevComponents.DotNetBar.eSelectionMode.MultiExtended
        Me.Lba_AdminEmployee_Offices.Size = New System.Drawing.Size(188, 174)
        Me.Lba_AdminEmployee_Offices.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lba_AdminEmployee_Offices.TabIndex = 0
        Me.Lba_AdminEmployee_Offices.Text = "ListBoxAdv3"
        '
        'Gp_EmployeeRelation
        '
        Me.Gp_EmployeeRelation.BackColor = System.Drawing.Color.Transparent
        Me.Gp_EmployeeRelation.CanvasColor = System.Drawing.SystemColors.Control
        Me.Gp_EmployeeRelation.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Gp_EmployeeRelation.Controls.Add(Me.Rlb_AdminEmployee_Employment)
        Me.Gp_EmployeeRelation.DisabledBackColor = System.Drawing.Color.Empty
        Me.Gp_EmployeeRelation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Gp_EmployeeRelation.Location = New System.Drawing.Point(427, 8)
        Me.Gp_EmployeeRelation.Name = "Gp_EmployeeRelation"
        Me.Gp_EmployeeRelation.Padding = New System.Windows.Forms.Padding(5)
        Me.Gp_EmployeeRelation.Size = New System.Drawing.Size(205, 205)
        '
        '
        '
        Me.Gp_EmployeeRelation.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Gp_EmployeeRelation.Style.BackColorGradientAngle = 90
        Me.Gp_EmployeeRelation.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Gp_EmployeeRelation.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeRelation.Style.BorderBottomWidth = 1
        Me.Gp_EmployeeRelation.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Gp_EmployeeRelation.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeRelation.Style.BorderLeftWidth = 1
        Me.Gp_EmployeeRelation.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeRelation.Style.BorderRightWidth = 1
        Me.Gp_EmployeeRelation.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_EmployeeRelation.Style.BorderTopWidth = 1
        Me.Gp_EmployeeRelation.Style.CornerDiameter = 4
        Me.Gp_EmployeeRelation.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Gp_EmployeeRelation.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Gp_EmployeeRelation.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Gp_EmployeeRelation.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Gp_EmployeeRelation.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Gp_EmployeeRelation.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Gp_EmployeeRelation.TabIndex = 4
        Me.Gp_EmployeeRelation.Text = "Beschäftigungsverhältnis"
        '
        'Rlb_AdminEmployee_Employment
        '
        Me.Rlb_AdminEmployee_Employment.BackColor = System.Drawing.SystemColors.Window
        Me.Rlb_AdminEmployee_Employment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Rlb_AdminEmployee_Employment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Rlb_AdminEmployee_Employment.FormattingEnabled = True
        Me.Rlb_AdminEmployee_Employment.IntegralHeight = False
        Me.Rlb_AdminEmployee_Employment.Items.AddRange(New Object() {"Test 1", "Test 2", "Test 3", "Test 4"})
        Me.Rlb_AdminEmployee_Employment.Location = New System.Drawing.Point(5, 5)
        Me.Rlb_AdminEmployee_Employment.Name = "Rlb_AdminEmployee_Employment"
        Me.Rlb_AdminEmployee_Employment.Size = New System.Drawing.Size(189, 174)
        Me.Rlb_AdminEmployee_Employment.TabIndex = 0
        '
        'GrpPan_EmployeePersonalData
        '
        Me.GrpPan_EmployeePersonalData.BackColor = System.Drawing.Color.Transparent
        Me.GrpPan_EmployeePersonalData.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpPan_EmployeePersonalData.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.LabelX19)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_FullName)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_EmailPrivate)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_PhoneWork)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_PhoneMobile2)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_Firstname)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.LabelX73)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_Surename)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_EmailWork)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.LabelX72)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.LabelX71)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_PhoneMobile1)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.LabelX74)
        Me.GrpPan_EmployeePersonalData.Controls.Add(Me.Tb_PhonePrivate)
        Me.GrpPan_EmployeePersonalData.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpPan_EmployeePersonalData.Dock = System.Windows.Forms.DockStyle.Top
        Me.GrpPan_EmployeePersonalData.Location = New System.Drawing.Point(5, 30)
        Me.GrpPan_EmployeePersonalData.Name = "GrpPan_EmployeePersonalData"
        Me.GrpPan_EmployeePersonalData.Size = New System.Drawing.Size(640, 136)
        '
        '
        '
        Me.GrpPan_EmployeePersonalData.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpPan_EmployeePersonalData.Style.BackColorGradientAngle = 90
        Me.GrpPan_EmployeePersonalData.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpPan_EmployeePersonalData.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_EmployeePersonalData.Style.BorderBottomWidth = 1
        Me.GrpPan_EmployeePersonalData.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpPan_EmployeePersonalData.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_EmployeePersonalData.Style.BorderLeftWidth = 1
        Me.GrpPan_EmployeePersonalData.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_EmployeePersonalData.Style.BorderRightWidth = 1
        Me.GrpPan_EmployeePersonalData.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_EmployeePersonalData.Style.BorderTopWidth = 1
        Me.GrpPan_EmployeePersonalData.Style.CornerDiameter = 4
        Me.GrpPan_EmployeePersonalData.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpPan_EmployeePersonalData.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpPan_EmployeePersonalData.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpPan_EmployeePersonalData.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpPan_EmployeePersonalData.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpPan_EmployeePersonalData.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpPan_EmployeePersonalData.TabIndex = 17
        Me.GrpPan_EmployeePersonalData.Text = "persönliche Daten"
        '
        'LabelX19
        '
        Me.LabelX19.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX19.ForeColor = System.Drawing.Color.Red
        Me.LabelX19.Location = New System.Drawing.Point(1, 3)
        Me.LabelX19.Name = "LabelX19"
        Me.LabelX19.Size = New System.Drawing.Size(116, 20)
        Me.LabelX19.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX19.TabIndex = 0
        Me.LabelX19.Text = "Nachname / Vorname:"
        Me.LabelX19.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_FullName
        '
        Me.Tb_FullName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_FullName.AutoSelectAll = True
        '
        '
        '
        Me.Tb_FullName.Border.Class = "TextBoxBorder"
        Me.Tb_FullName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_FullName.Location = New System.Drawing.Point(119, 25)
        Me.Tb_FullName.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_FullName.Name = "Tb_FullName"
        Me.Tb_FullName.PreventEnterBeep = True
        Me.Tb_FullName.Size = New System.Drawing.Size(510, 20)
        Me.Tb_FullName.TabIndex = 4
        Me.Tb_FullName.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_FullName.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Tb_FullName.WatermarkText = "Name"
        '
        'Tb_EmailPrivate
        '
        Me.Tb_EmailPrivate.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.Tb_EmailPrivate.Border.Class = "TextBoxBorder"
        Me.Tb_EmailPrivate.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_EmailPrivate.Location = New System.Drawing.Point(364, 91)
        Me.Tb_EmailPrivate.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_EmailPrivate.Name = "Tb_EmailPrivate"
        Me.Tb_EmailPrivate.PreventEnterBeep = True
        Me.Tb_EmailPrivate.Size = New System.Drawing.Size(265, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_EmailPrivate, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Emailadresse, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_EmailPrivate.TabIndex = 13
        Me.SuperValidator2.SetValidator1(Me.Tb_EmailPrivate, Me.RegularExpressionValidator1)
        Me.Tb_EmailPrivate.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_EmailPrivate.WatermarkText = "Emailadresse privat"
        '
        'Tb_PhoneWork
        '
        Me.Tb_PhoneWork.AutoSelectAll = True
        '
        '
        '
        Me.Tb_PhoneWork.Border.Class = "TextBoxBorder"
        Me.Tb_PhoneWork.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_PhoneWork.Location = New System.Drawing.Point(119, 47)
        Me.Tb_PhoneWork.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_PhoneWork.Name = "Tb_PhoneWork"
        Me.Tb_PhoneWork.PreventEnterBeep = True
        Me.Tb_PhoneWork.Size = New System.Drawing.Size(242, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_PhoneWork, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Telefonnummer, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_PhoneWork.TabIndex = 6
        Me.SuperValidator2.SetValidator1(Me.Tb_PhoneWork, Me.RegularExpressionValidator2)
        Me.Tb_PhoneWork.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_PhoneWork.WatermarkText = "Telefonnummer. gesch."
        '
        'Tb_PhoneMobile2
        '
        Me.Tb_PhoneMobile2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_PhoneMobile2.AutoSelectAll = True
        '
        '
        '
        Me.Tb_PhoneMobile2.Border.Class = "TextBoxBorder"
        Me.Tb_PhoneMobile2.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_PhoneMobile2.Location = New System.Drawing.Point(364, 69)
        Me.Tb_PhoneMobile2.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_PhoneMobile2.Name = "Tb_PhoneMobile2"
        Me.Tb_PhoneMobile2.PreventEnterBeep = True
        Me.Tb_PhoneMobile2.Size = New System.Drawing.Size(265, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_PhoneMobile2, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Telefonnummer, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_PhoneMobile2.TabIndex = 10
        Me.SuperValidator2.SetValidator1(Me.Tb_PhoneMobile2, Me.RegularExpressionValidator2)
        Me.Tb_PhoneMobile2.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_PhoneMobile2.WatermarkText = "Telefonnummer Mobil"
        '
        'Tb_Firstname
        '
        Me.Tb_Firstname.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_Firstname.AutoSelectAll = True
        '
        '
        '
        Me.Tb_Firstname.Border.Class = "TextBoxBorder"
        Me.Tb_Firstname.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Firstname.Location = New System.Drawing.Point(364, 3)
        Me.Tb_Firstname.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_Firstname.Name = "Tb_Firstname"
        Me.Tb_Firstname.PreventEnterBeep = True
        Me.Tb_Firstname.Size = New System.Drawing.Size(265, 20)
        Me.Tb_Firstname.TabIndex = 2
        Me.Tb_Firstname.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_Firstname.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Tb_Firstname.WatermarkText = "Vorname"
        '
        'LabelX73
        '
        Me.LabelX73.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX73.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX73.Location = New System.Drawing.Point(1, 91)
        Me.LabelX73.Name = "LabelX73"
        Me.LabelX73.Size = New System.Drawing.Size(116, 20)
        Me.LabelX73.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX73.TabIndex = 11
        Me.LabelX73.Text = "Email gesch./privat:"
        Me.LabelX73.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Surename
        '
        Me.Tb_Surename.AutoSelectAll = True
        '
        '
        '
        Me.Tb_Surename.Border.Class = "TextBoxBorder"
        Me.Tb_Surename.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Surename.Location = New System.Drawing.Point(119, 3)
        Me.Tb_Surename.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_Surename.Name = "Tb_Surename"
        Me.Tb_Surename.PreventEnterBeep = True
        Me.Tb_Surename.Size = New System.Drawing.Size(242, 20)
        Me.Tb_Surename.TabIndex = 1
        Me.Tb_Surename.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_Surename.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Tb_Surename.WatermarkText = "Nachname"
        '
        'Tb_EmailWork
        '
        Me.Tb_EmailWork.AutoSelectAll = True
        '
        '
        '
        Me.Tb_EmailWork.Border.Class = "TextBoxBorder"
        Me.Tb_EmailWork.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_EmailWork.Location = New System.Drawing.Point(119, 91)
        Me.Tb_EmailWork.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_EmailWork.Name = "Tb_EmailWork"
        Me.Tb_EmailWork.PreventEnterBeep = True
        Me.Tb_EmailWork.Size = New System.Drawing.Size(242, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_EmailWork, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Emailadresse, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_EmailWork.TabIndex = 12
        Me.SuperValidator2.SetValidator1(Me.Tb_EmailWork, Me.RegularExpressionValidator1)
        Me.Tb_EmailWork.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_EmailWork.WatermarkText = "Emailadresse geschäftlich"
        '
        'LabelX72
        '
        Me.LabelX72.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX72.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX72.Location = New System.Drawing.Point(1, 69)
        Me.LabelX72.Name = "LabelX72"
        Me.LabelX72.Size = New System.Drawing.Size(116, 20)
        Me.LabelX72.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX72.TabIndex = 8
        Me.LabelX72.Text = "Telefon privat / Mobil:"
        Me.LabelX72.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX71
        '
        Me.LabelX71.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX71.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX71.ForeColor = System.Drawing.Color.Red
        Me.LabelX71.Location = New System.Drawing.Point(1, 25)
        Me.LabelX71.Name = "LabelX71"
        Me.LabelX71.Size = New System.Drawing.Size(116, 20)
        Me.LabelX71.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX71.TabIndex = 3
        Me.LabelX71.Text = "vollständiger Name:"
        Me.LabelX71.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_PhoneMobile1
        '
        Me.Tb_PhoneMobile1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tb_PhoneMobile1.AutoSelectAll = True
        '
        '
        '
        Me.Tb_PhoneMobile1.Border.Class = "TextBoxBorder"
        Me.Tb_PhoneMobile1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_PhoneMobile1.Location = New System.Drawing.Point(364, 47)
        Me.Tb_PhoneMobile1.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_PhoneMobile1.Name = "Tb_PhoneMobile1"
        Me.Tb_PhoneMobile1.PreventEnterBeep = True
        Me.Tb_PhoneMobile1.Size = New System.Drawing.Size(265, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_PhoneMobile1, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Telefonnummer, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_PhoneMobile1.TabIndex = 7
        Me.SuperValidator2.SetValidator1(Me.Tb_PhoneMobile1, Me.RegularExpressionValidator2)
        Me.Tb_PhoneMobile1.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_PhoneMobile1.WatermarkText = "Telefonnummer Mobil"
        '
        'LabelX74
        '
        Me.LabelX74.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX74.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX74.Location = New System.Drawing.Point(1, 47)
        Me.LabelX74.Name = "LabelX74"
        Me.LabelX74.Size = New System.Drawing.Size(116, 20)
        Me.LabelX74.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX74.TabIndex = 5
        Me.LabelX74.Text = "Telefon gesch. / Mobil:"
        Me.LabelX74.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_PhonePrivate
        '
        Me.Tb_PhonePrivate.AutoSelectAll = True
        '
        '
        '
        Me.Tb_PhonePrivate.Border.Class = "TextBoxBorder"
        Me.Tb_PhonePrivate.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_PhonePrivate.Location = New System.Drawing.Point(119, 69)
        Me.Tb_PhonePrivate.Margin = New System.Windows.Forms.Padding(0)
        Me.Tb_PhonePrivate.Name = "Tb_PhonePrivate"
        Me.Tb_PhonePrivate.PreventEnterBeep = True
        Me.Tb_PhonePrivate.Size = New System.Drawing.Size(242, 20)
        Me.SuperTooltip1.SetSuperTooltip(Me.Tb_PhonePrivate, New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Global.ProStruktura.My.Resources.Resources.Tooltip_Telefonnummer, Nothing, DevComponents.DotNetBar.eTooltipColor.Yellow, False, False, New System.Drawing.Size(0, 0)))
        Me.Tb_PhonePrivate.TabIndex = 9
        Me.SuperValidator2.SetValidator1(Me.Tb_PhonePrivate, Me.RegularExpressionValidator2)
        Me.Tb_PhonePrivate.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_PhonePrivate.WatermarkText = "Telefonnummer privat"
        '
        'PanelEx2
        '
        Me.PanelEx2.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanelEx2.Controls.Add(Me.CircularProgress1)
        Me.PanelEx2.Controls.Add(Me.Panel4)
        Me.PanelEx2.Controls.Add(Me.SwBtn_EmployeeActive)
        Me.PanelEx2.Controls.Add(Me.LabelX1)
        Me.PanelEx2.Controls.Add(Me.Btn_SaveEmployeeData)
        Me.PanelEx2.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanelEx2.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelEx2.Location = New System.Drawing.Point(645, 30)
        Me.PanelEx2.Name = "PanelEx2"
        Me.PanelEx2.Padding = New System.Windows.Forms.Padding(5, 9, 5, 8)
        Me.PanelEx2.Size = New System.Drawing.Size(182, 357)
        Me.PanelEx2.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.PanelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine
        Me.PanelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanelEx2.Style.GradientAngle = 90
        Me.PanelEx2.TabIndex = 22
        '
        'CircularProgress1
        '
        '
        '
        '
        Me.CircularProgress1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CircularProgress1.Dock = System.Windows.Forms.DockStyle.Top
        Me.CircularProgress1.Location = New System.Drawing.Point(5, 187)
        Me.CircularProgress1.Name = "CircularProgress1"
        Me.CircularProgress1.ProgressColor = System.Drawing.Color.DarkBlue
        Me.CircularProgress1.Size = New System.Drawing.Size(172, 78)
        Me.CircularProgress1.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP
        Me.CircularProgress1.TabIndex = 5
        Me.CircularProgress1.Visible = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.PictureBox2)
        Me.Panel4.Controls.Add(Me.Btn_EmployeeLoadPicture)
        Me.Panel4.Controls.Add(Me.Btn_EmployeeDeletePicture)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(5, 9)
        Me.Panel4.MaximumSize = New System.Drawing.Size(171, 178)
        Me.Panel4.MinimumSize = New System.Drawing.Size(171, 178)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(171, 178)
        Me.Panel4.TabIndex = 1
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.PictureBox2.Image = Global.ProStruktura.My.Resources.Resources.Person_Undefined
        Me.PictureBox2.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(171, 147)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 11
        Me.PictureBox2.TabStop = False
        '
        'Btn_EmployeeLoadPicture
        '
        Me.Btn_EmployeeLoadPicture.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_EmployeeLoadPicture.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_EmployeeLoadPicture.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_EmployeeLoadPicture.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_EmployeeLoadPicture.Location = New System.Drawing.Point(1, 154)
        Me.Btn_EmployeeLoadPicture.Name = "Btn_EmployeeLoadPicture"
        Me.Btn_EmployeeLoadPicture.Size = New System.Drawing.Size(23, 23)
        Me.Btn_EmployeeLoadPicture.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_EmployeeLoadPicture.TabIndex = 0
        '
        'Btn_EmployeeDeletePicture
        '
        Me.Btn_EmployeeDeletePicture.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_EmployeeDeletePicture.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_EmployeeDeletePicture.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_EmployeeDeletePicture.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_EmployeeDeletePicture.Location = New System.Drawing.Point(147, 154)
        Me.Btn_EmployeeDeletePicture.Name = "Btn_EmployeeDeletePicture"
        Me.Btn_EmployeeDeletePicture.Size = New System.Drawing.Size(23, 23)
        Me.Btn_EmployeeDeletePicture.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_EmployeeDeletePicture.TabIndex = 1
        '
        'SwBtn_EmployeeActive
        '
        '
        '
        '
        Me.SwBtn_EmployeeActive.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.SwBtn_EmployeeActive.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.SwBtn_EmployeeActive.Location = New System.Drawing.Point(5, 287)
        Me.SwBtn_EmployeeActive.Name = "SwBtn_EmployeeActive"
        Me.SwBtn_EmployeeActive.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SwBtn_EmployeeActive.OffText = "Mitarbeiter inaktiv"
        Me.SwBtn_EmployeeActive.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SwBtn_EmployeeActive.OnText = "Mitarbeiter aktiv"
        Me.SwBtn_EmployeeActive.Size = New System.Drawing.Size(172, 24)
        Me.SwBtn_EmployeeActive.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.SwBtn_EmployeeActive.SwitchClickTogglesValue = True
        Me.SwBtn_EmployeeActive.TabIndex = 17
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LabelX1.ForeColor = System.Drawing.Color.Red
        Me.LabelX1.Location = New System.Drawing.Point(5, 311)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(172, 14)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 18
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Btn_SaveEmployeeData
        '
        Me.Btn_SaveEmployeeData.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveEmployeeData.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveEmployeeData.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Btn_SaveEmployeeData.Image = CType(resources.GetObject("Btn_SaveEmployeeData.Image"), System.Drawing.Image)
        Me.Btn_SaveEmployeeData.Location = New System.Drawing.Point(5, 325)
        Me.Btn_SaveEmployeeData.Name = "Btn_SaveEmployeeData"
        Me.Btn_SaveEmployeeData.Size = New System.Drawing.Size(172, 24)
        Me.Btn_SaveEmployeeData.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveEmployeeData.TabIndex = 6
        Me.Btn_SaveEmployeeData.Text = "Änderungen speichern"
        '
        'Cbb_SelectEmployee
        '
        Me.Cbb_SelectEmployee.DisplayMember = "Text"
        Me.Cbb_SelectEmployee.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_SelectEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_SelectEmployee.FormattingEnabled = True
        Me.Cbb_SelectEmployee.ItemHeight = 15
        Me.Cbb_SelectEmployee.Location = New System.Drawing.Point(9, 5)
        Me.Cbb_SelectEmployee.Name = "Cbb_SelectEmployee"
        Me.Cbb_SelectEmployee.Size = New System.Drawing.Size(153, 21)
        Me.Cbb_SelectEmployee.Sorted = True
        Me.Cbb_SelectEmployee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_SelectEmployee.TabIndex = 18
        Me.Cbb_SelectEmployee.WatermarkText = "Mitarbeiter auswählen"
        '
        'LabelX11
        '
        Me.LabelX11.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX11.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX11.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX11.Location = New System.Drawing.Point(5, 0)
        Me.LabelX11.Name = "LabelX11"
        Me.LabelX11.Size = New System.Drawing.Size(822, 30)
        Me.LabelX11.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX11.TabIndex = 19
        Me.LabelX11.Text = "Mitarbeiterverwaltung"
        Me.LabelX11.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'SuperValidator1
        '
        Me.SuperValidator1.ErrorProvider = Me.ErrorProvider1
        Me.SuperValidator1.Highlighter = Me.Highlighter1
        Me.SuperValidator1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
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
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'SuperValidator2
        '
        Me.SuperValidator2.ContainerControl = Me
        Me.SuperValidator2.ErrorProvider = Me.ErrorProvider2
        Me.SuperValidator2.Highlighter = Me.Highlighter2
        Me.SuperValidator2.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.SuperValidator2.ValidationType = DevComponents.DotNetBar.Validator.eValidationType.ValidatingEventPerControl
        '
        'RegularExpressionValidator1
        '
        Me.RegularExpressionValidator1.EmptyValueIsValid = True
        Me.RegularExpressionValidator1.ErrorMessage = "Your error message here."
        Me.RegularExpressionValidator1.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RegularExpressionValidator1.ValidationExpression = "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9" &
    "})$"
        '
        'RegularExpressionValidator2
        '
        Me.RegularExpressionValidator2.EmptyValueIsValid = True
        Me.RegularExpressionValidator2.ErrorMessage = "Your error message here."
        Me.RegularExpressionValidator2.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RegularExpressionValidator2.ValidationExpression = "[+]{1}[0-9]{1,4} {1}[0-9]{1,5} {1}[-\s\./0-9- ]*"
        '
        'ErrorProvider2
        '
        Me.ErrorProvider2.ContainerControl = Me
        Me.ErrorProvider2.Icon = CType(resources.GetObject("ErrorProvider2.Icon"), System.Drawing.Icon)
        '
        'Highlighter2
        '
        Me.Highlighter2.ContainerControl = Me
        Me.Highlighter2.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'SuperTooltip1
        '
        Me.SuperTooltip1.DefaultTooltipSettings = New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Nothing, Nothing, DevComponents.DotNetBar.eTooltipColor.Gray)
        Me.SuperTooltip1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(732, 5)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 27
        Me.Btn_Close.Text = "schliessen"
        '
        'Btn_DeleteEmployee
        '
        Me.Btn_DeleteEmployee.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DeleteEmployee.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DeleteEmployee.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_DeleteEmployee.Location = New System.Drawing.Point(196, 5)
        Me.Btn_DeleteEmployee.Name = "Btn_DeleteEmployee"
        Me.Btn_DeleteEmployee.Size = New System.Drawing.Size(23, 20)
        Me.Btn_DeleteEmployee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DeleteEmployee.TabIndex = 21
        '
        'Btn_NewEmployee
        '
        Me.Btn_NewEmployee.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_NewEmployee.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_NewEmployee.Image = Global.ProStruktura.My.Resources.Resources.ico_new
        Me.Btn_NewEmployee.Location = New System.Drawing.Point(167, 5)
        Me.Btn_NewEmployee.Name = "Btn_NewEmployee"
        Me.Btn_NewEmployee.Size = New System.Drawing.Size(23, 20)
        Me.Btn_NewEmployee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_NewEmployee.TabIndex = 20
        '
        'frmMDI_Employees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(832, 387)
        Me.ControlBox = False
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.Btn_DeleteEmployee)
        Me.Controls.Add(Me.Btn_NewEmployee)
        Me.Controls.Add(Me.TableLayoutPanel8)
        Me.Controls.Add(Me.GrpPan_EmployeePersonalData)
        Me.Controls.Add(Me.PanelEx2)
        Me.Controls.Add(Me.Cbb_SelectEmployee)
        Me.Controls.Add(Me.LabelX11)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMDI_Employees"
        Me.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.ShowInTaskbar = False
        Me.Text = "Mitarbeiterverwaltung"
        Me.TableLayoutPanel8.ResumeLayout(False)
        Me.Gp_EmployeeGroups.ResumeLayout(False)
        Me.Gp_EmployeeOffice.ResumeLayout(False)
        Me.Gp_EmployeeRelation.ResumeLayout(False)
        Me.GrpPan_EmployeePersonalData.ResumeLayout(False)
        Me.PanelEx2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Btn_DeleteEmployee As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_NewEmployee As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents Gp_EmployeeGroups As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Rlb_AdminEmployee_Groups As RadioListBox
    Friend WithEvents Gp_EmployeeOffice As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Lba_AdminEmployee_Offices As DevComponents.DotNetBar.ListBoxAdv
    Friend WithEvents Gp_EmployeeRelation As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Rlb_AdminEmployee_Employment As RadioListBox
    Friend WithEvents GrpPan_EmployeePersonalData As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents LabelX19 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_FullName As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_EmailPrivate As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_PhoneWork As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_PhoneMobile2 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Firstname As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX73 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Surename As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_EmailWork As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX72 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX71 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_PhoneMobile1 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX74 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_PhonePrivate As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents PanelEx2 As DevComponents.DotNetBar.PanelEx
    Friend WithEvents CircularProgress1 As DevComponents.DotNetBar.Controls.CircularProgress
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Btn_EmployeeLoadPicture As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_EmployeeDeletePicture As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SwBtn_EmployeeActive As DevComponents.DotNetBar.Controls.SwitchButton
    Friend WithEvents Btn_SaveEmployeeData As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Cbb_SelectEmployee As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SuperValidator1 As DevComponents.DotNetBar.Validator.SuperValidator
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents SuperValidator2 As DevComponents.DotNetBar.Validator.SuperValidator
    Friend WithEvents ErrorProvider2 As ErrorProvider
    Friend WithEvents Highlighter2 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents RegularExpressionValidator1 As DevComponents.DotNetBar.Validator.RegularExpressionValidator
    Friend WithEvents RegularExpressionValidator2 As DevComponents.DotNetBar.Validator.RegularExpressionValidator
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SuperTooltip1 As DevComponents.DotNetBar.SuperTooltip
End Class
