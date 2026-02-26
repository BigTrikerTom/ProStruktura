Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Order

#Region "Properties"

#End Region

#Region "Form"
    Private Shared Sub frmMDI_Order_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using FormMain As New frmMain
                Using FormMDI_Order As New frmMDI_Order
                    FormMDI_Order.Opacity = 0
                    Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
                    Helper_Invoke.Invoke_RibbonPanel_Enabled(FormMain.RibbonPanel1, False)
                    FormMDI_Order.WindowState = FormWindowState.Maximized
                    ' ---------- Hintergund aller Labels setzen --------------------------------------------------
                    Call Helper.SetCtrlBackground(FormMDI_Order, GetType(LabelX))
                    Call Helper.SetCtrlBackground(FormMDI_Order, GetType(CheckBoxX))

                    Dim sd As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_Order"), 0)
                    FormMDI_Order.SplitContainer_Order.SplitterDistance = sd
                    Helper_Invoke.Invoke_RibbonPanel_Enabled(FormMain.RibbonPanel1, True)
                    Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

                    FormMDI_Order.Opacity = 1

                End Using
            End Using

            'Me.Show()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMDI_Order_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Using FormMain As New frmMain
                Application.DoEvents()
                Call InitForm()
                '##     AddHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
                If Helper.IsIDE Then
                    '##         Helper_InvokeLocal.Invoke_Uctl_SearchOrder_PreSelect(Uctl_SearchOrder_EditOrder, frmMain.Test_best_nr)
                End If
                HelperLocal.CloseWaitForm = True

            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub InitForm()
        Dim cbl_office As New List(Of ComboBoxEx)

        Try
            '##       Helper_InvokeLocal.Invoke_Uctl_SearchOrder(Uctl_SearchOrder_EditOrder, "Auftrag bearbeiten", "öffnen", clsLoadLists.CustomerList(True), clsLoadLists.OrderList, clsstructures.CheckBoxUctlSearchOrder.Last30Orders)
            Helper_Invoke.Invoke_Control_Enabled(Cbb_NewOrderCustomer, False)
            Helper_Invoke.Invoke_Control_Enabled(Btn_CreateNewOrder, False)

            Dim cbil As New List(Of ComboItem)
            For Each office As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                Dim cbi As New ComboItem
                cbi.Text = office.name
                cbi.Tag = office
                cbil.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_NewOrderOffice)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_NewOrderOffice)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_NewOrderOffice, cbil)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_NewOrderOffice)
            If Cbb_NewOrderOffice.Items.Count > 0 Then
                Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(Cbb_NewOrderOffice, 0)
            End If

            '##     Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Uctl_SearchOrder_EditOrder.Cbb_EditOrderOffice)
            '##     Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Uctl_SearchOrder_EditOrder.Cbb_EditOrderOffice)
            '##     Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Uctl_SearchOrder_EditOrder.Cbb_EditOrderOffice, cbil)
            '##     Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Uctl_SearchOrder_EditOrder.Cbb_EditOrderOffice)


            '##     Helper_InvokeLocal.Invoke_Uctl_SearchOrder_LimitOrderCount(Uctl_SearchOrder_EditOrder, Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "ShowMaxOrders"), 0) )

            For Each cbb As ComboBoxEx In cbl_office
                If cbb.Items.Count > 0 Then
                    Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(cbb, 0)
                End If
            Next

            '##      Helper_InvokeLocal.Invoke_Uctl_SearchOrder_Tb_SearchFor_Focus(Uctl_SearchOrder_EditOrder)


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub frmMDI_Order_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Dim sd As Integer = SplitContainer_Order.SplitterDistance
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_Order", sd)
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            '##      RemoveHandler Uctl_SearchOrder_old.UC_Btn_OpenOrderClick, AddressOf BtnOpenOrderClick
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_CreateOrder, True)
        End Using
    End Sub
