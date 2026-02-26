Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports PdfSharp
Imports PdfSharp.Drawing
Imports PdfSharp.Pdf
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Export_PDF
#Region "Properties"
    Private Shared _blankPdf As String
    Private Shared ReadOnly Property BlankPdf() As String
        Get
            Dim BlankPdfFile As String = Path.Combine(Helper.ValPath(Application.StartupPath, True), "blank.pdf")
            If Not File.Exists(BlankPdfFile) Then
                Using document As PdfDocument = New PdfDocument(BlankPdfFile)
                    document.Info.Title = "Blank.pdf - Do Not delete!"
                    document.Info.Author = "Prostruktura"
                    document.Info.Creator = "Prostruktura"
                    document.Info.Subject = "Blank.pdf - Do Not delete!"
                    document.Info.Keywords = ""
                    document.Info.CreationDate = Now
                    document.Language = "German"

                    Dim page As PdfPage = document.AddPage
                    page.Size = PageSize.A4
                    page.Orientation = PageOrientation.Portrait
                    document.Close()
                    If Not File.Exists(BlankPdfFile) Then
                        MessageBox.Show("Error 25331 : Es konnte kein leeres PDF erstellt werden." & Environment.NewLine & "Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", "PDF erstellen", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Call ErrorHandling.HandleErrorCatch("Error 25331 : Es konnte kein leeres PDF erstellt werden. Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "", ErrorHandling.ErrorLogLevel.el_Error)
                        Return ""
                    End If
                End Using
            End If
            _blankPdf = BlankPdfFile
            Return _blankPdf
        End Get
    End Property


#End Region

#Region "Form"
    Private Sub frmMDI_Export_PDF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using FormMain As New frmMain
                Me.Opacity = 0
                Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
                FormMain.RibbonPanel1.Enabled = False
                Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
                Me.WindowState = FormWindowState.Maximized
                ' ---------- Hintergund aller Labels setzen --------------------------------------------------
                Call Helper.SetCtrlBackground(Me, GetType(LabelX))
                Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
                '##         AddHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
                Me.Show()
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_PDF_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Using FormMain As New frmMain
                Dim sd As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_PdfExport"), 0)
                SplitContainer_PdfExport.SplitterDistance = sd
                Call InitForm()
                If Helper.IsIDE Then
                    ' ##        Uctl_SearchOrder_PdfExport.PreSelect = FrmMain.Test_best_nr
                End If
                FormMain.RibbonPanel1.Enabled = True
                Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

                Me.Opacity = 1
                HelperLocal.CloseWaitForm = True

            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub InitForm()
        Try
            Using FormMain As New frmMain
                Lbl_isSignature.Visible = False
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
                Btn_ShowPdfInNewForm.Enabled = False
                Btn_OpenPdfExplorerPath.Enabled = False
                Btn_PrintPdf.Enabled = False
                Btn_PdfFitBest.Enabled = False
                Btn_PdfFitHeight.Enabled = False
                Btn_PdfFitWidth.Enabled = False
                SwBtn_SplitPdfExport.Value = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SplitPdf"), False)
                'SwBtn_SplitPdfExport.Enabled = False
                Lbl_SelectPdf2Show.Visible = False
                Cbb_SelectPdf2Show.Visible = False

                Btn_SendPdfAsEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

                ' ##     Helper_InvokeLocal.Invoke_Uctl_SearchOrder(Uctl_SearchOrder_PdfExport, "zu PDF exportieren", "exportieren", clsLoadLists.CustomerList(True), clsLoadLists.OrderList, clsStructures.CheckBoxUctlSearchOrder.Last30Orders)

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Listen werden aufgebaut.")
                'Dropdown mit OfficeList füllen
                Dim cbil As New List(Of ComboItem)
                For Each Office As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                    Dim cbi As New ComboItem
                    cbi.Text = Office.name
                    cbi.Tag = Office
                    cbil.Add(cbi)
                Next
                ' ##       Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Uctl_SearchOrder_PdfExport.Cbb_EditOrderOffice)
                ' ##       Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Uctl_SearchOrder_PdfExport.Cbb_EditOrderOffice)
                ' ##       Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Uctl_SearchOrder_PdfExport.Cbb_EditOrderOffice, cbil)
                ' ##       Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Uctl_SearchOrder_PdfExport.Cbb_EditOrderOffice)
                ' ## 
                ' ##       Uctl_SearchOrder_PdfExport.Ii_LimitOrderCount.Value = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "ShowMaxOrders"), 0)
                PdfViewer1.Document = Nothing
                If MainProgram.clsMain.LoggedOnUser.isSignatureActive AndAlso File.Exists(MainProgram.clsMain.LoggedOnUser.SignatureFile) Then
                    Lbl_isSignature.Text = "PDF-Signatur ist aktiv für den Benutzer " & MainProgram.clsMain.LoggedOnUser.fullname & "."
                    Lbl_isSignature.SymbolColor = Color.Green
                    Lbl_isSignature.Symbol = ChrW(CInt("&Hf00c"))
                Else
                    Lbl_isSignature.Text = "PDF-Signatur ist inaktiv."
                    Lbl_isSignature.SymbolColor = Color.Red
                    Lbl_isSignature.Symbol = ChrW(CInt("&Hf00d"))
                End If
                Lbl_isSignature.Visible = True
                'Uctl_SearchOrder3.InitialSelected = clsstructures.CheckBoxUctlSearchOrder.Last30Orders
                ' ##      Uctl_SearchOrder_PdfExport.Tb_SearchFor.Focus()

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_PDF_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Dim sd As Integer = SplitContainer_PdfExport.SplitterDistance - 6
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_PdfExport", sd)
            '##         RemoveHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_PdfExport, True)

        End Using
    End Sub

#End Region

    <STAThread> Private Shared Sub BtnOpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
        'Dim Task_OpenOrder As Task
        Dim customer_id As Integer = 0

        Try
            If order_id <> 0 Then
                Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                    ' ##     frmMDI_Export_PDF.Uctl_SearchOrder_PdfExport.CircularProgress_IsRunning = True
                    ' ##     frmMDI_Export_PDF.Uctl_SearchOrder_PdfExport.CircularProgress_Visible = True
                    ' ##     frmMDI_Export_PDF.Uctl_SearchOrder_PdfExport.CircularProgress1.BringToFront
                    Using FormMain As New frmMain
                        '? PDF-Export
                        Call frmMain.WriteInfo(FormMain.Lbl_Info, "Auftrag wird nach PDF exportiert.")
                        Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
                        FormMDI_Export_PDF.LabelX77.Text = "PDF-Export für Auftrag " & order_id & "(" & best_nr & "." & best_nr1 & ")"
                        Call CreatePdfExport(order_id)
                        'Task_OpenOrder = New Task(Sub() CreatePdfExport(order_id))
                        ''Task_OpenOrder.SetApartmentState(ApartmentState.STA)
                        'Task_OpenOrder.Start()
                        'Task_OpenOrder.Wait()
                    End Using
                    ' ##     frmMDI_Export_PDF.Uctl_SearchOrder_PdfExport.CircularProgress_IsRunning = False
                    ' ##     frmMDI_Export_PDF.Uctl_SearchOrder_PdfExport.CircularProgress_Visible = False
                End Using
            End If

        Catch ex1 As TaskCanceledException
        Catch ex2 As TaskSchedulerException
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Shared Sub Btn_ShowPdfInNewForm_Click(sender As Object, e As EventArgs) Handles Btn_ShowPdfInNewForm.Click
        Using dlg_frmPdfViewer As New frmPdfViewer
            Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                Dim SelectPdf2Show As New List(Of ComboItem)
                For Each cbb As ComboItem In FormMDI_Export_PDF.Cbb_SelectPdf2Show.Items
                    SelectPdf2Show.Add(cbb)
                Next
                dlg_frmPdfViewer.SelectPdf2ShowList = SelectPdf2Show
                dlg_frmPdfViewer.SelectPdf2ShowSelected = FormMDI_Export_PDF.Cbb_SelectPdf2Show.Text
                dlg_frmPdfViewer.PdfFileName = FormMDI_Export_PDF.Btn_ShowPdfInNewForm.Tag.ToString
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                dlg_frmPdfViewer.MailRecipientAddress = CType(FormMDI_Export_PDF.Btn_SendPdfAsEmail.Tag, frmSalesConfirmation.MailOrderPdf)
                dlg_frmPdfViewer.ShowDialog(FormMDI_Export_PDF)

            End Using
        End Using

    End Sub
    Private Shared Sub Btn_PrintPdf_Click(sender As Object, e As EventArgs) Handles Btn_PrintPdf.Click
        Try
            Dim pd As New PrintDocument
            Dim pdfd As PdfiumViewer.PdfDocument
            Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                pdfd = CType(FormMDI_Export_PDF.PdfViewer1.Tag, PdfiumViewer.PdfDocument)
            End Using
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
    Private Shared Sub Btn_PdfFitBest_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitBest.Click
        Using FormMDI_Export_PDF As New frmMDI_Export_PDF
            FormMDI_Export_PDF.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        End Using
    End Sub
    Private Shared Sub Btn_PdfFitHeight_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitHeight.Click
        Using FormMDI_Export_PDF As New frmMDI_Export_PDF
            FormMDI_Export_PDF.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitHeight
        End Using
    End Sub
    Private Shared Sub Btn_PdfFitWidth_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitWidth.Click
        Using FormMDI_Export_PDF As New frmMDI_Export_PDF
            FormMDI_Export_PDF.PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitWidth
        End Using
    End Sub
    Private Shared Sub Btn_SendPdfAsEmail_Click(sender As Object, e As EventArgs) Handles Btn_SendPdfAsEmail.Click
        Try
            Using dlg_frmDoubleInput As New frmDoubleInput
                Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                    Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                    MailOrder = CType(FormMDI_Export_PDF.Btn_SendPdfAsEmail.Tag, frmSalesConfirmation.MailOrderPdf)

                    dlg_frmDoubleInput.InputLabel1 = "Empfängeradresse:"
                    dlg_frmDoubleInput.InputLabel2 = "Empfängername:"
                    dlg_frmDoubleInput.InputValue1 = ""
                    dlg_frmDoubleInput.InputValue2 = ""
                    dlg_frmDoubleInput.CancelText = "Abbrechen"
                    dlg_frmDoubleInput.OkText = "Senden"
                    dlg_frmDoubleInput.P_Form = FormMDI_Export_PDF
                    dlg_frmDoubleInput.Headline = "PDF als Email versenden"

                    dlg_frmDoubleInput.InputValue1 = MailOrder.DefaultMailAddressFrom
                    dlg_frmDoubleInput.InputValue2 = MailOrder.DefaultMailAddressName
                    dlg_frmDoubleInput.ShowDialog(FormMDI_Export_PDF)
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

                        MessageBoxEx.Show(FormMDI_Export_PDF, "Es wurde eine Email mit dem Betreff" & Environment.NewLine & Environment.NewLine & Bodys.MailSubject & Environment.NewLine & Environment.NewLine & "an den Empfänger" & Environment.NewLine & Environment.NewLine & Recipient.SMTP_RecipientName & "(" & Recipient.SMTP_RecipientAddress & ")" & Environment.NewLine & Environment.NewLine & "gesendet.", "Emailversand", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    End If
                End Using
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub Btn_OpenPdfExplorerPath_Click(sender As Object, e As EventArgs) Handles Btn_OpenPdfExplorerPath.Click
        Process.Start("explorer.exe", Btn_OpenPdfExplorerPath.Tag.ToString)
    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub





    <STAThread> Private Shared Sub CreatePdfExport(ByVal order_id As Integer)
        Dim query_fmcpe1p As String = ""
        Dim query_fmcpe2p As String = ""
        Dim Order As New clsLoadLists.OrderData
        Dim ListKW As New List(Of String)
        Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Dim SignatureFieldHeight As Integer = 40
        Dim CreationDate As Date = Now

        Try
            Dim PdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(BlankPdf)
            Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                Dim PDF_Viewer As PdfiumViewer.PdfViewer = FormMDI_Export_PDF.PdfViewer1
                If PDF_Viewer.InvokeRequired Then
                    PDF_Viewer.BeginInvoke(Sub()
                                               PDF_Viewer.Tag = PdfDocument
                                               PDF_Viewer.Renderer.Load(PdfDocument)
                                           End Sub)
                Else
                    PDF_Viewer.Tag = PdfDocument
                    PDF_Viewer.Renderer.Load(PdfDocument)
                End If
                FormMDI_Export_PDF.Lbl_SelectPdf2Show.Visible = False
                FormMDI_Export_PDF.Cbb_SelectPdf2Show.Visible = False
                FormMDI_Export_PDF.Cbb_SelectPdf2Show.Items.Clear()
                Using fmcpe1p As New clsDBconnect
                    If fmcpe1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmcpe1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? "
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                Order.id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("id"), 0)
                                Order.office_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("office_id"), 0)
                                Order.office = Helper_Convert.ConvertToString(reader_fmcpe1p("office"), False, "")
                                Order.customer_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("customer_id"), 0)
                                Order.order_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("order_id"), 0)
                                Order.best_nr = Helper_Convert.ConvertToString(reader_fmcpe1p("best_nr"), False, "")
                                Order.best_nr1 = Helper_Convert.ConvertToString(reader_fmcpe1p("best_nr1"), False, "")
                                Order.order_date = Helper_Convert.ConvertToDate(reader_fmcpe1p("order_date"), Nothing)
                                Order.customer_name = Helper_Convert.ConvertToString(reader_fmcpe1p("customer_name"), False, "")
                                Order.purchaser = Helper_Convert.ConvertToString(reader_fmcpe1p("purchaser"), False, "")
                                Order.gerbestnr = Helper_Convert.ConvertToString(reader_fmcpe1p("gerbestnr"), False, "")
                                Order.site = Helper_Convert.ConvertToString(reader_fmcpe1p("site"), False, "")
                                Order.construction = Helper_Convert.ConvertToString(reader_fmcpe1p("construction"), False, "")
                                Order.kontrakt_nr = Helper_Convert.ConvertToString(reader_fmcpe1p("kontrakt_nr"), False, "")
                                Order.ger_order_nr = Helper_Convert.ConvertToString(reader_fmcpe1p("ger_order_nr"), False, "")
                                Order.subproject = Helper_Convert.ConvertToString(reader_fmcpe1p("subproject"), False, "")
                                Order.cost_unit = Helper_Convert.ConvertToString(reader_fmcpe1p("cost_unit"), False, "")
                                Order.user = Helper_Convert.ConvertToString(reader_fmcpe1p("user"), False, "")
                                Order.cost_centre = Helper_Convert.ConvertToString(reader_fmcpe1p("cost_centre"), False, "")
                                Order.order_pos_nr = Helper_Convert.ConvertToString(reader_fmcpe1p("order_pos_nr"), False, "")
                                Order.project_nr = Helper_Convert.ConvertToString(reader_fmcpe1p("project_nr"), False, "")
                                Order.build_height = Helper_Convert.ConvertToString(reader_fmcpe1p("build_height"), False, "")
                                Order.length = Helper_Convert.ConvertToDouble(reader_fmcpe1p("length"), 0)
                                Order.width = Helper_Convert.ConvertToDouble(reader_fmcpe1p("width"), 0)
                                Order.height = Helper_Convert.ConvertToDouble(reader_fmcpe1p("height"), 0)
                                Order.place = Helper_Convert.ConvertToString(reader_fmcpe1p("place"), False, "")
                                Order.delivery_date = Helper_Convert.ConvertToDate(reader_fmcpe1p("delivery_date"), Nothing)
                                Order.dismounting_date = Helper_Convert.ConvertToDate(reader_fmcpe1p("dismounting_date"), Nothing)
                                Order.ger_approval = Helper_Convert.ConvertToString(reader_fmcpe1p("ger_approval"), False, "")
                                Order.DirectedHours = Helper_Convert.ConvertToString(reader_fmcpe1p("DirectedHours"), False, "")
                                Order.work_description = Helper_Convert.ConvertToString(reader_fmcpe1p("work_description"), False, "")
                                Order.progress = Helper_Convert.ConvertToString(reader_fmcpe1p("progress"), False, "")
                                Order.writeable_h_order = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_h_order"), False)
                                Order.writeable_b_order = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_b_order"), False)
                                Order.writeable_h_aufmass = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_h_aufmass"), False)
                                Order.writeable_b_aufmass = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_b_aufmass"), False)
                                Order.writeable_h_freigabe = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_h_freigabe"), False)
                                Order.writeable_b_freigabe = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_b_freigabe"), False)
                                Order.writeable_h_abbau = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_h_abbau"), False)
                                Order.writeable_b_abbau = Helper_Convert.ConvertToBoolean(reader_fmcpe1p("writeable_b_abbau"), False)
                                Order.order_created_by = Helper_Convert.ConvertToString(reader_fmcpe1p("order_created_by"), False, "")
                                Order.order_created_date = Helper_Convert.ConvertToDate(reader_fmcpe1p("order_created_date"), Nothing)
                                Order.order_date_abbau = Helper_Convert.ConvertToDate(reader_fmcpe1p("order_date_abbau"), Nothing)
                            End While
                        End Using

                        query_fmcpe1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`customer_id` LIKE ?customer_id? "
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?customer_id?", Order.customer_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                Customer.id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("id"), 0)
                                Customer.office_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("office_id"), 0)
                                Customer.customer_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("customer_id"), 0)
                                Customer.vendor_id = Helper_Convert.ConvertToString(reader_fmcpe1p("vendor_id"), False, "")
                                Customer.order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmcpe1p("order_pos_nr"), 0)
                                Customer.display_name = Helper_Convert.ConvertToString(reader_fmcpe1p("display_name"), False, "")
                                Customer.firmenname = Helper_Convert.ConvertToString(reader_fmcpe1p("firmenname"), False, "")
                                Customer.strasse = Helper_Convert.ConvertToString(reader_fmcpe1p("strasse"), False, "")
                                Customer.plz = Helper_Convert.ConvertToString(reader_fmcpe1p("plz"), False, "")
                                Customer.ort = Helper_Convert.ConvertToString(reader_fmcpe1p("ort"), False, "")
                                Customer.land = Helper_Convert.ConvertToString(reader_fmcpe1p("Land"), False, "")
                                Customer.email = Helper_Convert.ConvertToString(reader_fmcpe1p("email"), False, "")
                                Customer.telefon = Helper_Convert.ConvertToString(reader_fmcpe1p("telefon"), False, "")
                                Customer.anspr_name = Helper_Convert.ConvertToString(reader_fmcpe1p("anspr_name"), False, "")
                                Customer.anspr_telefon = Helper_Convert.ConvertToString(reader_fmcpe1p("anspr_telefon"), False, "")
                                Customer.anspr_mobil = Helper_Convert.ConvertToString(reader_fmcpe1p("anspr_mobil"), False, "")
                                Customer.anspr_email = Helper_Convert.ConvertToString(reader_fmcpe1p("anspr_email"), False, "")
                                Customer.mail_orderaddress = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_orderaddress"), False, "")
                                Customer.mail_orderconfirmaddress = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_orderconfirmaddress"), False, "")
                                Customer.mail_dldaddress = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_dldaddress"), False, "")
                                Customer.mail_ordername = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_ordername"), False, "")
                                Customer.mail_orderconfirmname = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_orderconfirmname"), False, "")
                                Customer.mail_dldname = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_dldname"), False, "")
                                Customer.mail_freigabe = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_freigabe"), False, "")
                                Customer.mail_aufmass = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_aufmass"), False, "")
                                Customer.OpeningHours = Helper_Convert.ConvertToString(reader_fmcpe1p("OpeningHours"), False, "")
                                Customer.deputy = Helper_Convert.ConvertToString(reader_fmcpe1p("deputy"), False, "")
                                Customer.mail_order_subject = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_order_subject"), False, "")
                                Customer.mail_order_body_text = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_order_body_text"), False, "")
                                Customer.mail_order_body_html = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_order_body_html"), False, "")
                                Customer.mail_order_subject = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_order_subject"), False, "")
                                Customer.mail_orderconfirm_body_text = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_orderconfirm_body_text"), False, "")
                                Customer.mail_orderconfirm_body_html = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_order_body_html"), False, "")
                                Customer.mail_dldexport_subject = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_dldexport_subject"), False, "")
                                Customer.mail_dldexport_body_text = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_dldexport_body_text"), False, "")
                                Customer.mail_dldexport_body_html = Helper_Convert.ConvertToString(reader_fmcpe1p("mail_dldexport_body_html"), False, "")
                            End While
                        End Using

                        query_fmcpe1p = "SELECT `KW`  FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? "
                        query_fmcpe1p = query_fmcpe1p & " GROUP BY `KW` "
                        query_fmcpe1p = query_fmcpe1p & " ORDER BY `KW` ASC "
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                ListKW.Add(Helper_Convert.ConvertToString(reader_fmcpe1p("KW"), False, ""))
                            End While
                        End Using
                        query_fmcpe1p = "SELECT `KW`  FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? "
                        query_fmcpe1p = query_fmcpe1p & " GROUP BY `KW` "
                        query_fmcpe1p = query_fmcpe1p & " ORDER BY `KW` ASC "
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                Dim NewKW As String = Helper_Convert.ConvertToString(reader_fmcpe1p("KW"), False, "")
                                If Not ListKW.Contains(NewKW) Then
                                    ListKW.Add(NewKW)
                                End If
                            End While
                        End Using


                    End If
                End Using

                Dim PdfSplitted As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SplitPdf"), False)
                If PdfSplitted Then
                    For Each CalWeek As String In ListKW
                        Dim PdfExportPaths As New clsStructures.PdfPaths
                        PdfExportPaths = HelperLocal.GetPdfExportFilenames(Order, CalWeek, CalWeek)

                        '!? WorkDescription einlesen
                        Order.work_description = ReadWorkDescription(Order.order_id, CalWeek)

                        Using document As PdfDocument = New PdfDocument(PdfExportPaths.TempFile)
                            document.Info.Title = "Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ") " & String.Join(" ", ListKW)
                            Using FormChangePassword As New frmChangePassword
                                document.Info.Author = FormChangePassword.CompanyInfo.companyname
                            End Using

                            document.Info.Creator = MainProgram.clsMain.LoggedOnUser.fullname
                            document.Info.Subject = "Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                            document.Info.Keywords = "Auftrag " & Order.order_id & "," & Order.best_nr & "." & Order.best_nr1 & "," & String.Join(" ", ListKW)
                            document.Info.CreationDate = Now
                            document.Language = "German"

                            Dim WeekNr As String = ""
                            Dim WeekStart As Date = Helper.GetWeekStartDate(CInt(Split(CalWeek, "-W")(1)), CInt(Split(CalWeek, "-W")(0)))
                            Dim WeekEnd As Date = WeekStart.AddDays(6)
                            Dim page As PdfPage = document.AddPage
                            page = HelperLocal.ComposePDFExport(document, page, Order, CalWeek, WeekStart, WeekEnd, SignatureFieldHeight)

                            document.Close()
                        End Using

                        CreationDate = Now

                        Dim CreateDirSignedPDF As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateDirSignedPDF"), False)
                        Dim NameDirSignedPDF As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "NameDirSignedPDF"), False, "")
                        If CreateDirSignedPDF AndAlso Not String.IsNullOrEmpty(NameDirSignedPDF) Then
                            If Not Directory.Exists(PdfExportPaths.PdfPath & "signiert\") Then
                                Directory.CreateDirectory(PdfExportPaths.PdfPath & "signiert\")
                            End If
                        End If

                        Dim Pattern As String = "*" & Mid(Path.GetFileName(PdfExportPaths.PdfFile), 11)
                        Call MoveOldFiles(PdfExportPaths, Pattern, CreationDate)

                        Call SaveMailPdfExport(PdfExportPaths, Order, Customer, SignatureFieldHeight)
                        Dim cbi As New ComboItem
                        'cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfFile)
                        If PdfExportPaths.TempSignedFile <> "" AndAlso File.Exists(PdfExportPaths.TempSignedFile) Then
                            cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfFile)
                            cbi.Tag = PdfExportPaths.TempSignedFile
                        Else
                            cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfFile)
                            cbi.Tag = PdfExportPaths.TempFile
                        End If
                        'cbi.Tag = PdfExportPaths.PdfFile
                        FormMDI_Export_PDF.Cbb_SelectPdf2Show.Items.Add(cbi)

                    Next

                Else
                    Dim PdfExportPaths As New clsStructures.PdfPaths
                    PdfExportPaths = HelperLocal.GetPdfExportFilenames(Order, ListKW(0), ListKW(ListKW.Count - 1))
                    Dim CreateDirSignedPDF As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateDirSignedPDF"), False)
                    Dim NameDirSignedPDF As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "NameDirSignedPDF"), False, "")
                    If CreateDirSignedPDF AndAlso Not String.IsNullOrEmpty(NameDirSignedPDF) Then
                        If Not Directory.Exists(PdfExportPaths.PdfPath & "signiert\") Then
                            Directory.CreateDirectory(PdfExportPaths.PdfPath & "signiert\")
                        End If
                    End If
                    Using document As PdfDocument = New PdfDocument(PdfExportPaths.TempFile)
                        document.Info.Title = "Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ") " & String.Join(" ", ListKW)
                        Using FormChangePassword As New frmChangePassword
                            document.Info.Author = FormChangePassword.CompanyInfo.companyname
                        End Using

                        document.Info.Creator = MainProgram.clsMain.LoggedOnUser.fullname
                        document.Info.Subject = "Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                        document.Info.Keywords = "Auftrag " & Order.order_id & "," & Order.best_nr & "." & Order.best_nr1 & "," & String.Join(" ", ListKW)
                        document.Info.CreationDate = Now
                        document.Language = "German"
                        For Each CalWeek As String In ListKW
                            Dim WeekNr As String = ""
                            '!? WorkDescription einlesen
                            Order.work_description = ReadWorkDescription(Order.order_id, CalWeek)
                            Dim WeekStart As Date = Helper.GetWeekStartDate(CInt(Split(CalWeek, "-W")(1)), CInt(Split(CalWeek, "-W")(0)))
                            Dim WeekEnd As Date = WeekStart.AddDays(6)
                            Dim page As PdfPage = document.AddPage
                            page = HelperLocal.ComposePDFExport(document, page, Order, CalWeek, WeekStart, WeekEnd, SignatureFieldHeight)
                        Next
                        document.Close()
                    End Using

                    CreationDate = Now
                    Dim Pattern As String = "*" & Mid(Path.GetFileName(PdfExportPaths.PdfFile), 11)
                    Call MoveOldFiles(PdfExportPaths, Pattern, CreationDate)

                    Call SaveMailPdfExport(PdfExportPaths, Order, Customer, SignatureFieldHeight)
                    Dim cbi As New ComboItem
                    cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfFile)
                    'cbi.Tag = PdfExportPaths.PdfFile
                    If PdfExportPaths.TempSignedFile <> "" AndAlso File.Exists(PdfExportPaths.TempSignedFile) Then
                        cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfPath)
                        cbi.Tag = PdfExportPaths.TempSignedFile
                    Else
                        cbi.Text = Path.GetFileNameWithoutExtension(PdfExportPaths.PdfPath)
                        cbi.Tag = PdfExportPaths.TempFile
                    End If
                    FormMDI_Export_PDF.Cbb_SelectPdf2Show.Items.Add(cbi)
                End If

                FormMDI_Export_PDF.Lbl_SelectPdf2Show.Visible = True
                FormMDI_Export_PDF.Cbb_SelectPdf2Show.Visible = True
                If FormMDI_Export_PDF.Cbb_SelectPdf2Show.Items.Count > 0 Then
                    FormMDI_Export_PDF.Cbb_SelectPdf2Show.SelectedIndex = 0
                End If
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub




    Private Shared Sub Cbb_SelectPdf2Show_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SelectPdf2Show.SelectedIndexChanged
        Dim cbi As New ComboItem
        Using FormMDI_Export_PDF As New frmMDI_Export_PDF
            cbi = CType(FormMDI_Export_PDF.Cbb_SelectPdf2Show.SelectedItem, ComboItem)
            Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(cbi.Tag.ToString)
            FormMDI_Export_PDF.PdfViewer1.Tag = pdfDocument
            FormMDI_Export_PDF.PdfViewer1.Renderer.Load(pdfDocument)

        End Using

    End Sub
    Private Sub SwBtn_SplitPdfExport_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_SplitPdfExport.ValueChanged
        If MainProgram.clsMain.StartupComplete Then
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SplitPdf", SwBtn_SplitPdfExport.Value)
        End If

    End Sub
    Private Shared Sub MoveOldFiles(ByVal PdfExportPaths As clsStructures.PdfPaths, ByVal Pattern As String, ByVal CreationDate As Date)
        Dim PdfArchivPath As String = Helper.ValPath(Helper.ValPath(PdfExportPaths.PdfPath, True) & "Versions\", True)
        Dim oDir As New System.IO.DirectoryInfo(PdfExportPaths.PdfPath)
        Dim oFiles As System.IO.FileInfo() = oDir.GetFiles(Pattern)

        Dim oFile As System.IO.FileInfo
        For Each oFile In oFiles
            If Not oFile.CreationTime = CreationDate Then
                Dim OldFile As String = oFile.FullName
                Dim NewFile As String = PdfArchivPath & Format(oFile.CreationTime, "yyyy-MM-dd HH-mm-ss") & " - " & oFile.Name
                NewFile = Helper.PreventDoubleFiles(NewFile)
                File.Move(OldFile, NewFile)

            End If
        Next

    End Sub
    Private Shared Function ReadWorkDescription(ByVal order_id As Integer, ByVal CalWeek As String) As String
        Dim query_fmcpe1p As String = ""
        Dim WorkDescription As String = ""
        '!? WorkDescription einlesen
        Using fmcpe1p As New clsDBconnect
            If fmcpe1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                query_fmcpe1p = "SELECT *  FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? AND "
                query_fmcpe1p = query_fmcpe1p & "`KW` LIKE ?KW? "
                query_fmcpe1p = query_fmcpe1p & ";"
                fmcpe1p.cmd.CommandText = query_fmcpe1p
                fmcpe1p.cmd.Parameters.Clear()
                fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                fmcpe1p.cmd.Parameters.AddWithValue("?KW?", CalWeek)
                'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                    While reader_fmcpe1p.Read()
                        WorkDescription = Helper_Convert.ConvertToString(reader_fmcpe1p("text"), False, "")
                    End While
                End Using
            End If
        End Using
        Return WorkDescription
    End Function
    Private Shared Sub SaveMailPdfExport(ByVal PdfExportPaths As clsStructures.PdfPaths,
                                        ByVal Order As clsLoadLists.OrderData,
                                        ByVal Customer As TimeShare_SearchOrders.SearchOrders.CustomerData,
                                        ByVal SignatureFieldHeight As Integer
                                        )

        Try
            Using FormChangePassword As New frmChangePassword
                Using FormMDI_Export_PDF As New frmMDI_Export_PDF
                    If File.Exists(PdfExportPaths.TempFile) Then
                        Dim DigitalSignatureFile As String = ""
                        Dim DoSignPdf As Boolean = False
                        DigitalSignatureFile = MainProgram.clsMain.LoggedOnUser.SignatureFile
                        DoSignPdf = MainProgram.clsMain.LoggedOnUser.isSignatureActive
                        If DoSignPdf AndAlso File.Exists(DigitalSignatureFile) Then
                            Dim SetPdfSignature As New frmSalesConfirmation.SetPdfSignatureDef
                            SetPdfSignature.Reason = "Auftrag"
                            SetPdfSignature.Location = FormChangePassword.CompanyInfo.city
                            SetPdfSignature.Rectangle_X = 130
                            SetPdfSignature.Rectangle_Y = 30
                            SetPdfSignature.Rectangle_W = 100
                            SetPdfSignature.Rectangle_H = SignatureFieldHeight

                            PdfExportPaths.TempFile1 = HelperLocal.SignWithThisCert(PdfExportPaths.TempFile, PdfExportPaths.TempSignedFile, DigitalSignatureFile, SetPdfSignature)
                            If Not String.IsNullOrEmpty(PdfExportPaths.TempFile1) Then
                                PdfExportPaths.TempFile = PdfExportPaths.TempFile1
                            End If
                        End If
                        If PdfExportPaths.PdfFile <> "" AndAlso File.Exists(PdfExportPaths.PdfFile) Then
                            Try
                                File.Delete(PdfExportPaths.PdfFile)
                            Catch ex As Exception
                                MessageBoxEx.Show(FormMDI_Export_PDF, "Es ist bereits ein signiertes PDF mit dem Namen " & Environment.NewLine & Environment.NewLine & PdfExportPaths.PdfFile & Environment.NewLine & Environment.NewLine & " vorhanden.", "PDF-Erstellung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Exit Sub
                            End Try
                        Else

                        End If
                        If Not IsNothing(PdfExportPaths.TempFile1) Then
                            If PdfExportPaths.TempFile1 <> "" Then
                                PdfExportPaths.TempFile = PdfExportPaths.TempFile1
                            Else
                                MessageBoxEx.Show(FormMDI_Export_PDF, "Sie haben die Erstellung der digitalen Signatur abgebrochen." & Environment.NewLine & "" & Environment.NewLine & "Das PDF wird jetzt ohne digitale Signatur erstellt.", "Signatur fehlgeschlagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            End If
                        End If
                        File.Copy(PdfExportPaths.TempFile, PdfExportPaths.PdfFile, True)

                        If PdfExportPaths.TempFile <> "" AndAlso File.Exists(PdfExportPaths.TempFile) Then
                            Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(PdfExportPaths.TempFile)
                            FormMDI_Export_PDF.PdfViewer1.Tag = pdfDocument
                            FormMDI_Export_PDF.PdfViewer1.Renderer.Load(pdfDocument)
                            FormMDI_Export_PDF.Btn_ShowPdfInNewForm.Tag = PdfExportPaths.TempFile
                            FormMDI_Export_PDF.Btn_OpenPdfExplorerPath.Tag = PdfExportPaths.PdfPath
                            FormMDI_Export_PDF.Btn_ShowPdfInNewForm.Enabled = True
                            FormMDI_Export_PDF.Btn_OpenPdfExplorerPath.Enabled = True
                            FormMDI_Export_PDF.Btn_PrintPdf.Enabled = True
                            FormMDI_Export_PDF.Btn_SendPdfAsEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)
                            FormMDI_Export_PDF.Btn_PdfFitBest.Enabled = True
                            FormMDI_Export_PDF.Btn_PdfFitHeight.Enabled = True
                            FormMDI_Export_PDF.Btn_PdfFitWidth.Enabled = True
                        End If
                        Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                        MailOrder.Filename = PdfExportPaths.PdfFile
                        MailOrder.order_id = Order.order_id
                        MailOrder.BestNr = Order.best_nr & "." & Order.best_nr1
                        MailOrder.DefaultMailAddressFrom = Customer.mail_orderaddress
                        MailOrder.DefaultMailAddressName = Customer.mail_ordername
                        FormMDI_Export_PDF.Btn_SendPdfAsEmail.Tag = MailOrder
                    Else

                    End If
                End Using
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

End Class