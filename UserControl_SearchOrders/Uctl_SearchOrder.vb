' ## Imports System.Threading
' ## Imports DevComponents.Editors
' ## Imports MySql.Data.MySqlClient
' ## Imports TimeShare_Helper
' ## Imports TimeShare_Error

Friend Class Uctl_SearchOrder
    public sub main

    End sub
' ##     Public Shared Event UC_Btn_OpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
' ## 
' ##     Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean
' ##         If keyData = Keys.Enter Then
' ##             If Not String.IsNullOrWhiteSpace(Tb_SearchFor.Text) AndAlso Tb_SearchFor.Focused Then
' ##                 Btn_SearchOrder.PerformClick()
' ##                 Return True
' ##             ElseIf Not String.IsNullOrWhiteSpace(Cbb_EditOrderOrderId.Text) AndAlso Cbb_EditOrderOrderId.Focused Then
' ##                 Btn_OpenOrder.PerformClick()
' ##                 Return True
' ##             End If
' ##         End If
' ## 
' ##         Return MyBase.ProcessCmdKey(msg, keyData)
' ##     End Function
' ## #Region "Properties"
' ##     Private _preSelect As String
' ##     Public WriteOnly Property PreSelect() As String
' ##         Set(ByVal value As String)
' ##             _preSelect = value
' ##             If _preSelect <> "" Then
' ##                 Tb_SearchFor.Text = _preSelect
' ##                 Call Btn_SearchOrder_Click(Nothing, Nothing)
' ##             End If
' ##         End Set
' ##     End Property
' ##     Private _headline As String
' ##     Public WriteOnly Property Headline() As String
' ##         Set(ByVal value As String)
' ##             _headline = value
' ##             GroupPanel1.Text = _headline
' ##         End Set
' ##     End Property
' ##     Private _buttontext As String
' ##     Public WriteOnly Property ButtonText() As String
' ##         Set(ByVal value As String)
' ##             _buttontext = value
' ##             Btn_OpenOrder.Text = _buttontext
' ##         End Set
' ##     End Property
' ##     Private _circularProgress_IsRunning As Boolean
' ##     Public WriteOnly Property CircularProgress_IsRunning() As Boolean
' ##         Set(ByVal value As Boolean)
' ##             _circularProgress_IsRunning = value
' ##             CircularProgress1.IsRunning = _circularProgress_IsRunning
' ##         End Set
' ##     End Property
' ##     Private _circularProgress_Visible As Boolean
' ##     Public WriteOnly Property CircularProgress_Visible() As Boolean
' ##         Set(ByVal value As Boolean)
' ##             _circularProgress_Visible = value
' ##             CircularProgress1.Visible = _circularProgress_Visible
' ##         End Set
' ##     End Property
' ## 
' ##     Private _initialSelected As clsstructures.CheckBoxUctlSearchOrder
' ##     Public Property InitialSelected() As clsstructures.CheckBoxUctlSearchOrder
' ##         Get
' ##             Return _initialSelected
' ##         End Get
' ##         Set(ByVal value As clsstructures.CheckBoxUctlSearchOrder)
' ##             _initialSelected = value
' ##             If value = clsstructures.CheckBoxUctlSearchOrder.FreeEntry Then
' ##                 Cb_Search.Checked = True
' ##             ElseIf value = clsstructures.CheckBoxUctlSearchOrder.Last30Days Then
' ##                 Cb_Last30Days.Checked = True
' ##             ElseIf value = clsstructures.CheckBoxUctlSearchOrder.Last30Orders Then
' ##                 Cb_Last30Orders.Checked = True
' ##             End If
' ##         End Set
' ##     End Property
' ##     Private _CustomerList As List(Of clsloadlists.CustomerData)
' ##     Public Property CustomerList() As List(Of clsloadlists.CustomerData)
' ##         Get
' ##             '_CustomerList = clsLoadLists.LoadCustomerList(_CustomerList)
' ##             _CustomerList = clsLoadLists.CustomerList
' ##             Return _CustomerList
' ##         End Get
' ##         Set(ByVal value As List(Of clsloadlists.CustomerData))
' ##             _CustomerList = value
' ##         End Set
' ##     End Property
' ##     Private _OrderList As List(Of clsloadlists.OrderData)
' ##     Public Property OrderList() As List(Of clsloadlists.OrderData)
' ##         Get
' ##             _OrderList = clsLoadLists.OrderList
' ##             Return _OrderList
' ##         End Get
' ##         Set(ByVal value As List(Of clsloadlists.OrderData))
' ##             _OrderList = value
' ##         End Set
' ##     End Property
' ## 

