<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPdfViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPdfViewer))
        Me.PdfViewer1 = New PdfiumViewer.PdfViewer()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Btn_PdfExit = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem6 = New DevComponents.DotNetBar.LabelItem()
        Me.Btn_PdfPrint = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_MailPDF = New DevComponents.DotNetBar.ButtonItem()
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
        Me.LabelItem7 = New DevComponents.DotNetBar.LabelItem()
        Me.Cbb_SelectPdf2Show = New DevComponents.DotNetBar.ComboBoxItem()
        Me.LabelItem5 = New DevComponents.DotNetBar.LabelItem()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PdfViewer1
        '
        Me.PdfViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PdfViewer1.Location = New System.Drawing.Point(0, 29)
        Me.PdfViewer1.Name = "PdfViewer1"
        Me.PdfViewer1.ShowBookmarks = False
        Me.PdfViewer1.ShowToolbar = False
        Me.PdfViewer1.Size = New System.Drawing.Size(584, 233)
        Me.PdfViewer1.TabIndex = 6
        Me.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.IsMaximized = False
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_PdfExit, Me.LabelItem6, Me.Btn_PdfPrint, Me.Btn_MailPDF, Me.Btn_OpenPdfExplorerPath, Me.LabelItem2, Me.Btn_PdfGoFastBackward, Me.Btn_PdfGoBackward, Me.Tb_PagePositionInDoc, Me.LabelItem1, Me.Btn_PdfGoForward, Me.Btn_PdfGoFastForward, Me.LabelItem3, Me.Btn_PdfFitBest, Me.Btn_PdfFitHeight, Me.Btn_PdfFitWidth, Me.LabelItem7, Me.Cbb_SelectPdf2Show})
        Me.Bar1.Location = New System.Drawing.Point(0, 0)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(584, 29)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 7
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'Btn_PdfExit
        '
        Me.Btn_PdfExit.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_PdfExit.Name = "Btn_PdfExit"
        Me.Btn_PdfExit.Text = "ButtonItem1"
        Me.Btn_PdfExit.Tooltip = "Fenster schließen"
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
        Me.Btn_PdfPrint.Text = "drucken"
        Me.Btn_PdfPrint.Tooltip = "PDF-Dokument drucken"
        '
        'Btn_MailPDF
        '
        Me.Btn_MailPDF.Image = Global.ProStruktura.My.Resources.Resources.MailMergeStartEnvelopes_16
        Me.Btn_MailPDF.Name = "Btn_MailPDF"
        Me.Btn_MailPDF.Text = "Als Email versenden"
        Me.Btn_MailPDF.Tooltip = "PDF per Email versenden"
        '
        'Btn_OpenPdfExplorerPath
        '
        Me.Btn_OpenPdfExplorerPath.Image = Global.ProStruktura.My.Resources.Resources.open_folder_yellow_16
        Me.Btn_OpenPdfExplorerPath.Name = "Btn_OpenPdfExplorerPath"
        Me.Btn_OpenPdfExplorerPath.Text = "Pfad öffnen"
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
        'LabelItem7
        '
        Me.LabelItem7.Name = "LabelItem7"
        Me.LabelItem7.Text = "PDF auswählen:"
        '
        'Cbb_SelectPdf2Show
        '
        Me.Cbb_SelectPdf2Show.DropDownHeight = 106
        Me.Cbb_SelectPdf2Show.ItemHeight = 18
        Me.Cbb_SelectPdf2Show.Name = "Cbb_SelectPdf2Show"
        Me.Cbb_SelectPdf2Show.Stretch = True
        '
        'LabelItem5
        '
        Me.LabelItem5.BackColor = System.Drawing.Color.Gainsboro
        Me.LabelItem5.Name = "LabelItem5"
        Me.LabelItem5.Text = "        "
        '
        'frmPdfViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(584, 262)
        Me.Controls.Add(Me.PdfViewer1)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(600, 300)
        Me.Name = "frmPdfViewer"
        Me.Text = "PDF-Viewer"
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PdfViewer1 As PdfiumViewer.PdfViewer
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Btn_PdfPrint As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfGoBackward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfGoFastBackward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Tb_PagePositionInDoc As DevComponents.DotNetBar.TextBoxItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfGoFastForward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfGoForward As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents LabelItem3 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_PdfFitBest As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfFitHeight As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfFitWidth As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_PdfExit As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem6 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents LabelItem4 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents LabelItem5 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Btn_OpenPdfExplorerPath As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_MailPDF As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Cbb_SelectPdf2Show As DevComponents.DotNetBar.ComboBoxItem
    Friend WithEvents LabelItem7 As DevComponents.DotNetBar.LabelItem
End Class
