'Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports MySql.Data.MySqlClient
Imports SpreadsheetLight
Imports DocumentFormat.OpenXml.Spreadsheet
Imports TimeShare_Helper
Imports TimeShare_Error
Imports TimeShare_SearchOrders
Imports DocumentFormat.OpenXml.Presentation


Friend Class frmMDI_Export_XLSX
#Region "Properties"
    'Private _linesTotal As Integer
    'Public Property LinesTotal() As Integer
    '    Get
    '        Return _linesTotal
    '    End Get
    '    Set(ByVal value As Integer)
    '        _linesTotal = value
    '    End Set
    'End Property
    'Private _printedLineCount As Integer
    'Public Property PrintedLineCount() As Integer
    '    Get
    '        Return _printedLineCount
    '    End Get
    '    Set(ByVal value As Integer)
    '        _printedLineCount = value
    '    End Set
    'End Property
    'Private _pageNumber As Integer
    'Public Property PageNumber() As Integer
    '    Get
    '        Return _pageNumber
    '    End Get
    '    Set(ByVal value As Integer)
    '        _pageNumber = value
    '    End Set
    'End Property
    Private Shared _customerDataList As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
    Private Shared Property CustomerDataList() As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Get
            '_customerDataList = clsLoadLists.LoadCustomerList(_customerDataList)
            Return _customerDataList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData))
            _customerDataList = value
        End Set
    End Property
    Private Shared _orderDataList As New List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
    Private Shared Property OrderDataList() As List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
        Get
            '_orderDataList = clsLoadLists.LoadOrderList(_orderDataList)
            Return _orderDataList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.OrderData))
            _orderDataList = value
        End Set
    End Property
    Private Shared _officeDataList As New List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
    Private Shared Property OfficeDataList() As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
        Get
            '_officeDataList = clsLoadLists.LoadOfficeList(_officeDataList)
            Return _officeDataList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData))
            _officeDataList = value
        End Set
    End Property

#End Region

