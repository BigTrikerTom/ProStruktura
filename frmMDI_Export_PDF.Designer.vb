<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMDI_Export_PDF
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Export_PDF))
        Me.PanExportPdfShow = New DevComponents.DotNetBar.PanelEx()
        Me.PdfViewer1 = New PdfiumViewer.PdfViewer()
        Me.Btn_ShowPdfInNewForm = New DevComponents.DotNetBar.ButtonX()
        Me.Lbl_SelectPdf2Show = New DevComponents.DotNetBar.LabelX()
        Me.Btn_OpenPdfExplorerPath = New DevComponents.DotNetBar.ButtonX()
        Me.Cbb_SelectPdf2Show = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Btn_PdfFitWidth = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_SendPdfAsEmail = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PrintPdf = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PdfFitHeight = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PdfFitBest = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX77 = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_isSignature = New DevComponents.DotNetBar.LabelX()
        Me.SwBtn_SplitPdfExport = New DevComponents.DotNetBar.Controls.SwitchButton()
        Me.SplitContainer_PdfExport = New System.Windows.Forms.SplitContainer()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        'Me.SearchOrders1 = New TimeShare_SearchOrders.SearchOrders()
        Me.PanExportPdfShow.SuspendLayout
        CType(Me.SplitContainer_PdfExport,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer_PdfExport.Panel1.SuspendLayout
        Me.SplitContainer_PdfExport.Panel2.SuspendLayout
        Me.SplitContainer_PdfExport.SuspendLayout
        Me.SuspendLayout
        '
        'PanExportPdfShow
        '
        Me.PanExportPdfShow.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanExportPdfShow.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanExportPdfShow.Controls.Add(Me.PdfViewer1)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_ShowPdfInNewForm)
        Me.PanExportPdfShow.Controls.Add(Me.Lbl_SelectPdf2Show)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_OpenPdfExplorerPath)
        Me.PanExportPdfShow.Controls.Add(Me.Cbb_SelectPdf2Show)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_PdfFitWidth)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_SendPdfAsEmail)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_PrintPdf)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_PdfFitHeight)
        Me.PanExportPdfShow.Controls.Add(Me.Btn_PdfFitBest)
        Me.PanExportPdfShow.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanExportPdfShow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanExportPdfShow.Location = New System.Drawing.Point(0, 0)
        Me.PanExportPdfShow.MinimumSize = New System.Drawing.Size(460, 290)
        Me.PanExportPdfShow.Name = "PanExportPdfShow"
        Me.PanExportPdfShow.Size = New System.Drawing.Size(463, 295)
        Me.PanExportPdfShow.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanExportPdfShow.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanExportPdfShow.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.PanExportPdfShow.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanExportPdfShow.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanExportPdfShow.Style.GradientAngle = 90
        Me.PanExportPdfShow.TabIndex = 17
        '
        'PdfViewer1
        '
        Me.PdfViewer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.PdfViewer1.BackColor = System.Drawing.Color.Gainsboro
        Me.PdfViewer1.Location = New System.Drawing.Point(4, 29)
        Me.PdfViewer1.Name = "PdfViewer1"
        Me.PdfViewer1.ShowBookmarks = false
        Me.PdfViewer1.ShowToolbar = false
        Me.PdfViewer1.Size = New System.Drawing.Size(456, 230)
        Me.PdfViewer1.TabIndex = 1
        Me.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        '
        'Btn_ShowPdfInNewForm
        '
        Me.Btn_ShowPdfInNewForm.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ShowPdfInNewForm.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_ShowPdfInNewForm.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ShowPdfInNewForm.Image = Global.ProStruktura.My.Resources.Resources.pdf_16
        Me.Btn_ShowPdfInNewForm.Location = New System.Drawing.Point(4, 265)
        Me.Btn_ShowPdfInNewForm.Name = "Btn_ShowPdfInNewForm"
        Me.Btn_ShowPdfInNewForm.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ShowPdfInNewForm.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ShowPdfInNewForm.TabIndex = 0
        Me.Btn_ShowPdfInNewForm.Text = "Anzeigen"
        '
        'Lbl_SelectPdf2Show
        '
        Me.Lbl_SelectPdf2Show.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_SelectPdf2Show.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_SelectPdf2Show.Location = New System.Drawing.Point(4, 3)
        Me.Lbl_SelectPdf2Show.Name = "Lbl_SelectPdf2Show"
        Me.Lbl_SelectPdf2Show.Size = New System.Drawing.Size(87, 20)
        Me.Lbl_SelectPdf2Show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_SelectPdf2Show.TabIndex = 1
        Me.Lbl_SelectPdf2Show.Text = "PDF auswählen:"
        Me.Lbl_SelectPdf2Show.TextAlignment = System.Drawing.StringAlignment.Far
        '
        'Btn_OpenPdfExplorerPath
        '
        Me.Btn_OpenPdfExplorerPath.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_OpenPdfExplorerPath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_OpenPdfExplorerPath.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_OpenPdfExplorerPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_OpenPdfExplorerPath.Location = New System.Drawing.Point(365, 265)
        Me.Btn_OpenPdfExplorerPath.Name = "Btn_OpenPdfExplorerPath"
        Me.Btn_OpenPdfExplorerPath.Size = New System.Drawing.Size(84, 23)
        Me.Btn_OpenPdfExplorerPath.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_OpenPdfExplorerPath.TabIndex = 6
        Me.Btn_OpenPdfExplorerPath.Text = "Pfad öffnen"
        '
        'Cbb_SelectPdf2Show
        '
        Me.Cbb_SelectPdf2Show.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Cbb_SelectPdf2Show.DisplayMember = "Text"
        Me.Cbb_SelectPdf2Show.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_SelectPdf2Show.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_SelectPdf2Show.FormattingEnabled = true
        Me.Cbb_SelectPdf2Show.ItemHeight = 15
        Me.Cbb_SelectPdf2Show.Location = New System.Drawing.Point(93, 3)
        Me.Cbb_SelectPdf2Show.Name = "Cbb_SelectPdf2Show"
        Me.Cbb_SelectPdf2Show.Size = New System.Drawing.Size(367, 21)
        Me.Cbb_SelectPdf2Show.Sorted = true
        Me.Cbb_SelectPdf2Show.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Cbb_SelectPdf2Show.TabIndex = 0
        '
        'Btn_PdfFitWidth
        '
        Me.Btn_PdfFitWidth.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitWidth.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitWidth.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitWidth.Image = Global.ProStruktura.My.Resources.Resources.FitWidth_16
        Me.Btn_PdfFitWidth.Location = New System.Drawing.Point(242, 265)
        Me.Btn_PdfFitWidth.Name = "Btn_PdfFitWidth"
        Me.Btn_PdfFitWidth.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitWidth.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitWidth.TabIndex = 4
        '
        'Btn_SendPdfAsEmail
        '
        Me.Btn_SendPdfAsEmail.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_SendPdfAsEmail.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_SendPdfAsEmail.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_SendPdfAsEmail.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_SendPdfAsEmail.Location = New System.Drawing.Point(275, 265)
        Me.Btn_SendPdfAsEmail.Name = "Btn_SendPdfAsEmail"
        Me.Btn_SendPdfAsEmail.Size = New System.Drawing.Size(84, 23)
        Me.Btn_SendPdfAsEmail.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_SendPdfAsEmail.TabIndex = 5
        Me.Btn_SendPdfAsEmail.Text = "Email"
        '
        'Btn_PrintPdf
        '
        Me.Btn_PrintPdf.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PrintPdf.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_PrintPdf.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PrintPdf.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_PrintPdf.Location = New System.Drawing.Point(94, 265)
        Me.Btn_PrintPdf.Name = "Btn_PrintPdf"
        Me.Btn_PrintPdf.Size = New System.Drawing.Size(84, 23)
        Me.Btn_PrintPdf.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PrintPdf.TabIndex = 1
        Me.Btn_PrintPdf.Text = "Drucken"
        '
        'Btn_PdfFitHeight
        '
        Me.Btn_PdfFitHeight.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitHeight.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitHeight.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitHeight.Image = Global.ProStruktura.My.Resources.Resources.FitHeight_16
        Me.Btn_PdfFitHeight.Location = New System.Drawing.Point(213, 265)
        Me.Btn_PdfFitHeight.Name = "Btn_PdfFitHeight"
        Me.Btn_PdfFitHeight.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitHeight.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitHeight.TabIndex = 3
        '
        'Btn_PdfFitBest
        '
        Me.Btn_PdfFitBest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitBest.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitBest.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitBest.Image = Global.ProStruktura.My.Resources.Resources.FitBest_16
        Me.Btn_PdfFitBest.Location = New System.Drawing.Point(184, 265)
        Me.Btn_PdfFitBest.Name = "Btn_PdfFitBest"
        Me.Btn_PdfFitBest.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitBest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitBest.TabIndex = 2
        '
        'LabelX77
        '
        Me.LabelX77.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX77.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX77.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX77.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LabelX77.Location = New System.Drawing.Point(0, 0)
        Me.LabelX77.Name = "LabelX77"
        Me.LabelX77.Size = New System.Drawing.Size(1078, 30)
        Me.LabelX77.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX77.TabIndex = 16
        Me.LabelX77.Text = "PDF-Export"
        Me.LabelX77.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Lbl_isSignature
        '
        Me.Lbl_isSignature.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_isSignature.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_isSignature.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Lbl_isSignature.Location = New System.Drawing.Point(0, 265)
        Me.Lbl_isSignature.Name = "Lbl_isSignature"
        Me.Lbl_isSignature.Size = New System.Drawing.Size(605, 30)
        Me.Lbl_isSignature.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_isSignature.Symbol = ""
        Me.Lbl_isSignature.SymbolColor = System.Drawing.Color.Red
        Me.Lbl_isSignature.SymbolSize = 16!
        Me.Lbl_isSignature.TabIndex = 18
        Me.Lbl_isSignature.Text = "Das PDF wird bei der Erstellung nicht signiert."
        Me.Lbl_isSignature.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_isSignature.WordWrap = true
        '
        'SwBtn_SplitPdfExport
        '
        '
        '
        '
        Me.SwBtn_SplitPdfExport.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.SwBtn_SplitPdfExport.Location = New System.Drawing.Point(5, 3)
        Me.SwBtn_SplitPdfExport.Name = "SwBtn_SplitPdfExport"
        Me.SwBtn_SplitPdfExport.OffBackColor = System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.SwBtn_SplitPdfExport.OffText = "PDF nicht splitten"
        Me.SwBtn_SplitPdfExport.OnBackColor = System.Drawing.Color.FromArgb(CType(CType(128,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(128,Byte),Integer))
        Me.SwBtn_SplitPdfExport.OnText = "PDF splitten"
        Me.SwBtn_SplitPdfExport.Size = New System.Drawing.Size(131, 24)
        Me.SwBtn_SplitPdfExport.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.SwBtn_SplitPdfExport.TabIndex = 22
        Me.SwBtn_SplitPdfExport.Value = true
        Me.SwBtn_SplitPdfExport.ValueObject = "Y"
        '
        'SplitContainer_PdfExport
        '
        Me.SplitContainer_PdfExport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer_PdfExport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_PdfExport.Location = New System.Drawing.Point(0, 30)
        Me.SplitContainer_PdfExport.Name = "SplitContainer_PdfExport"
        '
        'SplitContainer_PdfExport.Panel1
        '
        'Me.SplitContainer_PdfExport.Panel1.Controls.Add(Me.SearchOrders1)
        Me.SplitContainer_PdfExport.Panel1.Controls.Add(Me.Lbl_isSignature)
        Me.SplitContainer_PdfExport.Panel1MinSize = 350
        '
        'SplitContainer_PdfExport.Panel2
        '
        Me.SplitContainer_PdfExport.Panel2.Controls.Add(Me.PanExportPdfShow)
        Me.SplitContainer_PdfExport.Panel2MinSize = 460
        Me.SplitContainer_PdfExport.Size = New System.Drawing.Size(1078, 297)
        Me.SplitContainer_PdfExport.SplitterDistance = 607
        Me.SplitContainer_PdfExport.SplitterWidth = 6
        Me.SplitContainer_PdfExport.TabIndex = 26
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(982, 3)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 25
        Me.Btn_Close.Text = "schliessen"
        ''
        ''SearchOrders1
        ''
        'Me.SearchOrders1.Dock = System.Windows.Forms.DockStyle.Fill
        'Me.SearchOrders1.Location = New System.Drawing.Point(0, 0)
        'Me.SearchOrders1.Name = "SearchOrders1"
        'Me.SearchOrders1.Size = New System.Drawing.Size(605, 265)
        'Me.SearchOrders1.TabIndex = 19
        '
        'frmMDI_Export_PDF
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1078, 327)
        Me.ControlBox = false
        Me.Controls.Add(Me.SplitContainer_PdfExport)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.SwBtn_SplitPdfExport)
        Me.Controls.Add(Me.LabelX77)
        Me.DoubleBuffered = true
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmMDI_Export_PDF"
        Me.ShowInTaskbar = false
        Me.Text = "PDF-Export"
        Me.PanExportPdfShow.ResumeLayout(false)
        Me.SplitContainer_PdfExport.Panel1.ResumeLayout(false)
        Me.SplitContainer_PdfExport.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer_PdfExport,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer_PdfExport.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents PanExportPdfShow As DevComponents.DotNetBar.PanelEx
    Friend WithEvents PdfViewer1 As PdfiumViewer.PdfViewer
    Friend WithEvents Btn_ShowPdfInNewForm As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_SelectPdf2Show As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_OpenPdfExplorerPath As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Cbb_SelectPdf2Show As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Btn_PdfFitWidth As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_SendPdfAsEmail As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PrintPdf As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PdfFitHeight As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PdfFitBest As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX77 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_isSignature As DevComponents.DotNetBar.LabelX
    Friend WithEvents SwBtn_SplitPdfExport As DevComponents.DotNetBar.Controls.SwitchButton
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SplitContainer_PdfExport As SplitContainer
    'Friend WithEvents SearchOrders1 As TimeShare_SearchOrders.SearchOrders
End Class
