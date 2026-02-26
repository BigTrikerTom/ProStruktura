<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMDI_Export_DLD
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Export_DLD))
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Tb_DLD_Export = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.GrpPan_DLD = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Copy2Clipboard = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Dld_SendEmail = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Dld_Print = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_DldOpenPath = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.SplitContainer_DldExport = New System.Windows.Forms.SplitContainer()
        Me.GrpPan_DLD.SuspendLayout
        CType(Me.SplitContainer_DldExport,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer_DldExport.Panel2.SuspendLayout
        Me.SplitContainer_DldExport.SuspendLayout
        Me.SuspendLayout
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LabelX6.Location = New System.Drawing.Point(0, 0)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(1029, 30)
        Me.LabelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX6.TabIndex = 4
        Me.LabelX6.Text = "DLD-Export"
        Me.LabelX6.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Tb_DLD_Export
        '
        Me.Tb_DLD_Export.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.Tb_DLD_Export.Border.Class = "TextBoxBorder"
        Me.Tb_DLD_Export.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Tb_DLD_Export.Font = New System.Drawing.Font("Courier New", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Tb_DLD_Export.Location = New System.Drawing.Point(3, 3)
        Me.Tb_DLD_Export.Multiline = true
        Me.Tb_DLD_Export.Name = "Tb_DLD_Export"
        Me.Tb_DLD_Export.PreventEnterBeep = true
        Me.Tb_DLD_Export.ReadOnly = true
        Me.Tb_DLD_Export.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Tb_DLD_Export.Size = New System.Drawing.Size(465, 256)
        Me.Tb_DLD_Export.TabIndex = 6
        Me.Tb_DLD_Export.WordWrap = false
        '
        'GrpPan_DLD
        '
        Me.GrpPan_DLD.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpPan_DLD.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GrpPan_DLD.Controls.Add(Me.Tb_DLD_Export)
        Me.GrpPan_DLD.Controls.Add(Me.Btn_Copy2Clipboard)
        Me.GrpPan_DLD.Controls.Add(Me.Btn_Dld_SendEmail)
        Me.GrpPan_DLD.Controls.Add(Me.Btn_Dld_Print)
        Me.GrpPan_DLD.Controls.Add(Me.Btn_DldOpenPath)
        Me.GrpPan_DLD.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpPan_DLD.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrpPan_DLD.Location = New System.Drawing.Point(0, 0)
        Me.GrpPan_DLD.MinimumSize = New System.Drawing.Size(460, 310)
        Me.GrpPan_DLD.Name = "GrpPan_DLD"
        Me.GrpPan_DLD.Size = New System.Drawing.Size(477, 312)
        '
        '
        '
        Me.GrpPan_DLD.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpPan_DLD.Style.BackColorGradientAngle = 90
        Me.GrpPan_DLD.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpPan_DLD.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_DLD.Style.BorderBottomWidth = 1
        Me.GrpPan_DLD.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpPan_DLD.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_DLD.Style.BorderLeftWidth = 1
        Me.GrpPan_DLD.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_DLD.Style.BorderRightWidth = 1
        Me.GrpPan_DLD.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpPan_DLD.Style.BorderTopWidth = 1
        Me.GrpPan_DLD.Style.CornerDiameter = 4
        Me.GrpPan_DLD.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpPan_DLD.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpPan_DLD.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpPan_DLD.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpPan_DLD.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpPan_DLD.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpPan_DLD.TabIndex = 11
        Me.GrpPan_DLD.Text = "für Auftrag:"
        '
        'Btn_Copy2Clipboard
        '
        Me.Btn_Copy2Clipboard.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Copy2Clipboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Copy2Clipboard.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Copy2Clipboard.Image = Global.ProStruktura.My.Resources.Resources.copy_16
        Me.Btn_Copy2Clipboard.Location = New System.Drawing.Point(292, 265)
        Me.Btn_Copy2Clipboard.Name = "Btn_Copy2Clipboard"
        Me.Btn_Copy2Clipboard.Size = New System.Drawing.Size(176, 23)
        Me.Btn_Copy2Clipboard.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Copy2Clipboard.TabIndex = 10
        Me.Btn_Copy2Clipboard.Text = "in Zwischenablage kopieren"
        '
        'Btn_Dld_SendEmail
        '
        Me.Btn_Dld_SendEmail.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Dld_SendEmail.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_Dld_SendEmail.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Dld_SendEmail.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_Dld_SendEmail.Location = New System.Drawing.Point(93, 265)
        Me.Btn_Dld_SendEmail.Name = "Btn_Dld_SendEmail"
        Me.Btn_Dld_SendEmail.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Dld_SendEmail.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Dld_SendEmail.TabIndex = 8
        Me.Btn_Dld_SendEmail.Text = "Email"
        '
        'Btn_Dld_Print
        '
        Me.Btn_Dld_Print.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Dld_Print.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_Dld_Print.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Dld_Print.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_Dld_Print.Location = New System.Drawing.Point(3, 265)
        Me.Btn_Dld_Print.Name = "Btn_Dld_Print"
        Me.Btn_Dld_Print.Size = New System.Drawing.Size(84, 23)
        Me.Btn_Dld_Print.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Dld_Print.TabIndex = 7
        Me.Btn_Dld_Print.Text = "Drucken"
        '
        'Btn_DldOpenPath
        '
        Me.Btn_DldOpenPath.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DldOpenPath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_DldOpenPath.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DldOpenPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_DldOpenPath.Location = New System.Drawing.Point(183, 265)
        Me.Btn_DldOpenPath.Name = "Btn_DldOpenPath"
        Me.Btn_DldOpenPath.Size = New System.Drawing.Size(84, 23)
        Me.Btn_DldOpenPath.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DldOpenPath.TabIndex = 9
        Me.Btn_DldOpenPath.Text = "Pfad öffnen"
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(934, 3)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 15
        Me.Btn_Close.Text = "schliessen"
        '
        'SplitContainer_DldExport
        '
        Me.SplitContainer_DldExport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer_DldExport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_DldExport.Location = New System.Drawing.Point(0, 30)
        Me.SplitContainer_DldExport.Name = "SplitContainer_DldExport"
        Me.SplitContainer_DldExport.Panel1MinSize = 350
        '
        'SplitContainer_DldExport.Panel2
        '
        Me.SplitContainer_DldExport.Panel2.Controls.Add(Me.GrpPan_DLD)
        Me.SplitContainer_DldExport.Panel2MinSize = 460
        Me.SplitContainer_DldExport.Size = New System.Drawing.Size(1029, 314)
        Me.SplitContainer_DldExport.SplitterDistance = 544
        Me.SplitContainer_DldExport.SplitterWidth = 6
        Me.SplitContainer_DldExport.TabIndex = 16
        '
        'frmMDI_Export_DLD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1029, 344)
        Me.ControlBox = false
        Me.Controls.Add(Me.SplitContainer_DldExport)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.LabelX6)
        Me.DoubleBuffered = true
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmMDI_Export_DLD"
        Me.ShowInTaskbar = false
        Me.Text = "DLD-Export"
        Me.GrpPan_DLD.ResumeLayout(false)
        Me.SplitContainer_DldExport.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer_DldExport,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer_DldExport.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Tb_DLD_Export As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Btn_Copy2Clipboard As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Dld_SendEmail As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_DldOpenPath As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Dld_Print As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GrpPan_DLD As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SplitContainer_DldExport As SplitContainer
End Class
