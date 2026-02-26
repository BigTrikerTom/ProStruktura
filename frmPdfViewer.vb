Imports System.ComponentModel
Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.Editors
Imports Microsoft.Win32
Imports PdfiumViewer
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmPdfViewer
#Region "Properties"
    Private _pdfFileName As String
    Public WriteOnly Property PdfFileName() As String
        Set(ByVal value As String)
            _pdfFileName = value
            Dim FilePath As String = Path.GetDirectoryName(_pdfFileName)
            Btn_OpenPdfExplorerPath.Tag = FilePath
            Dim pdfDocument As PdfDocument
            pdfDocument = PdfiumViewer.PdfDocument.Load(_pdfFileName)
            PdfViewer1.Tag = pdfDocument
            PdfViewer1.Renderer.Load(pdfDocument)
            'PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
            Dim zoom As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderInitialZoom"), 0)
            PdfViewer1.ZoomMode = CType(zoom, PdfiumViewer.PdfViewerZoomMode)
            LabelItem1.Text = "/" & PdfViewer1.Renderer.Document.PageCount.ToString
            Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
        End Set
    End Property
    Private _mailRecipientAddress As frmSalesConfirmation.MailOrderPdf
    Public Property MailRecipientAddress() As frmSalesConfirmation.MailOrderPdf
        Get
            Return _mailRecipientAddress
        End Get
        Set(ByVal value As frmSalesConfirmation.MailOrderPdf)
            _mailRecipientAddress = value
        End Set
    End Property
    Private _selectPdf2ShowList As List(Of ComboItem)
    Public Property SelectPdf2ShowList() As List(Of ComboItem)
        Get
            Return _selectPdf2ShowList
        End Get
        Set(ByVal value As List(Of ComboItem))
            _selectPdf2ShowList = value
            If value.Count > 0 Then
                Cbb_SelectPdf2Show.Items.AddRange(value.ToArray)
                Cbb_SelectPdf2Show.Visible = True
            Else
                Cbb_SelectPdf2Show.Visible = False
            End If
        End Set
    End Property
    Private _selectPdf2ShowSelected As String
    Public Property SelectPdf2ShowSelected() As String
        Get
            Return _selectPdf2ShowSelected
        End Get
        Set(ByVal value As String)
            _selectPdf2ShowSelected = value
            Cbb_SelectPdf2Show.Text = value
        End Set
    End Property

