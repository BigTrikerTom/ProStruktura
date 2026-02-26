Imports System.Drawing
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

Friend Class frmMDI_Export_DLD
#Region "Properties"
    Private _linesTotal As Integer
    Public Property LinesTotal() As Integer
        Get
            Return _linesTotal
        End Get
        Set(ByVal value As Integer)
            _linesTotal = value
        End Set
    End Property
    Private _printedLineCount As Integer
    Public Property PrintedLineCount() As Integer
        Get
            Return _printedLineCount
        End Get
        Set(ByVal value As Integer)
            _printedLineCount = value
        End Set
    End Property
    Private _pageNumber As Integer
    Public Property PageNumber() As Integer
        Get
            Return _pageNumber
        End Get
        Set(ByVal value As Integer)
            _pageNumber = value
        End Set
    End Property

#End Region

#Region "Form"
    Private Sub frmMDI_Export_DLD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using FormMain As New frmMain
                Me.Opacity = 0
                Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
                FormMain.RibbonPanel1.Enabled = False
                Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
                Me.WindowState = FormWindowState.Maximized
                Dim sd As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_DldExport"), 0)
                SplitContainer_DldExport.SplitterDistance = sd
                ' ---------- Hintergund aller Labels setzen --------------------------------------------------
                Call Helper.SetCtrlBackground(Me, GetType(LabelX))
                Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
                Me.Show()

            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_DLD_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Using FormMain As New frmMain
                '##           AddHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
                Call InitForm()
                If Helper.IsIDE Then
                    ' ## Uctl_SearchOrder_DldExport.PreSelect = FrmMain.Test_best_nr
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
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
                ' ##   Helper_InvokeLocal.Invoke_Uctl_SearchOrder(Uctl_SearchOrder_DldExport, "zu DLD exportieren", "exportieren", clsLoadLists.CustomerList(True), clsLoadLists.OrderList, clsstructures.CheckBoxUctlSearchOrder.Last30Orders)

                Tb_DLD_Export.Text = ""
                Tb_DLD_Export.ReadOnly = True
                Btn_Copy2Clipboard.Enabled = False
                Btn_DldOpenPath.Enabled = False
                Btn_Dld_Print.Enabled = False
                Btn_Dld_SendEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Listen werden aufgebaut.")
                'Dropdown mit OfficeList füllen
                Dim cbil As New List(Of ComboItem)
                For Each Office As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                    Dim cbi As New ComboItem
                    cbi.Text = Office.name
                    cbi.Tag = Office
                    cbil.Add(cbi)
                Next
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Uctl_SearchOrder_DldExport.Cbb_EditOrderOffice)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Uctl_SearchOrder_DldExport.Cbb_EditOrderOffice)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Uctl_SearchOrder_DldExport.Cbb_EditOrderOffice, cbil)
                ' ##     Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Uctl_SearchOrder_DldExport.Cbb_EditOrderOffice)
                ' ## 
                ' ##     Uctl_SearchOrder_DldExport.Ii_LimitOrderCount.Value = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "ShowMaxOrders"), 0)
                ' ##     Uctl_SearchOrder_DldExport.Tb_SearchFor.Focus()

                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Export_DLD_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Dim sd As Integer = SplitContainer_DldExport.SplitterDistance - 6
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_DldExport", sd)
            '##         RemoveHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_DldExport, True)

        End Using

    End Sub
