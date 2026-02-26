<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_OrderDocuments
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_OrderDocuments))
        Me.LabelX77 = New DevComponents.DotNetBar.LabelX()
        Me.PanExportPdfShow = New DevComponents.DotNetBar.PanelEx()
        Me.SplitContainer_Preview = New System.Windows.Forms.SplitContainer()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.GrpP_SavedDocumentsDB = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Lview_SavedDocumentsDB = New DevComponents.DotNetBar.Controls.ListViewEx()
        Me.GrpP_SavedDocumentsFiles = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Lview_SavedDocumentsFiles = New DevComponents.DotNetBar.Controls.ListViewEx()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Btn_DbAddNewFile = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_RefreshSavedDocumentsDB = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_ScanDocumentDb = New DevComponents.DotNetBar.ButtonX()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Btn_ScanDocumentFiles = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_FilesAddNewFile = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_RefreshSavedDocumentsFiles = New DevComponents.DotNetBar.ButtonX()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.GrpP_DocumentPreview = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.PdfViewer1 = New PdfiumViewer.PdfViewer()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Btn_Transfer2Db = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_ShowPdfInNewForm = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PdfFitWidth = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PrintPdf = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PdfFitHeight = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_PdfFitBest = New DevComponents.DotNetBar.ButtonX()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Lbl_PdfTitle = New DevComponents.DotNetBar.LabelX()
        Me.SplitContainer_OrderDocuments = New System.Windows.Forms.SplitContainer()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.PanExportPdfShow.SuspendLayout
        CType(Me.SplitContainer_Preview,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer_Preview.Panel1.SuspendLayout
        Me.SplitContainer_Preview.Panel2.SuspendLayout
        Me.SplitContainer_Preview.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.GrpP_SavedDocumentsDB.SuspendLayout
        Me.GrpP_SavedDocumentsFiles.SuspendLayout
        Me.Panel2.SuspendLayout
        Me.Panel3.SuspendLayout
        Me.TableLayoutPanel2.SuspendLayout
        Me.GrpP_DocumentPreview.SuspendLayout
        Me.Panel1.SuspendLayout
        CType(Me.SplitContainer_OrderDocuments,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer_OrderDocuments.Panel1.SuspendLayout
        Me.SplitContainer_OrderDocuments.Panel2.SuspendLayout
        Me.SplitContainer_OrderDocuments.SuspendLayout
        Me.SuspendLayout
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
        Me.LabelX77.Size = New System.Drawing.Size(1064, 30)
        Me.LabelX77.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX77.TabIndex = 27
        Me.LabelX77.Text = "Dokumente"
        Me.LabelX77.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'PanExportPdfShow
        '
        Me.PanExportPdfShow.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanExportPdfShow.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanExportPdfShow.Controls.Add(Me.SplitContainer_Preview)
        Me.PanExportPdfShow.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanExportPdfShow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanExportPdfShow.Location = New System.Drawing.Point(0, 0)
        Me.PanExportPdfShow.MinimumSize = New System.Drawing.Size(460, 290)
        Me.PanExportPdfShow.Name = "PanExportPdfShow"
        Me.PanExportPdfShow.Size = New System.Drawing.Size(706, 485)
        Me.PanExportPdfShow.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanExportPdfShow.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanExportPdfShow.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.PanExportPdfShow.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanExportPdfShow.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanExportPdfShow.Style.GradientAngle = 90
        Me.PanExportPdfShow.TabIndex = 17
        '
        'SplitContainer_Preview
        '
        Me.SplitContainer_Preview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_Preview.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer_Preview.IsSplitterFixed = true
        Me.SplitContainer_Preview.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer_Preview.Name = "SplitContainer_Preview"
        '
        'SplitContainer_Preview.Panel1
        '
        Me.SplitContainer_Preview.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.SplitContainer_Preview.Panel1MinSize = 190
        '
        'SplitContainer_Preview.Panel2
        '
        Me.SplitContainer_Preview.Panel2.Controls.Add(Me.TableLayoutPanel2)
        Me.SplitContainer_Preview.Panel2MinSize = 395
        Me.SplitContainer_Preview.Size = New System.Drawing.Size(706, 485)
        Me.SplitContainer_Preview.SplitterDistance = 310
        Me.SplitContainer_Preview.SplitterWidth = 1
        Me.SplitContainer_Preview.TabIndex = 9
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel1.Controls.Add(Me.GrpP_SavedDocumentsDB, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.GrpP_SavedDocumentsFiles, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel4, 0, 2)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.TableLayoutPanel1.RowCount = 5
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(310, 485)
        Me.TableLayoutPanel1.TabIndex = 8
        '
        'GrpP_SavedDocumentsDB
        '
        Me.GrpP_SavedDocumentsDB.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpP_SavedDocumentsDB.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GrpP_SavedDocumentsDB.Controls.Add(Me.Lview_SavedDocumentsDB)
        Me.GrpP_SavedDocumentsDB.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpP_SavedDocumentsDB.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrpP_SavedDocumentsDB.Location = New System.Drawing.Point(6, 3)
        Me.GrpP_SavedDocumentsDB.Name = "GrpP_SavedDocumentsDB"
        Me.GrpP_SavedDocumentsDB.Padding = New System.Windows.Forms.Padding(3)
        Me.GrpP_SavedDocumentsDB.Size = New System.Drawing.Size(298, 195)
        '
        '
        '
        Me.GrpP_SavedDocumentsDB.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpP_SavedDocumentsDB.Style.BackColorGradientAngle = 90
        Me.GrpP_SavedDocumentsDB.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpP_SavedDocumentsDB.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsDB.Style.BorderBottomWidth = 1
        Me.GrpP_SavedDocumentsDB.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpP_SavedDocumentsDB.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsDB.Style.BorderLeftWidth = 1
        Me.GrpP_SavedDocumentsDB.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsDB.Style.BorderRightWidth = 1
        Me.GrpP_SavedDocumentsDB.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsDB.Style.BorderTopWidth = 1
        Me.GrpP_SavedDocumentsDB.Style.CornerDiameter = 4
        Me.GrpP_SavedDocumentsDB.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpP_SavedDocumentsDB.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpP_SavedDocumentsDB.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpP_SavedDocumentsDB.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpP_SavedDocumentsDB.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpP_SavedDocumentsDB.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpP_SavedDocumentsDB.TabIndex = 4
        Me.GrpP_SavedDocumentsDB.Text = "in der Datenbank:"
        '
        'Lview_SavedDocumentsDB
        '
        Me.Lview_SavedDocumentsDB.Activation = System.Windows.Forms.ItemActivation.OneClick
        '
        '
        '
        Me.Lview_SavedDocumentsDB.Border.Class = "ListViewBorder"
        Me.Lview_SavedDocumentsDB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lview_SavedDocumentsDB.DisabledBackColor = System.Drawing.Color.Empty
        Me.Lview_SavedDocumentsDB.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lview_SavedDocumentsDB.FullRowSelect = true
        Me.Lview_SavedDocumentsDB.Location = New System.Drawing.Point(3, 3)
        Me.Lview_SavedDocumentsDB.MultiSelect = false
        Me.Lview_SavedDocumentsDB.Name = "Lview_SavedDocumentsDB"
        Me.Lview_SavedDocumentsDB.Size = New System.Drawing.Size(286, 168)
        Me.Lview_SavedDocumentsDB.TabIndex = 3
        Me.Lview_SavedDocumentsDB.UseCompatibleStateImageBehavior = false
        Me.Lview_SavedDocumentsDB.View = System.Windows.Forms.View.List
        '
        'GrpP_SavedDocumentsFiles
        '
        Me.GrpP_SavedDocumentsFiles.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpP_SavedDocumentsFiles.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GrpP_SavedDocumentsFiles.Controls.Add(Me.Lview_SavedDocumentsFiles)
        Me.GrpP_SavedDocumentsFiles.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpP_SavedDocumentsFiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrpP_SavedDocumentsFiles.Location = New System.Drawing.Point(6, 249)
        Me.GrpP_SavedDocumentsFiles.Name = "GrpP_SavedDocumentsFiles"
        Me.GrpP_SavedDocumentsFiles.Padding = New System.Windows.Forms.Padding(3)
        Me.GrpP_SavedDocumentsFiles.Size = New System.Drawing.Size(298, 195)
        '
        '
        '
        Me.GrpP_SavedDocumentsFiles.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpP_SavedDocumentsFiles.Style.BackColorGradientAngle = 90
        Me.GrpP_SavedDocumentsFiles.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpP_SavedDocumentsFiles.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsFiles.Style.BorderBottomWidth = 1
        Me.GrpP_SavedDocumentsFiles.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpP_SavedDocumentsFiles.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsFiles.Style.BorderLeftWidth = 1
        Me.GrpP_SavedDocumentsFiles.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsFiles.Style.BorderRightWidth = 1
        Me.GrpP_SavedDocumentsFiles.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_SavedDocumentsFiles.Style.BorderTopWidth = 1
        Me.GrpP_SavedDocumentsFiles.Style.CornerDiameter = 4
        Me.GrpP_SavedDocumentsFiles.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpP_SavedDocumentsFiles.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpP_SavedDocumentsFiles.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpP_SavedDocumentsFiles.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpP_SavedDocumentsFiles.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpP_SavedDocumentsFiles.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpP_SavedDocumentsFiles.TabIndex = 4
        Me.GrpP_SavedDocumentsFiles.Text = "im Filesystem:"
        '
        'Lview_SavedDocumentsFiles
        '
        Me.Lview_SavedDocumentsFiles.Activation = System.Windows.Forms.ItemActivation.OneClick
        '
        '
        '
        Me.Lview_SavedDocumentsFiles.Border.Class = "ListViewBorder"
        Me.Lview_SavedDocumentsFiles.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lview_SavedDocumentsFiles.DisabledBackColor = System.Drawing.Color.Empty
        Me.Lview_SavedDocumentsFiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lview_SavedDocumentsFiles.FullRowSelect = true
        Me.Lview_SavedDocumentsFiles.Location = New System.Drawing.Point(3, 3)
        Me.Lview_SavedDocumentsFiles.MultiSelect = false
        Me.Lview_SavedDocumentsFiles.Name = "Lview_SavedDocumentsFiles"
        Me.Lview_SavedDocumentsFiles.Size = New System.Drawing.Size(286, 168)
        Me.Lview_SavedDocumentsFiles.TabIndex = 3
        Me.Lview_SavedDocumentsFiles.UseCompatibleStateImageBehavior = false
        Me.Lview_SavedDocumentsFiles.View = System.Windows.Forms.View.List
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Btn_DbAddNewFile)
        Me.Panel2.Controls.Add(Me.Btn_RefreshSavedDocumentsDB)
        Me.Panel2.Controls.Add(Me.Btn_ScanDocumentDb)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(6, 204)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(298, 29)
        Me.Panel2.TabIndex = 6
        '
        'Btn_DbAddNewFile
        '
        Me.Btn_DbAddNewFile.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_DbAddNewFile.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_DbAddNewFile.Image = Global.ProStruktura.My.Resources.Resources.document_add_16
        Me.Btn_DbAddNewFile.Location = New System.Drawing.Point(132, 3)
        Me.Btn_DbAddNewFile.Name = "Btn_DbAddNewFile"
        Me.Btn_DbAddNewFile.Size = New System.Drawing.Size(113, 23)
        Me.Btn_DbAddNewFile.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_DbAddNewFile.SymbolColor = System.Drawing.Color.Black
        Me.Btn_DbAddNewFile.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material
        Me.Btn_DbAddNewFile.SymbolSize = 12!
        Me.Btn_DbAddNewFile.TabIndex = 7
        Me.Btn_DbAddNewFile.Text = "Datei hinzufügen"
        Me.Btn_DbAddNewFile.Tooltip = "Dokument laden"
        '
        'Btn_RefreshSavedDocumentsDB
        '
        Me.Btn_RefreshSavedDocumentsDB.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_RefreshSavedDocumentsDB.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_RefreshSavedDocumentsDB.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_RefreshSavedDocumentsDB.Image = CType(resources.GetObject("Btn_RefreshSavedDocumentsDB.Image"),System.Drawing.Image)
        Me.Btn_RefreshSavedDocumentsDB.Location = New System.Drawing.Point(269, 3)
        Me.Btn_RefreshSavedDocumentsDB.Name = "Btn_RefreshSavedDocumentsDB"
        Me.Btn_RefreshSavedDocumentsDB.Size = New System.Drawing.Size(23, 23)
        Me.Btn_RefreshSavedDocumentsDB.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_RefreshSavedDocumentsDB.SymbolColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.Btn_RefreshSavedDocumentsDB.SymbolSize = 11!
        Me.Btn_RefreshSavedDocumentsDB.TabIndex = 4
        Me.Btn_RefreshSavedDocumentsDB.Tooltip = "Liste neu laden"
        '
        'Btn_ScanDocumentDb
        '
        Me.Btn_ScanDocumentDb.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ScanDocumentDb.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ScanDocumentDb.Image = Global.ProStruktura.My.Resources.Resources.scanner_16
        Me.Btn_ScanDocumentDb.Location = New System.Drawing.Point(6, 3)
        Me.Btn_ScanDocumentDb.Name = "Btn_ScanDocumentDb"
        Me.Btn_ScanDocumentDb.Size = New System.Drawing.Size(120, 23)
        Me.Btn_ScanDocumentDb.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ScanDocumentDb.SymbolColor = System.Drawing.Color.Black
        Me.Btn_ScanDocumentDb.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material
        Me.Btn_ScanDocumentDb.SymbolSize = 12!
        Me.Btn_ScanDocumentDb.TabIndex = 5
        Me.Btn_ScanDocumentDb.Text = "Dokument scannen"
        Me.Btn_ScanDocumentDb.Tooltip = "Dokument einscannen"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Btn_ScanDocumentFiles)
        Me.Panel3.Controls.Add(Me.Btn_FilesAddNewFile)
        Me.Panel3.Controls.Add(Me.Btn_RefreshSavedDocumentsFiles)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(6, 450)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(298, 29)
        Me.Panel3.TabIndex = 7
        '
        'Btn_ScanDocumentFiles
        '
        Me.Btn_ScanDocumentFiles.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ScanDocumentFiles.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ScanDocumentFiles.Image = Global.ProStruktura.My.Resources.Resources.scanner_16
        Me.Btn_ScanDocumentFiles.Location = New System.Drawing.Point(6, 3)
        Me.Btn_ScanDocumentFiles.Name = "Btn_ScanDocumentFiles"
        Me.Btn_ScanDocumentFiles.Size = New System.Drawing.Size(120, 23)
        Me.Btn_ScanDocumentFiles.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ScanDocumentFiles.SymbolColor = System.Drawing.Color.Black
        Me.Btn_ScanDocumentFiles.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material
        Me.Btn_ScanDocumentFiles.SymbolSize = 12!
        Me.Btn_ScanDocumentFiles.TabIndex = 7
        Me.Btn_ScanDocumentFiles.Text = "Dokument scannen"
        Me.Btn_ScanDocumentFiles.Tooltip = "Dokument einscannen"
        '
        'Btn_FilesAddNewFile
        '
        Me.Btn_FilesAddNewFile.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_FilesAddNewFile.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_FilesAddNewFile.Image = Global.ProStruktura.My.Resources.Resources.document_add_16
        Me.Btn_FilesAddNewFile.Location = New System.Drawing.Point(132, 3)
        Me.Btn_FilesAddNewFile.Name = "Btn_FilesAddNewFile"
        Me.Btn_FilesAddNewFile.Size = New System.Drawing.Size(113, 23)
        Me.Btn_FilesAddNewFile.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_FilesAddNewFile.SymbolColor = System.Drawing.Color.Black
        Me.Btn_FilesAddNewFile.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material
        Me.Btn_FilesAddNewFile.SymbolSize = 12!
        Me.Btn_FilesAddNewFile.TabIndex = 6
        Me.Btn_FilesAddNewFile.Text = "Datei hinzufügen"
        Me.Btn_FilesAddNewFile.Tooltip = "Dokument laden"
        '
        'Btn_RefreshSavedDocumentsFiles
        '
        Me.Btn_RefreshSavedDocumentsFiles.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_RefreshSavedDocumentsFiles.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_RefreshSavedDocumentsFiles.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_RefreshSavedDocumentsFiles.Image = CType(resources.GetObject("Btn_RefreshSavedDocumentsFiles.Image"),System.Drawing.Image)
        Me.Btn_RefreshSavedDocumentsFiles.Location = New System.Drawing.Point(269, 3)
        Me.Btn_RefreshSavedDocumentsFiles.Name = "Btn_RefreshSavedDocumentsFiles"
        Me.Btn_RefreshSavedDocumentsFiles.Size = New System.Drawing.Size(23, 23)
        Me.Btn_RefreshSavedDocumentsFiles.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_RefreshSavedDocumentsFiles.SymbolColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.Btn_RefreshSavedDocumentsFiles.SymbolSize = 11!
        Me.Btn_RefreshSavedDocumentsFiles.TabIndex = 5
        Me.Btn_RefreshSavedDocumentsFiles.Tooltip = "Liste neu laden"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Silver
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(6, 239)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(298, 4)
        Me.Panel4.TabIndex = 8
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel2.Controls.Add(Me.GrpP_DocumentPreview, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Panel1, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.Panel5, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Lbl_PdfTitle, 0, 1)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.TableLayoutPanel2.RowCount = 4
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(395, 485)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'GrpP_DocumentPreview
        '
        Me.GrpP_DocumentPreview.CanvasColor = System.Drawing.SystemColors.Control
        Me.GrpP_DocumentPreview.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GrpP_DocumentPreview.Controls.Add(Me.PdfViewer1)
        Me.GrpP_DocumentPreview.DisabledBackColor = System.Drawing.Color.Empty
        Me.GrpP_DocumentPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrpP_DocumentPreview.Location = New System.Drawing.Point(6, 3)
        Me.GrpP_DocumentPreview.Name = "GrpP_DocumentPreview"
        Me.GrpP_DocumentPreview.Size = New System.Drawing.Size(383, 398)
        '
        '
        '
        Me.GrpP_DocumentPreview.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GrpP_DocumentPreview.Style.BackColorGradientAngle = 90
        Me.GrpP_DocumentPreview.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GrpP_DocumentPreview.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_DocumentPreview.Style.BorderBottomWidth = 1
        Me.GrpP_DocumentPreview.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GrpP_DocumentPreview.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_DocumentPreview.Style.BorderLeftWidth = 1
        Me.GrpP_DocumentPreview.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_DocumentPreview.Style.BorderRightWidth = 1
        Me.GrpP_DocumentPreview.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GrpP_DocumentPreview.Style.BorderTopWidth = 1
        Me.GrpP_DocumentPreview.Style.CornerDiameter = 4
        Me.GrpP_DocumentPreview.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GrpP_DocumentPreview.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GrpP_DocumentPreview.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GrpP_DocumentPreview.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GrpP_DocumentPreview.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GrpP_DocumentPreview.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GrpP_DocumentPreview.TabIndex = 5
        Me.GrpP_DocumentPreview.Text = "Vorschau"
        '
        'PdfViewer1
        '
        Me.PdfViewer1.BackColor = System.Drawing.Color.Transparent
        Me.PdfViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PdfViewer1.Location = New System.Drawing.Point(0, 0)
        Me.PdfViewer1.Name = "PdfViewer1"
        Me.PdfViewer1.ShowBookmarks = false
        Me.PdfViewer1.ShowToolbar = false
        Me.PdfViewer1.Size = New System.Drawing.Size(377, 377)
        Me.PdfViewer1.TabIndex = 2
        Me.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Btn_Transfer2Db)
        Me.Panel1.Controls.Add(Me.Btn_ShowPdfInNewForm)
        Me.Panel1.Controls.Add(Me.Btn_PdfFitWidth)
        Me.Panel1.Controls.Add(Me.Btn_PrintPdf)
        Me.Panel1.Controls.Add(Me.Btn_PdfFitHeight)
        Me.Panel1.Controls.Add(Me.Btn_PdfFitBest)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(6, 450)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(383, 29)
        Me.Panel1.TabIndex = 5
        '
        'Btn_Transfer2Db
        '
        Me.Btn_Transfer2Db.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Transfer2Db.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Transfer2Db.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Transfer2Db.Image = Global.ProStruktura.My.Resources.Resources.database_copy_16
        Me.Btn_Transfer2Db.Location = New System.Drawing.Point(179, 3)
        Me.Btn_Transfer2Db.Name = "Btn_Transfer2Db"
        Me.Btn_Transfer2Db.Size = New System.Drawing.Size(120, 23)
        Me.Btn_Transfer2Db.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Transfer2Db.TabIndex = 10
        Me.Btn_Transfer2Db.Text = "in DB übertragen"
        '
        'Btn_ShowPdfInNewForm
        '
        Me.Btn_ShowPdfInNewForm.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ShowPdfInNewForm.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_ShowPdfInNewForm.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ShowPdfInNewForm.Image = Global.ProStruktura.My.Resources.Resources.pdf_16
        Me.Btn_ShowPdfInNewForm.Location = New System.Drawing.Point(3, 3)
        Me.Btn_ShowPdfInNewForm.Name = "Btn_ShowPdfInNewForm"
        Me.Btn_ShowPdfInNewForm.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ShowPdfInNewForm.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ShowPdfInNewForm.TabIndex = 5
        Me.Btn_ShowPdfInNewForm.Text = "Anzeigen"
        '
        'Btn_PdfFitWidth
        '
        Me.Btn_PdfFitWidth.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitWidth.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitWidth.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitWidth.Image = Global.ProStruktura.My.Resources.Resources.FitWidth_16
        Me.Btn_PdfFitWidth.Location = New System.Drawing.Point(357, 3)
        Me.Btn_PdfFitWidth.Name = "Btn_PdfFitWidth"
        Me.Btn_PdfFitWidth.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitWidth.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitWidth.TabIndex = 9
        '
        'Btn_PrintPdf
        '
        Me.Btn_PrintPdf.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PrintPdf.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_PrintPdf.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PrintPdf.Image = Global.ProStruktura.My.Resources.Resources.printer_16
        Me.Btn_PrintPdf.Location = New System.Drawing.Point(91, 3)
        Me.Btn_PrintPdf.Name = "Btn_PrintPdf"
        Me.Btn_PrintPdf.Size = New System.Drawing.Size(84, 23)
        Me.Btn_PrintPdf.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PrintPdf.TabIndex = 6
        Me.Btn_PrintPdf.Text = "Drucken"
        '
        'Btn_PdfFitHeight
        '
        Me.Btn_PdfFitHeight.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitHeight.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitHeight.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitHeight.Image = Global.ProStruktura.My.Resources.Resources.FitHeight_16
        Me.Btn_PdfFitHeight.Location = New System.Drawing.Point(330, 3)
        Me.Btn_PdfFitHeight.Name = "Btn_PdfFitHeight"
        Me.Btn_PdfFitHeight.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitHeight.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitHeight.TabIndex = 8
        '
        'Btn_PdfFitBest
        '
        Me.Btn_PdfFitBest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_PdfFitBest.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_PdfFitBest.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_PdfFitBest.Image = Global.ProStruktura.My.Resources.Resources.FitBest_16
        Me.Btn_PdfFitBest.Location = New System.Drawing.Point(303, 3)
        Me.Btn_PdfFitBest.Name = "Btn_PdfFitBest"
        Me.Btn_PdfFitBest.Size = New System.Drawing.Size(23, 23)
        Me.Btn_PdfFitBest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_PdfFitBest.TabIndex = 7
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Silver
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(6, 440)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(383, 4)
        Me.Panel5.TabIndex = 9
        '
        'Lbl_PdfTitle
        '
        '
        '
        '
        Me.Lbl_PdfTitle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_PdfTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_PdfTitle.Location = New System.Drawing.Point(6, 407)
        Me.Lbl_PdfTitle.Name = "Lbl_PdfTitle"
        Me.Lbl_PdfTitle.Size = New System.Drawing.Size(383, 27)
        Me.Lbl_PdfTitle.TabIndex = 10
        Me.Lbl_PdfTitle.TextAlignment = System.Drawing.StringAlignment.Center
        Me.Lbl_PdfTitle.WordWrap = true
        '
        'SplitContainer_OrderDocuments
        '
        Me.SplitContainer_OrderDocuments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer_OrderDocuments.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_OrderDocuments.Location = New System.Drawing.Point(0, 30)
        Me.SplitContainer_OrderDocuments.Name = "SplitContainer_OrderDocuments"
        '
        'SplitContainer_OrderDocuments.Panel1
        '
        Me.SplitContainer_OrderDocuments.Panel1MinSize = 350
        '
        'SplitContainer_OrderDocuments.Panel2
        '
        Me.SplitContainer_OrderDocuments.Panel2.Controls.Add(Me.PanExportPdfShow)
        Me.SplitContainer_OrderDocuments.Panel2MinSize = 460
        Me.SplitContainer_OrderDocuments.Size = New System.Drawing.Size(1064, 487)
        Me.SplitContainer_OrderDocuments.SplitterDistance = 350
        Me.SplitContainer_OrderDocuments.SplitterWidth = 6
        Me.SplitContainer_OrderDocuments.TabIndex = 30
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(966, 4)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 29
        Me.Btn_Close.Text = "schliessen"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'frmMDI_OrderDocuments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 517)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.SplitContainer_OrderDocuments)
        Me.Controls.Add(Me.LabelX77)
        Me.DoubleBuffered = true
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1080, 38)
        Me.Name = "frmMDI_OrderDocuments"
        Me.Text = "Dokumente"
        Me.PanExportPdfShow.ResumeLayout(false)
        Me.SplitContainer_Preview.Panel1.ResumeLayout(false)
        Me.SplitContainer_Preview.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer_Preview,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer_Preview.ResumeLayout(false)
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.GrpP_SavedDocumentsDB.ResumeLayout(false)
        Me.GrpP_SavedDocumentsFiles.ResumeLayout(false)
        Me.Panel2.ResumeLayout(false)
        Me.Panel3.ResumeLayout(false)
        Me.TableLayoutPanel2.ResumeLayout(false)
        Me.GrpP_DocumentPreview.ResumeLayout(false)
        Me.Panel1.ResumeLayout(false)
        Me.SplitContainer_OrderDocuments.Panel1.ResumeLayout(false)
        Me.SplitContainer_OrderDocuments.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer_OrderDocuments,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer_OrderDocuments.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX77 As DevComponents.DotNetBar.LabelX
    Friend WithEvents PanExportPdfShow As DevComponents.DotNetBar.PanelEx
    Friend WithEvents SplitContainer_OrderDocuments As SplitContainer
    Friend WithEvents PdfViewer1 As PdfiumViewer.PdfViewer
    Friend WithEvents GrpP_SavedDocumentsDB As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Lview_SavedDocumentsDB As DevComponents.DotNetBar.Controls.ListViewEx
    Friend WithEvents GrpP_SavedDocumentsFiles As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_RefreshSavedDocumentsFiles As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lview_SavedDocumentsFiles As DevComponents.DotNetBar.Controls.ListViewEx
    Friend WithEvents Btn_ScanDocumentDb As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_RefreshSavedDocumentsDB As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_FilesAddNewFile As DevComponents.DotNetBar.ButtonX
    Friend WithEvents GrpP_DocumentPreview As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents SplitContainer_Preview As SplitContainer
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btn_ShowPdfInNewForm As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PdfFitWidth As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PrintPdf As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PdfFitHeight As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_PdfFitBest As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Btn_Transfer2Db As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Lbl_PdfTitle As DevComponents.DotNetBar.LabelX
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Btn_DbAddNewFile As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_ScanDocumentFiles As DevComponents.DotNetBar.ButtonX
End Class
