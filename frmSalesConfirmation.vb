Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.Editors
'Imports iTextSharp.text.pdf
Imports log4net
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports PdfSharp
Imports PdfSharp.Drawing
Imports PdfSharp.Pdf
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmSalesConfirmation

    Private AktOrder As New clsLoadLists.OrderData
    Private order_id As Integer = 0
    Private OrderRegieList As New List(Of clsLoadLists.OrderDataRegie)
    Private OrderMaterialList As New List(Of clsLoadLists.OrderDataMaterial)
    Private customer_id As Integer = 0
    Private frmStartWait As New frmWait
    Friend Structure OrderConfirmMaterialDef
        Friend SumHours As Double
        Friend SumMaterial As Double
        Friend OrderConfirmMaterial As List(Of OrderConfirmMaterial)
    End Structure
    Friend Structure OrderConfirmMaterial
        Friend KW As String
        Friend sku_extern As String
        Friend sel_material As String
        Friend comment As String
        Friend employee_name As String
        Friend unit As String
        Friend sel_menge As Double
        Friend price As Double
        Friend TotalAmount As Double

    End Structure
    Friend Structure SetPdfSignatureDef
        Friend Reason As String
        Friend Location As String
        Friend Rectangle_X As Double
        Friend Rectangle_Y As Double
        Friend Rectangle_W As Double
        Friend Rectangle_H As Double
    End Structure
    Friend Structure MailOrderPdf
        Friend Filename As String
        Friend order_id As Integer
        Friend BestNr As String
        Friend DefaultMailAddressFrom As String
        Friend DefaultMailAddressName As String
    End Structure
    Friend Structure PdfPageBorders
        Friend page_top As Double
        Friend page_right As Double
        Friend page_bottom As Double
        Friend page_left As Double
    End Structure
    Friend Structure PdfPageConfirmOrderHeaderX
        Friend coHx00 As Double
        Friend coHx01 As Double
        Friend coHx02 As Double
        Friend coHx03 As Double
        Friend coHx04 As Double
        Friend coHx05 As Double
        Friend coHx06 As Double
        Friend coHx07 As Double
        Friend coHx08 As Double
        Friend coHx09 As Double
        Friend coHx10 As Double
        Friend coHx11 As Double
        Friend coHx12 As Double
        Friend coHx13 As Double
        Friend coHx14 As Double
        Friend coHx15 As Double
        Friend coHx16 As Double
        Friend coHx17 As Double
        Friend coHx18 As Double
        Friend coHx19 As Double
        Friend coHx20 As Double
    End Structure
    Friend Structure PdfPageConfirmOrderMaterialX
        Friend coMx00 As Double
        Friend coMx01 As Double
        Friend coMx02 As Double
        Friend coMx03 As Double
        Friend coMx04 As Double
        Friend coMx05 As Double
        Friend coMx06 As Double
        Friend coMx07 As Double
        Friend coMx08 As Double
        Friend coMx09 As Double
    End Structure

    Friend Structure CompanyInfoDef
        Friend id As Integer
        Friend companyname As String
        Friend street As String
        Friend postalcode As String
        Friend city As String
        Friend country As String
        Friend phone As String
        Friend mail As String
        Friend mailsignatureHtml As String
        Friend mailsignatureText As String
        Friend logoname As String
        Friend logosize As Integer
        Friend CompanyLogo As Image
    End Structure

    Friend Structure PdfHeaderDef
        Friend gfx As XGraphics
        Friend ConfirmOrderHeaderX As frmSalesConfirmation.PdfPageConfirmOrderHeaderX
        Friend ConfirmOrderMaterialX As frmSalesConfirmation.PdfPageConfirmOrderMaterialX
        Friend pageBorder As frmSalesConfirmation.PdfPageBorders
    End Structure


#Region "Properties"
    Private _defParentForm As Form
    Friend Property DefParentForm() As Form
        Get
            Return _defParentForm
        End Get
        Set(ByVal value As Form)
            _defParentForm = value
        End Set
    End Property
    Private _id As Integer
    Friend Property Id() As Integer
        Get
            Return _id
        End Get
        Set(ByVal value As Integer)
            _id = value
        End Set
    End Property
    Private _newOrderCustomer As TimeShare_SearchOrders.SearchOrders.CustomerData
    Friend Property NewOrderCustomer() As TimeShare_SearchOrders.SearchOrders.CustomerData
        Get
            Return _newOrderCustomer
        End Get
        Set(ByVal value As TimeShare_SearchOrders.SearchOrders.CustomerData)
            _newOrderCustomer = value
            TextBoxX10.Tag = _newOrderCustomer
        End Set
    End Property
    Private _OrderMaterial As OrderConfirmMaterialDef
    Friend Property OrderMaterial() As OrderConfirmMaterialDef
        Get
            Return _OrderMaterial
        End Get
        Set(ByVal value As OrderConfirmMaterialDef)
            _OrderMaterial = value
        End Set
    End Property

