<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminMaterial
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAdminMaterial))
        Me.Sgc_Material = New DevComponents.DotNetBar.SuperGrid.SuperGridControl()
        Me.GridColumn5 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn3 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn4 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn7 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn8 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn9 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn10 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn16 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn11 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn12 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn14 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn15 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn17 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn6 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn18 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn1 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridRow1 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell1 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell2 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell3 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell4 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell5 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell6 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell7 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell8 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell9 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell10 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell11 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell12 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell13 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell14 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell15 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell16 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridRow2 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell17 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell18 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridRow3 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell19 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell20 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.DblInp_ChangeAmount = New DevComponents.Editors.DoubleInput()
        Me.Cbb_CustomerList = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.SwBtn_SelectPriceChangeArt = New DevComponents.DotNetBar.Controls.SwitchButton()
        Me.Lbl_ChangeSign = New DevComponents.DotNetBar.LabelX()
        Me.Btn_NewMaterial = New DevComponents.DotNetBar.ButtonX()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Btn_InsertMissingPrices = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_ChangePrices = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SaveClose = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_close = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Save = New DevComponents.DotNetBar.ButtonX()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.LblI_InfoText = New DevComponents.DotNetBar.LabelItem()
        Me.ProgressBarItem1 = New DevComponents.DotNetBar.ProgressBarItem()
        Me.ProgressBarItem2 = New DevComponents.DotNetBar.ProgressBarItem()
        Me.Btn_Refresh = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DeleteMaterial = New DevComponents.DotNetBar.ButtonX()
        Me.Lbl_Check = New DevComponents.DotNetBar.LabelX()
        Me.Btn_UseOverallMainPrice = New DevComponents.DotNetBar.ButtonX()
        CType(Me.DblInp_ChangeAmount,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Sgc_Material
        '
        Me.Sgc_Material.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Sgc_Material.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed
        Me.Sgc_Material.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.Sgc_Material.Location = New System.Drawing.Point(7, 12)
        Me.Sgc_Material.Name = "Sgc_Material"
        '
        '
        '
        Me.Sgc_Material.PrimaryGrid.AutoExpandSetGroup = true
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn5)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn3)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn4)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn7)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn8)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn9)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn10)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn16)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn11)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn12)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn14)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn15)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn17)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn6)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn18)
        Me.Sgc_Material.PrimaryGrid.Columns.Add(Me.GridColumn1)
        '
        '
        '
        Me.Sgc_Material.PrimaryGrid.GroupByRow.WatermarkText = ""
        Me.Sgc_Material.PrimaryGrid.GroupHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.GroupHeaderClickBehavior.ExpandCollapse
        Me.Sgc_Material.PrimaryGrid.GroupHeaderHeight = 20
        Me.Sgc_Material.PrimaryGrid.GroupSortElement = DevComponents.DotNetBar.SuperGrid.GroupSortElement.GroupText
        Me.Sgc_Material.PrimaryGrid.KeyboardEditMode = DevComponents.DotNetBar.SuperGrid.KeyboardEditMode.EditOnEntry
        Me.Sgc_Material.PrimaryGrid.MouseEditMode = DevComponents.DotNetBar.SuperGrid.MouseEditMode.SingleClick
        Me.Sgc_Material.PrimaryGrid.MultiSelect = false
        Me.Sgc_Material.PrimaryGrid.Rows.Add(Me.GridRow1)
        Me.Sgc_Material.PrimaryGrid.Rows.Add(Me.GridRow2)
        Me.Sgc_Material.PrimaryGrid.Rows.Add(Me.GridRow3)
        Me.Sgc_Material.PrimaryGrid.ShowGroupUnderline = false
        Me.Sgc_Material.PrimaryGrid.ShowTreeButtons = true
        Me.Sgc_Material.PrimaryGrid.ShowTreeLines = true
        Me.Sgc_Material.PrimaryGrid.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        Me.Sgc_Material.PrimaryGrid.UseAlternateRowStyle = true
        Me.Sgc_Material.Size = New System.Drawing.Size(1111, 464)
        Me.Sgc_Material.TabIndex = 4
        Me.Sgc_Material.Text = "SuperGridControl1"
        '
        'GridColumn5
        '
        Me.GridColumn5.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn5.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn5.HeaderText = "Gruppe"
        Me.GridColumn5.Name = "GCol_gruppe"
        Me.GridColumn5.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn3
        '
        Me.GridColumn3.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn3.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn3.HeaderText = "int. Nummer"
        Me.GridColumn3.Name = "GCol_sku_intern"
        Me.GridColumn3.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn4
        '
        Me.GridColumn4.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn4.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn4.HeaderText = "ext. Nummer"
        Me.GridColumn4.Name = "GCol_sku_extern"
        Me.GridColumn4.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn7
        '
        Me.GridColumn7.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn7.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn7.HeaderText = "Parent Group"
        Me.GridColumn7.Name = "GCol_parentgroup"
        Me.GridColumn7.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        Me.GridColumn7.Visible = false
        '
        'GridColumn8
        '
        Me.GridColumn8.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.Fill
        Me.GridColumn8.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn8.HeaderText = "Bezeichnung"
        Me.GridColumn8.Name = "GCol_bezeichnung"
        Me.GridColumn8.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn9
        '
        Me.GridColumn9.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn9.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn9.HeaderText = "Beschreibung 1"
        Me.GridColumn9.Name = "GCol_beschreibung1"
        Me.GridColumn9.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn10
        '
        Me.GridColumn10.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn10.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn10.HeaderText = "Beschreibung 2"
        Me.GridColumn10.Name = "GCol_beschreibung2"
        Me.GridColumn10.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn16
        '
        Me.GridColumn16.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn16.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn16.HeaderText = "Kommentar"
        Me.GridColumn16.Name = "GCol_comment"
        Me.GridColumn16.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn11
        '
        Me.GridColumn11.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn11.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn11.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridComboBoxExEditControl)
        Me.GridColumn11.HeaderText = "Einheit"
        Me.GridColumn11.Name = "GCol_einheit"
        Me.GridColumn11.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn12
        '
        Me.GridColumn12.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn12.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn12.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridDoubleInputEditControl)
        Me.GridColumn12.HeaderText = "Preis"
        Me.GridColumn12.Name = "GCol_preis"
        Me.GridColumn12.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        'GridColumn14
        '
        Me.GridColumn14.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn14.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn14.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn14.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridCheckBoxXEditControl)
        Me.GridColumn14.HeaderText = "Aktiv"
        Me.GridColumn14.Name = "GCol_availability"
        Me.GridColumn14.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        Me.GridColumn14.ToolTip = "Dieses Material ist für die Auswahl verfügbar."
        '
        'GridColumn15
        '
        Me.GridColumn15.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn15.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn15.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.Multiple
        Me.GridColumn15.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridCheckBoxXEditControl)
        Me.GridColumn15.HeaderText = "Mitarbeiter"
        Me.GridColumn15.Name = "GCol_AllowEmployee"
        Me.GridColumn15.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        Me.GridColumn15.ToolTip = "Erfordert die Angabe eines Mitarbeiters."
        '
        'GridColumn17
        '
        Me.GridColumn17.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn17.HeaderText = "Sortierung"
        Me.GridColumn17.Name = "GCol_sort"
        Me.GridColumn17.Visible = false
        '
        'GridColumn6
        '
        Me.GridColumn6.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn6.HeaderText = "Gruppensortierung"
        Me.GridColumn6.Name = "GCol_grsort"
        Me.GridColumn6.Visible = false
        '
        'GridColumn18
        '
        Me.GridColumn18.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn18.HeaderText = "Fixed"
        Me.GridColumn18.Name = "GCol_fixed"
        Me.GridColumn18.Visible = false
        '
        'GridColumn1
        '
        Me.GridColumn1.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn1.HeaderText = "Index"
        Me.GridColumn1.Name = "GCol_id"
        Me.GridColumn1.Visible = false
        '
        'GridRow1
        '
        Me.GridRow1.Cells.Add(Me.GridCell1)
        Me.GridRow1.Cells.Add(Me.GridCell2)
        Me.GridRow1.Cells.Add(Me.GridCell3)
        Me.GridRow1.Cells.Add(Me.GridCell4)
        Me.GridRow1.Cells.Add(Me.GridCell5)
        Me.GridRow1.Cells.Add(Me.GridCell6)
        Me.GridRow1.Cells.Add(Me.GridCell7)
        Me.GridRow1.Cells.Add(Me.GridCell8)
        Me.GridRow1.Cells.Add(Me.GridCell9)
        Me.GridRow1.Cells.Add(Me.GridCell10)
        Me.GridRow1.Cells.Add(Me.GridCell11)
        Me.GridRow1.Cells.Add(Me.GridCell12)
        Me.GridRow1.Cells.Add(Me.GridCell13)
        Me.GridRow1.Cells.Add(Me.GridCell14)
        Me.GridRow1.Cells.Add(Me.GridCell15)
        Me.GridRow1.Cells.Add(Me.GridCell16)
        '
        'GridCell1
        '
        Me.GridCell1.Value = "10"
        '
        'GridCell2
        '
        Me.GridCell2.Value = "12345"
        '
        'GridCell3
        '
        Me.GridCell3.Value = "1234567890"
        '
        'GridCell4
        '
        Me.GridCell4.Value = "PGroup1"
        '
        'GridCell5
        '
        Me.GridCell5.Value = "Goup"
        '
        'GridCell6
        '
        Me.GridCell6.Value = "Test1"
        '
        'GridCell7
        '
        Me.GridCell7.Value = "Beschreibung1"
        '
        'GridCell8
        '
        Me.GridCell8.Value = "Beschreibung2"
        '
        'GridCell9
        '
        Me.GridCell9.Value = "Comment"
        '
        'GridCell10
        '
        Me.GridCell10.Value = "STD"
        '
        'GridCell11
        '
        Me.GridCell11.Value = "12.99"
        '
        'GridCell12
        '
        Me.GridCell12.Value = "true"
        '
        'GridCell13
        '
        Me.GridCell13.Value = "true"
        '
        'GridCell14
        '
        Me.GridCell14.Value = "1"
        '
        'GridCell15
        '
        Me.GridCell15.Value = "1"
        '
        'GridCell16
        '
        Me.GridCell16.Value = "false"
        '
        'GridRow2
        '
        Me.GridRow2.Cells.Add(Me.GridCell17)
        Me.GridRow2.Cells.Add(Me.GridCell18)
        '
        'GridCell17
        '
        Me.GridCell17.Value = "20"
        '
        'GridCell18
        '
        Me.GridCell18.Value = "23456"
        '
        'GridRow3
        '
        Me.GridRow3.Cells.Add(Me.GridCell19)
        Me.GridRow3.Cells.Add(Me.GridCell20)
        '
        'GridCell19
        '
        Me.GridCell19.Value = "30"
        '
        'GridCell20
        '
        Me.GridCell20.Value = "34567"
        '
        'DblInp_ChangeAmount
        '
        Me.DblInp_ChangeAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.DblInp_ChangeAmount.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DblInp_ChangeAmount.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DblInp_ChangeAmount.ButtonFreeText.Checked = true
        Me.DblInp_ChangeAmount.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DblInp_ChangeAmount.DisplayFormat = "0.00"
        Me.DblInp_ChangeAmount.FreeTextEntryMode = true
        Me.DblInp_ChangeAmount.Increment = 0.5R
        Me.DblInp_ChangeAmount.Location = New System.Drawing.Point(440, 486)
        Me.DblInp_ChangeAmount.Name = "DblInp_ChangeAmount"
        Me.DblInp_ChangeAmount.ShowUpDown = true
        Me.DblInp_ChangeAmount.Size = New System.Drawing.Size(63, 20)
        Me.DblInp_ChangeAmount.TabIndex = 0
        '
        'Cbb_CustomerList
        '
        Me.Cbb_CustomerList.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Cbb_CustomerList.DisplayMember = "Text"
        Me.Cbb_CustomerList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_CustomerList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_CustomerList.FormattingEnabled = true
        Me.Cbb_CustomerList.ItemHeight = 15
        Me.Cbb_CustomerList.Location = New System.Drawing.Point(198, 486)
        Me.Cbb_CustomerList.Name = "Cbb_CustomerList"
        Me.Cbb_CustomerList.Size = New System.Drawing.Size(220, 21)
        Me.Cbb_CustomerList.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_CustomerList.TabIndex = 8
        '
        'LabelX2
        '
        Me.LabelX2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Location = New System.Drawing.Point(422, 485)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(16, 23)
        Me.LabelX2.TabIndex = 9
        Me.LabelX2.Text = "um"
        '
        'SwBtn_SelectPriceChangeArt
        '
        Me.SwBtn_SelectPriceChangeArt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.SwBtn_SelectPriceChangeArt.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.SwBtn_SelectPriceChangeArt.Location = New System.Drawing.Point(7, 485)
        Me.SwBtn_SelectPriceChangeArt.Name = "SwBtn_SelectPriceChangeArt"
        Me.SwBtn_SelectPriceChangeArt.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(128,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.SwBtn_SelectPriceChangeArt.OffText = "prozentuale Preisänderung für"
        Me.SwBtn_SelectPriceChangeArt.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(128,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.SwBtn_SelectPriceChangeArt.OnText = "Preisänderung für"
        Me.SwBtn_SelectPriceChangeArt.Size = New System.Drawing.Size(189, 23)
        Me.SwBtn_SelectPriceChangeArt.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.SwBtn_SelectPriceChangeArt.SwitchClickTogglesValue = true
        Me.SwBtn_SelectPriceChangeArt.SwitchWidth = 20
        Me.SwBtn_SelectPriceChangeArt.TabIndex = 10
        '
        'Lbl_ChangeSign
        '
        Me.Lbl_ChangeSign.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Lbl_ChangeSign.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_ChangeSign.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_ChangeSign.Location = New System.Drawing.Point(505, 485)
        Me.Lbl_ChangeSign.Name = "Lbl_ChangeSign"
        Me.Lbl_ChangeSign.Size = New System.Drawing.Size(11, 23)
        Me.Lbl_ChangeSign.TabIndex = 12
        Me.Lbl_ChangeSign.Text = "%"
        '
        'Btn_NewMaterial
        '
        Me.Btn_NewMaterial.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_NewMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_NewMaterial.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_NewMaterial.Image = Global.ProStruktura.My.Resources.Resources._new
        Me.Btn_NewMaterial.Location = New System.Drawing.Point(1004, 485)
        Me.Btn_NewMaterial.Name = "Btn_NewMaterial"
        Me.Btn_NewMaterial.Size = New System.Drawing.Size(114, 23)
        Me.Btn_NewMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_NewMaterial.TabIndex = 16
        Me.Btn_NewMaterial.Text = "neues Material"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.Image = Global.ProStruktura.My.Resources.Resources.arrow_up_green_16
        Me.PictureBox1.Location = New System.Drawing.Point(518, 485)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(21, 23)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox1.TabIndex = 15
        Me.PictureBox1.TabStop = false
        '
        'Btn_InsertMissingPrices
        '
        Me.Btn_InsertMissingPrices.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_InsertMissingPrices.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_InsertMissingPrices.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_InsertMissingPrices.Image = Global.ProStruktura.My.Resources.Resources.maintenance_16
        Me.Btn_InsertMissingPrices.Location = New System.Drawing.Point(216, 513)
        Me.Btn_InsertMissingPrices.Name = "Btn_InsertMissingPrices"
        Me.Btn_InsertMissingPrices.Size = New System.Drawing.Size(204, 23)
        Me.Btn_InsertMissingPrices.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_InsertMissingPrices.TabIndex = 14
        Me.Btn_InsertMissingPrices.Text = "fehlende Preise eintragen"
        '
        'Btn_ChangePrices
        '
        Me.Btn_ChangePrices.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ChangePrices.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_ChangePrices.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ChangePrices.Image = Global.ProStruktura.My.Resources.Resources.process_16
        Me.Btn_ChangePrices.Location = New System.Drawing.Point(545, 485)
        Me.Btn_ChangePrices.Name = "Btn_ChangePrices"
        Me.Btn_ChangePrices.Size = New System.Drawing.Size(149, 23)
        Me.Btn_ChangePrices.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ChangePrices.TabIndex = 13
        Me.Btn_ChangePrices.Text = "ausführen"
        Me.Btn_ChangePrices.Tooltip = "Die Preisänderung wird zuerst auf die obige Auflistung ausgeführt. Erst nach dem "& _ 
    "expliziten Speichern werden die Änderungen in die Datenbank übernommen."
        '
        'Btn_SaveClose
        '
        Me.Btn_SaveClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_SaveClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveClose.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_SaveClose.Location = New System.Drawing.Point(848, 513)
        Me.Btn_SaveClose.Name = "Btn_SaveClose"
        Me.Btn_SaveClose.Size = New System.Drawing.Size(150, 23)
        Me.Btn_SaveClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveClose.TabIndex = 11
        Me.Btn_SaveClose.Text = "speichern && schliessen"
        '
        'Btn_close
        '
        Me.Btn_close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_close.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_close.Location = New System.Drawing.Point(1004, 513)
        Me.Btn_close.Name = "Btn_close"
        Me.Btn_close.Size = New System.Drawing.Size(114, 23)
        Me.Btn_close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_close.TabIndex = 6
        Me.Btn_close.Text = "schliessen"
        '
        'Btn_Save
        '
        Me.Btn_Save.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Save.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Save.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Save.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_Save.Location = New System.Drawing.Point(728, 513)
        Me.Btn_Save.Name = "Btn_Save"
        Me.Btn_Save.Size = New System.Drawing.Size(114, 23)
        Me.Btn_Save.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Save.TabIndex = 5
        Me.Btn_Save.Text = "speichern"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = true
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Bar1.IsMaximized = false
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LblI_InfoText, Me.ProgressBarItem1, Me.ProgressBarItem2})
        Me.Bar1.Location = New System.Drawing.Point(0, 539)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(1124, 25)
        Me.Bar1.Stretch = true
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 0
        Me.Bar1.TabStop = false
        Me.Bar1.Text = "Bar1"
        '
        'LblI_InfoText
        '
        Me.LblI_InfoText.Name = "LblI_InfoText"
        Me.LblI_InfoText.Stretch = true
        Me.LblI_InfoText.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'ProgressBarItem1
        '
        '
        '
        '
        Me.ProgressBarItem1.BackStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ProgressBarItem1.ChunkGradientAngle = 0!
        Me.ProgressBarItem1.MenuVisibility = DevComponents.DotNetBar.eMenuVisibility.VisibleIfRecentlyUsed
        Me.ProgressBarItem1.Name = "ProgressBarItem1"
        Me.ProgressBarItem1.RecentlyUsed = false
        Me.ProgressBarItem1.TextVisible = true
        Me.ProgressBarItem1.Width = 300
        '
        'ProgressBarItem2
        '
        '
        '
        '
        Me.ProgressBarItem2.BackStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ProgressBarItem2.ChunkGradientAngle = 0!
        Me.ProgressBarItem2.MenuVisibility = DevComponents.DotNetBar.eMenuVisibility.VisibleAlways
        Me.ProgressBarItem2.Name = "ProgressBarItem2"
        Me.ProgressBarItem2.RecentlyUsed = false
        Me.ProgressBarItem2.TextVisible = true
        Me.ProgressBarItem2.Width = 300
        '
        'Btn_Refresh
        '
        Me.Btn_Refresh.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Refresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Refresh.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Refresh.Image = Global.ProStruktura.My.Resources.Resources.refresh_blue_16
        Me.Btn_Refresh.Location = New System.Drawing.Point(728, 485)
        Me.Btn_Refresh.Name = "Btn_Refresh"
        Me.Btn_Refresh.Size = New System.Drawing.Size(114, 23)
        Me.Btn_Refresh.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Refresh.TabIndex = 17
        Me.Btn_Refresh.Text = "neu laden"
        '
        'Btn_DeleteMaterial
        '
        Me.Btn_DeleteMaterial.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DeleteMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_DeleteMaterial.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DeleteMaterial.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_DeleteMaterial.Location = New System.Drawing.Point(848, 485)
        Me.Btn_DeleteMaterial.Name = "Btn_DeleteMaterial"
        Me.Btn_DeleteMaterial.Size = New System.Drawing.Size(150, 23)
        Me.Btn_DeleteMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DeleteMaterial.TabIndex = 18
        Me.Btn_DeleteMaterial.Text = "Material löschen"
        '
        'Lbl_Check
        '
        Me.Lbl_Check.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Lbl_Check.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Check.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Check.Location = New System.Drawing.Point(696, 485)
        Me.Lbl_Check.Name = "Lbl_Check"
        Me.Lbl_Check.Size = New System.Drawing.Size(20, 23)
        Me.Lbl_Check.Symbol = ""
        Me.Lbl_Check.SymbolColor = System.Drawing.Color.Lime
        Me.Lbl_Check.SymbolSize = 12!
        Me.Lbl_Check.TabIndex = 19
        '
        'Btn_UseOverallMainPrice
        '
        Me.Btn_UseOverallMainPrice.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_UseOverallMainPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_UseOverallMainPrice.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_UseOverallMainPrice.Image = Global.ProStruktura.My.Resources.Resources.maintenance_16
        Me.Btn_UseOverallMainPrice.Location = New System.Drawing.Point(7, 513)
        Me.Btn_UseOverallMainPrice.Name = "Btn_UseOverallMainPrice"
        Me.Btn_UseOverallMainPrice.Size = New System.Drawing.Size(204, 23)
        Me.Btn_UseOverallMainPrice.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_UseOverallMainPrice.TabIndex = 20
        Me.Btn_UseOverallMainPrice.Text = "Alle Preise auf Hauptpreis setzen"
        '
        'frmAdminMaterial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1124, 564)
        Me.Controls.Add(Me.Btn_UseOverallMainPrice)
        Me.Controls.Add(Me.Lbl_Check)
        Me.Controls.Add(Me.Btn_DeleteMaterial)
        Me.Controls.Add(Me.Btn_Refresh)
        Me.Controls.Add(Me.Bar1)
        Me.Controls.Add(Me.Btn_NewMaterial)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Btn_InsertMissingPrices)
        Me.Controls.Add(Me.Btn_ChangePrices)
        Me.Controls.Add(Me.Lbl_ChangeSign)
        Me.Controls.Add(Me.Btn_SaveClose)
        Me.Controls.Add(Me.SwBtn_SelectPriceChangeArt)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.Cbb_CustomerList)
        Me.Controls.Add(Me.DblInp_ChangeAmount)
        Me.Controls.Add(Me.Btn_close)
        Me.Controls.Add(Me.Btn_Save)
        Me.Controls.Add(Me.Sgc_Material)
        Me.DoubleBuffered = true
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1140, 480)
        Me.Name = "frmAdminMaterial"
        Me.Text = "Materialliste verwalten"
        CType(Me.DblInp_ChangeAmount,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents Sgc_Material As DevComponents.DotNetBar.SuperGrid.SuperGridControl
    Friend WithEvents Btn_Save As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GridColumn1 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn3 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn4 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn5 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn6 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn7 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn8 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn9 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn10 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn11 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn12 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn14 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn15 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn16 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn17 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn18 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridRow1 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell1 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell2 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell3 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell4 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell5 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell6 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell7 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell8 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell9 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell10 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell11 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell12 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell13 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell14 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell15 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell16 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridRow2 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell17 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell18 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridRow3 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell19 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell20 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents DblInp_ChangeAmount As DevComponents.Editors.DoubleInput
    Friend WithEvents Cbb_CustomerList As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SwBtn_SelectPriceChangeArt As DevComponents.DotNetBar.Controls.SwitchButton
    Friend WithEvents Btn_SaveClose As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_ChangeSign As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_ChangePrices As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_InsertMissingPrices As DevComponents.DotNetBar.ButtonX
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btn_NewMaterial As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents LblI_InfoText As DevComponents.DotNetBar.LabelItem
    Friend WithEvents ProgressBarItem1 As DevComponents.DotNetBar.ProgressBarItem
    Friend WithEvents Btn_Refresh As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ProgressBarItem2 As DevComponents.DotNetBar.ProgressBarItem
    Friend WithEvents Btn_DeleteMaterial As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_Check As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_UseOverallMainPrice As DevComponents.DotNetBar.ButtonX
End Class
