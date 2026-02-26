Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports MySql.Data.MySqlClient
Imports PdfSharp
Imports PdfSharp.Drawing
Imports PdfSharp.Pdf
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Reporting
    Friend Structure ReportingListDef
        Friend best_nr As String
        Friend order_date As Date
        Friend order_id As Integer
        Friend cost_centre As String
        Friend material_currency As Double
        Friend hours_count As Double
        Friend hours_currency As Double
        Friend total_currency As Double
    End Structure

#Region "Properties"
    Private _blankPdf As String
    Public ReadOnly Property BlankPdf() As String
        Get
            Dim BlankPdfFile As String = Helper.ValPath(Application.StartupPath, True) & "\blank.pdf"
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
    Private Sub frmMDI_Reporting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()

        End Using
    End Sub
    Private Sub frmMDI_Reporting_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

            Me.Opacity = 1
            HelperLocal.CloseWaitForm = True

        End Using
    End Sub
    Private Sub InitForm()
        Try
            Dim cbil As New List(Of ComboItem)
            For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In clsLoadLists.CustomerList(True)
                Dim cbi As New ComboItem
                cbi.Text = Customer.display_name
                cbi.Tag = Customer
                cbil.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_ReportingSelectCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_ReportingSelectCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_ReportingSelectCustomer, cbil)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_ReportingSelectCustomer)

            Cbb_ReportingSelectMonth.Enabled = False
            Cbb_ReportingSelectYear.Enabled = False
            Dti_ReportingDateFrom.Enabled = False
            Dti_ReportingDateTo.Enabled = False
            Iin_ReportingNumberFrom.Enabled = False
            Iin_ReportingNumberTo.Enabled = False
            If Cbb_ReportingSelectCustomer.Items.Count > 0 Then
                Cbb_ReportingSelectCustomer.SelectedIndex = 0
            End If
            Btn_Reporting_ShowPDF.Enabled = False
            Btn_Reporting_PrintPDF.Enabled = False
            Btn_Reporting_PdfFitBest.Enabled = False
            Btn_Reporting_PdfFitHeight.Enabled = False
            Btn_Reporting_PdfFitWidth.Enabled = False
            Btn_Reporting_PdfSendMail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)
            Btn_Reporting_OpenPDFPath.Enabled = False

            Helper_Invoke.Invoke_ProgressBarX_Value(ProgressBarX1, 0)
            Helper_Invoke.Invoke_ProgressBarX_Visible(ProgressBarX1, False)
            Helper_Invoke.Invoke_Control_Visible(Btn_CreateReporting, True)
            RBtnSelectReporting1.Checked = True
            Cbb_ReportingSelectYear.Text = Now.ToString("yyyy")
            Cbb_ReportingSelectMonth.Text = Now.ToString("MM")
            Dti_ReportingDateFrom.Value = Helper.GetFirstDayOfMonth(Now)
            Dti_ReportingDateTo.Value = Helper.GetLastDayOfMonth(Now)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Reporting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_Reporting, True)
        End Using
    End Sub

