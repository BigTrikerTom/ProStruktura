<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_Reporting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Reporting))
        Me.Btn_CreateReporting = New DevComponents.DotNetBar.ButtonX()
        Me.ProgressBarX1 = New DevComponents.DotNetBar.Controls.ProgressBarX()
        Me.Iin_ReportingNumberTo = New DevComponents.Editors.IntegerInput()
        Me.Iin_ReportingNumberFrom = New DevComponents.Editors.IntegerInput()
        Me.Dti_ReportingDateTo = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.Dti_ReportingDateFrom = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.RBtnSelectReporting3 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.RBtnSelectReporting2 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.RBtnSelectReporting1 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Cbb_ReportingSelectMonth = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Cbb_ReportingSelectYear = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX99 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_ReportingSelectCustomer = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.CircularProgress5 = New DevComponents.DotNetBar.Controls.CircularProgress()
        Me.PdfViewer_Reporting = New PdfiumViewer.PdfViewer()
        Me.Btn_Reporting_PdfFitWidth = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_PdfFitHeight = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_PdfFitBest = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_ShowPDF = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_PrintPDF = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_PdfSendMail = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Reporting_OpenPDFPath = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        CType(Me.Iin_ReportingNumberTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Iin_ReportingNumberFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dti_ReportingDateTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dti_ReportingDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Btn_CreateReporting
        '
        Me.Btn_CreateReporting.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_CreateReporting.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_CreateReporting.Image = Global.ProStruktura.My.Resources.Resources.reports_16
        Me.Btn_CreateReporting.Location = New System.Drawing.Point(187, 141)
        Me.Btn_CreateReporting.Name = "Btn_CreateReporting"
        Me.Btn_CreateReporting.Size = New System.Drawing.Size(105, 23)
        Me.Btn_CreateReporting.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_CreateReporting.TabIndex = 14
        Me.Btn_CreateReporting.Text = "Auswerten"
        '
        'ProgressBarX1
        '
        '
        '
        '
        Me.ProgressBarX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ProgressBarX1.Location = New System.Drawing.Point(12, 141)
        Me.ProgressBarX1.Name = "ProgressBarX1"
        Me.ProgressBarX1.Size = New System.Drawing.Size(280, 22)
        Me.ProgressBarX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ProgressBarX1.TabIndex = 13
        Me.ProgressBarX1.TextVisible = True
        '
        'Iin_ReportingNumberTo
        '
        '
        '
        '
        Me.Iin_ReportingNumberTo.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Iin_ReportingNumberTo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Iin_ReportingNumberTo.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Iin_ReportingNumberTo.Location = New System.Drawing.Point(210, 115)
        Me.Iin_ReportingNumberTo.Name = "Iin_ReportingNumberTo"
        Me.Iin_ReportingNumberTo.ShowUpDown = True
        Me.Iin_ReportingNumberTo.Size = New System.Drawing.Size(82, 20)
        Me.Iin_ReportingNumberTo.TabIndex = 12
        '
        'Iin_ReportingNumberFrom
        '
        '
        '
        '
        Me.Iin_ReportingNumberFrom.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Iin_ReportingNumberFrom.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Iin_ReportingNumberFrom.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Iin_ReportingNumberFrom.Location = New System.Drawing.Point(122, 115)
        Me.Iin_ReportingNumberFrom.Name = "Iin_ReportingNumberFrom"
        Me.Iin_ReportingNumberFrom.ShowUpDown = True
        Me.Iin_ReportingNumberFrom.Size = New System.Drawing.Size(82, 20)
        Me.Iin_ReportingNumberFrom.TabIndex = 11
        '
        'Dti_ReportingDateTo
        '
        '
        '
        '
        Me.Dti_ReportingDateTo.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dti_ReportingDateTo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateTo.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dti_ReportingDateTo.ButtonDropDown.Visible = True
        Me.Dti_ReportingDateTo.CustomFormat = "dd.MM.yyyy"
        Me.Dti_ReportingDateTo.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.Dti_ReportingDateTo.IsPopupCalendarOpen = False
        Me.Dti_ReportingDateTo.Location = New System.Drawing.Point(210, 89)
        '
        '
        '
        '
        '
        '
        Me.Dti_ReportingDateTo.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateTo.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dti_ReportingDateTo.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dti_ReportingDateTo.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateTo.MonthCalendar.DisplayMonth = New Date(2018, 4, 1, 0, 0, 0, 0)
        Me.Dti_ReportingDateTo.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.Dti_ReportingDateTo.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dti_ReportingDateTo.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_ReportingDateTo.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dti_ReportingDateTo.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateTo.MonthCalendar.ShowWeekNumbers = True
        Me.Dti_ReportingDateTo.MonthCalendar.TodayButtonVisible = True
        Me.Dti_ReportingDateTo.Name = "Dti_ReportingDateTo"
        Me.Dti_ReportingDateTo.Size = New System.Drawing.Size(82, 20)
        Me.Dti_ReportingDateTo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dti_ReportingDateTo.TabIndex = 9
        '
        'Dti_ReportingDateFrom
        '
        '
        '
        '
        Me.Dti_ReportingDateFrom.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dti_ReportingDateFrom.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateFrom.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dti_ReportingDateFrom.ButtonDropDown.Visible = True
        Me.Dti_ReportingDateFrom.CustomFormat = "dd.MM.yyyy"
        Me.Dti_ReportingDateFrom.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.Dti_ReportingDateFrom.IsPopupCalendarOpen = False
        Me.Dti_ReportingDateFrom.Location = New System.Drawing.Point(122, 89)
        '
        '
        '
        '
        '
        '
        Me.Dti_ReportingDateFrom.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateFrom.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dti_ReportingDateFrom.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dti_ReportingDateFrom.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateFrom.MonthCalendar.DisplayMonth = New Date(2018, 4, 1, 0, 0, 0, 0)
        Me.Dti_ReportingDateFrom.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.Dti_ReportingDateFrom.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dti_ReportingDateFrom.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_ReportingDateFrom.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dti_ReportingDateFrom.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_ReportingDateFrom.MonthCalendar.ShowWeekNumbers = True
        Me.Dti_ReportingDateFrom.MonthCalendar.TodayButtonVisible = True
        Me.Dti_ReportingDateFrom.Name = "Dti_ReportingDateFrom"
        Me.Dti_ReportingDateFrom.Size = New System.Drawing.Size(82, 20)
        Me.Dti_ReportingDateFrom.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dti_ReportingDateFrom.TabIndex = 8
        Me.Dti_ReportingDateFrom.TimeSelectorType = DevComponents.Editors.DateTimeAdv.eTimeSelectorType.TouchStyle
        '
        'RBtnSelectReporting3
        '
        Me.RBtnSelectReporting3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.RBtnSelectReporting3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.RBtnSelectReporting3.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.RBtnSelectReporting3.Location = New System.Drawing.Point(12, 115)
        Me.RBtnSelectReporting3.Name = "RBtnSelectReporting3"
        Me.RBtnSelectReporting3.Size = New System.Drawing.Size(108, 20)
        Me.RBtnSelectReporting3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.RBtnSelectReporting3.TabIndex = 10
        Me.RBtnSelectReporting3.Text = "Nummer von / bis"
        '
        'RBtnSelectReporting2
        '
        Me.RBtnSelectReporting2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.RBtnSelectReporting2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.RBtnSelectReporting2.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.RBtnSelectReporting2.Location = New System.Drawing.Point(12, 89)
        Me.RBtnSelectReporting2.Name = "RBtnSelectReporting2"
        Me.RBtnSelectReporting2.Size = New System.Drawing.Size(108, 20)
        Me.RBtnSelectReporting2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.RBtnSelectReporting2.TabIndex = 7
        Me.RBtnSelectReporting2.Text = "Datum von / bis"
        '
        'RBtnSelectReporting1
        '
        Me.RBtnSelectReporting1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.RBtnSelectReporting1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.RBtnSelectReporting1.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.RBtnSelectReporting1.Location = New System.Drawing.Point(12, 63)
        Me.RBtnSelectReporting1.Name = "RBtnSelectReporting1"
        Me.RBtnSelectReporting1.Size = New System.Drawing.Size(108, 20)
        Me.RBtnSelectReporting1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.RBtnSelectReporting1.TabIndex = 4
        Me.RBtnSelectReporting1.Text = "Jahr / Monat"
        '
        'Cbb_ReportingSelectMonth
        '
        Me.Cbb_ReportingSelectMonth.DisplayMember = "Text"
        Me.Cbb_ReportingSelectMonth.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_ReportingSelectMonth.FormattingEnabled = True
        Me.Cbb_ReportingSelectMonth.ItemHeight = 14
        Me.Cbb_ReportingSelectMonth.Location = New System.Drawing.Point(178, 63)
        Me.Cbb_ReportingSelectMonth.Name = "Cbb_ReportingSelectMonth"
        Me.Cbb_ReportingSelectMonth.Size = New System.Drawing.Size(58, 20)
        Me.Cbb_ReportingSelectMonth.Sorted = True
        Me.Cbb_ReportingSelectMonth.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_ReportingSelectMonth.TabIndex = 6
        Me.Cbb_ReportingSelectMonth.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Cbb_ReportingSelectMonth.WatermarkText = "Monat"
        '
        'Cbb_ReportingSelectYear
        '
        Me.Cbb_ReportingSelectYear.DisplayMember = "Text"
        Me.Cbb_ReportingSelectYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_ReportingSelectYear.FormattingEnabled = True
        Me.Cbb_ReportingSelectYear.ItemHeight = 14
        Me.Cbb_ReportingSelectYear.Location = New System.Drawing.Point(122, 63)
        Me.Cbb_ReportingSelectYear.Name = "Cbb_ReportingSelectYear"
        Me.Cbb_ReportingSelectYear.Size = New System.Drawing.Size(50, 20)
        Me.Cbb_ReportingSelectYear.Sorted = True
        Me.Cbb_ReportingSelectYear.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_ReportingSelectYear.TabIndex = 5
        Me.Cbb_ReportingSelectYear.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Cbb_ReportingSelectYear.WatermarkText = "Jahr"
        '
        'LabelX99
        '
        Me.LabelX99.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX99.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX99.Location = New System.Drawing.Point(12, 36)
        Me.LabelX99.Name = "LabelX99"
        Me.LabelX99.Size = New System.Drawing.Size(40, 20)
        Me.LabelX99.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX99.TabIndex = 2
        Me.LabelX99.Text = "Kunde:"
        Me.LabelX99.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Cbb_ReportingSelectCustomer
        '
        Me.Cbb_ReportingSelectCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_ReportingSelectCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_ReportingSelectCustomer.DisplayMember = "Text"
        Me.Cbb_ReportingSelectCustomer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_ReportingSelectCustomer.FormattingEnabled = True
        Me.Cbb_ReportingSelectCustomer.ItemHeight = 15
        Me.Cbb_ReportingSelectCustomer.Location = New System.Drawing.Point(54, 36)
        Me.Cbb_ReportingSelectCustomer.Name = "Cbb_ReportingSelectCustomer"
        Me.Cbb_ReportingSelectCustomer.Size = New System.Drawing.Size(238, 21)
        Me.Cbb_ReportingSelectCustomer.Sorted = True
        Me.Cbb_ReportingSelectCustomer.TabIndex = 3
        '
        'CircularProgress5
        '
        Me.CircularProgress5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.CircularProgress5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CircularProgress5.Location = New System.Drawing.Point(54, 169)
        Me.CircularProgress5.Name = "CircularProgress5"
        Me.CircularProgress5.ProgressColor = System.Drawing.Color.DarkBlue
        Me.CircularProgress5.Size = New System.Drawing.Size(171, 177)
        Me.CircularProgress5.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP
        Me.CircularProgress5.TabIndex = 16
        Me.CircularProgress5.Visible = False
        '
        'PdfViewer_Reporting
        '
        Me.PdfViewer_Reporting.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PdfViewer_Reporting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PdfViewer_Reporting.Location = New System.Drawing.Point(298, 36)
        Me.PdfViewer_Reporting.Name = "PdfViewer_Reporting"
        Me.PdfViewer_Reporting.ShowBookmarks = False
        Me.PdfViewer_Reporting.ShowToolbar = False
        Me.PdfViewer_Reporting.Size = New System.Drawing.Size(573, 281)
        Me.PdfViewer_Reporting.TabIndex = 15
        Me.PdfViewer_Reporting.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        '
        'Btn_Reporting_PdfFitWidth
        '
        Me.Btn_Reporting_PdfFitWidth.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_PdfFitWidth.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_PdfFitWidth.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_PdfFitWidth.Image = Global.ProStruktura.My.Resources.Resources.FitWidth_16
        Me.Btn_Reporting_PdfFitWidth.Location = New System.Drawing.Point(553, 323)
        Me.Btn_Reporting_PdfFitWidth.Name = "Btn_Reporting_PdfFitWidth"
        Me.Btn_Reporting_PdfFitWidth.Size = New System.Drawing.Size(23, 23)
        Me.Btn_Reporting_PdfFitWidth.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_PdfFitWidth.TabIndex = 21
        Me.Btn_Reporting_PdfFitWidth.Tooltip = "In Seitenbreite einpassen"
        '
        'Btn_Reporting_PdfFitHeight
        '
        Me.Btn_Reporting_PdfFitHeight.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_PdfFitHeight.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_PdfFitHeight.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_PdfFitHeight.Image = Global.ProStruktura.My.Resources.Resources.FitHeight_16
        Me.Btn_Reporting_PdfFitHeight.Location = New System.Drawing.Point(524, 323)
        Me.Btn_Reporting_PdfFitHeight.Name = "Btn_Reporting_PdfFitHeight"
        Me.Btn_Reporting_PdfFitHeight.Size = New System.Drawing.Size(23, 23)
        Me.Btn_Reporting_PdfFitHeight.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_PdfFitHeight.TabIndex = 20
        Me.Btn_Reporting_PdfFitHeight.Tooltip = "In Seitenhöhe einpassen"
        '
        'Btn_Reporting_PdfFitBest
        '
        Me.Btn_Reporting_PdfFitBest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_PdfFitBest.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_PdfFitBest.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_PdfFitBest.Image = Global.ProStruktura.My.Resources.Resources.FitBest_16
        Me.Btn_Reporting_PdfFitBest.Location = New System.Drawing.Point(495, 323)
        Me.Btn_Reporting_PdfFitBest.Name = "Btn_Reporting_PdfFitBest"
        Me.Btn_Reporting_PdfFitBest.Size = New System.Drawing.Size(23, 23)
        Me.Btn_Reporting_PdfFitBest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_PdfFitBest.TabIndex = 19
        Me.Btn_Reporting_PdfFitBest.Tooltip = "Ganzes Dokument einpassen"
        '
        'Btn_Reporting_ShowPDF
        '
        Me.Btn_Reporting_ShowPDF.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_ShowPDF.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_ShowPDF.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_ShowPDF.Image = Global.ProStruktura.My.Resources.Resources.pdf_16
        Me.Btn_Reporting_ShowPDF.Location = New System.Drawing.Point(298, 323)
        Me.Btn_Reporting_ShowPDF.Name = "Btn_Reporting_ShowPDF"
        Me.Btn_Reporting_ShowPDF.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Reporting_ShowPDF.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_ShowPDF.TabIndex = 17
        Me.Btn_Reporting_ShowPDF.Text = "Anzeigen"
        Me.Btn_Reporting_ShowPDF.Tooltip = "PDF im grossen Betrachter anzeigen."
        '
        'Btn_Reporting_PrintPDF
        '
        Me.Btn_Reporting_PrintPDF.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_PrintPDF.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_PrintPDF.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_PrintPDF.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_Reporting_PrintPDF.Location = New System.Drawing.Point(388, 323)
        Me.Btn_Reporting_PrintPDF.Name = "Btn_Reporting_PrintPDF"
        Me.Btn_Reporting_PrintPDF.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Reporting_PrintPDF.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_PrintPDF.TabIndex = 18
        Me.Btn_Reporting_PrintPDF.Text = "Drucken"
        Me.Btn_Reporting_PrintPDF.Tooltip = "PDF drucken"
        '
        'Btn_Reporting_PdfSendMail
        '
        Me.Btn_Reporting_PdfSendMail.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_PdfSendMail.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_PdfSendMail.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_PdfSendMail.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_Reporting_PdfSendMail.Location = New System.Drawing.Point(697, 323)
        Me.Btn_Reporting_PdfSendMail.Name = "Btn_Reporting_PdfSendMail"
        Me.Btn_Reporting_PdfSendMail.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Reporting_PdfSendMail.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_PdfSendMail.TabIndex = 22
        Me.Btn_Reporting_PdfSendMail.Text = "Email"
        Me.Btn_Reporting_PdfSendMail.Tooltip = "PDF per Email versenden"
        '
        'Btn_Reporting_OpenPDFPath
        '
        Me.Btn_Reporting_OpenPDFPath.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Reporting_OpenPDFPath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Reporting_OpenPDFPath.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Reporting_OpenPDFPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_Reporting_OpenPDFPath.Location = New System.Drawing.Point(787, 323)
        Me.Btn_Reporting_OpenPDFPath.Name = "Btn_Reporting_OpenPDFPath"
        Me.Btn_Reporting_OpenPDFPath.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Reporting_OpenPDFPath.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Reporting_OpenPDFPath.TabIndex = 23
        Me.Btn_Reporting_OpenPDFPath.Text = "Pfad öffnen"
        Me.Btn_Reporting_OpenPDFPath.Tooltip = "Pfad im Windows-Explorer öffnen"
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(780, 4)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 1
        Me.Btn_Close.Text = "schliessen"
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX8.Location = New System.Drawing.Point(0, 0)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(875, 30)
        Me.LabelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX8.TabIndex = 0
        Me.LabelX8.Text = "Auswertung"
        Me.LabelX8.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'frmMDI_Reporting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(875, 358)
        Me.ControlBox = False
        Me.Controls.Add(Me.Cbb_ReportingSelectMonth)
        Me.Controls.Add(Me.CircularProgress5)
        Me.Controls.Add(Me.Cbb_ReportingSelectCustomer)
        Me.Controls.Add(Me.Btn_Reporting_PdfFitWidth)
        Me.Controls.Add(Me.Btn_CreateReporting)
        Me.Controls.Add(Me.ProgressBarX1)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.Iin_ReportingNumberTo)
        Me.Controls.Add(Me.Btn_Reporting_PdfFitHeight)
        Me.Controls.Add(Me.Iin_ReportingNumberFrom)
        Me.Controls.Add(Me.Dti_ReportingDateTo)
        Me.Controls.Add(Me.Btn_Reporting_PdfFitBest)
        Me.Controls.Add(Me.Dti_ReportingDateFrom)
        Me.Controls.Add(Me.LabelX8)
        Me.Controls.Add(Me.RBtnSelectReporting3)
        Me.Controls.Add(Me.Btn_Reporting_ShowPDF)
        Me.Controls.Add(Me.RBtnSelectReporting2)
        Me.Controls.Add(Me.Btn_Reporting_PrintPDF)
        Me.Controls.Add(Me.RBtnSelectReporting1)
        Me.Controls.Add(Me.PdfViewer_Reporting)
        Me.Controls.Add(Me.Cbb_ReportingSelectYear)
        Me.Controls.Add(Me.Btn_Reporting_PdfSendMail)
        Me.Controls.Add(Me.LabelX99)
        Me.Controls.Add(Me.Btn_Reporting_OpenPDFPath)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMDI_Reporting"
        Me.ShowInTaskbar = False
        Me.Text = "Auswertung"
        CType(Me.Iin_ReportingNumberTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Iin_ReportingNumberFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dti_ReportingDateTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dti_ReportingDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Btn_CreateReporting As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ProgressBarX1 As DevComponents.DotNetBar.Controls.ProgressBarX
    Friend WithEvents Iin_ReportingNumberTo As DevComponents.Editors.IntegerInput
    Friend WithEvents Iin_ReportingNumberFrom As DevComponents.Editors.IntegerInput
    Friend WithEvents Dti_ReportingDateTo As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents Dti_ReportingDateFrom As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents RBtnSelectReporting3 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents RBtnSelectReporting2 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents RBtnSelectReporting1 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Cbb_ReportingSelectMonth As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_ReportingSelectYear As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX99 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Cbb_ReportingSelectCustomer As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents CircularProgress5 As DevComponents.DotNetBar.Controls.CircularProgress
    Friend WithEvents PdfViewer_Reporting As PdfiumViewer.PdfViewer
    Friend WithEvents Btn_Reporting_PdfFitWidth As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_PdfFitHeight As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_PdfFitBest As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_ShowPDF As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_PrintPDF As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_PdfSendMail As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Reporting_OpenPDFPath As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
End Class
