<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_Licensing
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Licensing))
        Me.Btn_InsertLicenseKey = New DevComponents.DotNetBar.ButtonX()
        Me.TextBoxX6 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.TextBoxX3 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX121 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX120 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_RefreshLicenseList = New DevComponents.DotNetBar.ButtonX()
        Me.Lvw_ListModuleLicense = New DevComponents.DotNetBar.Controls.ListViewEx()
        Me.Col_Component = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_LicenseKey = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_Quantity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_ValidTo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.SuspendLayout()
        '
        'Btn_InsertLicenseKey
        '
        Me.Btn_InsertLicenseKey.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_InsertLicenseKey.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_InsertLicenseKey.Image = Global.ProStruktura.My.Resources.Resources.key_enter_16
        Me.Btn_InsertLicenseKey.Location = New System.Drawing.Point(636, 87)
        Me.Btn_InsertLicenseKey.Name = "Btn_InsertLicenseKey"
        Me.Btn_InsertLicenseKey.Size = New System.Drawing.Size(147, 23)
        Me.Btn_InsertLicenseKey.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_InsertLicenseKey.TabIndex = 13
        Me.Btn_InsertLicenseKey.Text = "Lizenz-Key eintragen!"
        '
        'TextBoxX6
        '
        '
        '
        '
        Me.TextBoxX6.Border.Class = "TextBoxBorder"
        Me.TextBoxX6.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX6.Location = New System.Drawing.Point(636, 61)
        Me.TextBoxX6.Name = "TextBoxX6"
        Me.TextBoxX6.PreventEnterBeep = True
        Me.TextBoxX6.Size = New System.Drawing.Size(241, 20)
        Me.TextBoxX6.TabIndex = 11
        '
        'TextBoxX3
        '
        '
        '
        '
        Me.TextBoxX3.Border.Class = "TextBoxBorder"
        Me.TextBoxX3.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX3.Location = New System.Drawing.Point(636, 35)
        Me.TextBoxX3.Name = "TextBoxX3"
        Me.TextBoxX3.PreventEnterBeep = True
        Me.TextBoxX3.ReadOnly = True
        Me.TextBoxX3.Size = New System.Drawing.Size(241, 20)
        Me.TextBoxX3.TabIndex = 12
        '
        'LabelX121
        '
        Me.LabelX121.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX121.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX121.Location = New System.Drawing.Point(564, 61)
        Me.LabelX121.Name = "LabelX121"
        Me.LabelX121.Size = New System.Drawing.Size(70, 20)
        Me.LabelX121.TabIndex = 9
        Me.LabelX121.Text = "Lizenz-Key:"
        Me.LabelX121.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'LabelX120
        '
        Me.LabelX120.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX120.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX120.Location = New System.Drawing.Point(564, 35)
        Me.LabelX120.Name = "LabelX120"
        Me.LabelX120.Size = New System.Drawing.Size(70, 20)
        Me.LabelX120.TabIndex = 10
        Me.LabelX120.Text = "Komponente:"
        Me.LabelX120.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Btn_RefreshLicenseList
        '
        Me.Btn_RefreshLicenseList.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_RefreshLicenseList.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_RefreshLicenseList.Image = Global.ProStruktura.My.Resources.Resources.refresh_blue_16
        Me.Btn_RefreshLicenseList.Location = New System.Drawing.Point(528, 30)
        Me.Btn_RefreshLicenseList.Name = "Btn_RefreshLicenseList"
        Me.Btn_RefreshLicenseList.Shape = New DevComponents.DotNetBar.EllipticalShapeDescriptor()
        Me.Btn_RefreshLicenseList.Size = New System.Drawing.Size(25, 25)
        Me.Btn_RefreshLicenseList.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_RefreshLicenseList.TabIndex = 8
        '
        'Lvw_ListModuleLicense
        '
        '
        '
        '
        Me.Lvw_ListModuleLicense.Border.Class = "ListViewBorder"
        Me.Lvw_ListModuleLicense.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lvw_ListModuleLicense.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Col_Component, Me.Col_LicenseKey, Me.Col_Quantity, Me.Col_ValidTo})
        Me.Lvw_ListModuleLicense.DisabledBackColor = System.Drawing.Color.Empty
        Me.Lvw_ListModuleLicense.Dock = System.Windows.Forms.DockStyle.Left
        Me.Lvw_ListModuleLicense.FullRowSelect = True
        Me.Lvw_ListModuleLicense.HideSelection = False
        Me.Lvw_ListModuleLicense.Location = New System.Drawing.Point(5, 30)
        Me.Lvw_ListModuleLicense.MultiSelect = False
        Me.Lvw_ListModuleLicense.Name = "Lvw_ListModuleLicense"
        Me.Lvw_ListModuleLicense.Size = New System.Drawing.Size(522, 259)
        Me.Lvw_ListModuleLicense.TabIndex = 7
        Me.Lvw_ListModuleLicense.UseCompatibleStateImageBehavior = False
        Me.Lvw_ListModuleLicense.View = System.Windows.Forms.View.Details
        '
        'Col_Component
        '
        Me.Col_Component.Text = "Komponente"
        Me.Col_Component.Width = 132
        '
        'Col_LicenseKey
        '
        Me.Col_LicenseKey.Text = "Lizenz-Key"
        Me.Col_LicenseKey.Width = 251
        '
        'Col_Quantity
        '
        Me.Col_Quantity.Text = "Anzahl"
        Me.Col_Quantity.Width = 51
        '
        'Col_ValidTo
        '
        Me.Col_ValidTo.Text = "Ablaufdatum"
        Me.Col_ValidTo.Width = 84
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX12.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX12.Location = New System.Drawing.Point(5, 0)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(874, 30)
        Me.LabelX12.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX12.TabIndex = 6
        Me.LabelX12.Text = "Lizensierung"
        Me.LabelX12.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(785, 3)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 14
        Me.Btn_Close.Text = "schliessen"
        '
        'frmMDI_Licensing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(884, 294)
        Me.ControlBox = False
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.Btn_InsertLicenseKey)
        Me.Controls.Add(Me.TextBoxX6)
        Me.Controls.Add(Me.TextBoxX3)
        Me.Controls.Add(Me.LabelX121)
        Me.Controls.Add(Me.LabelX120)
        Me.Controls.Add(Me.Btn_RefreshLicenseList)
        Me.Controls.Add(Me.Lvw_ListModuleLicense)
        Me.Controls.Add(Me.LabelX12)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMDI_Licensing"
        Me.Padding = New System.Windows.Forms.Padding(5, 0, 5, 5)
        Me.ShowInTaskbar = False
        Me.Text = "Lizensierung"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Btn_InsertLicenseKey As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TextBoxX6 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents TextBoxX3 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX121 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX120 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_RefreshLicenseList As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lvw_ListModuleLicense As DevComponents.DotNetBar.Controls.ListViewEx
    Friend WithEvents Col_Component As ColumnHeader
    Friend WithEvents Col_LicenseKey As ColumnHeader
    Friend WithEvents Col_Quantity As ColumnHeader
    Friend WithEvents Col_ValidTo As ColumnHeader
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
End Class