#End Region

    Private Sub BtnOpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
        'b = order_id
        Dim customer_id As Integer = 0
        Try
            Using FormMain As New frmMain
                '? DLD-Export
                ' ##     Uctl_SearchOrder_DldExport.CircularProgress_IsRunning = True
                ' ##     Uctl_SearchOrder_DldExport.CircularProgress_Visible = True
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Auftrag wird nach DLD exportiert.")
                Tb_DLD_Export.Text = ""

                Btn_Copy2Clipboard.Enabled = False
                Btn_DldOpenPath.Enabled = False
                Btn_Dld_Print.Enabled = False
                Btn_Dld_SendEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

                If Not String.IsNullOrWhiteSpace(best_nr.Trim) Then
                    GrpPan_DLD.Text = "für Auftrag " & best_nr & "." & best_nr1
                    Call DLD_Export(best_nr, best_nr1, 0)
                ElseIf order_id <> 0 Then
                    GrpPan_DLD.Text = "für Auftrag " & order_id
                    Call DLD_Export("", "", order_id)
                End If
                ' ##     Uctl_SearchOrder_DldExport.CircularProgress_IsRunning = False
                ' ##     Uctl_SearchOrder_DldExport.CircularProgress_Visible = False
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub DLD_Export(ByVal best_nr As String, ByVal best_nr1 As String, ByVal order_id As Integer)
        Dim query_fmdlde1p As String = ""
        Dim c As Integer = 0
        Dim total As Integer = 0
        Dim ExportLines As New List(Of String)
        Dim NewLine As String = ""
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
        Dim kurztext As String = ""
        Dim hour_total As Double = 0


        Try
            Tb_DLD_Export.Text = ""
            '? <Header>
            NewLine = "HD001DLLERF"
            ExportLines.Add(NewLine)
            '? </Header>

            Using fmdlde1p As New clsDBconnect
                If fmdlde1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    If Not String.IsNullOrWhiteSpace(best_nr) Then
                        query_fmdlde1p = query_fmdlde1p & "`best_nr` Like ?best_nr? And "
                        query_fmdlde1p = query_fmdlde1p & "`best_nr1` Like ?best_nr1? "
                    Else
                        query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? "
                    End If
                    query_fmdlde1p = query_fmdlde1p & ";"
                    fmdlde1p.cmd.CommandText = query_fmdlde1p
                    fmdlde1p.cmd.Parameters.Clear()
                    fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    fmdlde1p.cmd.Parameters.AddWithValue("?best_nr?", best_nr)
                    fmdlde1p.cmd.Parameters.AddWithValue("?best_nr1?", best_nr1)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                    Dim Positionssatz_c As Integer = 0
                    Dim ListOrderId As New List(Of Integer)
                    Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                        While reader_fmdlde1p.Read()
                            Application.DoEvents()
                            office_id = Helper_Convert.ConvertToInteger(reader_fmdlde1p("office_id"), 0)
                            customer_id = Helper_Convert.ConvertToInteger(reader_fmdlde1p("customer_id"), 0)
                            best_nr = Helper_Convert.ConvertToString(reader_fmdlde1p("best_nr"), False, "")
                            best_nr1 = Helper_Convert.ConvertToString(reader_fmdlde1p("best_nr1"), False, "")
                            order_id = Helper_Convert.ConvertToInteger(reader_fmdlde1p("order_id"), 0)
                            Positionssatz_c += 1
                            ListOrderId.Add(order_id)
                        End While
                    End Using
                    GrpPan_DLD.Tag = best_nr & "." & best_nr1
                    query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                    query_fmdlde1p = query_fmdlde1p & "`office_id` = ?office_id? And "
                    query_fmdlde1p = query_fmdlde1p & "`customer_id` Like ?customer_id? "
                    query_fmdlde1p = query_fmdlde1p & ";"
                    fmdlde1p.cmd.CommandText = query_fmdlde1p
                    fmdlde1p.cmd.Parameters.Clear()
                    fmdlde1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
                    fmdlde1p.cmd.Parameters.AddWithValue("?customer_id?", customer_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                    Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                        While reader_fmdlde1p.Read()
                            Application.DoEvents()
                            vendor_id = Helper_Convert.ConvertToString(reader_fmdlde1p("vendor_id"), False, "")
                            order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmdlde1p("order_pos_nr"), 0)
                            defaultMailSenderAddress = Helper_Convert.ConvertToString(reader_fmdlde1p("mail_dldaddress"), False, "")
                            defaultMailSenderName = Helper_Convert.ConvertToString(reader_fmdlde1p("mail_dldname"), False, "")
                        End While
                    End Using
                    '? <Kopfsatz>
                    NewLine = "K1" & Format(ListOrderId.Count, "000") & vendor_id.PadLeft(8, CChar("0")) & (best_nr).PadLeft(10, CChar("0")) & "N"
                    ExportLines.Add(NewLine)
                    '? </Kopfsatz>
                    '? <Positionssatz>
                    'NewLine = "P1" & Format(Positionssatz_c, "000") & vendor_id.PadLeft(8, CChar("0")) & order_id.PadLeft(10, CChar("0")) & "N"
                    For Each orderid As String In ListOrderId
                        query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? "
                        query_fmdlde1p = query_fmdlde1p & "GROUP BY `KW` "
                        query_fmdlde1p = query_fmdlde1p & ";"
                        fmdlde1p.cmd.CommandText = query_fmdlde1p
                        fmdlde1p.cmd.Parameters.Clear()
                        fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", orderid)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                        Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                            While reader_fmdlde1p.Read()
                                Application.DoEvents()
                                kw = Helper_Convert.ConvertToString(reader_fmdlde1p("KW"), False, "")
                                If Not KwList.Contains(kw) Then
                                    KwList.Add(kw)
                                End If
                            End While
                        End Using
                        query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? "
                        query_fmdlde1p = query_fmdlde1p & "GROUP BY `KW` "
                        query_fmdlde1p = query_fmdlde1p & ";"
                        fmdlde1p.cmd.CommandText = query_fmdlde1p
                        fmdlde1p.cmd.Parameters.Clear()
                        fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", orderid)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                        Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                            While reader_fmdlde1p.Read()
                                Application.DoEvents()
                                kw = Helper_Convert.ConvertToString(reader_fmdlde1p("KW"), False, "")
                                If Not KwList.Contains(kw) Then
                                    KwList.Add(kw)
                                End If
                            End While
                        End Using
                        KwList.Sort()
                        For Each kalw As String In KwList
                            query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                            query_fmdlde1p = query_fmdlde1p & "`office_id` Like ?office_id? And "
                            query_fmdlde1p = query_fmdlde1p & "`customer_id` Like ?customer_id? "
                            query_fmdlde1p = query_fmdlde1p & ";"
                            fmdlde1p.cmd.CommandText = query_fmdlde1p
                            fmdlde1p.cmd.Parameters.Clear()
                            fmdlde1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
                            fmdlde1p.cmd.Parameters.AddWithValue("?customer_id?", customer_id)
                            'debug.print(clsHelperDB.ParameterQuery(fmdlde1p))
                            Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                                While reader_fmdlde1p.Read()
                                    Application.DoEvents()
                                    vendor_id = Helper_Convert.ConvertToString(reader_fmdlde1p("vendor_id"), False, "")
                                    order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmdlde1p("order_pos_nr"), 0)
                                End While
                            End Using
                            query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                            query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? "
                            query_fmdlde1p = query_fmdlde1p & ";"
                            fmdlde1p.cmd.CommandText = query_fmdlde1p
                            fmdlde1p.cmd.Parameters.Clear()
                            fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                            Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                                While reader_fmdlde1p.Read()
                                    Application.DoEvents()
                                    best_nr = Helper_Convert.ConvertToString(reader_fmdlde1p("best_nr"), False, "")
                                    construction = Helper_Convert.ConvertToString(reader_fmdlde1p("construction"), False, "")
                                    anlage = Helper_Convert.ConvertToString(reader_fmdlde1p("site"), False, "")
                                End While
                            End Using
                            kurztext = (order_id.ToString & "/" & kalw.Trim & " LP " & construction.Trim & " Anlage " & anlage.Trim).PadLeft(40, CChar(" "))

                            query_fmdlde1p = "Select count(`id`) FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                            query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? And "
                            query_fmdlde1p = query_fmdlde1p & "`KW` Like ?KW? And "
                            query_fmdlde1p = query_fmdlde1p & "`sel_menge` > ?sel_menge? "
                            query_fmdlde1p = query_fmdlde1p & ";"
                            fmdlde1p.cmd.CommandText = query_fmdlde1p
                            fmdlde1p.cmd.Parameters.Clear()
                            fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            fmdlde1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                            fmdlde1p.cmd.Parameters.AddWithValue("?sel_menge?", 0)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmdlde1p))
                            total = CInt(fmdlde1p.cmd.ExecuteScalar)
                            Dim txt_total As String = Format(total, "000")
                            Dim txt_order_pos_nr As String = order_pos_nr.ToString.Trim.PadLeft(4, CChar("0"))

                            NewLine = "P1" & txt_total & txt_order_pos_nr & kurztext
                            ExportLines.Add(NewLine)

                            query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                            query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? And "
                            query_fmdlde1p = query_fmdlde1p & "`KW` Like ?KW? And "
                            query_fmdlde1p = query_fmdlde1p & "`sel_menge` > ?sel_menge? "
                            query_fmdlde1p = query_fmdlde1p & ";"
                            fmdlde1p.cmd.CommandText = query_fmdlde1p
                            fmdlde1p.cmd.Parameters.Clear()
                            fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            fmdlde1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                            fmdlde1p.cmd.Parameters.AddWithValue("?sel_menge?", 0)

                            Dim Result As New clsLoadLists.MaterialListDef
                            If Not IsNothing(clsLoadLists.MaterialList) OrElse clsLoadLists.MaterialList.Count > 0 Then
                                Result = clsLoadLists.MaterialList.Find(Function(p1)
                                                                            Return p1.bezeichnung.ToUpper = "Freie Eingabe".ToUpper
                                                                        End Function)
                            End If

                            Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                                While reader_fmdlde1p.Read()
                                    Application.DoEvents()
                                    Dim sku_extern As String = Helper_Convert.ConvertToString(reader_fmdlde1p("sku_extern"), False, "")
                                    Dim sel_menge As Double = Helper_Convert.ConvertToDouble(reader_fmdlde1p("sel_menge"), 0)
                                    Dim einheit As String = Helper_Convert.ConvertToString(reader_fmdlde1p("einheit"), False, "").PadLeft(3, CChar(" "))
                                    Dim price As Double = Helper_Convert.ConvertToDouble(reader_fmdlde1p("preis"), 0)

                                    Dim ar_faktor As New List(Of String)
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor01"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor02"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor03"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor04"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor05"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor06"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor07"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor08"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor09"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor10"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor11"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor12"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor13"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor14"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor15"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor16"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor17"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor18"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor19"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    ar_faktor.Add(DblZero2EmptyString(Helper_Convert.ConvertToDouble(reader_fmdlde1p("faktor20"), 0) / 1000).ToString.Replace(".", "").Replace(",", "").PadLeft(5, CChar(" ")))
                                    Dim faktor As String = String.Join("", ar_faktor)

                                    Dim output_pos_nr As String = "0000"

                                    '!? Materialzeile
                                    If Result.sku_extern = sku_extern Then
                                        NewLine = "L1001" &
                                        txt_order_pos_nr &
                                        output_pos_nr &
                                        sku_extern.PadRight(18, CChar(" ")) &
                                        ((sel_menge * price)).ToString("0.000").Replace(".", "").Replace(",", "").PadLeft(12, CChar("0")) &
                                        faktor &
                                        einheit
                                    Else
                                        NewLine = "L1001" &
                                        txt_order_pos_nr &
                                        output_pos_nr &
                                        sku_extern.PadRight(18, CChar(" ")) &
                                        (sel_menge).ToString("0.000").Replace(".", "").Replace(",", "").PadLeft(12, CChar("0")) &
                                        faktor &
                                        einheit
                                    End If
                                    ExportLines.Add(NewLine)

                                End While
                            End Using
                            query_fmdlde1p = "Select * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                            query_fmdlde1p = query_fmdlde1p & "`order_id` Like ?order_id? And "
                            query_fmdlde1p = query_fmdlde1p & "`KW` Like ?KW? "
                            query_fmdlde1p = query_fmdlde1p & "ORDER BY `DirectedHours_pos` ASC "
                            query_fmdlde1p = query_fmdlde1p & ";"
                            fmdlde1p.cmd.CommandText = query_fmdlde1p
                            fmdlde1p.cmd.Parameters.Clear()
                            fmdlde1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            fmdlde1p.cmd.Parameters.AddWithValue("?KW?", kalw)
                            Dim DirectedHours_pos As String = ""
                            Dim Gesamtstunden As Double = 0
                            Using reader_fmdlde1p As MySqlDataReader = fmdlde1p.cmd.ExecuteReader
                                While reader_fmdlde1p.Read()
                                    DirectedHours_pos = Helper_Convert.ConvertToString(reader_fmdlde1p("DirectedHours_pos"), False, "")
                                    hour_total = Helper_Convert.ConvertToDouble(reader_fmdlde1p("hour_total"), 0)
                                    Gesamtstunden = Gesamtstunden + hour_total
                                    'Gesamtstunden = Helper.AddHours(Gesamtstunden, hour_total)
                                    Dim output_pos_nr As String = "0000"
                                    Dim faktor As String = " ".PadLeft(100, CChar(" "))
                                    Dim einheit As String = "STD"

                                    '!? Stundenzeile
                                    NewLine = "L1001" &
                                        txt_order_pos_nr &
                                        output_pos_nr &
                                        DirectedHours_pos.PadRight(18, CChar(" ")) &
                                        (hour_total).ToString("0.000").Replace(".", "").Replace(",", "").PadLeft(12, CChar("0")) &
                                        faktor &
                                        einheit
                                    ExportLines.Add(NewLine)

                                End While
                            End Using


                        Next
                    Next
                    '? </Positionssatz>

                End If
            End Using
            Tb_DLD_Export.Text = String.Join(Environment.NewLine, ExportLines)

            Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
            MailOrder.order_id = order_id
            MailOrder.BestNr = best_nr & "." & best_nr1
            MailOrder.DefaultMailAddressFrom = defaultMailSenderAddress
            MailOrder.DefaultMailAddressName = defaultMailSenderName

            Call SaveDldExport(MailOrder)
            Btn_Copy2Clipboard.Enabled = True

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SaveDldExport(ByVal MailOrder As frmSalesConfirmation.MailOrderPdf)
        Dim Path_DLD_Export As String = ""
        Dim FileName As String = ""
        Try
            Path_DLD_Export = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_DLD_Export"), False, "")

            Dim CreatePathOrder As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathOrder"), False)
            If CreatePathOrder Then
                Path_DLD_Export = Helper.ValPath(Helper.ValPath(Path_DLD_Export, True) & MailOrder.order_id.ToString & "\", True)
            Else
                Path_DLD_Export = Helper.ValPath(Helper.ValPath(Path_DLD_Export, True) & Format(Now, "yyyy") & "\" & Format(Now, "MM") & "\" & Format(Now, "dd") & "\", True)
            End If
            Btn_DldOpenPath.Tag = Path_DLD_Export
            FileName = GrpPan_DLD.Tag.ToString.Replace(".", "_") & ".dld"
            Btn_Dld_SendEmail.Tag = Path_DLD_Export & FileName
            If File.Exists(Path_DLD_Export & FileName) Then
                Select Case MessageBoxEx.Show(Me, "Es ist bereits eine Datei mit dem selben Namen vorhanden." & Environment.NewLine & "" & Environment.NewLine & "Soll sie überschrieben werden?", "Datei ist vorhanden", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                    Case DialogResult.Yes
                        My.Computer.FileSystem.WriteAllText(Path_DLD_Export & FileName, Tb_DLD_Export.Text, False)
                        Using FormMain As New frmMain
                            Call frmMain.WriteInfo(FormMain.Lbl_Info, "DLD-Export wurde In die Datei " & Path_DLD_Export & FileName & " geschrieben.", 10)
                        End Using
                    Case DialogResult.No
                End Select
            Else
                My.Computer.FileSystem.WriteAllText(Path_DLD_Export & FileName, Tb_DLD_Export.Text, False)
                Using FormMain As New frmMain
                    Call frmMain.WriteInfo(FormMain.Lbl_Info, "DLD-Export wurde In die Datei " & Path_DLD_Export & FileName & " geschrieben.", 10)
                End Using
            End If
            Btn_Copy2Clipboard.Enabled = True
            Btn_DldOpenPath.Enabled = True
            Btn_Dld_Print.Enabled = True
            Btn_Dld_SendEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False)

            MailOrder.Filename = Path_DLD_Export & FileName

            Btn_Dld_SendEmail.Tag = MailOrder
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Function DblZero2EmptyString(ByVal Value As Double) As String
        If Value = 0 Then
            Return ""
        Else
            Return Value.ToString
        End If

    End Function
    Private Sub Btn_Dld_Print_Click(sender As Object, e As EventArgs) Handles Btn_Dld_Print.Click
        'MessageBox.Show("Diese Funktion ist noch nicht fertig. " & Environment.NewLine & "" & Environment.NewLine & "Es wird aber daran gearbeitet.", "Der freundliche Programmierknecht sagt:", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Dim PrinterFound As Integer = 0
        Dim SettingsSelectPrinter As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Printer"), False, "")
        Dim SettingsPaperTray As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "PaperTray"), False, "")
        Dim SettingsSelectPaperSize As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Paper"), False, "")

        Try
            Using PrintDoc As New PrintDocument()
                Application.DoEvents()
                For Each sPrinter As String In PrinterSettings.InstalledPrinters
                    If SettingsSelectPrinter = sPrinter Then
                        PrinterFound = 1
                        Exit For
                    End If
                Next
                If PrinterFound = 0 Then
                    MessageBoxEx.Show(Me, "Der voreingestellte Drucker konnte nicht gefunden werden." & Environment.NewLine & Environment.NewLine & "Bitte überprüfen Sie den Drucker " & SettingsSelectPrinter & Environment.NewLine & "oder wählen Sie einen anderen Drucker in den Einstellungen aus.", "Drucker nicht gefunden", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error)
                    Exit Sub
                End If
                PrintDoc.PrinterSettings.PrinterName = SettingsSelectPrinter
                If Not String.IsNullOrWhiteSpace(SettingsSelectPaperSize) Then
                    For Each ps As PaperSize In PrintDoc.PrinterSettings.PaperSizes
                        If ps.PaperName = SettingsSelectPaperSize Then
                            PrintDoc.DefaultPageSettings.PaperSize = ps
                            Exit For
                        End If
                    Next
                End If
                If Not String.IsNullOrWhiteSpace(SettingsPaperTray) Then
                    For Each pt As PaperSource In PrintDoc.PrinterSettings.PaperSources
                        If pt.SourceName = SettingsPaperTray Then
                            PrintDoc.DefaultPageSettings.PaperSource = pt
                            Exit For
                        End If
                    Next
                End If

                Dim count As Integer = 0
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder = CType(Btn_Dld_SendEmail.Tag, frmSalesConfirmation.MailOrderPdf)
                Dim sr As StreamReader = New StreamReader(MailOrder.Filename)
                Do While sr.Peek() >= 0
                    Application.DoEvents()
                    Dim TextLine As String = sr.ReadLine()
                    count += 1
                Loop
                sr.Close()
                LinesTotal = count
                PrintedLineCount = 0
                PageNumber = 0

                AddHandler PrintDoc.PrintPage, AddressOf Me.PrintDldExport

                PrintDoc.PrinterSettings.Duplex = Duplex.Default
                PrintDoc.PrinterSettings.Copies = 1
                PrintDoc.DefaultPageSettings.Landscape = False
                PrintDoc.DefaultPageSettings.Margins.Left = 150
                PrintDoc.DefaultPageSettings.Margins.Right = 100
                PrintDoc.DefaultPageSettings.Margins.Top = 150
                PrintDoc.DefaultPageSettings.Margins.Bottom = 150


                PrintDoc.Print()
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub PrintDldExport(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        Dim Color_Normal As Brush = Brushes.Black
        Dim FontSize As Single = 10
        Dim FontSize_s As Single = 6
        Dim Font As String = "Arial"
        Dim BcSize As clsStructures.PictSize = Nothing
        Dim g As Graphics = e.Graphics
        Dim p As Pen = New Pen(Color_Normal, 0.1)
        Dim Brush As New System.Drawing.SolidBrush(System.Drawing.Color.LightGray)
        'e.Graphics.PageUnit = GraphicsUnit.Millimeter
        Dim PosX As Single = 0
        Dim PosY As Single = 0
        Dim PosYDld As Single = 0
        Dim TextLine As String = ""
        Dim Img As Image = Nothing
        Dim Abbruch As Boolean = False
        Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
        MailOrder = CType(Btn_Dld_SendEmail.Tag, frmSalesConfirmation.MailOrderPdf)

        PageNumber += 1

        PosX = 100
        PosY = 50
        TextLine = "DLD-Export für Auftrag Nr.: " & MailOrder.order_id & " (" & MailOrder.BestNr & ")"
        e.Graphics.DrawString(TextLine, New Font(Font, 18, FontStyle.Bold), Color_Normal, PosX, PosY)
        Dim size As SizeF = e.Graphics.MeasureString(TextLine, New Font(Font, 18, FontStyle.Bold))
        e.Graphics.DrawLine(p, PosX, PosY + size.Height + 4, PosX + size.Width, PosY + size.Height + 4)

        PosY = PosY + 2 * size.Height
        PosYDld = PosY
        Dim count As Integer = 0
        Dim sr As StreamReader = New StreamReader(MailOrder.Filename)
        Do While sr.Peek() >= 0
            Application.DoEvents()
            TextLine = sr.ReadLine()
            If count >= PrintedLineCount Then
                Dim TextSize As New SizeF
                e.Graphics.DrawString(TextLine, New Font(Font, 9, FontStyle.Regular), Color_Normal, PosX, PosY)
                TextSize = e.Graphics.MeasureString(TextLine, New Font(Font, 9, FontStyle.Regular))
                PosY = PosY + TextSize.Height + 3
            End If
            count += 1

            If PosY >= e.MarginBounds.Height + 50 Then
                Abbruch = True
                Exit Do
            End If

        Loop
        sr.Close()
        If Abbruch Then
            PrintedLineCount = count
            e.HasMorePages = True
            'PosY = PosYDld
        Else
            e.HasMorePages = False
        End If

    End Sub

    Private Sub Btn_Dld_SendEmail_Click(sender As Object, e As EventArgs) Handles Btn_Dld_SendEmail.Click
        'MessageBox.Show("Diese Funktion ist noch nicht fertig. " & Environment.NewLine & "" & Environment.NewLine & "Es wird aber daran gearbeitet.", "Der freundliche Programmierknecht sagt:", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Try
            Using dlg_frmDoubleInput As New frmDoubleInput
                Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
                MailOrder = CType(Btn_Dld_SendEmail.Tag, frmSalesConfirmation.MailOrderPdf)

                dlg_frmDoubleInput.InputLabel1 = "Empfängeradresse:"
                dlg_frmDoubleInput.InputLabel2 = "Empfängername:"
                dlg_frmDoubleInput.InputValue1 = ""
                dlg_frmDoubleInput.InputValue2 = ""
                dlg_frmDoubleInput.CancelText = "Abbrechen"
                dlg_frmDoubleInput.OkText = "Senden"
                dlg_frmDoubleInput.P_Form = Me
                dlg_frmDoubleInput.Headline = "DLD als Email versenden"

                dlg_frmDoubleInput.InputValue1 = MailOrder.DefaultMailAddressFrom
                dlg_frmDoubleInput.InputValue2 = MailOrder.DefaultMailAddressName
                dlg_frmDoubleInput.ShowDialog(Me)
                If dlg_frmDoubleInput.DialogResult = DialogResult.OK Then
                    Dim Recipient As New clsStructures.MailRecipient
                    Dim PathAttachment As New List(Of String)

                    Recipient.SMTP_RecipientAddress = dlg_frmDoubleInput.InputValue1
                    Recipient.SMTP_RecipientName = dlg_frmDoubleInput.InputValue2
                    PathAttachment.Add(MailOrder.Filename)

                    Dim Bodys As clsStructures.FilledMailBodys = HelperLocal.GetMailBodyCheck4Placeholder(MailOrder, "dldexport")

                    Bodys.MailBodyHtml = Bodys.MailBodyHtml & "-- Beginn DLD-Export -----------------------------------" & "<br><br>"
                    Bodys.MailBodyHtml = Bodys.MailBodyHtml & Tb_DLD_Export.Text.Replace(Environment.NewLine, "<br>") & "<br>"
                    Bodys.MailBodyHtml = Bodys.MailBodyHtml & "-- Ende DLD-Export -----------------------------------" & "<br><br><br>"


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

    Private Sub Btn_DldOpenPath_Click(sender As Object, e As EventArgs) Handles Btn_DldOpenPath.Click
        Process.Start("explorer.exe", Btn_DldOpenPath.Tag.ToString)
    End Sub

    Private Sub Btn_Copy2Clipboard_Click(sender As Object, e As EventArgs) Handles Btn_Copy2Clipboard.Click
        Clipboard.Clear()
        If Not String.IsNullOrWhiteSpace(Tb_DLD_Export.Text) Then
            Clipboard.SetText(Tb_DLD_Export.Text)
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "DLD-Export wurde In die Zwischenablage kopiert.", 5)
            End Using
        End If
    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub

End Class