<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEditMaterial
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditMaterial))
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_Employee = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput_DateFrom = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.Tb_WeekFrom = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Factor = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Description = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.DoubleInput_Price = New DevComponents.Editors.DoubleInput()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.DoubleInput_Quantity = New DevComponents.Editors.DoubleInput()
        Me.Cb_Unit = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Tb_WeekTo = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.Tb_FreeText = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.DateTimeInput_DateTo = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SaveClose = New DevComponents.DotNetBar.ButtonX()
        Me.CbTree_MatName = New DevComponents.DotNetBar.Controls.ComboTree()
        Me.CbTree_MatPositionNumber = New DevComponents.DotNetBar.Controls.ComboTree()
        Me.Btn_ClearCbb_Employee = New DevComponents.DotNetBar.ButtonX()
        CType(Me.DateTimeInput_DateFrom,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DoubleInput_Price,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DoubleInput_Quantity,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DateTimeInput_DateTo,System.ComponentModel.ISupportInitialize).BeginInit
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
        Me.LabelX1.Location = New System.Drawing.Point(4, 50)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(75, 20)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Positions-Nr.:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Cbb_Employee
        '
        Me.Cbb_Employee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_Employee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_Employee.DisplayMember = "Text"
        Me.Cbb_Employee.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_Employee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_Employee.FormattingEnabled = true
        Me.Cbb_Employee.ItemHeight = 15
        Me.Cbb_Employee.Location = New System.Drawing.Point(461, 50)
        Me.Cbb_Employee.Name = "Cbb_Employee"
        Me.Cbb_Employee.Size = New System.Drawing.Size(260, 21)
        Me.Cbb_Employee.Sorted = true
        Me.Cbb_Employee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_Employee.TabIndex = 1
        Me.Cbb_Employee.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Cbb_Employee.WatermarkText = "eingesetzten Mitarbeiter auswählen"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.ForeColor = System.Drawing.Color.Red
        Me.LabelX2.Location = New System.Drawing.Point(4, 5)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(75, 20)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 5
        Me.LabelX2.Text = "Datum von"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DateTimeInput_DateFrom
        '
        '
        '
        '
        Me.DateTimeInput_DateFrom.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput_DateFrom.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateFrom.ButtonCustom.Image = Global.ProStruktura.My.Resources.Resources.calendar_today
        Me.DateTimeInput_DateFrom.ButtonCustom.Text = "heute"
        Me.DateTimeInput_DateFrom.ButtonCustom.Visible = true
        Me.DateTimeInput_DateFrom.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput_DateFrom.ButtonDropDown.Visible = true
        Me.DateTimeInput_DateFrom.CustomFormat = "dd.MM.yyyy HH:mm"
        Me.DateTimeInput_DateFrom.DateTimeSelectorVisibility = DevComponents.Editors.DateTimeAdv.eDateTimeSelectorVisibility.Both
        Me.DateTimeInput_DateFrom.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput_DateFrom.IsPopupCalendarOpen = false
        Me.DateTimeInput_DateFrom.Location = New System.Drawing.Point(80, 5)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput_DateFrom.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateFrom.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput_DateFrom.MonthCalendar.ClearButtonVisible = true
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.AnnualMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.AnnualMarker.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.Today.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.Today.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.Weekend.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.WeeklyMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateFrom.MonthCalendar.Colors.WeeklyMarker.BackColor2 = System.Drawing.Color.White
        '
        '
        '
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput_DateFrom.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateFrom.MonthCalendar.DayClickAutoClosePopup = false
        Me.DateTimeInput_DateFrom.MonthCalendar.DisplayMonth = New Date(2017, 11, 1, 0, 0, 0, 0)
        Me.DateTimeInput_DateFrom.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput_DateFrom.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput_DateFrom.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_DateFrom.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput_DateFrom.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateFrom.MonthCalendar.ShowWeekNumbers = true
        Me.DateTimeInput_DateFrom.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput_DateFrom.Name = "DateTimeInput_DateFrom"
        Me.DateTimeInput_DateFrom.Size = New System.Drawing.Size(185, 20)
        Me.DateTimeInput_DateFrom.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput_DateFrom.TabIndex = 6
        Me.DateTimeInput_DateFrom.Value = New Date(2017, 11, 1, 17, 48, 25, 0)
        '
        'Tb_WeekFrom
        '
        '
        '
        '
        Me.Tb_WeekFrom.Border.Class = "TextBoxBorder"
        Me.Tb_WeekFrom.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_WeekFrom.Location = New System.Drawing.Point(267, 5)
        Me.Tb_WeekFrom.Name = "Tb_WeekFrom"
        Me.Tb_WeekFrom.PreventEnterBeep = true
        Me.Tb_WeekFrom.ReadOnly = true
        Me.Tb_WeekFrom.Size = New System.Drawing.Size(59, 20)
        Me.Tb_WeekFrom.TabIndex = 7
        Me.Tb_WeekFrom.TabStop = false
        Me.Tb_WeekFrom.Text = "2017-W22"
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.ForeColor = System.Drawing.Color.Red
        Me.LabelX3.Location = New System.Drawing.Point(4, 104)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(75, 20)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 8
        Me.LabelX3.Text = "Preis:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.ForeColor = System.Drawing.Color.Red
        Me.LabelX5.Location = New System.Drawing.Point(4, 127)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(75, 20)
        Me.LabelX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX5.TabIndex = 10
        Me.LabelX5.Text = "Einheit:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.ForeColor = System.Drawing.Color.Red
        Me.LabelX6.Location = New System.Drawing.Point(4, 27)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(75, 20)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 3
        Me.LabelX6.Text = "Bezeichnung:"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Red
        Me.LabelX4.Location = New System.Drawing.Point(328, 5)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(17, 20)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 71
        Me.LabelX4.Text = "bis"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.Location = New System.Drawing.Point(396, 50)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(64, 20)
        Me.LabelX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX7.TabIndex = 73
        Me.LabelX7.Text = "Mitarbeiter:"
        Me.LabelX7.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Factor
        '
        '
        '
        '
        Me.Tb_Factor.Border.Class = "TextBoxBorder"
        Me.Tb_Factor.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Factor.Location = New System.Drawing.Point(284, 104)
        Me.Tb_Factor.Name = "Tb_Factor"
        Me.Tb_Factor.PreventEnterBeep = true
        Me.Tb_Factor.Size = New System.Drawing.Size(29, 20)
        Me.Tb_Factor.TabIndex = 75
        Me.Tb_Factor.Visible = false
        Me.Tb_Factor.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_Factor.WatermarkText = "0"
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.ForeColor = System.Drawing.Color.Red
        Me.LabelX8.Location = New System.Drawing.Point(199, 104)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(84, 20)
        Me.LabelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX8.TabIndex = 74
        Me.LabelX8.Text = "Faktor:"
        Me.LabelX8.TextAlignment = System.Drawing.StringAlignment.Far
        Me.LabelX8.Visible = false
        '
        'Tb_Description
        '
        '
        '
        '
        Me.Tb_Description.Border.Class = "TextBoxBorder"
        Me.Tb_Description.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_Description.Location = New System.Drawing.Point(80, 81)
        Me.Tb_Description.Name = "Tb_Description"
        Me.Tb_Description.PreventEnterBeep = true
        Me.Tb_Description.Size = New System.Drawing.Size(665, 20)
        Me.Tb_Description.TabIndex = 77
        Me.Tb_Description.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.Location = New System.Drawing.Point(4, 81)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(75, 20)
        Me.LabelX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX9.TabIndex = 76
        Me.LabelX9.Text = "Beschreibung:"
        Me.LabelX9.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DoubleInput_Price
        '
        Me.DoubleInput_Price.AutoOverwrite = true
        '
        '
        '
        Me.DoubleInput_Price.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DoubleInput_Price.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DoubleInput_Price.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DoubleInput_Price.DisplayFormat = "#,###0.00 €"
        Me.DoubleInput_Price.Increment = 1R
        Me.DoubleInput_Price.Location = New System.Drawing.Point(80, 104)
        Me.DoubleInput_Price.MinValue = 0R
        Me.DoubleInput_Price.Name = "DoubleInput_Price"
        Me.DoubleInput_Price.ShowUpDown = true
        Me.DoubleInput_Price.Size = New System.Drawing.Size(81, 20)
        Me.DoubleInput_Price.TabIndex = 78
        Me.DoubleInput_Price.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.DoubleInput_Price.WatermarkText = "Preis"
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.ForeColor = System.Drawing.Color.Red
        Me.LabelX10.Location = New System.Drawing.Point(199, 127)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(84, 20)
        Me.LabelX10.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX10.TabIndex = 10
        Me.LabelX10.Text = "Anzahl:"
        Me.LabelX10.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DoubleInput_Quantity
        '
        '
        '
        '
        Me.DoubleInput_Quantity.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DoubleInput_Quantity.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DoubleInput_Quantity.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DoubleInput_Quantity.Increment = 1R
        Me.DoubleInput_Quantity.Location = New System.Drawing.Point(284, 127)
        Me.DoubleInput_Quantity.Name = "DoubleInput_Quantity"
        Me.DoubleInput_Quantity.ShowUpDown = true
        Me.DoubleInput_Quantity.Size = New System.Drawing.Size(80, 20)
        Me.DoubleInput_Quantity.TabIndex = 79
        Me.DoubleInput_Quantity.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.DoubleInput_Quantity.WatermarkText = "Anzahl"
        '
        'Cb_Unit
        '
        Me.Cb_Unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cb_Unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cb_Unit.DisplayMember = "Text"
        Me.Cb_Unit.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cb_Unit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cb_Unit.FormattingEnabled = true
        Me.Cb_Unit.ItemHeight = 15
        Me.Cb_Unit.Location = New System.Drawing.Point(80, 127)
        Me.Cb_Unit.Name = "Cb_Unit"
        Me.Cb_Unit.Size = New System.Drawing.Size(81, 21)
        Me.Cb_Unit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cb_Unit.TabIndex = 82
        Me.Cb_Unit.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Cb_Unit.WatermarkText = "Einheit"
        '
        'Tb_WeekTo
        '
        '
        '
        '
        Me.Tb_WeekTo.Border.Class = "TextBoxBorder"
        Me.Tb_WeekTo.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_WeekTo.Location = New System.Drawing.Point(534, 5)
        Me.Tb_WeekTo.Name = "Tb_WeekTo"
        Me.Tb_WeekTo.PreventEnterBeep = true
        Me.Tb_WeekTo.ReadOnly = true
        Me.Tb_WeekTo.Size = New System.Drawing.Size(59, 20)
        Me.Tb_WeekTo.TabIndex = 83
        Me.Tb_WeekTo.TabStop = false
        Me.Tb_WeekTo.Text = "2017-W22"
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'Tb_FreeText
        '
        '
        '
        '
        Me.Tb_FreeText.Border.Class = "TextBoxBorder"
        Me.Tb_FreeText.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_FreeText.Location = New System.Drawing.Point(396, 27)
        Me.Tb_FreeText.Name = "Tb_FreeText"
        Me.Tb_FreeText.PreventEnterBeep = true
        Me.Tb_FreeText.ReadOnly = true
        Me.Tb_FreeText.Size = New System.Drawing.Size(349, 20)
        Me.Tb_FreeText.TabIndex = 85
        Me.Tb_FreeText.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_FreeText.WordWrap = false
        '
        'DateTimeInput_DateTo
        '
        '
        '
        '
        Me.DateTimeInput_DateTo.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput_DateTo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateTo.ButtonCustom.Image = Global.ProStruktura.My.Resources.Resources.calendar_today
        Me.DateTimeInput_DateTo.ButtonCustom.Text = "heute"
        Me.DateTimeInput_DateTo.ButtonCustom.Visible = true
        Me.DateTimeInput_DateTo.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput_DateTo.ButtonDropDown.Visible = true
        Me.DateTimeInput_DateTo.CustomFormat = "dd.MM.yyyy HH:mm"
        Me.DateTimeInput_DateTo.DateTimeSelectorVisibility = DevComponents.Editors.DateTimeAdv.eDateTimeSelectorVisibility.Both
        Me.DateTimeInput_DateTo.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput_DateTo.IsPopupCalendarOpen = false
        Me.DateTimeInput_DateTo.Location = New System.Drawing.Point(347, 5)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput_DateTo.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateTo.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput_DateTo.MonthCalendar.ClearButtonVisible = true
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.AnnualMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.AnnualMarker.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.Today.BackColor = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.Today.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.Weekend.BackColor2 = System.Drawing.Color.White
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.WeeklyMarker.BackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(192,Byte),Integer))
        Me.DateTimeInput_DateTo.MonthCalendar.Colors.WeeklyMarker.BackColor2 = System.Drawing.Color.White
        '
        '
        '
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput_DateTo.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateTo.MonthCalendar.DayClickAutoClosePopup = false
        Me.DateTimeInput_DateTo.MonthCalendar.DisplayMonth = New Date(2017, 11, 1, 0, 0, 0, 0)
        Me.DateTimeInput_DateTo.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput_DateTo.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput_DateTo.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput_DateTo.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput_DateTo.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput_DateTo.MonthCalendar.ShowWeekNumbers = true
        Me.DateTimeInput_DateTo.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput_DateTo.Name = "DateTimeInput_DateTo"
        Me.DateTimeInput_DateTo.Size = New System.Drawing.Size(185, 20)
        Me.DateTimeInput_DateTo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput_DateTo.TabIndex = 86
        Me.DateTimeInput_DateTo.Value = New Date(2017, 11, 1, 17, 48, 25, 0)
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(651, 124)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(94, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 69
        Me.Btn_Close.Text = "Schliessen"
        '
        'Btn_SaveClose
        '
        Me.Btn_SaveClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveClose.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_SaveClose.Location = New System.Drawing.Point(469, 124)
        Me.Btn_SaveClose.Name = "Btn_SaveClose"
        Me.Btn_SaveClose.Size = New System.Drawing.Size(176, 23)
        Me.Btn_SaveClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveClose.TabIndex = 68
        Me.Btn_SaveClose.Text = "Speichern && schliessen"
        '
        'CbTree_MatName
        '
        Me.CbTree_MatName.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.CbTree_MatName.BackgroundStyle.Class = "TextBoxBorder"
        Me.CbTree_MatName.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CbTree_MatName.ButtonDropDown.Visible = true
        Me.CbTree_MatName.DropDownHeight = 300
        Me.CbTree_MatName.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.CbTree_MatName.Location = New System.Drawing.Point(80, 27)
        Me.CbTree_MatName.Name = "CbTree_MatName"
        Me.CbTree_MatName.Size = New System.Drawing.Size(313, 21)
        Me.CbTree_MatName.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.CbTree_MatName.TabIndex = 87
        Me.CbTree_MatName.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.CbTree_MatName.WatermarkText = "Material über Bezeichnung auswählen."
        '
        'CbTree_MatPositionNumber
        '
        Me.CbTree_MatPositionNumber.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.CbTree_MatPositionNumber.BackgroundStyle.Class = "TextBoxBorder"
        Me.CbTree_MatPositionNumber.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CbTree_MatPositionNumber.ButtonDropDown.Visible = true
        Me.CbTree_MatPositionNumber.DropDownHeight = 300
        Me.CbTree_MatPositionNumber.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.CbTree_MatPositionNumber.Location = New System.Drawing.Point(80, 49)
        Me.CbTree_MatPositionNumber.Name = "CbTree_MatPositionNumber"
        Me.CbTree_MatPositionNumber.Size = New System.Drawing.Size(313, 21)
        Me.CbTree_MatPositionNumber.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.CbTree_MatPositionNumber.TabIndex = 88
        Me.CbTree_MatPositionNumber.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.CbTree_MatPositionNumber.WatermarkText = "Material über Positionsnummer auswählen."
        '
        'Btn_ClearCbb_Employee
        '
        Me.Btn_ClearCbb_Employee.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ClearCbb_Employee.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ClearCbb_Employee.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_ClearCbb_Employee.Location = New System.Drawing.Point(724, 50)
        Me.Btn_ClearCbb_Employee.Name = "Btn_ClearCbb_Employee"
        Me.Btn_ClearCbb_Employee.Size = New System.Drawing.Size(21, 21)
        Me.Btn_ClearCbb_Employee.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ClearCbb_Employee.TabIndex = 89
        '
        'frmEditMaterial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(750, 155)
        Me.ControlBox = false
        Me.Controls.Add(Me.Btn_ClearCbb_Employee)
        Me.Controls.Add(Me.CbTree_MatPositionNumber)
        Me.Controls.Add(Me.CbTree_MatName)
        Me.Controls.Add(Me.DateTimeInput_DateTo)
        Me.Controls.Add(Me.Tb_FreeText)
        Me.Controls.Add(Me.Tb_WeekTo)
        Me.Controls.Add(Me.Cb_Unit)
        Me.Controls.Add(Me.DoubleInput_Quantity)
        Me.Controls.Add(Me.DoubleInput_Price)
        Me.Controls.Add(Me.Tb_Description)
        Me.Controls.Add(Me.LabelX9)
        Me.Controls.Add(Me.Tb_Factor)
        Me.Controls.Add(Me.LabelX8)
        Me.Controls.Add(Me.LabelX7)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.LabelX6)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.Btn_SaveClose)
        Me.Controls.Add(Me.Tb_WeekFrom)
        Me.Controls.Add(Me.DateTimeInput_DateFrom)
        Me.Controls.Add(Me.Cbb_Employee)
        Me.Controls.Add(Me.LabelX10)
        Me.Controls.Add(Me.LabelX5)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.LabelX1)
        Me.DoubleBuffered = true
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.MinimumSize = New System.Drawing.Size(760, 165)
        Me.Name = "frmEditMaterial"
        Me.ShowIcon = false
        Me.ShowInTaskbar = false
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.TitleText = "Material bearbeiten"
        CType(Me.DateTimeInput_DateFrom,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DoubleInput_Price,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DoubleInput_Quantity,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DateTimeInput_DateTo,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Cbb_Employee As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DateTimeInput_DateFrom As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents Tb_WeekFrom As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Btn_SaveClose As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Factor As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Description As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DoubleInput_Price As DevComponents.Editors.DoubleInput
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DoubleInput_Quantity As DevComponents.Editors.DoubleInput
    Friend WithEvents Cb_Unit As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Tb_WeekTo As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents Tb_FreeText As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents DateTimeInput_DateTo As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents CbTree_MatName As DevComponents.DotNetBar.Controls.ComboTree
    Friend WithEvents CbTree_MatPositionNumber As DevComponents.DotNetBar.Controls.ComboTree
    Friend WithEvents Btn_ClearCbb_Employee As DevComponents.DotNetBar.ButtonX
End Class
