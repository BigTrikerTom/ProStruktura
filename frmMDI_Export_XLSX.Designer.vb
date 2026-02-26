Imports TimeShare_SearchOrders

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMDI_Export_XLSX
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Export_XLSX))
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_XLSX_Export = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.GrpPan_XLSX = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Copy2Clipboard = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_XLSX_SendEmail = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_XLSX_Print = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_XLSXOpenPath = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.SplitContainer_XLSXExport = New System.Windows.Forms.SplitContainer()
        Me.SearchOrders1 = New SearchOrders()
        Me.GrpPan_XLSX.SuspendLayout()
        CType(Me.SplitContainer_XLSXExport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer_XLSXExport.Panel1.SuspendLayout()
        Me.SplitContainer_XLSXExport.Panel2.SuspendLayout()
        Me.SplitContainer_XLSXExport.SuspendLayout()
        Me.SuspendLayout()
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX6.Location = New System.Drawing.Point(0, 0)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(1029, 30)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 4
        Me.LabelX6.Text = "XLSX-Export"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Tb_XLSX_Export
        '
        Me.Tb_XLSX_Export.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.Tb_XLSX_Export.Border.Class = "TextBoxBorder"
        Me.Tb_XLSX_Export.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_XLSX_Export.Enabled = False
        Me.Tb_XLSX_Export.Font = New System.Drawing.Font("Franklin Gothic Heavy", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tb_XLSX_Export.ForeColor = System.Drawing.SystemColors.GrayText
        Me.Tb_XLSX_Export.Location = New System.Drawing.Point(3, 3)
        Me.Tb_XLSX_Export.Multiline = True
        Me.Tb_XLSX_Export.Name = "Tb_XLSX_Export"
        Me.Tb_XLSX_Export.PreventEnterBeep = True
        Me.Tb_XLSX_Export.ReadOnly = True
        Me.Tb_XLSX_Export.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Tb_XLSX_Export.Size = New System.Drawing.Size(465, 256)
        Me.Tb_XLSX_Export.TabIndex = 6
        Me.Tb_XLSX_Export.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Es ist keine Exportvorschau möglich!"
        Me.Tb_XLSX_Export.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Tb_XLSX_Export.WordWrap = False
        '
        'GrpPan_XLSX
        '
        Me.GrpPan_XLSX.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpPan_XLSX.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GrpPan_XLSX.Controls.Add(Me.Tb_XLSX_Export)
        Me.GrpPan_XLSX.Controls.Add(Me.Btn_Copy2Clipboard)
        Me.GrpPan_XLSX.Controls.Add(Me.Btn_XLSX_SendEmail)
        Me.GrpPan_XLSX.Controls.Add(Me.Btn_XLSX_Print)
        Me.GrpPan_XLSX.Controls.Add(Me.Btn_XLSXOpenPath)
        Me.GrpPan_XLSX.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpPan_XLSX.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrpPan_XLSX.Location = New System.Drawing.Point(0, 0)
        Me.GrpPan_XLSX.MinimumSize = New System.Drawing.Size(460, 310)
        Me.GrpPan_XLSX.Name = "GrpPan_XLSX"
        Me.GrpPan_XLSX.Size = New System.Drawing.Size(477, 312)
        '
        '
        '
        Me.GrpPan_XLSX.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpPan_XLSX.Style.BackColorGradientAngle = 90
        Me.GrpPan_XLSX.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpPan_XLSX.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_XLSX.Style.BorderBottomWidth = 1
        Me.GrpPan_XLSX.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpPan_XLSX.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_XLSX.Style.BorderLeftWidth = 1
        Me.GrpPan_XLSX.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_XLSX.Style.BorderRightWidth = 1
        Me.GrpPan_XLSX.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_XLSX.Style.BorderTopWidth = 1
        Me.GrpPan_XLSX.Style.CornerDiameter = 4
        Me.GrpPan_XLSX.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpPan_XLSX.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpPan_XLSX.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpPan_XLSX.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpPan_XLSX.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpPan_XLSX.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpPan_XLSX.TabIndex = 11
        Me.GrpPan_XLSX.Text = "für Auftrag:"
        '
        'Btn_Copy2Clipboard
        '
        Me.Btn_Copy2Clipboard.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Copy2Clipboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Copy2Clipboard.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Copy2Clipboard.Enabled = False
        Me.Btn_Copy2Clipboard.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        Me.Btn_Copy2Clipboard.Location = New System.Drawing.Point(292, 265)
        Me.Btn_Copy2Clipboard.Name = "Btn_Copy2Clipboard"
        Me.Btn_Copy2Clipboard.Size = New System.Drawing.Size(176, 23)
        Me.Btn_Copy2Clipboard.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Copy2Clipboard.TabIndex = 10
        Me.Btn_Copy2Clipboard.Text = "in Zwischenablage kopieren"
        Me.Btn_Copy2Clipboard.Visible = False
        '
        'Btn_XLSX_SendEmail
        '
        Me.Btn_XLSX_SendEmail.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_XLSX_SendEmail.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_XLSX_SendEmail.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_XLSX_SendEmail.Enabled = False
        Me.Btn_XLSX_SendEmail.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_XLSX_SendEmail.Location = New System.Drawing.Point(93, 265)
        Me.Btn_XLSX_SendEmail.Name = "Btn_XLSX_SendEmail"
        Me.Btn_XLSX_SendEmail.Size = New System.Drawing.Size(84, 23)
        Me.Btn_XLSX_SendEmail.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_XLSX_SendEmail.TabIndex = 8
        Me.Btn_XLSX_SendEmail.Text = "Email"
        Me.Btn_XLSX_SendEmail.Visible = False
        '
        'Btn_XLSX_Print
        '
        Me.Btn_XLSX_Print.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_XLSX_Print.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_XLSX_Print.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_XLSX_Print.Enabled = False
        Me.Btn_XLSX_Print.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_XLSX_Print.Location = New System.Drawing.Point(3, 265)
        Me.Btn_XLSX_Print.Name = "Btn_XLSX_Print"
        Me.Btn_XLSX_Print.Size = New System.Drawing.Size(84, 23)
        Me.Btn_XLSX_Print.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_XLSX_Print.TabIndex = 7
        Me.Btn_XLSX_Print.Text = "Drucken"
        Me.Btn_XLSX_Print.Visible = False
        '
        'Btn_XLSXOpenPath
        '
        Me.Btn_XLSXOpenPath.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_XLSXOpenPath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Btn_XLSXOpenPath.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_XLSXOpenPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_XLSXOpenPath.Location = New System.Drawing.Point(183, 265)
        Me.Btn_XLSXOpenPath.Name = "Btn_XLSXOpenPath"
        Me.Btn_XLSXOpenPath.Size = New System.Drawing.Size(84, 23)
        Me.Btn_XLSXOpenPath.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_XLSXOpenPath.TabIndex = 9
        Me.Btn_XLSXOpenPath.Text = "Pfad öffnen"
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(934, 3)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 15
        Me.Btn_Close.Text = "schliessen"
        '
        'SplitContainer_XLSXExport
        '
        Me.SplitContainer_XLSXExport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer_XLSXExport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_XLSXExport.Location = New System.Drawing.Point(0, 30)
        Me.SplitContainer_XLSXExport.Name = "SplitContainer_XLSXExport"
        '
        'SplitContainer_XLSXExport.Panel1
        '
        Me.SplitContainer_XLSXExport.Panel1.Controls.Add(Me.SearchOrders1)
        Me.SplitContainer_XLSXExport.Panel1MinSize = 350
        '
        'SplitContainer_XLSXExport.Panel2
        '
        Me.SplitContainer_XLSXExport.Panel2.Controls.Add(Me.GrpPan_XLSX)
        Me.SplitContainer_XLSXExport.Panel2MinSize = 460
        Me.SplitContainer_XLSXExport.Size = New System.Drawing.Size(1029, 314)
        Me.SplitContainer_XLSXExport.SplitterDistance = 544
        Me.SplitContainer_XLSXExport.SplitterWidth = 6
        Me.SplitContainer_XLSXExport.TabIndex = 16
        '
        'SearchOrders1
        '
        Me.SearchOrders1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SearchOrders1.Location = New System.Drawing.Point(0, 0)
        Me.SearchOrders1.Name = "SearchOrders1"
        Me.SearchOrders1.Size = New System.Drawing.Size(542, 312)
        Me.SearchOrders1.TabIndex = 0
        '
        'frmMDI_Export_XLSX
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1029, 344)
        Me.ControlBox = False
        Me.Controls.Add(Me.SplitContainer_XLSXExport)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.LabelX6)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMDI_Export_XLSX"
        Me.ShowInTaskbar = False
        Me.Text = "XLSX-Export"
        Me.GrpPan_XLSX.ResumeLayout(False)
        Me.SplitContainer_XLSXExport.Panel1.ResumeLayout(False)
        Me.SplitContainer_XLSXExport.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer_XLSXExport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer_XLSXExport.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_XLSX_Export As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Btn_Copy2Clipboard As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_XLSX_SendEmail As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_XLSXOpenPath As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_XLSX_Print As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GrpPan_XLSX As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SplitContainer_XLSXExport As SplitContainer
    Friend WithEvents SearchOrders1 As SearchOrders
    'Friend WithEvents SearchOrders11 As TimeShare_SearchOrders.SearchOrders
    'Friend WithEvents Ctl_SearchOrders1 As Ctl_SearchOrders.Ctl_SearchOrders
End Class
