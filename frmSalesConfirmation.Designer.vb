Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSalesConfirmation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesConfirmation))
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Lbl_Headline = New DevComponents.DotNetBar.LabelX()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput1 = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX7 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX14 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX8 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.BtnI_Cancel = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_CreatePDF = New DevComponents.DotNetBar.ButtonItem()
        Me.LblI_isSignature = New DevComponents.DotNetBar.LabelItem()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TextBoxX10 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX15 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX3 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX4 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX5 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX6 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX2 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.TextBoxX20 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX29 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX1 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX25 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX22 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX21 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX16 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX20 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX17 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX19 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX18 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX24 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX9 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX11 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX12 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX13 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX14 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.DblInp_Length = New DevComponents.Editors.DoubleInput()
        Me.DblInp_Width = New DevComponents.Editors.DoubleInput()
        Me.DblInp_Height = New DevComponents.Editors.DoubleInput()
        Me.TextBoxX18 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX19 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX26 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput2 = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX23 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput3 = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX27 = New DevComponents.DotNetBar.LabelX()
        Me.ComboBoxEx1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.SuperTabControl1 = New DevComponents.DotNetBar.SuperTabControl()
        Me.SuperTabControlPanel1 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Btn_CreatePDF = New DevComponents.DotNetBar.ButtonX()
        Me.TextBoxX23 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX34 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX22 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX32 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX21 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX28 = New DevComponents.DotNetBar.LabelX()
        Me.Sgc_OrderPositions = New DevComponents.DotNetBar.SuperGrid.SuperGridControl()
        Me.GCol_Week = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Position = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Identifier = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Description = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Employee = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Unit = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Count = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Price = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Total = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.PictureBox_CompanyLogo = New System.Windows.Forms.PictureBox()
        Me.Sti_CreateOrderConfirmation = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel2 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.PdfViewer1 = New PdfiumViewer.PdfViewer()
        Me.Bar2 = New DevComponents.DotNetBar.Bar()
        Me.Btn_PdfMail = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem6 = New DevComponents.DotNetBar.LabelItem()
        Me.Btn_PdfPrint = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_OpenPdfExplorerPath = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem2 = New DevComponents.DotNetBar.LabelItem()
        Me.Btn_PdfGoFastBackward = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_PdfGoBackward = New DevComponents.DotNetBar.ButtonItem()
        Me.Tb_PagePositionInDoc = New DevComponents.DotNetBar.TextBoxItem()
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem()
        Me.Btn_PdfGoForward = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_PdfGoFastForward = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem3 = New DevComponents.DotNetBar.LabelItem()
        Me.LabelItem4 = New DevComponents.DotNetBar.LabelItem()
        Me.Btn_PdfFitBest = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_PdfFitHeight = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_PdfFitWidth = New DevComponents.DotNetBar.ButtonItem()
        Me.Sti_CreatePDF = New DevComponents.DotNetBar.SuperTabItem()
        Me.TableLayoutPanel3.SuspendLayout
        CType(Me.DateTimeInput1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TableLayoutPanel1.SuspendLayout
        Me.TableLayoutPanel2.SuspendLayout
        CType(Me.DblInp_Length,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DblInp_Width,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DblInp_Height,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DateTimeInput2,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DateTimeInput3,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.SuperTabControl1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuperTabControl1.SuspendLayout
        Me.SuperTabControlPanel1.SuspendLayout
        CType(Me.PictureBox_CompanyLogo,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuperTabControlPanel2.SuspendLayout
        CType(Me.Bar2,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel3.ColumnCount = 7
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 43!))
        Me.TableLayoutPanel3.Controls.Add(Me.Lbl_Headline, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX13, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX1, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX2, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.DateTimeInput1, 4, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX4, 1, 4)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX11, 3, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.TextBoxX7, 4, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX14, 5, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.TextBoxX8, 6, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX3, 1, 2)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(124, 6)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 6
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(1011, 60)
        Me.TableLayoutPanel3.TabIndex = 12
        '
        'Lbl_Headline
        '
        Me.Lbl_Headline.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Headline.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Headline.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_Headline.Font = New System.Drawing.Font("Microsoft Sans Serif", 24!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Lbl_Headline.Location = New System.Drawing.Point(3, 3)
        Me.Lbl_Headline.Name = "Lbl_Headline"
        Me.TableLayoutPanel3.SetRowSpan(Me.Lbl_Headline, 6)
        Me.Lbl_Headline.Size = New System.Drawing.Size(592, 54)
        Me.Lbl_Headline.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Headline.TabIndex = 0
        Me.Lbl_Headline.Text = "Auftrag prüfen"
        Me.Lbl_Headline.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX13
        '
        Me.LabelX13.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX13.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX13.ForeColor = System.Drawing.Color.Red
        Me.LabelX13.Location = New System.Drawing.Point(771, 3)
        Me.LabelX13.Name = "LabelX13"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX13, 3)
        Me.LabelX13.Size = New System.Drawing.Size(89, 20)
        Me.LabelX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX13.TabIndex = 3
        Me.LabelX13.Text = "Bestelldatum:"
        Me.LabelX13.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX1.Location = New System.Drawing.Point(601, 3)
        Me.LabelX1.Name = "LabelX1"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX1, 2)
        Me.LabelX1.Size = New System.Drawing.Size(69, 14)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 1
        Me.LabelX1.Text = "Auftrags-Nr.:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX2.Location = New System.Drawing.Point(676, 3)
        Me.LabelX2.Name = "LabelX2"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX2, 2)
        Me.LabelX2.Size = New System.Drawing.Size(89, 14)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 2
        '
        'DateTimeInput1
        '
        '
        '
        '
        Me.DateTimeInput1.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput1.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput1.ButtonDropDown.Visible = true
        Me.TableLayoutPanel3.SetColumnSpan(Me.DateTimeInput1, 3)
        Me.DateTimeInput1.CustomFormat = "dd.MM.yyyy"
        Me.DateTimeInput1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DateTimeInput1.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput1.IsPopupCalendarOpen = false
        Me.DateTimeInput1.Location = New System.Drawing.Point(866, 3)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput1.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput1.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput1.MonthCalendar.ClearButtonVisible = true
        '
        '
        '
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput1.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput1.MonthCalendar.DisplayMonth = New Date(2017, 10, 1, 0, 0, 0, 0)
        Me.DateTimeInput1.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput1.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput1.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput1.Name = "DateTimeInput1"
        Me.TableLayoutPanel3.SetRowSpan(Me.DateTimeInput1, 3)
        Me.DateTimeInput1.Size = New System.Drawing.Size(142, 20)
        Me.DateTimeInput1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput1.TabIndex = 4
        Me.DateTimeInput1.Value = New Date(2017, 10, 30, 3, 15, 23, 0)
        Me.DateTimeInput1.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.DateTimeInput1.WatermarkText = "Bestelldatum"
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel3.SetColumnSpan(Me.LabelX4, 2)
        Me.LabelX4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX4.Location = New System.Drawing.Point(601, 43)
        Me.LabelX4.Name = "LabelX4"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX4, 2)
        Me.LabelX4.Size = New System.Drawing.Size(164, 14)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 6
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX11
        '
        Me.LabelX11.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX11.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX11.ForeColor = System.Drawing.Color.Red
        Me.LabelX11.Location = New System.Drawing.Point(771, 35)
        Me.LabelX11.Name = "LabelX11"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX11, 3)
        Me.LabelX11.Size = New System.Drawing.Size(89, 20)
        Me.LabelX11.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX11.TabIndex = 7
        Me.LabelX11.Text = "Best. Nr.:"
        Me.LabelX11.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX7
        '
        Me.TextBoxX7.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX7.Border.Class = "TextBoxBorder"
        Me.TextBoxX7.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX7.Location = New System.Drawing.Point(866, 35)
        Me.TextBoxX7.Name = "TextBoxX7"
        Me.TextBoxX7.PreventEnterBeep = true
        Me.TableLayoutPanel3.SetRowSpan(Me.TextBoxX7, 3)
        Me.TextBoxX7.Size = New System.Drawing.Size(89, 20)
        Me.TextBoxX7.TabIndex = 8
        Me.TextBoxX7.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX7.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.TextBoxX7.WatermarkText = "Best. Nr."
        '
        'LabelX14
        '
        Me.LabelX14.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX14.ForeColor = System.Drawing.Color.Red
        Me.LabelX14.Location = New System.Drawing.Point(961, 35)
        Me.LabelX14.Name = "LabelX14"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX14, 3)
        Me.LabelX14.Size = New System.Drawing.Size(4, 22)
        Me.LabelX14.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX14.TabIndex = 9
        Me.LabelX14.Text = "."
        Me.LabelX14.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX8
        '
        Me.TextBoxX8.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX8.Border.Class = "TextBoxBorder"
        Me.TextBoxX8.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX8.Location = New System.Drawing.Point(971, 35)
        Me.TextBoxX8.Name = "TextBoxX8"
        Me.TextBoxX8.PreventEnterBeep = true
        Me.TableLayoutPanel3.SetRowSpan(Me.TextBoxX8, 3)
        Me.TextBoxX8.Size = New System.Drawing.Size(37, 20)
        Me.TextBoxX8.TabIndex = 10
        Me.TextBoxX8.Text = "001"
        Me.TextBoxX8.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX8.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel3.SetColumnSpan(Me.LabelX3, 2)
        Me.LabelX3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX3.Location = New System.Drawing.Point(601, 23)
        Me.LabelX3.Name = "LabelX3"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX3, 2)
        Me.LabelX3.Size = New System.Drawing.Size(164, 14)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 5
        Me.LabelX3.Text = "zust. Niederlassung:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Bar1
        '
        Me.Bar1.AccessibleDescription = "DotNetBar Bar (Bar1)"
        Me.Bar1.AccessibleName = "DotNetBar Bar"
        Me.Bar1.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuBar
        Me.Bar1.AntiAlias = true
        Me.Bar1.BarType = DevComponents.DotNetBar.eBarType.MenuBar
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Bar1.IsMaximized = false
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.BtnI_Cancel, Me.BtnI_CreatePDF, Me.LblI_isSignature})
        Me.Bar1.Location = New System.Drawing.Point(0, 0)
        Me.Bar1.MenuBar = true
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(1142, 24)
        Me.Bar1.Stretch = true
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 14
        Me.Bar1.TabStop = false
        Me.Bar1.Text = "Bar1"
        '
        'BtnI_Cancel
        '
        Me.BtnI_Cancel.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_Cancel.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.BtnI_Cancel.Name = "BtnI_Cancel"
        Me.BtnI_Cancel.Text = "Schliessen"
        '
        'BtnI_CreatePDF
        '
        Me.BtnI_CreatePDF.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_CreatePDF.Image = Global.ProStruktura.My.Resources.Resources.pdf_16
        Me.BtnI_CreatePDF.Name = "BtnI_CreatePDF"
        Me.BtnI_CreatePDF.Text = "PDF erstellen"
        '
        'LblI_isSignature
        '
        Me.LblI_isSignature.ItemAlignment = DevComponents.DotNetBar.eItemAlignment.Far
        Me.LblI_isSignature.Name = "LblI_isSignature"
        Me.LblI_isSignature.Symbol = ""
        Me.LblI_isSignature.SymbolColor = System.Drawing.Color.Red
        Me.LblI_isSignature.SymbolSize = 16!
        Me.LblI_isSignature.Text = "Das PDF wird bei der Erstellung nicht signiert."
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 8
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 43!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 71!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 71!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25!))
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX10, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX15, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX3, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX8, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX4, 3, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX9, 4, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX5, 5, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX10, 6, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX6, 7, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TextBoxX2, 5, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX6, 4, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX7, 0, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(7, 72)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1128, 50)
        Me.TableLayoutPanel1.TabIndex = 15
        '
        'TextBoxX10
        '
        Me.TextBoxX10.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX10.Border.Class = "TextBoxBorder"
        Me.TextBoxX10.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel1.SetColumnSpan(Me.TextBoxX10, 3)
        Me.TextBoxX10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX10.Location = New System.Drawing.Point(78, 3)
        Me.TextBoxX10.Name = "TextBoxX10"
        Me.TextBoxX10.PreventEnterBeep = true
        Me.TextBoxX10.Size = New System.Drawing.Size(471, 20)
        Me.TextBoxX10.TabIndex = 1
        Me.TextBoxX10.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX10.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.TextBoxX10.WatermarkText = "Auftraggeber"
        '
        'LabelX15
        '
        Me.LabelX15.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX15.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX15.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX15.ForeColor = System.Drawing.Color.Red
        Me.LabelX15.Location = New System.Drawing.Point(3, 3)
        Me.LabelX15.Name = "LabelX15"
        Me.LabelX15.Size = New System.Drawing.Size(69, 18)
        Me.LabelX15.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX15.TabIndex = 0
        Me.LabelX15.Text = "Auftraggeber:"
        Me.LabelX15.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX3
        '
        Me.TextBoxX3.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX3.Border.Class = "TextBoxBorder"
        Me.TextBoxX3.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX3.Location = New System.Drawing.Point(78, 27)
        Me.TextBoxX3.Name = "TextBoxX3"
        Me.TextBoxX3.PreventEnterBeep = true
        Me.TextBoxX3.Size = New System.Drawing.Size(211, 20)
        Me.TextBoxX3.TabIndex = 6
        Me.TextBoxX3.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX3.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.TextBoxX3.WatermarkText = "Anlage"
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX8.ForeColor = System.Drawing.Color.Red
        Me.LabelX8.Location = New System.Drawing.Point(295, 27)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(37, 20)
        Me.LabelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX8.TabIndex = 7
        Me.LabelX8.Text = "LP-Nr.:"
        Me.LabelX8.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX4
        '
        Me.TextBoxX4.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX4.Border.Class = "TextBoxBorder"
        Me.TextBoxX4.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX4.Location = New System.Drawing.Point(338, 27)
        Me.TextBoxX4.Name = "TextBoxX4"
        Me.TextBoxX4.PreventEnterBeep = true
        Me.TextBoxX4.Size = New System.Drawing.Size(211, 20)
        Me.TextBoxX4.TabIndex = 8
        Me.TextBoxX4.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX4.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.TextBoxX4.WatermarkText = "LP-Nr."
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX9.Location = New System.Drawing.Point(555, 27)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(65, 20)
        Me.LabelX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX9.TabIndex = 9
        Me.LabelX9.Text = "Kontrakt-Nr.:"
        Me.LabelX9.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX5
        '
        Me.TextBoxX5.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX5.Border.Class = "TextBoxBorder"
        Me.TextBoxX5.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX5.Location = New System.Drawing.Point(626, 27)
        Me.TextBoxX5.Name = "TextBoxX5"
        Me.TextBoxX5.PreventEnterBeep = true
        Me.TextBoxX5.Size = New System.Drawing.Size(211, 20)
        Me.TextBoxX5.TabIndex = 10
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX10.Location = New System.Drawing.Point(843, 27)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(65, 20)
        Me.LabelX10.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX10.TabIndex = 11
        Me.LabelX10.Text = "Auftrags-Nr.:"
        Me.LabelX10.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX6
        '
        Me.TextBoxX6.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX6.Border.Class = "TextBoxBorder"
        Me.TextBoxX6.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX6.Location = New System.Drawing.Point(914, 27)
        Me.TextBoxX6.Name = "TextBoxX6"
        Me.TextBoxX6.PreventEnterBeep = true
        Me.TextBoxX6.Size = New System.Drawing.Size(211, 20)
        Me.TextBoxX6.TabIndex = 12
        '
        'TextBoxX2
        '
        Me.TextBoxX2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TextBoxX2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.TextBoxX2.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX2.Border.Class = "TextBoxBorder"
        Me.TextBoxX2.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel1.SetColumnSpan(Me.TextBoxX2, 3)
        Me.TextBoxX2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX2.Location = New System.Drawing.Point(626, 3)
        Me.TextBoxX2.Name = "TextBoxX2"
        Me.TextBoxX2.PreventEnterBeep = true
        Me.TextBoxX2.Size = New System.Drawing.Size(499, 20)
        Me.TextBoxX2.TabIndex = 3
        Me.TextBoxX2.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.TextBoxX2.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.TextBoxX2.WatermarkText = "Besteller"
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX6.ForeColor = System.Drawing.Color.Red
        Me.LabelX6.Location = New System.Drawing.Point(555, 3)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(65, 18)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 2
        Me.LabelX6.Text = "Besteller:"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX7.ForeColor = System.Drawing.Color.Red
        Me.LabelX7.Location = New System.Drawing.Point(3, 27)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(69, 20)
        Me.LabelX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX7.TabIndex = 5
        Me.LabelX7.Text = "Anlage:"
        Me.LabelX7.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 10
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.11111!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 291!))
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX20, 9, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX29, 9, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX1, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX25, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX5, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX22, 8, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX12, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX21, 7, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX16, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX20, 6, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX17, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX19, 5, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX18, 4, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX24, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX9, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX11, 2, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX12, 3, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX13, 4, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX14, 5, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Length, 6, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Width, 7, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Height, 8, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX18, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX19, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX26, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.DateTimeInput2, 3, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX23, 4, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.DateTimeInput3, 5, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX27, 6, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.ComboBoxEx1, 7, 3)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(7, 133)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 4
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1128, 95)
        Me.TableLayoutPanel2.TabIndex = 16
        '
        'TextBoxX20
        '
        Me.TextBoxX20.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX20.Border.Class = "TextBoxBorder"
        Me.TextBoxX20.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX20.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX20.Location = New System.Drawing.Point(840, 23)
        Me.TextBoxX20.Multiline = true
        Me.TextBoxX20.Name = "TextBoxX20"
        Me.TextBoxX20.PreventEnterBeep = true
        Me.TableLayoutPanel2.SetRowSpan(Me.TextBoxX20, 3)
        Me.TextBoxX20.Size = New System.Drawing.Size(285, 69)
        Me.TextBoxX20.TabIndex = 25
        '
        'LabelX29
        '
        Me.LabelX29.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX29.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX29.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX29.Location = New System.Drawing.Point(840, 3)
        Me.LabelX29.Name = "LabelX29"
        Me.LabelX29.Size = New System.Drawing.Size(285, 14)
        Me.LabelX29.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX29.TabIndex = 9
        Me.LabelX29.Text = "Leistungsbeschreibung:"
        Me.LabelX29.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX29.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'TextBoxX1
        '
        Me.TextBoxX1.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX1.Border.Class = "TextBoxBorder"
        Me.TextBoxX1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX1.Location = New System.Drawing.Point(3, 23)
        Me.TextBoxX1.Name = "TextBoxX1"
        Me.TextBoxX1.PreventEnterBeep = true
        Me.TextBoxX1.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX1.TabIndex = 10
        '
        'LabelX25
        '
        Me.LabelX25.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX25.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX25.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX25.Location = New System.Drawing.Point(3, 71)
        Me.LabelX25.Name = "LabelX25"
        Me.LabelX25.Size = New System.Drawing.Size(87, 21)
        Me.LabelX25.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX25.TabIndex = 21
        Me.LabelX25.Text = "Projekt Nr.:"
        Me.LabelX25.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX5.Location = New System.Drawing.Point(3, 3)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(87, 14)
        Me.LabelX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX5.TabIndex = 0
        Me.LabelX5.Text = "Teilprojekt:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX5.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX22
        '
        Me.LabelX22.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX22.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX22.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX22.Location = New System.Drawing.Point(747, 3)
        Me.LabelX22.Name = "LabelX22"
        Me.LabelX22.Size = New System.Drawing.Size(87, 14)
        Me.LabelX22.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX22.TabIndex = 8
        Me.LabelX22.Text = "Höhe:"
        Me.LabelX22.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX22.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX12.Location = New System.Drawing.Point(96, 3)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(87, 14)
        Me.LabelX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX12.TabIndex = 1
        Me.LabelX12.Text = "Kostenträger:"
        Me.LabelX12.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX12.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX21
        '
        Me.LabelX21.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX21.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX21.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX21.Location = New System.Drawing.Point(654, 3)
        Me.LabelX21.Name = "LabelX21"
        Me.LabelX21.Size = New System.Drawing.Size(87, 14)
        Me.LabelX21.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX21.TabIndex = 7
        Me.LabelX21.Text = "Breite:"
        Me.LabelX21.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX21.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX16
        '
        Me.LabelX16.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX16.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX16.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX16.Location = New System.Drawing.Point(189, 3)
        Me.LabelX16.Name = "LabelX16"
        Me.LabelX16.Size = New System.Drawing.Size(87, 14)
        Me.LabelX16.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX16.TabIndex = 2
        Me.LabelX16.Text = "Nutzer:"
        Me.LabelX16.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX16.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX20
        '
        Me.LabelX20.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX20.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX20.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX20.Location = New System.Drawing.Point(561, 3)
        Me.LabelX20.Name = "LabelX20"
        Me.LabelX20.Size = New System.Drawing.Size(87, 14)
        Me.LabelX20.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX20.TabIndex = 6
        Me.LabelX20.Text = "Länge:"
        Me.LabelX20.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX20.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX17
        '
        Me.LabelX17.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX17.Location = New System.Drawing.Point(282, 3)
        Me.LabelX17.Name = "LabelX17"
        Me.LabelX17.Size = New System.Drawing.Size(87, 14)
        Me.LabelX17.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX17.TabIndex = 3
        Me.LabelX17.Text = "Kostenstelle:"
        Me.LabelX17.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX17.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX19
        '
        Me.LabelX19.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX19.Location = New System.Drawing.Point(468, 3)
        Me.LabelX19.Name = "LabelX19"
        Me.LabelX19.Size = New System.Drawing.Size(87, 14)
        Me.LabelX19.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX19.TabIndex = 5
        Me.LabelX19.Text = "Aufstellhöhe:"
        Me.LabelX19.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX19.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX18
        '
        Me.LabelX18.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX18.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX18.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX18.Location = New System.Drawing.Point(375, 3)
        Me.LabelX18.Name = "LabelX18"
        Me.LabelX18.Size = New System.Drawing.Size(87, 14)
        Me.LabelX18.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX18.TabIndex = 4
        Me.LabelX18.Text = "Order Pos. Nr.:"
        Me.LabelX18.TextAlignment = System.Drawing.StringAlignment.Center
        Me.LabelX18.TextLineAlignment = System.Drawing.StringAlignment.Near
        '
        'LabelX24
        '
        Me.LabelX24.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX24.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX24.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX24.Location = New System.Drawing.Point(3, 47)
        Me.LabelX24.Name = "LabelX24"
        Me.LabelX24.Size = New System.Drawing.Size(87, 18)
        Me.LabelX24.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX24.TabIndex = 19
        Me.LabelX24.Text = "Ort / Equipment:"
        Me.LabelX24.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX9
        '
        Me.TextBoxX9.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX9.Border.Class = "TextBoxBorder"
        Me.TextBoxX9.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX9.Location = New System.Drawing.Point(96, 23)
        Me.TextBoxX9.Name = "TextBoxX9"
        Me.TextBoxX9.PreventEnterBeep = true
        Me.TextBoxX9.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX9.TabIndex = 11
        '
        'TextBoxX11
        '
        Me.TextBoxX11.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX11.Border.Class = "TextBoxBorder"
        Me.TextBoxX11.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX11.Location = New System.Drawing.Point(189, 23)
        Me.TextBoxX11.Name = "TextBoxX11"
        Me.TextBoxX11.PreventEnterBeep = true
        Me.TextBoxX11.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX11.TabIndex = 12
        '
        'TextBoxX12
        '
        Me.TextBoxX12.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX12.Border.Class = "TextBoxBorder"
        Me.TextBoxX12.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX12.Location = New System.Drawing.Point(282, 23)
        Me.TextBoxX12.Name = "TextBoxX12"
        Me.TextBoxX12.PreventEnterBeep = true
        Me.TextBoxX12.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX12.TabIndex = 13
        '
        'TextBoxX13
        '
        Me.TextBoxX13.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX13.Border.Class = "TextBoxBorder"
        Me.TextBoxX13.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX13.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX13.Location = New System.Drawing.Point(375, 23)
        Me.TextBoxX13.Name = "TextBoxX13"
        Me.TextBoxX13.PreventEnterBeep = true
        Me.TextBoxX13.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX13.TabIndex = 14
        '
        'TextBoxX14
        '
        Me.TextBoxX14.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX14.Border.Class = "TextBoxBorder"
        Me.TextBoxX14.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX14.Location = New System.Drawing.Point(468, 23)
        Me.TextBoxX14.Name = "TextBoxX14"
        Me.TextBoxX14.PreventEnterBeep = true
        Me.TextBoxX14.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX14.TabIndex = 15
        '
        'DblInp_Length
        '
        '
        '
        '
        Me.DblInp_Length.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DblInp_Length.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DblInp_Length.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DblInp_Length.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DblInp_Length.Increment = 1R
        Me.DblInp_Length.Location = New System.Drawing.Point(561, 23)
        Me.DblInp_Length.Name = "DblInp_Length"
        Me.DblInp_Length.ShowUpDown = true
        Me.DblInp_Length.Size = New System.Drawing.Size(87, 20)
        Me.DblInp_Length.TabIndex = 18
        '
        'DblInp_Width
        '
        '
        '
        '
        Me.DblInp_Width.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DblInp_Width.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DblInp_Width.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DblInp_Width.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DblInp_Width.Increment = 1R
        Me.DblInp_Width.Location = New System.Drawing.Point(654, 23)
        Me.DblInp_Width.Name = "DblInp_Width"
        Me.DblInp_Width.ShowUpDown = true
        Me.DblInp_Width.Size = New System.Drawing.Size(87, 20)
        Me.DblInp_Width.TabIndex = 26
        '
        'DblInp_Height
        '
        '
        '
        '
        Me.DblInp_Height.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DblInp_Height.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DblInp_Height.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DblInp_Height.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DblInp_Height.Increment = 1R
        Me.DblInp_Height.Location = New System.Drawing.Point(747, 23)
        Me.DblInp_Height.Name = "DblInp_Height"
        Me.DblInp_Height.ShowUpDown = true
        Me.DblInp_Height.Size = New System.Drawing.Size(87, 20)
        Me.DblInp_Height.TabIndex = 27
        '
        'TextBoxX18
        '
        Me.TextBoxX18.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX18.Border.Class = "TextBoxBorder"
        Me.TextBoxX18.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel2.SetColumnSpan(Me.TextBoxX18, 8)
        Me.TextBoxX18.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX18.Location = New System.Drawing.Point(96, 47)
        Me.TextBoxX18.Name = "TextBoxX18"
        Me.TextBoxX18.PreventEnterBeep = true
        Me.TextBoxX18.Size = New System.Drawing.Size(738, 20)
        Me.TextBoxX18.TabIndex = 20
        '
        'TextBoxX19
        '
        Me.TextBoxX19.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX19.Border.Class = "TextBoxBorder"
        Me.TextBoxX19.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX19.Location = New System.Drawing.Point(96, 71)
        Me.TextBoxX19.Name = "TextBoxX19"
        Me.TextBoxX19.PreventEnterBeep = true
        Me.TextBoxX19.Size = New System.Drawing.Size(87, 20)
        Me.TextBoxX19.TabIndex = 26
        '
        'LabelX26
        '
        Me.LabelX26.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX26.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX26.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX26.Location = New System.Drawing.Point(189, 71)
        Me.LabelX26.Name = "LabelX26"
        Me.LabelX26.Size = New System.Drawing.Size(87, 21)
        Me.LabelX26.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX26.TabIndex = 22
        Me.LabelX26.Text = "Lieferdatum:"
        Me.LabelX26.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DateTimeInput2
        '
        '
        '
        '
        Me.DateTimeInput2.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput2.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput2.ButtonDropDown.Visible = true
        Me.DateTimeInput2.CustomFormat = "dd.MM.yyyy"
        Me.DateTimeInput2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DateTimeInput2.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput2.IsPopupCalendarOpen = false
        Me.DateTimeInput2.Location = New System.Drawing.Point(282, 71)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput2.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput2.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput2.MonthCalendar.ClearButtonVisible = true
        '
        '
        '
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput2.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput2.MonthCalendar.DisplayMonth = New Date(2017, 10, 1, 0, 0, 0, 0)
        Me.DateTimeInput2.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput2.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput2.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput2.Name = "DateTimeInput2"
        Me.DateTimeInput2.Size = New System.Drawing.Size(87, 20)
        Me.DateTimeInput2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput2.TabIndex = 27
        Me.DateTimeInput2.Value = New Date(2017, 10, 30, 15, 46, 15, 0)
        '
        'LabelX23
        '
        Me.LabelX23.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX23.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX23.Location = New System.Drawing.Point(375, 71)
        Me.LabelX23.Name = "LabelX23"
        Me.LabelX23.Size = New System.Drawing.Size(87, 21)
        Me.LabelX23.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX23.TabIndex = 23
        Me.LabelX23.Text = "Abbaudatum:"
        Me.LabelX23.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'DateTimeInput3
        '
        Me.DateTimeInput3.AutoSelectDate = true
        '
        '
        '
        Me.DateTimeInput3.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DateTimeInput3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput3.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.DateTimeInput3.ButtonDropDown.Visible = true
        Me.DateTimeInput3.CustomFormat = "dd.MM.yyyy"
        Me.DateTimeInput3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DateTimeInput3.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.DateTimeInput3.IsPopupCalendarOpen = false
        Me.DateTimeInput3.Location = New System.Drawing.Point(468, 71)
        '
        '
        '
        '
        '
        '
        Me.DateTimeInput3.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput3.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.DateTimeInput3.MonthCalendar.ClearButtonVisible = true
        '
        '
        '
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.DateTimeInput3.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput3.MonthCalendar.DisplayMonth = New Date(2017, 10, 1, 0, 0, 0, 0)
        Me.DateTimeInput3.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.DateTimeInput3.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.DateTimeInput3.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.DateTimeInput3.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.DateTimeInput3.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DateTimeInput3.MonthCalendar.TodayButtonVisible = true
        Me.DateTimeInput3.Name = "DateTimeInput3"
        Me.DateTimeInput3.Size = New System.Drawing.Size(87, 20)
        Me.DateTimeInput3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.DateTimeInput3.TabIndex = 28
        Me.DateTimeInput3.Value = New Date(2017, 10, 30, 15, 46, 15, 0)
        '
        'LabelX27
        '
        Me.LabelX27.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX27.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX27.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX27.Location = New System.Drawing.Point(561, 71)
        Me.LabelX27.Name = "LabelX27"
        Me.LabelX27.Size = New System.Drawing.Size(87, 21)
        Me.LabelX27.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX27.TabIndex = 24
        Me.LabelX27.Text = "Freigabe durch:"
        Me.LabelX27.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'ComboBoxEx1
        '
        Me.ComboBoxEx1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ComboBoxEx1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TableLayoutPanel2.SetColumnSpan(Me.ComboBoxEx1, 2)
        Me.ComboBoxEx1.DisplayMember = "Text"
        Me.ComboBoxEx1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ComboBoxEx1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ComboBoxEx1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxEx1.FormattingEnabled = true
        Me.ComboBoxEx1.ItemHeight = 15
        Me.ComboBoxEx1.Location = New System.Drawing.Point(654, 71)
        Me.ComboBoxEx1.Name = "ComboBoxEx1"
        Me.ComboBoxEx1.Size = New System.Drawing.Size(180, 21)
        Me.ComboBoxEx1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ComboBoxEx1.TabIndex = 29
        '
        'SuperTabControl1
        '
        '
        '
        '
        '
        '
        '
        Me.SuperTabControl1.ControlBox.CloseBox.Name = ""
        '
        '
        '
        Me.SuperTabControl1.ControlBox.MenuBox.Name = ""
        Me.SuperTabControl1.ControlBox.MenuBox.Visible = false
        Me.SuperTabControl1.ControlBox.Name = ""
        Me.SuperTabControl1.ControlBox.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.SuperTabControl1.ControlBox.MenuBox, Me.SuperTabControl1.ControlBox.CloseBox})
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel1)
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel2)
        Me.SuperTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControl1.Location = New System.Drawing.Point(0, 24)
        Me.SuperTabControl1.Name = "SuperTabControl1"
        Me.SuperTabControl1.ReorderTabsEnabled = false
        Me.SuperTabControl1.SelectedTabFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.SuperTabControl1.SelectedTabIndex = 0
        Me.SuperTabControl1.Size = New System.Drawing.Size(1142, 438)
        Me.SuperTabControl1.TabFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.SuperTabControl1.TabIndex = 17
        Me.SuperTabControl1.Tabs.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Sti_CreateOrderConfirmation, Me.Sti_CreatePDF})
        Me.SuperTabControl1.TabStyle = DevComponents.DotNetBar.eSuperTabStyle.Office2010BackstageBlue
        Me.SuperTabControl1.Text = "SuperTabControl1"
        '
        'SuperTabControlPanel1
        '
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_CreatePDF)
        Me.SuperTabControlPanel1.Controls.Add(Me.TextBoxX23)
        Me.SuperTabControlPanel1.Controls.Add(Me.LabelX34)
        Me.SuperTabControlPanel1.Controls.Add(Me.TextBoxX22)
        Me.SuperTabControlPanel1.Controls.Add(Me.LabelX32)
        Me.SuperTabControlPanel1.Controls.Add(Me.TextBoxX21)
        Me.SuperTabControlPanel1.Controls.Add(Me.LabelX28)
        Me.SuperTabControlPanel1.Controls.Add(Me.Sgc_OrderPositions)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel2)
        Me.SuperTabControlPanel1.Controls.Add(Me.PictureBox_CompanyLogo)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel1)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel3)
        Me.SuperTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel1.Location = New System.Drawing.Point(0, 23)
        Me.SuperTabControlPanel1.Name = "SuperTabControlPanel1"
        Me.SuperTabControlPanel1.Size = New System.Drawing.Size(1142, 415)
        Me.SuperTabControlPanel1.TabIndex = 1
        Me.SuperTabControlPanel1.TabItem = Me.Sti_CreateOrderConfirmation
        '
        'Btn_CreatePDF
        '
        Me.Btn_CreatePDF.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_CreatePDF.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_CreatePDF.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_CreatePDF.Image = Global.ProStruktura.My.Resources.Resources.pdf_16
        Me.Btn_CreatePDF.Location = New System.Drawing.Point(395, 339)
        Me.Btn_CreatePDF.Name = "Btn_CreatePDF"
        Me.Btn_CreatePDF.Size = New System.Drawing.Size(208, 68)
        Me.Btn_CreatePDF.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_CreatePDF.TabIndex = 26
        Me.Btn_CreatePDF.Text = "Auftragsbestätigung erstellen"
        '
        'TextBoxX23
        '
        Me.TextBoxX23.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.TextBoxX23.Border.Class = "TextBoxBorder"
        Me.TextBoxX23.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX23.Location = New System.Drawing.Point(1041, 387)
        Me.TextBoxX23.Name = "TextBoxX23"
        Me.TextBoxX23.PreventEnterBeep = true
        Me.TextBoxX23.ReadOnly = true
        Me.TextBoxX23.Size = New System.Drawing.Size(94, 20)
        Me.TextBoxX23.TabIndex = 25
        Me.TextBoxX23.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabelX34
        '
        Me.LabelX34.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.LabelX34.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX34.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX34.Location = New System.Drawing.Point(940, 387)
        Me.LabelX34.Name = "LabelX34"
        Me.LabelX34.Size = New System.Drawing.Size(99, 20)
        Me.LabelX34.TabIndex = 24
        Me.LabelX34.Text = "Gesamtsumme:"
        Me.LabelX34.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX22
        '
        Me.TextBoxX22.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.TextBoxX22.Border.BorderBottomColor = System.Drawing.Color.Black
        Me.TextBoxX22.Border.BorderBottomWidth = 2
        Me.TextBoxX22.Border.Class = "TextBoxBorder"
        Me.TextBoxX22.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX22.Location = New System.Drawing.Point(1041, 363)
        Me.TextBoxX22.Name = "TextBoxX22"
        Me.TextBoxX22.PreventEnterBeep = true
        Me.TextBoxX22.ReadOnly = true
        Me.TextBoxX22.Size = New System.Drawing.Size(94, 21)
        Me.TextBoxX22.TabIndex = 22
        Me.TextBoxX22.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabelX32
        '
        Me.LabelX32.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.LabelX32.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX32.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX32.Location = New System.Drawing.Point(940, 363)
        Me.LabelX32.Name = "LabelX32"
        Me.LabelX32.Size = New System.Drawing.Size(99, 20)
        Me.LabelX32.TabIndex = 21
        Me.LabelX32.Text = "Summe Material:"
        Me.LabelX32.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX21
        '
        Me.TextBoxX21.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.TextBoxX21.Border.Class = "TextBoxBorder"
        Me.TextBoxX21.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX21.Location = New System.Drawing.Point(1041, 339)
        Me.TextBoxX21.Name = "TextBoxX21"
        Me.TextBoxX21.PreventEnterBeep = true
        Me.TextBoxX21.ReadOnly = true
        Me.TextBoxX21.Size = New System.Drawing.Size(94, 20)
        Me.TextBoxX21.TabIndex = 19
        Me.TextBoxX21.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabelX28
        '
        Me.LabelX28.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.LabelX28.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX28.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX28.Location = New System.Drawing.Point(940, 339)
        Me.LabelX28.Name = "LabelX28"
        Me.LabelX28.Size = New System.Drawing.Size(99, 20)
        Me.LabelX28.TabIndex = 18
        Me.LabelX28.Text = "Summe Regie:"
        Me.LabelX28.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Sgc_OrderPositions
        '
        Me.Sgc_OrderPositions.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Sgc_OrderPositions.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed
        Me.Sgc_OrderPositions.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.Sgc_OrderPositions.Location = New System.Drawing.Point(7, 235)
        Me.Sgc_OrderPositions.Name = "Sgc_OrderPositions"
        '
        '
        '
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Week)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Position)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Identifier)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Description)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Employee)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Unit)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Count)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Price)
        Me.Sgc_OrderPositions.PrimaryGrid.Columns.Add(Me.GCol_Total)
        Me.Sgc_OrderPositions.PrimaryGrid.MultiSelect = false
        Me.Sgc_OrderPositions.PrimaryGrid.SelectionGranularity = DevComponents.DotNetBar.SuperGrid.SelectionGranularity.Row
        Me.Sgc_OrderPositions.PrimaryGrid.ShowRowHeaders = false
        Me.Sgc_OrderPositions.PrimaryGrid.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        Me.Sgc_OrderPositions.PrimaryGrid.UseAlternateColumnStyle = true
        Me.Sgc_OrderPositions.PrimaryGrid.UseAlternateRowStyle = true
        Me.Sgc_OrderPositions.Size = New System.Drawing.Size(1128, 98)
        Me.Sgc_OrderPositions.TabIndex = 17
        Me.Sgc_OrderPositions.Text = "SuperGridControl1"
        '
        'GCol_Week
        '
        Me.GCol_Week.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Week.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Week.HeaderText = "Woche"
        Me.GCol_Week.Name = "GCol_Week"
        Me.GCol_Week.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Position
        '
        Me.GCol_Position.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Position.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Position.HeaderText = "Pos."
        Me.GCol_Position.Name = "GCol_Position"
        Me.GCol_Position.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Identifier
        '
        Me.GCol_Identifier.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Identifier.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Identifier.HeaderText = "Bezeichnung"
        Me.GCol_Identifier.Name = "GCol_Identifier"
        Me.GCol_Identifier.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Description
        '
        Me.GCol_Description.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.Fill
        Me.GCol_Description.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Description.HeaderText = "Beschreibung"
        Me.GCol_Description.Name = "GCol_Description"
        Me.GCol_Description.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Employee
        '
        Me.GCol_Employee.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Employee.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Employee.HeaderText = "Mitarbeiter"
        Me.GCol_Employee.Name = "GCol_Employee"
        Me.GCol_Employee.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Unit
        '
        Me.GCol_Unit.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Unit.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Unit.HeaderText = "Einheit"
        Me.GCol_Unit.Name = "GCol_Unit"
        Me.GCol_Unit.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Count
        '
        Me.GCol_Count.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Count.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Count.HeaderText = "Menge"
        Me.GCol_Count.Name = "GCol_Count"
        Me.GCol_Count.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Price
        '
        Me.GCol_Price.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Price.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Price.HeaderText = "Preis"
        Me.GCol_Price.Name = "GCol_Price"
        Me.GCol_Price.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GCol_Total
        '
        Me.GCol_Total.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_Total.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GCol_Total.HeaderText = "Summe"
        Me.GCol_Total.Name = "GCol_Total"
        Me.GCol_Total.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'PictureBox_CompanyLogo
        '
        Me.PictureBox_CompanyLogo.Image = Global.ProStruktura.My.Resources.Resources.felbermayr_150
        Me.PictureBox_CompanyLogo.Location = New System.Drawing.Point(7, 6)
        Me.PictureBox_CompanyLogo.Name = "PictureBox_CompanyLogo"
        Me.PictureBox_CompanyLogo.Size = New System.Drawing.Size(111, 60)
        Me.PictureBox_CompanyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox_CompanyLogo.TabIndex = 13
        Me.PictureBox_CompanyLogo.TabStop = false
        '
        'Sti_CreateOrderConfirmation
        '
        Me.Sti_CreateOrderConfirmation.AttachedControl = Me.SuperTabControlPanel1
        Me.Sti_CreateOrderConfirmation.GlobalItem = false
        Me.Sti_CreateOrderConfirmation.Name = "Sti_CreateOrderConfirmation"
        Me.Sti_CreateOrderConfirmation.Text = "Auftragsübersicht"
        '
        'SuperTabControlPanel2
        '
        Me.SuperTabControlPanel2.Controls.Add(Me.PdfViewer1)
        Me.SuperTabControlPanel2.Controls.Add(Me.Bar2)
        Me.SuperTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel2.Location = New System.Drawing.Point(0, 23)
        Me.SuperTabControlPanel2.Name = "SuperTabControlPanel2"
        Me.SuperTabControlPanel2.Size = New System.Drawing.Size(584, 215)
        Me.SuperTabControlPanel2.TabIndex = 0
        Me.SuperTabControlPanel2.TabItem = Me.Sti_CreatePDF
        '
        'PdfViewer1
        '
        Me.PdfViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PdfViewer1.Location = New System.Drawing.Point(0, 25)
        Me.PdfViewer1.Name = "PdfViewer1"
        Me.PdfViewer1.ShowBookmarks = false
        Me.PdfViewer1.ShowToolbar = false
        Me.PdfViewer1.Size = New System.Drawing.Size(584, 190)
        Me.PdfViewer1.TabIndex = 8
        Me.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        '
        'Bar2
        '
        Me.Bar2.AntiAlias = true
        Me.Bar2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Bar2.DockSide = DevComponents.DotNetBar.eDockSide.Document
        Me.Bar2.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Bar2.IsMaximized = false
        Me.Bar2.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_PdfMail, Me.LabelItem6, Me.Btn_PdfPrint, Me.Btn_OpenPdfExplorerPath, Me.LabelItem2, Me.Btn_PdfGoFastBackward, Me.Btn_PdfGoBackward, Me.Tb_PagePositionInDoc, Me.LabelItem1, Me.Btn_PdfGoForward, Me.Btn_PdfGoFastForward, Me.LabelItem3, Me.Btn_PdfFitBest, Me.Btn_PdfFitHeight, Me.Btn_PdfFitWidth})
        Me.Bar2.Location = New System.Drawing.Point(0, 0)
        Me.Bar2.Name = "Bar2"
        Me.Bar2.Size = New System.Drawing.Size(584, 25)
        Me.Bar2.Stretch = true
        Me.Bar2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar2.TabIndex = 9
        Me.Bar2.TabStop = false
        Me.Bar2.Text = "Bar2"
        '
        'Btn_PdfMail
        '
        Me.Btn_PdfMail.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_PdfMail.Name = "Btn_PdfMail"
        Me.Btn_PdfMail.Tooltip = "PDF per Email versenden"
        '
        'LabelItem6
        '
        Me.LabelItem6.BackColor = System.Drawing.Color.Transparent
        Me.LabelItem6.Name = "LabelItem6"
        Me.LabelItem6.Text = "        "
        Me.LabelItem6.Width = 10
        '
        'Btn_PdfPrint
        '
        Me.Btn_PdfPrint.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_PdfPrint.Name = "Btn_PdfPrint"
        Me.Btn_PdfPrint.Tooltip = "PDF-Dokument drucken"
        '
        'Btn_OpenPdfExplorerPath
        '
        Me.Btn_OpenPdfExplorerPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_OpenPdfExplorerPath.Name = "Btn_OpenPdfExplorerPath"
        Me.Btn_OpenPdfExplorerPath.Tooltip = "Pfad im Windows-Explorer öffnen"
        '
        'LabelItem2
        '
        Me.LabelItem2.BackColor = System.Drawing.Color.Transparent
        Me.LabelItem2.Name = "LabelItem2"
        Me.LabelItem2.Text = "        "
        Me.LabelItem2.Width = 10
        '
        'Btn_PdfGoFastBackward
        '
        Me.Btn_PdfGoFastBackward.Image = Global.ProStruktura.My.Resources.Resources.fast_backward_16
        Me.Btn_PdfGoFastBackward.Name = "Btn_PdfGoFastBackward"
        Me.Btn_PdfGoFastBackward.Tooltip = "Zurück zur ersten Seite"
        '
        'Btn_PdfGoBackward
        '
        Me.Btn_PdfGoBackward.Image = Global.ProStruktura.My.Resources.Resources.go_backward_16
        Me.Btn_PdfGoBackward.Name = "Btn_PdfGoBackward"
        Me.Btn_PdfGoBackward.Tooltip = "Eine Seite zurück"
        '
        'Tb_PagePositionInDoc
        '
        Me.Tb_PagePositionInDoc.Name = "Tb_PagePositionInDoc"
        Me.Tb_PagePositionInDoc.Text = "0"
        Me.Tb_PagePositionInDoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Tb_PagePositionInDoc.TextBoxWidth = 35
        Me.Tb_PagePositionInDoc.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_PagePositionInDoc.WatermarkColor = System.Drawing.SystemColors.GrayText
        Me.Tb_PagePositionInDoc.WatermarkText = "0"
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Text = "/0"
        '
        'Btn_PdfGoForward
        '
        Me.Btn_PdfGoForward.Image = Global.ProStruktura.My.Resources.Resources.go_forward_16
        Me.Btn_PdfGoForward.Name = "Btn_PdfGoForward"
        Me.Btn_PdfGoForward.Tooltip = "Eine Seite vorwärts"
        '
        'Btn_PdfGoFastForward
        '
        Me.Btn_PdfGoFastForward.Image = Global.ProStruktura.My.Resources.Resources.fast_forward_16
        Me.Btn_PdfGoFastForward.Name = "Btn_PdfGoFastForward"
        Me.Btn_PdfGoFastForward.Tooltip = "Vorwärts zur letzten Seite"
        '
        'LabelItem3
        '
        Me.LabelItem3.BackColor = System.Drawing.Color.Transparent
        Me.LabelItem3.Name = "LabelItem3"
        Me.LabelItem3.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LabelItem4})
        Me.LabelItem3.Text = "        "
        Me.LabelItem3.Width = 10
        '
        'LabelItem4
        '
        Me.LabelItem4.BackColor = System.Drawing.Color.Gainsboro
        Me.LabelItem4.Name = "LabelItem4"
        Me.LabelItem4.Text = "        "
        '
        'Btn_PdfFitBest
        '
        Me.Btn_PdfFitBest.Image = Global.ProStruktura.My.Resources.Resources.FitBest_16
        Me.Btn_PdfFitBest.Name = "Btn_PdfFitBest"
        Me.Btn_PdfFitBest.Tooltip = "Ganzes Dokument einpassen"
        '
        'Btn_PdfFitHeight
        '
        Me.Btn_PdfFitHeight.Image = Global.ProStruktura.My.Resources.Resources.FitHeight_16
        Me.Btn_PdfFitHeight.Name = "Btn_PdfFitHeight"
        Me.Btn_PdfFitHeight.Tooltip = "In Seitenhöhe einpassen"
        '
        'Btn_PdfFitWidth
        '
        Me.Btn_PdfFitWidth.Image = Global.ProStruktura.My.Resources.Resources.FitWidth_16
        Me.Btn_PdfFitWidth.Name = "Btn_PdfFitWidth"
        Me.Btn_PdfFitWidth.Tooltip = "In Seitenbreite einpassen"
        '
        'Sti_CreatePDF
        '
        Me.Sti_CreatePDF.AttachedControl = Me.SuperTabControlPanel2
        Me.Sti_CreatePDF.GlobalItem = false
        Me.Sti_CreatePDF.Name = "Sti_CreatePDF"
        Me.Sti_CreatePDF.Text = "PDF"
        '
        'frmSalesConfirmation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1142, 462)
        Me.Controls.Add(Me.SuperTabControl1)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = true
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(900, 500)
        Me.Name = "frmSalesConfirmation"
        Me.Text = "Auftragsbestätigung"
        Me.TableLayoutPanel3.ResumeLayout(false)
        CType(Me.DateTimeInput1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).EndInit
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.TableLayoutPanel2.ResumeLayout(false)
        CType(Me.DblInp_Length,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DblInp_Width,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DblInp_Height,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DateTimeInput2,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DateTimeInput3,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.SuperTabControl1,System.ComponentModel.ISupportInitialize).EndInit
        Me.SuperTabControl1.ResumeLayout(false)
        Me.SuperTabControlPanel1.ResumeLayout(false)
        CType(Me.PictureBox_CompanyLogo,System.ComponentModel.ISupportInitialize).EndInit
        Me.SuperTabControlPanel2.ResumeLayout(false)
        CType(Me.Bar2,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Lbl_Headline As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DateTimeInput1 As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX7 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX14 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX8 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents PictureBox_CompanyLogo As PictureBox
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents BtnI_Cancel As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents BtnI_CreatePDF As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TextBoxX10 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX15 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX3 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX4 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX5 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX6 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX2 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TextBoxX20 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX1 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX25 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX22 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX21 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX16 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX20 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX17 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX19 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX18 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX24 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX9 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX11 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX12 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX13 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX14 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents DblInp_Length As DevComponents.Editors.DoubleInput
    Friend WithEvents DblInp_Width As DevComponents.Editors.DoubleInput
    Friend WithEvents DblInp_Height As DevComponents.Editors.DoubleInput
    Friend WithEvents TextBoxX18 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX19 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX26 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DateTimeInput2 As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX23 As DevComponents.DotNetBar.LabelX
    Friend WithEvents DateTimeInput3 As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX27 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ComboBoxEx1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents SuperTabControl1 As DevComponents.DotNetBar.SuperTabControl
    Friend WithEvents SuperTabControlPanel1 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sti_CreateOrderConfirmation As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel2 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sti_CreatePDF As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Sgc_OrderPositions As DevComponents.DotNetBar.SuperGrid.SuperGridControl
    Friend WithEvents GCol_Week As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn2 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn3 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn4 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn5 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn6 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn7 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn8 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn9 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents TextBoxX21 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX28 As DevComponents.DotNetBar.LabelX
    Friend WithEvents GCol_Position As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Identifier As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Description As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Employee As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Unit As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Count As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Price As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Total As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents LabelX29 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX23 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX34 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TextBoxX22 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX32 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_CreatePDF As DevComponents.DotNetBar.ButtonX
    Friend WithEvents PdfViewer1 As PdfiumViewer.PdfViewer
    Friend WithEvents Bar2 As DevComponents.DotNetBar.Bar
    Friend WithEvents Btn_PdfMail As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem6 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfPrint As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_OpenPdfExplorerPath As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfGoFastBackward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfGoBackward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Tb_PagePositionInDoc As DevComponents.DotNetBar.TextBoxItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfGoForward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfGoFastForward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem3 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents LabelItem4 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfFitBest As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfFitHeight As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfFitWidth As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LblI_isSignature As DevComponents.DotNetBar.LabelItem
End Class
