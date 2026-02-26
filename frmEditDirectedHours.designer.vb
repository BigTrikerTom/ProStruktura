<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Friend Class frmEditDirectedHours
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditDirectedHours))
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_Employee = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Tb_Qualification = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput_KW = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.Tb_CalendarWeek = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_HourlyAddition = New DevComponents.Editors.DoubleInput()
        Me.Tb_PercentAddition = New DevComponents.Editors.DoubleInput()
        Me.Tb_Comment = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Monday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Tuesday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Wednesday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Thursday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Friday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Saturday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_Sunday = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_Sum_WeekTotal = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX27 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SaveClose = New DevComponents.DotNetBar.ButtonX()
        Me.Lbl_Mo_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Mo_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Mo_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Di_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Di_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Di_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Mi_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Mi_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Mi_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Do_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Do_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Do_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Fr_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Fr_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Fr_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Sa_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Sa_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Sa_3 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_So_1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_So_2 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_So_3 = New DevComponents.DotNetBar.LabelX()
        Me.Gp_Weekend = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_DelSo2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelSo1 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelSa2 = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_So_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Btn_DelSa1 = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_So_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_So_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_So_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Sa_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Sa_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Sa_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Sa_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Gp_Weekdays = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_DelFr2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelFr1 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelDo2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelDo1 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelMi2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelMi1 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelDi2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelDi1 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelMon2 = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DelMon1 = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_Fr_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Fr_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Fr_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Fr_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Do_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Do_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Do_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Do_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mi_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mi_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mi_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mi_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Di_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Di_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Di_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Di_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mo_4 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mo_3 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mo_2 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_Mo_1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_HourDef = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.RangeValidator1 = New DevComponents.DotNetBar.Validator.RangeValidator()
        Me.RangeValidator2 = New DevComponents.DotNetBar.Validator.RangeValidator()
        Me.RequiredFieldValidator1 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator2 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator3 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.RequiredFieldValidator4 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SuperTooltip1 = New DevComponents.DotNetBar.SuperTooltip()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Lbl_Info = New DevComponents.DotNetBar.LabelItem()
        CType(Me.DateTimeInput_KW,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Tb_HourlyAddition,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Tb_PercentAddition,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Gp_Weekend.SuspendLayout
        Me.Gp_Weekdays.SuspendLayout
        Me.Panel1.SuspendLayout
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.ForeColor = System.Drawing.Color.Red
        Me.LabelX1.Location = New System.Drawing.Point(4, 8)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(87, 20)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material
        Me.LabelX1.SymbolSize = 18!
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Mitarbeiter:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Cbb_Employee
        '
        Me.Cbb_Employee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Employee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_Employee.DisplayMember = "Text"
        Me.Cbb_Employee.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Employee.FormattingEnabled = true
        Me.Cbb_Employee.ItemHeight = 15
        Me.Cbb_Employee.Location = New System.Drawing.Point(93, 8)
        Me.Cbb_Employee.Name = "Cbb_Employee"
        Me.Cbb_Employee.Size = New System.Drawing.Size(168, 21)
        Me.Cbb_Employee.Sorted = true
        Me.Cbb_Employee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Employee.TabIndex = 1
        Me.Cbb_Employee.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Cbb_Employee.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Cbb_Employee.WatermarkText = "Mitarbeiter auswählen"
        '
        'Tb_Qualification
        '
        '
        '
        '
        Me.Tb_Qualification.Border.Class = "TextBoxBorder"
        Me.Tb_Qualification.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Qualification.Location = New System.Drawing.Point(267, 8)
        Me.Tb_Qualification.Name = "Tb_Qualification"
        Me.Tb_Qualification.PreventEnterBeep = true
        Me.Tb_Qualification.ReadOnly = true
        Me.Tb_Qualification.Size = New System.Drawing.Size(24, 20)
        Me.Tb_Qualification.TabIndex = 2
        Me.Tb_Qualification.TabStop = false
        Me.Tb_Qualification.Text = "MI"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.ForeColor = System.Drawing.Color.Red
        Me.LabelX2.Location = New System.Drawing.Point(4, 32)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(87, 20)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 5
        Me.LabelX2.Text = "Kalenderwoche:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DateTimeInput_KW
        '
        '
        '
        '
        Me.DateTimeInput_KW.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput_KW.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_KW.ButtonCustom.Image = Global.ProStruktura.My.Resources.Resources.calendar_today
        Me.DateTimeInput_KW.ButtonCustom.Text = "heute"
        Me.DateTimeInput_KW.ButtonCustom.Visible = true
        Me.DateTimeInput_KW.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput_KW.ButtonDropDown.Visible = true
        Me.DateTimeInput_KW.CustomFormat = "dd.MM.yyyy"
        Me.DateTimeInput_KW.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput_KW.IsPopupCalendarOpen = false
        Me.DateTimeInput_KW.Location = New System.Drawing.Point(93, 32)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput_KW.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_KW.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput_KW.MonthCalendar.ClearButtonVisible = true
        Me.DateTimeInput_KW.MonthCalendar.Colors.AnnualMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_KW.MonthCalendar.Colors.AnnualMarker.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_KW.MonthCalendar.Colors.Today.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_KW.MonthCalendar.Colors.Today.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_KW.MonthCalendar.Colors.Today.IsBold = true
        Me.DateTimeInput_KW.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_KW.MonthCalendar.Colors.Weekend.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_KW.MonthCalendar.Colors.WeeklyMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_KW.MonthCalendar.Colors.WeeklyMarker.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput_KW.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_KW.MonthCalendar.DisplayMonth = New Date(2017, 11, 1, 0, 0, 0, 0)
        Me.DateTimeInput_KW.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput_KW.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput_KW.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_KW.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput_KW.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_KW.MonthCalendar.ShowWeekNumbers = true
        Me.DateTimeInput_KW.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput_KW.MonthCalendar.WeeklyMarkedDays = New System.DayOfWeek() {System.DayOfWeek.Saturday, System.DayOfWeek.Sunday}
        Me.DateTimeInput_KW.Name = "DateTimeInput_KW"
        Me.DateTimeInput_KW.Size = New System.Drawing.Size(138, 20)
        Me.DateTimeInput_KW.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput_KW.TabIndex = 6
        Me.DateTimeInput_KW.Value = New Date(2018, 9, 18, 0, 0, 0, 0)
        Me.DateTimeInput_KW.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.DateTimeInput_KW.WatermarkText = "Kalenderwoche"
        '
        'Tb_CalendarWeek
        '
        '
        '
        '
        Me.Tb_CalendarWeek.Border.Class = "TextBoxBorder"
        Me.Tb_CalendarWeek.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_CalendarWeek.Location = New System.Drawing.Point(232, 32)
        Me.Tb_CalendarWeek.Name = "Tb_CalendarWeek"
        Me.Tb_CalendarWeek.PreventEnterBeep = true
        Me.Tb_CalendarWeek.ReadOnly = true
        Me.Tb_CalendarWeek.Size = New System.Drawing.Size(59, 20)
        Me.Tb_CalendarWeek.TabIndex = 7
        Me.Tb_CalendarWeek.TabStop = false
        Me.Tb_CalendarWeek.Text = "2017-W22"
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Location = New System.Drawing.Point(304, 32)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(100, 20)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 8
        Me.LabelX3.Text = "Std. Zuschlag:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.Location = New System.Drawing.Point(527, 32)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(75, 20)
        Me.LabelX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX5.TabIndex = 10
        Me.LabelX5.Text = "Zuschlag in %:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Location = New System.Drawing.Point(295, 8)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(109, 20)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 3
        Me.LabelX6.Text = "AÜG/Sub Bemerkung"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_HourlyAddition
        '
        '
        '
        '
        Me.Tb_HourlyAddition.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Tb_HourlyAddition.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_HourlyAddition.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Tb_HourlyAddition.Increment = 1R
        Me.Tb_HourlyAddition.Location = New System.Drawing.Point(406, 32)
        Me.Tb_HourlyAddition.Name = "Tb_HourlyAddition"
        Me.Tb_HourlyAddition.ShowUpDown = true
        Me.Tb_HourlyAddition.Size = New System.Drawing.Size(52, 20)
        Me.Tb_HourlyAddition.TabIndex = 9
        '
        'Tb_PercentAddition
        '
        '
        '
        '
        Me.Tb_PercentAddition.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Tb_PercentAddition.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_PercentAddition.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Tb_PercentAddition.Increment = 1R
        Me.Tb_PercentAddition.Location = New System.Drawing.Point(603, 32)
        Me.Tb_PercentAddition.Name = "Tb_PercentAddition"
        Me.Tb_PercentAddition.ShowUpDown = true
        Me.Tb_PercentAddition.Size = New System.Drawing.Size(52, 20)
        Me.Tb_PercentAddition.TabIndex = 11
        '
        'Tb_Comment
        '
        '
        '
        '
        Me.Tb_Comment.Border.Class = "TextBoxBorder"
        Me.Tb_Comment.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Comment.Location = New System.Drawing.Point(406, 8)
        Me.Tb_Comment.Name = "Tb_Comment"
        Me.Tb_Comment.PreventEnterBeep = true
        Me.Tb_Comment.Size = New System.Drawing.Size(249, 20)
        Me.Tb_Comment.TabIndex = 4
        Me.Tb_Comment.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_Comment.WatermarkColor = System.Drawing.Color.Silver
        Me.Tb_Comment.WatermarkText = "Bemerkung"
        '
        'Tb_Sum_Monday
        '
        '
        '
        '
        Me.Tb_Sum_Monday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Monday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Monday.Location = New System.Drawing.Point(111, 45)
        Me.Tb_Sum_Monday.Name = "Tb_Sum_Monday"
        Me.Tb_Sum_Monday.PreventEnterBeep = true
        Me.Tb_Sum_Monday.ReadOnly = true
        Me.Tb_Sum_Monday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Monday.TabIndex = 29
        Me.Tb_Sum_Monday.TabStop = false
        Me.Tb_Sum_Monday.Text = "00:00"
        Me.Tb_Sum_Monday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Tuesday
        '
        '
        '
        '
        Me.Tb_Sum_Tuesday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Tuesday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Tuesday.Location = New System.Drawing.Point(261, 45)
        Me.Tb_Sum_Tuesday.Name = "Tb_Sum_Tuesday"
        Me.Tb_Sum_Tuesday.PreventEnterBeep = true
        Me.Tb_Sum_Tuesday.ReadOnly = true
        Me.Tb_Sum_Tuesday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Tuesday.TabIndex = 30
        Me.Tb_Sum_Tuesday.TabStop = false
        Me.Tb_Sum_Tuesday.Text = "00:00"
        Me.Tb_Sum_Tuesday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Wednesday
        '
        '
        '
        '
        Me.Tb_Sum_Wednesday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Wednesday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Wednesday.Location = New System.Drawing.Point(411, 45)
        Me.Tb_Sum_Wednesday.Name = "Tb_Sum_Wednesday"
        Me.Tb_Sum_Wednesday.PreventEnterBeep = true
        Me.Tb_Sum_Wednesday.ReadOnly = true
        Me.Tb_Sum_Wednesday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Wednesday.TabIndex = 31
        Me.Tb_Sum_Wednesday.TabStop = false
        Me.Tb_Sum_Wednesday.Text = "00:00"
        Me.Tb_Sum_Wednesday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Thursday
        '
        '
        '
        '
        Me.Tb_Sum_Thursday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Thursday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Thursday.Location = New System.Drawing.Point(111, 124)
        Me.Tb_Sum_Thursday.Name = "Tb_Sum_Thursday"
        Me.Tb_Sum_Thursday.PreventEnterBeep = true
        Me.Tb_Sum_Thursday.ReadOnly = true
        Me.Tb_Sum_Thursday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Thursday.TabIndex = 39
        Me.Tb_Sum_Thursday.TabStop = false
        Me.Tb_Sum_Thursday.Text = "00:00"
        Me.Tb_Sum_Thursday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Friday
        '
        '
        '
        '
        Me.Tb_Sum_Friday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Friday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Friday.Location = New System.Drawing.Point(261, 124)
        Me.Tb_Sum_Friday.Name = "Tb_Sum_Friday"
        Me.Tb_Sum_Friday.PreventEnterBeep = true
        Me.Tb_Sum_Friday.ReadOnly = true
        Me.Tb_Sum_Friday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Friday.TabIndex = 40
        Me.Tb_Sum_Friday.TabStop = false
        Me.Tb_Sum_Friday.Text = "00:00"
        Me.Tb_Sum_Friday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Saturday
        '
        '
        '
        '
        Me.Tb_Sum_Saturday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Saturday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Saturday.Location = New System.Drawing.Point(111, 45)
        Me.Tb_Sum_Saturday.Name = "Tb_Sum_Saturday"
        Me.Tb_Sum_Saturday.PreventEnterBeep = true
        Me.Tb_Sum_Saturday.ReadOnly = true
        Me.Tb_Sum_Saturday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Saturday.TabIndex = 11
        Me.Tb_Sum_Saturday.TabStop = false
        Me.Tb_Sum_Saturday.Text = "00:00"
        Me.Tb_Sum_Saturday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_Sunday
        '
        '
        '
        '
        Me.Tb_Sum_Sunday.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_Sunday.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_Sunday.Location = New System.Drawing.Point(111, 124)
        Me.Tb_Sum_Sunday.Name = "Tb_Sum_Sunday"
        Me.Tb_Sum_Sunday.PreventEnterBeep = true
        Me.Tb_Sum_Sunday.ReadOnly = true
        Me.Tb_Sum_Sunday.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_Sunday.TabIndex = 15
        Me.Tb_Sum_Sunday.TabStop = false
        Me.Tb_Sum_Sunday.Text = "00:00"
        Me.Tb_Sum_Sunday.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Tb_Sum_WeekTotal
        '
        '
        '
        '
        Me.Tb_Sum_WeekTotal.Border.Class = "TextBoxBorder"
        Me.Tb_Sum_WeekTotal.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Sum_WeekTotal.Location = New System.Drawing.Point(388, 135)
        Me.Tb_Sum_WeekTotal.Name = "Tb_Sum_WeekTotal"
        Me.Tb_Sum_WeekTotal.PreventEnterBeep = true
        Me.Tb_Sum_WeekTotal.ReadOnly = true
        Me.Tb_Sum_WeekTotal.Size = New System.Drawing.Size(37, 20)
        Me.Tb_Sum_WeekTotal.TabIndex = 41
        Me.Tb_Sum_WeekTotal.TabStop = false
        Me.Tb_Sum_WeekTotal.Text = "00:00"
        Me.Tb_Sum_WeekTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelX27
        '
        Me.LabelX27.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX27.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX27.Location = New System.Drawing.Point(364, 97)
        Me.LabelX27.Name = "LabelX27"
        Me.LabelX27.Size = New System.Drawing.Size(84, 36)
        Me.LabelX27.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX27.TabIndex = 38
        Me.LabelX27.Text = "Wochenstunden gesamt:"
        Me.LabelX27.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX27.WordWrap = true
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(562, 273)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(94, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 24
        Me.Btn_Close.Text = "Schliessen"
        '
        'Btn_SaveClose
        '
        Me.Btn_SaveClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveClose.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_SaveClose.Location = New System.Drawing.Point(380, 273)
        Me.Btn_SaveClose.Name = "Btn_SaveClose"
        Me.Btn_SaveClose.Size = New System.Drawing.Size(176, 23)
        Me.Btn_SaveClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveClose.TabIndex = 23
        Me.Btn_SaveClose.Text = "Speichern && schliessen"
        '
        'Lbl_Mo_1
        '
        Me.Lbl_Mo_1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mo_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mo_1.Location = New System.Drawing.Point(3, 3)
        Me.Lbl_Mo_1.Name = "Lbl_Mo_1"
        Me.Lbl_Mo_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Mo_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mo_1.TabIndex = 0
        Me.Lbl_Mo_1.Text = "Montag"
        Me.Lbl_Mo_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mo_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Mo_2
        '
        Me.Lbl_Mo_2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mo_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mo_2.Location = New System.Drawing.Point(3, 18)
        Me.Lbl_Mo_2.Name = "Lbl_Mo_2"
        Me.Lbl_Mo_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Mo_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mo_2.TabIndex = 3
        Me.Lbl_Mo_2.Text = "von"
        Me.Lbl_Mo_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mo_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Mo_3
        '
        Me.Lbl_Mo_3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mo_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mo_3.Location = New System.Drawing.Point(57, 18)
        Me.Lbl_Mo_3.Name = "Lbl_Mo_3"
        Me.Lbl_Mo_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Mo_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mo_3.TabIndex = 4
        Me.Lbl_Mo_3.Text = "bis"
        Me.Lbl_Mo_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mo_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Di_1
        '
        Me.Lbl_Di_1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Di_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Di_1.Location = New System.Drawing.Point(153, 3)
        Me.Lbl_Di_1.Name = "Lbl_Di_1"
        Me.Lbl_Di_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Di_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Di_1.TabIndex = 1
        Me.Lbl_Di_1.Text = "Dienstag"
        Me.Lbl_Di_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Di_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Di_2
        '
        Me.Lbl_Di_2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Di_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Di_2.Location = New System.Drawing.Point(153, 18)
        Me.Lbl_Di_2.Name = "Lbl_Di_2"
        Me.Lbl_Di_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Di_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Di_2.TabIndex = 25
        Me.Lbl_Di_2.Text = "von"
        Me.Lbl_Di_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Di_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Di_3
        '
        Me.Lbl_Di_3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Di_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Di_3.Location = New System.Drawing.Point(207, 18)
        Me.Lbl_Di_3.Name = "Lbl_Di_3"
        Me.Lbl_Di_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Di_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Di_3.TabIndex = 26
        Me.Lbl_Di_3.Text = "bis"
        Me.Lbl_Di_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Di_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Mi_1
        '
        Me.Lbl_Mi_1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mi_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mi_1.Location = New System.Drawing.Point(303, 3)
        Me.Lbl_Mi_1.Name = "Lbl_Mi_1"
        Me.Lbl_Mi_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Mi_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mi_1.TabIndex = 2
        Me.Lbl_Mi_1.Text = "Mittwoch"
        Me.Lbl_Mi_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mi_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Mi_2
        '
        Me.Lbl_Mi_2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mi_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mi_2.Location = New System.Drawing.Point(303, 18)
        Me.Lbl_Mi_2.Name = "Lbl_Mi_2"
        Me.Lbl_Mi_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Mi_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mi_2.TabIndex = 27
        Me.Lbl_Mi_2.Text = "von"
        Me.Lbl_Mi_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mi_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Mi_3
        '
        Me.Lbl_Mi_3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Mi_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Mi_3.Location = New System.Drawing.Point(357, 18)
        Me.Lbl_Mi_3.Name = "Lbl_Mi_3"
        Me.Lbl_Mi_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Mi_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Mi_3.TabIndex = 28
        Me.Lbl_Mi_3.Text = "bis"
        Me.Lbl_Mi_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Mi_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Do_1
        '
        Me.Lbl_Do_1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Do_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Do_1.Location = New System.Drawing.Point(3, 82)
        Me.Lbl_Do_1.Name = "Lbl_Do_1"
        Me.Lbl_Do_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Do_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Do_1.TabIndex = 32
        Me.Lbl_Do_1.Text = "Donnerstag"
        Me.Lbl_Do_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Do_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Do_2
        '
        Me.Lbl_Do_2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Do_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Do_2.Location = New System.Drawing.Point(3, 97)
        Me.Lbl_Do_2.Name = "Lbl_Do_2"
        Me.Lbl_Do_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Do_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Do_2.TabIndex = 34
        Me.Lbl_Do_2.Text = "von"
        Me.Lbl_Do_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Do_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Do_3
        '
        Me.Lbl_Do_3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Do_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Do_3.Location = New System.Drawing.Point(57, 97)
        Me.Lbl_Do_3.Name = "Lbl_Do_3"
        Me.Lbl_Do_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Do_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Do_3.TabIndex = 35
        Me.Lbl_Do_3.Text = "bis"
        Me.Lbl_Do_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Do_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Fr_1
        '
        Me.Lbl_Fr_1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Fr_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Fr_1.Location = New System.Drawing.Point(153, 82)
        Me.Lbl_Fr_1.Name = "Lbl_Fr_1"
        Me.Lbl_Fr_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Fr_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Fr_1.TabIndex = 33
        Me.Lbl_Fr_1.Text = "Freitag"
        Me.Lbl_Fr_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Fr_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Fr_2
        '
        Me.Lbl_Fr_2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Fr_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Fr_2.Location = New System.Drawing.Point(153, 97)
        Me.Lbl_Fr_2.Name = "Lbl_Fr_2"
        Me.Lbl_Fr_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Fr_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Fr_2.TabIndex = 36
        Me.Lbl_Fr_2.Text = "von"
        Me.Lbl_Fr_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Fr_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Fr_3
        '
        Me.Lbl_Fr_3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Fr_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Fr_3.Location = New System.Drawing.Point(207, 97)
        Me.Lbl_Fr_3.Name = "Lbl_Fr_3"
        Me.Lbl_Fr_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Fr_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Fr_3.TabIndex = 37
        Me.Lbl_Fr_3.Text = "bis"
        Me.Lbl_Fr_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Fr_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Sa_1
        '
        Me.Lbl_Sa_1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_Sa_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Sa_1.Location = New System.Drawing.Point(3, 3)
        Me.Lbl_Sa_1.Name = "Lbl_Sa_1"
        Me.Lbl_Sa_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_Sa_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Sa_1.TabIndex = 0
        Me.Lbl_Sa_1.Text = "Samstag"
        Me.Lbl_Sa_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Sa_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Sa_2
        '
        Me.Lbl_Sa_2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_Sa_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Sa_2.Location = New System.Drawing.Point(3, 18)
        Me.Lbl_Sa_2.Name = "Lbl_Sa_2"
        Me.Lbl_Sa_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Sa_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Sa_2.TabIndex = 1
        Me.Lbl_Sa_2.Text = "von"
        Me.Lbl_Sa_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Sa_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_Sa_3
        '
        Me.Lbl_Sa_3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_Sa_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Sa_3.Location = New System.Drawing.Point(57, 18)
        Me.Lbl_Sa_3.Name = "Lbl_Sa_3"
        Me.Lbl_Sa_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_Sa_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Sa_3.TabIndex = 2
        Me.Lbl_Sa_3.Text = "bis"
        Me.Lbl_Sa_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_Sa_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_So_1
        '
        Me.Lbl_So_1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_So_1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_So_1.Location = New System.Drawing.Point(3, 82)
        Me.Lbl_So_1.Name = "Lbl_So_1"
        Me.Lbl_So_1.Size = New System.Drawing.Size(106, 14)
        Me.Lbl_So_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_So_1.TabIndex = 12
        Me.Lbl_So_1.Text = "Sonntag"
        Me.Lbl_So_1.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_So_1.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_So_2
        '
        Me.Lbl_So_2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_So_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_So_2.Location = New System.Drawing.Point(3, 97)
        Me.Lbl_So_2.Name = "Lbl_So_2"
        Me.Lbl_So_2.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_So_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_So_2.TabIndex = 13
        Me.Lbl_So_2.Text = "von"
        Me.Lbl_So_2.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_So_2.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Lbl_So_3
        '
        Me.Lbl_So_3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.Lbl_So_3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_So_3.Location = New System.Drawing.Point(57, 97)
        Me.Lbl_So_3.Name = "Lbl_So_3"
        Me.Lbl_So_3.Size = New System.Drawing.Size(52, 14)
        Me.Lbl_So_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_So_3.TabIndex = 14
        Me.Lbl_So_3.Text = "bis"
        Me.Lbl_So_3.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_So_3.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'Gp_Weekend
        '
        Me.Gp_Weekend.CanvasColor = System.Drawing.SystemColors.Control
        Me.Gp_Weekend.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Gp_Weekend.Controls.Add(Me.Btn_DelSo2)
        Me.Gp_Weekend.Controls.Add(Me.Btn_DelSo1)
        Me.Gp_Weekend.Controls.Add(Me.Btn_DelSa2)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_So_4)
        Me.Gp_Weekend.Controls.Add(Me.Btn_DelSa1)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_So_3)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_So_2)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_So_1)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_Sa_4)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_Sa_3)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_Sa_2)
        Me.Gp_Weekend.Controls.Add(Me.Cbb_Sa_1)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_Sa_1)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_Sa_2)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_Sa_3)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_So_1)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_So_2)
        Me.Gp_Weekend.Controls.Add(Me.Lbl_So_3)
        Me.Gp_Weekend.Controls.Add(Me.Tb_Sum_Saturday)
        Me.Gp_Weekend.Controls.Add(Me.Tb_Sum_Sunday)
        Me.Gp_Weekend.DisabledBackColor = System.Drawing.Color.Empty
        Me.Gp_Weekend.Location = New System.Drawing.Point(490, 3)
        Me.Gp_Weekend.Name = "Gp_Weekend"
        Me.Gp_Weekend.Size = New System.Drawing.Size(159, 183)
        '
        '
        '
        Me.Gp_Weekend.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Gp_Weekend.Style.BackColorGradientAngle = 90
        Me.Gp_Weekend.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Gp_Weekend.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekend.Style.BorderBottomWidth = 1
        Me.Gp_Weekend.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Gp_Weekend.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekend.Style.BorderLeftWidth = 1
        Me.Gp_Weekend.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekend.Style.BorderRightWidth = 1
        Me.Gp_Weekend.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekend.Style.BorderTopWidth = 1
        Me.Gp_Weekend.Style.CornerDiameter = 4
        Me.Gp_Weekend.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Gp_Weekend.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Gp_Weekend.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Gp_Weekend.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Gp_Weekend.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Gp_Weekend.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Gp_Weekend.TabIndex = 15
        Me.Gp_Weekend.Text = "Wochenende"
        '
        'Btn_DelSo2
        '
        Me.Btn_DelSo2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelSo2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelSo2.Location = New System.Drawing.Point(111, 147)
        Me.Btn_DelSo2.Name = "Btn_DelSo2"
        Me.Btn_DelSo2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelSo2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelSo2.Symbol = ""
        Me.Btn_DelSo2.SymbolSize = 8!
        Me.Btn_DelSo2.TabIndex = 53
        Me.Btn_DelSo2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelSo1
        '
        Me.Btn_DelSo1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelSo1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelSo1.Location = New System.Drawing.Point(111, 108)
        Me.Btn_DelSo1.Name = "Btn_DelSo1"
        Me.Btn_DelSo1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelSo1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelSo1.Symbol = ""
        Me.Btn_DelSo1.SymbolSize = 8!
        Me.Btn_DelSo1.TabIndex = 54
        Me.Btn_DelSo1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelSa2
        '
        Me.Btn_DelSa2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelSa2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelSa2.Location = New System.Drawing.Point(111, 68)
        Me.Btn_DelSa2.Name = "Btn_DelSa2"
        Me.Btn_DelSa2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelSa2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelSa2.Symbol = ""
        Me.Btn_DelSa2.SymbolSize = 8!
        Me.Btn_DelSa2.TabIndex = 51
        Me.Btn_DelSa2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Cbb_So_4
        '
        Me.Cbb_So_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_So_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_So_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_So_4.DisplayMember = "Text"
        Me.Cbb_So_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_So_4.DropDownWidth = 55
        Me.Cbb_So_4.FormatString = "90:00"
        Me.Cbb_So_4.FormattingEnabled = true
        Me.Cbb_So_4.ItemHeight = 15
        Me.Cbb_So_4.Location = New System.Drawing.Point(57, 135)
        Me.Cbb_So_4.Name = "Cbb_So_4"
        Me.Cbb_So_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_So_4.Sorted = true
        Me.Cbb_So_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_So_4.TabIndex = 10
        Me.Cbb_So_4.WatermarkText = "00:00"
        '
        'Btn_DelSa1
        '
        Me.Btn_DelSa1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelSa1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelSa1.Location = New System.Drawing.Point(111, 29)
        Me.Btn_DelSa1.Name = "Btn_DelSa1"
        Me.Btn_DelSa1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelSa1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelSa1.Symbol = ""
        Me.Btn_DelSa1.SymbolSize = 8!
        Me.Btn_DelSa1.TabIndex = 52
        Me.Btn_DelSa1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Cbb_So_3
        '
        Me.Cbb_So_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_So_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_So_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_So_3.DisplayMember = "Text"
        Me.Cbb_So_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_So_3.DropDownWidth = 55
        Me.Cbb_So_3.FormatString = "90:00"
        Me.Cbb_So_3.FormattingEnabled = true
        Me.Cbb_So_3.ItemHeight = 15
        Me.Cbb_So_3.Location = New System.Drawing.Point(3, 135)
        Me.Cbb_So_3.Name = "Cbb_So_3"
        Me.Cbb_So_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_So_3.Sorted = true
        Me.Cbb_So_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_So_3.TabIndex = 9
        Me.Cbb_So_3.WatermarkText = "00:00"
        '
        'Cbb_So_2
        '
        Me.Cbb_So_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_So_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_So_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_So_2.DisplayMember = "Text"
        Me.Cbb_So_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_So_2.DropDownWidth = 55
        Me.Cbb_So_2.FormatString = "90:00"
        Me.Cbb_So_2.FormattingEnabled = true
        Me.Cbb_So_2.ItemHeight = 15
        Me.Cbb_So_2.Location = New System.Drawing.Point(57, 113)
        Me.Cbb_So_2.Name = "Cbb_So_2"
        Me.Cbb_So_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_So_2.Sorted = true
        Me.Cbb_So_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_So_2.TabIndex = 8
        Me.Cbb_So_2.WatermarkText = "00:00"
        '
        'Cbb_So_1
        '
        Me.Cbb_So_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_So_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_So_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_So_1.DisplayMember = "Text"
        Me.Cbb_So_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_So_1.DropDownWidth = 55
        Me.Cbb_So_1.FormatString = "90:00"
        Me.Cbb_So_1.FormattingEnabled = true
        Me.Cbb_So_1.ItemHeight = 15
        Me.Cbb_So_1.Location = New System.Drawing.Point(3, 113)
        Me.Cbb_So_1.Name = "Cbb_So_1"
        Me.Cbb_So_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_So_1.Sorted = true
        Me.Cbb_So_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_So_1.TabIndex = 7
        Me.Cbb_So_1.WatermarkText = "00:00"
        '
        'Cbb_Sa_4
        '
        Me.Cbb_Sa_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Sa_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Sa_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Sa_4.DisplayMember = "Text"
        Me.Cbb_Sa_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Sa_4.DropDownWidth = 55
        Me.Cbb_Sa_4.FormatString = "90:00"
        Me.Cbb_Sa_4.FormattingEnabled = true
        Me.Cbb_Sa_4.ItemHeight = 15
        Me.Cbb_Sa_4.Location = New System.Drawing.Point(57, 56)
        Me.Cbb_Sa_4.Name = "Cbb_Sa_4"
        Me.Cbb_Sa_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Sa_4.Sorted = true
        Me.Cbb_Sa_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Sa_4.TabIndex = 6
        Me.Cbb_Sa_4.WatermarkText = "00:00"
        '
        'Cbb_Sa_3
        '
        Me.Cbb_Sa_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Sa_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Sa_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Sa_3.DisplayMember = "Text"
        Me.Cbb_Sa_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Sa_3.DropDownWidth = 55
        Me.Cbb_Sa_3.FormatString = "90:00"
        Me.Cbb_Sa_3.FormattingEnabled = true
        Me.Cbb_Sa_3.ItemHeight = 15
        Me.Cbb_Sa_3.Location = New System.Drawing.Point(3, 56)
        Me.Cbb_Sa_3.Name = "Cbb_Sa_3"
        Me.Cbb_Sa_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Sa_3.Sorted = true
        Me.Cbb_Sa_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Sa_3.TabIndex = 5
        Me.Cbb_Sa_3.WatermarkText = "00:00"
        '
        'Cbb_Sa_2
        '
        Me.Cbb_Sa_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Sa_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Sa_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Sa_2.DisplayMember = "Text"
        Me.Cbb_Sa_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Sa_2.DropDownWidth = 55
        Me.Cbb_Sa_2.FormatString = "90:00"
        Me.Cbb_Sa_2.FormattingEnabled = true
        Me.Cbb_Sa_2.ItemHeight = 15
        Me.Cbb_Sa_2.Location = New System.Drawing.Point(57, 34)
        Me.Cbb_Sa_2.Name = "Cbb_Sa_2"
        Me.Cbb_Sa_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Sa_2.Sorted = true
        Me.Cbb_Sa_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Sa_2.TabIndex = 4
        Me.Cbb_Sa_2.WatermarkText = "00:00"
        '
        'Cbb_Sa_1
        '
        Me.Cbb_Sa_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Sa_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Sa_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Sa_1.DisplayMember = "Text"
        Me.Cbb_Sa_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Sa_1.DropDownWidth = 55
        Me.Cbb_Sa_1.FormatString = "90:00"
        Me.Cbb_Sa_1.FormattingEnabled = true
        Me.Cbb_Sa_1.ItemHeight = 15
        Me.Cbb_Sa_1.Location = New System.Drawing.Point(3, 34)
        Me.Cbb_Sa_1.Name = "Cbb_Sa_1"
        Me.Cbb_Sa_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Sa_1.Sorted = true
        Me.Cbb_Sa_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Sa_1.TabIndex = 3
        Me.Cbb_Sa_1.WatermarkText = "00:00"
        '
        'Gp_Weekdays
        '
        Me.Gp_Weekdays.CanvasColor = System.Drawing.SystemColors.Control
        Me.Gp_Weekdays.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelFr2)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelFr1)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelDo2)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelDo1)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelMi2)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelMi1)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelDi2)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelDi1)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelMon2)
        Me.Gp_Weekdays.Controls.Add(Me.Btn_DelMon1)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Fr_4)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Fr_3)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Fr_2)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Fr_1)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Do_4)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Do_3)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Do_2)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Do_1)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mi_4)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mi_3)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mi_2)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mi_1)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Di_4)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Di_3)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Di_2)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Di_1)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mo_4)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mo_3)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mo_2)
        Me.Gp_Weekdays.Controls.Add(Me.Cbb_Mo_1)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mo_1)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mo_2)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_WeekTotal)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mo_3)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Di_1)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Di_2)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Di_3)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mi_1)
        Me.Gp_Weekdays.Controls.Add(Me.LabelX27)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mi_2)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Mi_3)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Do_1)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Do_2)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Do_3)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Fr_1)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Fr_2)
        Me.Gp_Weekdays.Controls.Add(Me.Lbl_Fr_3)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_Monday)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_Tuesday)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_Wednesday)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_Thursday)
        Me.Gp_Weekdays.Controls.Add(Me.Tb_Sum_Friday)
        Me.Gp_Weekdays.DisabledBackColor = System.Drawing.Color.Empty
        Me.Gp_Weekdays.Location = New System.Drawing.Point(2, 3)
        Me.Gp_Weekdays.Name = "Gp_Weekdays"
        Me.Gp_Weekdays.Size = New System.Drawing.Size(457, 183)
        '
        '
        '
        Me.Gp_Weekdays.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Gp_Weekdays.Style.BackColorGradientAngle = 90
        Me.Gp_Weekdays.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Gp_Weekdays.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekdays.Style.BorderBottomWidth = 1
        Me.Gp_Weekdays.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Gp_Weekdays.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekdays.Style.BorderLeftWidth = 1
        Me.Gp_Weekdays.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekdays.Style.BorderRightWidth = 1
        Me.Gp_Weekdays.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Gp_Weekdays.Style.BorderTopWidth = 1
        Me.Gp_Weekdays.Style.CornerDiameter = 4
        Me.Gp_Weekdays.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Gp_Weekdays.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Gp_Weekdays.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Gp_Weekdays.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Gp_Weekdays.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Gp_Weekdays.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Gp_Weekdays.TabIndex = 14
        Me.Gp_Weekdays.Text = "Werktage"
        '
        'Btn_DelFr2
        '
        Me.Btn_DelFr2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelFr2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelFr2.Location = New System.Drawing.Point(261, 147)
        Me.Btn_DelFr2.Name = "Btn_DelFr2"
        Me.Btn_DelFr2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelFr2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelFr2.Symbol = ""
        Me.Btn_DelFr2.SymbolSize = 8!
        Me.Btn_DelFr2.TabIndex = 49
        Me.Btn_DelFr2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelFr1
        '
        Me.Btn_DelFr1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelFr1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelFr1.Location = New System.Drawing.Point(261, 108)
        Me.Btn_DelFr1.Name = "Btn_DelFr1"
        Me.Btn_DelFr1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelFr1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelFr1.Symbol = ""
        Me.Btn_DelFr1.SymbolSize = 8!
        Me.Btn_DelFr1.TabIndex = 50
        Me.Btn_DelFr1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelDo2
        '
        Me.Btn_DelDo2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelDo2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelDo2.Location = New System.Drawing.Point(111, 147)
        Me.Btn_DelDo2.Name = "Btn_DelDo2"
        Me.Btn_DelDo2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelDo2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelDo2.Symbol = ""
        Me.Btn_DelDo2.SymbolSize = 8!
        Me.Btn_DelDo2.TabIndex = 47
        Me.Btn_DelDo2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelDo1
        '
        Me.Btn_DelDo1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelDo1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelDo1.Location = New System.Drawing.Point(111, 108)
        Me.Btn_DelDo1.Name = "Btn_DelDo1"
        Me.Btn_DelDo1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelDo1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelDo1.Symbol = ""
        Me.Btn_DelDo1.SymbolSize = 8!
        Me.Btn_DelDo1.TabIndex = 48
        Me.Btn_DelDo1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelMi2
        '
        Me.Btn_DelMi2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelMi2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelMi2.Location = New System.Drawing.Point(411, 68)
        Me.Btn_DelMi2.Name = "Btn_DelMi2"
        Me.Btn_DelMi2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelMi2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelMi2.Symbol = ""
        Me.Btn_DelMi2.SymbolSize = 8!
        Me.Btn_DelMi2.TabIndex = 45
        Me.Btn_DelMi2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelMi1
        '
        Me.Btn_DelMi1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelMi1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelMi1.Location = New System.Drawing.Point(411, 29)
        Me.Btn_DelMi1.Name = "Btn_DelMi1"
        Me.Btn_DelMi1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelMi1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelMi1.Symbol = ""
        Me.Btn_DelMi1.SymbolSize = 8!
        Me.Btn_DelMi1.TabIndex = 46
        Me.Btn_DelMi1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelDi2
        '
        Me.Btn_DelDi2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelDi2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelDi2.Location = New System.Drawing.Point(261, 68)
        Me.Btn_DelDi2.Name = "Btn_DelDi2"
        Me.Btn_DelDi2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelDi2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelDi2.Symbol = ""
        Me.Btn_DelDi2.SymbolSize = 8!
        Me.Btn_DelDi2.TabIndex = 43
        Me.Btn_DelDi2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelDi1
        '
        Me.Btn_DelDi1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelDi1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelDi1.Location = New System.Drawing.Point(261, 29)
        Me.Btn_DelDi1.Name = "Btn_DelDi1"
        Me.Btn_DelDi1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelDi1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelDi1.Symbol = ""
        Me.Btn_DelDi1.SymbolSize = 8!
        Me.Btn_DelDi1.TabIndex = 44
        Me.Btn_DelDi1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelMon2
        '
        Me.Btn_DelMon2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelMon2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelMon2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Btn_DelMon2.Location = New System.Drawing.Point(111, 68)
        Me.Btn_DelMon2.Name = "Btn_DelMon2"
        Me.Btn_DelMon2.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelMon2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelMon2.Symbol = ""
        Me.Btn_DelMon2.SymbolSize = 8!
        Me.Btn_DelMon2.TabIndex = 42
        Me.Btn_DelMon2.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Btn_DelMon1
        '
        Me.Btn_DelMon1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DelMon1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DelMon1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Btn_DelMon1.Location = New System.Drawing.Point(111, 29)
        Me.Btn_DelMon1.Name = "Btn_DelMon1"
        Me.Btn_DelMon1.Size = New System.Drawing.Size(14, 13)
        Me.Btn_DelMon1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DelMon1.Symbol = ""
        Me.Btn_DelMon1.SymbolSize = 8!
        Me.Btn_DelMon1.TabIndex = 42
        Me.Btn_DelMon1.Tooltip = "<b>Beide</b> Eingabefelder <b>links</b> auf 00:00 setzen."
        '
        'Cbb_Fr_4
        '
        Me.Cbb_Fr_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Fr_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Fr_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Fr_4.DisplayMember = "Text"
        Me.Cbb_Fr_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Fr_4.DropDownWidth = 55
        Me.Cbb_Fr_4.FormatString = "90:00"
        Me.Cbb_Fr_4.FormattingEnabled = true
        Me.Cbb_Fr_4.ItemHeight = 15
        Me.Cbb_Fr_4.Location = New System.Drawing.Point(207, 135)
        Me.Cbb_Fr_4.Name = "Cbb_Fr_4"
        Me.Cbb_Fr_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Fr_4.Sorted = true
        Me.Cbb_Fr_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Fr_4.TabIndex = 24
        Me.Cbb_Fr_4.WatermarkText = "00:00"
        '
        'Cbb_Fr_3
        '
        Me.Cbb_Fr_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Fr_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Fr_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Fr_3.DisplayMember = "Text"
        Me.Cbb_Fr_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Fr_3.DropDownWidth = 55
        Me.Cbb_Fr_3.FormatString = "90:00"
        Me.Cbb_Fr_3.FormattingEnabled = true
        Me.Cbb_Fr_3.ItemHeight = 15
        Me.Cbb_Fr_3.Location = New System.Drawing.Point(153, 135)
        Me.Cbb_Fr_3.Name = "Cbb_Fr_3"
        Me.Cbb_Fr_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Fr_3.Sorted = true
        Me.Cbb_Fr_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Fr_3.TabIndex = 23
        Me.Cbb_Fr_3.WatermarkText = "00:00"
        '
        'Cbb_Fr_2
        '
        Me.Cbb_Fr_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Fr_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Fr_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Fr_2.DisplayMember = "Text"
        Me.Cbb_Fr_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Fr_2.DropDownWidth = 55
        Me.Cbb_Fr_2.FormatString = "90:00"
        Me.Cbb_Fr_2.FormattingEnabled = true
        Me.Cbb_Fr_2.ItemHeight = 15
        Me.Cbb_Fr_2.Location = New System.Drawing.Point(207, 113)
        Me.Cbb_Fr_2.Name = "Cbb_Fr_2"
        Me.Cbb_Fr_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Fr_2.Sorted = true
        Me.Cbb_Fr_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Fr_2.TabIndex = 22
        Me.Cbb_Fr_2.WatermarkText = "00:00"
        '
        'Cbb_Fr_1
        '
        Me.Cbb_Fr_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Fr_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Fr_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Fr_1.DisplayMember = "Text"
        Me.Cbb_Fr_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Fr_1.DropDownWidth = 55
        Me.Cbb_Fr_1.FormatString = "90:00"
        Me.Cbb_Fr_1.FormattingEnabled = true
        Me.Cbb_Fr_1.ItemHeight = 15
        Me.Cbb_Fr_1.Location = New System.Drawing.Point(153, 113)
        Me.Cbb_Fr_1.Name = "Cbb_Fr_1"
        Me.Cbb_Fr_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Fr_1.Sorted = true
        Me.Cbb_Fr_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Fr_1.TabIndex = 21
        Me.Cbb_Fr_1.WatermarkText = "00:00"
        '
        'Cbb_Do_4
        '
        Me.Cbb_Do_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Do_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Do_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Do_4.DisplayMember = "Text"
        Me.Cbb_Do_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Do_4.DropDownWidth = 55
        Me.Cbb_Do_4.FormatString = "90:00"
        Me.Cbb_Do_4.FormattingEnabled = true
        Me.Cbb_Do_4.ItemHeight = 15
        Me.Cbb_Do_4.Location = New System.Drawing.Point(57, 135)
        Me.Cbb_Do_4.Name = "Cbb_Do_4"
        Me.Cbb_Do_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Do_4.Sorted = true
        Me.Cbb_Do_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Do_4.TabIndex = 20
        Me.Cbb_Do_4.WatermarkText = "00:00"
        '
        'Cbb_Do_3
        '
        Me.Cbb_Do_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Do_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Do_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Do_3.DisplayMember = "Text"
        Me.Cbb_Do_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Do_3.DropDownWidth = 55
        Me.Cbb_Do_3.FormatString = "90:00"
        Me.Cbb_Do_3.FormattingEnabled = true
        Me.Cbb_Do_3.ItemHeight = 15
        Me.Cbb_Do_3.Location = New System.Drawing.Point(3, 135)
        Me.Cbb_Do_3.Name = "Cbb_Do_3"
        Me.Cbb_Do_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Do_3.Sorted = true
        Me.Cbb_Do_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Do_3.TabIndex = 19
        Me.Cbb_Do_3.WatermarkText = "00:00"
        '
        'Cbb_Do_2
        '
        Me.Cbb_Do_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Do_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Do_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Do_2.DisplayMember = "Text"
        Me.Cbb_Do_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Do_2.DropDownWidth = 55
        Me.Cbb_Do_2.FormatString = "90:00"
        Me.Cbb_Do_2.FormattingEnabled = true
        Me.Cbb_Do_2.ItemHeight = 15
        Me.Cbb_Do_2.Location = New System.Drawing.Point(57, 113)
        Me.Cbb_Do_2.Name = "Cbb_Do_2"
        Me.Cbb_Do_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Do_2.Sorted = true
        Me.Cbb_Do_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Do_2.TabIndex = 18
        Me.Cbb_Do_2.WatermarkText = "00:00"
        '
        'Cbb_Do_1
        '
        Me.Cbb_Do_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Do_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Do_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Do_1.DisplayMember = "Text"
        Me.Cbb_Do_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Do_1.DropDownWidth = 55
        Me.Cbb_Do_1.FormatString = "90:00"
        Me.Cbb_Do_1.FormattingEnabled = true
        Me.Cbb_Do_1.ItemHeight = 15
        Me.Cbb_Do_1.Location = New System.Drawing.Point(3, 113)
        Me.Cbb_Do_1.Name = "Cbb_Do_1"
        Me.Cbb_Do_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Do_1.Sorted = true
        Me.Cbb_Do_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Do_1.TabIndex = 17
        Me.Cbb_Do_1.WatermarkText = "00:00"
        '
        'Cbb_Mi_4
        '
        Me.Cbb_Mi_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mi_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mi_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mi_4.DisplayMember = "Text"
        Me.Cbb_Mi_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mi_4.DropDownWidth = 55
        Me.Cbb_Mi_4.FormatString = "90:00"
        Me.Cbb_Mi_4.FormattingEnabled = true
        Me.Cbb_Mi_4.ItemHeight = 15
        Me.Cbb_Mi_4.Location = New System.Drawing.Point(357, 56)
        Me.Cbb_Mi_4.Name = "Cbb_Mi_4"
        Me.Cbb_Mi_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mi_4.Sorted = true
        Me.Cbb_Mi_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mi_4.TabIndex = 16
        Me.Cbb_Mi_4.WatermarkText = "00:00"
        '
        'Cbb_Mi_3
        '
        Me.Cbb_Mi_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mi_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mi_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mi_3.DisplayMember = "Text"
        Me.Cbb_Mi_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mi_3.DropDownWidth = 55
        Me.Cbb_Mi_3.FormatString = "90:00"
        Me.Cbb_Mi_3.FormattingEnabled = true
        Me.Cbb_Mi_3.ItemHeight = 15
        Me.Cbb_Mi_3.Location = New System.Drawing.Point(303, 56)
        Me.Cbb_Mi_3.Name = "Cbb_Mi_3"
        Me.Cbb_Mi_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mi_3.Sorted = true
        Me.Cbb_Mi_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mi_3.TabIndex = 15
        Me.Cbb_Mi_3.WatermarkText = "00:00"
        '
        'Cbb_Mi_2
        '
        Me.Cbb_Mi_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mi_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mi_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mi_2.DisplayMember = "Text"
        Me.Cbb_Mi_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mi_2.DropDownWidth = 55
        Me.Cbb_Mi_2.FormatString = "90:00"
        Me.Cbb_Mi_2.FormattingEnabled = true
        Me.Cbb_Mi_2.ItemHeight = 15
        Me.Cbb_Mi_2.Location = New System.Drawing.Point(357, 34)
        Me.Cbb_Mi_2.Name = "Cbb_Mi_2"
        Me.Cbb_Mi_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mi_2.Sorted = true
        Me.Cbb_Mi_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mi_2.TabIndex = 14
        Me.Cbb_Mi_2.WatermarkText = "00:00"
        '
        'Cbb_Mi_1
        '
        Me.Cbb_Mi_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mi_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mi_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mi_1.DisplayMember = "Text"
        Me.Cbb_Mi_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mi_1.DropDownWidth = 55
        Me.Cbb_Mi_1.FormatString = "90:00"
        Me.Cbb_Mi_1.FormattingEnabled = true
        Me.Cbb_Mi_1.ItemHeight = 15
        Me.Cbb_Mi_1.Location = New System.Drawing.Point(303, 34)
        Me.Cbb_Mi_1.Name = "Cbb_Mi_1"
        Me.Cbb_Mi_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mi_1.Sorted = true
        Me.Cbb_Mi_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mi_1.TabIndex = 13
        Me.Cbb_Mi_1.WatermarkText = "00:00"
        '
        'Cbb_Di_4
        '
        Me.Cbb_Di_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Di_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Di_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Di_4.DisplayMember = "Text"
        Me.Cbb_Di_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Di_4.DropDownWidth = 55
        Me.Cbb_Di_4.FormatString = "90:00"
        Me.Cbb_Di_4.FormattingEnabled = true
        Me.Cbb_Di_4.ItemHeight = 15
        Me.Cbb_Di_4.Location = New System.Drawing.Point(207, 56)
        Me.Cbb_Di_4.Name = "Cbb_Di_4"
        Me.Cbb_Di_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Di_4.Sorted = true
        Me.Cbb_Di_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Di_4.TabIndex = 12
        Me.Cbb_Di_4.WatermarkText = "00:00"
        '
        'Cbb_Di_3
        '
        Me.Cbb_Di_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Di_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Di_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Di_3.DisplayMember = "Text"
        Me.Cbb_Di_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Di_3.DropDownWidth = 55
        Me.Cbb_Di_3.FormatString = "90:00"
        Me.Cbb_Di_3.FormattingEnabled = true
        Me.Cbb_Di_3.ItemHeight = 15
        Me.Cbb_Di_3.Location = New System.Drawing.Point(153, 56)
        Me.Cbb_Di_3.Name = "Cbb_Di_3"
        Me.Cbb_Di_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Di_3.Sorted = true
        Me.Cbb_Di_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Di_3.TabIndex = 11
        Me.Cbb_Di_3.WatermarkText = "00:00"
        '
        'Cbb_Di_2
        '
        Me.Cbb_Di_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Di_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Di_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Di_2.DisplayMember = "Text"
        Me.Cbb_Di_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Di_2.DropDownWidth = 55
        Me.Cbb_Di_2.FormatString = "90:00"
        Me.Cbb_Di_2.FormattingEnabled = true
        Me.Cbb_Di_2.ItemHeight = 15
        Me.Cbb_Di_2.Location = New System.Drawing.Point(207, 34)
        Me.Cbb_Di_2.Name = "Cbb_Di_2"
        Me.Cbb_Di_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Di_2.Sorted = true
        Me.Cbb_Di_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Di_2.TabIndex = 10
        Me.Cbb_Di_2.WatermarkText = "00:00"
        '
        'Cbb_Di_1
        '
        Me.Cbb_Di_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Di_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Di_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Di_1.DisplayMember = "Text"
        Me.Cbb_Di_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Di_1.DropDownWidth = 55
        Me.Cbb_Di_1.FormatString = "90:00"
        Me.Cbb_Di_1.FormattingEnabled = true
        Me.Cbb_Di_1.ItemHeight = 15
        Me.Cbb_Di_1.Location = New System.Drawing.Point(153, 34)
        Me.Cbb_Di_1.Name = "Cbb_Di_1"
        Me.Cbb_Di_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Di_1.Sorted = true
        Me.Cbb_Di_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Di_1.TabIndex = 9
        Me.Cbb_Di_1.WatermarkText = "00:00"
        '
        'Cbb_Mo_4
        '
        Me.Cbb_Mo_4.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mo_4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mo_4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mo_4.DisplayMember = "Text"
        Me.Cbb_Mo_4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mo_4.DropDownWidth = 55
        Me.Cbb_Mo_4.FormatString = "90:00"
        Me.Cbb_Mo_4.FormattingEnabled = true
        Me.Cbb_Mo_4.ItemHeight = 15
        Me.Cbb_Mo_4.Location = New System.Drawing.Point(57, 56)
        Me.Cbb_Mo_4.Name = "Cbb_Mo_4"
        Me.Cbb_Mo_4.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mo_4.Sorted = true
        Me.Cbb_Mo_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mo_4.TabIndex = 8
        Me.Cbb_Mo_4.WatermarkText = "00:00"
        '
        'Cbb_Mo_3
        '
        Me.Cbb_Mo_3.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mo_3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mo_3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mo_3.DisplayMember = "Text"
        Me.Cbb_Mo_3.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mo_3.DropDownWidth = 55
        Me.Cbb_Mo_3.FormatString = "90:00"
        Me.Cbb_Mo_3.FormattingEnabled = true
        Me.Cbb_Mo_3.ItemHeight = 15
        Me.Cbb_Mo_3.Location = New System.Drawing.Point(3, 56)
        Me.Cbb_Mo_3.Name = "Cbb_Mo_3"
        Me.Cbb_Mo_3.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mo_3.Sorted = true
        Me.Cbb_Mo_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mo_3.TabIndex = 7
        Me.Cbb_Mo_3.WatermarkText = "00:00"
        '
        'Cbb_Mo_2
        '
        Me.Cbb_Mo_2.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mo_2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mo_2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mo_2.DisplayMember = "Text"
        Me.Cbb_Mo_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mo_2.DropDownWidth = 55
        Me.Cbb_Mo_2.FormatString = "90:00"
        Me.Cbb_Mo_2.FormattingEnabled = true
        Me.Cbb_Mo_2.ItemHeight = 15
        Me.Cbb_Mo_2.Location = New System.Drawing.Point(57, 34)
        Me.Cbb_Mo_2.Name = "Cbb_Mo_2"
        Me.Cbb_Mo_2.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mo_2.Sorted = true
        Me.Cbb_Mo_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mo_2.TabIndex = 6
        Me.Cbb_Mo_2.WatermarkText = "00:00"
        '
        'Cbb_Mo_1
        '
        Me.Cbb_Mo_1.AutoCompleteCustomSource.AddRange(New String() {"00:00", "00:00", "00:30", "01:00", "01:30", "02:00", "02:30", "03:00", "03:30", "04:00", "04:30", "05:00", "05:30", "06:00", "06:30", "07:00", "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30"})
        Me.Cbb_Mo_1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Mo_1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Cbb_Mo_1.DisplayMember = "Text"
        Me.Cbb_Mo_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Mo_1.DropDownWidth = 55
        Me.Cbb_Mo_1.FormatString = "90:00"
        Me.Cbb_Mo_1.FormattingEnabled = true
        Me.Cbb_Mo_1.ItemHeight = 15
        Me.Cbb_Mo_1.Location = New System.Drawing.Point(3, 34)
        Me.Cbb_Mo_1.Name = "Cbb_Mo_1"
        Me.Cbb_Mo_1.Size = New System.Drawing.Size(52, 21)
        Me.Cbb_Mo_1.Sorted = true
        Me.Cbb_Mo_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Mo_1.TabIndex = 5
        Me.Cbb_Mo_1.WatermarkText = "00:00"
        '
        'Cbb_HourDef
        '
        Me.Cbb_HourDef.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_HourDef.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_HourDef.DisplayMember = "Text"
        Me.Cbb_HourDef.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_HourDef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_HourDef.FormattingEnabled = true
        Me.Cbb_HourDef.ItemHeight = 15
        Me.Cbb_HourDef.Location = New System.Drawing.Point(93, 56)
        Me.Cbb_HourDef.Name = "Cbb_HourDef"
        Me.Cbb_HourDef.Size = New System.Drawing.Size(562, 21)
        Me.Cbb_HourDef.Sorted = true
        Me.Cbb_HourDef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_HourDef.TabIndex = 13
        Me.Cbb_HourDef.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Cbb_HourDef.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Cbb_HourDef.WatermarkText = "Stundenart"
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Red
        Me.LabelX4.Location = New System.Drawing.Point(4, 56)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(87, 20)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 12
        Me.LabelX4.Text = "Stundenart:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.Location = New System.Drawing.Point(64, 273)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(14, 14)
        Me.LabelX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX7.TabIndex = 17
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Location = New System.Drawing.Point(79, 273)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(34, 14)
        Me.LabelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX8.TabIndex = 18
        Me.LabelX8.Text = "Heute"
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.Location = New System.Drawing.Point(133, 273)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(68, 14)
        Me.LabelX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX9.TabIndex = 20
        Me.LabelX9.Text = "Wochenende"
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.Location = New System.Drawing.Point(118, 273)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(14, 14)
        Me.LabelX10.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX10.TabIndex = 19
        '
        'LabelX11
        '
        Me.LabelX11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        '
        '
        '
        Me.LabelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX11.Location = New System.Drawing.Point(206, 273)
        Me.LabelX11.Name = "LabelX11"
        Me.LabelX11.Size = New System.Drawing.Size(14, 14)
        Me.LabelX11.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX11.TabIndex = 21
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.Location = New System.Drawing.Point(221, 273)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(44, 14)
        Me.LabelX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX12.TabIndex = 22
        Me.LabelX12.Text = "Feiertag"
        '
        'LabelX13
        '
        Me.LabelX13.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX13.Location = New System.Drawing.Point(12, 273)
        Me.LabelX13.Name = "LabelX13"
        Me.LabelX13.Size = New System.Drawing.Size(47, 14)
        Me.LabelX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX13.TabIndex = 16
        Me.LabelX13.Text = "Legende:"
        '
        'RangeValidator1
        '
        Me.RangeValidator1.ErrorMessage = "Your error message here."
        Me.RangeValidator1.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RangeValidator1.MaximumValue = "23:59"
        Me.RangeValidator1.MinimumValue = "00:00"
        '
        'RangeValidator2
        '
        Me.RangeValidator2.ErrorMessage = "Your error message here."
        Me.RangeValidator2.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        Me.RangeValidator2.MaximumValue = "23:59"
        Me.RangeValidator2.MinimumValue = "00:00"
        '
        'RequiredFieldValidator1
        '
        Me.RequiredFieldValidator1.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator1.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator2
        '
        Me.RequiredFieldValidator2.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator2.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator3
        '
        Me.RequiredFieldValidator3.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator3.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'RequiredFieldValidator4
        '
        Me.RequiredFieldValidator4.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator4.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Gp_Weekend)
        Me.Panel1.Controls.Add(Me.Gp_Weekdays)
        Me.Panel1.Location = New System.Drawing.Point(4, 82)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(651, 188)
        Me.Panel1.TabIndex = 25
        '
        'SuperTooltip1
        '
        Me.SuperTooltip1.DefaultTooltipSettings = New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Nothing, Nothing, DevComponents.DotNetBar.eTooltipColor.Gray)
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = true
        Me.Bar1.BarType = DevComponents.DotNetBar.eBarType.StatusBar
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Bar1.IsMaximized = false
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Lbl_Info})
        Me.Bar1.Location = New System.Drawing.Point(0, 305)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(660, 20)
        Me.Bar1.Stretch = true
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 26
        Me.Bar1.TabStop = false
        Me.Bar1.Text = "Bar1"
        '
        'Lbl_Info
        '
        Me.Lbl_Info.ForeColor = System.Drawing.Color.White
        Me.Lbl_Info.Name = "Lbl_Info"
        Me.Lbl_Info.Stretch = true
        Me.Lbl_Info.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'frmEditDirectedHours1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(660, 325)
        Me.ControlBox = false
        Me.Controls.Add(Me.Bar1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LabelX13)
        Me.Controls.Add(Me.LabelX12)
        Me.Controls.Add(Me.LabelX11)
        Me.Controls.Add(Me.LabelX9)
        Me.Controls.Add(Me.LabelX10)
        Me.Controls.Add(Me.LabelX8)
        Me.Controls.Add(Me.LabelX7)
        Me.Controls.Add(Me.Cbb_HourDef)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.Tb_Comment)
        Me.Controls.Add(Me.Tb_PercentAddition)
        Me.Controls.Add(Me.Tb_HourlyAddition)
        Me.Controls.Add(Me.LabelX6)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.Btn_SaveClose)
        Me.Controls.Add(Me.Tb_CalendarWeek)
        Me.Controls.Add(Me.DateTimeInput_KW)
        Me.Controls.Add(Me.Tb_Qualification)
        Me.Controls.Add(Me.Cbb_Employee)
        Me.Controls.Add(Me.LabelX5)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.LabelX1)
        Me.DoubleBuffered = true
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.MinimumSize = New System.Drawing.Size(670, 310)
        Me.Name = "frmEditDirectedHours"
        Me.ShowIcon = false
        Me.ShowInTaskbar = false
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.TitleText = "Regiestunden bearbeiten"
        CType(Me.DateTimeInput_KW,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Tb_HourlyAddition,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Tb_PercentAddition,System.ComponentModel.ISupportInitialize).EndInit
        Me.Gp_Weekend.ResumeLayout(false)
        Me.Gp_Weekdays.ResumeLayout(false)
        Me.Panel1.ResumeLayout(false)
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Cbb_Employee As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Tb_Qualification As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DateTimeInput_KW As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents Tb_CalendarWeek As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Btn_SaveClose As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_HourlyAddition As DevComponents.Editors.DoubleInput
    Friend WithEvents Tb_PercentAddition As DevComponents.Editors.DoubleInput
    Friend WithEvents Tb_Comment As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Monday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Tuesday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Wednesday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Thursday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Friday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Saturday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_Sunday As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_Sum_WeekTotal As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX27 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mo_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mo_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mo_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Di_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Di_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Di_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mi_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mi_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Mi_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Do_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Do_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Do_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Fr_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Fr_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Fr_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Sa_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Sa_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Sa_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_So_1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_So_2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_So_3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Gp_Weekend As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Gp_Weekdays As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Cbb_HourDef As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents RangeValidator1 As DevComponents.DotNetBar.Validator.RangeValidator
    Friend WithEvents RangeValidator2 As DevComponents.DotNetBar.Validator.RangeValidator
    Friend WithEvents RequiredFieldValidator1 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator3 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents RequiredFieldValidator2 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator4 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents Cbb_So_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_So_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_So_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_So_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Sa_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Sa_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Sa_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Sa_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Fr_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Fr_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Fr_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Fr_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Do_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Do_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Do_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Do_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mi_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mi_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mi_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mi_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Di_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Di_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Di_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Di_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mo_4 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mo_3 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mo_2 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_Mo_1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Btn_DelSo2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelSo1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelSa2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelSa1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelFr2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelFr1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelDo2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelDo1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelMi2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelMi1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelDi2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelDi1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelMon2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DelMon1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Panel1 As Panel
    Friend WithEvents SuperTooltip1 As DevComponents.DotNetBar.SuperTooltip
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Lbl_Info As DevComponents.DotNetBar.LabelItem
End Class