#End Region

    Friend Sub New()
        ' Dieser Aufruf ist für den Designer erforderlich.
        InitializeComponent()
        ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.
        Dim StartWaitThread As Thread = New Thread(AddressOf Task_StartWait)
        StartWaitThread.SetApartmentState(ApartmentState.STA)
        StartWaitThread.Start()
        Sti_CreatePDF.Enabled = False
    End Sub
    Friend Sub Task_StartWait()
        frmStartWait.DefParentForm = Me
        frmStartWait.StatusText = "Auftragsbestätigung erstellen"
        Application.Run(frmStartWait)
    End Sub
    Private Sub frmSalesConfirmation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim fscl1p_query As String = ""
        Try
            LblI_isSignature.Visible = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
            Helper.CenterFormOnParent(_defParentForm, Me, MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)

            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Btn_PdfMail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

            Using FormChangePassword As New frmChangePassword
                PictureBox_CompanyLogo.Image = FormChangePassword.CompanyInfo.CompanyLogo
            End Using


            Me.Enabled = False
            Me.Show()

            Using fscl1p As New clsDBconnect
                If fscl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    fscl1p_query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    fscl1p_query = fscl1p_query & "`id` = ?id? OR "
                    fscl1p_query = fscl1p_query & "`order_id` = ?id? "
                    fscl1p_query = fscl1p_query & ";"
                    fscl1p.cmd.CommandText = fscl1p_query
                    fscl1p.cmd.Parameters.Clear()
                    fscl1p.cmd.Parameters.AddWithValue("?id?", _id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fscl1p))
                    Using reader_fscl1p As MySqlDataReader = fscl1p.cmd.ExecuteReader
                        While reader_fscl1p.Read()
                            Application.DoEvents()
                            order_id = Helper_Convert.ConvertToInteger(reader_fscl1p("order_id"), 0)
                            customer_id = Helper_Convert.ConvertToInteger(reader_fscl1p("customer_id"), 0)
                        End While
                    End Using
                End If
            End Using

            OrderRegieList = clsLoadLists.LoadOrderRegieList(order_id)
            OrderMaterialList = clsLoadLists.LoadOrderMaterialList(order_id)

            AktOrder = clsLoadLists.LoadOrderData(order_id)
            Call PopulateFields(AktOrder)
            LabelX2.Tag = AktOrder

            Dim Materialliste As New OrderConfirmMaterialDef
            Dim OrderConfirmMaterial As New List(Of OrderConfirmMaterial)
            Materialliste.OrderConfirmMaterial = OrderConfirmMaterial

            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_OrderPositions)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_OrderPositions)
            Materialliste = AddRows2GridControl_SGC_WorkingHours(OrderRegieList, Materialliste)
            Materialliste = AddRows2GridControl_SGC_Material(OrderMaterialList, Materialliste)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_OrderPositions)
            Helper_Invoke.Invoke_SuperGridControl_AddSortCol(Sgc_OrderPositions, "GCol_Position", SortDirection.Ascending)
            Helper_Invoke.Invoke_SuperGridControl_AddSortCol(Sgc_OrderPositions, "GCol_Week", SortDirection.Ascending)

            Helper_Invoke.Invoke_Control_Text(TextBoxX21, Materialliste.SumHours.ToString("c", MainProgram.clsMain.De_culture))
            Helper_Invoke.Invoke_Control_Text(TextBoxX22, Materialliste.SumMaterial.ToString("c", MainProgram.clsMain.De_culture))
            Helper_Invoke.Invoke_Control_Text(TextBoxX23, (Materialliste.SumHours + Materialliste.SumMaterial).ToString("c", MainProgram.clsMain.De_culture))
            Helper_Invoke.Invoke_Form_Enabled(Me, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_Cancel, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_CreatePDF, True)
            frmStartWait.BeginInvoke(New Action(Sub() frmStartWait.Close()))

            OrderMaterial = Materialliste

            If MainProgram.clsMain.LoggedOnUser.isSignatureActive AndAlso File.Exists(MainProgram.clsMain.LoggedOnUser.SignatureFile) Then
                LblI_isSignature.Text = "PDF-Signatur ist aktiv für den Benutzer " & MainProgram.clsMain.LoggedOnUser.fullname & "."
                LblI_isSignature.SymbolColor = Color.Green
                LblI_isSignature.Symbol = ChrW(CInt("&Hf00c"))
            Else
                LblI_isSignature.Text = "PDF-Signatur ist inaktiv."
                LblI_isSignature.SymbolColor = Color.Red
                LblI_isSignature.Symbol = ChrW(CInt("&Hf00d"))
            End If
            LblI_isSignature.Visible = True

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmSalesConfirmation_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub
    Private Sub PopulateFields(ByVal AktuOrder As clsLoadLists.OrderData)
        Try
            Helper_Invoke.Invoke_Control_Tag(Lbl_Headline, AktuOrder)
            customer_id = AktuOrder.customer_id
            Helper_Invoke.Invoke_Control_Text(LabelX2, AktuOrder.order_id.ToString)
            Dim Result As New TimeShare_SearchOrders.SearchOrders.OfficeData
            Result = clsLoadLists.OfficeList.Find(Function(p1)
                                                      Return p1.office_id = AktuOrder.office_id
                                                  End Function)
            If Not IsNothing(Result) Then
                Helper_Invoke.Invoke_Control_Text(LabelX4, Result.name, AktuOrder)
            Else
                Helper_Invoke.Invoke_Control_Text(LabelX4, "")
            End If

            Helper_Invoke.Invoke_Control_Text(TextBoxX10, AktuOrder.customer_name, _newOrderCustomer)
            Helper_Invoke.Invoke_Control_Text(TextBoxX2, AktuOrder.purchaser)
            Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput1, CDate(AktuOrder.order_date))

            Helper_Invoke.Invoke_Control_Text(TextBoxX3, AktuOrder.site)
            Helper_Invoke.Invoke_Control_Text(TextBoxX4, AktuOrder.construction)
            Helper_Invoke.Invoke_Control_Text(TextBoxX5, AktuOrder.kontrakt_nr)
            Helper_Invoke.Invoke_Control_Text(TextBoxX6, AktuOrder.ger_order_nr)
            Helper_Invoke.Invoke_Control_Text(TextBoxX7, AktuOrder.best_nr)
            Helper_Invoke.Invoke_Control_Text(TextBoxX8, AktuOrder.best_nr1)

            Helper_Invoke.Invoke_Control_Text(TextBoxX1, AktuOrder.subproject)
            Helper_Invoke.Invoke_Control_Text(TextBoxX9, AktuOrder.cost_unit)
            Helper_Invoke.Invoke_Control_Text(TextBoxX11, AktuOrder.user)
            Helper_Invoke.Invoke_Control_Text(TextBoxX12, AktuOrder.cost_centre)
            Helper_Invoke.Invoke_Control_Text(TextBoxX13, AktuOrder.order_pos_nr)
            Helper_Invoke.Invoke_Control_Text(TextBoxX14, AktuOrder.build_height)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Length, AktuOrder.length)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Width, AktuOrder.width)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Height, AktuOrder.height)
            Helper_Invoke.Invoke_Control_Text(TextBoxX20, AktuOrder.work_description)

            Helper_Invoke.Invoke_Control_Text(TextBoxX18, AktuOrder.place)

            Helper_Invoke.Invoke_Control_Text(TextBoxX19, AktuOrder.project_nr)
            Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput2, CDate(AktuOrder.delivery_date))
            Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput3, CDate(AktuOrder.dismounting_date))
            Helper_Invoke.Invoke_ComboBoxEx_Text(ComboBoxEx1, AktuOrder.ger_approval)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Function AddRows2GridControl_SGC_WorkingHours(ByVal OrderRegieListOf As List(Of clsLoadLists.OrderDataRegie), ByVal Materialliste As OrderConfirmMaterialDef) As OrderConfirmMaterialDef
        Dim Total As Double = 0

        Try
            For Each OrderRegie As clsLoadLists.OrderDataRegie In OrderRegieListOf
                Dim BackColor1 As New Color
                Dim BackColor2 As New Color
                Dim Result As New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                 Return p1.group_id = OrderRegie.group_id
                                                             End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White

                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                If OrderRegie.isDldExportet Then
                    DldExportedSymbol = ChrW(&HF046)
                    DldExportedSymbolColor = Color.Red
                Else
                End If
                Dim NewRow As New GridRow
                Dim sel_menge As Double = OrderRegie.hour_total
                Dim ResultP As New clsLoadLists.MaterialListDef
                ResultP = clsLoadLists.MaterialList.Find(Function(p1)
                                                             Return p1.sku_extern = OrderRegie.DirectedHours_pos
                                                         End Function)
                Dim unit As String = ResultP.einheit
                Dim price As Double = ResultP.preis
                Dim TotalAmount As Double = sel_menge * price

                Total += TotalAmount

                Dim Material As New OrderConfirmMaterial
                Material.KW = OrderRegie.KW
                Material.sku_extern = OrderRegie.DirectedHours_pos
                Material.sel_material = OrderRegie.DirectedHours_bez
                Material.comment = OrderRegie.comment
                Material.employee_name = OrderRegie.employee_name
                Material.unit = unit
                Material.sel_menge = sel_menge
                Material.price = price
                Material.TotalAmount = TotalAmount
                Materialliste.OrderConfirmMaterial.Add(Material)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.DirectedHours_pos, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.DirectedHours_bez, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.comment, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.employee_name, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, unit, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, sel_menge.ToString("0.00", MainProgram.clsMain.De_culture), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, price.ToString("c", MainProgram.clsMain.De_culture), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, TotalAmount.ToString("c", MainProgram.clsMain.De_culture), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(Sgc_OrderPositions, NewRow)
                NewRow.Tag = OrderRegie
            Next
            Materialliste.SumHours = Total

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return Materialliste
    End Function
    Private Function AddRows2GridControl_SGC_Material(ByVal OrderMaterialList As List(Of clsLoadLists.OrderDataMaterial), ByVal Materialliste As OrderConfirmMaterialDef) As OrderConfirmMaterialDef
        Dim Total As Double = 0
        Try
            For Each OrderMaterialLoc As clsLoadLists.OrderDataMaterial In OrderMaterialList
                Dim BackColor1 As New Color
                Dim BackColor2 As New Color
                Dim Result As New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                 Return p1.group_id = OrderMaterialLoc.group_id
                                                             End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White
                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                If OrderMaterialLoc.isDldExportet Then
                    DldExportedSymbol = ChrW(&HF046)
                    DldExportedSymbolColor = Color.Red
                Else
                End If

                Dim NewRow As New GridRow
                Dim sel_menge As Double = OrderMaterialLoc.sel_menge
                Dim price As Double = OrderMaterialLoc.preis
                Dim TotalAmount As Double = sel_menge * price
                Dim Material As New OrderConfirmMaterial
                Total += TotalAmount

                Material.KW = OrderMaterialLoc.KW
                Material.sku_extern = OrderMaterialLoc.sku_extern
                Material.sel_material = OrderMaterialLoc.sel_material
                Material.comment = OrderMaterialLoc.beschreibung1
                Material.employee_name = OrderMaterialLoc.employee
                Material.unit = OrderMaterialLoc.einheit
                Material.sel_menge = sel_menge
                Material.price = price
                Material.TotalAmount = TotalAmount

                Materialliste.OrderConfirmMaterial.Add(Material)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.sku_extern, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.sel_material, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.beschreibung1, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.employee, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterialLoc.einheit, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, sel_menge.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, price.ToString("c", MainProgram.clsMain.De_culture), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, TotalAmount.ToString("c", MainProgram.clsMain.De_culture), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow.Tag = OrderMaterialLoc
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(Sgc_OrderPositions, NewRow)
            Next
            Materialliste.SumMaterial = Total
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return Materialliste
    End Function
    Private Sub BtnI_Cancel_Click(sender As Object, e As EventArgs) Handles BtnI_Cancel.Click
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Me.Close()
    End Sub
    Private Sub BtnI_CreatePDF_Click(sender As Object, e As EventArgs) Handles BtnI_CreatePDF.Click, Btn_CreatePDF.Click
        Dim Order As clsLoadLists.OrderData = New clsLoadLists.OrderData

        Try
            Order = CType(LabelX2.Tag, clsLoadLists.OrderData)
            Dim BlankPdf As String = Helper.ValPath(Application.StartupPath, True) & "\blank.pdf"
            If Not File.Exists(BlankPdf) Then
                Using document As PdfDocument = New PdfDocument(BlankPdf)
                    document.Info.Title = "Blank.pdf - do NOT delete!"
                    document.Info.Author = "Prostruktura"
                    document.Info.Creator = "Prostruktura"
                    document.Info.Subject = "Blank.pdf - do NOT delete!"
                    document.Info.Keywords = ""
                    document.Info.CreationDate = Now
                    document.Language = "German"

                    Dim page As PdfPage = document.AddPage
                    page.Size = PageSize.A4
                    page.Orientation = PageOrientation.Portrait
                    document.Close()
                    If Not File.Exists(BlankPdf) Then
                        MessageBox.Show("Error 25331 : Es konnte kein leeres PDF erstellt werden." & Environment.NewLine & "Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", "PDF erstellen", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Call ErrorHandling.HandleErrorCatch("Error 25331 : Es konnte kein leeres PDF erstellt werden. Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "", ErrorHandling.ErrorLogLevel.el_Error)
                        Exit Sub
                    End If
                End Using

            End If
            Dim pdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(BlankPdf)
            PdfViewer1.Tag = pdfDocument
            PdfViewer1.Renderer.Load(pdfDocument)
            PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest

            Dim TempFileName As String = "PSPDF" & Helper.MD5StringHash("ProStruktura_PDF_Auftragsbestätigung_" & Now.ToString) & ".pdf"
            Dim TempPath As String = HelperLocal.GetTempPath
            TempFileName = TempPath & TempFileName

            Dim PathSave As String = Helper.ValPath(Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_OrderConfirm"), False, ""), True)
            Dim CreatePathOrder As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathOrder"), False)
            If CreatePathOrder Then
                PathSave = Helper.ValPath(Helper.ValPath(PathSave, True) & order_id.ToString & "\", True)
            Else
                PathSave = Helper.ValPath(Helper.ValPath(PathSave, True) & Format(Now, "yyyy") & "\" & Format(Now, "MM") & "\" & Format(Now, "dd") & "\", True)
            End If

            Dim SignedPDFfilename As String = PathSave & Helper.CleanPathname("Auftragsbestätigung - " & Order.order_date.ToString("yyyy-MM-dd") & " - " & Order.best_nr & "." & Order.best_nr1 & "-" & Order.site & ".pdf")

            Call CreatePDF(TempFileName, Order, OrderMaterial)

            Dim DigitalSignatureFile As String = MainProgram.clsMain.LoggedOnUser.SignatureFile
            'Dim CertPassword As String = MainProgram.clsMain.LoggedOnUser.CertPassword
            Dim DoSignPdf As Boolean = MainProgram.clsMain.LoggedOnUser.isSignatureActive


            If DoSignPdf AndAlso File.Exists(DigitalSignatureFile) Then
                Dim SetPdfSignature As New frmSalesConfirmation.SetPdfSignatureDef
                SetPdfSignature.Reason = "Auftragsbestätigung"
                Using FormChangePassword As New frmChangePassword
                    SetPdfSignature.Location = FormChangePassword.CompanyInfo.city
                End Using

                SetPdfSignature.Rectangle_X = 30
                SetPdfSignature.Rectangle_Y = 30
                SetPdfSignature.Rectangle_W = 100
                SetPdfSignature.Rectangle_H = 20
                Dim SignedPdfTempFilename As String = TempFileName.Replace(".pdf", "_signed.pdf")
                TempFileName = HelperLocal.SignWithThisCert(TempFileName, SignedPdfTempFilename, DigitalSignatureFile, SetPdfSignature)
            End If
            If SignedPDFfilename <> "" AndAlso File.Exists(SignedPDFfilename) Then
                File.Delete(SignedPDFfilename)
            End If
            File.Copy(TempFileName, SignedPDFfilename, True)

            SuperTabControl1.Tabs("Sti_CreatePDF").Enabled = True
            pdfDocument = PdfiumViewer.PdfDocument.Load(TempFileName)
            PdfViewer1.Tag = pdfDocument
            PdfViewer1.Renderer.Load(pdfDocument)
            PdfViewer1.Text = "/" & PdfViewer1.Renderer.Document.PageCount.ToString
            Dim zoom As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderConfirmInitialZoom"), 0)
            PdfViewer1.ZoomMode = CType(zoom, PdfiumViewer.PdfViewerZoomMode)

            Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
            MailOrder.Filename = SignedPDFfilename
            MailOrder.order_id = Order.order_id
            MailOrder.BestNr = Order.best_nr & "." & Order.best_nr1

            Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData
            Dim query_bcpc1p As String = ""
            Using bcpc1p As New clsDBconnect
                If bcpc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_bcpc1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                    query_bcpc1p = query_bcpc1p & "`customer_id` LIKE ?customer_id? "
                    query_bcpc1p = query_bcpc1p & ";"
                    bcpc1p.cmd.CommandText = query_bcpc1p
                    bcpc1p.cmd.Parameters.Clear()
                    bcpc1p.cmd.Parameters.AddWithValue("?customer_id?", Order.customer_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(bcpc1p))
                    Using reader_bcpc1p As MySqlDataReader = bcpc1p.cmd.ExecuteReader
                        While reader_bcpc1p.Read()
                            Application.DoEvents()
                            Customer.mail_orderconfirmaddress = Helper_Convert.ConvertToString(reader_bcpc1p("mail_orderconfirmaddress"), False, "")
                            Customer.mail_orderconfirmname = Helper_Convert.ConvertToString(reader_bcpc1p("mail_orderconfirmname"), False, "")
                        End While
                    End Using
                End If
            End Using
            MailOrder.DefaultMailAddressFrom = Customer.mail_orderconfirmaddress
            MailOrder.DefaultMailAddressName = Customer.mail_orderconfirmname
            Btn_PdfMail.Tag = MailOrder

            Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
            Btn_OpenPdfExplorerPath.Tag = PathSave
            SuperTabControl1.SelectedTab = CType(SuperTabControl1.Tabs("Sti_CreatePDF"), SuperTabItem)
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Sub CreatePDF(ByVal TempFileName As String, ByVal Order As clsLoadLists.OrderData, ByVal OrderMaterial As OrderConfirmMaterialDef)
        Using FormChangePassword As New frmChangePassword
            Dim pageBorder As New frmSalesConfirmation.PdfPageBorders
            Dim page_top As Double = 0
            Dim page_right As Double = 0
            Dim page_bottom As Double = 0
            Dim page_left As Double = 0
            Dim Logo As Image = FormChangePassword.CompanyInfo.CompanyLogo
            Dim aktPage As Integer = 1
            Dim PagesTotal As Integer = 1
            Dim posy As Double = 0
            Dim sizeVal As New XSize
            Dim ConfirmOrderHeaderX As New PdfPageConfirmOrderHeaderX
            Dim ConfirmOrderMaterialX As New PdfPageConfirmOrderMaterialX
            Dim pen_line_05 As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 0.5)
            pen_line_05.DashStyle = XDashStyle.Solid

            Dim pen_line_025 As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 0.25)
            pen_line_025.DashStyle = XDashStyle.Dot

            Try
                Using document As PdfDocument = New PdfDocument(TempFileName)

                    document.Info.Title = "Auftragsbestätigung für Auftrags-Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                    document.Info.Author = FormChangePassword.CompanyInfo.companyname
                    document.Info.Creator = MainProgram.clsMain.LoggedOnUser.fullname
                    document.Info.Subject = "Auftragsbestätigung für Auftrags-Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                    document.Info.Keywords = "Auftragsbestätigung,Auftrag " & Order.order_id & "," & Order.best_nr & "." & Order.best_nr1
                    document.Info.CreationDate = Now
                    document.Language = "German"

                    Dim NewPage As New PdfHeaderDef
                    NewPage = PdfNewPage(document, ConfirmOrderHeaderX, ConfirmOrderMaterialX, pageBorder)
                    Dim gfx As XGraphics = NewPage.gfx
                    Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
                    ConfirmOrderHeaderX = NewPage.ConfirmOrderHeaderX
                    ConfirmOrderMaterialX = NewPage.ConfirmOrderMaterialX
                    pageBorder = NewPage.pageBorder
                    page_top = pageBorder.page_top
                    page_right = pageBorder.page_right
                    page_bottom = pageBorder.page_bottom
                    page_left = pageBorder.page_left
                    posy = pageBorder.page_top

                    '! PrintPDFHeader
                    posy = PrintPDFHeader(gfx, PdfOptions, posy, pageBorder, pen_line_025, pen_line_05, ConfirmOrderHeaderX, ConfirmOrderMaterialX, Logo, aktPage, PagesTotal)


                    Dim c As Integer = 0
                    Dim SortetList As New List(Of OrderConfirmMaterial)
                    SortetList = OrderMaterial.OrderConfirmMaterial
                    'SortetList.Sort(Function(x, y) x.KW.CompareTo(y.KW))
                    SortetList.Sort(Function(x, y) String.Compare(x.KW, y.KW, StringComparison.Ordinal))

                    For Each Material As OrderConfirmMaterial In SortetList 'OrderMaterial.OrderConfirmMaterial
                        posy += 30
                        c += 1
                        '!? HeadLine
                        If Helper.isEven(c) Then
                            Call HelperLocal.PdfSharp_DrawFilledRectangle(gfx, PdfOptions, ConfirmOrderMaterialX.coMx00, posy, ConfirmOrderMaterialX.coMx08 - ConfirmOrderMaterialX.coMx00, 30, 255, 244, 244, 244, False)
                        End If
                        gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx01, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))
                        gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy + 30), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 30))

                        gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx00, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx01, posy), New XPoint(ConfirmOrderMaterialX.coMx01, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx02, posy), New XPoint(ConfirmOrderMaterialX.coMx02, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx04, posy), New XPoint(ConfirmOrderMaterialX.coMx04, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx05, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx05, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx06, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx06, posy + 30))
                        gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx07, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx07, posy + 30))
                        gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx08, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 30))


                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, c.ToString, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx00, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx01 - ConfirmOrderMaterialX.coMx00, 30)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sku_extern, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.KW, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy + 15, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sel_material, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy, eHorizontalAlignment.Left, 3, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.comment, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy + 15, eHorizontalAlignment.Left, 3, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.employee_name, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy, eHorizontalAlignment.Left, 3, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.unit, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy + 15, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx05 - ConfirmOrderMaterialX.coMx04, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sel_menge.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx06, posy + 15, eHorizontalAlignment.Right, 2, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.price.ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07, posy + 15, eHorizontalAlignment.Right, 2, 15)
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.TotalAmount.ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy + 15, eHorizontalAlignment.Right, 2, 15)

                        If posy + 30 > pageBorder.page_bottom - 100 Then
                            'If posy >= 730 Then
                            gfx.Dispose()

                            Dim NewPage1 As New PdfHeaderDef
                            NewPage1 = PdfNewPage(document, ConfirmOrderHeaderX, ConfirmOrderMaterialX, pageBorder)
                            gfx = NewPage1.gfx
                            ConfirmOrderHeaderX = NewPage1.ConfirmOrderHeaderX
                            ConfirmOrderMaterialX = NewPage1.ConfirmOrderMaterialX
                            page_top = NewPage1.pageBorder.page_top
                            page_right = NewPage1.pageBorder.page_right
                            page_bottom = NewPage1.pageBorder.page_bottom
                            page_left = NewPage1.pageBorder.page_left
                            posy = pageBorder.page_top
                            posy = PrintPDFHeader(gfx, PdfOptions, posy, pageBorder, pen_line_025, pen_line_05, ConfirmOrderHeaderX, ConfirmOrderMaterialX, Logo, aktPage, PagesTotal)

                            'End If
                        End If
                    Next
                    posy += 30
                    Dim offx As Double = -30
                    '!? Summenfeld
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx05 + offx, posy + 30), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 30))
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx05 + offx, posy + 32), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 32))
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx05 + offx, posy + 47), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 47))
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx05 + offx, posy), New XPoint(ConfirmOrderMaterialX.coMx05 + offx, posy + 47))
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx07 + offx, posy), New XPoint(ConfirmOrderMaterialX.coMx07 + offx, posy + 47))
                    gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx08, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 47))

                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Summe Regie:", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07 + offx, posy, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, OrderMaterial.SumHours.ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Summe Material:", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07 + offx, posy + 15, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, OrderMaterial.SumMaterial.ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy + 15, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Gesamtsumme:", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07 + offx, posy + 30, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, (OrderMaterial.SumHours + OrderMaterial.SumMaterial).ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy + 30, eHorizontalAlignment.Right, 2, 15)

                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Alle in dieser Auftragsbestätigung genannten Preise sind Nettopreise.", New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy + 50, eHorizontalAlignment.Right, 2, 15)

                    '!? Unterschriftenfeld Auftraggeber
                    posy = pageBorder.page_bottom - 150
                    Dim posl As Integer = CInt(ConfirmOrderHeaderX.coHx05)
                    Dim posr As Integer = CInt(ConfirmOrderHeaderX.coHx11)
                    Dim posw As Integer = posr - posl
                    Dim rect As New XRect(posl, CInt(posy), posw, 100)
                    gfx.DrawRectangle(pen_line_05, rect)
                    gfx.DrawLine(pen_line_05, New XPoint(posl, posy + 20), New XPoint(posr, posy + 20))
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Unterschrift Auftraggeber:", New XFont("Verdana", 12, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posl, posy, eHorizontalAlignment.Center, posw, 20)



                    Dim sfp As New clsStructures.SignatureFieldPosition
                    sfp.x = ConfirmOrderMaterialX.coMx00
                    sfp.y = 20  'pageBorder.page_bottom - (50)
                    sfp.h = 40
                    sfp.w = 400
                    HelperLocal.SignatureFieldPos = sfp

                    gfx.Dispose()

                    PagesTotal = document.Pages.Count
                    LabelItem1.Text = "/" & PagesTotal
                    Dim pc As Integer = 0
                    Dim h As Double = 60
                    posy = pageBorder.page_top
                    For Each page As PdfPage In document.Pages
                        pc += 1
                        gfx = XGraphics.FromPdfPage(page)
                        '!? Seitennummer
                        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Seite " & CStr(pc) & "/" & CStr(PagesTotal), New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + h / 2, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx08 - ConfirmOrderHeaderX.coHx06, h / 2)
                    Next
                    document.Close()
                End Using

            Catch ex As Exception
                Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
                If Helper.IsIDE() Then Stop
            End Try
        End Using

    End Sub

    Private Sub CreatePDF_simple(ByVal TempFileName As String, ByVal Order As clsLoadLists.OrderData, ByVal OrderMaterial As OrderConfirmMaterialDef)
        Dim pageBorder As New frmSalesConfirmation.PdfPageBorders
        Dim page_top As Double = 0
        Dim page_right As Double = 0
        Dim page_bottom As Double = 0
        Dim page_left As Double = 0
        Dim ConfirmOrderHeaderX As New PdfPageConfirmOrderHeaderX
        Dim ConfirmOrderMaterialX As New PdfPageConfirmOrderMaterialX
        Dim pen_line As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 0.5)
        pen_line.DashStyle = XDashStyle.Solid
        Dim StringSize As New XSize

        Try
            Using document As PdfDocument = New PdfDocument(TempFileName)

                document.Info.Title = "Auftragsbestätigung für Auftrags-Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                Using FormChangePassword As New frmChangePassword
                    document.Info.Author = FormChangePassword.CompanyInfo.companyname
                End Using
                document.Info.Creator = MainProgram.clsMain.LoggedOnUser.fullname
                document.Info.Subject = "Auftragsbestätigung für Auftrags-Auftrag Nr. " & Order.order_id & " (" & Order.best_nr & "." & Order.best_nr1 & ")"
                document.Info.Keywords = "Auftragsbestätigung,Auftrag " & Order.order_id & "," & Order.best_nr & "." & Order.best_nr1
                document.Info.CreationDate = Now
                document.Language = "German"

                Dim page As PdfPage = document.AddPage
                page.Size = PageSize.A4

                page.Orientation = PageOrientation.Portrait
                Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
                Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)

                pageBorder.page_top = 30
                pageBorder.page_right = page.Width.Point - 30
                pageBorder.page_bottom = page.Height.Point - 30
                pageBorder.page_left = 30

                page_top = pageBorder.page_top
                page_right = pageBorder.page_right
                page_bottom = pageBorder.page_bottom
                page_left = pageBorder.page_left

