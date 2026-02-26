<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEditOrder
    Inherits DevComponents.DotNetBar.OfficeForm
    'Inherits DevComponents.DotNetBar.RibbonForm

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
        Dim Background1 As DevComponents.DotNetBar.SuperGrid.Style.Background = New DevComponents.DotNetBar.SuperGrid.Style.Background()
        Dim Background2 As DevComponents.DotNetBar.SuperGrid.Style.Background = New DevComponents.DotNetBar.SuperGrid.Style.Background()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditOrder))
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_OrderId = New DevComponents.DotNetBar.LabelX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Customer = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_ConstructionSite = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_LpNumber = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_ContractNumber = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_JobNumber = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_ExternalOrderId = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Tb_ExternalOrderIdNumber = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.Dti_OrderDate = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX14 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_Purchaser = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX15 = New DevComponents.DotNetBar.LabelX()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Stc_WorkDescription = New DevComponents.DotNetBar.SuperTabControl()
        Me.SuperTabControlPanel1 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.TextBoxX20 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.SuperTabItem1 = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel8 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel7 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel6 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel5 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel4 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel3 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabControlPanel2 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX29 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX25 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX19 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX24 = New DevComponents.DotNetBar.LabelX()
        Me.TextBoxX18 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX1 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX9 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX11 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX12 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX13 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX14 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.DblInp_Length = New DevComponents.Editors.DoubleInput()
        Me.DblInp_Width = New DevComponents.Editors.DoubleInput()
        Me.DblInp_Height = New DevComponents.Editors.DoubleInput()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX16 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX17 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX18 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX19 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX20 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX21 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX22 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Save = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX26 = New DevComponents.DotNetBar.LabelX()
        Me.Dti_TimeOfSupply = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX23 = New DevComponents.DotNetBar.LabelX()
        Me.DateTimeInput3 = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX27 = New DevComponents.DotNetBar.LabelX()
        Me.ComboBoxEx1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Lbl_Headline = New DevComponents.DotNetBar.LabelX()
        Me.SGC_WorkingHours = New DevComponents.DotNetBar.SuperGrid.SuperGridControl()
        Me.GCol_Symbol = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Edit = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Copy = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_Delete = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn1 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn2 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn3 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn9 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn10 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn11 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn12 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn13 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn14 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn15 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn19 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn4 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn5 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn6 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn21 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn65 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn34 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn35 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn36 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn37 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn39 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn40 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn41 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn42 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn43 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn44 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn45 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn46 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn47 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn48 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn49 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn50 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn51 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn52 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn53 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn54 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn55 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn56 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn57 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn58 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn59 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn60 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn61 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn62 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridRow4 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell41 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell45 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell49 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell46 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell47 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridRow1 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell1 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell2 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell3 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell4 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell5 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell6 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell7 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell8 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell31 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell32 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell33 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell34 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell35 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell36 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell37 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell38 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell39 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell9 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell10 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell11 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell12 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell13 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell14 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell15 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell16 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell17 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridColumn17 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn18 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.Split_EditOrder = New System.Windows.Forms.SplitContainer()
        Me.Btn_OrderAddWorkingHours = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_OrderAddMaterial = New DevComponents.DotNetBar.ButtonX()
        Me.SGC_Material = New DevComponents.DotNetBar.SuperGrid.SuperGridControl()
        Me.GridColumn66 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn20 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn7 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn23 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn25 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn26 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn27 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GCol_KW = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn24 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn28 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn29 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn30 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn31 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn32 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn33 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn38 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridColumn63 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.GridRow3 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell40 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell42 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell48 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell43 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell44 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridRow2 = New DevComponents.DotNetBar.SuperGrid.GridRow()
        Me.GridCell18 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell19 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell20 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell21 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell22 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell23 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell24 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell25 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell26 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell27 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell28 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell29 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridCell30 = New DevComponents.DotNetBar.SuperGrid.GridCell()
        Me.GridColumn64 = New DevComponents.DotNetBar.SuperGrid.GridColumn()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Lbl_OfficeID = New DevComponents.DotNetBar.LabelX()
        Me.SuperValidator1 = New DevComponents.DotNetBar.Validator.SuperValidator()
        Me.RequiredFieldValidator5 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator6 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator7 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator3 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator4 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator2 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator1 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.RequiredFieldValidator8 = New DevComponents.DotNetBar.Validator.RequiredFieldValidator("Your error message here.")
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.StyleManager1 = New DevComponents.DotNetBar.StyleManager(Me.components)
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.BtnI_Cancel = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_Save = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_SaveGoOn = New DevComponents.DotNetBar.ButtonItem()
        Me.SwBtn_LeaveOrderOpen = New DevComponents.DotNetBar.SwitchButtonItem()
        Me.Auftragsstatus = New DevComponents.DotNetBar.LabelItem()
        Me.Tlp_OrderAttachement = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_DeleteAttachment = New DevComponents.DotNetBar.ButtonX()
        Me.ListBoxAdv1 = New DevComponents.DotNetBar.ListBoxAdv()
        Me.Btn_ShowAttachment = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SaveAttachment = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_AddAttachment = New DevComponents.DotNetBar.ButtonX()
        Me.HelpProvider1 = New System.Windows.Forms.HelpProvider()
        Me.GrpPanel_OrderData = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_OpenHistory = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SaveGoOn = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Cancel = New DevComponents.DotNetBar.ButtonX()
        Me.PictureBox_CompanyLogo = New System.Windows.Forms.PictureBox()
        CType(Me.Dti_OrderDate,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TableLayoutPanel2.SuspendLayout
        CType(Me.Stc_WorkDescription,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Stc_WorkDescription.SuspendLayout
        Me.SuperTabControlPanel1.SuspendLayout
        CType(Me.DblInp_Length,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DblInp_Width,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DblInp_Height,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Dti_TimeOfSupply,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DateTimeInput3,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Split_EditOrder,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Split_EditOrder.Panel1.SuspendLayout
        Me.Split_EditOrder.Panel2.SuspendLayout
        Me.Split_EditOrder.SuspendLayout
        Me.TableLayoutPanel3.SuspendLayout
        CType(Me.ErrorProvider1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Tlp_OrderAttachement.SuspendLayout
        Me.GrpPanel_OrderData.SuspendLayout
        CType(Me.PictureBox_CompanyLogo,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX1.Location = New System.Drawing.Point(547, 3)
        Me.LabelX1.Name = "LabelX1"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX1, 2)
        Me.LabelX1.Size = New System.Drawing.Size(77, 14)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 1
        Me.LabelX1.Text = "Auftrags-Nr.:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Lbl_OrderId
        '
        Me.Lbl_OrderId.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_OrderId.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_OrderId.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Lbl_OrderId, "Auftrags-Nummer")
        Me.Lbl_OrderId.Location = New System.Drawing.Point(630, 3)
        Me.Lbl_OrderId.Name = "Lbl_OrderId"
        Me.TableLayoutPanel3.SetRowSpan(Me.Lbl_OrderId, 2)
        Me.HelpProvider1.SetShowHelp(Me.Lbl_OrderId, true)
        Me.Lbl_OrderId.Size = New System.Drawing.Size(93, 14)
        Me.Lbl_OrderId.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_OrderId.TabIndex = 2
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX3.Location = New System.Drawing.Point(547, 23)
        Me.LabelX3.Name = "LabelX3"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX3, 2)
        Me.LabelX3.Size = New System.Drawing.Size(77, 14)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 5
        Me.LabelX3.Text = "Niederlassung:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Center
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
        Me.LabelX4.Location = New System.Drawing.Point(547, 43)
        Me.LabelX4.Name = "LabelX4"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX4, 2)
        Me.LabelX4.Size = New System.Drawing.Size(176, 14)
        Me.LabelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX4.TabIndex = 6
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Center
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
        Me.LabelX6.Location = New System.Drawing.Point(379, 3)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(88, 18)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 2
        Me.LabelX6.Text = "Besteller:"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Customer
        '
        Me.Tb_Customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.Tb_Customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.Tb_Customer.AutoSelectAll = true
        '
        '
        '
        Me.Tb_Customer.Border.Class = "TextBoxBorder"
        Me.Tb_Customer.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel2.SetColumnSpan(Me.Tb_Customer, 4)
        Me.Tb_Customer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_Customer, "Besteller")
        Me.Tb_Customer.Location = New System.Drawing.Point(473, 3)
        Me.Tb_Customer.Name = "Tb_Customer"
        Me.Tb_Customer.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_Customer, true)
        Me.Tb_Customer.Size = New System.Drawing.Size(370, 20)
        Me.Tb_Customer.TabIndex = 3
        Me.SuperValidator1.SetValidator1(Me.Tb_Customer, Me.RequiredFieldValidator5)
        Me.Tb_Customer.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_Customer.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_Customer.WatermarkText = "Besteller"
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
        Me.LabelX7.Size = New System.Drawing.Size(88, 18)
        Me.LabelX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX7.TabIndex = 5
        Me.LabelX7.Text = "Anlage:"
        Me.LabelX7.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_ConstructionSite
        '
        Me.Tb_ConstructionSite.AutoSelectAll = true
        '
        '
        '
        Me.Tb_ConstructionSite.Border.Class = "TextBoxBorder"
        Me.Tb_ConstructionSite.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_ConstructionSite.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_ConstructionSite, "Anlage")
        Me.Tb_ConstructionSite.Location = New System.Drawing.Point(97, 27)
        Me.Tb_ConstructionSite.Name = "Tb_ConstructionSite"
        Me.Tb_ConstructionSite.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_ConstructionSite, true)
        Me.Tb_ConstructionSite.Size = New System.Drawing.Size(88, 20)
        Me.Tb_ConstructionSite.TabIndex = 6
        Me.SuperValidator1.SetValidator1(Me.Tb_ConstructionSite, Me.RequiredFieldValidator6)
        Me.Tb_ConstructionSite.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_ConstructionSite.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_ConstructionSite.WatermarkText = "Anlage"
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
        Me.LabelX8.Location = New System.Drawing.Point(191, 27)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(88, 18)
        Me.LabelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX8.TabIndex = 7
        Me.LabelX8.Text = "LP-Nr.:"
        Me.LabelX8.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_LpNumber
        '
        Me.Tb_LpNumber.AutoSelectAll = true
        '
        '
        '
        Me.Tb_LpNumber.Border.Class = "TextBoxBorder"
        Me.Tb_LpNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_LpNumber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_LpNumber, "LP-Nummer")
        Me.Tb_LpNumber.Location = New System.Drawing.Point(285, 27)
        Me.Tb_LpNumber.Name = "Tb_LpNumber"
        Me.Tb_LpNumber.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_LpNumber, true)
        Me.Tb_LpNumber.Size = New System.Drawing.Size(88, 20)
        Me.Tb_LpNumber.TabIndex = 8
        Me.SuperValidator1.SetValidator1(Me.Tb_LpNumber, Me.RequiredFieldValidator7)
        Me.Tb_LpNumber.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_LpNumber.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_LpNumber.WatermarkText = "LP-Nr."
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX9.Location = New System.Drawing.Point(379, 27)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(88, 18)
        Me.LabelX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX9.TabIndex = 9
        Me.LabelX9.Text = "Kontrakt-Nr.:"
        Me.LabelX9.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_ContractNumber
        '
        Me.Tb_ContractNumber.AutoSelectAll = true
        '
        '
        '
        Me.Tb_ContractNumber.Border.Class = "TextBoxBorder"
        Me.Tb_ContractNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_ContractNumber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_ContractNumber, "Kontrakt-Nummer")
        Me.Tb_ContractNumber.Location = New System.Drawing.Point(473, 27)
        Me.Tb_ContractNumber.Name = "Tb_ContractNumber"
        Me.Tb_ContractNumber.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_ContractNumber, true)
        Me.Tb_ContractNumber.Size = New System.Drawing.Size(88, 20)
        Me.Tb_ContractNumber.TabIndex = 10
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX10.Location = New System.Drawing.Point(567, 27)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(88, 18)
        Me.LabelX10.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX10.TabIndex = 11
        Me.LabelX10.Text = "Ext. Auftrags-Nr.:"
        Me.LabelX10.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_JobNumber
        '
        Me.Tb_JobNumber.AutoSelectAll = true
        '
        '
        '
        Me.Tb_JobNumber.Border.Class = "TextBoxBorder"
        Me.Tb_JobNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel2.SetColumnSpan(Me.Tb_JobNumber, 2)
        Me.Tb_JobNumber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_JobNumber, "Auftragsnummer")
        Me.Tb_JobNumber.Location = New System.Drawing.Point(661, 27)
        Me.Tb_JobNumber.Name = "Tb_JobNumber"
        Me.Tb_JobNumber.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_JobNumber, true)
        Me.Tb_JobNumber.Size = New System.Drawing.Size(182, 20)
        Me.Tb_JobNumber.TabIndex = 12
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
        Me.LabelX11.Location = New System.Drawing.Point(729, 35)
        Me.LabelX11.Name = "LabelX11"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX11, 3)
        Me.LabelX11.Size = New System.Drawing.Size(122, 20)
        Me.LabelX11.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX11.TabIndex = 7
        Me.LabelX11.Text = "Best. Nr.:"
        Me.LabelX11.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_ExternalOrderId
        '
        Me.Tb_ExternalOrderId.AutoSelectAll = true
        '
        '
        '
        Me.Tb_ExternalOrderId.Border.Class = "TextBoxBorder"
        Me.Tb_ExternalOrderId.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_ExternalOrderId.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_ExternalOrderId, "ExterneOrderId")
        Me.Tb_ExternalOrderId.Location = New System.Drawing.Point(857, 35)
        Me.Tb_ExternalOrderId.Name = "Tb_ExternalOrderId"
        Me.Tb_ExternalOrderId.PreventEnterBeep = true
        Me.TableLayoutPanel3.SetRowSpan(Me.Tb_ExternalOrderId, 3)
        Me.HelpProvider1.SetShowHelp(Me.Tb_ExternalOrderId, true)
        Me.Tb_ExternalOrderId.Size = New System.Drawing.Size(119, 20)
        Me.Tb_ExternalOrderId.TabIndex = 8
        Me.SuperValidator1.SetValidator1(Me.Tb_ExternalOrderId, Me.RequiredFieldValidator3)
        Me.Tb_ExternalOrderId.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_ExternalOrderId.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_ExternalOrderId.WatermarkText = "Best. Nr."
        '
        'Tb_ExternalOrderIdNumber
        '
        Me.Tb_ExternalOrderIdNumber.AutoSelectAll = true
        '
        '
        '
        Me.Tb_ExternalOrderIdNumber.Border.Class = "TextBoxBorder"
        Me.Tb_ExternalOrderIdNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_ExternalOrderIdNumber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_ExternalOrderIdNumber, "ExterneOrderIdNummer")
        Me.Tb_ExternalOrderIdNumber.Location = New System.Drawing.Point(992, 35)
        Me.Tb_ExternalOrderIdNumber.Name = "Tb_ExternalOrderIdNumber"
        Me.Tb_ExternalOrderIdNumber.PreventEnterBeep = true
        Me.TableLayoutPanel3.SetRowSpan(Me.Tb_ExternalOrderIdNumber, 3)
        Me.HelpProvider1.SetShowHelp(Me.Tb_ExternalOrderIdNumber, true)
        Me.Tb_ExternalOrderIdNumber.Size = New System.Drawing.Size(37, 20)
        Me.Tb_ExternalOrderIdNumber.TabIndex = 10
        Me.Tb_ExternalOrderIdNumber.Text = "001"
        Me.SuperValidator1.SetValidator1(Me.Tb_ExternalOrderIdNumber, Me.RequiredFieldValidator4)
        Me.Tb_ExternalOrderIdNumber.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_ExternalOrderIdNumber.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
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
        Me.LabelX13.Location = New System.Drawing.Point(729, 3)
        Me.LabelX13.Name = "LabelX13"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX13, 3)
        Me.LabelX13.Size = New System.Drawing.Size(122, 20)
        Me.LabelX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX13.TabIndex = 3
        Me.LabelX13.Text = "Bestelldatum:"
        Me.LabelX13.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Dti_OrderDate
        '
        '
        '
        '
        Me.Dti_OrderDate.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dti_OrderDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_OrderDate.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dti_OrderDate.ButtonDropDown.Visible = true
        Me.TableLayoutPanel3.SetColumnSpan(Me.Dti_OrderDate, 3)
        Me.Dti_OrderDate.CustomFormat = "dd.MM.yyyy"
        Me.Dti_OrderDate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Dti_OrderDate.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.HelpProvider1.SetHelpKeyword(Me.Dti_OrderDate, "Bestelldatum")
        Me.Dti_OrderDate.IsPopupCalendarOpen = false
        Me.Dti_OrderDate.Location = New System.Drawing.Point(857, 3)
        '
        '
        '
        '
        '
        '
        Me.Dti_OrderDate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_OrderDate.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dti_OrderDate.MonthCalendar.ClearButtonVisible = true
        '
        '
        '
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dti_OrderDate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_OrderDate.MonthCalendar.DisplayMonth = New Date(2017, 10, 1, 0, 0, 0, 0)
        Me.Dti_OrderDate.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.Dti_OrderDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dti_OrderDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_OrderDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dti_OrderDate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_OrderDate.MonthCalendar.TodayButtonVisible = true
        Me.Dti_OrderDate.Name = "Dti_OrderDate"
        Me.TableLayoutPanel3.SetRowSpan(Me.Dti_OrderDate, 3)
        Me.HelpProvider1.SetShowHelp(Me.Dti_OrderDate, true)
        Me.Dti_OrderDate.Size = New System.Drawing.Size(172, 20)
        Me.Dti_OrderDate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dti_OrderDate.TabIndex = 4
        Me.SuperValidator1.SetValidator1(Me.Dti_OrderDate, Me.RequiredFieldValidator2)
        Me.Dti_OrderDate.Value = New Date(2017, 10, 30, 3, 15, 23, 0)
        Me.Dti_OrderDate.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Dti_OrderDate.WatermarkText = "Bestelldatum"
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
        Me.LabelX14.Location = New System.Drawing.Point(982, 35)
        Me.LabelX14.Name = "LabelX14"
        Me.TableLayoutPanel3.SetRowSpan(Me.LabelX14, 3)
        Me.LabelX14.Size = New System.Drawing.Size(4, 22)
        Me.LabelX14.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX14.TabIndex = 9
        Me.LabelX14.Text = "."
        Me.LabelX14.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Tb_Purchaser
        '
        Me.Tb_Purchaser.AutoSelectAll = true
        '
        '
        '
        Me.Tb_Purchaser.Border.Class = "TextBoxBorder"
        Me.Tb_Purchaser.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel2.SetColumnSpan(Me.Tb_Purchaser, 3)
        Me.Tb_Purchaser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Tb_Purchaser, "Auftraggeber")
        Me.Tb_Purchaser.Location = New System.Drawing.Point(97, 3)
        Me.Tb_Purchaser.Name = "Tb_Purchaser"
        Me.Tb_Purchaser.PreventEnterBeep = true
        Me.HelpProvider1.SetShowHelp(Me.Tb_Purchaser, true)
        Me.Tb_Purchaser.Size = New System.Drawing.Size(276, 20)
        Me.Tb_Purchaser.TabIndex = 1
        Me.SuperValidator1.SetValidator1(Me.Tb_Purchaser, Me.RequiredFieldValidator1)
        Me.Tb_Purchaser.WatermarkBehavior = DevComponents.DotNetBar.eWatermarkBehavior.HideNonEmpty
        Me.Tb_Purchaser.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Tb_Purchaser.WatermarkText = "Auftraggeber"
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
        Me.LabelX15.Size = New System.Drawing.Size(88, 18)
        Me.LabelX15.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX15.TabIndex = 0
        Me.LabelX15.Text = "Auftraggeber:"
        Me.LabelX15.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TableLayoutPanel2
        '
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
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 294!))
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_Purchaser, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX6, 4, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Stc_WorkDescription, 9, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX15, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX29, 9, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_JobNumber, 7, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX10, 6, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_ContractNumber, 5, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX9, 4, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_LpNumber, 3, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_Customer, 5, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX8, 2, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Tb_ConstructionSite, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX25, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX19, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX24, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX7, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX18, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX1, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX9, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX11, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX12, 3, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX13, 4, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TextBoxX14, 5, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Length, 6, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Width, 7, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.DblInp_Height, 8, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX5, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX12, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX16, 2, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX17, 3, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX18, 4, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX19, 5, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX20, 6, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX21, 7, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX22, 8, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Btn_Save, 7, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX26, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.Dti_TimeOfSupply, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX23, 2, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.DateTimeInput3, 3, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LabelX27, 5, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.ComboBoxEx1, 6, 5)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 7
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1143, 168)
        Me.TableLayoutPanel2.TabIndex = 3
        '
        'Stc_WorkDescription
        '
        Me.Stc_WorkDescription.CloseButtonOnTabsAlwaysDisplayed = false
        '
        '
        '
        '
        '
        '
        Me.Stc_WorkDescription.ControlBox.CloseBox.Name = ""
        Me.Stc_WorkDescription.ControlBox.CloseBox.Visible = true
        '
        '
        '
        Me.Stc_WorkDescription.ControlBox.MenuBox.Name = ""
        Me.Stc_WorkDescription.ControlBox.Name = ""
        Me.Stc_WorkDescription.ControlBox.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Stc_WorkDescription.ControlBox.MenuBox, Me.Stc_WorkDescription.ControlBox.CloseBox})
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel1)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel8)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel7)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel6)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel5)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel4)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel3)
        Me.Stc_WorkDescription.Controls.Add(Me.SuperTabControlPanel2)
        Me.Stc_WorkDescription.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Stc_WorkDescription.Location = New System.Drawing.Point(849, 27)
        Me.Stc_WorkDescription.Name = "Stc_WorkDescription"
        Me.Stc_WorkDescription.ReorderTabsEnabled = true
        Me.TableLayoutPanel2.SetRowSpan(Me.Stc_WorkDescription, 6)
        Me.Stc_WorkDescription.SelectedTabFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Stc_WorkDescription.SelectedTabIndex = 0
        Me.Stc_WorkDescription.Size = New System.Drawing.Size(291, 138)
        Me.Stc_WorkDescription.TabFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Stc_WorkDescription.TabIndex = 26
        Me.Stc_WorkDescription.Tabs.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.SuperTabItem1})
        '
        'SuperTabControlPanel1
        '
        Me.SuperTabControlPanel1.Controls.Add(Me.TextBoxX20)
        Me.SuperTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel1.Location = New System.Drawing.Point(0, 25)
        Me.SuperTabControlPanel1.Name = "SuperTabControlPanel1"
        Me.SuperTabControlPanel1.Size = New System.Drawing.Size(291, 113)
        Me.SuperTabControlPanel1.TabIndex = 1
        Me.SuperTabControlPanel1.TabItem = Me.SuperTabItem1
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
        Me.TextBoxX20.Location = New System.Drawing.Point(0, 0)
        Me.TextBoxX20.Multiline = true
        Me.TextBoxX20.Name = "TextBoxX20"
        Me.TextBoxX20.PreventEnterBeep = true
        Me.TextBoxX20.Size = New System.Drawing.Size(291, 113)
        Me.TextBoxX20.TabIndex = 25
        '
        'SuperTabItem1
        '
        Me.SuperTabItem1.AttachedControl = Me.SuperTabControlPanel1
        Me.SuperTabItem1.GlobalItem = false
        Me.SuperTabItem1.Name = "SuperTabItem1"
        Me.SuperTabItem1.Text = "Jahr-KW"
        '
        'SuperTabControlPanel8
        '
        Me.SuperTabControlPanel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel8.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel8.Name = "SuperTabControlPanel8"
        Me.SuperTabControlPanel8.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel8.TabIndex = 0
        '
        'SuperTabControlPanel7
        '
        Me.SuperTabControlPanel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel7.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel7.Name = "SuperTabControlPanel7"
        Me.SuperTabControlPanel7.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel7.TabIndex = 0
        '
        'SuperTabControlPanel6
        '
        Me.SuperTabControlPanel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel6.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel6.Name = "SuperTabControlPanel6"
        Me.SuperTabControlPanel6.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel6.TabIndex = 0
        '
        'SuperTabControlPanel5
        '
        Me.SuperTabControlPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel5.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel5.Name = "SuperTabControlPanel5"
        Me.SuperTabControlPanel5.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel5.TabIndex = 0
        '
        'SuperTabControlPanel4
        '
        Me.SuperTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel4.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel4.Name = "SuperTabControlPanel4"
        Me.SuperTabControlPanel4.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel4.TabIndex = 0
        '
        'SuperTabControlPanel3
        '
        Me.SuperTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel3.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel3.Name = "SuperTabControlPanel3"
        Me.SuperTabControlPanel3.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel3.TabIndex = 0
        '
        'SuperTabControlPanel2
        '
        Me.SuperTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel2.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel2.Name = "SuperTabControlPanel2"
        Me.SuperTabControlPanel2.Size = New System.Drawing.Size(291, 138)
        Me.SuperTabControlPanel2.TabIndex = 0
        '
        'LabelX29
        '
        Me.LabelX29.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX29.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX29.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX29.Location = New System.Drawing.Point(849, 3)
        Me.LabelX29.Name = "LabelX29"
        Me.LabelX29.Size = New System.Drawing.Size(291, 18)
        Me.LabelX29.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX29.TabIndex = 9
        Me.LabelX29.Text = "Leistungsbeschreibung:"
        Me.LabelX29.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX25
        '
        Me.LabelX25.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX25.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX25.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX25.Location = New System.Drawing.Point(3, 119)
        Me.LabelX25.Name = "LabelX25"
        Me.LabelX25.Size = New System.Drawing.Size(88, 18)
        Me.LabelX25.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX25.TabIndex = 21
        Me.LabelX25.Text = "Projekt Nr.:"
        Me.LabelX25.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'TextBoxX19
        '
        Me.TextBoxX19.AutoSelectAll = true
        '
        '
        '
        Me.TextBoxX19.Border.Class = "TextBoxBorder"
        Me.TextBoxX19.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TableLayoutPanel2.SetColumnSpan(Me.TextBoxX19, 4)
        Me.TextBoxX19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxX19.Location = New System.Drawing.Point(97, 119)
        Me.TextBoxX19.Name = "TextBoxX19"
        Me.TextBoxX19.PreventEnterBeep = true
        Me.TextBoxX19.Size = New System.Drawing.Size(370, 20)
        Me.TextBoxX19.TabIndex = 26
        '
        'LabelX24
        '
        Me.LabelX24.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX24.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX24.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX24.Location = New System.Drawing.Point(3, 95)
        Me.LabelX24.Name = "LabelX24"
        Me.LabelX24.Size = New System.Drawing.Size(88, 18)
        Me.LabelX24.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX24.TabIndex = 19
        Me.LabelX24.Text = "Ort / Equipment:"
        Me.LabelX24.TextAlignment = System.Drawing.StringAlignment.Far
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
        Me.TextBoxX18.Location = New System.Drawing.Point(97, 95)
        Me.TextBoxX18.Name = "TextBoxX18"
        Me.TextBoxX18.PreventEnterBeep = true
        Me.TextBoxX18.Size = New System.Drawing.Size(746, 20)
        Me.TextBoxX18.TabIndex = 20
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
        Me.TextBoxX1.Location = New System.Drawing.Point(3, 71)
        Me.TextBoxX1.Name = "TextBoxX1"
        Me.TextBoxX1.PreventEnterBeep = true
        Me.TextBoxX1.Size = New System.Drawing.Size(88, 20)
        Me.TextBoxX1.TabIndex = 10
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
        Me.TextBoxX9.Location = New System.Drawing.Point(97, 71)
        Me.TextBoxX9.Name = "TextBoxX9"
        Me.TextBoxX9.PreventEnterBeep = true
        Me.TextBoxX9.Size = New System.Drawing.Size(88, 20)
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
        Me.TextBoxX11.Location = New System.Drawing.Point(191, 71)
        Me.TextBoxX11.Name = "TextBoxX11"
        Me.TextBoxX11.PreventEnterBeep = true
        Me.TextBoxX11.Size = New System.Drawing.Size(88, 20)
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
        Me.TextBoxX12.Location = New System.Drawing.Point(285, 71)
        Me.TextBoxX12.Name = "TextBoxX12"
        Me.TextBoxX12.PreventEnterBeep = true
        Me.TextBoxX12.Size = New System.Drawing.Size(88, 20)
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
        Me.TextBoxX13.Location = New System.Drawing.Point(379, 71)
        Me.TextBoxX13.Name = "TextBoxX13"
        Me.TextBoxX13.PreventEnterBeep = true
        Me.TextBoxX13.Size = New System.Drawing.Size(88, 20)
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
        Me.TextBoxX14.Location = New System.Drawing.Point(473, 71)
        Me.TextBoxX14.Name = "TextBoxX14"
        Me.TextBoxX14.PreventEnterBeep = true
        Me.TextBoxX14.Size = New System.Drawing.Size(88, 20)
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
        Me.DblInp_Length.Location = New System.Drawing.Point(567, 71)
        Me.DblInp_Length.Name = "DblInp_Length"
        Me.DblInp_Length.ShowUpDown = true
        Me.DblInp_Length.Size = New System.Drawing.Size(88, 20)
        Me.DblInp_Length.TabIndex = 16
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
        Me.DblInp_Width.Location = New System.Drawing.Point(661, 71)
        Me.DblInp_Width.Name = "DblInp_Width"
        Me.DblInp_Width.ShowUpDown = true
        Me.DblInp_Width.Size = New System.Drawing.Size(88, 20)
        Me.DblInp_Width.TabIndex = 17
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
        Me.DblInp_Height.Location = New System.Drawing.Point(755, 71)
        Me.DblInp_Height.Name = "DblInp_Height"
        Me.DblInp_Height.ShowUpDown = true
        Me.DblInp_Height.Size = New System.Drawing.Size(88, 20)
        Me.DblInp_Height.TabIndex = 18
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX5.Location = New System.Drawing.Point(3, 51)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(88, 14)
        Me.LabelX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX5.TabIndex = 0
        Me.LabelX5.Text = "Teilprojekt:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX12.Location = New System.Drawing.Point(97, 51)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(88, 14)
        Me.LabelX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX12.TabIndex = 1
        Me.LabelX12.Text = "Kostenträger:"
        Me.LabelX12.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX16
        '
        Me.LabelX16.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX16.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX16.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX16.Location = New System.Drawing.Point(191, 51)
        Me.LabelX16.Name = "LabelX16"
        Me.LabelX16.Size = New System.Drawing.Size(88, 14)
        Me.LabelX16.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX16.TabIndex = 2
        Me.LabelX16.Text = "Nutzer:"
        Me.LabelX16.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX17
        '
        Me.LabelX17.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX17.Location = New System.Drawing.Point(285, 51)
        Me.LabelX17.Name = "LabelX17"
        Me.LabelX17.Size = New System.Drawing.Size(88, 14)
        Me.LabelX17.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX17.TabIndex = 3
        Me.LabelX17.Text = "Kostenstelle:"
        Me.LabelX17.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX18
        '
        Me.LabelX18.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX18.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX18.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX18.Location = New System.Drawing.Point(379, 51)
        Me.LabelX18.Name = "LabelX18"
        Me.LabelX18.Size = New System.Drawing.Size(88, 14)
        Me.LabelX18.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX18.TabIndex = 4
        Me.LabelX18.Text = "Order Pos. Nr.:"
        Me.LabelX18.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX19
        '
        Me.LabelX19.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX19.Location = New System.Drawing.Point(473, 51)
        Me.LabelX19.Name = "LabelX19"
        Me.LabelX19.Size = New System.Drawing.Size(88, 14)
        Me.LabelX19.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX19.TabIndex = 5
        Me.LabelX19.Text = "Aufstellhöhe:"
        Me.LabelX19.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX20
        '
        Me.LabelX20.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX20.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX20.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX20.Location = New System.Drawing.Point(567, 51)
        Me.LabelX20.Name = "LabelX20"
        Me.LabelX20.Size = New System.Drawing.Size(88, 14)
        Me.LabelX20.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX20.TabIndex = 6
        Me.LabelX20.Text = "Länge:"
        Me.LabelX20.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX21
        '
        Me.LabelX21.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX21.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX21.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX21.Location = New System.Drawing.Point(661, 51)
        Me.LabelX21.Name = "LabelX21"
        Me.LabelX21.Size = New System.Drawing.Size(88, 14)
        Me.LabelX21.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX21.TabIndex = 7
        Me.LabelX21.Text = "Breite:"
        Me.LabelX21.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX22
        '
        Me.LabelX22.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX22.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX22.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX22.Location = New System.Drawing.Point(755, 51)
        Me.LabelX22.Name = "LabelX22"
        Me.LabelX22.Size = New System.Drawing.Size(88, 14)
        Me.LabelX22.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX22.TabIndex = 8
        Me.LabelX22.Text = "Höhe:"
        Me.LabelX22.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Btn_Save
        '
        Me.Btn_Save.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Save.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.TableLayoutPanel2.SetColumnSpan(Me.Btn_Save, 2)
        Me.Btn_Save.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Save.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_Save.Location = New System.Drawing.Point(668, 143)
        Me.Btn_Save.Margin = New System.Windows.Forms.Padding(10, 3, 10, 3)
        Me.Btn_Save.Name = "Btn_Save"
        Me.Btn_Save.Size = New System.Drawing.Size(168, 22)
        Me.Btn_Save.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Save.TabIndex = 5
        Me.Btn_Save.Text = "Auftragsdaten speichern"
        '
        'LabelX26
        '
        Me.LabelX26.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX26.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX26.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX26.ForeColor = System.Drawing.Color.Red
        Me.LabelX26.Location = New System.Drawing.Point(3, 143)
        Me.LabelX26.Name = "LabelX26"
        Me.LabelX26.Size = New System.Drawing.Size(88, 22)
        Me.LabelX26.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX26.TabIndex = 22
        Me.LabelX26.Text = "Leistungsdatum:"
        Me.LabelX26.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Dti_TimeOfSupply
        '
        '
        '
        '
        Me.Dti_TimeOfSupply.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dti_TimeOfSupply.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_TimeOfSupply.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dti_TimeOfSupply.ButtonDropDown.Visible = true
        Me.Dti_TimeOfSupply.CustomFormat = "dd.MM.yyyy"
        Me.Dti_TimeOfSupply.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Dti_TimeOfSupply.Format = DevComponents.Editors.eDateTimePickerFormat.Custom
        Me.Dti_TimeOfSupply.IsPopupCalendarOpen = false
        Me.Dti_TimeOfSupply.Location = New System.Drawing.Point(97, 143)
        '
        '
        '
        '
        '
        '
        Me.Dti_TimeOfSupply.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_TimeOfSupply.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dti_TimeOfSupply.MonthCalendar.ClearButtonVisible = true
        '
        '
        '
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dti_TimeOfSupply.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_TimeOfSupply.MonthCalendar.DisplayMonth = New Date(2017, 10, 1, 0, 0, 0, 0)
        Me.Dti_TimeOfSupply.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        '
        '
        '
        Me.Dti_TimeOfSupply.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dti_TimeOfSupply.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dti_TimeOfSupply.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dti_TimeOfSupply.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dti_TimeOfSupply.MonthCalendar.TodayButtonVisible = true
        Me.Dti_TimeOfSupply.Name = "Dti_TimeOfSupply"
        Me.Dti_TimeOfSupply.Size = New System.Drawing.Size(88, 20)
        Me.Dti_TimeOfSupply.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dti_TimeOfSupply.TabIndex = 27
        Me.SuperValidator1.SetValidator1(Me.Dti_TimeOfSupply, Me.RequiredFieldValidator8)
        Me.Dti_TimeOfSupply.Value = New Date(2017, 10, 30, 15, 46, 15, 0)
        Me.Dti_TimeOfSupply.WatermarkColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.Dti_TimeOfSupply.WatermarkText = "Leistungsdatum"
        '
        'LabelX23
        '
        Me.LabelX23.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX23.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelX23.Location = New System.Drawing.Point(191, 143)
        Me.LabelX23.Name = "LabelX23"
        Me.LabelX23.Size = New System.Drawing.Size(88, 22)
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
        Me.DateTimeInput3.Location = New System.Drawing.Point(285, 143)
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
        Me.DateTimeInput3.Size = New System.Drawing.Size(88, 20)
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
        Me.LabelX27.Location = New System.Drawing.Point(473, 119)
        Me.LabelX27.Name = "LabelX27"
        Me.LabelX27.Size = New System.Drawing.Size(88, 18)
        Me.LabelX27.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX27.TabIndex = 24
        Me.LabelX27.Text = "Freigabe durch:"
        Me.LabelX27.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'ComboBoxEx1
        '
        Me.ComboBoxEx1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ComboBoxEx1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TableLayoutPanel2.SetColumnSpan(Me.ComboBoxEx1, 3)
        Me.ComboBoxEx1.DisplayMember = "Text"
        Me.ComboBoxEx1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ComboBoxEx1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ComboBoxEx1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxEx1.FormattingEnabled = true
        Me.ComboBoxEx1.ItemHeight = 15
        Me.ComboBoxEx1.Location = New System.Drawing.Point(567, 119)
        Me.ComboBoxEx1.Name = "ComboBoxEx1"
        Me.ComboBoxEx1.Size = New System.Drawing.Size(276, 21)
        Me.ComboBoxEx1.Sorted = true
        Me.ComboBoxEx1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ComboBoxEx1.TabIndex = 29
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
        Me.Lbl_Headline.Size = New System.Drawing.Size(538, 54)
        Me.Lbl_Headline.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Headline.TabIndex = 0
        Me.Lbl_Headline.Text = "Auftrag"
        Me.Lbl_Headline.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'SGC_WorkingHours
        '
        Me.SGC_WorkingHours.DefaultVisualStyles.TitleStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.SGC_WorkingHours.DefaultVisualStyles.TitleStyles.Default.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.SGC_WorkingHours.DefaultVisualStyles.TitleStyles.Default.TextColor = System.Drawing.Color.Blue
        Me.SGC_WorkingHours.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SGC_WorkingHours.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed
        Me.SGC_WorkingHours.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.SGC_WorkingHours.Location = New System.Drawing.Point(0, 0)
        Me.SGC_WorkingHours.Name = "SGC_WorkingHours"
        '
        '
        '
        Me.SGC_WorkingHours.PrimaryGrid.AllowRowDelete = true
        Me.SGC_WorkingHours.PrimaryGrid.AutoExpandSetGroup = true
        Me.SGC_WorkingHours.PrimaryGrid.AutoHideDeletedRows = false
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GCol_Symbol)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GCol_Edit)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GCol_Copy)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GCol_Delete)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn1)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn2)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn3)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn9)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn10)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn11)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn12)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn13)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn14)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn15)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn19)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn4)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn5)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn6)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn21)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn65)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn34)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn35)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn36)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn37)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn39)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn40)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn41)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn42)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn43)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn44)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn45)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn46)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn47)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn48)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn49)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn50)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn51)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn52)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn53)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn54)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn55)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn56)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn57)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn58)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn59)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn60)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn61)
        Me.SGC_WorkingHours.PrimaryGrid.Columns.Add(Me.GridColumn62)
        '
        '
        '
        Me.SGC_WorkingHours.PrimaryGrid.Footer.Text = ""
        Me.SGC_WorkingHours.PrimaryGrid.Footer.Visible = false
        '
        '
        '
        Me.SGC_WorkingHours.PrimaryGrid.GroupByRow.Text = ""
        Me.SGC_WorkingHours.PrimaryGrid.GroupHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.GroupHeaderClickBehavior.ExpandCollapse
        Me.SGC_WorkingHours.PrimaryGrid.GroupHeaderHeight = 20
        Me.SGC_WorkingHours.PrimaryGrid.GroupRowHeaderVisibility = DevComponents.DotNetBar.SuperGrid.RowHeaderVisibility.Never
        Me.SGC_WorkingHours.PrimaryGrid.GroupSortElement = DevComponents.DotNetBar.SuperGrid.GroupSortElement.CellValue
        '
        '
        '
        Me.SGC_WorkingHours.PrimaryGrid.Header.Text = ""
        Me.SGC_WorkingHours.PrimaryGrid.MultiSelect = false
        Me.SGC_WorkingHours.PrimaryGrid.Rows.Add(Me.GridRow4)
        Me.SGC_WorkingHours.PrimaryGrid.SelectionGranularity = DevComponents.DotNetBar.SuperGrid.SelectionGranularity.Row
        Me.SGC_WorkingHours.PrimaryGrid.ShowGroupUnderline = false
        Me.SGC_WorkingHours.PrimaryGrid.ShowRowHeaders = false
        Me.SGC_WorkingHours.PrimaryGrid.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        '
        '
        Me.SGC_WorkingHours.PrimaryGrid.Title.RowHeaderVisibility = DevComponents.DotNetBar.SuperGrid.RowHeaderVisibility.PanelControlled
        Me.SGC_WorkingHours.PrimaryGrid.Title.Text = "Regiestunden"
        Me.SGC_WorkingHours.PrimaryGrid.UseAlternateRowStyle = true
        Me.SGC_WorkingHours.Size = New System.Drawing.Size(1149, 140)
        Me.SGC_WorkingHours.TabIndex = 0
        '
        'GCol_Symbol
        '
        Me.GCol_Symbol.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCellsExceptHeader
        Me.GCol_Symbol.HeaderText = " "
        Me.GCol_Symbol.MinimumWidth = 10
        Me.GCol_Symbol.Name = "GCol_Symbol"
        Me.GCol_Symbol.Width = 10
        '
        'GCol_Edit
        '
        Me.GCol_Edit.AllowEdit = false
        Me.GCol_Edit.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleLeft
        Me.GCol_Edit.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GCol_Edit.DefaultNewRowCellValue = ""
        Me.GCol_Edit.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GCol_Edit.FilterMatchType = DevComponents.DotNetBar.SuperGrid.FilterMatchType.None
        Me.GCol_Edit.HeaderStyles.Default.TextColor = System.Drawing.Color.Red
        Me.GCol_Edit.HeaderText = " "
        Me.GCol_Edit.MinimumWidth = 30
        Me.GCol_Edit.Name = "GCol_Edit"
        Me.GCol_Edit.ReadOnly = true
        Me.GCol_Edit.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GCol_Edit.Width = 30
        '
        'GCol_Copy
        '
        Me.GCol_Copy.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleLeft
        Me.GCol_Copy.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GCol_Copy.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GCol_Copy.FilterMatchType = DevComponents.DotNetBar.SuperGrid.FilterMatchType.None
        Me.GCol_Copy.HeaderText = " "
        Me.GCol_Copy.MinimumWidth = 30
        Me.GCol_Copy.Name = "GCol_Copy"
        Me.GCol_Copy.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GCol_Copy.Width = 30
        '
        'GCol_Delete
        '
        Me.GCol_Delete.AllowEdit = false
        Me.GCol_Delete.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleLeft
        Me.GCol_Delete.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GCol_Delete.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GCol_Delete.FilterMatchType = DevComponents.DotNetBar.SuperGrid.FilterMatchType.None
        Me.GCol_Delete.HeaderText = " "
        Me.GCol_Delete.MinimumWidth = 30
        Me.GCol_Delete.Name = "GCol_Delete"
        Me.GCol_Delete.ReadOnly = true
        Me.GCol_Delete.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GCol_Delete.Width = 30
        '
        'GridColumn1
        '
        Me.GridColumn1.AllowEdit = false
        Me.GridColumn1.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn1.HeaderText = "Name"
        Me.GridColumn1.Name = "GCol_Name"
        Me.GridColumn1.ReadOnly = true
        Me.GridColumn1.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn2
        '
        Me.GridColumn2.AllowEdit = false
        Me.GridColumn2.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn2.HeaderText = "Qual."
        Me.GridColumn2.Name = "GCol_Qualifikation"
        Me.GridColumn2.ReadOnly = true
        Me.GridColumn2.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn3
        '
        Me.GridColumn3.AllowEdit = false
        Me.GridColumn3.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn3.HeaderText = "Kalenderwoche"
        Me.GridColumn3.Name = "GCol_KW"
        Me.GridColumn3.ReadOnly = true
        Me.GridColumn3.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn9
        '
        Me.GridColumn9.AllowEdit = false
        Me.GridColumn9.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn9.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn9.HeaderText = "Mo"
        Me.GridColumn9.Name = "GCol_Mo"
        Me.GridColumn9.ReadOnly = true
        Me.GridColumn9.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn10
        '
        Me.GridColumn10.AllowEdit = false
        Me.GridColumn10.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn10.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn10.HeaderText = "Di"
        Me.GridColumn10.Name = "GCol_Di"
        Me.GridColumn10.ReadOnly = true
        Me.GridColumn10.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn11
        '
        Me.GridColumn11.AllowEdit = false
        Me.GridColumn11.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn11.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn11.HeaderText = "Mi"
        Me.GridColumn11.Name = "GCol_Mi"
        Me.GridColumn11.ReadOnly = true
        Me.GridColumn11.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn12
        '
        Me.GridColumn12.AllowEdit = false
        Me.GridColumn12.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn12.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn12.HeaderText = "Do"
        Me.GridColumn12.Name = "GCol_Do"
        Me.GridColumn12.ReadOnly = true
        Me.GridColumn12.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn13
        '
        Me.GridColumn13.AllowEdit = false
        Me.GridColumn13.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn13.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn13.HeaderText = "Fr"
        Me.GridColumn13.Name = "GCol_Fr"
        Me.GridColumn13.ReadOnly = true
        Me.GridColumn13.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn14
        '
        Me.GridColumn14.AllowEdit = false
        Me.GridColumn14.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn14.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn14.HeaderText = "Sa"
        Me.GridColumn14.Name = "GCol_Sa"
        Me.GridColumn14.ReadOnly = true
        Me.GridColumn14.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn15
        '
        Me.GridColumn15.AllowEdit = false
        Me.GridColumn15.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn15.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn15.HeaderText = "So"
        Me.GridColumn15.Name = "GCol_So"
        Me.GridColumn15.ReadOnly = true
        Me.GridColumn15.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn19
        '
        Me.GridColumn19.AllowEdit = false
        Me.GridColumn19.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn19.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn19.HeaderText = "Std. gesamt"
        Me.GridColumn19.MinimumWidth = 20
        Me.GridColumn19.Name = "GCol_HoursTotal"
        Me.GridColumn19.ReadOnly = true
        Me.GridColumn19.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GridColumn19.Width = 20
        '
        'GridColumn4
        '
        Me.GridColumn4.AllowEdit = false
        Me.GridColumn4.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn4.HeaderText = "Std. Zuschlag"
        Me.GridColumn4.Name = "GCol_StdZuschlag"
        Me.GridColumn4.ReadOnly = true
        Me.GridColumn4.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn5
        '
        Me.GridColumn5.AllowEdit = false
        Me.GridColumn5.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn5.HeaderText = "Zuschlag in %"
        Me.GridColumn5.Name = "GCol_ZuschlagPercent"
        Me.GridColumn5.ReadOnly = true
        Me.GridColumn5.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn6
        '
        Me.GridColumn6.AllowEdit = false
        Me.GridColumn6.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.Fill
        Me.GridColumn6.HeaderText = "AÜG/Sub Bemerkung"
        Me.GridColumn6.Name = "GCol_Bemerkung"
        Me.GridColumn6.ReadOnly = true
        Me.GridColumn6.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        '
        'GridColumn21
        '
        Me.GridColumn21.HeaderText = "Group"
        Me.GridColumn21.Name = "GCol_Group"
        Me.GridColumn21.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GridColumn21.Visible = false
        '
        'GridColumn65
        '
        Me.GridColumn65.Name = "GCol_MaterialGroup"
        Me.GridColumn65.Visible = false
        '
        'GridColumn34
        '
        Me.GridColumn34.Name = "GCol_From1Mo"
        Me.GridColumn34.Visible = false
        '
        'GridColumn35
        '
        Me.GridColumn35.Name = "GCol_To1Mo"
        Me.GridColumn35.Visible = false
        '
        'GridColumn36
        '
        Me.GridColumn36.Name = "GCol_From2Mo"
        Me.GridColumn36.Visible = false
        '
        'GridColumn37
        '
        Me.GridColumn37.Name = "GCol_To2Mo"
        Me.GridColumn37.Visible = false
        '
        'GridColumn39
        '
        Me.GridColumn39.Name = "GCol_From1Di"
        Me.GridColumn39.Visible = false
        '
        'GridColumn40
        '
        Me.GridColumn40.Name = "GCol_To1Di"
        Me.GridColumn40.Visible = false
        '
        'GridColumn41
        '
        Me.GridColumn41.Name = "GCol_From2Di"
        Me.GridColumn41.Visible = false
        '
        'GridColumn42
        '
        Me.GridColumn42.Name = "GCol_To2Di"
        Me.GridColumn42.Visible = false
        '
        'GridColumn43
        '
        Me.GridColumn43.Name = "GCol_From1Mi"
        Me.GridColumn43.Visible = false
        '
        'GridColumn44
        '
        Me.GridColumn44.Name = "GCol_To1Mi"
        Me.GridColumn44.Visible = false
        '
        'GridColumn45
        '
        Me.GridColumn45.Name = "GCol_From2Mi"
        Me.GridColumn45.Visible = false
        '
        'GridColumn46
        '
        Me.GridColumn46.Name = "GCol_To2Mi"
        Me.GridColumn46.Visible = false
        '
        'GridColumn47
        '
        Me.GridColumn47.Name = "GCol_From1Do"
        Me.GridColumn47.Visible = false
        '
        'GridColumn48
        '
        Me.GridColumn48.Name = "GCol_To1Do"
        Me.GridColumn48.Visible = false
        '
        'GridColumn49
        '
        Me.GridColumn49.Name = "GCol_From2Do"
        Me.GridColumn49.Visible = false
        '
        'GridColumn50
        '
        Me.GridColumn50.Name = "GCol_To2Do"
        Me.GridColumn50.Visible = false
        '
        'GridColumn51
        '
        Me.GridColumn51.Name = "GCol_From1Fr"
        Me.GridColumn51.Visible = false
        '
        'GridColumn52
        '
        Me.GridColumn52.Name = "GCol_To1Fr"
        Me.GridColumn52.Visible = false
        '
        'GridColumn53
        '
        Me.GridColumn53.Name = "GCol_From2Fr"
        Me.GridColumn53.Visible = false
        '
        'GridColumn54
        '
        Me.GridColumn54.Name = "GCol_To2Fr"
        Me.GridColumn54.Visible = false
        '
        'GridColumn55
        '
        Me.GridColumn55.Name = "GCol_From1Sa"
        Me.GridColumn55.Visible = false
        '
        'GridColumn56
        '
        Me.GridColumn56.Name = "GCol_To1Sa"
        Me.GridColumn56.Visible = false
        '
        'GridColumn57
        '
        Me.GridColumn57.Name = "GCol_From2Sa"
        Me.GridColumn57.Visible = false
        '
        'GridColumn58
        '
        Me.GridColumn58.Name = "GCol_To2Sa"
        Me.GridColumn58.Visible = false
        '
        'GridColumn59
        '
        Me.GridColumn59.Name = "GCol_From1So"
        Me.GridColumn59.Visible = false
        '
        'GridColumn60
        '
        Me.GridColumn60.Name = "GCol_To1So"
        Me.GridColumn60.Visible = false
        '
        'GridColumn61
        '
        Me.GridColumn61.Name = "GCol_From2So"
        Me.GridColumn61.Visible = false
        '
        'GridColumn62
        '
        Me.GridColumn62.Name = "GCol_To2So"
        Me.GridColumn62.Visible = false
        '
        'GridRow4
        '
        Me.GridRow4.Cells.Add(Me.GridCell41)
        Me.GridRow4.Cells.Add(Me.GridCell45)
        Me.GridRow4.Cells.Add(Me.GridCell49)
        Me.GridRow4.Cells.Add(Me.GridCell46)
        Me.GridRow4.Cells.Add(Me.GridCell47)
        '
        'GridCell41
        '
        Me.GridCell41.CellStyles.Default.SymbolDef.Symbol = ""
        Me.GridCell41.CellStyles.Default.SymbolDef.SymbolColor = System.Drawing.Color.Green
        '
        'GridCell45
        '
        Me.GridCell45.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.edit_16
        '
        'GridCell49
        '
        Me.GridCell49.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        '
        'GridCell46
        '
        Me.GridCell46.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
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
        Me.GridRow1.Cells.Add(Me.GridCell31)
        Me.GridRow1.Cells.Add(Me.GridCell32)
        Me.GridRow1.Cells.Add(Me.GridCell33)
        Me.GridRow1.Cells.Add(Me.GridCell34)
        Me.GridRow1.Cells.Add(Me.GridCell35)
        Me.GridRow1.Cells.Add(Me.GridCell36)
        Me.GridRow1.Cells.Add(Me.GridCell37)
        Me.GridRow1.Cells.Add(Me.GridCell38)
        Me.GridRow1.Cells.Add(Me.GridCell39)
        Me.GridRow1.Expanded = true
        '
        'GridCell1
        '
        Me.GridCell1.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.edit_16
        Me.GridCell1.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell1.Value = ""
        '
        'GridCell2
        '
        Me.GridCell2.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        Me.GridCell2.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell2.Value = ""
        '
        'GridCell3
        '
        Me.GridCell3.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.GridCell3.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell3.Value = ""
        '
        'GridCell4
        '
        Background1.BackFillType = DevComponents.DotNetBar.SuperGrid.Style.BackFillType.VerticalCenter
        Background1.Color1 = System.Drawing.Color.White
        Background1.Color2 = System.Drawing.Color.FromArgb(CType(CType(192,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(255,Byte),Integer))
        Me.GridCell4.CellStyles.Default.Background = Background1
        Me.GridCell4.Value = "Mitarbeiter Name"
        '
        'GridCell5
        '
        Me.GridCell5.Value = "Mi"
        '
        'GridCell6
        '
        Me.GridCell6.Value = "2017-W31"
        '
        'GridCell7
        '
        Me.GridCell7.Value = "00:00"
        '
        'GridCell8
        '
        Me.GridCell8.Value = "00:00"
        '
        'GridCell31
        '
        Me.GridCell31.Value = "00:00"
        '
        'GridCell32
        '
        Me.GridCell32.Value = "00:00"
        '
        'GridCell33
        '
        Me.GridCell33.Value = "00:00"
        '
        'GridCell34
        '
        Me.GridCell34.Value = "00:00"
        '
        'GridCell35
        '
        Me.GridCell35.Value = "00:00"
        '
        'GridCell36
        '
        Me.GridCell36.Value = "00:00"
        '
        'Split_EditOrder
        '
        Me.Split_EditOrder.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Split_EditOrder.Location = New System.Drawing.Point(6, 296)
        Me.Split_EditOrder.Name = "Split_EditOrder"
        Me.Split_EditOrder.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'Split_EditOrder.Panel1
        '
        Me.Split_EditOrder.Panel1.Controls.Add(Me.Btn_OrderAddWorkingHours)
        Me.Split_EditOrder.Panel1.Controls.Add(Me.SGC_WorkingHours)
        '
        'Split_EditOrder.Panel2
        '
        Me.Split_EditOrder.Panel2.Controls.Add(Me.Btn_OrderAddMaterial)
        Me.Split_EditOrder.Panel2.Controls.Add(Me.SGC_Material)
        Me.Split_EditOrder.Size = New System.Drawing.Size(1149, 301)
        Me.Split_EditOrder.SplitterDistance = 140
        Me.Split_EditOrder.SplitterWidth = 8
        Me.Split_EditOrder.TabIndex = 4
        '
        'Btn_OrderAddWorkingHours
        '
        Me.Btn_OrderAddWorkingHours.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_OrderAddWorkingHours.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_OrderAddWorkingHours.Image = Global.ProStruktura.My.Resources.Resources.plus_16
        Me.Btn_OrderAddWorkingHours.Location = New System.Drawing.Point(4, 3)
        Me.Btn_OrderAddWorkingHours.Name = "Btn_OrderAddWorkingHours"
        Me.Btn_OrderAddWorkingHours.Size = New System.Drawing.Size(34, 23)
        Me.Btn_OrderAddWorkingHours.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_OrderAddWorkingHours.TabIndex = 1
        Me.Btn_OrderAddWorkingHours.Tooltip = "Regiestunden: neuen Datensatz anlegen."
        '
        'Btn_OrderAddMaterial
        '
        Me.Btn_OrderAddMaterial.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_OrderAddMaterial.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_OrderAddMaterial.Image = Global.ProStruktura.My.Resources.Resources.plus_16
        Me.Btn_OrderAddMaterial.Location = New System.Drawing.Point(4, 3)
        Me.Btn_OrderAddMaterial.Name = "Btn_OrderAddMaterial"
        Me.Btn_OrderAddMaterial.Size = New System.Drawing.Size(34, 23)
        Me.Btn_OrderAddMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_OrderAddMaterial.TabIndex = 1
        Me.Btn_OrderAddMaterial.Tooltip = "Material: neuen Datensatz anlegen."
        '
        'SGC_Material
        '
        Me.SGC_Material.DefaultVisualStyles.TitleStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.SGC_Material.DefaultVisualStyles.TitleStyles.Default.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.SGC_Material.DefaultVisualStyles.TitleStyles.Default.TextColor = System.Drawing.Color.Blue
        Me.SGC_Material.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SGC_Material.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed
        Me.SGC_Material.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.SGC_Material.Location = New System.Drawing.Point(0, 0)
        Me.SGC_Material.Name = "SGC_Material"
        '
        '
        '
        Me.SGC_Material.PrimaryGrid.AutoExpandSetGroup = true
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn66)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn20)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn7)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn23)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn25)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn26)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn27)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GCol_KW)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn24)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn28)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn29)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn30)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn31)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn32)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn33)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn38)
        Me.SGC_Material.PrimaryGrid.Columns.Add(Me.GridColumn63)
        '
        '
        '
        Me.SGC_Material.PrimaryGrid.GroupByRow.RowHeaderVisibility = DevComponents.DotNetBar.SuperGrid.RowHeaderVisibility.Never
        Me.SGC_Material.PrimaryGrid.GroupHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.GroupHeaderClickBehavior.ExpandCollapse
        Me.SGC_Material.PrimaryGrid.GroupHeaderHeight = 20
        Me.SGC_Material.PrimaryGrid.GroupSortElement = DevComponents.DotNetBar.SuperGrid.GroupSortElement.GroupText
        '
        '
        '
        Me.SGC_Material.PrimaryGrid.Header.Text = ""
        Me.SGC_Material.PrimaryGrid.MultiSelect = false
        Me.SGC_Material.PrimaryGrid.SelectionGranularity = DevComponents.DotNetBar.SuperGrid.SelectionGranularity.Row
        Me.SGC_Material.PrimaryGrid.ShowGroupUnderline = false
        Me.SGC_Material.PrimaryGrid.ShowRowHeaders = false
        Me.SGC_Material.PrimaryGrid.SortCycle = DevComponents.DotNetBar.SuperGrid.SortCycle.AscDescNone
        '
        '
        '
        Me.SGC_Material.PrimaryGrid.Title.RowHeaderVisibility = DevComponents.DotNetBar.SuperGrid.RowHeaderVisibility.PanelControlled
        Me.SGC_Material.PrimaryGrid.Title.Text = "Material"
        Me.SGC_Material.PrimaryGrid.UseAlternateRowStyle = true
        Me.SGC_Material.Size = New System.Drawing.Size(1149, 153)
        Me.SGC_Material.TabIndex = 0
        '
        'GridColumn66
        '
        Me.GridColumn66.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCellsExceptHeader
        Me.GridColumn66.HeaderText = " "
        Me.GridColumn66.MinimumWidth = 10
        Me.GridColumn66.Name = "GCol_Symbol"
        Me.GridColumn66.Width = 10
        '
        'GridColumn20
        '
        Me.GridColumn20.AllowEdit = false
        Me.GridColumn20.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn20.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn20.DefaultNewRowCellValue = ""
        Me.GridColumn20.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GridColumn20.HeaderText = " "
        Me.GridColumn20.MinimumWidth = 30
        Me.GridColumn20.Name = "GCol_Edit"
        Me.GridColumn20.ReadOnly = true
        Me.GridColumn20.Width = 30
        '
        'GridColumn7
        '
        Me.GridColumn7.HeaderText = " "
        Me.GridColumn7.MinimumWidth = 30
        Me.GridColumn7.Name = "GCol_Copy"
        Me.GridColumn7.ResizeMode = DevComponents.DotNetBar.SuperGrid.ColumnResizeMode.MaintainTotalWidth
        Me.GridColumn7.Width = 30
        '
        'GridColumn23
        '
        Me.GridColumn23.AllowEdit = false
        Me.GridColumn23.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn23.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn23.HeaderText = " "
        Me.GridColumn23.MinimumWidth = 30
        Me.GridColumn23.Name = "GCol_Delete"
        Me.GridColumn23.ReadOnly = true
        Me.GridColumn23.Width = 30
        '
        'GridColumn25
        '
        Me.GridColumn25.AllowEdit = false
        Me.GridColumn25.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn25.HeaderText = "Position"
        Me.GridColumn25.Name = "GCol_Position"
        Me.GridColumn25.ReadOnly = true
        '
        'GridColumn26
        '
        Me.GridColumn26.AllowEdit = false
        Me.GridColumn26.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn26.HeaderText = "Datum von"
        Me.GridColumn26.Name = "GCol_DateFrom"
        Me.GridColumn26.ReadOnly = true
        '
        'GridColumn27
        '
        Me.GridColumn27.AllowEdit = false
        Me.GridColumn27.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn27.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn27.HeaderText = "Datum bis"
        Me.GridColumn27.Name = "GCol_DateTo"
        Me.GridColumn27.ReadOnly = true
        '
        'GCol_KW
        '
        Me.GCol_KW.AllowEdit = false
        Me.GCol_KW.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GCol_KW.HeaderText = "Kalenderwoche"
        Me.GCol_KW.Name = "GCol_KW"
        Me.GCol_KW.ReadOnly = true
        '
        'GridColumn24
        '
        Me.GridColumn24.AllowEdit = false
        Me.GridColumn24.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn24.HeaderText = "Mitarbeiter Name"
        Me.GridColumn24.Name = "GCol_Name"
        Me.GridColumn24.ReadOnly = true
        '
        'GridColumn28
        '
        Me.GridColumn28.AllowEdit = false
        Me.GridColumn28.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn28.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn28.HeaderText = "Faktor"
        Me.GridColumn28.Name = "GCol_Faktor"
        Me.GridColumn28.ReadOnly = true
        '
        'GridColumn29
        '
        Me.GridColumn29.AllowEdit = false
        Me.GridColumn29.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn29.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn29.HeaderText = "Bezeichnung"
        Me.GridColumn29.MinimumWidth = 50
        Me.GridColumn29.Name = "GCol_Bezeichnung"
        Me.GridColumn29.ReadOnly = true
        '
        'GridColumn30
        '
        Me.GridColumn30.AllowEdit = false
        Me.GridColumn30.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn30.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn30.HeaderText = "Beschreibung"
        Me.GridColumn30.Name = "GCol_Comment"
        Me.GridColumn30.ReadOnly = true
        '
        'GridColumn31
        '
        Me.GridColumn31.AllowEdit = false
        Me.GridColumn31.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn31.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn31.HeaderText = "Preis"
        Me.GridColumn31.Name = "GCol_Price"
        Me.GridColumn31.ReadOnly = true
        '
        'GridColumn32
        '
        Me.GridColumn32.AllowEdit = false
        Me.GridColumn32.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn32.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn32.HeaderText = "Einheit"
        Me.GridColumn32.Name = "GCol_Einheit"
        Me.GridColumn32.ReadOnly = true
        '
        'GridColumn33
        '
        Me.GridColumn33.AllowEdit = false
        Me.GridColumn33.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn33.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridColumn33.HeaderText = "Menge"
        Me.GridColumn33.Name = "GCol_Menge"
        Me.GridColumn33.ReadOnly = true
        '
        'GridColumn38
        '
        Me.GridColumn38.AutoSizeMode = DevComponents.DotNetBar.SuperGrid.ColumnAutoSizeMode.AllCells
        Me.GridColumn38.HeaderText = "Group"
        Me.GridColumn38.Name = "GCol_Group"
        Me.GridColumn38.Visible = false
        '
        'GridColumn63
        '
        Me.GridColumn63.HeaderText = "MaterialGroup"
        Me.GridColumn63.Name = "GCol_MaterialGroup"
        Me.GridColumn63.Visible = false
        '
        'GridRow3
        '
        Me.GridRow3.Cells.Add(Me.GridCell40)
        Me.GridRow3.Cells.Add(Me.GridCell42)
        Me.GridRow3.Cells.Add(Me.GridCell48)
        Me.GridRow3.Cells.Add(Me.GridCell43)
        Me.GridRow3.Cells.Add(Me.GridCell44)
        Me.GridRow3.InfoText = "Exported!"
        '
        'GridCell40
        '
        Me.GridCell40.CellStyles.Default.SymbolDef.Symbol = ""
        Me.GridCell40.CellStyles.Default.SymbolDef.SymbolColor = System.Drawing.Color.Red
        Me.GridCell40.Value = ""
        '
        'GridCell42
        '
        Me.GridCell42.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.edit_16
        '
        'GridCell48
        '
        Me.GridCell48.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        '
        'GridCell43
        '
        Me.GridCell43.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        '
        'GridRow2
        '
        Me.GridRow2.Cells.Add(Me.GridCell18)
        Me.GridRow2.Cells.Add(Me.GridCell19)
        Me.GridRow2.Cells.Add(Me.GridCell20)
        Me.GridRow2.Cells.Add(Me.GridCell21)
        Me.GridRow2.Cells.Add(Me.GridCell22)
        Me.GridRow2.Cells.Add(Me.GridCell23)
        Me.GridRow2.Cells.Add(Me.GridCell24)
        Me.GridRow2.Cells.Add(Me.GridCell25)
        Me.GridRow2.Cells.Add(Me.GridCell26)
        Me.GridRow2.Cells.Add(Me.GridCell27)
        Me.GridRow2.Cells.Add(Me.GridCell28)
        Me.GridRow2.Cells.Add(Me.GridCell29)
        Me.GridRow2.Cells.Add(Me.GridCell30)
        Me.GridRow2.Expanded = true
        Me.GridRow2.RowHeaderText = "1"
        '
        'GridCell18
        '
        Me.GridCell18.AllowEdit = false
        Me.GridCell18.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.edit_16
        Me.GridCell18.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell18.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GridCell18.RenderType = GetType(DevComponents.DotNetBar.SuperGrid.GridImageEditControl)
        Me.GridCell18.Value = ""
        '
        'GridCell19
        '
        Me.GridCell19.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        Me.GridCell19.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell19.Value = ""
        '
        'GridCell20
        '
        Me.GridCell20.CellStyles.Default.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.GridCell20.CellStyles.Default.ImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter
        Me.GridCell20.Value = ""
        '
        'GridCell21
        '
        Me.GridCell21.Value = "016.0903.01.01"
        '
        'GridCell22
        '
        Me.GridCell22.Value = "2017-08-02 07:00:00"
        '
        'GridCell23
        '
        Me.GridCell23.Value = "2017-08-02 08:00:00"
        '
        'GridCell24
        '
        Me.GridCell24.Value = "Mitarbeiter Name"
        '
        'GridCell25
        '
        Me.GridCell25.Value = "1"
        '
        'GridCell26
        '
        Me.GridCell26.Value = "Bezeichnung"
        '
        'GridCell27
        '
        Me.GridCell27.Value = "Beschreibung"
        '
        'GridCell28
        '
        Me.GridCell28.Value = "89.90"
        '
        'GridCell29
        '
        Me.GridCell29.Value = "Std."
        '
        'GridCell30
        '
        Me.GridCell30.Value = "2"
        '
        'GridColumn64
        '
        Background2.Color1 = System.Drawing.Color.Red
        Me.GridColumn64.CellStyles.Default.Background = Background2
        Me.GridColumn64.HeaderText = "Test"
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel3.ColumnCount = 7
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 83!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 99!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 43!))
        Me.TableLayoutPanel3.Controls.Add(Me.Lbl_Headline, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX13, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX1, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Lbl_OrderId, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Dti_OrderDate, 4, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX4, 1, 4)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX11, 3, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.Tb_ExternalOrderId, 4, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX14, 5, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.Tb_ExternalOrderIdNumber, 6, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.LabelX3, 1, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.Lbl_OfficeID, 2, 2)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(123, 34)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 6
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(1032, 60)
        Me.TableLayoutPanel3.TabIndex = 0
        '
        'Lbl_OfficeID
        '
        Me.Lbl_OfficeID.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_OfficeID.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_OfficeID.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HelpProvider1.SetHelpKeyword(Me.Lbl_OfficeID, "Niederlassung")
        Me.Lbl_OfficeID.Location = New System.Drawing.Point(630, 23)
        Me.Lbl_OfficeID.Name = "Lbl_OfficeID"
        Me.TableLayoutPanel3.SetRowSpan(Me.Lbl_OfficeID, 2)
        Me.HelpProvider1.SetShowHelp(Me.Lbl_OfficeID, true)
        Me.Lbl_OfficeID.Size = New System.Drawing.Size(93, 14)
        Me.Lbl_OfficeID.TabIndex = 11
        '
        'SuperValidator1
        '
        Me.SuperValidator1.ContainerControl = Me
        Me.SuperValidator1.ErrorProvider = Me.ErrorProvider1
        Me.SuperValidator1.Highlighter = Me.Highlighter1
        Me.SuperValidator1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'RequiredFieldValidator5
        '
        Me.RequiredFieldValidator5.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator5.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator6
        '
        Me.RequiredFieldValidator6.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator6.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator7
        '
        Me.RequiredFieldValidator7.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator7.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator3
        '
        Me.RequiredFieldValidator3.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator3.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator4
        '
        Me.RequiredFieldValidator4.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator4.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator2
        '
        Me.RequiredFieldValidator2.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator2.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator1
        '
        Me.RequiredFieldValidator1.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator1.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'RequiredFieldValidator8
        '
        Me.RequiredFieldValidator8.ErrorMessage = "Your error message here."
        Me.RequiredFieldValidator8.HighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Red
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        Me.ErrorProvider1.Icon = CType(resources.GetObject("ErrorProvider1.Icon"),System.Drawing.Icon)
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'StyleManager1
        '
        Me.StyleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2007VistaGlass
        Me.StyleManager1.MetroColorParameters = New DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer)), System.Drawing.Color.FromArgb(CType(CType(1,Byte),Integer), CType(CType(115,Byte),Integer), CType(CType(199,Byte),Integer)))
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
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.BtnI_Cancel, Me.BtnI_Save, Me.BtnI_SaveGoOn, Me.SwBtn_LeaveOrderOpen, Me.Auftragsstatus})
        Me.Bar1.Location = New System.Drawing.Point(0, 0)
        Me.Bar1.MenuBar = true
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(1164, 24)
        Me.Bar1.Stretch = true
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 11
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
        'BtnI_Save
        '
        Me.BtnI_Save.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_Save.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.BtnI_Save.Name = "BtnI_Save"
        Me.BtnI_Save.Text = "Speichern"
        '
        'BtnI_SaveGoOn
        '
        Me.BtnI_SaveGoOn.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_SaveGoOn.Image = Global.ProStruktura.My.Resources.Resources.go_forward_16
        Me.BtnI_SaveGoOn.Name = "BtnI_SaveGoOn"
        Me.BtnI_SaveGoOn.Text = "Weiter zur Auftragsbestätigung"
        '
        'SwBtn_LeaveOrderOpen
        '
        Me.SwBtn_LeaveOrderOpen.BeginGroup = true
        Me.SwBtn_LeaveOrderOpen.ButtonWidth = 125
        Me.SwBtn_LeaveOrderOpen.Name = "SwBtn_LeaveOrderOpen"
        Me.SwBtn_LeaveOrderOpen.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.SwBtn_LeaveOrderOpen.OffText = "schliessen"
        Me.SwBtn_LeaveOrderOpen.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(128,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.SwBtn_LeaveOrderOpen.OnText = "geöffnet lassen"
        Me.SwBtn_LeaveOrderOpen.SwitchClickTogglesValue = true
        Me.SwBtn_LeaveOrderOpen.Text = "Auftrag"
        Me.SwBtn_LeaveOrderOpen.Value = true
        '
        'Auftragsstatus
        '
        Me.Auftragsstatus.ItemAlignment = DevComponents.DotNetBar.eItemAlignment.Far
        Me.Auftragsstatus.Name = "Auftragsstatus"
        Me.Auftragsstatus.Text = "LabelItem1"
        '
        'Tlp_OrderAttachement
        '
        Me.Tlp_OrderAttachement.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Tlp_OrderAttachement.ColumnCount = 5
        Me.Tlp_OrderAttachement.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.Tlp_OrderAttachement.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36!))
        Me.Tlp_OrderAttachement.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36!))
        Me.Tlp_OrderAttachement.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36!))
        Me.Tlp_OrderAttachement.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36!))
        Me.Tlp_OrderAttachement.Controls.Add(Me.Btn_DeleteAttachment, 4, 0)
        Me.Tlp_OrderAttachement.Controls.Add(Me.ListBoxAdv1, 0, 0)
        Me.Tlp_OrderAttachement.Controls.Add(Me.Btn_ShowAttachment, 1, 0)
        Me.Tlp_OrderAttachement.Controls.Add(Me.Btn_SaveAttachment, 3, 0)
        Me.Tlp_OrderAttachement.Controls.Add(Me.Btn_AddAttachment, 2, 0)
        Me.Tlp_OrderAttachement.Location = New System.Drawing.Point(16, 603)
        Me.Tlp_OrderAttachement.Name = "Tlp_OrderAttachement"
        Me.Tlp_OrderAttachement.RowCount = 1
        Me.Tlp_OrderAttachement.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.Tlp_OrderAttachement.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28!))
        Me.Tlp_OrderAttachement.Size = New System.Drawing.Size(311, 28)
        Me.Tlp_OrderAttachement.TabIndex = 13
        Me.Tlp_OrderAttachement.Visible = false
        '
        'Btn_DeleteAttachment
        '
        Me.Btn_DeleteAttachment.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DeleteAttachment.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DeleteAttachment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_DeleteAttachment.Image = Global.ProStruktura.My.Resources.Resources.trash_full_16
        Me.Btn_DeleteAttachment.Location = New System.Drawing.Point(278, 3)
        Me.Btn_DeleteAttachment.Name = "Btn_DeleteAttachment"
        Me.Btn_DeleteAttachment.Size = New System.Drawing.Size(30, 22)
        Me.Btn_DeleteAttachment.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DeleteAttachment.TabIndex = 4
        Me.Btn_DeleteAttachment.Tooltip = "Dateianhang löschen"
        '
        'ListBoxAdv1
        '
        Me.ListBoxAdv1.AutoScroll = true
        '
        '
        '
        Me.ListBoxAdv1.BackgroundStyle.Class = "ListBoxAdv"
        Me.ListBoxAdv1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ListBoxAdv1.ContainerControlProcessDialogKey = true
        Me.ListBoxAdv1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ListBoxAdv1.DragDropSupport = true
        Me.ListBoxAdv1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.ListBoxAdv1.Location = New System.Drawing.Point(3, 3)
        Me.ListBoxAdv1.Name = "ListBoxAdv1"
        Me.ListBoxAdv1.Size = New System.Drawing.Size(161, 22)
        Me.ListBoxAdv1.TabIndex = 0
        Me.ListBoxAdv1.Text = "ListBoxAdv1"
        '
        'Btn_ShowAttachment
        '
        Me.Btn_ShowAttachment.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ShowAttachment.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ShowAttachment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_ShowAttachment.Image = Global.ProStruktura.My.Resources.Resources.eyes
        Me.Btn_ShowAttachment.Location = New System.Drawing.Point(170, 3)
        Me.Btn_ShowAttachment.Name = "Btn_ShowAttachment"
        Me.Btn_ShowAttachment.Size = New System.Drawing.Size(30, 22)
        Me.Btn_ShowAttachment.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ShowAttachment.TabIndex = 1
        Me.Btn_ShowAttachment.Tooltip = "Dateianhang betrachten"
        '
        'Btn_SaveAttachment
        '
        Me.Btn_SaveAttachment.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveAttachment.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveAttachment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_SaveAttachment.Image = Global.ProStruktura.My.Resources.Resources.save_blue_16
        Me.Btn_SaveAttachment.Location = New System.Drawing.Point(242, 3)
        Me.Btn_SaveAttachment.Name = "Btn_SaveAttachment"
        Me.Btn_SaveAttachment.Size = New System.Drawing.Size(30, 22)
        Me.Btn_SaveAttachment.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveAttachment.TabIndex = 3
        Me.Btn_SaveAttachment.Tooltip = "Dateianhang speichern"
        '
        'Btn_AddAttachment
        '
        Me.Btn_AddAttachment.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_AddAttachment.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_AddAttachment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_AddAttachment.Image = Global.ProStruktura.My.Resources.Resources.attachment_plus_16
        Me.Btn_AddAttachment.Location = New System.Drawing.Point(206, 3)
        Me.Btn_AddAttachment.Name = "Btn_AddAttachment"
        Me.Btn_AddAttachment.Size = New System.Drawing.Size(30, 22)
        Me.Btn_AddAttachment.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_AddAttachment.TabIndex = 2
        Me.Btn_AddAttachment.Tooltip = "Neuen Dateianhang hinzufügen."
        '
        'HelpProvider1
        '
        Me.HelpProvider1.HelpNamespace = "F:\ProStruktura\Hilfe\ProStruktura.chm"
        '
        'GrpPanel_OrderData
        '
        Me.GrpPanel_OrderData.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GrpPanel_OrderData.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpPanel_OrderData.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.GrpPanel_OrderData.Controls.Add(Me.TableLayoutPanel2)
        Me.GrpPanel_OrderData.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpPanel_OrderData.Location = New System.Drawing.Point(6, 97)
        Me.GrpPanel_OrderData.Name = "GrpPanel_OrderData"
        Me.GrpPanel_OrderData.Padding = New System.Windows.Forms.Padding(0, 3, 0, 0)
        Me.GrpPanel_OrderData.Size = New System.Drawing.Size(1149, 193)
        '
        '
        '
        Me.GrpPanel_OrderData.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpPanel_OrderData.Style.BackColorGradientAngle = 90
        Me.GrpPanel_OrderData.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpPanel_OrderData.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPanel_OrderData.Style.BorderBottomWidth = 1
        Me.GrpPanel_OrderData.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpPanel_OrderData.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPanel_OrderData.Style.BorderLeftWidth = 1
        Me.GrpPanel_OrderData.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPanel_OrderData.Style.BorderRightWidth = 1
        Me.GrpPanel_OrderData.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPanel_OrderData.Style.BorderTopWidth = 1
        Me.GrpPanel_OrderData.Style.CornerDiameter = 4
        Me.GrpPanel_OrderData.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpPanel_OrderData.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpPanel_OrderData.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpPanel_OrderData.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpPanel_OrderData.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpPanel_OrderData.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpPanel_OrderData.TabIndex = 14
        Me.GrpPanel_OrderData.Text = "Auftragsdaten"
        '
        'Btn_OpenHistory
        '
        Me.Btn_OpenHistory.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_OpenHistory.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_OpenHistory.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_OpenHistory.Image = Global.ProStruktura.My.Resources.Resources.history_16
        Me.Btn_OpenHistory.Location = New System.Drawing.Point(753, 606)
        Me.Btn_OpenHistory.Name = "Btn_OpenHistory"
        Me.Btn_OpenHistory.Size = New System.Drawing.Size(125, 23)
        Me.Btn_OpenHistory.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_OpenHistory.TabIndex = 15
        Me.Btn_OpenHistory.Text = "Auftrags-History"
        Me.Btn_OpenHistory.Tooltip = "Auftrag ohne speichern schliessen. Alle Änderungen gehen verloren!"
        '
        'Btn_SaveGoOn
        '
        Me.Btn_SaveGoOn.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SaveGoOn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_SaveGoOn.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SaveGoOn.Image = Global.ProStruktura.My.Resources.Resources.go_forward_16
        Me.Btn_SaveGoOn.Location = New System.Drawing.Point(367, 606)
        Me.Btn_SaveGoOn.Name = "Btn_SaveGoOn"
        Me.Btn_SaveGoOn.Size = New System.Drawing.Size(269, 23)
        Me.Btn_SaveGoOn.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SaveGoOn.TabIndex = 12
        Me.Btn_SaveGoOn.Text = "Weiter zur Auftragsbestätigung"
        '
        'Btn_Cancel
        '
        Me.Btn_Cancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Cancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Cancel.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Cancel.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Cancel.Location = New System.Drawing.Point(884, 606)
        Me.Btn_Cancel.Name = "Btn_Cancel"
        Me.Btn_Cancel.Size = New System.Drawing.Size(265, 23)
        Me.Btn_Cancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Cancel.TabIndex = 7
        Me.Btn_Cancel.Text = "Auftragsfenster schliessen"
        Me.Btn_Cancel.Tooltip = "Auftrag ohne speichern schliessen. Alle Änderungen gehen verloren!"
        '
        'PictureBox_CompanyLogo
        '
        Me.PictureBox_CompanyLogo.Image = Global.ProStruktura.My.Resources.Resources.felbermayr_150
        Me.PictureBox_CompanyLogo.Location = New System.Drawing.Point(6, 34)
        Me.PictureBox_CompanyLogo.Name = "PictureBox_CompanyLogo"
        Me.PictureBox_CompanyLogo.Size = New System.Drawing.Size(114, 60)
        Me.PictureBox_CompanyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox_CompanyLogo.TabIndex = 0
        Me.PictureBox_CompanyLogo.TabStop = false
        '
        'frmEditOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1164, 636)
        Me.Controls.Add(Me.Btn_OpenHistory)
        Me.Controls.Add(Me.GrpPanel_OrderData)
        Me.Controls.Add(Me.Tlp_OrderAttachement)
        Me.Controls.Add(Me.Btn_SaveGoOn)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Controls.Add(Me.Btn_Cancel)
        Me.Controls.Add(Me.Split_EditOrder)
        Me.Controls.Add(Me.PictureBox_CompanyLogo)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = true
        Me.EnableGlass = false
        Me.HelpProvider1.SetHelpKeyword(Me, "Auftragsbearbeitung")
        Me.HelpProvider1.SetHelpNavigator(Me, System.Windows.Forms.HelpNavigator.Topic)
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimumSize = New System.Drawing.Size(1100, 650)
        Me.Name = "frmEditOrder"
        Me.HelpProvider1.SetShowHelp(Me, true)
        Me.Text = "Auftrag bearbeiten"
        CType(Me.Dti_OrderDate,System.ComponentModel.ISupportInitialize).EndInit
        Me.TableLayoutPanel2.ResumeLayout(false)
        CType(Me.Stc_WorkDescription,System.ComponentModel.ISupportInitialize).EndInit
        Me.Stc_WorkDescription.ResumeLayout(false)
        Me.SuperTabControlPanel1.ResumeLayout(false)
        CType(Me.DblInp_Length,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DblInp_Width,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DblInp_Height,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Dti_TimeOfSupply,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DateTimeInput3,System.ComponentModel.ISupportInitialize).EndInit
        Me.Split_EditOrder.Panel1.ResumeLayout(false)
        Me.Split_EditOrder.Panel2.ResumeLayout(false)
        CType(Me.Split_EditOrder,System.ComponentModel.ISupportInitialize).EndInit
        Me.Split_EditOrder.ResumeLayout(false)
        Me.TableLayoutPanel3.ResumeLayout(false)
        CType(Me.ErrorProvider1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).EndInit
        Me.Tlp_OrderAttachement.ResumeLayout(false)
        Me.GrpPanel_OrderData.ResumeLayout(false)
        CType(Me.PictureBox_CompanyLogo,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents PictureBox_CompanyLogo As PictureBox
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_OrderId As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Customer As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_ConstructionSite As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_LpNumber As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_ContractNumber As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_JobNumber As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_ExternalOrderId As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Tb_ExternalOrderIdNumber As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Dti_OrderDate As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX14 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_Purchaser As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX15 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX22 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX21 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX16 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX20 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX17 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX19 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX18 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX23 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ComboBoxEx1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents TextBoxX1 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX26 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX25 As DevComponents.DotNetBar.LabelX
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
    Friend WithEvents LabelX27 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Dti_TimeOfSupply As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents DateTimeInput3 As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents Lbl_Headline As DevComponents.DotNetBar.LabelX
    Friend WithEvents SGC_WorkingHours As DevComponents.DotNetBar.SuperGrid.SuperGridControl
    Friend WithEvents GridColumn1 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn2 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn3 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn4 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn5 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn6 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Delete As DevComponents.DotNetBar.SuperGrid.GridColumn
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
    Friend WithEvents GridCell17 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridColumn9 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn10 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn11 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn12 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn13 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn14 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn15 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GCol_Edit As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn17 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn18 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn19 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn21 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents Split_EditOrder As SplitContainer
    Friend WithEvents SGC_Material As DevComponents.DotNetBar.SuperGrid.SuperGridControl
    Friend WithEvents GridColumn20 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn23 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn24 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn25 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn26 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn27 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn28 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn29 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn30 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn31 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn32 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn33 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn38 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridRow2 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell18 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell19 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell20 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell21 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell22 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell23 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell24 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell25 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell26 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell27 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell28 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell29 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell30 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell31 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell32 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell33 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell34 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell35 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell36 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell37 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell38 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell39 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridColumn34 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn35 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn36 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn37 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn39 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn40 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn41 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn42 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn43 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn44 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn45 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn46 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn47 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn48 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn49 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn50 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn51 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn52 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn53 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn54 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn55 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn56 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn57 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn58 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn59 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn60 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn61 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn62 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents Btn_OrderAddWorkingHours As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_OrderAddMaterial As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GridColumn63 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn64 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridColumn65 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents TextBoxX20 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX29 As DevComponents.DotNetBar.LabelX
    Friend WithEvents GridColumn66 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridRow3 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell40 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GCol_Symbol As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridRow4 As DevComponents.DotNetBar.SuperGrid.GridRow
    Friend WithEvents GridCell41 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell42 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents Btn_Cancel As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Save As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents GridCell45 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell46 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell47 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell43 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridCell44 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents SuperValidator1 As DevComponents.DotNetBar.Validator.SuperValidator
    Friend WithEvents RequiredFieldValidator1 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents RequiredFieldValidator2 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator3 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator4 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator6 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator7 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents RequiredFieldValidator5 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents StyleManager1 As DevComponents.DotNetBar.StyleManager
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents BtnI_Cancel As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents BtnI_Save As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_SaveGoOn As DevComponents.DotNetBar.ButtonX
    Friend WithEvents BtnI_SaveGoOn As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Stc_WorkDescription As DevComponents.DotNetBar.SuperTabControl
    Friend WithEvents SuperTabControlPanel1 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabItem1 As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Tlp_OrderAttachement As TableLayoutPanel
    Friend WithEvents Btn_AddAttachment As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ListBoxAdv1 As DevComponents.DotNetBar.ListBoxAdv
    Friend WithEvents Btn_ShowAttachment As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_SaveAttachment As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DeleteAttachment As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Auftragsstatus As DevComponents.DotNetBar.LabelItem
    Friend WithEvents SuperTabControlPanel2 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Lbl_OfficeID As DevComponents.DotNetBar.LabelX
    Friend WithEvents RequiredFieldValidator8 As DevComponents.DotNetBar.Validator.RequiredFieldValidator
    Friend WithEvents GCol_Copy As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridCell49 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents GridColumn7 As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents GridCell48 As DevComponents.DotNetBar.SuperGrid.GridCell
    Friend WithEvents HelpProvider1 As HelpProvider
    Friend WithEvents GrpPanel_OrderData As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents SuperTabControlPanel8 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabControlPanel7 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabControlPanel6 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabControlPanel5 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabControlPanel4 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabControlPanel3 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents GCol_KW As DevComponents.DotNetBar.SuperGrid.GridColumn
    Friend WithEvents SwBtn_LeaveOrderOpen As DevComponents.DotNetBar.SwitchButtonItem
    Friend WithEvents Btn_OpenHistory As DevComponents.DotNetBar.ButtonX
End Class
