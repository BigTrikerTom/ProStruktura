Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error
Imports ADFScanner
Imports WIA
Imports PdfSharp.Drawing
Imports PdfSharp.Pdf

Friend Class frmMDI_OrderDocuments
#Region "Properties"
    Private _scannedDocName As String
    Private Property ScannedDocName() As String
        Get
            Return _scannedDocName
        End Get
        Set(ByVal value As String)
            _scannedDocName = value
        End Set
    End Property
    Private _scanTarget As String
    Private Property ScanTarget() As String
        Get
            Return _scanTarget
        End Get
        Set(ByVal value As String)
            _scanTarget = value
        End Set
    End Property

#End Region

#Region "Form"
    Private Sub frmMDI_OrderDocuments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using FormMain As New frmMain
                Me.Opacity = 0
                Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.WaitCursor)
                FormMain.RibbonPanel1.Enabled = False
                Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
                Me.WindowState = FormWindowState.Maximized
                ' ---------- Hintergund aller Labels setzen --------------------------------------------------
                Call Helper.SetCtrlBackground(Me, GetType(LabelX))
                Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
                '##             AddHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
                Me.Show()

            End Using

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_OrderDocuments_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim sd_OrderDocuments As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_OrderDocuments"), 0) 
        Try
            Using FormMain As New frmMain
                Call InitForm()
                If Helper.IsIDE Then
                    '##               Uctl_SearchOrder_OrderDocuments.PreSelect = frmMain.Test_best_nr
                End If
                FormMain.RibbonPanel1.Enabled = True
                EnableControls(False)

                Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.Default)

                HelperLocal.CloseWaitForm = True
                SplitContainer_OrderDocuments.SplitterDistance = sd_OrderDocuments
                Me.Opacity = 1

            End Using

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_OrderDocuments_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Dim OldTempFile As String = ""

        Try
            If Not IsNothing(PdfViewer1.Tag) Then
                OldTempFile = PdfViewer1.Tag.ToString
            End If
            If Not String.IsNullOrEmpty(OldTempFile) AndAlso File.Exists(OldTempFile) Then
                File.Delete(OldTempFile)
            End If
            Dim sd_OrderDocuments As Integer = SplitContainer_OrderDocuments.SplitterDistance - 6
            Helper.SelectWriteSettingsTo( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_OrderDocuments", sd_OrderDocuments)
            Dim sd_Preview As Integer = SplitContainer_Preview.SplitterDistance - 6
            Helper.SelectWriteSettingsTo( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_Preview", sd_Preview)
            '##         RemoveHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Using FormMain As New frmMain
                Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_OrderDocuments, True)
            End Using

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub
    Private Sub EnableControls(ByVal ValEnabled As Boolean)
        Dim Scanner As New ADFScan()
        Helper_Invoke.Invoke_Control_Enabled(Btn_Transfer2Db, ValEnabled                  )
        If Scanner.DeviceList.Count > 0 Then                 
            Helper_Invoke.Invoke_Control_Enabled(Btn_ScanDocumentDb, ValEnabled           )
            Helper_Invoke.Invoke_Control_Enabled(Btn_ScanDocumentFiles, ValEnabled        )
        Else                                                 
            Btn_ScanDocumentDb.Enabled = False               
            Btn_ScanDocumentFiles.Enabled = False            
        End If                                               
        Helper_Invoke.Invoke_Control_Enabled(Btn_DbAddNewFile, ValEnabled                 )
        Helper_Invoke.Invoke_Control_Enabled(Btn_RefreshSavedDocumentsDB, ValEnabled      )
        Helper_Invoke.Invoke_Control_Enabled(Btn_FilesAddNewFile, ValEnabled              )
        Helper_Invoke.Invoke_Control_Enabled(Btn_RefreshSavedDocumentsFiles, ValEnabled   )
        Helper_Invoke.Invoke_Control_Enabled(Btn_ShowPdfInNewForm, ValEnabled             )
        Helper_Invoke.Invoke_Control_Enabled(Btn_PrintPdf, ValEnabled                     )
        Helper_Invoke.Invoke_Control_Enabled(Btn_PdfFitBest, ValEnabled                   )
        Helper_Invoke.Invoke_Control_Enabled(Btn_PdfFitHeight, ValEnabled                 )
        Helper_Invoke.Invoke_Control_Enabled(Btn_PdfFitWidth, ValEnabled                  )
        Helper_Invoke.Invoke_Control_Enabled(Lview_SavedDocumentsDB, ValEnabled           )
        Helper_Invoke.Invoke_Control_Enabled(Lview_SavedDocumentsFiles, ValEnabled        )

    End Sub
    Private Sub InitForm()
        Try
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(formMain.Lbl_Info, "")
                '##            Helper_InvokeLocal.Invoke_Uctl_SearchOrder(Uctl_SearchOrder_OrderDocuments, "Dokumente", "laden", clsLoadLists.CustomerList(True), clsLoadLists.OrderList, clsstructures.CheckBoxUctlSearchOrder.Last30Orders)

                Call frmMain.WriteInfo(formMain.Lbl_Info, "Listen werden aufgebaut.")
                'Dropdown mit OfficeList füllen
                Dim cbil As New List(Of ComboItem)
                For Each Office As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                    Application.DoEvents()
                    Dim cbi As New ComboItem
                    cbi.Text = Office.name
                    cbi.Tag = Office
                    cbil.Add(cbi)
                Next
    '##             Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Uctl_SearchOrder_OrderDocuments.Cbb_EditOrderOffice)
    '##             Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Uctl_SearchOrder_OrderDocuments.Cbb_EditOrderOffice)
    '##             Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Uctl_SearchOrder_OrderDocuments.Cbb_EditOrderOffice, cbil)
    '##             Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Uctl_SearchOrder_OrderDocuments.Cbb_EditOrderOffice)
    '## 
    '##             Uctl_SearchOrder_OrderDocuments.Ii_LimitOrderCount.Value = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "ShowMaxOrders"), 0)
    '##             Uctl_SearchOrder_OrderDocuments.Tb_SearchFor.Focus()

                Call frmMain.WriteInfo(formMain.Lbl_Info, "")
            End Using


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
If Helper.IsIDE() Then Stop
        End Try
    End Sub

#End Region
#Region "Scanning"
    Private Sub ProcessScanning(ByVal Target As String)
        Dim DefaultScannerName As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Scanner", "DefaultScannerName"), False, "") 
        Dim selectedColor As ScanColor = ScanColor.Color
        Dim dpi As Integer = 200
        Dim Scanner As New ADFScan()

        Try
            If Not String.IsNullOrEmpty(DefaultScannerName) Then
                ScannedDocName = InputBox("Bitte geben Sie einen Titel für das einzuscannende Dokument ein:", "Datei einscannen")
                Dim DeviceList As New List(Of DeviceInfo)
                DeviceList = Scanner.DeviceList
                For Each Device As DeviceInfo In DeviceList
                    Dim deviceName As String = ""
                    For Each p As WIA.Property In Device.Properties
                        Application.DoEvents()
                        If p.Name = "Name" Then
                            deviceName = p.Value.ToString()
                            If DefaultScannerName = deviceName Then
                                Scanner.SetScannerByDeviceID = Device.DeviceID
                                ScanTarget = Target
                                AddHandler Scanner.Scanning, New EventHandler(Of WiaImageEventArgs)(AddressOf Scanner_Scanning)
                                AddHandler Scanner.ScanComplete, New EventHandler(AddressOf Scanner_ScanComplete)
                                Scanner.BeginScan(selectedColor, dpi)
                                RemoveHandler Scanner.Scanning, New EventHandler(Of WiaImageEventArgs)(AddressOf Scanner_Scanning)
                                RemoveHandler Scanner.ScanComplete, New EventHandler(AddressOf Scanner_ScanComplete)
                            End If
                        End If
                    Next
                Next
            Else
                MessageBoxEx.Show("Es wurde kein verwendbarer Scanner gefunden.", "Dokument scannen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Scanner_ScanComplete(ByVal sender As Object, ByVal e As EventArgs)
        'MessageBox.Show("Scan Complete")
    End Sub
    Private Sub Scanner_Scanning(ByVal sender As Object, ByVal e As WiaImageEventArgs)
        Dim filename As String = ScannedDocName
        Dim order_id As Integer = CInt(Btn_RefreshSavedDocumentsDB.Tag)
        Dim filename1 As String = Helper.ValPath(Path.GetTempPath) & filename & ".tif"
        Dim PdfPath As String = filename1.Replace("tif", "pdf")
        Dim ms As MemoryStream = New MemoryStream()

        Try
            e.ScannedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Tiff)
            convertToPDF(ms, PdfPath)
            File.Delete(filename1)

            If ScanTarget = "db" Then
                Dim ri As Integer = WritePdf2Db(PdfPath, order_id)
                If ri > 0 Then
                    Call Search4Documents_DB(CInt(Btn_RefreshSavedDocumentsDB.Tag))
                    For Each lvi As ListViewItem In Lview_SavedDocumentsDB.Items
                        Application.DoEvents()
                        If lvi.Text.ToUpper = Path.GetFileNameWithoutExtension(PdfPath).ToUpper Then
                            lvi.Selected = True
                        End If
                    Next
                End If
            Else
                Dim Path_PDF_Export As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export"), False, "") 
                Path_PDF_Export = Helper.ValPath(Path_PDF_Export) & CStr(Btn_RefreshSavedDocumentsDB.Tag)
                File.Move(PdfPath, Helper.ValPath(Path_PDF_Export) & Path.GetFileName(PdfPath))
                Call Search4Documents_Files(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
                For Each lvi As ListViewItem In Lview_SavedDocumentsFiles.Items
                    Application.DoEvents()
                    If lvi.Text.ToUpper = Path.GetFileNameWithoutExtension(PdfPath).ToUpper Then
                        lvi.Selected = True
                    End If
                Next
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Sub convertToPDF(ms As Stream, sPfad As String)
        Dim pdf As New PdfSharp.Pdf.PdfDocument
        Dim page As PdfSharp.Pdf.PdfPage = pdf.AddPage
        Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
        Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
        drawImage(gfx, PdfOptions, ms, 0, 0, 605, 850)
        pdf.Save(sPfad)
    End Sub
    Public Sub drawImage(ByVal gfx As XGraphics, 
                         ByVal PdfOptions As XPdfFontOptions, ByVal ms As Stream, ByVal x As Integer, ByVal y As Integer, ByVal imgwidth As Integer, ByVal imgheight As Integer)
        Dim image As XImage = XImage.FromStream(ms)
        gfx.DrawImage(image, x, y, imgwidth, imgheight)
    End Sub

#End Region
#Region "Methods"
    Private Sub Search4Documents_DB(ByVal order_id As Integer)
        Dim query_fmods4dd1p As String = ""

        Try
            Call EnableControls(False)
            Helper_Invoke.Invoke_ListViewEx_BeginUpdate(Lview_SavedDocumentsDB)
            Helper_Invoke.Invoke_ListViewEx_Items_Clear(Lview_SavedDocumentsDB)
            Using fmods4dd1p As New clsDBconnect
                If fmods4dd1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmods4dd1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_documents & "` WHERE "
                    query_fmods4dd1p = query_fmods4dd1p & "`order_id` = ?order_id? "
                    query_fmods4dd1p = query_fmods4dd1p & "ORDER BY `creation_date` DESC "
                    query_fmods4dd1p = query_fmods4dd1p & ";"
                    fmods4dd1p.cmd.CommandText = query_fmods4dd1p
                    fmods4dd1p.cmd.Parameters.Clear()
                    fmods4dd1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmods4dd1p))
                    Using reader_fmods4dd1p As MySqlDataReader = fmods4dd1p.cmd.ExecuteReader
                        While reader_fmods4dd1p.Read()
                            Application.DoEvents()
                            Dim id As Integer = Helper_Convert.ConvertToInteger(reader_fmods4dd1p("id"), 0) 
                            Dim shortname As String = Helper_Convert.ConvertToString(reader_fmods4dd1p("shortname"), False, "") 
                            Dim lvi As New ListViewItem
                            lvi.Text = shortname
                            lvi.Tag = id
                            Helper_Invoke.Invoke_ListViewEx_Items_Add(Lview_SavedDocumentsDB,lvi)
                        End While
                    End Using
                End If
            End Using
            Helper_Invoke.Invoke_ListViewEx_EndUpdate(Lview_SavedDocumentsDB)
            Call EnableControls(True)

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Search4Documents_Files(ByVal order_id As Integer)
        Try
            Call EnableControls(False)
            Helper_Invoke.Invoke_ListViewEx_BeginUpdate(Lview_SavedDocumentsFiles)
            Helper_Invoke.Invoke_ListViewEx_Items_Clear(Lview_SavedDocumentsFiles)
            Dim Path_PDF_Export As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export"), False, "") 
            Path_PDF_Export = Helper.ValPath(Path_PDF_Export) & CStr(order_id)
            Helper_Invoke.Invoke_Control_Tag (GrpP_DocumentPreview,order_id)
            If Directory.Exists(Path_PDF_Export) Then
                For Each FilePath As String In Directory.GetFiles(Path_PDF_Export, "*.pdf", SearchOption.AllDirectories)
                    Application.DoEvents()
                    Dim Filename As String = Path.GetFileNameWithoutExtension(FilePath)
                    Dim lvi As New ListViewItem
                    lvi.Text = Filename
                    lvi.Tag = FilePath
                    Helper_Invoke.Invoke_ListViewEx_Items_Add(Lview_SavedDocumentsFiles,lvi)
                Next
            End If
            Helper_Invoke.Invoke_ListViewEx_EndUpdate(Lview_SavedDocumentsFiles)
            Call EnableControls(True)
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Function WritePdf2Db(ByVal filename As String, ByVal order_id As Integer) As Integer
        Dim query_fmodbdanf1p As String = ""
        Dim data As Byte() = Nothing
        Dim ri As Integer = 0

        Try
            Using fmodbdanf1p As New clsDBconnect
                If fmodbdanf1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmodbdanf1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_documents & "` ("
                    query_fmodbdanf1p = query_fmodbdanf1p & "`id`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`order_id`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`format`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`filename`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`shortname`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`Beschreibung`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`source`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`creation_date`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`last_change_date`, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`document` "
                    query_fmodbdanf1p = query_fmodbdanf1p & ") VALUES ( "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?id?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?order_id?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?format?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?filename?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?shortname?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?Beschreibung?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?source?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?creation_date?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?last_change_date?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "?document? "
                    query_fmodbdanf1p = query_fmodbdanf1p & ") ON DUPLICATE KEY UPDATE "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`order_id` = ?order_id?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`format` = ?format?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`filename` = ?filename?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`shortname` = ?shortname?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`Beschreibung` = ?Beschreibung?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`source` = ?source?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`last_change_date` = ?last_change_date?, "
                    query_fmodbdanf1p = query_fmodbdanf1p & "`document` = ?document? "
                    query_fmodbdanf1p = query_fmodbdanf1p & ";"
                    fmodbdanf1p.cmd.CommandText = query_fmodbdanf1p
                    fmodbdanf1p.cmd.Parameters.Clear()
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?id?", DBNull.Value)
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?format?", Path.GetExtension(filename))
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?filename?", Path.GetFileName(filename))
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?shortname?", Path.GetFileNameWithoutExtension(filename))
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?Beschreibung?", "")
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?source?", "file")
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?creation_date?", Now)
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?last_change_date?", Now)
                    data = File.ReadAllBytes(filename)
                    fmodbdanf1p.cmd.Parameters.AddWithValue("?document?", data)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmodbdanf1p))
                    fmodbdanf1p.cmd.ExecuteNonQuery
                End If
            End Using

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
        Return ri
    End Function