#Region "X-Positionen"
                '? X-Positionen für Header festlegen
                Dim seg As Double = (pageBorder.page_right - pageBorder.page_left) / 10
                ConfirmOrderHeaderX.coHx00 = pageBorder.page_left
                ConfirmOrderHeaderX.coHx01 = ConfirmOrderHeaderX.coHx00 + seg
                ConfirmOrderHeaderX.coHx02 = ConfirmOrderHeaderX.coHx01 + seg
                ConfirmOrderHeaderX.coHx03 = ConfirmOrderHeaderX.coHx02 + seg
                ConfirmOrderHeaderX.coHx04 = ConfirmOrderHeaderX.coHx03 + seg
                ConfirmOrderHeaderX.coHx05 = ConfirmOrderHeaderX.coHx04 + seg
                ConfirmOrderHeaderX.coHx06 = ConfirmOrderHeaderX.coHx05 + seg
                ConfirmOrderHeaderX.coHx07 = ConfirmOrderHeaderX.coHx06 + seg
                ConfirmOrderHeaderX.coHx08 = ConfirmOrderHeaderX.coHx07 + (seg / 2)
                ConfirmOrderHeaderX.coHx09 = ConfirmOrderHeaderX.coHx07 + seg
                ConfirmOrderHeaderX.coHx10 = ConfirmOrderHeaderX.coHx09 + seg
                ConfirmOrderHeaderX.coHx11 = pageBorder.page_right

                '? X-Positionen für Material festlegen
                ConfirmOrderMaterialX.coMx00 = pageBorder.page_left
                ConfirmOrderMaterialX.coMx01 = ConfirmOrderMaterialX.coMx00 + 30
                ConfirmOrderMaterialX.coMx02 = ConfirmOrderMaterialX.coMx01 + 75
                ConfirmOrderMaterialX.coMx03 = ConfirmOrderMaterialX.coMx02 + 135
                ConfirmOrderMaterialX.coMx04 = ConfirmOrderMaterialX.coMx03 + 135
                ConfirmOrderMaterialX.coMx05 = ConfirmOrderMaterialX.coMx04 + 40
                ConfirmOrderMaterialX.coMx06 = ConfirmOrderMaterialX.coMx05 + 30
                ConfirmOrderMaterialX.coMx07 = ConfirmOrderMaterialX.coMx06 + 60
                ConfirmOrderMaterialX.coMx08 = pageBorder.page_right