' ## #End Region
' ## 
' ##     Public Sub New()
' ## 
' ##         ' Dieser Aufruf ist für den Designer erforderlich.
' ##         InitializeComponent()
' ## 
' ##         ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.
' ##         Lv_ListFoundOrders.Items.Clear()
' ##         Tb_SearchFor.Text = ""
' ##         Cbb_EditOrderOffice.Text = ""
' ##         Cbb_EditOrderCustomer.Text = ""
' ##         Cbb_EditOrderOrderId.Text = ""
' ##         Btn_OpenOrder.Enabled = False
' ##         Dim RecentListLengthVal As Integer = CInt(Helper.RegistryReadValue( clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Defaults", "RecentListLength", Helper.VarTypeEnu.Type_Integer))
' ##         If RecentListLengthVal > 0 Then
' ##             Cb_Last30Days.Text = "Letzte " & RecentListLengthVal.ToString & " Tage"
' ##             Cb_Last30Orders.Text = "Letzte " & RecentListLengthVal.ToString & " Aufträge"
' ##         End If
' ##         Btn_OpenOrder.Enabled = False
' ## 
' ##     End Sub
' ## 
' ##     Private Sub EnableControls(ByVal isenabled As Boolean)
' ##         Tb_SearchFor.Enabled = isenabled
' ##         Btn_SearchOrder.Enabled = isenabled
' ##         Cb_Search.Enabled = isenabled
' ##         Lv_ListFoundOrders.Enabled = isenabled
' ##         Cb_Select.Enabled = isenabled
' ##         Cbb_EditOrderOffice.Enabled = isenabled
' ##         Cbb_EditOrderCustomer.Enabled = isenabled
' ##         Cbb_EditOrderOrderId.Enabled = isenabled
' ##         Ii_LimitOrderCount.Enabled = isenabled
' ##         'Btn_OpenOrder.Enabled = isenabled
' ## 
' ##     End Sub
' ##     Private Sub Btn_SearchOrder_Click(sender As Object, e As EventArgs) Handles Btn_SearchOrder.Click
' ##         Dim query As String = ""
' ##         Dim query1 As String = ""
' ##         Dim such As String = Tb_SearchFor.Text.Replace("*", "%")
' ## 
' ##         Try
' ##             Call EnableControls(False)
' ##             Btn_OpenOrder.Enabled = False
' ##             'Btn_OpenOrder.Text = "Bearbeiten"
' ##             CircularProgress1.IsRunning = True
' ##             CircularProgress1.Visible = True
' ##             Using uctlsobso1p As New clsDBconnect
' ##                 Using fmtbx1bcc2p As New clsDBconnect
' ##                     If uctlsobso1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso fmtbx1bcc2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
' ##                         query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
' ##                         query = query & "`order_id` LIKE ?such? OR "
' ##                         query = query & "`best_nr` LIKE ?such? OR "
' ##                         query = query & "`customer_name` LIKE ?such? OR "
' ##                         query = query & "`place` LIKE ?such? OR "
' ##                         query = query & "`customer_id` LIKE ?such? "
' ##                         query = query & ";"
' ##                         uctlsobso1p.cmd.CommandText = query
' ##                         uctlsobso1p.cmd.Parameters.Clear()
' ##                         uctlsobso1p.cmd.Parameters.AddWithValue("?such?", such.Replace("*", "%"))
' ##                         'Debug.Print(clsHelperDB.ParameterQuery(uctlsobso1p))
' ##                         Lv_ListFoundOrders.BeginUpdate()
' ##                         Lv_ListFoundOrders.Items.Clear()
' ##                         Using reader_uctlsobso1p As MySqlDataReader = uctlsobso1p.cmd.ExecuteReader
' ##                             While reader_uctlsobso1p.Read()
' ##                                 Application.DoEvents()
' ##                                 Dim OrderData As New clsloadlists.OrderData
' ##                                 Dim lvi As New ListViewItem
' ##                                 Dim lvsi1 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi2 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi3 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi4 As New ListViewItem.ListViewSubItem
' ## 
' ##                                 OrderData.id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("id"), 0) 
' ##                                 OrderData.office_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("office_id"), 0) 
' ##                                 OrderData.office = Helper_Convert.ConvertToString(reader_uctlsobso1p("office"), False, "") 
' ##                                 OrderData.customer_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("customer_id"), 0) 
' ##                                 OrderData.order_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("order_id"), 0) 
' ##                                 OrderData.best_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr"), False, "") 
' ##                                 OrderData.best_nr1 = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr1"), False, "") 
' ##                                 OrderData.order_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date"), Nothing) 
' ##                                 OrderData.customer_name = Helper_Convert.ConvertToString(reader_uctlsobso1p("customer_name"), False, "") 
' ##                                 OrderData.purchaser = Helper_Convert.ConvertToString(reader_uctlsobso1p("purchaser"), False, "") 
' ##                                 OrderData.gerbestnr = Helper_Convert.ConvertToString(reader_uctlsobso1p("gerbestnr"), False, "") 
' ##                                 OrderData.site = Helper_Convert.ConvertToString(reader_uctlsobso1p("site"), False, "") 
' ##                                 OrderData.construction = Helper_Convert.ConvertToString(reader_uctlsobso1p("construction"), False, "") 
' ##                                 OrderData.kontrakt_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("kontrakt_nr"), False, "") 
' ##                                 OrderData.ger_order_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_order_nr"), False, "") 
' ##                                 OrderData.subproject = Helper_Convert.ConvertToString(reader_uctlsobso1p("subproject"), False, "") 
' ##                                 OrderData.cost_unit = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_unit"), False, "") 
' ##                                 OrderData.user = Helper_Convert.ConvertToString(reader_uctlsobso1p("user"), False, "") 
' ##                                 OrderData.cost_centre = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_centre"), False, "") 
' ##                                 OrderData.order_pos_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_pos_nr"), False, "") 
' ##                                 OrderData.project_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("project_nr"), False, "") 
' ##                                 OrderData.build_height = Helper_Convert.ConvertToString(reader_uctlsobso1p("build_height"), False, "") 
' ##                                 OrderData.length = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("length"), 0) 
' ##                                 OrderData.width = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("width"), 0) 
' ##                                 OrderData.height = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("height"), 0) 
' ##                                 OrderData.place = Helper_Convert.ConvertToString(reader_uctlsobso1p("place"), False, "") 
' ##                                 OrderData.delivery_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("delivery_date"), Nothing) 
' ##                                 OrderData.dismounting_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("dismounting_date"), Nothing) 
' ##                                 OrderData.ger_approval = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_approval"), False, "") 
' ##                                 OrderData.DirectedHours = Helper_Convert.ConvertToString(reader_uctlsobso1p("DirectedHours"), False, "") 
' ##                                 OrderData.work_description = Helper_Convert.ConvertToString(reader_uctlsobso1p("work_description"), False, "") 
' ##                                 OrderData.progress = Helper_Convert.ConvertToString(reader_uctlsobso1p("progress"), False, "") 
' ##                                 OrderData.writeable_h_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_order"), False) 
' ##                                 OrderData.writeable_b_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_order"), False) 
' ##                                 OrderData.writeable_h_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_aufmass"), False) 
' ##                                 OrderData.writeable_b_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_aufmass"), False) 
' ##                                 OrderData.writeable_h_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_freigabe"), False) 
' ##                                 OrderData.writeable_b_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_freigabe"), False) 
' ##                                 OrderData.writeable_h_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_abbau"), False) 
' ##                                 OrderData.writeable_b_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_abbau"), False) 
' ##                                 OrderData.order_created_by = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_created_by"), False, "") 
' ##                                 OrderData.order_created_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_created_date"), Nothing) 
' ##                                 OrderData.order_date_abbau = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date_abbau"), Nothing) 
' ## 
' ##                                 query1 = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
' ##                                 query1 = query1 & "`customer_id` LIKE ?customer_id? "
' ##                                 query1 = query1 & ";"
' ##                                 fmtbx1bcc2p.cmd.CommandText = query1
' ##                                 fmtbx1bcc2p.cmd.Parameters.Clear()
' ##                                 fmtbx1bcc2p.cmd.Parameters.AddWithValue("?customer_id?", OrderData.customer_id)
' ##                                 'Debug.Print(clsHelperDB.ParameterQuery(fmtbx1bcc2p))
' ##                                 Dim display_name As String = ""
' ##                                 Using reader_fmtbx1bcc2p As MySqlDataReader = fmtbx1bcc2p.cmd.ExecuteReader
' ##                                     While reader_fmtbx1bcc2p.Read()
' ##                                         Application.DoEvents()
' ##                                         display_name = Helper_Convert.ConvertToString(reader_fmtbx1bcc2p("display_name"), False, "") 
' ##                                     End While
' ##                                 End Using
' ## 
' ##                                 lvi.Text = OrderData.order_id.ToString
' ##                                 lvi.Tag = OrderData
' ##                                 lvsi1.Text = OrderData.best_nr & "." & OrderData.best_nr1
' ##                                 lvi.SubItems.Add(lvsi1)
' ##                                 lvsi2.Text = display_name
' ##                                 lvi.SubItems.Add(lvsi2)
' ##                                 lvsi3.Text = OrderData.place
' ##                                 lvi.SubItems.Add(lvsi3)
' ##                                 lvsi4.Text = Format(OrderData.order_date, "yyyy-MM-dd")
' ##                                 lvi.SubItems.Add(lvsi4)
' ##                                 Lv_ListFoundOrders.Items.Add(lvi)
' ##                             End While
' ##                         End Using
' ##                         Lv_ListFoundOrders.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
' ##                         Lv_ListFoundOrders.EndUpdate()
' ##                     End If
' ##                 End Using
' ##             End Using
' ##             If Lv_ListFoundOrders.Items.Count > 0 Then
' ##                 Cb_Search.Checked = True
' ##             End If
' ##         Catch ex As Exception
' ##             call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
' ## If Helper.IsIDE() Then Stop
' ##         End Try
' ##         Call EnableControls(True)
' ##         CircularProgress1.IsRunning = False
' ##         CircularProgress1.Visible = False
' ##     End Sub
' ##     Private Sub Cbb_EditOrderOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_EditOrderOffice.SelectedIndexChanged
' ##         Dim office_id As Integer = 0
' ##         Dim cbi As New ComboItem
' ##         Dim query As String = ""
' ##         Dim total As Integer = 0
' ## 
' ##         Try
' ##             Call EnableControls(False)
' ##             Btn_OpenOrder.Enabled = False
' ##             'Btn_OpenOrder.Text = "Bearbeiten"
' ##             CircularProgress1.IsRunning = True
' ##             CircularProgress1.Visible = True
' ##             cbi = CType(Cbb_EditOrderOffice.SelectedItem, ComboItem)
' ##             Dim cbi_tag As clsloadlists.OfficeData = CType(cbi.Tag, clsloadlists.OfficeData)
' ##             office_id = cbi_tag.office_id
' ##             Dim Result As New List(Of clsloadlists.CustomerData)
' ##             Result = CustomerList.FindAll(Function(p1)
' ##                                               Return p1.office_id = office_id
' ##                                           End Function)
' ##             Using uctlsoceoo1p As New clsDBconnect
' ##                 If uctlsoceoo1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
' ##                     Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_EditOrderCustomer)
' ##                     Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_EditOrderCustomer)
' ##                     For Each Customer As clsloadlists.CustomerData In Result
' ##                         query = "SELECT COUNT(*) as `total` FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
' ##                         query = query & "`office_id` = ?office_id? AND "
' ##                         query = query & "`customer_id` = ?customer_id? "
' ##                         query = query & ";"
' ##                         uctlsoceoo1p.cmd.CommandText = query
' ##                         uctlsoceoo1p.cmd.Parameters.Clear()
' ##                         Dim cbi1 As New ComboItem
' ##                         cbi1 = CType(Cbb_EditOrderOffice.SelectedItem, ComboItem)
' ##                         uctlsoceoo1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
' ##                         uctlsoceoo1p.cmd.Parameters.AddWithValue("?customer_id?", Customer.customer_id)
' ##                         'Debug.Print(clsHelperDB.ParameterQuery(uctlsoceoo1p))
' ##                         total = 0
' ##                         Using reader_uctlsoceoo1p As MySqlDataReader = uctlsoceoo1p.cmd.ExecuteReader
' ##                             While reader_uctlsoceoo1p.Read()
' ##                                 Application.DoEvents()
' ##                                 total = Helper_Convert.ConvertToInteger(reader_uctlsoceoo1p("total"), 0)
' ##                             End While
' ##                         End Using
' ## 
' ##                         Dim new_cbi As New ComboItem
' ##                         If total = 1 Then
' ##                             new_cbi.Text = Customer.display_name & " (" & CStr(total) & " Auftrag)"
' ##                         Else
' ##                             new_cbi.Text = Customer.display_name & " (" & CStr(total) & " Aufträge)"
' ##                         End If
' ##                         new_cbi.Tag = Customer
' ##                         Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_EditOrderCustomer, new_cbi)
' ##                     Next
' ##                     Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_EditOrderCustomer)
' ##                 End If
' ##             End Using
' ## 
' ##         Catch ex As Exception
' ##             Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
' ##             If Helper.IsIDE() Then Stop
' ##         End Try
' ##         Call EnableControls(True)
' ##         CircularProgress1.IsRunning = False
' ##         CircularProgress1.Visible = False
' ##         Cb_Select.Checked = True
' ##     End Sub
' ##     Private Sub Cbb_EditOrderOrderId_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_EditOrderOrderId.SelectedIndexChanged
' ##         'Btn_OpenOrder.Text = "Bearbeiten"
' ##         Dim cbi As ComboItem = CType(Cbb_EditOrderOrderId.SelectedItem, ComboItem)
' ##         If Cbb_EditOrderOrderId.Text <> "" Then
' ##             Cb_Select.Checked = True
' ##             Dim TagValue As clsloadlists.OrderData = CType(cbi.Tag, clsloadlists.OrderData)
' ##             Btn_OpenOrder.Tag = TagValue
' ##             Btn_OpenOrder.Enabled = True
' ##         Else
' ##             Cb_Select.Checked = False
' ##             Btn_OpenOrder.Tag = Nothing
' ##             Btn_OpenOrder.Enabled = False
' ##         End If
' ##     End Sub
' ##     Private Sub Lv_ListFoundOrders_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lv_ListFoundOrders.SelectedIndexChanged
' ##         If Lv_ListFoundOrders.SelectedItems.Count > 0 Then
' ##             'Dim cbi As ListViewItem = CType(Lv_ListFoundOrders.SelectedItems(0), )
' ##             Dim cbi As New ListViewItem
' ##             If Lv_ListFoundOrders.SelectedItems.Count > 0 Then
' ##                 Cb_Search.Checked = True
' ##                 Dim TagValue As clsloadlists.OrderData = CType(cbi.Tag, clsloadlists.OrderData)
' ##                 Btn_OpenOrder.Tag = TagValue
' ##                 Btn_OpenOrder.Enabled = True
' ##             Else
' ##                 Cb_Search.Checked = False
' ##                 Btn_OpenOrder.Tag = Nothing
' ##                 Btn_OpenOrder.Enabled = False
' ##             End If
' ##         End If
' ##     End Sub
' ##      Private Sub Lv_ListFoundOrders_DoubleClick(sender As Object, e As EventArgs) Handles Lv_ListFoundOrders.DoubleClick
' ##         If Lv_ListFoundOrders.SelectedItems.Count > 0 Then
' ##             Dim TagValue As clsloadlists.OrderData = CType(Lv_ListFoundOrders.SelectedItems(0).Tag, clsloadlists.OrderData)
' ##             Btn_OpenOrder.Tag = TagValue
' ##             Call Btn_OpenOrder_Click(Nothing, Nothing)
' ##         End If
' ##     End Sub
' ##      Private Sub Cbb_EditOrderCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_EditOrderCustomer.SelectedIndexChanged
' ##         Dim customer_id As Integer = 0
' ##         Dim cbi As New ComboItem
' ##         Btn_OpenOrder.Enabled = False
' ##         'Btn_OpenOrder.Text = "Öffnen"
' ##         CircularProgress1.IsRunning = True
' ##         CircularProgress1.Visible = True
' ## 
' ##         Try
' ##             Call EnableControls(False)
' ##             cbi = CType(Cbb_EditOrderCustomer.SelectedItem, ComboItem)
' ##             Dim cbi_tag As clsloadlists.CustomerData = CType(cbi.Tag, clsloadlists.CustomerData)
' ##             customer_id = cbi_tag.customer_id
' ##             Dim Result As New List(Of clsloadlists.OrderData)
' ## 
' ##             Result = OrderList.FindAll(Function(p1)
' ##                                            Return p1.customer_id = customer_id
' ##                                        End Function)
' ##             Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_EditOrderOrderId)
' ##             Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_EditOrderOrderId)
' ## 
' ##             Dim cbiList As New List(Of ComboItem)
' ##             For Each Order As clsloadlists.OrderData In Result
' ##                 Application.DoEvents()
' ##                 Dim new_cbi As New ComboItem
' ##                 new_cbi.Text = Order.order_id & " (" & Order.best_nr & ")"
' ##                 new_cbi.Tag = Order
' ##                 cbiList.Add(new_cbi)
' ##             Next
' ##             Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_EditOrderOrderId, cbiList)
' ##             Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_EditOrderOrderId)
' ##             If Cbb_EditOrderOrderId.Items.Count > 0 Then
' ##                 Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(Cbb_EditOrderOrderId, 0)
' ##             End If
' ##         Catch ex As Exception
' ##             call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
' ## If Helper.IsIDE() Then Stop
' ##         End Try
' ##         Call EnableControls(True)
' ##         CircularProgress1.IsRunning = False
' ##         CircularProgress1.Visible = False
' ##         Cb_Select.Checked = True
' ##     End Sub
' ##      Private Sub Ii_LimitOrderCount_ValueChanged(sender As Object, e As EventArgs) Handles Ii_LimitOrderCount.ValueChanged
' ##         Helper.RegistryWriteValue( clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Parameter", "ShowMaxOrders", Ii_LimitOrderCount.Value)
' ##     End Sub
' ##      Private Sub Tb_SearchFor_TextChanged(sender As Object, e As EventArgs) Handles Tb_SearchFor.TextChanged
' ##         If Trim(Tb_SearchFor.Text) = "" Then
' ##             Tb_SearchFor.ButtonCustom.Enabled = False
' ##             'Me.AcceptButton = Nothing
' ##         Else
' ##             Tb_SearchFor.ButtonCustom.Enabled = True
' ##             'Me.AcceptButton = Btn_OpenOrder
' ##         End If
' ##     End Sub
' ##      Private Sub Btn_OpenOrder_Click(sender As Object, e As EventArgs) Handles Btn_OpenOrder.Click
' ##         Dim order_id As Integer = 0
' ##         Dim best_nr As String = ""
' ##         Dim best_nr1 As String = ""
' ##         Dim id As Integer = 0
' ##         Dim TagValue As clsLoadLists.OrderData = CType(Btn_OpenOrder.Tag, clsLoadLists.OrderData)
' ##         If CInt(TagValue.order_id) > 0 Then
' ##             order_id = CInt(TagValue.order_id)
' ##             best_nr = TagValue.best_nr.ToString
' ##             best_nr1 = TagValue.best_nr1.ToString
' ##             id = TagValue.id
' ##             'Btn_OpenOrder.Text = "Aktualisieren"
' ##             RaiseEvent UC_Btn_OpenOrderClick(id, order_id, best_nr, best_nr1)
' ##         End If
' ##     End Sub
' ##      Private Sub Cb_Last30Days_CheckedChanged(sender As Object, e As EventArgs) Handles Cb_Last30Days.CheckedChanged
' ##         If Not Cb_Last30Days.Checked Then
' ##             Exit Sub
' ##         End If
' ##         Dim query As String = ""
' ##         Dim query1 As String = ""
' ## 
' ##         Try
' ##             Tb_SearchFor.Text = ""
' ##             Call EnableControls(False)
' ##             Btn_OpenOrder.Enabled = False
' ##             'Btn_OpenOrder.Text = "Bearbeiten"
' ##             CircularProgress1.IsRunning = True
' ##             CircularProgress1.Visible = True
' ##             Using uctlsobso1p As New clsDBconnect
' ##                 Using fmtbx1bcc2p As New clsDBconnect
' ##                     If uctlsobso1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso fmtbx1bcc2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
' ##                         Dim RecentListLengthVal As Integer = CInt(Helper.RegistryReadValue( clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Defaults", "RecentListLength", Helper.VarTypeEnu.Type_Integer))
' ##                         If RecentListLengthVal < 5 Then
' ##                             RecentListLengthVal = 30
' ##                         End If
' ##                         query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
' ##                         query = query & "`order_date` >= ?such? "
' ##                         query = query & "ORDER BY `order_date` DESC "
' ##                         query = query & ";"
' ##                         uctlsobso1p.cmd.CommandText = query
' ##                         uctlsobso1p.cmd.Parameters.Clear()
' ##                         uctlsobso1p.cmd.Parameters.AddWithValue("?such?", DateAdd(DateInterval.Day, RecentListLengthVal * -1, Now).ToString("yyyy-MM-dd"))
' ##                         Debug.Print(clsHelperDB.ParameterQuery(uctlsobso1p))
' ##                         Lv_ListFoundOrders.BeginUpdate()
' ##                         Lv_ListFoundOrders.Items.Clear()
' ##                         Using reader_uctlsobso1p As MySqlDataReader = uctlsobso1p.cmd.ExecuteReader
' ##                             While reader_uctlsobso1p.Read()
' ##                                 Application.DoEvents()
' ##                                 Dim OrderData As New clsloadlists.OrderData
' ##                                 Dim lvi As New ListViewItem
' ##                                 Dim lvsi1 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi2 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi3 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi4 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi5 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi6 As New ListViewItem.ListViewSubItem
' ## 
' ##                                 OrderData.id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("id"), 0) 
' ##                                 OrderData.office_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("office_id"), 0) 
' ##                                 OrderData.office = Helper_Convert.ConvertToString(reader_uctlsobso1p("office"), False, "") 
' ##                                 OrderData.customer_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("customer_id"), 0) 
' ##                                 OrderData.order_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("order_id"), 0) 
' ##                                 OrderData.best_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr"), False, "") 
' ##                                 OrderData.best_nr1 = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr1"), False, "") 
' ##                                 OrderData.order_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date"), Nothing) 
' ##                                 OrderData.customer_name = Helper_Convert.ConvertToString(reader_uctlsobso1p("customer_name"), False, "") 
' ##                                 OrderData.purchaser = Helper_Convert.ConvertToString(reader_uctlsobso1p("purchaser"), False, "") 
' ##                                 OrderData.gerbestnr = Helper_Convert.ConvertToString(reader_uctlsobso1p("gerbestnr"), False, "") 
' ##                                 OrderData.site = Helper_Convert.ConvertToString(reader_uctlsobso1p("site"), False, "") 
' ##                                 OrderData.construction = Helper_Convert.ConvertToString(reader_uctlsobso1p("construction"), False, "") 
' ##                                 OrderData.kontrakt_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("kontrakt_nr"), False, "") 
' ##                                 OrderData.ger_order_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_order_nr"), False, "") 
' ##                                 OrderData.subproject = Helper_Convert.ConvertToString(reader_uctlsobso1p("subproject"), False, "") 
' ##                                 OrderData.cost_unit = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_unit"), False, "") 
' ##                                 OrderData.user = Helper_Convert.ConvertToString(reader_uctlsobso1p("user"), False, "") 
' ##                                 OrderData.cost_centre = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_centre"), False, "") 
' ##                                 OrderData.order_pos_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_pos_nr"), False, "") 
' ##                                 OrderData.project_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("project_nr"), False, "") 
' ##                                 OrderData.build_height = Helper_Convert.ConvertToString(reader_uctlsobso1p("build_height"), False, "") 
' ##                                 OrderData.length = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("length"), 0) 
' ##                                 OrderData.width = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("width"), 0) 
' ##                                 OrderData.height = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("height"), 0) 
' ##                                 OrderData.place = Helper_Convert.ConvertToString(reader_uctlsobso1p("place"), False, "") 
' ##                                 OrderData.delivery_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("delivery_date"), Nothing) 
' ##                                 OrderData.dismounting_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("dismounting_date"), Nothing) 
' ##                                 OrderData.ger_approval = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_approval"), False, "") 
' ##                                 OrderData.DirectedHours = Helper_Convert.ConvertToString(reader_uctlsobso1p("DirectedHours"), False, "") 
' ##                                 OrderData.work_description = Helper_Convert.ConvertToString(reader_uctlsobso1p("work_description"), False, "") 
' ##                                 OrderData.progress = Helper_Convert.ConvertToString(reader_uctlsobso1p("progress"), False, "") 
' ##                                 OrderData.writeable_h_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_order"), False) 
' ##                                 OrderData.writeable_b_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_order"), False) 
' ##                                 OrderData.writeable_h_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_aufmass"), False) 
' ##                                 OrderData.writeable_b_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_aufmass"), False) 
' ##                                 OrderData.writeable_h_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_freigabe"), False) 
' ##                                 OrderData.writeable_b_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_freigabe"), False) 
' ##                                 OrderData.writeable_h_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_abbau"), False) 
' ##                                 OrderData.writeable_b_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_abbau"), False) 
' ##                                 OrderData.order_created_by = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_created_by"), False, "") 
' ##                                 OrderData.order_created_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_created_date"), Nothing) 
' ##                                 OrderData.order_date_abbau = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date_abbau"), Nothing) 
' ## 
' ##                                 query1 = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
' ##                                 query1 = query1 & "`customer_id` LIKE ?customer_id? "
' ##                                 query1 = query1 & ";"
' ##                                 fmtbx1bcc2p.cmd.CommandText = query1
' ##                                 fmtbx1bcc2p.cmd.Parameters.Clear()
' ##                                 fmtbx1bcc2p.cmd.Parameters.AddWithValue("?customer_id?", OrderData.customer_id)
' ##                                 'Debug.Print(clsHelperDB.ParameterQuery(fmtbx1bcc2p))
' ##                                 Dim display_name As String = ""
' ##                                 Using reader_fmtbx1bcc2p As MySqlDataReader = fmtbx1bcc2p.cmd.ExecuteReader
' ##                                     While reader_fmtbx1bcc2p.Read()
' ##                                         Application.DoEvents()
' ##                                         display_name = Helper_Convert.ConvertToString(reader_fmtbx1bcc2p("display_name"), False, "") 
' ##                                     End While
' ##                                 End Using
' ## 
' ##                                 lvi.Text = OrderData.order_id.ToString
' ##                                 lvi.Tag = OrderData
' ##                                 lvsi1.Text = OrderData.best_nr & "." & OrderData.best_nr1
' ##                                 lvi.SubItems.Add(lvsi1)
' ##                                 lvsi2.Text = display_name
' ##                                 lvi.SubItems.Add(lvsi2)
' ##                                 lvsi3.Text = OrderData.construction
' ##                                 lvi.SubItems.Add(lvsi3)
' ##                                 lvsi4.Text = OrderData.site
' ##                                 lvi.SubItems.Add(lvsi4)
' ##                                 lvsi5.Text = OrderData.place
' ##                                 lvi.SubItems.Add(lvsi5)
' ##                                 lvsi6.Text = Format(OrderData.order_date, "yyyy-MM-dd")
' ##                                 lvi.SubItems.Add(lvsi6)
' ##                                 Lv_ListFoundOrders.Items.Add(lvi)
' ##                             End While
' ##                         End Using
' ##                         Lv_ListFoundOrders.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
' ##                         Lv_ListFoundOrders.EndUpdate()
' ##                     End If
' ##                 End Using
' ##             End Using
' ##             If Lv_ListFoundOrders.Items.Count > 0 Then
' ##                 Cb_Last30Days.Checked = True
' ##             End If
' ##         Catch ex As Exception
' ##             call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
' ## If Helper.IsIDE() Then Stop
' ##         End Try
' ##         Call EnableControls(True)
' ##         CircularProgress1.IsRunning = False
' ##         CircularProgress1.Visible = False
' ## 
' ##     End Sub
' ## ' ##     Private Sub Cb_Last30Orders_CheckedChanged(sender As Object, e As EventArgs) Handles Cb_Last30Orders.CheckedChanged
' ##         If Not Cb_Last30Orders.Checked Then
' ##             Exit Sub
' ##         End If
' ##         Dim query As String = ""
' ##         Dim query1 As String = ""
' ## 
' ##         Try
' ##             Tb_SearchFor.Text = ""
' ##             Call EnableControls(False)
' ##             Btn_OpenOrder.Enabled = False
' ##             'Btn_OpenOrder.Text = "Bearbeiten"
' ##             CircularProgress1.IsRunning = True
' ##             CircularProgress1.Visible = True
' ##             Using uctlsobso1p As New clsDBconnect
' ##                 Using fmtbx1bcc2p As New clsDBconnect
' ##                     If uctlsobso1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso fmtbx1bcc2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
' ##                         Dim RecentListLengthVal As Integer = CInt(Helper.RegistryReadValue( clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Defaults", "RecentListLength", Helper.VarTypeEnu.Type_Integer))
' ##                         If RecentListLengthVal < 5 Then
' ##                             RecentListLengthVal = 30
' ##                         End If
' ##                         query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` "
' ##                         query = query & "ORDER BY `order_id` DESC "
' ##                         query = query & "LIMIT " & RecentListLengthVal.ToString
' ##                         query = query & ";"
' ##                         uctlsobso1p.cmd.CommandText = query
' ##                         uctlsobso1p.cmd.Parameters.Clear()
' ##                         uctlsobso1p.cmd.Parameters.AddWithValue("?such?", DateAdd(DateInterval.Day, RecentListLengthVal * -1, Now).ToString("yyyy-MM-dd"))
' ##                         Debug.Print(clsHelperDB.ParameterQuery(uctlsobso1p))
' ##                         'Lv_ListFoundOrders.Sorting = SortOrder.Descending
' ## 
' ##                         Lv_ListFoundOrders.BeginUpdate()
' ##                         Lv_ListFoundOrders.Items.Clear()
' ##                         Using reader_uctlsobso1p As MySqlDataReader = uctlsobso1p.cmd.ExecuteReader
' ##                             While reader_uctlsobso1p.Read()
' ##                                 Application.DoEvents()
' ##                                 Dim OrderData As New clsloadlists.OrderData
' ##                                 Dim lvi As New ListViewItem
' ##                                 Dim lvsi1 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi2 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi3 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi4 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi5 As New ListViewItem.ListViewSubItem
' ##                                 Dim lvsi6 As New ListViewItem.ListViewSubItem
' ## 
' ##                                 OrderData.id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("id"), 0) 
' ##                                 OrderData.office_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("office_id"), 0) 
' ##                                 OrderData.office = Helper_Convert.ConvertToString(reader_uctlsobso1p("office"), False, "") 
' ##                                 OrderData.customer_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("customer_id"), 0) 
' ##                                 OrderData.order_id = Helper_Convert.ConvertToInteger(reader_uctlsobso1p("order_id"), 0) 
' ##                                 OrderData.best_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr"), False, "") 
' ##                                 OrderData.best_nr1 = Helper_Convert.ConvertToString(reader_uctlsobso1p("best_nr1"), False, "") 
' ##                                 OrderData.order_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date"), Nothing) 
' ##                                 OrderData.customer_name = Helper_Convert.ConvertToString(reader_uctlsobso1p("customer_name"), False, "") 
' ##                                 OrderData.purchaser = Helper_Convert.ConvertToString(reader_uctlsobso1p("purchaser"), False, "") 
' ##                                 OrderData.gerbestnr = Helper_Convert.ConvertToString(reader_uctlsobso1p("gerbestnr"), False, "") 
' ##                                 OrderData.site = Helper_Convert.ConvertToString(reader_uctlsobso1p("site"), False, "") 
' ##                                 OrderData.construction = Helper_Convert.ConvertToString(reader_uctlsobso1p("construction"), False, "") 
' ##                                 OrderData.kontrakt_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("kontrakt_nr"), False, "") 
' ##                                 OrderData.ger_order_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_order_nr"), False, "") 
' ##                                 OrderData.subproject = Helper_Convert.ConvertToString(reader_uctlsobso1p("subproject"), False, "") 
' ##                                 OrderData.cost_unit = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_unit"), False, "") 
' ##                                 OrderData.user = Helper_Convert.ConvertToString(reader_uctlsobso1p("user"), False, "") 
' ##                                 OrderData.cost_centre = Helper_Convert.ConvertToString(reader_uctlsobso1p("cost_centre"), False, "") 
' ##                                 OrderData.order_pos_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_pos_nr"), False, "") 
' ##                                 OrderData.project_nr = Helper_Convert.ConvertToString(reader_uctlsobso1p("project_nr"), False, "") 
' ##                                 OrderData.build_height = Helper_Convert.ConvertToString(reader_uctlsobso1p("build_height"), False, "") 
' ##                                 OrderData.length = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("length"), 0) 
' ##                                 OrderData.width = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("width"), 0) 
' ##                                 OrderData.height = Helper_Convert.ConvertToDouble(reader_uctlsobso1p("height"), 0) 
' ##                                 OrderData.place = Helper_Convert.ConvertToString(reader_uctlsobso1p("place"), False, "") 
' ##                                 OrderData.delivery_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("delivery_date"), Nothing) 
' ##                                 OrderData.dismounting_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("dismounting_date"), Nothing) 
' ##                                 OrderData.ger_approval = Helper_Convert.ConvertToString(reader_uctlsobso1p("ger_approval"), False, "") 
' ##                                 OrderData.DirectedHours = Helper_Convert.ConvertToString(reader_uctlsobso1p("DirectedHours"), False, "") 
' ##                                 OrderData.work_description = Helper_Convert.ConvertToString(reader_uctlsobso1p("work_description"), False, "") 
' ##                                 OrderData.progress = Helper_Convert.ConvertToString(reader_uctlsobso1p("progress"), False, "") 
' ##                                 OrderData.writeable_h_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_order"), False) 
' ##                                 OrderData.writeable_b_order = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_order"), False) 
' ##                                 OrderData.writeable_h_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_aufmass"), False) 
' ##                                 OrderData.writeable_b_aufmass = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_aufmass"), False) 
' ##                                 OrderData.writeable_h_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_freigabe"), False) 
' ##                                 OrderData.writeable_b_freigabe = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_freigabe"), False) 
' ##                                 OrderData.writeable_h_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_h_abbau"), False) 
' ##                                 OrderData.writeable_b_abbau = Helper_Convert.ConvertToBoolean(reader_uctlsobso1p("writeable_b_abbau"), False) 
' ##                                 OrderData.order_created_by = Helper_Convert.ConvertToString(reader_uctlsobso1p("order_created_by"), False, "") 
' ##                                 OrderData.order_created_date = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_created_date"), Nothing) 
' ##                                 OrderData.order_date_abbau = Helper_Convert.ConvertToDate(reader_uctlsobso1p("order_date_abbau"), Nothing) 
' ## 
' ##                                 query1 = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
' ##                                 query1 = query1 & "`customer_id` LIKE ?customer_id? "
' ##                                 query1 = query1 & ";"
' ##                                 fmtbx1bcc2p.cmd.CommandText = query1
' ##                                 fmtbx1bcc2p.cmd.Parameters.Clear()
' ##                                 fmtbx1bcc2p.cmd.Parameters.AddWithValue("?customer_id?", OrderData.customer_id)
' ##                                 'Debug.Print(clsHelperDB.ParameterQuery(fmtbx1bcc2p))
' ##                                 Dim display_name As String = ""
' ##                                 Using reader_fmtbx1bcc2p As MySqlDataReader = fmtbx1bcc2p.cmd.ExecuteReader
' ##                                     While reader_fmtbx1bcc2p.Read()
' ##                                         Application.DoEvents()
' ##                                         display_name = Helper_Convert.ConvertToString(reader_fmtbx1bcc2p("display_name"), False, "") 
' ##                                     End While
' ##                                 End Using
' ## 
' ##                                 lvi.Text = OrderData.order_id.ToString
' ##                                 lvi.Tag = OrderData
' ##                                 lvsi1.Text = OrderData.best_nr & "." & OrderData.best_nr1
' ##                                 lvi.SubItems.Add(lvsi1)
' ##                                 lvsi2.Text = display_name
' ##                                 lvi.SubItems.Add(lvsi2)
' ##                                 lvsi3.Text = OrderData.construction
' ##                                 lvi.SubItems.Add(lvsi3)
' ##                                 lvsi4.Text = OrderData.site
' ##                                 lvi.SubItems.Add(lvsi4)
' ##                                 lvsi5.Text = OrderData.place
' ##                                 lvi.SubItems.Add(lvsi5)
' ##                                 lvsi6.Text = Format(OrderData.order_date, "yyyy-MM-dd")
' ##                                 lvi.SubItems.Add(lvsi6)
' ##                                 Lv_ListFoundOrders.Items.Add(lvi)
' ##                             End While
' ##                         End Using
' ##                         Lv_ListFoundOrders.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
' ##                         Lv_ListFoundOrders.EndUpdate()
' ##                     End If
' ##                 End Using
' ##             End Using
' ##             If Lv_ListFoundOrders.Items.Count > 0 Then
' ##                 Cb_Last30Orders.Checked = True
' ##             End If
' ##         Catch ex As Exception
' ##             call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
' ## If Helper.IsIDE() Then Stop
' ##         End Try
' ##         Call EnableControls(True)
' ##         CircularProgress1.IsRunning = False
' ##         CircularProgress1.Visible = False
' ## 
' ##     End Sub
' ## ' ##     Private Sub Btn_RefreshList_Click(sender As Object, e As EventArgs) Handles Btn_RefreshList.Click
' ##         If Cb_Search.Checked Then
' ##             Call Btn_SearchOrder_Click(sender, e)
' ##         ElseIf Cb_Last30Days.Checked Then
' ##             Call Cb_Last30Days_CheckedChanged(sender, e)
' ##         ElseIf Cb_Last30Orders.Checked Then
' ##             Call Cb_Last30Orders_CheckedChanged(sender, e)
' ##         End If
' ##     End Sub
' ## ' ## 
End Class