#End Region

    Private Sub Lview_SavedDocumentsFiles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lview_SavedDocumentsFiles.SelectedIndexChanged
        Dim cbi As New ListViewItem

        Try
            Btn_Transfer2Db.Enabled = True
            If Lview_SavedDocumentsFiles.SelectedItems.Count > 0 Then
                For Each cbitmp As ListViewItem In Lview_SavedDocumentsFiles.SelectedItems
                    Application.DoEvents()
                    cbi = cbitmp
                    Exit For
                Next
                If String.IsNullOrEmpty(cbi.Tag.ToString) Then
                    Exit Sub
                End If
                Lbl_PdfTitle.Text = Path.GetFileNameWithoutExtension(cbi.Tag.ToString)
                Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(cbi.Tag.ToString)
                PdfViewer1.Tag = pdfDocument
                Btn_Transfer2Db.Tag = cbi.Tag.ToString
                PdfViewer1.Renderer.Load(pdfDocument)
            End If
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Lview_SavedDocumentsDB_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lview_SavedDocumentsDB.SelectedIndexChanged
        Dim cbi As New ListViewItem
        Dim query_fmodsic1p As String = ""
        Dim TempFile As String = Path.GetTempFileName
        Dim OldTempFile As String = ""

        Dim filename As String = ""
        Dim shortname As String = ""
        Dim format As String = ""
        Dim creation_date As New Date
        Dim last_change_date As New Date
        Dim data() As Byte = Nothing

        Try
            Btn_Transfer2Db.Enabled = False
            If Lview_SavedDocumentsDB.SelectedItems.Count > 0 Then
                If Not IsNothing(PdfViewer1.Tag) Then
                    OldTempFile = PdfViewer1.Tag.ToString
                End If
                If Not IsNothing(PdfViewer1.Document) Then
                    PdfViewer1.Document.Dispose()
                End If
                If Not IsNothing(PdfViewer1.Renderer.Document) Then
                    PdfViewer1.Renderer.Document.Dispose()
                End If
                For Each cbitmp As ListViewItem In Lview_SavedDocumentsDB.SelectedItems
                    Application.DoEvents()
                    cbi = cbitmp
                    Exit For
                Next
                Using fmodsic1p As New clsDBconnect
                    If fmodsic1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmodsic1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_documents & "` WHERE "
                        query_fmodsic1p = query_fmodsic1p & "`id` = ?id? "
                        query_fmodsic1p = query_fmodsic1p & ";"
                        fmodsic1p.cmd.CommandText = query_fmodsic1p
                        fmodsic1p.cmd.Parameters.Clear()
                        fmodsic1p.cmd.Parameters.AddWithValue("?id?", CInt(cbi.Tag))
                        'Debug.Print(clsHelperDB.ParameterQuery(fmodsic1p))
                        Using reader_fmodsic1p As MySqlDataReader = fmodsic1p.cmd.ExecuteReader
                            While reader_fmodsic1p.Read()
                                Application.DoEvents()
                                filename = Helper_Convert.ConvertToString(reader_fmodsic1p("filename"), False, "") 
                                shortname = Helper_Convert.ConvertToString(reader_fmodsic1p("shortname"), False, "") 
                                format = Helper_Convert.ConvertToString(reader_fmodsic1p("format"), False, "") 
                                creation_date = Helper_Convert.ConvertToDate(reader_fmodsic1p("format"), Nothing) 
                                last_change_date = Helper_Convert.ConvertToDate(reader_fmodsic1p("format"), Nothing) 
                                data = CType(reader_fmodsic1p.Item("document"), Byte())
                                If data.Length > 0 Then
                                    Using ms As New MemoryStream(data)
                                        Using file As New FileStream(TempFile, FileMode.Create, FileAccess.Write)
                                            ms.WriteTo(file)
                                        End Using
                                    End Using
                                End If
                            End While
                        End Using
                    End If
                End Using
                Lbl_PdfTitle.Text = shortname
                Dim pdfDocument As PdfiumViewer.PdfDocument = Nothing
                pdfDocument = PdfiumViewer.PdfDocument.Load(New MemoryStream(File.ReadAllBytes(TempFile)))
                Btn_Transfer2Db.Tag = TempFile
                'pdfDocument = PdfiumViewer.PdfDocument.Load(TempFile)
                PdfViewer1.Renderer.Load(pdfDocument)
                PdfViewer1.Tag = pdfDocument
                If Not String.IsNullOrEmpty(OldTempFile) AndAlso File.Exists(OldTempFile) Then
                    File.Delete(OldTempFile)
                End If

            End If
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub BtnOpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
        Try
            '? OrderDocuments
   '##         Uctl_SearchOrder_OrderDocuments.CircularProgress_IsRunning = True
   '##         Uctl_SearchOrder_OrderDocuments.CircularProgress_Visible = True
            If order_id <> 0 Then
                LabelX77.Text = "Alle Dokumente für den Auftrag " & order_id & "(" & best_nr & "." & best_nr1 & ")"
                Call Search4Documents_DB(order_id)
                Call Search4Documents_Files(order_id)
                Helper_Invoke.Invoke_Control_Tag (Btn_RefreshSavedDocumentsDB,order_id)
                Helper_Invoke.Invoke_Control_Tag (Btn_RefreshSavedDocumentsFiles,order_id)
            End If
   '##         Uctl_SearchOrder_OrderDocuments.CircularProgress_IsRunning = False
   '##         Uctl_SearchOrder_OrderDocuments.CircularProgress_Visible = False
            EnableControls(True)

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub Btn_RefreshSavedDocumentsDB_Click(sender As Object, e As EventArgs) Handles Btn_RefreshSavedDocumentsDB.Click
        Call Search4Documents_DB(CInt(Btn_RefreshSavedDocumentsDB.Tag))
    End Sub
    Private Sub Btn_RefreshSavedDocumentsFiles_Click(sender As Object, e As EventArgs) Handles Btn_RefreshSavedDocumentsFiles.Click
        Call Search4Documents_Files(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
    End Sub
    Private Sub Btn_PdfFitBest_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitBest.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
    End Sub
    Private Sub Btn_PdfFitHeight_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitHeight.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitHeight
    End Sub
    Private Sub Btn_PdfFitWidth_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitWidth.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitWidth
    End Sub
    Private Sub Btn_Transfer2Db_Click(sender As Object, e As EventArgs) Handles Btn_Transfer2Db.Click
        Dim query_fmodbt2db1p As String = ""
        Dim DocPath As String = Btn_Transfer2Db.Tag.ToString
        Dim data As Byte() = File.ReadAllBytes(DocPath)
        dim ri As Integer=0

        Try
            Using fmodbt2db1p As New clsDBconnect
                If fmodbt2db1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmodbt2db1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_documents & "` ("
                    query_fmodbt2db1p = query_fmodbt2db1p & "`id`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`order_id`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`format`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`filename`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`shortname`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`Beschreibung`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`source`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`creation_date`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`last_change_date`, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`document` "
                    query_fmodbt2db1p = query_fmodbt2db1p & ") VALUES ( "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?id?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?order_id?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?format?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?filename?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?shortname?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?Beschreibung?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?source?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?creation_date?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?last_change_date?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "?document? "
                    query_fmodbt2db1p = query_fmodbt2db1p & ") ON DUPLICATE KEY UPDATE "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`order_id` = ?order_id?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`format` = ?format?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`filename` = ?filename?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`shortname` = ?shortname?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`Beschreibung` = ?Beschreibung?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`source` = ?source?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`last_change_date` = ?last_change_date?, "
                    query_fmodbt2db1p = query_fmodbt2db1p & "`document` = ?document? "
                    query_fmodbt2db1p = query_fmodbt2db1p & ";"
                    fmodbt2db1p.cmd.CommandText = query_fmodbt2db1p
                    fmodbt2db1p.cmd.Parameters.Clear()
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?id?", DBNull.Value)
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?order_id?", CInt(GrpP_DocumentPreview.Tag))
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?format?", Path.GetExtension(DocPath))
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?filename?", Path.GetFileName(DocPath))
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?shortname?", Path.GetFileNameWithoutExtension(DocPath))
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?Beschreibung?", "")
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?source?", "file")
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?creation_date?", Now)
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?last_change_date?", Now)
                    fmodbt2db1p.cmd.Parameters.AddWithValue("?document?", data)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmodbt2db1p))
                    fmodbt2db1p.cmd.ExecuteNonQuery
                    If ri > 0 Then
                        Select Case MessageBox.Show("Soll die gerade eben in die Datenbank übertragene Datei aus dem Dateisystem gelöscht werden?" & Environment.NewLine & "" & Environment.NewLine & "Sie ist weiterhin über die Datenbank aufzurufen.", "Datei in Datenbank übertragen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                            Case DialogResult.Yes
                                If Not IsNothing(PdfViewer1.Document) Then
                                    PdfViewer1.Document.Dispose()
                                End If
                                If Not IsNothing(PdfViewer1.Renderer.Document) Then
                                    PdfViewer1.Renderer.Document.Dispose()
                                End If
                                File.Delete(DocPath)
                                Call Search4Documents_Files(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
                                Call Search4Documents_DB(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
                            Case DialogResult.No

                        End Select
                    End If
                End If
            End Using

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_ShowPdfInNewForm_Click(sender As Object, e As EventArgs) Handles Btn_ShowPdfInNewForm.Click
        Using dlg_frmPdfViewer As New frmPdfViewer
            Dim SelectPdf2Show As New List(Of ComboItem)
            Dim cbi As New ComboItem
            cbi.Text = ""
            cbi.Tag = Btn_Transfer2Db.Tag.ToString

            SelectPdf2Show.Add(cbi)
            dlg_frmPdfViewer.SelectPdf2ShowList = SelectPdf2Show
            dlg_frmPdfViewer.SelectPdf2ShowSelected = GrpP_DocumentPreview.Text
            dlg_frmPdfViewer.PdfFileName = Btn_Transfer2Db.Tag.ToString
            dlg_frmPdfViewer.MailRecipientAddress = Nothing
            dlg_frmPdfViewer.ShowDialog(Me)
        End Using
    End Sub
    Private Sub Btn_PrintPdf_Click(sender As Object, e As EventArgs) Handles Btn_PrintPdf.Click
        Try
            Dim pd As New PrintDocument
            Dim pdfd As PdfiumViewer.PdfDocument = CType(PdfViewer1.Tag, PdfiumViewer.PdfDocument)
            pd = pdfd.CreatePrintDocument
            Dim printer As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Printer"), False, "") 
            Dim paperTray As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "PaperTray"), False, "") 
            Dim paperSize As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Paper"), False, "") 
            For Each sPrinter As String In PrinterSettings.InstalledPrinters
                If sPrinter = printer Then
                    pd.PrinterSettings.PrinterName = sPrinter
                    Dim pTray As PaperSource
                    For Each pTray In pd.PrinterSettings.PaperSources
                        Application.DoEvents()
                        If pTray.SourceName = paperTray Then
                            pd.PrinterSettings.DefaultPageSettings.PaperSource = pTray
                        End If
                    Next
                    Dim pSize As PaperSize
                    For Each pSize In pd.PrinterSettings.PaperSizes
                        Application.DoEvents()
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
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_FilesAddNewFile_Click(sender As Object, e As EventArgs) Handles Btn_FilesAddNewFile.Click
        Dim Filename As String = ""
        OpenFileDialog1.Filter = "PDF Dateien (*.pdf)|*.pdf"
        OpenFileDialog1.Title = "PDF hinzufügen"
        OpenFileDialog1.FileName = ""
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            Filename = OpenFileDialog1.FileName
            Dim Path_PDF_Export As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export"), False, "") 
            Path_PDF_Export = Helper.ValPath(Path_PDF_Export) & CStr(Btn_RefreshSavedDocumentsFiles.Tag)
            File.Copy(Filename, Helper.ValPath(Path_PDF_Export) & Path.GetFileName(Filename))
            Call Search4Documents_Files(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
            For Each lvi As ListViewItem In Lview_SavedDocumentsFiles.Items
                Application.DoEvents()
                If lvi.Text.ToUpper = Path.GetFileNameWithoutExtension(Filename).ToUpper Then
                    lvi.Selected = True
                End If
            Next
        End If
    End Sub
    Private Sub Btn_DbAddNewFile_Click(sender As Object, e As EventArgs) Handles Btn_DbAddNewFile.Click
        Dim Filename As String = ""
        Dim order_id As Integer = CInt(Btn_RefreshSavedDocumentsFiles.Tag)

        Try
            OpenFileDialog1.Filter = "PDF Dateien (*.pdf)|*.pdf"
            OpenFileDialog1.Title = "PDF hinzufügen"
            OpenFileDialog1.FileName = ""
            If OpenFileDialog1.ShowDialog = DialogResult.OK Then
                Filename = OpenFileDialog1.FileName
                Dim ri As Integer = WritePdf2Db(Filename, order_id)
                If ri > 0 Then
                    Select Case MessageBox.Show("Soll die gerade eben in die Datenbank übertragene Datei aus dem Dateisystem gelöscht werden?" & Environment.NewLine & "" & Environment.NewLine & "Sie ist weiterhin über die Datenbank aufzurufen.", "Datei in Datenbank übertragen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                        Case DialogResult.Yes
                            If Not IsNothing(PdfViewer1.Document) Then
                                PdfViewer1.Document.Dispose()
                            End If
                            If Not IsNothing(PdfViewer1.Renderer.Document) Then
                                PdfViewer1.Renderer.Document.Dispose()
                            End If
                            File.Delete(Filename)
                            Call Search4Documents_Files(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
                            Call Search4Documents_DB(CInt(Btn_RefreshSavedDocumentsFiles.Tag))
                        Case DialogResult.No

                    End Select
                End If
                Call Search4Documents_DB(CInt(Btn_RefreshSavedDocumentsDB.Tag))
                For Each lvi As ListViewItem In Lview_SavedDocumentsDB.Items
                    Application.DoEvents()
                    If lvi.Text.ToUpper = Path.GetFileNameWithoutExtension(Filename).ToUpper Then
                        lvi.Selected = True
                    End If
                Next
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_ScanDocumentDb_Click(sender As Object, e As EventArgs) Handles Btn_ScanDocumentDb.Click
        Btn_ScanDocumentDb.Enabled = False
        Call ProcessScanning("db")
        Btn_ScanDocumentDb.Enabled = True
    End Sub
    Private Sub Btn_ScanDocumentFiles_Click(sender As Object, e As EventArgs) Handles Btn_ScanDocumentFiles.Click
        Btn_ScanDocumentFiles.Enabled = False
        Call ProcessScanning("file")
        Btn_ScanDocumentFiles.Enabled = True
    End Sub

End Class