#End Region

                '!? Koordinaten drucken
                'If Helper.IsIDE Then
                '    Call HelperLocal.Print_CoordinateGrid(gfx, pen_line, page)
                'End If
                Dim Logo As Image
                Using FormChangePassword As New frmChangePassword
                    Logo = FormChangePassword.CompanyInfo.CompanyLogo
                End Using

                Dim aktPage As Integer = 1
                Dim PagesTotal As Integer = 2

#Region "Header"
                Dim posy As Double = pageBorder.page_top

                '? Zeile 1
                Dim h As Double = 60
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + h), New XPoint(ConfirmOrderHeaderX.coHx11, posy + h))

                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx00, posy + h))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx08, posy), New XPoint(ConfirmOrderHeaderX.coHx08, posy + h))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy + h))

                Call HelperLocal.PdfSharp_DrawFilledRectangle(gfx, PdfOptions, ConfirmOrderHeaderX.coHx06, posy + h / 2, ConfirmOrderHeaderX.coHx08 - ConfirmOrderHeaderX.coHx06, h / 2, 255, 244, 244, 244, True)
                '!? Logo
                Call HelperLocal.Print_Logo(gfx, PdfOptions, pen_line, Logo, 110, 65, pageBorder)
                '!? Überschrift
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftrag", New XFont("Verdana", 24, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx02, h)
                '!? Seitennummer
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Seite " & CStr(aktPage) & "/" & CStr(PagesTotal), New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + h / 2, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx08 - ConfirmOrderHeaderX.coHx06, h / 2)
                '!? order_id
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nr.: " & AktOrder.order_id, New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 3)
                '!? Niederlassung
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Niederlassung", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy + 2 * h / 4, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 4)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.office, New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy + 3 * h / 4, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 4)

                posy = posy + h + 10

                '? Zeile 2
                h = 120
                '!? horizontale Linien
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 75), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 105), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 105))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 120), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 120))

                '!? Line 2-1
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx00, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx04, posy), New XPoint(ConfirmOrderHeaderX.coHx04, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx07, posy), New XPoint(ConfirmOrderHeaderX.coHx07, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 15))

                '!? Auftraggeber
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftraggeber:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy, eHorizontalAlignment.Left, 3, 15)
                StringSize = gfx.MeasureString("Auftraggeber:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.customer_name, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 2, eHorizontalAlignment.Left, StringSize.Width + 6)
                '!? Besteller
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Besteller:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy, eHorizontalAlignment.Left, 3, 15)
                StringSize = gfx.MeasureString("Besteller:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.purchaser, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy + 2, eHorizontalAlignment.Left, StringSize.Width + 6)
                '!? Best. Datum
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Datum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy, eHorizontalAlignment.Left, 3, 15)
                StringSize = gfx.MeasureString("Best. Datum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.order_date.ToString("dd.MM.yyyy"), New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + 2, eHorizontalAlignment.Left, StringSize.Width + 6)

                '!? Line 2-2
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx00, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx02, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx02, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx04, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx04, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx06, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx06, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx09, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx09, posy + 45))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy + 15), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 45))
                '!? Baustelle
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Baustelle:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx02 - ConfirmOrderHeaderX.coHx00, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.site, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 15 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx02 - ConfirmOrderHeaderX.coHx00, 15)
                '!? LP
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "LP:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx04 - ConfirmOrderHeaderX.coHx02, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.construction, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + 15 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx04 - ConfirmOrderHeaderX.coHx02, 15)
                '!? Kontrakt-Nr.
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kontrakt-Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx04, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.kontrakt_nr, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy + 15 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx04, 15)
                '!? Auftragsnummer
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftragsnummer:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx06, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.ger_order_nr, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 15 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx06, 15)
                '!? Best. Nr.
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx09, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.best_nr & "." & AktOrder.best_nr1, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 15 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx09, 15)

                '!? Line 2-3
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx00, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx01, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx01, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx02, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx02, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx03, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx03, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx04, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx04, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx05, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx05, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx06, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx06, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx07, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx07, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx09, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx09, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx10, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx10, posy + 75))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy + 45), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 75))
                '!? Teilprojekt
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Teilprojekt", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx01 - ConfirmOrderHeaderX.coHx00, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.subproject, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx01 - ConfirmOrderHeaderX.coHx00, 15)
                '!? Kostenträger
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kostenträger", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx01, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx02 - ConfirmOrderHeaderX.coHx01, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.cost_unit, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx01, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx02 - ConfirmOrderHeaderX.coHx01, 15)
                '!? Nutzer
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nutzer", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx03 - ConfirmOrderHeaderX.coHx02, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.user, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx03 - ConfirmOrderHeaderX.coHx02, 15)
                '!? 
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kostenstelle", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx03, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx04 - ConfirmOrderHeaderX.coHx03, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.cost_centre, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx03, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx04 - ConfirmOrderHeaderX.coHx03, 15)
                '!? Order Pos Nr.
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Order Pos Nr.", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx05 - ConfirmOrderHeaderX.coHx04, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.order_pos_nr, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx04, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx05 - ConfirmOrderHeaderX.coHx04, 15)
                '!? 
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx05, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx05, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx05, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx05, 15)
                '!? Aufstellhöhe
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Aufstellhöhe", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx07 - ConfirmOrderHeaderX.coHx06, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.build_height, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx07 - ConfirmOrderHeaderX.coHx06, 15)
                '!? Länge
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Länge", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx07, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.length.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx07, 15)
                '!? Breite
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Breite", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx10 - ConfirmOrderHeaderX.coHx09, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.width.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx10 - ConfirmOrderHeaderX.coHx09, 15)
                '!? Höhe
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Höhe", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx10, posy + 45, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx10, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.height.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx10, posy + 45 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx10, 15)

                '!? Line 2-4
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 75), New XPoint(ConfirmOrderHeaderX.coHx00, posy + 105))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx09, posy + 75), New XPoint(ConfirmOrderHeaderX.coHx09, posy + 105))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy + 75), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 105))
                '!? Ort / Equipment
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Ort / Equipment", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 75, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx00, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.place, New XFont("Verdana", 9, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 75 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx09 - ConfirmOrderHeaderX.coHx00, 15)
                '!? Projekt Nr.
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Projekt Nr.", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 75, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx09, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.project_nr, New XFont("Verdana", 9, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx09, posy + 75 + 15, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx09, 15)

                '!? Line 2-5
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx00, posy + 105), New XPoint(ConfirmOrderHeaderX.coHx00, posy + 120))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx03, posy + 105), New XPoint(ConfirmOrderHeaderX.coHx03, posy + 120))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx06, posy + 105), New XPoint(ConfirmOrderHeaderX.coHx06, posy + 120))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderHeaderX.coHx11, posy + 105), New XPoint(ConfirmOrderHeaderX.coHx11, posy + 120))
                '!? Leistungsdatum
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Leistungsdatum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 105, eHorizontalAlignment.Left, 3, 15)
                StringSize = gfx.MeasureString("Leistungsdatum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.delivery_date.ToString("dd.MM.yyyy"), New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx00, posy + 105 + 2, eHorizontalAlignment.Left, StringSize.Width + 6)
                '!? Freigabe durch
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Freigabe durch:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 105, eHorizontalAlignment.Left, 3, 15)
                StringSize = gfx.MeasureString("Freigabe durch:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.ger_approval, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + 105 + 2, eHorizontalAlignment.Left, StringSize.Width + 6)
#End Region
                posy = posy + h + 10

                '? Material Headline
                h = 120
                '!? horizontale Linien
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx00, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))

                '!? HeadLine
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx00, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx01, posy), New XPoint(ConfirmOrderMaterialX.coMx01, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx02, posy), New XPoint(ConfirmOrderMaterialX.coMx02, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx03, posy), New XPoint(ConfirmOrderMaterialX.coMx03, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx04, posy), New XPoint(ConfirmOrderMaterialX.coMx04, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx05, posy), New XPoint(ConfirmOrderMaterialX.coMx05, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx06, posy), New XPoint(ConfirmOrderMaterialX.coMx06, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx07, posy), New XPoint(ConfirmOrderMaterialX.coMx07, posy + 15))
                gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx08, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))

                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nr.", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx00, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx01 - ConfirmOrderMaterialX.coMx00, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Pos.", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Bezeichnung", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx03 - ConfirmOrderMaterialX.coMx02, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Beschreibung", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx03, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx04 - ConfirmOrderMaterialX.coMx03, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Einheit", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx05 - ConfirmOrderMaterialX.coMx04, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Menge", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx05, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx06 - ConfirmOrderMaterialX.coMx05, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "EP", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx06, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx07 - ConfirmOrderMaterialX.coMx06, 15)
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Summe", New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx08 - ConfirmOrderMaterialX.coMx07, 15)

                Dim c As Integer = 0
                For Each Material As OrderConfirmMaterial In OrderMaterial.OrderConfirmMaterial
                    posy = posy + 15
                    c += 1
                    '!? HeadLine
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx00, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx01, posy), New XPoint(ConfirmOrderMaterialX.coMx01, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx02, posy), New XPoint(ConfirmOrderMaterialX.coMx02, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx03, posy), New XPoint(ConfirmOrderMaterialX.coMx03, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx04, posy), New XPoint(ConfirmOrderMaterialX.coMx04, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx05, posy), New XPoint(ConfirmOrderMaterialX.coMx05, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx06, posy), New XPoint(ConfirmOrderMaterialX.coMx06, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx07, posy), New XPoint(ConfirmOrderMaterialX.coMx07, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx08, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))
                    gfx.DrawLine(pen_line, New XPoint(ConfirmOrderMaterialX.coMx00, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))

                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, c.ToString, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx00, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx01 - ConfirmOrderMaterialX.coMx00, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sku_extern, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sel_material, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx03 - ConfirmOrderMaterialX.coMx02, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.comment, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx03, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx04 - ConfirmOrderMaterialX.coMx03, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.unit, New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx05 - ConfirmOrderMaterialX.coMx04, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.sel_menge.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx06, posy, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.price.ToString("c", MainProgram.clsMain.De_culture), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07, posy, eHorizontalAlignment.Right, 2, 15)
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Material.TotalAmount.ToString("0.00"), New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy, eHorizontalAlignment.Right, 2, 15)

                Next

                document.Close()
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Friend Shared Function PdfNewPage(ByVal document As PdfDocument,
                                ByVal ConfirmOrderHeaderX As PdfPageConfirmOrderHeaderX,
                                ByVal ConfirmOrderMaterialX As PdfPageConfirmOrderMaterialX,
                                ByVal pageBorder As frmSalesConfirmation.PdfPageBorders
                               ) As PdfHeaderDef
        Dim page_top As Double = 0
        Dim page_right As Double = 0
        Dim page_bottom As Double = 0
        Dim page_left As Double = 0
        Dim page As PdfPage = document.AddPage
        page.Size = PageSize.A4

        page.Orientation = PageOrientation.Portrait
        Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
        Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)

        pageBorder.page_top = 30
        pageBorder.page_right = page.Width.Point - 30
        pageBorder.page_bottom = page.Height.Point - 30
        pageBorder.page_left = 30

        '? X-Positionen für Header festlegen
        Dim seg As Double = (pageBorder.page_right - pageBorder.page_left) / 10
        ConfirmOrderHeaderX.coHx00 = pageBorder.page_left
        ConfirmOrderHeaderX.coHx01 = ConfirmOrderHeaderX.coHx00 + seg
        ConfirmOrderHeaderX.coHx02 = ConfirmOrderHeaderX.coHx01 + seg
        ConfirmOrderHeaderX.coHx03 = ConfirmOrderHeaderX.coHx02 + seg
        ConfirmOrderHeaderX.coHx04 = ConfirmOrderHeaderX.coHx03 + seg
        ConfirmOrderHeaderX.coHx05 = ConfirmOrderHeaderX.coHx04 + seg
        ConfirmOrderHeaderX.coHx06 = ConfirmOrderHeaderX.coHx05 + seg
        ConfirmOrderHeaderX.coHx07 = ConfirmOrderHeaderX.coHx06 + seg
        ConfirmOrderHeaderX.coHx08 = ConfirmOrderHeaderX.coHx07 + (seg / 2)
        ConfirmOrderHeaderX.coHx09 = ConfirmOrderHeaderX.coHx07 + seg
        ConfirmOrderHeaderX.coHx10 = ConfirmOrderHeaderX.coHx09 + seg
        ConfirmOrderHeaderX.coHx11 = pageBorder.page_right

        '? X-Positionen für Material festlegen
        ConfirmOrderMaterialX.coMx00 = pageBorder.page_left
        ConfirmOrderMaterialX.coMx01 = ConfirmOrderMaterialX.coMx00 + 30
        ConfirmOrderMaterialX.coMx02 = ConfirmOrderMaterialX.coMx01 + 75
        ConfirmOrderMaterialX.coMx03 = ConfirmOrderMaterialX.coMx02 + 125
        ConfirmOrderMaterialX.coMx04 = ConfirmOrderMaterialX.coMx03 + 125
        ConfirmOrderMaterialX.coMx05 = ConfirmOrderMaterialX.coMx04 + 40
        ConfirmOrderMaterialX.coMx06 = ConfirmOrderMaterialX.coMx05 + 30
        ConfirmOrderMaterialX.coMx07 = ConfirmOrderMaterialX.coMx06 + 55
        ConfirmOrderMaterialX.coMx08 = pageBorder.page_right

        Dim RetVal As New PdfHeaderDef
        RetVal.gfx = gfx
        RetVal.ConfirmOrderHeaderX = ConfirmOrderHeaderX
        RetVal.ConfirmOrderMaterialX = ConfirmOrderMaterialX
        RetVal.pageBorder = pageBorder
        Return RetVal
    End Function
    Private Function PrintPDFHeader(ByVal gfx As XGraphics,
                                    ByVal PdfOptions As XPdfFontOptions,
                                    ByVal posy As Double,
                                    ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                    ByVal pen_line_025 As XPen,
                                    ByVal pen_line_05 As XPen,
                                    ByVal ConfirmOrderHeaderX As PdfPageConfirmOrderHeaderX,
                                    ByVal ConfirmOrderMaterialX As PdfPageConfirmOrderMaterialX,
                                    ByVal Logo As Image,
                                    ByVal aktPage As Integer,
                                    ByVal PagesTotal As Integer
                                    ) As Double
        Dim PdfXSize As New XSize
        Dim offy1 As Integer = 0
        Dim offy2 As Integer = 0
        Dim pen_line_09 As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 0.5)
        pen_line_09.DashStyle = XDashStyle.Dot

        Try
            '!? Koordinaten drucken
            'If Helper.IsIDE Then
            '    Call HelperLocal.Print_CoordinateGrid(gfx, pen_line_05, page)
            'End If

            '? Zeile 1
            Dim h As Double = 60
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + h), New XPoint(ConfirmOrderHeaderX.coHx11, posy + h))

            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy), New XPoint(ConfirmOrderHeaderX.coHx00, posy + h))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx08, posy), New XPoint(ConfirmOrderHeaderX.coHx08, posy + h))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy), New XPoint(ConfirmOrderHeaderX.coHx11, posy + h))

            Call HelperLocal.PdfSharp_DrawFilledRectangle(gfx, PdfOptions, ConfirmOrderHeaderX.coHx06, posy + h / 2, ConfirmOrderHeaderX.coHx08 - ConfirmOrderHeaderX.coHx06, h / 2, 255, 244, 244, 244, True)
            '!? Logo
            Call HelperLocal.Print_Logo(gfx, PdfOptions, pen_line_05, Logo, 110, 65, pageBorder)
            '!? Überschrift
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftrag", New XFont("Verdana", 24, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx06 - ConfirmOrderHeaderX.coHx02, h)
            ''!? Seitennummer
            'Call HelperLocal.PdfSharp_DrawString(gfx, "Seite " & CStr(aktPage) & "/" & CStr(PagesTotal), New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx06, posy + h / 2, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx08 - ConfirmOrderHeaderX.coHx06, h / 2)
            '!? order_id
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nr.: " & AktOrder.order_id, New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 3)
            '!? Niederlassung
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Niederlassung", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy + 2 * h / 4, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 4)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.office, New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx08, posy + 3 * h / 4, eHorizontalAlignment.Center, ConfirmOrderHeaderX.coHx11 - ConfirmOrderHeaderX.coHx08, h / 4)

            posy = posy + h + 10

            '? Zeile 2
            '! Line 2-1
            offy1 = 0
            offy2 = 15
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            '!? Auftraggeber
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftraggeber:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.customer_name, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, 15)

            '! Line 2-2
            offy1 = offy1 + 15
            offy2 = offy2 + 15
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))

            '!? Baustelle
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Baustelle:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.site, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, 15)

            '!? Line 2-3
            offy1 = offy1 + 15
            offy2 = offy2 + 15
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))

            '!? Besteller
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Besteller:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.purchaser, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, 15)
            '!? Best. Datum
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Datum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.order_date.ToString("dd.MM.yyyy"), New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Left, 3, 15)

            '!? Line 2-4a
            offy1 = offy1 + 15  ' 15
            offy2 = offy2 + 12  ' 45
            Dim offy3 As Integer = 10
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx02, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx02, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy2))
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx07, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx07, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            '!? Best. Nr.
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best. Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.best_nr & "." & AktOrder.best_nr1, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, offy3)
            '!? Projekt Nr.
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Projekt Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.project_nr, New XFont("Verdana", 9, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Left, 3, offy3)

            '!? Line 2-4b
            offy1 = offy1 + 12  ' 15
            offy2 = offy2 + 12  ' 45
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))  ' Waagrecht oben
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))  ' <<< Label LP
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx01, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx01, posy + offy2))  ' >>> Daten
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy2)) ' Label Auftragsnummer
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx07, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx07, posy + offy2))  ' >>> Daten
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))  ' 
            '!? LP
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "LP:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.construction, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, offy3)
            '!? Auftragsnummer
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "externe Auftrags-Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.ger_order_nr, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Left, 3, offy3)

            '!? Line 2-5
            offy1 = offy1 + 12   ' 45
            offy2 = offy2 + 12   ' 75
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx02, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx02, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy2))
            'gfx.DrawLine(pen_line_09, New XPoint(ConfirmOrderHeaderX.coHx08, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx08, posy + offy2))
            'gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx09, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx09, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            '!? Ort / Equipment
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Ort / Equipment:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.place, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, offy3)
            '!? Kontrakt-Nr.
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kontrakt-Nr.:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Right, 3, offy3)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.kontrakt_nr, New XFont("Verdana", 7, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Left, 3, offy3)


            '!? Line 2-6
            offy1 = offy1 + 12   ' 75
            offy2 = offy2 + 12   ' 90
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx05, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy1), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            '!? Leistungsdatum
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Leistungsdatum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            PdfXSize = gfx.MeasureString("Leistungsdatum:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.delivery_date.ToString("dd.MM.yyyy"), New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx02, posy + offy1, eHorizontalAlignment.Left, 3, 15)
            '!? Freigabe durch
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Freigabe durch:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Right, 3, 15)
            PdfXSize = gfx.MeasureString("Freigabe durch:", New XFont("Verdana", 8, XFontStyleEx.Regular, PdfOptions))
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, AktOrder.ger_approval, New XFont("Verdana", 8, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, ConfirmOrderHeaderX.coHx07, posy + offy1, eHorizontalAlignment.Left, 3, 15)

            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderHeaderX.coHx00, posy + offy2), New XPoint(ConfirmOrderHeaderX.coHx11, posy + offy2))
            h = offy2
            '? Material Headline
            posy = posy + h + 10
            h = 120
            '!? horizontale Linien
            Call HelperLocal.PdfSharp_DrawFilledRectangle(gfx, PdfOptions, ConfirmOrderMaterialX.coMx00, posy, ConfirmOrderMaterialX.coMx08 - ConfirmOrderMaterialX.coMx00, 30, 255, 234, 234, 234, False)

            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx01, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 15))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy + 30), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 30))

            '!? HeadLine
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx00, posy), New XPoint(ConfirmOrderMaterialX.coMx00, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx01, posy), New XPoint(ConfirmOrderMaterialX.coMx01, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx02, posy), New XPoint(ConfirmOrderMaterialX.coMx02, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx04, posy), New XPoint(ConfirmOrderMaterialX.coMx04, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx05, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx05, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx06, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx06, posy + 30))
            gfx.DrawLine(pen_line_025, New XPoint(ConfirmOrderMaterialX.coMx07, posy + 15), New XPoint(ConfirmOrderMaterialX.coMx07, posy + 30))
            gfx.DrawLine(pen_line_05, New XPoint(ConfirmOrderMaterialX.coMx08, posy), New XPoint(ConfirmOrderMaterialX.coMx08, posy + 30))


            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nr.", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx00, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx01 - ConfirmOrderMaterialX.coMx00, 30)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Pos.", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kal. Woche", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx01, posy + 15, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx02 - ConfirmOrderMaterialX.coMx01, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Bezeichnung", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy, eHorizontalAlignment.Left, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Beschreibung", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx02, posy + 15, eHorizontalAlignment.Left, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Mitarbeiter", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy, eHorizontalAlignment.Left, 3, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Einheit", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx04, posy + 15, eHorizontalAlignment.Center, ConfirmOrderMaterialX.coMx05 - ConfirmOrderMaterialX.coMx04, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Menge", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx06, posy + 15, eHorizontalAlignment.Right, 2, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Preis", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx07, posy + 15, eHorizontalAlignment.Right, 2, 15)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Summe", New XFont("Verdana", 7, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, ConfirmOrderMaterialX.coMx08, posy + 15, eHorizontalAlignment.Right, 2, 15)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        Return posy
    End Function
    Private Sub Btn_PdfFitWidth_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitWidth.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitWidth
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderConfirmInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitWidth))
    End Sub
    Private Sub Btn_PdfFitHeight_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitHeight.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitHeight
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderConfirmInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitHeight))
    End Sub
    Private Sub Btn_PdfFitBest_Click(sender As Object, e As EventArgs) Handles Btn_PdfFitBest.Click
        PdfViewer1.ZoomMode = PdfiumViewer.PdfViewerZoomMode.FitBest
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "PdfOrderConfirmInitialZoom", CInt(PdfiumViewer.PdfViewerZoomMode.FitBest))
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
    Private Sub Btn_PdfGoFastBackward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoFastBackward.Click
        PdfViewer1.Renderer.Page = 0
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfGoBackward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoBackward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Page - 1
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfGoForward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoForward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Page + 1
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub
    Private Sub Btn_PdfGoFastForward_Click(sender As Object, e As EventArgs) Handles Btn_PdfGoFastForward.Click
        PdfViewer1.Renderer.Page = PdfViewer1.Renderer.Document.PageCount
        Tb_PagePositionInDoc.Text = (PdfViewer1.Renderer.Page + 1).ToString
    End Sub

    Private Sub Btn_PdfExit_Click(sender As Object, e As EventArgs) Handles Btn_PdfMail.Click
        Try
            Using dlg_frmDoubleInput As New frmDoubleInput
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder = CType(Btn_PdfMail.Tag, frmSalesConfirmation.MailOrderPdf)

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

                    Dim Bodys As clsStructures.FilledMailBodys = HelperLocal.GetMailBodyCheck4Placeholder(MailOrder, "orderconfirm")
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
End Class