#End Region

    Private Sub frmPdfViewer_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        If Not IsNothing(PdfViewer1.Document) Then
            PdfViewer1.Document.Dispose()
        End If
        If Not IsNothing(PdfViewer1.Renderer.Document) Then
            PdfViewer1.Renderer.Document.Dispose()
        End If
    End Sub
    Private Sub frmPdfViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
        If IsNothing(MailRecipientAddress) Then
            Btn_MailPDF.Enabled = False
        Else
            Btn_MailPDF.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)
        End If
        If SelectPdf2ShowList.Count < 2 Then
            Cbb_SelectPdf2Show.Enabled = False
        Else
            Cbb_SelectPdf2Show.Enabled = True
        End If
    End Sub
    Private Sub Btn_PdfGoForward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoForward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Page + 1
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfGoBackward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoBackward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Page - 1
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfFitBest_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitBest.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitBest))
    End Sub
    Private Sub Btn_PdfFitHeight_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitHeight.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitHeight
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitHeight))
    End Sub
    Private Sub Btn_PdfFitWidth_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitWidth.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitWidth
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitWidth))
    End Sub
    Private Sub Btn_PdfExit_Click(sender As Object, e As EventArgs) Handles Btn_PdfExit.Click
        Me.Close()
    End Sub
    Private Sub Btn_PdfGoFastBackward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoFastBackward.Click
        PdfViewer1.Renderer.Page = 0
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfGoFastForward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoFastForward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Document.PageCount
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfPrint_Click(sender As Object, e As EventArgs) Handles Btn_PdfPrint.Click
        Try
            Dim pd As New PrintDocument
            Dim pdfd As PdfiumViewer.PdfDocument = CType(PdfViewer1.Tag, PdfiumViewer.PdfDocument)
            pd = pdfd.CreatePrintDocument
            Dim printer As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Printer"), False, "")
            Dim paperTray As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "PaperTray"), False, "")
            Dim paperSize As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Paper"), False, "")
            For Each sPrinter As String In PrinterSettings.InstalledPrinters
                If sPrinter = printer Then
                    pd.PrinterSettings.PrinterName = sPrinter
                    Dim pTray As PaperSource
                    For Each pTray In pd.PrinterSettings.PaperSources
                        If pTray.SourceName = paperTray Then
                            pd.PrinterSettings.DefaultPageSettings.PaperSource = pTray
                        End If
                    Next
                    Dim pSize As PaperSize
                    For Each pSize In pd.PrinterSettings.PaperSizes
                        If pSize.PaperName = paperSize Then
                            pd.PrinterSettings.DefaultPageSettings.PaperSize = pSize
                        End If
                    Next
                    If pdfd.PageSizes(0).Width > pdfd.PageSizes(0).Height Then
                        pd.DefaultPageSettings.Landscape = True
                    Else
                        pd.DefaultPageSettings.Landscape = False
                    End If
                    pd.Print()
                End If
            Next
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_OpenPdfExplorerPath_Click(sender As Object, e As EventArgs) Handles Btn_OpenPdfExplorerPath.Click
        Process.Start("explorer.exe", Btn_OpenPdfExplorerPath.Tag.ToString)
    End Sub
    Private Sub Btn_MailPDF_Click(sender As Object, e As EventArgs) Handles Btn_MailPDF.Click
        Try
            Using dlg_frmDoubleInput As New frmDoubleInput
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder = MailRecipientAddress

                dlg_frmDoubleInput.InputLabel1 = "Empfängeradresse:"
                dlg_frmDoubleInput.InputLabel2 = "Empfängername:"
                dlg_frmDoubleInput.InputValue1 = ""
                dlg_frmDoubleInput.InputValue2 = ""
                dlg_frmDoubleInput.CancelText = "Abbrechen"
                dlg_frmDoubleInput.OkText = "Senden"
                dlg_frmDoubleInput.P_Form = Me
                dlg_frmDoubleInput.Headline = "PDF als Email versenden"
                dlg_frmDoubleInput.InputValue1 = MailOrder.DefaultMailAddressFrom
                dlg_frmDoubleInput.InputValue2 = MailOrder.DefaultMailAddressName
                dlg_frmDoubleInput.ShowDialog(Me)
                If dlg_frmDoubleInput.DialogResult = DialogResult.OK Then
                    Dim Recipient As New clsStructures.MailRecipient
                    Dim PathAttachment As New List(Of String)
                    Recipient.SMTP_RecipientAddress = dlg_frmDoubleInput.InputValue1
                    Recipient.SMTP_RecipientName = dlg_frmDoubleInput.InputValue2
                    PathAttachment.Add(MailOrder.Filename)

                    Dim Bodys As clsStructures.FilledMailBodys = HelperLocal.GetMailBodyCheck4Placeholder(MailOrder, "order")
                    Using FormChangePassword As New frmChangePassword
                        Bodys.MailBodyHtml = Bodys.MailBodyHtml & "-- " & "<br>" & FormChangePassword.CompanyInfo.mailsignatureHtml
                        Bodys.MailBodyText = Bodys.MailBodyText & "-- " & Environment.NewLine & FormChangePassword.CompanyInfo.mailsignatureText
                    End Using


                    Call HelperLocal.SendMail(Recipient, Bodys.MailSubject, Bodys.MailBodyHtml, Bodys.MailBodyText, PathAttachment)

                    MessageBoxEx.Show(Me, "Es wurde eine Email mit dem Betreff" & Environment.NewLine & Environment.NewLine & Bodys.MailSubject & Environment.NewLine & Environment.NewLine & "an den Empfänger" & Environment.NewLine & Environment.NewLine & Recipient.SMTP_RecipientName & "(" & Recipient.SMTP_RecipientAddress & ")" & Environment.NewLine & Environment.NewLine & "gesendet.", "Emailversand", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub

    Private Sub Cbb_SelectPdf2Show_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SelectPdf2Show.SelectedIndexChanged
        Dim cbi As New ComboItem
        cbi = CType(Cbb_SelectPdf2Show.SelectedItem, ComboItem)
        Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(cbi.Tag.ToString)
        PdfViewer1.Tag = pdfDocument
        PdfViewer1.Renderer.Load(pdfDocument)

    End Sub
End Class