#End Region

    Private Sub Btn_Reporting_ShowPDF_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_ShowPDF.Click
        Using dlg_frmPdfViewer As New frmPdfViewer
            dlg_frmPdfViewer.PdfFileName = Btn_Reporting_ShowPDF.Tag.ToString
            dlg_frmPdfViewer.MailRecipientAddress = CType(Btn_Reporting_PdfSendMail.Tag, frmSalesConfirmation.MailOrderPdf)
            dlg_frmPdfViewer.ShowDialog(Me)
        End Using
    End Sub
    Private Sub Btn_Reporting_PrintPDF_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_PrintPDF.Click
        Try
            Dim pd As New PrintDocument
            Dim pdfd As PdfiumViewer.PdfDocument = CType(PdfViewer_Reporting.Tag, PdfiumViewer.PdfDocument)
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
    Private Sub Btn_Reporting_PdfFitBest_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_PdfFitBest.Click
        PdfViewer_Reporting.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfReportingInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitBest))
    End Sub
    Private Sub Btn_Reporting_PdfFitHeight_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_PdfFitHeight.Click
        PdfViewer_Reporting.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitHeight
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfReportingInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitHeight))
    End Sub
    Private Sub Btn_Reporting_PdfFitWidth_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_PdfFitWidth.Click
        PdfViewer_Reporting.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitWidth
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfReportingInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitWidth))
    End Sub
    Private Sub Btn_Reporting_PdfSendMail_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_PdfSendMail.Click
        Try
            Using dlg_frmDoubleInput As New frmDoubleInput
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder = CType(Btn_Reporting_PdfSendMail.Tag, frmSalesConfirmation.MailOrderPdf)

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

                    Dim Bodys As clsStructures.FilledMailBodys = HelperLocal.GetMailBodyCheck4Placeholder(MailOrder, "reporting")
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
    Private Sub Btn_Reporting_OpenPDFPAth_Click(sender As Object, e As EventArgs) Handles Btn_Reporting_OpenPDFPath.Click
        Process.Start("explorer.exe", Btn_Reporting_OpenPDFPath.Tag.ToString)
    End Sub
    Private Sub Cbb_ReportingSelectOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_ReportingSelectCustomer.SelectedIndexChanged
        Dim mindate As New Date
        Dim minorderid As Integer = 0
        Dim maxorderid As Integer = 0
        Dim StartDate As New Date
        Dim EndDate As New Date

        Try
            Cbb_ReportingSelectMonth.BeginUpdate()
            Cbb_ReportingSelectMonth.Items.Clear()
            For i As Integer = 1 To 12
                Cbb_ReportingSelectMonth.Items.Add(i.ToString("00"))
            Next
            Cbb_ReportingSelectMonth.EndUpdate()

            Dim query_fmstc1stc1p As String = ""
            Using fmstc1stc1p As New clsDBconnect
                If fmstc1stc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmstc1stc1p = "SELECT Min(`order_date`) AS mindate FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    query_fmstc1stc1p = query_fmstc1stc1p & "`customer_id` like ?customer_id? "
                    query_fmstc1stc1p = query_fmstc1stc1p & ";"
                    fmstc1stc1p.cmd.CommandText = query_fmstc1stc1p
                    fmstc1stc1p.cmd.Parameters.Clear()
                    Dim cbi As New ComboItem
                    cbi = CType(Cbb_ReportingSelectCustomer.SelectedItem, ComboItem)
                    Dim CbbTag As New TimeShare_SearchOrders.SearchOrders.CustomerData
                    CbbTag = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                    fmstc1stc1p.cmd.Parameters.AddWithValue("?customer_id?", CbbTag.customer_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmstc1stc1p))
                    mindate = Helper_Convert.ConvertToDate(fmstc1stc1p.cmd.ExecuteScalar, Nothing)

                    query_fmstc1stc1p = "SELECT Min(`order_id`) AS minorderid, Max(`order_id`) AS maxorderid FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    query_fmstc1stc1p = query_fmstc1stc1p & "`customer_id` like ?customer_id? "
                    query_fmstc1stc1p = query_fmstc1stc1p & ";"
                    fmstc1stc1p.cmd.CommandText = query_fmstc1stc1p
                    fmstc1stc1p.cmd.Parameters.Clear()
                    fmstc1stc1p.cmd.Parameters.AddWithValue("?customer_id?", CbbTag.customer_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmstc1stc1p))
                    Using reader_fmstc1stc1p As MySqlDataReader = fmstc1stc1p.cmd.ExecuteReader
                        While reader_fmstc1stc1p.Read()
                            Application.DoEvents()
                            minorderid = Helper_Convert.ConvertToInteger(reader_fmstc1stc1p("minorderid"), 0)
                            maxorderid = Helper_Convert.ConvertToInteger(reader_fmstc1stc1p("maxorderid"), 0)
                        End While
                    End Using
                End If
            End Using

            Cbb_ReportingSelectYear.BeginUpdate()
            Cbb_ReportingSelectYear.Items.Clear()
            If mindate > CDate("1900-01-01") Then
                StartDate = mindate
            Else
                StartDate = Now
            End If
            StartDate = CDate(Format(StartDate, "yyyy-MM-dd"))
            EndDate = CDate(Format(Now, "yyyy-MM-dd"))

            For i As Integer = CInt(Format(StartDate, "yyyy")) To CInt(Format(EndDate, "yyyy"))
                Cbb_ReportingSelectYear.Items.Add(i.ToString)
            Next
            Cbb_ReportingSelectYear.EndUpdate()


            Iin_ReportingNumberFrom.MinValue = minorderid
            Iin_ReportingNumberTo.MinValue = minorderid
            Iin_ReportingNumberFrom.MaxValue = maxorderid
            Iin_ReportingNumberTo.MaxValue = maxorderid
            Iin_ReportingNumberFrom.Value = minorderid
            Iin_ReportingNumberTo.Value = maxorderid

            Cbb_ReportingSelectMonth.Enabled = True
            Cbb_ReportingSelectYear.Enabled = True

            Dti_ReportingDateFrom.MinDate = StartDate
            Dti_ReportingDateFrom.MaxDate = EndDate
            Dti_ReportingDateTo.MinDate = StartDate
            Dti_ReportingDateTo.MaxDate = EndDate
            Dti_ReportingDateFrom.Value = StartDate
            Dti_ReportingDateTo.Value = EndDate

            Dti_ReportingDateFrom.Enabled = True
            Dti_ReportingDateTo.Enabled = True
            Iin_ReportingNumberFrom.Enabled = True
            Iin_ReportingNumberTo.Enabled = True

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Cbb_ReportingSelectYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_ReportingSelectYear.SelectedIndexChanged
        RBtnSelectReporting1.Checked = True
    End Sub
    Private Sub Cbb_ReportingSelectMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_ReportingSelectMonth.SelectedIndexChanged
        RBtnSelectReporting1.Checked = True
    End Sub
    Private Sub Dti_ReportingDateFrom_Click(sender As Object, e As EventArgs) Handles Dti_ReportingDateFrom.Click
        RBtnSelectReporting2.Checked = True
    End Sub
    Private Sub Dti_ReportingDateTo_Click(sender As Object, e As EventArgs) Handles Dti_ReportingDateTo.Click
        RBtnSelectReporting2.Checked = True
    End Sub
    Private Sub Iin_ReportingNumberFrom_ValueChanged(sender As Object, e As EventArgs) Handles Iin_ReportingNumberFrom.ValueChanged
        RBtnSelectReporting3.Checked = True
    End Sub
    Private Sub Iin_ReportingNumberTo_ValueChanged(sender As Object, e As EventArgs) Handles Iin_ReportingNumberTo.ValueChanged
        RBtnSelectReporting3.Checked = True
    End Sub
    Private Sub Btn_CreateReporting_Click(sender As Object, e As EventArgs) Handles Btn_CreateReporting.Click
        Dim ReportingList As New List(Of ReportingListDef)
        Btn_Reporting_ShowPDF.Enabled = False
        Btn_Reporting_PrintPDF.Enabled = False
        Btn_Reporting_PdfFitBest.Enabled = False
        Btn_Reporting_PdfFitHeight.Enabled = False
        Btn_Reporting_PdfFitWidth.Enabled = False
        Btn_Reporting_PdfSendMail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)
        Btn_Reporting_OpenPDFPath.Enabled = False
        Helper_Invoke.Invoke_Control_Visible(Btn_CreateReporting, False)
        Helper_Invoke.Invoke_ProgressBarX_Visible(ProgressBarX1, True)
        Helper_Invoke.Invoke_ProgressBarX_Minimum(ProgressBarX1, 0)
        Helper_Invoke.Invoke_ProgressBarX_Value(ProgressBarX1, 0)
        Helper_Invoke.Invoke_ProgressBarX_Text(ProgressBarX1, "Daten laden")
        Helper_Invoke.Invoke_ProgressBarX_TextVisible(ProgressBarX1, True)
        ReportingList = CreateReportingList()
        Helper_Invoke.Invoke_ProgressBarX_Text(ProgressBarX1, "PDF erstellen")
        Call CreateReportingPDF(ReportingList)
        Helper_Invoke.Invoke_ProgressBarX_Text(ProgressBarX1, "")
        Helper_Invoke.Invoke_ProgressBarX_TextVisible(ProgressBarX1, False)
        Helper_Invoke.Invoke_ProgressBarX_Value(ProgressBarX1, 0)
        Helper_Invoke.Invoke_ProgressBarX_Visible(ProgressBarX1, False)
        Helper_Invoke.Invoke_Control_Visible(Btn_CreateReporting, True)
        Btn_Reporting_ShowPDF.Enabled = True
        Btn_Reporting_PrintPDF.Enabled = True
        Btn_Reporting_PdfFitBest.Enabled = True
        Btn_Reporting_PdfFitHeight.Enabled = True
        Btn_Reporting_PdfFitWidth.Enabled = True
        Btn_Reporting_PdfSendMail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)
        Btn_Reporting_OpenPDFPath.Enabled = True
    End Sub

    Private Function CreateReportingList() As List(Of ReportingListDef)
        Dim query_fmbcrc1p As String = ""
        Dim query_fmbcrc2p As String = ""
        Dim s_orderdate As String = ""
        Dim s_orderdateFrom As String = ""
        Dim s_orderdateTo As String = ""
        Dim s_NumberFrom As Integer = 0
        Dim s_NumberTo As Integer = 0
        Dim ReportingList As New List(Of ReportingListDef)
        Dim OrderList As New List(Of clsStructures.ReportingOrderList)
        Dim total As Integer = 0
        Dim count As Integer = 0

        Try
            Dim cbi As New ComboItem
            cbi = CType(Cbb_ReportingSelectCustomer.SelectedItem, ComboItem)
            Dim CbbTag As New TimeShare_SearchOrders.SearchOrders.CustomerData
            CbbTag = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)

            If RBtnSelectReporting1.Checked Then
                s_orderdate = CStr(Cbb_ReportingSelectYear.Text) & "-" & CStr(Cbb_ReportingSelectMonth.Text) & "%"
            ElseIf RBtnSelectReporting2.Checked Then
                s_orderdateFrom = Format(Dti_ReportingDateFrom.Value, "yyyy-MM-dd")
                s_orderdateTo = Format(Dti_ReportingDateTo.Value, "yyyy-MM-dd")
            ElseIf RBtnSelectReporting3.Checked Then
                s_NumberFrom = Iin_ReportingNumberFrom.Value
                s_NumberTo = Iin_ReportingNumberTo.Value
            End If
            Using fmbcrc1p As New clsDBconnect
                Using fmbcrc2p As New clsDBconnect
                    If fmbcrc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso fmbcrc2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcrc1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query_fmbcrc1p = query_fmbcrc1p & "`customer_id` = ?customer_id? AND "
                        If RBtnSelectReporting1.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` LIKE ?s_orderdate? "
                        ElseIf RBtnSelectReporting2.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` >= ?s_orderdateFrom? AND "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` <= ?s_orderdateTo? "
                        ElseIf RBtnSelectReporting3.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` >= ?s_NumberFrom? AND "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` <= ?s_NumberTo? "
                        End If
                        query_fmbcrc1p = query_fmbcrc1p & ";"
                        fmbcrc1p.cmd.CommandText = query_fmbcrc1p
                        fmbcrc1p.cmd.Parameters.Clear()
                        fmbcrc1p.cmd.Parameters.AddWithValue("?customer_id?", CbbTag.customer_id)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdate?", s_orderdate)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdateFrom?", s_orderdateFrom)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdateTo?", s_orderdateTo)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_NumberFrom?", s_NumberFrom)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_NumberTo?", s_NumberTo)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc1p))
                        total = Helper_Convert.ConvertToInteger(fmbcrc1p.cmd.ExecuteScalar, 0)
                        Helper_Invoke.Invoke_ProgressBarX_Maximum(ProgressBarX1, total * 2)

                        query_fmbcrc1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query_fmbcrc1p = query_fmbcrc1p & "`customer_id` = ?customer_id? AND "
                        If RBtnSelectReporting1.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` LIKE ?s_orderdate? "
                        ElseIf RBtnSelectReporting2.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` >= ?s_orderdateFrom? AND "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_date` <= ?s_orderdateTo? "
                        ElseIf RBtnSelectReporting3.Checked Then
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` >= ?s_NumberFrom? AND "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` <= ?s_NumberTo? "
                        End If
                        query_fmbcrc1p = query_fmbcrc1p & "ORDER BY `best_nr` ASC "
                        query_fmbcrc1p = query_fmbcrc1p & ";"
                        fmbcrc1p.cmd.CommandText = query_fmbcrc1p
                        fmbcrc1p.cmd.Parameters.Clear()
                        fmbcrc1p.cmd.Parameters.AddWithValue("?customer_id?", CbbTag.customer_id)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdate?", s_orderdate)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdateFrom?", s_orderdateFrom)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_orderdateTo?", s_orderdateTo)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_NumberFrom?", s_NumberFrom)
                        fmbcrc1p.cmd.Parameters.AddWithValue("?s_NumberTo?", s_NumberTo)
                        Debug.Print(clsHelperDB.ParameterQuery(fmbcrc1p))
                        Using reader_fmbcrc1p As MySqlDataReader = fmbcrc1p.cmd.ExecuteReader
                            While reader_fmbcrc1p.Read()
                                Application.DoEvents()
                                count += 1
                                Helper_Invoke.Invoke_ProgressBarX_Value(ProgressBarX1, count)
                                Dim Order As New clsStructures.ReportingOrderList
                                Order.best_nr = Helper_Convert.ConvertToString(reader_fmbcrc1p("best_nr"), False, "") & "." & Helper_Convert.ConvertToString(reader_fmbcrc1p("best_nr1"), False, "")
                                Order.order_date = Helper_Convert.ConvertToDate(reader_fmbcrc1p("order_date"), Nothing)
                                Order.order_id = Helper_Convert.ConvertToInteger(reader_fmbcrc1p("order_id"), 0)
                                Order.cost_centre = Helper_Convert.ConvertToString(reader_fmbcrc1p("cost_centre"), False, "")
                                query_fmbcrc2p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                                query_fmbcrc2p = query_fmbcrc2p & "`order_id` = ?order_id? "
                                query_fmbcrc2p = query_fmbcrc2p & ";"
                                fmbcrc2p.cmd.CommandText = query_fmbcrc2p
                                fmbcrc2p.cmd.Parameters.Clear()
                                fmbcrc2p.cmd.Parameters.AddWithValue("?order_id?", Order.order_id)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc2p))
                                Order.countHours = Helper_Convert.ConvertToInteger(fmbcrc2p.cmd.ExecuteScalar, 0)
                                query_fmbcrc2p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                                query_fmbcrc2p = query_fmbcrc2p & "`order_id` = ?order_id? "
                                query_fmbcrc2p = query_fmbcrc2p & ";"
                                fmbcrc2p.cmd.CommandText = query_fmbcrc2p
                                fmbcrc2p.cmd.Parameters.Clear()
                                fmbcrc2p.cmd.Parameters.AddWithValue("?order_id?", Order.order_id)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc2p))
                                Order.countMaterial = Helper_Convert.ConvertToInteger(fmbcrc2p.cmd.ExecuteScalar, 0)
                                OrderList.Add(Order)
                            End While
                        End Using

                        For Each Order As clsStructures.ReportingOrderList In OrderList
                            Application.DoEvents()
                            count += 1
                            Helper_Invoke.Invoke_ProgressBarX_Value(ProgressBarX1, count)

                            Dim Reporting As New ReportingListDef
                            Reporting.best_nr = Order.best_nr
                            Reporting.order_date = Order.order_date
                            Reporting.order_id = Order.order_id
                            Reporting.cost_centre = Order.cost_centre

                            query_fmbcrc1p = "SELECT  SUM(`sel_menge` * `preis`) AS summe FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` = ?order_id? "
                            query_fmbcrc1p = query_fmbcrc1p & ";"
                            fmbcrc1p.cmd.CommandText = query_fmbcrc1p
                            fmbcrc1p.cmd.Parameters.Clear()
                            fmbcrc1p.cmd.Parameters.AddWithValue("?order_id?", Reporting.order_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc1p))
                            Reporting.material_currency = Helper_Convert.ConvertToDouble(fmbcrc1p.cmd.ExecuteScalar, 0)

                            query_fmbcrc1p = "SELECT SUM(`hour_total`) AS summe FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` = ?order_id? "
                            query_fmbcrc1p = query_fmbcrc1p & ";"
                            fmbcrc1p.cmd.CommandText = query_fmbcrc1p
                            fmbcrc1p.cmd.Parameters.Clear()
                            fmbcrc1p.cmd.Parameters.AddWithValue("?order_id?", Reporting.order_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc1p))
                            Reporting.hours_count = Helper_Convert.ConvertToDouble(fmbcrc1p.cmd.ExecuteScalar, 0)

                            query_fmbcrc1p = "SELECT SUM(`hour_total` * `price`) AS summe FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                            query_fmbcrc1p = query_fmbcrc1p & "`order_id` = ?order_id? "
                            query_fmbcrc1p = query_fmbcrc1p & ";"
                            fmbcrc1p.cmd.CommandText = query_fmbcrc1p
                            fmbcrc1p.cmd.Parameters.Clear()
                            fmbcrc1p.cmd.Parameters.AddWithValue("?order_id?", Reporting.order_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbcrc1p))
                            Reporting.hours_currency = Helper_Convert.ConvertToDouble(fmbcrc1p.cmd.ExecuteScalar, 0)
                            'Debug.Print(Reporting.hours_currency.ToString)
                            Reporting.total_currency = Reporting.material_currency + Reporting.hours_currency
                            ReportingList.Add(Reporting)
                        Next
                    End If
                End Using
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ReportingList
    End Function

    Private Sub CreateReportingPDF(ReportingList As List(Of ReportingListDef))
        If ReportingList.Count = 0 Then
            MessageBoxEx.Show(Me, "Mit dem aktuellen Filter stehen keine Daten zur Auswertung bereit.", "Auswertung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
        Using FormChangePassword As New frmChangePassword
            'Dim FontSize_1 As Double = 5
            'Dim FontSize_2 As Double = 6
            'Dim FontSize_3 As Double = 8
            'Dim FontSize_4 As Double = 10
            'Dim FontSize_5 As Double = 12
            'Dim FontSize_6 As Double = 14
            'Dim FontSize_7 As Double = 16
            'Dim FontSize_8 As Double = 20
            'Dim FontSize_9 As Double = 24
            'Dim FontBlock As XFont = New XFont("Verdana", FontSize_4, XFontStyleEx.Regular, PdfOptions)
            'Dim posx As Double = 0
            'Dim offx As Double = 0
            'Dim offy As Double = 0
            Dim posy As Double = 0
            Dim pageBorder As New frmSalesConfirmation.PdfPageBorders
            Dim page_top As Double = 0
            Dim page_right As Double = 0
            Dim page_bottom As Double = 0
            Dim page_left As Double = 0
            Dim Report_posx As New clsStructures.PdfPageReportingX
            Dim aktPage As Integer = 1
            Dim PagesTotal As Integer = 1
            Dim Logo As Image = FormChangePassword.CompanyInfo.CompanyLogo
            Dim gfx As XGraphics = Nothing
            Dim NewPage As New clsStructures.PdfReportingHeaderDef
            Dim Font1 As XFont = Nothing
            Dim Font2 As XFont = Nothing

            Dim pen_dot As XPen = New XPen(XColor.FromArgb(100, XColor.FromKnownColor(XKnownColor.Black)))
            pen_dot.DashStyle = XDashStyle.Dot
            Dim pen_line As XPen = New XPen(XColor.FromArgb(50, XColor.FromKnownColor(XKnownColor.Black)))
            pen_line.DashStyle = XDashStyle.Solid
            Dim pen_line_05 As XPen = New XPen(XColor.FromArgb(50, XColor.FromKnownColor(XKnownColor.Black)))
            pen_line_05.DashStyle = XDashStyle.Solid
            Dim pen_line_025 As XPen = New XPen(XColor.FromArgb(25, XColor.FromKnownColor(XKnownColor.Black)))
            pen_line_025.DashStyle = XDashStyle.Dot

            Try
                Dim Customer As String = Cbb_ReportingSelectCustomer.Text
                Dim Headline1 As String = ""
                Dim Headline2 As String = ""
                If RBtnSelectReporting1.Checked Then
                    Headline1 = "Monatsauswertung"
                    Headline2 = Customer & "(" & Helper.Number2MonthName(CInt(Cbb_ReportingSelectMonth.Text)) & " " & Cbb_ReportingSelectYear.Text & ")"
                ElseIf RBtnSelectReporting2.Checked Then
                    Headline1 = "Auswertung"
                    Headline2 = Customer & "(vom " & Dti_ReportingDateFrom.Value.ToString("dd.MM.yyyy") & " bis " & Dti_ReportingDateTo.Value.ToString("dd.MM.yyyy") & ")"
                ElseIf RBtnSelectReporting3.Checked Then
                    Headline1 = "Auswertung"
                    Headline2 = Customer & "(von " & Iin_ReportingNumberFrom.Value.ToString & " bis " & Iin_ReportingNumberTo.Value.ToString & ")"
                End If


                Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(BlankPdf)
                PdfViewer_Reporting.Tag = pdfDocument
                PdfViewer_Reporting.Renderer.Load(pdfDocument)
                PdfViewer_Reporting.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest

                Dim TempFileName As String = Helper.MD5StringHash("ProStruktura_PDF_Auswertung_" & Now.ToString) & ".pdf"
                Dim TempPath As String = HelperLocal.GetTempPath
                TempFileName = TempPath & TempFileName

                Dim PathSave As String = Helper.ValPath(Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_Auswertung"), False, ""), True)
                PathSave = Helper.ValPath(PathSave & Now.ToString("yyyy") & "\" & Now.ToString("MM") & "\" & Now.ToString("dd"), True)
                Dim SignedPDFfilename As String = PathSave & "Auswertung " & Now.ToString("yyyy-MM-dd") & " - " & Headline2 & ".pdf"
                Dim PageNr As Integer = 0
                Using document As PdfDocument = New PdfDocument(TempFileName)

                    document.Info.Title = Headline1 & " " & Headline2
                    document.Info.Author = FormChangePassword.CompanyInfo.companyname
                    document.Info.Creator = MainProgram.clsMain.LoggedOnUser.fullname
                    document.Info.Subject = Headline1 & " " & Headline2
                    document.Info.Keywords = Headline1 & " " & Headline2
                    document.Info.CreationDate = Now
                    document.Language = "German"

                    Dim totalall As Double = 0
                    Dim c As Integer = 0

                    For Each Reporting As ReportingListDef In ReportingList
                        Application.DoEvents()
                        c += 1
                        If posy = 0 OrElse posy > 780 Then
                            '!? neue Seite hinzufügen
                            NewPage = PdfNewPage(document)
                            PageNr += 1
                            gfx = NewPage.gfx
                            Report_posx = NewPage.Report_posx
                            pageBorder = NewPage.pageBorder
                            page_top = pageBorder.page_top
                            page_right = pageBorder.page_right
                            page_bottom = pageBorder.page_bottom
                            page_left = pageBorder.page_left
                            posy = pageBorder.page_top

                            '!? Kopfzeile
                            Font1 = New XFont("Verdana", 18, XFontStyleEx.Bold, PdfOptions)
                            Font2 = New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions)
                            posy = PrintPDFHeader(gfx, PdfOptions, posy, pageBorder, pen_line_025, pen_line_05, Report_posx, Logo, aktPage, PagesTotal, NewPage.page, Headline1, Headline2, Font1, Font2)
                            '!? Listenüberschrift
                            posy = 90
                            Font1 = New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions)
                            Font2 = New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions)
                            posy = PrintListHeader(gfx, PdfOptions, posy, pageBorder, pen_line_025, pen_line_05, Report_posx, Logo, aktPage, PagesTotal, NewPage.page, Font1, Font2)
                            '!? Liste
                            Font1 = New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions)
                            Font2 = New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions)

                        End If

                        posy = PrintListe(gfx, PdfOptions, posy, pageBorder, pen_line_025, pen_line_05, Report_posx, Logo, aktPage, PagesTotal, NewPage.page, Reporting, c, Font1, Font2)
                        totalall += Reporting.total_currency
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Seite " & CStr(PageNr), New XFont("Verdana", 9, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Report_posx.poRx09, page_top, eHorizontalAlignment.Right)
                    Next
                    Font1 = New XFont("Verdana", 9, XFontStyleEx.Bold, PdfOptions)
                    gfx.DrawLine(pen_line_025, Report_posx.poRx08 - 25, posy + 2, Report_posx.poRx09, posy + 2)
                    gfx.DrawLine(pen_line_025, Report_posx.poRx08 - 25, posy + 4, Report_posx.poRx09, posy + 4)
                    posy += 5
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Gesamtsumme in €:", Font1, XBrushes.Black, Report_posx.poRx08 - 25, posy + 1, eHorizontalAlignment.Right, 3)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, totalall.ToString("#,##0.00"), Font1, XBrushes.Black, Report_posx.poRx09, posy + 1, eHorizontalAlignment.Right, 3)

                    gfx.Dispose()

                    'PagesTotal = document.Pages.Count
                    'Dim pc As Integer = 0
                    'Dim h As Double = 60
                    'posy = pageBorder.page_top
                    'For Each page As PdfPage In document.Pages
                    '    pc += 1
                    '    Dim gfx1 As XGraphics = Nothing
                    '    gfx1 = XGraphics.FromPdfPage(page)
                    '    gfx1.MUH = PdfFontEncoding.Unicode
                    '    '!? Seitennummer
                    '    Call HelperLocal.PdfSharp_DrawString(gfx1, "Seite " & CStr(pc) & "/" & CStr(PagesTotal), New XFont("Verdana", 9, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Report_posx.poRx09, page_top, eHorizontalAlignment.Right)
                    '    gfx1.Dispose()
                    'Next

                    document.Close()
                End Using

                If SignedPDFfilename <> "" AndAlso File.Exists(SignedPDFfilename) AndAlso Not Helper.IsFileInUse(SignedPDFfilename) Then
                    File.Delete(SignedPDFfilename)
                End If
                If SignedPDFfilename <> "" AndAlso Not File.Exists(SignedPDFfilename) Then
                    File.Copy(TempFileName, SignedPDFfilename, True)
                End If


                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder.Filename = SignedPDFfilename
                MailOrder.order_id = 0
                MailOrder.BestNr = ""
                Dim mail_orderaddress As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientAddress"), False, "")
                Dim mail_ordername As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientName"), False, "")
                MailOrder.DefaultMailAddressFrom = mail_orderaddress
                MailOrder.DefaultMailAddressName = mail_ordername


                Btn_Reporting_PdfSendMail.Tag = MailOrder
                Btn_Reporting_ShowPDF.Tag = SignedPDFfilename
                Btn_Reporting_OpenPDFPath.Tag = PathSave
                pdfDocument = PdfiumViewer.PdfDocument.Load(SignedPDFfilename)
                PdfViewer_Reporting.Tag = pdfDocument
                PdfViewer_Reporting.Renderer.Load(pdfDocument)
                Dim zoom As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfReportingInitialZoom"), 0)
                PdfViewer_Reporting.ZoomMode = CType(zoom, PdfiumViewer.PdfViewerZoomMode)

            Catch ex As Exception
                Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
                If Helper.IsIDE() Then Stop
            End Try
        End Using

    End Sub
    Private Shared Function PdfNewPage(ByVal document As PdfDocument) As clsStructures.PdfReportingHeaderDef
        Dim Report_posx As New clsStructures.PdfPageReportingX
        Dim pageBorder As New frmSalesConfirmation.PdfPageBorders
        'Dim page_top As Double = 0
        'Dim page_right As Double = 0
        'Dim page_bottom As Double = 0
        'Dim page_left As Double = 0
        Dim page As PdfPage = document.AddPage
        page.Size = PageSize.A4
        page.Orientation = PageOrientation.Portrait
        Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
        'Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
        'Dim PdfXFont As XFont = New XFont("Verdana", 20, XFontStyleEx.Bold, PdfOptions)

        pageBorder.page_top = 30
        pageBorder.page_right = page.Width.Point - 30
        pageBorder.page_bottom = page.Height.Point - 30
        pageBorder.page_left = 30

        '? X-Positionen für Reporting festlegen
        Report_posx.poRx00 = pageBorder.page_left + 30  ' 
        Report_posx.poRx01 = Report_posx.poRx00 + 20   ' Pos.
        Report_posx.poRx02 = Report_posx.poRx01 + 60  ' Auftragsnr.
        Report_posx.poRx03 = Report_posx.poRx02 + 55  ' Best. Datum
        Report_posx.poRx04 = Report_posx.poRx03 + 95  ' Best. Nr.
        Report_posx.poRx05 = Report_posx.poRx04 + 60  ' Kostenstelle
        Report_posx.poRx06 = Report_posx.poRx05 + 55  ' Material in €
        Report_posx.poRx07 = Report_posx.poRx06 + 55  ' Regie in Std.
        Report_posx.poRx08 = Report_posx.poRx07 + 55  ' Regie in €
        Report_posx.poRx09 = pageBorder.page_right   '    Gesamt in €

        Dim RetVal As New clsStructures.PdfReportingHeaderDef
        RetVal.gfx = gfx
        RetVal.Report_posx = Report_posx
        RetVal.pageBorder = pageBorder
        RetVal.page = page
        Return RetVal
    End Function
    Private Function PrintPDFHeader(ByVal gfx As XGraphics,
                                    ByVal PdfOptions As XPdfFontOptions,
                                    ByVal posy As Double,
                                    ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                    ByVal pen_line_025 As XPen,
                                    ByVal pen_line_05 As XPen,
                                    ByVal Report_posx As clsStructures.PdfPageReportingX,
                                    ByVal Logo As Image,
                                    ByVal aktPage As Integer,
                                    ByVal PagesTotal As Integer,
                                    ByVal page As PdfPage,
                                    ByVal Headline1 As String,
                                    ByVal Headline2 As String,
                                    ByVal Font1 As XFont,
                                    ByVal Font2 As XFont) As Double
        Dim PrintSize As New XSize
        Dim offx As Double = 0
        Try
            '!? Koordinaten drucken
            'If Helper.IsIDE Then
            '    Call HelperLocal.Print_CoordinateGrid(gfx, pen_line_05, page)
            'End If

            posy = pageBorder.page_top
            '!? Logo
            Call HelperLocal.Print_Logo(gfx, PdfOptions, pen_line_05, Logo, 110, 65, pageBorder)
            '!? Überschrift
            offx = 110
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Headline1, Font1, XBrushes.Black, Report_posx.poRx00 + offx, posy, eHorizontalAlignment.Center, Report_posx.poRx09 - (Report_posx.poRx00 + offx))
            PrintSize = gfx.MeasureString(Headline1, New XFont("Verdana", 18, XFontStyleEx.Bold, PdfOptions))
            posy = posy + PrintSize.Height + 5
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Headline2, Font2, XBrushes.Black, Report_posx.poRx00 + offx, posy, eHorizontalAlignment.Center, Report_posx.poRx09 - (Report_posx.poRx00 + offx))

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        Return posy
    End Function
    Private Function PrintListHeader(ByVal gfx As XGraphics, ByVal PdfOptions As XPdfFontOptions, ByVal posy As Double, ByVal pageBorder As frmSalesConfirmation.PdfPageBorders, ByVal pen_line_025 As XPen, ByVal pen_line_05 As XPen, ByVal Report_posx As clsStructures.PdfPageReportingX, ByVal Logo As Image, ByVal aktPage As Integer, ByVal PagesTotal As Integer, ByVal page As PdfPage, ByVal Font1 As XFont, ByVal Font2 As XFont) As Double
        Dim PrintSize As New XSize
        Dim offx As Double = 0
        Try

            '!? Rahmen
            PrintSize = gfx.MeasureString("TestText", Font2)
            Call HelperLocal.PdfSharp_DrawFilledRectangle(gfx, PdfOptions, Report_posx.poRx00, posy, Report_posx.poRx09 - Report_posx.poRx00, PrintSize.Height + 3, 255, 244, 244, 244, True)
            gfx.DrawLine(pen_line_025, Report_posx.poRx01, posy, Report_posx.poRx01, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx02, posy, Report_posx.poRx02, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx03, posy, Report_posx.poRx03, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx04, posy, Report_posx.poRx04, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx05, posy, Report_posx.poRx05, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx06, posy, Report_posx.poRx06, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx07, posy, Report_posx.poRx07, posy + PrintSize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx08, posy, Report_posx.poRx08, posy + PrintSize.Height + 3)


            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Pos.", Font1, XBrushes.Black, Report_posx.poRx00, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx01 - Report_posx.poRx00)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftragsnr.", Font1, XBrushes.Black, Report_posx.poRx01, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx02 - Report_posx.poRx01)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Datum", Font1, XBrushes.Black, Report_posx.poRx02, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx03 - Report_posx.poRx02)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Nr.", Font1, XBrushes.Black, Report_posx.poRx03, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx04 - Report_posx.poRx03)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kostenstelle", Font1, XBrushes.Black, Report_posx.poRx04, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx05 - Report_posx.poRx04)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Material in €", Font1, XBrushes.Black, Report_posx.poRx05, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx06 - Report_posx.poRx05)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Regie in Std.", Font1, XBrushes.Black, Report_posx.poRx06, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx07 - Report_posx.poRx06)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Regie in €", Font1, XBrushes.Black, Report_posx.poRx07, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx08 - Report_posx.poRx07)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Gesamt in €", Font1, XBrushes.Black, Report_posx.poRx08, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx09 - Report_posx.poRx08)

            posy = posy + PrintSize.Height + 3
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        Return posy
    End Function
    Private Function PrintListe(ByVal gfx As XGraphics,
                                ByVal PdfOptions As XPdfFontOptions,
                                ByVal posy As Double,
                                ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                ByVal pen_line_025 As XPen,
                                ByVal pen_line_05 As XPen,
                                ByVal Report_posx As clsStructures.PdfPageReportingX,
                                ByVal Logo As Image,
                                ByVal aktPage As Integer,
                                ByVal PagesTotal As Integer,
                                ByVal page As PdfPage,
                                ByVal Reporting As ReportingListDef,
                                ByVal PosNr As Integer,
                                ByVal Font1 As XFont,
                                ByVal Font2 As XFont) As Double
        Dim Printsize As New XSize
        Dim offx As Double = 0
        Try
            '!? Rahmen
            Printsize = gfx.MeasureString("TestText", New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions))
            gfx.DrawLine(pen_line_025, Report_posx.poRx00, posy, Report_posx.poRx00, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx01, posy, Report_posx.poRx01, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx02, posy, Report_posx.poRx02, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx03, posy, Report_posx.poRx03, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx04, posy, Report_posx.poRx04, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx05, posy, Report_posx.poRx05, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx06, posy, Report_posx.poRx06, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx07, posy, Report_posx.poRx07, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx08, posy, Report_posx.poRx08, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx09, posy, Report_posx.poRx09, posy + Printsize.Height + 3)
            gfx.DrawLine(pen_line_025, Report_posx.poRx00, posy + Printsize.Height + 3, Report_posx.poRx09, posy + Printsize.Height + 3)


            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, PosNr.ToString, Font1, XBrushes.Black, Report_posx.poRx00, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx01 - Report_posx.poRx00)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.order_id.ToString, Font1, XBrushes.Black, Report_posx.poRx01, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx02 - Report_posx.poRx01)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.order_date.ToString("dd.MM.yyyy"), Font1, XBrushes.Black, Report_posx.poRx02, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx03 - Report_posx.poRx02)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.best_nr, Font1, XBrushes.Black, Report_posx.poRx03, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx04 - Report_posx.poRx03)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.cost_centre, Font1, XBrushes.Black, Report_posx.poRx04, posy + 1, eHorizontalAlignment.Center, Report_posx.poRx05 - Report_posx.poRx04)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.material_currency.ToString("#,##0.00"), Font1, XBrushes.Black, Report_posx.poRx06, posy + 1, eHorizontalAlignment.Right, 3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.hours_count.ToString("0.00"), Font1, XBrushes.Black, Report_posx.poRx07, posy + 1, eHorizontalAlignment.Right, 3)
            Debug.Print(Reporting.hours_currency.ToString("#,##0.00"))
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.hours_currency.ToString("#,##0.00"), Font1, XBrushes.Black, Report_posx.poRx08, posy + 1, eHorizontalAlignment.Right, 3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Reporting.total_currency.ToString("#,##0.00"), Font1, XBrushes.Black, Report_posx.poRx09, posy + 1, eHorizontalAlignment.Right, 3)

            posy = posy + Printsize.Height + 3
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        Return posy
    End Function

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub
End Class