#End Region


    Private Sub Cbb_NewOrderOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_NewOrderOffice.SelectedIndexChanged
        Dim office_id As Integer = 0
        Dim cbi As New ComboItem
        Dim query As String = ""
        Dim total As Integer = 0
        Try
            '##      Uctl_SearchOrder_EditOrder.CircularProgress_IsRunning = True
            '##      Uctl_SearchOrder_EditOrder.CircularProgress_Visible = True
            cbi = CType(Cbb_NewOrderOffice.SelectedItem, ComboItem)
            Dim cbi_tag As TimeShare_SearchOrders.SearchOrders.OfficeData = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
            office_id = cbi_tag.office_id
            Dim Result As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
            Result = clsLoadLists.CustomerList(True).FindAll(Function(p1)
                                                                 Return p1.office_id = office_id
                                                             End Function)
            Using fmcnoosic1p As New clsDBconnect
                If fmcnoosic1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_NewOrderCustomer)
                    Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_NewOrderCustomer)
                    For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In Result
                        query = "SELECT COUNT(*) as `total` FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query = query & "`office_id` = ?office_id? AND "
                        query = query & "`customer_id` = ?customer_id? "
                        query = query & ";"
                        fmcnoosic1p.cmd.CommandText = query
                        fmcnoosic1p.cmd.Parameters.Clear()
                        Dim cbi1 As New ComboItem
                        cbi1 = CType(Cbb_NewOrderOffice.SelectedItem, ComboItem)
                        fmcnoosic1p.cmd.Parameters.AddWithValue("?office_id?", office_id)
                        fmcnoosic1p.cmd.Parameters.AddWithValue("?customer_id?", Customer.customer_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcnoosic1p))
                        total = 0
                        Using reader_fmcnoosic1p As MySqlDataReader = fmcnoosic1p.cmd.ExecuteReader
                            While reader_fmcnoosic1p.Read()
                                Application.DoEvents()
                                total = Helper_Convert.ConvertToInteger(reader_fmcnoosic1p("total"), 0)
                            End While
                        End Using

                        Dim new_cbi As New ComboItem
                        If total = 1 Then
                            new_cbi.Text = Customer.display_name & " (" & CStr(total) & " Auftrag)"
                        Else
                            new_cbi.Text = Customer.display_name & " (" & CStr(total) & " Aufträge)"
                        End If
                        new_cbi.Tag = Customer
                        Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_NewOrderCustomer, new_cbi)
                    Next
                    Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_NewOrderCustomer)
                End If
            End Using
            Cbb_NewOrderCustomer.Enabled = True
            '##    Uctl_SearchOrder_EditOrder.CircularProgress_Visible = False
            '##    Uctl_SearchOrder_EditOrder.CircularProgress_IsRunning = False
            Cbb_NewOrderCustomer.Focus()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Cbb_NewOrderCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_NewOrderCustomer.SelectedIndexChanged
        Btn_CreateNewOrder.Enabled = True
    End Sub
    Private Sub Btn_CreateNewOrder_Click(sender As Object, e As EventArgs) Handles Btn_CreateNewOrder.Click
        Try
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "ein neuer Auftrag wird angelegt")
                '##       Uctl_SearchOrder_EditOrder.CircularProgress_IsRunning = True
                '##       Uctl_SearchOrder_EditOrder.CircularProgress_Visible = True

                Cbb_NewOrderOffice.Enabled = False
                Cbb_NewOrderCustomer.Enabled = False
                Btn_CreateNewOrder.Enabled = False
                '##         Uctl_SearchOrder_EditOrder.Enabled = False

                Using FormEditOrder As New frmEditOrder
                    FormEditOrder.frmEditOrder_action = frmEditOrder.OrderEditAction.CreateNew
                End Using
                Dim OrderOffice As New TimeShare_SearchOrders.SearchOrders.OfficeData
                Dim OrderCustomer As New TimeShare_SearchOrders.SearchOrders.CustomerData
                Dim cbi1 As New ComboItem
                cbi1 = CType(Cbb_NewOrderOffice.SelectedItem, ComboItem)
                Dim OfficeTag As TimeShare_SearchOrders.SearchOrders.OfficeData = CType(cbi1.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                OrderOffice = clsLoadLists.OfficeList.Find(Function(p1)
                                                               Return p1.office_id = CInt(OfficeTag.office_id)
                                                           End Function)
                Dim cbi2 As New ComboItem
                cbi2 = CType(Cbb_NewOrderCustomer.SelectedItem, ComboItem)
                Dim CustomerTag As TimeShare_SearchOrders.SearchOrders.CustomerData = CType(cbi2.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                OrderCustomer = clsLoadLists.CustomerList(True).Find(Function(p1)
                                                                         Return p1.customer_id = CustomerTag.customer_id
                                                                     End Function)

                Using dlg_frmEditOrder As New frmEditOrder
                    dlg_frmEditOrder.NewOrderOffice = OfficeTag
                    dlg_frmEditOrder.NewOrderCustomer = CustomerTag
                    '##     Uctl_SearchOrder_EditOrder.CircularProgress_Visible = False
                    '##     Uctl_SearchOrder_EditOrder.CircularProgress_IsRunning = False
                    dlg_frmEditOrder.ShowDialog(Me)
                End Using
                Cbb_NewOrderOffice.Text = ""
                Cbb_NewOrderCustomer.Text = ""
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")

                Cbb_NewOrderOffice.Enabled = True
                Cbb_NewOrderCustomer.Enabled = True
                Btn_CreateNewOrder.Enabled = True
                '##     Uctl_SearchOrder_EditOrder.Enabled = True
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Sub BtnOpenOrderClick(ByVal id As Integer, ByVal order_id As Integer, ByVal best_nr As String, ByVal best_nr1 As String)
        Dim customer_id As Integer = 0

        Try
            Using FormMain As New frmMain
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Auftrag wird geöffnet.")
                Me.Enabled = False
                Dim query_fmbooc1p As String = ""
                Using fmbooc1p As New clsDBconnect
                    If fmbooc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbooc1p = "Select `customer_id` As customer FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query_fmbooc1p = query_fmbooc1p & "`id` = ?id? "
                        query_fmbooc1p = query_fmbooc1p & ";"
                        fmbooc1p.cmd.CommandText = query_fmbooc1p
                        fmbooc1p.cmd.Parameters.Clear()
                        fmbooc1p.cmd.Parameters.AddWithValue("?id?", id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbooc1p))
                        customer_id = CInt(fmbooc1p.cmd.ExecuteScalar)
                    End If
                End Using
                Dim Result As New TimeShare_SearchOrders.SearchOrders.CustomerData
                Result = clsLoadLists.CustomerList(True).Find(Function(p1)
                                                                  Return p1.customer_id = customer_id
                                                              End Function)
                Using dlg_frmEditOrder As New frmEditOrder
                    dlg_frmEditOrder.Index = id
                    dlg_frmEditOrder.frmEditOrder_action = frmEditOrder.OrderEditAction.Edit
                    dlg_frmEditOrder.NewOrderCustomer = Result
                    HelperLocal.WriteHistory(order_id, "Auftrag wird zum Bearbeiten geöffnet.", "", "", "", "", False)
                    dlg_frmEditOrder.ShowDialog(Me)
                End Using
                Me.Enabled = True
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub

    Private Shared Sub SplitContainer_Order_SplitterMoved(sender As Object, e As SplitterEventArgs) Handles SplitContainer_Order.SplitterMoved
        'Dim sd As Integer = SplitContainer_Order.SplitterDistance
        'Helper.SelectWriteSettingsTo( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Splitter_Order", sd)
    End Sub

End Class