#Region "Form"
    Private Sub frmMDI_Export_XLSX_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.Opacity = 0
            Using FormMain As New frmMain
                Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
                FormMain.RibbonPanel1.Enabled = False
            End Using
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            Dim sd As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_XLSXExport"), 0)
            SplitContainer_XLSXExport.SplitterDistance = sd
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_XLSX_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Using FormMain As New frmMain
                '##           AddHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick

                Call InitForm()

                If Helper.IsIDE Then
                    ' ##        Uctl_SearchOrder_XLSXExport.PreSelect = frmMain.Test_best_nr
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
    Private Shared Async Sub InitCustomerList()
        CustomerDataList = Await Task.Run(Function() clsLoadLists.CustomerList(True))
    End Sub
    Private Shared Async Sub InitOrderList()
        OrderDataList = Await Task.Run(Function() clsLoadLists.OrderList(True))
    End Sub
    Private Shared Async Sub InitOfficeList()
        OfficeDataList = Await Task.Run(Function() clsLoadLists.OfficeList(True))
    End Sub


    Private Sub InitForm()

        Try
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
                ' ##     Helper_InvokeLocal.Invoke_Uctl_SearchOrder(Uctl_SearchOrder_XLSXExport, "zu XLSX exportieren", "exportieren", clsLoadLists.CustomerList(True), clsLoadLists.OrderList, clsStructures.CheckBoxUctlSearchOrder.Last30Orders)
                SearchOrders1.CircularProgress1.IsRunning = True
                SearchOrders1.CircularProgress1.Visible = True
                SearchOrders1.CircularProgress1.BringToFront()


                'Tb_XLSX_Export.Text = ""
                Tb_XLSX_Export.ReadOnly = True
                Btn_Copy2Clipboard.Enabled = False
                Btn_XLSXOpenPath.Enabled = False
                Btn_XLSX_Print.Enabled = False
                Btn_XLSX_SendEmail.Enabled = False

                Btn_Copy2Clipboard.Visible = False
                Btn_XLSX_Print.Visible = False
                Btn_XLSX_SendEmail.Visible = False
                'Btn_XLSX_SendEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Listen werden aufgebaut.")
                'Dropdown mit OfficeList füllen

                Dim TaskList As New List(Of Task)
                TaskList.Add(Task.Run(Sub() InitCustomerList()))
                TaskList.Add(Task.Run(Sub() InitOrderList()))
                TaskList.Add(Task.Run(Sub() InitOfficeList()))
                Task.WaitAll(TaskList.ToArray)


                'Dim cbil_Office As New List(Of ComboItem)
                'Dim cbi As New ComboItem
                'For Each Office As TimeShare_SearchOrders.SearchOrders.OfficeData In OfficeDataList
                '    cbi = New ComboItem
                '    cbi.Text = Office.name
                '    cbi.Tag = Office
                '    cbil_Office.Add(cbi)
                'Next
                'Dim cbil_Customer As New List(Of ComboItem)
                'For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In CustomerDataList
                '    cbi = New ComboItem
                '    cbi.Text = Customer.firmenname
                '    cbi.Tag = Customer
                '    cbil_Customer.Add(cbi)
                'Next
                'Dim cbil_Order As New List(Of ComboItem)
                'For Each Order As TimeShare_SearchOrders.SearchOrders.OrderData In OrderDataList
                '    cbi = New ComboItem
                '    cbi.Text = Order.order_id.ToString
                '    cbi.Tag = Order
                '    cbil_Order.Add(cbi)
                'Next

                TimeShare_SearchOrders.SearchOrders.OfficeDataList = OfficeDataList
                TimeShare_SearchOrders.SearchOrders.CustomerDataList = CustomerDataList
                TimeShare_SearchOrders.SearchOrders.OrderDataList = OrderDataList

                'TimeShare_SearchOrders.SearchOrders.cbil_Office_List = cbil_Office
                'TimeShare_SearchOrders.SearchOrders.cbil_Customer_List = cbil_Customer
                'TimeShare_SearchOrders.SearchOrders.cbil_Order_List = cbil_Order
                Dim RecentListLengthVal As Integer = CInt(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "RecentListLength", Helper.VarTypeEnu.Type_Integer))


                ' ##     Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Uctl_SearchOrder_XLSXExport.Cbb_EditOrderOffice)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Uctl_SearchOrder_XLSXExport.Cbb_EditOrderOffice)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Uctl_SearchOrder_XLSXExport.Cbb_EditOrderOffice, cbil)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Uctl_SearchOrder_XLSXExport.Cbb_EditOrderOffice)
                ' ## 
                ' ##     Uctl_SearchOrder_XLSXExport.Ii_LimitOrderCount.Value = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "ShowMaxOrders"), 0)
                ' ##     Uctl_SearchOrder_XLSXExport.Tb_SearchFor.Focus()

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")

                SearchOrders1.CircularProgress1.IsRunning = False
                SearchOrders1.CircularProgress1.Visible = False

            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_XLSX_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Dim sd As Integer = SplitContainer_XLSXExport.SplitterDistance - 6
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_XLSXExport", sd)
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            '##        RemoveHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_XLSX_Export, True)
        End Using
    End Sub
#End Region

    Private Sub BtnOpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
        'Dim customer_id As Integer = 0
        Try
            'TimeShare_SearchOrders.Title ="XLSX-Export"

            Using FormMain As New frmMain
                '? XLSX-Export
                ' ##     Uctl_SearchOrder_XLSXExport.CircularProgress_IsRunning = True
                ' ##     Uctl_SearchOrder_XLSXExport.CircularProgress_Visible = True
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Auftrag wird nach XLSX exportiert.")

                Btn_XLSXOpenPath.Enabled = False
                'Btn_Copy2Clipboard.Enabled = False
                'Btn_XLSX_Print.Enabled = False
                'Btn_XLSX_SendEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

                If Not String.IsNullOrWhiteSpace(best_nr.Trim) Then
                    GrpPan_XLSX.Text = "für Auftrag " & best_nr & "." & best_nr1
                    Call XLSX_Export(best_nr, best_nr1, 0)
                ElseIf order_id <> 0 Then
                    GrpPan_XLSX.Text = "für Auftrag " & order_id
                    Call XLSX_Export("", "", order_id)
                End If
                ' ##     Uctl_SearchOrder_XLSXExport.CircularProgress_IsRunning = False
                ' ##     Uctl_SearchOrder_XLSXExport.CircularProgress_Visible = False
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub XLSX_Export(ByVal best_nr As String, ByVal best_nr1 As String, ByVal order_id As Integer)
        Dim query_fmXLSXe1p As String = ""
        'Dim c As Integer = 0
        Dim total As Integer = 0
        'Dim ExportLines As New List(Of String)
        'Dim NewLine As String = ""
        Dim office_id As Integer = 0
        Dim customer_id As Integer = 0
        Dim vendor_id As String = ""
        Dim order_pos_nr As Integer = 0
        Dim defaultMailSenderAddress As String = ""
        Dim defaultMailSenderName As String = ""
        Dim kw As String = ""
        Dim KwList As New List(Of String)
        Dim construction As String = ""
        Dim anlage As String = ""
        Dim Path_XLSX_Export As String = ""
        'Dim kurztext As String = ""
        Dim hour_total As Double = 0
        Dim XlsxRow As Integer = 0


        Try
            Using FormMain As New frmMain

                Path_XLSX_Export = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_XLSX_Export"), False, "")
                Path_XLSX_Export = Helper.ValPath(Path.Combine(Helper.ValPath(Path_XLSX_Export, True), Strings.Format(Now, "yyyy"), Strings.Format(Now, "MM"), Strings.Format(Now, "dd")), True)

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Speichere XLSX-Dokument nach " & Path_XLSX_Export & ".")
                Dim ExportFilename As String = Path.Combine(Path_XLSX_Export, "XLSX-Export " & best_nr & "-" & best_nr1 & ".xlsx")


                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Erstelle XLSX-Dokument.")

                Using sl As New SLDocument()
                    'Using sl As New SLDocument
                    'Using sl As SLDocument = New SLDocument(ExportFilename)
                    '? Set Worksheet name
                    sl.RenameWorksheet(SLDocument.DefaultFirstSheetName, "ServiceEntrySheet")

                    '? <Header>
                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 1. Kopfzeile")
                    sl.SetCellValue("A1", "*")
                    sl.SetCellValue("B1", "Template for uploading Service Entry Sheet with reference to a Purchase Order")

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 2. Kopfzeile")
                    sl.SetCellValue("A2", "*")

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 3. Kopfzeile")
                    sl.SetCellValue("B3", "purchaseOrder")
                    sl.SetCellValue("C3", "purchaseOrderItem")
                    sl.SetCellValue("D3", "name")
                    sl.SetCellValue("E3", "supplierReference")
                    sl.SetCellValue("F3", "buyerAID")
                    sl.SetCellValue("G3", "descriptionShort")
                    sl.SetCellValue("H3", "quantity")
                    sl.SetCellValue("I3", "orderUnit")
                    sl.SetCellValue("J3", "docField.Faktor1")
                    sl.SetCellValue("K3", "docField.Faktor2")
                    sl.SetCellValue("L3", "docField.Faktor3")
                    sl.SetCellValue("M3", "docField.Faktor4")
                    sl.SetCellValue("N3", "docField.Faktor5")
                    sl.SetCellValue("O3", "docField.Faktor6")
                    sl.SetCellValue("P3", "docField.Faktor7")
                    sl.SetCellValue("Q3", "docField.Faktor8")
                    sl.SetCellValue("R3", "docField.Faktor9")
                    sl.SetCellValue("S3", "docField.Faktor10")
                    sl.SetCellValue("T3", "docField.Faktor11")
                    sl.SetCellValue("U3", "docField.Faktor12")
                    sl.SetCellValue("V3", "docField.Faktor13")
                    sl.SetCellValue("W3", "docField.Faktor14")
                    sl.SetCellValue("X3", "docField.Faktor15")
                    sl.SetCellValue("Y3", "docField.Faktor16")
                    sl.SetCellValue("Z3", "docField.Faktor17")
                    sl.SetCellValue("AA3", "docField.Faktor18")
                    sl.SetCellValue("AB3", "docField.Faktor19")
                    sl.SetCellValue("AC3", "docField.Faktor20")
                    sl.SetCellValue("AD3", "docField.SystemID")
                    sl.SetCellValue("AE3", "docField.AKZ")
                    sl.SetCellValue("AF3", "docField.Dokument")
                    sl.SetCellValue("AG3", "docField.Projekt")

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 4. Kopfzeile")
                    sl.SetCellValue("A4", "*")
                    sl.SetCellValue("B4", "PO number must be equal for all data records provided below.")
                    sl.SetCellValue("C4", "PO item number must correspond to the item number in SAP, including leading zeros.")
                    sl.SetCellValue("D4", "System will create one Service Entry Sheets for each set of same PO item number and same name.")
                    sl.SetCellValue("E4", "Reference Document Number")
                    sl.SetCellValue("F4", "check against buyerAID in corresponding contract catalog (SOLR). Take the contract number from PO item in SAP.")
                    sl.SetCellValue("G4", "")
                    sl.SetCellValue("H4", "")
                    sl.SetCellValue("I4", "provide order unit in ISO code format")
                    sl.SetCellValue("J4", "customer field")
                    sl.SetCellValue("K4", "customer field")
                    sl.SetCellValue("L4", "customer field")
                    sl.SetCellValue("M4", "customer field")
                    sl.SetCellValue("N4", "customer field")
                    sl.SetCellValue("O4", "customer field")
                    sl.SetCellValue("P4", "customer field")
                    sl.SetCellValue("Q4", "customer field")
                    sl.SetCellValue("R4", "customer field")
                    sl.SetCellValue("S4", "customer field")
                    sl.SetCellValue("T4", "customer field")
                    sl.SetCellValue("U4", "customer field")
                    sl.SetCellValue("V4", "customer field")
                    sl.SetCellValue("W4", "customer field")
                    sl.SetCellValue("X4", "customer field")
                    sl.SetCellValue("Y4", "customer field")
                    sl.SetCellValue("Z4", "customer field")
                    sl.SetCellValue("AA4", "customer field")
                    sl.SetCellValue("AB4", "customer field")
                    sl.SetCellValue("AC4", "customer field")
                    sl.SetCellValue("AD4", "customer field")
                    sl.SetCellValue("AE4", "customer field")
                    sl.SetCellValue("AF4", "customer field")
                    sl.SetCellValue("AG4", "customer field")
                    Dim style4 As SLStyle = sl.CreateStyle()
                    style4.SetWrapText(True)
                    style4.Alignment.Vertical = VerticalAlignmentValues.Top
                    style4.Alignment.Horizontal = HorizontalAlignmentValues.Left
                    style4.Font.FontSize = 9
                    sl.SetRowStyle(4, style4)

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 5. Kopfzeile")
                    sl.SetCellValue("A5", "*")
                    sl.SetCellValue("B5", "is validated against SAP")
                    sl.SetCellValue("C5", "is validated against SAP")
                    sl.SetCellValue("D5", "mandatory, max. 40 character")
                    sl.SetCellValue("E5", "optional, max. 16 characters")
                    sl.SetCellValue("F5", "mandatory, max 18 character")
                    sl.SetCellValue("G5", "optional, max. 40 character")
                    sl.SetCellValue("H5", "mandatory, supporting up to 3 digits")
                    sl.SetCellValue("I5", "optional")
                    sl.SetCellValue("J5", "optional")
                    sl.SetCellValue("K5", "optional")
                    sl.SetCellValue("L5", "optional")
                    sl.SetCellValue("M5", "optional")
                    sl.SetCellValue("N5", "optional")
                    sl.SetCellValue("O5", "optional")
                    sl.SetCellValue("P5", "optional")
                    sl.SetCellValue("Q5", "optional")
                    sl.SetCellValue("R5", "optional")
                    sl.SetCellValue("S5", "optional")
                    sl.SetCellValue("T5", "optional")
                    sl.SetCellValue("U5", "optional")
                    sl.SetCellValue("V5", "optional")
                    sl.SetCellValue("W5", "optional")
                    sl.SetCellValue("X5", "optional")
                    sl.SetCellValue("Y5", "optional")
                    sl.SetCellValue("Z5", "optional")
                    sl.SetCellValue("AA5", "optional")
                    sl.SetCellValue("AB5", "optional")
                    sl.SetCellValue("AC5", "optional")
                    sl.SetCellValue("AD5", "optional")
                    sl.SetCellValue("AE5", "optional")
                    sl.SetCellValue("AF5", "optional")
                    sl.SetCellValue("AG5", "optional")
                    Dim style5 As SLStyle = sl.CreateStyle()
                    style5.SetWrapText(True)
                    style5.Alignment.Vertical = VerticalAlignmentValues.Top
                    style5.Alignment.Horizontal = HorizontalAlignmentValues.Left
                    style5.Font.FontSize = 9
                    sl.SetRowStyle(5, style5)

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe 6. Kopfzeile")
                    sl.SetCellValue("A6", "*")
                    sl.SetCellValue("B6", "Bestellnummer")
                    sl.SetCellValue("C6", "Pos")
                    sl.SetCellValue("D6", "Name Leistungserfassungsblatt")
                    sl.SetCellValue("E6", "Referenz beim Lieferanten")
                    sl.SetCellValue("F6", "Leistungspositionsnummer")
                    sl.SetCellValue("G6", "Leistungskurztext")
                    sl.SetCellValue("H6", "Menge")
                    sl.SetCellValue("I6", "")
                    sl.SetCellValue("J6", "Faktor 1")
                    sl.SetCellValue("K6", "Faktor 2")
                    sl.SetCellValue("L6", "Faktor 3")
                    sl.SetCellValue("M6", "Faktor 4")
                    sl.SetCellValue("N6", "Faktor 5")
                    sl.SetCellValue("O6", "Faktor 6")
                    sl.SetCellValue("P6", "Faktor 7")
                    sl.SetCellValue("Q6", "Faktor 8")
                    sl.SetCellValue("R6", "Faktor 9")
                    sl.SetCellValue("S6", "Faktor 10")
                    sl.SetCellValue("T6", "Faktor 11")
                    sl.SetCellValue("U6", "Faktor 12")
                    sl.SetCellValue("V6", "Faktor 13")
                    sl.SetCellValue("W6", "Faktor 14")
                    sl.SetCellValue("X6", "Faktor 15")
                    sl.SetCellValue("Y6", "Faktor 16")
                    sl.SetCellValue("Z6", "Faktor 17")
                    sl.SetCellValue("AA6", "Faktor 18")
                    sl.SetCellValue("AB6", "Faktor 19")
                    sl.SetCellValue("AC6", "Faktor 20")
                    sl.SetCellValue("AD6", "SystemID")
                    sl.SetCellValue("AE6", "AKZ")
                    sl.SetCellValue("AF6", "Dokument")
                    sl.SetCellValue("AG6", "Projekt")
                    Dim style6 As SLStyle = sl.CreateStyle()
                    style6.Font.Bold = True
                    sl.SetRowStyle(6, style6)

                    '? </Header>

                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe Datenzeilen")
                    Using fmXLSXe1p As New clsDBconnect
                        If fmXLSXe1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                            If Not String.IsNullOrWhiteSpace(best_nr) Then
                                query_fmXLSXe1p = query_fmXLSXe1p & "`best_nr` Like ?best_nr? And "
                                query_fmXLSXe1p = query_fmXLSXe1p & "`best_nr1` Like ?best_nr1? "
                            Else
                                query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? "
                            End If
                            query_fmXLSXe1p = query_fmXLSXe1p & ";"
                            fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                            fmXLSXe1p.cmd.Parameters.Clear()
                            fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            fmXLSXe1p.cmd.Parameters.AddWithValue("?best_nr?", best_nr)
                            fmXLSXe1p.cmd.Parameters.AddWithValue("?best_nr1?", best_nr1)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                            Dim Positionssatz_c As Integer = 0
                            Dim ListOrderId As New List(Of Integer)
                            Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                While reader_fmXLSXe1p.Read()
                                    Application.DoEvents()
                                    office_id = Helper_Convert.ConvertToInteger(reader_fmXLSXe1p("office_id"), 0)
                                    customer_id = Helper_Convert.ConvertToInteger(reader_fmXLSXe1p("customer_id"), 0)
                                    best_nr = Helper_Convert.ConvertToString(reader_fmXLSXe1p("best_nr"), False, "")
                                    best_nr1 = Helper_Convert.ConvertToString(reader_fmXLSXe1p("best_nr1"), False, "")
                                    order_id = Helper_Convert.ConvertToInteger(reader_fmXLSXe1p("order_id"), 0)
                                    Positionssatz_c += 1
                                    ListOrderId.Add(order_id)
                                End While
                            End Using
                            GrpPan_XLSX.Tag = best_nr & "." & best_nr1
                            query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                            query_fmXLSXe1p = query_fmXLSXe1p & "`office_id` = ?office_id? And "
                            query_fmXLSXe1p = query_fmXLSXe1p & "`customer_id` Like ?customer_id? "
                            query_fmXLSXe1p = query_fmXLSXe1p & ";"
                            fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                            fmXLSXe1p.cmd.Parameters.Clear()
                            fmXLSXe1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
                            fmXLSXe1p.cmd.Parameters.AddWithValue("?customer_id?", customer_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                            Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                While reader_fmXLSXe1p.Read()
                                    Application.DoEvents()
                                    vendor_id = Helper_Convert.ConvertToString(reader_fmXLSXe1p("vendor_id"), False, "")
                                    order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmXLSXe1p("order_pos_nr"), 0)
                                    defaultMailSenderAddress = Helper_Convert.ConvertToString(reader_fmXLSXe1p("mail_DLDaddress"), False, "")
                                    defaultMailSenderName = Helper_Convert.ConvertToString(reader_fmXLSXe1p("mail_DLDname"), False, "")
                                End While
                            End Using

                            For Each orderid As Integer In ListOrderId
                                query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                                query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? "
                                query_fmXLSXe1p = query_fmXLSXe1p & "GROUP BY `KW` "
                                query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                fmXLSXe1p.cmd.Parameters.Clear()
                                fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", orderid)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                                Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                    While reader_fmXLSXe1p.Read()
                                        Application.DoEvents()
                                        kw = Helper_Convert.ConvertToString(reader_fmXLSXe1p("KW"), False, "")
                                        If Not KwList.Contains(kw) Then
                                            KwList.Add(kw)
                                        End If
                                    End While
                                End Using
                                query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                                query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? "
                                query_fmXLSXe1p = query_fmXLSXe1p & "GROUP BY `KW` "
                                query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                fmXLSXe1p.cmd.Parameters.Clear()
                                fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", orderid)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                                Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                    While reader_fmXLSXe1p.Read()
                                        Application.DoEvents()
                                        kw = Helper_Convert.ConvertToString(reader_fmXLSXe1p("KW"), False, "")
                                        If Not KwList.Contains(kw) Then
                                            KwList.Add(kw)
                                        End If
                                    End While
                                End Using
                                KwList.Sort()
                                XlsxRow = 7
                                '? Ab hier die wöchentlichen Einträge
                                For Each kalw As String In KwList
                                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Dokument: schreibe Datenzeile für KW " & kalw & ".")

                                    query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`office_id` Like ?office_id? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`customer_id` Like ?customer_id? "
                                    query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                    fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                    fmXLSXe1p.cmd.Parameters.Clear()
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?customer_id?", customer_id)
                                    'debug.print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                                    Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                        While reader_fmXLSXe1p.Read()
                                            Application.DoEvents()
                                            vendor_id = Helper_Convert.ConvertToString(reader_fmXLSXe1p("vendor_id"), False, "")
                                            order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmXLSXe1p("order_pos_nr"), 0)
                                        End While
                                    End Using
                                    query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? "
                                    query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                    fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                    fmXLSXe1p.cmd.Parameters.Clear()
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                                    'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                                    Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                        While reader_fmXLSXe1p.Read()
                                            Application.DoEvents()
                                            construction = Helper_Convert.ConvertToString(reader_fmXLSXe1p("construction"), False, "")
                                            anlage = Helper_Convert.ConvertToString(reader_fmXLSXe1p("site"), False, "")
                                        End While
                                    End Using
                                    If String.IsNullOrWhiteSpace(best_nr.Trim) Then
                                        Stop
                                    End If

                                    query_fmXLSXe1p = "Select count(`id`) FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`KW` Like ?KW? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`sel_menge` > ?sel_menge? "
                                    query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                    fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                    fmXLSXe1p.cmd.Parameters.Clear()
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?sel_menge?", 0)
                                    'Debug.Print(clsHelperDB.ParameterQuery(fmXLSXe1p))
                                    total = CInt(fmXLSXe1p.cmd.ExecuteScalar)
                                    Dim txt_order_pos_nr As String = order_pos_nr.ToString.Trim.PadLeft(5, CChar("0"))

                                    Dim Result As New clsLoadLists.MaterialListDef
                                    Result = clsLoadLists.MaterialList.Find(Function(p1)
                                                                                Return p1.bezeichnung.Equals("Freie Eingabe", StringComparison.CurrentCultureIgnoreCase)
                                                                            End Function)

                                    '? Material auflisten
                                    query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`KW` Like ?KW? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`sel_menge` > ?sel_menge? "
                                    query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                    fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                    fmXLSXe1p.cmd.Parameters.Clear()
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?sel_menge?", 0)

                                    Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                        While reader_fmXLSXe1p.Read()
                                            Application.DoEvents()

                                            Dim ar_faktor As New List(Of String)
                                            Dim sku_extern As String = Helper_Convert.ConvertToString(reader_fmXLSXe1p("sku_extern"), False, "")
                                            Dim sel_material As String = Helper_Convert.ConvertToString(reader_fmXLSXe1p("sel_material"), False, "")
                                            Dim sel_menge As Double = Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("sel_menge"), 0)
                                            Dim einheit As String = Helper_Convert.ConvertToString(reader_fmXLSXe1p("einheit"), False, "")
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor01"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor02"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor03"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor04"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor05"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor06"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor07"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor08"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor09"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor10"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor11"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor12"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor13"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor14"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor15"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor16"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor17"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor18"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor19"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                            ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("faktor20"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))

                                            sl.SetCellValue("B" & XlsxRow.ToString, best_nr)
                                            sl.SetCellValue("C" & XlsxRow.ToString, txt_order_pos_nr)
                                            sl.SetCellValue("D" & XlsxRow.ToString, best_nr & "-" & kalw)
                                            sl.SetCellValue("E" & XlsxRow.ToString, order_id)
                                            sl.SetCellValue("F" & XlsxRow.ToString, sku_extern)
                                            sl.SetCellValue("G" & XlsxRow.ToString, sel_material)
                                            sl.SetCellValue("H" & XlsxRow.ToString, sel_menge)
                                            sl.SetCellValue("I" & XlsxRow.ToString, einheit)
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(0)) Then sl.SetCellValue("J" & XlsxRow.ToString, ar_faktor(0))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(1)) Then sl.SetCellValue("K" & XlsxRow.ToString, ar_faktor(1))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(2)) Then sl.SetCellValue("L" & XlsxRow.ToString, ar_faktor(2))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(3)) Then sl.SetCellValue("M" & XlsxRow.ToString, ar_faktor(3))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(4)) Then sl.SetCellValue("N" & XlsxRow.ToString, ar_faktor(4))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(5)) Then sl.SetCellValue("O" & XlsxRow.ToString, ar_faktor(5))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(6)) Then sl.SetCellValue("P" & XlsxRow.ToString, ar_faktor(6))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(7)) Then sl.SetCellValue("Q" & XlsxRow.ToString, ar_faktor(7))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(8)) Then sl.SetCellValue("R" & XlsxRow.ToString, ar_faktor(8))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(9)) Then sl.SetCellValue("S" & XlsxRow.ToString, ar_faktor(9))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(10)) Then sl.SetCellValue("T" & XlsxRow.ToString, ar_faktor(10))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(11)) Then sl.SetCellValue("U" & XlsxRow.ToString, ar_faktor(11))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(12)) Then sl.SetCellValue("V" & XlsxRow.ToString, ar_faktor(12))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(13)) Then sl.SetCellValue("W" & XlsxRow.ToString, ar_faktor(13))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(14)) Then sl.SetCellValue("X" & XlsxRow.ToString, ar_faktor(14))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(15)) Then sl.SetCellValue("Y" & XlsxRow.ToString, ar_faktor(15))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(16)) Then sl.SetCellValue("Z" & XlsxRow.ToString, ar_faktor(16))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(17)) Then sl.SetCellValue("AA" & XlsxRow.ToString, ar_faktor(17))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(18)) Then sl.SetCellValue("AB" & XlsxRow.ToString, ar_faktor(18))
                                            If Not String.IsNullOrWhiteSpace(ar_faktor(19)) Then sl.SetCellValue("AC" & XlsxRow.ToString, ar_faktor(19))
                                            XlsxRow += 1
                                        End While
                                    End Using

                                    '? Stunden auflisten
                                    query_fmXLSXe1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`order_id` Like ?order_id? And "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "`KW` Like ?KW? "
                                    query_fmXLSXe1p = query_fmXLSXe1p & "ORDER BY `DirectedHours_pos` ASC "
                                    query_fmXLSXe1p = query_fmXLSXe1p & ";"
                                    fmXLSXe1p.cmd.CommandText = query_fmXLSXe1p
                                    fmXLSXe1p.cmd.Parameters.Clear()
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                                    fmXLSXe1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                                    Dim DirectedHours_pos As String = ""
                                    Using reader_fmXLSXe1p As MySqlDataReader = fmXLSXe1p.cmd.ExecuteReader
                                        While reader_fmXLSXe1p.Read()
                                            DirectedHours_pos = Helper_Convert.ConvertToString(reader_fmXLSXe1p("DirectedHours_pos"), False, "")
                                            hour_total = Helper_Convert.ConvertToDouble(reader_fmXLSXe1p("hour_total"), 0)
                                            'Gesamtstunden = Helper.AddHours(Gesamtstunden, hour_total)
                                            Dim DirectedHours_bez As String = Helper_Convert.ConvertToString(reader_fmXLSXe1p("DirectedHours_bez"), False, "")
                                            Dim einheit As String = "STD"

                                            sl.SetCellValue("B" & XlsxRow.ToString, best_nr)
                                            sl.SetCellValue("C" & XlsxRow.ToString, txt_order_pos_nr)
                                            sl.SetCellValue("D" & XlsxRow.ToString, best_nr & "-" & kalw)
                                            sl.SetCellValue("E" & XlsxRow.ToString, order_id)
                                            sl.SetCellValue("F" & XlsxRow.ToString, DirectedHours_pos)
                                            sl.SetCellValue("G" & XlsxRow.ToString, DirectedHours_bez)
                                            sl.SetCellValue("H" & XlsxRow.ToString, hour_total)
                                            sl.SetCellValue("I" & XlsxRow.ToString, einheit)
                                            XlsxRow += 1
                                        End While
                                    End Using


                                Next
                            Next
                            '? </Positionssatz>

                        End If
                    End Using

                    sl.AutoFitRow(6)
                    ',XlsxRow

                    sl.SaveAs(ExportFilename)
                    Btn_XLSXOpenPath.Tag = Path_XLSX_Export
                    Btn_XLSXOpenPath.Enabled = True
                    Btn_XLSX_SendEmail.Enabled = False
                    Btn_Copy2Clipboard.Enabled = False
                    Btn_XLSX_Print.Enabled = False

                    Process.Start(ExportFilename)
                End Using
            End Using


            'End Using

            Btn_Copy2Clipboard.Enabled = True

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Shared Function DblZero2EmptyString(ByVal Value As Double) As String
        If Value = 0 Then
            Return ""
        Else
            Return Value.ToString
        End If

    End Function

    Private Sub Btn_XLSXOpenPath_Click(sender As Object, e As EventArgs) Handles Btn_XLSXOpenPath.Click
        Process.Start("explorer.exe", Btn_XLSXOpenPath.Tag.ToString)
    End Sub

    Private Sub Btn_Copy2Clipboard_Click(sender As Object, e As EventArgs) Handles Btn_Copy2Clipboard.Click
        Clipboard.Clear()
        If Not String.IsNullOrWhiteSpace(Tb_XLSX_Export.Text) Then
            Clipboard.SetText(Tb_XLSX_Export.Text)
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "XLSX-Export wurde In die Zwischenablage kopiert.", 5)
            End Using
        End If
    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub

End Class