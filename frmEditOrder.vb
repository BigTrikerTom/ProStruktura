Imports System.Drawing
Imports System.Threading
Imports DevComponents
Imports DevComponents.AdvTree
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.DotNetBar.SuperGrid.Style
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports DevComponents.Editors.DateTimeAdv
Imports log4net
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports CustomMessageBox
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmEditOrder

    Private AktOrder As New clsLoadLists.OrderData
    Private OrderRegieList As New List(Of clsLoadLists.OrderDataRegie)
    Private OrderMaterialList As New List(Of clsLoadLists.OrderDataMaterial)
    Private customer_id As Integer = 0
    Private HasChanges As Boolean = False
    Private frmStartWait As New frmWait
    Private StilLoading As Boolean = True

    Public Enum OrderEditAction
        CreateNew
        Edit
    End Enum

#Region "Properties"
    Private _index As Integer
    Public Property Index() As Integer
        Get
            Return _index
        End Get
        Set(ByVal value As Integer)
            _index = value
        End Set
    End Property
    Private _frmEditOrder_action As New OrderEditAction
    Public Property frmEditOrder_action As OrderEditAction
        Get
            Return _frmEditOrder_action
        End Get
        Set(ByVal value As ProStruktura.frmEditOrder.OrderEditAction)
            _frmEditOrder_action = value
        End Set
    End Property
    Private _newOrderOffice As TimeShare_SearchOrders.SearchOrders.OfficeData
    Public Property NewOrderOffice() As TimeShare_SearchOrders.SearchOrders.OfficeData
        Get
            Return _newOrderOffice
        End Get
        Set(ByVal value As TimeShare_SearchOrders.SearchOrders.OfficeData)
            _newOrderOffice = value
            LabelX4.Tag = _newOrderOffice
        End Set
    End Property
    Private _newOrderCustomer As TimeShare_SearchOrders.SearchOrders.CustomerData
    Public Property NewOrderCustomer() As TimeShare_SearchOrders.SearchOrders.CustomerData
        Get
            Return _newOrderCustomer
        End Get
        Set(ByVal value As TimeShare_SearchOrders.SearchOrders.CustomerData)
            _newOrderCustomer = value
            Tb_Purchaser.Tag = _newOrderCustomer
        End Set
    End Property
#End Region

#Region "Form"
    Private Sub frmEditOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Schrift As  Font= New Font("Arial", 10, FontStyle.Regular)
        Try
            StilLoading = True
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
            Using FormChangePassword As new frmChangePassword
                PictureBox_CompanyLogo.Image = formChangePassword.CompanyInfo.CompanyLogo
            End Using
            
            Btn_SaveGoOn.Visible = False
            Helper_Invoke.Invoke_ButtonItem_Visible(BtnI_SaveGoOn, False)
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))

            Call ClearFields()
            Stc_WorkDescription.Tabs.Clear()

            '! Elemente ja nach Lizenz aktivieren
            Dim FormMain As New frmMain
            Call clsCheckLicense.ActivateControlsByLicense(FormMain)

            Dim GroupHeaderStyle As New GroupHeaderVisualStyle
            GroupHeaderStyle.TextColor = Color.Blue
            Schrift = New Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            GroupHeaderStyle.Font = Schrift

            Dim LeaveOrderOpen As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LeaveOrderOpen", Helper.VarTypeEnu.Type_Boolean), False)
            If IsNothing(LeaveOrderOpen) Then
                LeaveOrderOpen = True
            End If
            Helper_Invoke.Invoke_SwitchButtonItem_Value(SwBtn_LeaveOrderOpen, LeaveOrderOpen)

            Split_EditOrder.SplitterDistance = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Split_EditOrder_Distance", Helper.VarTypeEnu.Type_Integer), 0)
            If Split_EditOrder.SplitterDistance < 150 Then
                Split_EditOrder.SplitterDistance = 160
            End If
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_WorkingHours)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_Material)
            SGC_WorkingHours.PrimaryGrid.DefaultVisualStyles.GroupHeaderStyles.Default = GroupHeaderStyle
            SGC_Material.PrimaryGrid.DefaultVisualStyles.GroupHeaderStyles.Default = GroupHeaderStyle

            Me.Enabled = False
            Me.Show()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        StilLoading = False
    End Sub
    Private Sub frmEditOrder_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim feol1p_query As String = ""
        Dim order_id As Integer = 0
        Dim office_id As Integer = 0
        Dim fmt As String = "0000"
        Try
            If _frmEditOrder_action = OrderEditAction.Edit Then
                Tb_Purchaser.Text = NewOrderCustomer.display_name
                Tb_Purchaser.Tag = NewOrderCustomer
                Stc_WorkDescription.Visible = True
                LabelX29.Visible = True

                ComboBoxEx1.BeginUpdate()
                ComboBoxEx1.Items.Clear()

                Dim cbi As New ComboItem
                For Each Personal As clsLoadLists.PersonalData In clsLoadLists.PersonalList(true)
                    Application.DoEvents()
                    If Personal.active Then
                        cbi = New ComboItem
                        cbi.Text = Personal.fullname
                        cbi.Tag = Personal.id
                        ComboBoxEx1.Items.Add(cbi)
                    End If
                Next
                ComboBoxEx1.EndUpdate()

                Using feol1p As New clsDBconnect
                    If feol1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        feol1p_query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        feol1p_query = feol1p_query & "`id` = ?id? "
                        feol1p_query = feol1p_query & ";"
                        feol1p.cmd.CommandText = feol1p_query
                        feol1p.cmd.Parameters.Clear()
                        feol1p.cmd.Parameters.AddWithValue("?id?", _index)
                        'Debug.Print(Helper.Parameterfeol1p_query(feol1p))
                        Using reader_feol1p As MySqlDataReader = feol1p.cmd.ExecuteReader
                            While reader_feol1p.Read()
                                Application.DoEvents()
                                order_id = Helper_Convert.ConvertToInteger(reader_feol1p("order_id"), 0)
                                customer_id = Helper_Convert.ConvertToInteger(reader_feol1p("customer_id"), 0)
                                office_id = Helper_Convert.ConvertToInteger(reader_feol1p("office_id"), 0)
                                NewOrderOffice = clsLoadLists.OfficeList.Find(Function(p1)
                                                                     Return p1.office_id = office_id
                                                                 End Function)
                            End While
                        End Using
                        feol1p_query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        feol1p_query = feol1p_query & "`purchaser` NOT LIKE ?purchaser? "
                        feol1p_query = feol1p_query & "GROUP BY `purchaser` "
                        feol1p_query = feol1p_query & " ORDER BY `purchaser` ASC "
                        feol1p_query = feol1p_query & ";"
                        feol1p.cmd.CommandText = feol1p_query
                        feol1p.cmd.Parameters.Clear()
                        feol1p.cmd.Parameters.AddWithValue("?purchaser?", "")
                        'Debug.Print(Helper.Parameterfeol1p_query(feol1p))
                        Dim PurchaserList As New AutoCompleteStringCollection
                        Using reader_feol1p As MySqlDataReader = feol1p.cmd.ExecuteReader
                            While reader_feol1p.Read()
                                Application.DoEvents()
                                PurchaserList.Add(Helper_Convert.ConvertToString(reader_feol1p("purchaser"), False, ""))
                            End While
                        End Using
                        Tb_Customer.AutoCompleteCustomSource = PurchaserList
                    End If
                End Using

                OrderRegieList = clsLoadLists.LoadOrderRegieList(order_id)
                OrderMaterialList = clsLoadLists.LoadOrderMaterialList(order_id)

                AktOrder = clsLoadLists.LoadOrderData(order_id)

                'Call PopulateFields(AktOrder)
                Call AddRows2GridControl_SGC_WorkingHours(OrderRegieList)
                Call AddRows2GridControl_SGC_Material(OrderMaterialList)

                Dim KwList0 As List(Of String) = clsLoadLists.GetDistinctFromOrderRegieList(OrderRegieList)
                Dim KwList1 As List(Of String) = clsLoadLists.GetDistinctFromOrderMaterialList(OrderMaterialList)
                Dim KwList As List(Of String) = KwList0
                KwList.AddRange(KwList1)
                KwList = clsLoadLists.GetDistinctFromStringList(KwList)

                KwList.Sort()

                Stc_WorkDescription.Tabs.Clear()

                Dim newTab As New SuperTabItem
                Dim NewPanel As New SuperTabControlPanel
                Dim newTextbox As New TextBoxX()
                Using feol1p As New clsDBconnect
                    If feol1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        For Each KW As String In KwList
                            newTab = New SuperTabItem
                            newTab = Stc_WorkDescription.CreateTab(KW)
                            newTab.Name = "KW_" & KW
                            newTab.Tag = KW
                            NewPanel = New SuperTabControlPanel
                            NewPanel = DirectCast(newTab.AttachedControl, SuperTabControlPanel)
                            NewPanel.Name = "Pan_" & "KW_" & KW
                            newTextbox = New TextBoxX()
                            newTextbox.Location = New Point(0, 0)
                            newTextbox.Name = "TbKw_" & KW
                            newTextbox.Multiline = True
                            newTextbox.WordWrap = True
                            newTextbox.Dock = DockStyle.Fill
                            newTextbox.Margin = New System.Windows.Forms.Padding(3)
                            newTextbox.Border.BorderColor = Color.Black

                            feol1p_query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                            feol1p_query = feol1p_query & "`order_id` = ?order_id? AND "
                            feol1p_query = feol1p_query & "`kw` = ?kw? "
                            feol1p_query = feol1p_query & ";"
                            feol1p.cmd.CommandText = feol1p_query
                            feol1p.cmd.Parameters.Clear()
                            feol1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                            feol1p.cmd.Parameters.AddWithValue("?kw?", KW)
                            'Debug.Print(Helper.Parameterfeol1p_query(feol1p))
                            Using reader_feol1p As MySqlDataReader = feol1p.cmd.ExecuteReader
                                While reader_feol1p.Read()
                                    Application.DoEvents()
                                    newTextbox.Text = Helper_Convert.ConvertToString(reader_feol1p("text"), False, "")
                                End While
                            End Using

                            AddHandler newTextbox.TextChanged, AddressOf Me.TextBoxChanged
                            NewPanel.Padding = New System.Windows.Forms.Padding(3)
                            NewPanel.Controls.Add(newTextbox)
                        Next
                        Stc_WorkDescription.Tabs.Sort()

                    End If
                End Using



            ElseIf _frmEditOrder_action = OrderEditAction.CreateNew Then
                LabelX4.Text = NewOrderOffice.name
                LabelX4.Tag = NewOrderOffice
                Tb_Purchaser.Text = NewOrderCustomer.display_name
                Tb_Purchaser.Tag = NewOrderCustomer
                customer_id = NewOrderCustomer.customer_id
                Stc_WorkDescription.Visible = False
                LabelX29.Visible = False

                Dim CreateOrderId1 As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId1"), False)
                Dim CreateOrderId2 As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId2"), False)
                Dim CreateOrderContinuingFrom As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderContinuingFrom"), 0)
                Dim CreateOrderDigits1 As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits1"), 0)
                Dim CreateOrderDigits2 As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits2"), 0)

                Using feol1p As New clsDBconnect
                    If feol1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        If CreateOrderId1 Then
                            fmt = New String("0"c, CreateOrderDigits1)
                            feol1p_query = "SELECT MAX(`order_id`) AS order_id FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                            feol1p_query = feol1p_query & "`order_id` LIKE ?order_id? "
                            feol1p_query = feol1p_query & ";"
                            feol1p.cmd.CommandText = feol1p_query
                            feol1p.cmd.Parameters.Clear()
                            feol1p.cmd.Parameters.AddWithValue("?order_id?", Format(Now, "yyyy") & "%")
                            Debug.Print(clsHelperDB.ParameterQuery(feol1p))
                            order_id = Helper_Convert.ConvertToInteger(feol1p.cmd.ExecuteScalar, 0)
                            'Dim lfdnr As Integer = Helper_Convert.ConvertToInteger(Mid(order_id.ToString, 3), 0) 
                            If order_id > 0 Then
                                order_id += 1
                            Else
                                Dim lfdnr As Integer = 1
                                order_id = CInt(Format(Now, "yyyy") & lfdnr.ToString(fmt))
                            End If
                        Else
                            fmt = New String("0"c, CreateOrderDigits2)
                            feol1p_query = "SELECT MAX(`order_id`) AS order_id FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                            feol1p_query = feol1p_query & "`order_id` > ?order_id? "
                            feol1p_query = feol1p_query & ";"
                            feol1p.cmd.CommandText = feol1p_query
                            feol1p.cmd.Parameters.Clear()
                            feol1p.cmd.Parameters.AddWithValue("?order_id?", CreateOrderContinuingFrom)
                            'debug.print(clsHelperDB.ParameterQuery(feol1p))
                            order_id = Helper_Convert.ConvertToInteger(feol1p.cmd.ExecuteScalar, 0)
                            If order_id > 0 Then
                                order_id += 1
                            Else
                                Dim lfdnr As Integer = CreateOrderContinuingFrom
                                order_id = CInt(lfdnr.ToString(fmt))
                            End If

                        End If

                        Lbl_OrderId.Text = order_id.ToString
                        Index = order_id
                    End If
                End Using
                Tb_ExternalOrderIdNumber.Text = "001"
                Dti_OrderDate.Value = Now
                AktOrder.progress = "new"
                AktOrder.order_date = Now
                Dti_TimeOfSupply.Value = Nothing
                DateTimeInput3.Value = Nothing
            End If

            Dim Result As New List(Of clsLoadLists.MaterialListDef)
            Result = clsLoadLists.materialList.FindAll(Function(p1)
                                               Return p1.customer_id = customer_id
                                           End Function)
            'clsLoadLists.MaterialList = Result

            AktOrder.order_id = order_id
            AktOrder.office_id = NewOrderOffice.office_id
            AktOrder.office = NewOrderOffice.name
            AktOrder.customer_id = NewOrderCustomer.customer_id
            AktOrder.customer_name = NewOrderCustomer.display_name

            For Each tab As SuperTabItem In Stc_WorkDescription.Tabs
                tab.StartsNewTabLine = False
                tab.BeginGroup = False
            Next

            Call PopulateFields(AktOrder)

            Me.Enabled = True
            Lbl_Headline.Text = "Auftrag"
            Btn_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
            BtnI_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
            Btn_SaveGoOn.Visible = True
            Helper_Invoke.Invoke_ButtonItem_Visible(BtnI_SaveGoOn, True)

            Btn_Save.Enabled = False
            Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_Save, False)
            Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_SaveGoOn, True)

            Me.Refresh()

            Call changed(True)

            Call Helper_Logger.writelog(Level.Info, "Der Auftrag " & order_id & " wurde zur Bearbeitung geöffnet.")

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub ClearFields()
        Dim allTxt As New List(Of Control)
        For Each TextBox As TextBoxX In Helper.FindControlRecursive(allTxt, Me, GetType(TextBoxX))
            TextBox.Text = ""
            TextBox.Tag = Nothing
            'Debug.Print(TextBox.Name)
        Next
        allTxt = New List(Of Control)
        For Each ComboBox As ComboBoxEx In Helper.FindControlRecursive(allTxt, Me, GetType(ComboBoxEx))
            ComboBox.Items.Clear()
            ComboBox.Text = ""
            ComboBox.Tag = Nothing
            'Debug.Print(ComboBox.Name)
        Next
        ListBoxAdv1.Items.Clear()
        ListBoxAdv1.Tag = Nothing
        SGC_WorkingHours.GetSelectedRows.Clear()
        SGC_Material.GetSelectedRows.Clear()
    End Sub
#End Region
#Region "SuperGridControl"
#Region "SuperGridControl (SGC_WorkingHours)"
    Private Sub SGC_WorkingHours_CellClick(sender As Object, e As GridCellClickEventArgs) Handles SGC_WorkingHours.CellClick

        Dim TransferEditRegie As New clsstructures.TransferEditRegieDef
        Try
            Dim Col As Integer = e.GridCell.ColumnIndex
            Dim Row As Integer = e.GridCell.RowIndex
            Dim GridEntry As New clsLoadLists.OrderDataRegie
            GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataRegie)
            If Col = 1 Then 'Edit
                HelperLocal.popupNotifier("Bearbeiten", "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.")
                Call Helper_Logger.writelog(Level.Debug, "Ein Regieeintrag vom Auftrag " & Lbl_OrderId.Text & " wird bearbeitet.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.", "", "", "", "", False)
                'If Not String.IsNullOrEmpty(GridEntry.employee_name) Then
                    Call EditActiveRow(GridEntry, e)
                'End If
            ElseIf Col = 2 Then 'Copy
                HelperLocal.popupNotifier("Bearbeiten", "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird dupliziert und zum Bearbeiten geöffnet.")
                Call Helper_Logger.writelog(Level.Debug, "Ein Regieeintrag vom Auftrag " & Lbl_OrderId.Text & " wird dupliziert.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird dupliziert und zum Bearbeiten geöffnet.", "", "", "", "", False)
                'If Not String.IsNullOrEmpty(GridEntry.employee_name) Then
                    Call CopyActiveRow(GridEntry, e)
                'End If
            ElseIf Col = 3 Then 'Delete
                HelperLocal.popupNotifier("Bearbeiten", "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird gelöscht.")
                Call Helper_Logger.writelog(Level.Debug, "Ein Regieeintrag vom Auftrag " & Lbl_OrderId.Text & " wird gelöscht.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Der Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird gelöscht.", "", "", "", "", False)
                'If Not String.IsNullOrEmpty(GridEntry.employee_name) Then
                    Call DeleteActiveRow(GridEntry, e)
                'End If
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SGC_WorkingHours_CellDoubleClick(sender As Object, e As GridCellDoubleClickEventArgs) Handles SGC_WorkingHours.CellDoubleClick
        Dim TransferEditRegie As New clsstructures.TransferEditRegieDef
        Try
            Dim Col As Integer = e.GridCell.ColumnIndex
            Dim Row As Integer = e.GridCell.RowIndex
            Dim GridEntry As New clsLoadLists.OrderDataRegie
            GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataRegie)
            If Col >= 1 Then 'Edit
                HelperLocal.popupNotifier("Bearbeiten", "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.")
                Call Helper_Logger.writelog(Level.Debug, "Ein Regieeintrag vom Auftrag " & Lbl_OrderId.Text & " wird bearbeitet.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Regieeintrag " & GridEntry.employee_name & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.", "", "", "", "", False)
                'If Not String.IsNullOrEmpty(GridEntry.employee_name) Then
                    Call EditActiveRow(GridEntry, e)
                'End If
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub DeleteActiveRow(ByVal OrderRegie As clsLoadLists.OrderDataRegie, e As GridCellClickEventArgs)
        Dim ParamQuery As String = ""
        Dim query_feodar1p As String = ""
        Dim TotalDirectedHour As Integer =  0
        Dim TotalWorkDescription As Integer = 0
        Dim QueryResultInteger As Integer = 0

        Try
            Select Case MessageBoxEx.Show(Me, "Den Eintrag" & Environment.NewLine & Environment.NewLine & New String(Chr(151), 20) & Environment.NewLine & OrderRegie.employee_name & Environment.NewLine & Environment.NewLine & OrderRegie.KW & Environment.NewLine & New String(Chr(151), 20) & Environment.NewLine & "endgültig löschen?", "Eintrag löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                    Using feodar1p As New clsDBconnect
                        If feodar1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_feodar1p = "SELECT count(*) as `TotalDirectedHour` FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                            query_feodar1p = query_feodar1p & "`order_id` LIKE ?order_id? AND "
                            query_feodar1p = query_feodar1p & "`KW` LIKE ?KW? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderRegie.order_id)
                            feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderRegie.KW)
                            Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            TotalDirectedHour = Helper_Convert.ConvertToInteger(feodar1p.cmd.ExecuteScalar, 0)

                            query_feodar1p = "SELECT count(*) as `TotalWorkDescription` FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                            query_feodar1p = query_feodar1p & "`order_id` LIKE ?order_id? and"
                            query_feodar1p = query_feodar1p & "`KW` LIKE ?KW? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderRegie.order_id)
                            feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderRegie.KW)
                            Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            TotalWorkDescription = Helper_Convert.ConvertToInteger(feodar1p.cmd.ExecuteScalar, 0)
                            If TotalDirectedHour <= TotalWorkDescription Then
                                Select Case MessageBoxEx.Show(Me, "Sie löschen gerade den letzten Eintrag für die Kalenderwoche " & OrderRegie.KW & "." & Environment.NewLine & "" & Environment.NewLine & "Soll die damit zusammenhängende Leistungsbeschreibung der Kalenderwoche " & OrderRegie.KW & " ebenfalls gelöscht werden?", "Leistungsbeschreibung", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                                    Case DialogResult.Yes
                                        query_feodar1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                                        query_feodar1p = query_feodar1p & "`order_id` = ?order_id? AND "
                                        query_feodar1p = query_feodar1p & "`KW` = ?KW? "
                                        query_feodar1p = query_feodar1p & ";"
                                        feodar1p.cmd.CommandText = query_feodar1p
                                        feodar1p.cmd.Parameters.Clear()
                                        feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderRegie.order_id)
                                        feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderRegie.KW)
                                        Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                                        ParamQuery = clsHelperDB.ParameterQuery(feodar1p)
                                        QueryResultInteger=feodar1p.cmd.ExecuteNonQuery
                                        If QueryResultInteger > 0 Then
                                            Call Helper_Logger.writelog(Level.Debug, "Die verwaiste Leistungsbeschreibung für die gelöschte KW " & OrderRegie.KW & " wurde erfolgreich aus dem Auftrag " & Lbl_OrderId.Text & " gelöscht.")
                                        Else
                                            Call Helper_Logger.writelog(Level.Debug, "Das Löschen der vie verwaiste Leistungsbeschreibung für die gelöschte KW " & OrderRegie.KW & " aus dem Auftrag " & Lbl_OrderId.Text & " ist fehl geschlagen." & Environment.NewLine & "Query: " & ParamQuery)
                                        End If
                                    Case DialogResult.No
                                End Select
                            End If

                            query_feodar1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                            query_feodar1p = query_feodar1p & "`id` = ?id? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?id?", OrderRegie.id)
                            'Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            ParamQuery = clsHelperDB.ParameterQuery(feodar1p)
                            Dim ri_del1 as integer = feodar1p.cmd.ExecuteNonQuery
                            If ri_del1 > 0 Then
                                SGC_WorkingHours.PrimaryGrid.ActiveRow.IsDeleted = True
                                SGC_WorkingHours.PrimaryGrid.PurgeDeletedRows()
                                Call Helper_Logger.writelog(Level.Debug, "Ein Regiestundeneintrag vom Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich gelöscht.")
                                HelperLocal.popupNotifier("Eintrag löschen", "Ein Regiestundeneintrag vom Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich gelöscht.")
                                Call MaterialChanged()
                            Else
                                Call Helper_Logger.writelog(Level.Debug, "Das Löschen des Regiestundeneintrags vom Auftrag " & Lbl_OrderId.Text & " ist fehl geschlagen." & Environment.NewLine & "Query: " & ParamQuery)
                            End If
                        End If
                    End Using
            End Select
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub EditActiveRow(ByVal OrderRegie As clsLoadLists.OrderDataRegie, e As GridCellClickEventArgs)
        Dim RetVal As New clsLoadLists.OrderDataRegie
        Dim Result As New List(Of clsLoadLists.MaterialListDef)
        Try
            Cursor = Cursors.WaitCursor
            Result = clsLoadLists.materialList.FindAll(Function(p1)
                                               Return p1.gruppe.ToLower = "regiestunden"
                                           End Function)

            Using dlg_frmEditDirectedHours As New frmEditDirectedHours
                dlg_frmEditDirectedHours.customer_id = AktOrder.customer_id
                dlg_frmEditDirectedHours.Feiertage = Helper.GetAlleFeiertageAsDate(True)
                dlg_frmEditDirectedHours.OrderRegie = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataRegie)
                dlg_frmEditDirectedHours.IsNew = False
                dlg_frmEditDirectedHours.ShowDialog(Me)
                RetVal = dlg_frmEditDirectedHours.OrderRegie
            End Using
            If RetVal.isReturn AndAlso (RetVal.Action = "inserted" OrElse RetVal.Action = "updated") Then
                e.GridCell.GridRow.Cells("GCol_Name").Value = RetVal.employee_name
                e.GridCell.GridRow.Cells("GCol_Qualifikation").Value = RetVal.qualification
                e.GridCell.GridRow.Cells("GCol_KW").Value = RetVal.KW
                e.GridCell.GridRow.Cells("GCol_Mo").Value = RetVal.monday_hour
                e.GridCell.GridRow.Cells("GCol_Di").Value = RetVal.tuesday_hour
                e.GridCell.GridRow.Cells("GCol_Mi").Value = RetVal.wednesday_hour
                e.GridCell.GridRow.Cells("GCol_Do").Value = RetVal.thursday_hour
                e.GridCell.GridRow.Cells("GCol_Fr").Value = RetVal.friday_hour
                e.GridCell.GridRow.Cells("GCol_Sa").Value = RetVal.saturday_hour
                e.GridCell.GridRow.Cells("GCol_So").Value = RetVal.sunday_hour
                e.GridCell.GridRow.Cells("GCol_HoursTotal").Value = RetVal.hour_total
                e.GridCell.GridRow.Cells("GCol_StdZuschlag").Value = RetVal.hourly_addition
                e.GridCell.GridRow.Cells("GCol_ZuschlagPercent").Value = RetVal.percent_addition
                e.GridCell.GridRow.Cells("GCol_Bemerkung").Value = RetVal.comment
                'e.GridCell.GridRow.Cells("GCol_Group").Value = RetVal
                'e.GridCell.GridRow.Cells("GCol_MaterialGroup").Value = RetVal
                e.GridCell.GridRow.Cells("GCol_From1Mo").Value = RetVal.monday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Mo").Value = RetVal.monday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Mo").Value = RetVal.monday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Mo").Value = RetVal.monday_n_to
                e.GridCell.GridRow.Cells("GCol_From1Di").Value = RetVal.tuesday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Di").Value = RetVal.tuesday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Di").Value = RetVal.tuesday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Di").Value = RetVal.tuesday_n_to
                e.GridCell.GridRow.Cells("GCol_From1Mi").Value = RetVal.wednesday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Mi").Value = RetVal.wednesday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Mi").Value = RetVal.wednesday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Mi").Value = RetVal.wednesday_n_to
                e.GridCell.GridRow.Cells("GCol_From1Do").Value = RetVal.thursday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Do").Value = RetVal.thursday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Do").Value = RetVal.thursday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Do").Value = RetVal.thursday_n_to
                e.GridCell.GridRow.Cells("GCol_From1Fr").Value = RetVal.friday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Fr").Value = RetVal.friday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Fr").Value = RetVal.friday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Fr").Value = RetVal.friday_n_to
                e.GridCell.GridRow.Cells("GCol_From1Sa").Value = RetVal.saturday_v_from
                e.GridCell.GridRow.Cells("GCol_To1Sa").Value = RetVal.saturday_v_to
                e.GridCell.GridRow.Cells("GCol_From2Sa").Value = RetVal.saturday_n_from
                e.GridCell.GridRow.Cells("GCol_To2Sa").Value = RetVal.saturday_n_to
                e.GridCell.GridRow.Cells("GCol_From1So").Value = RetVal.sunday_v_from
                e.GridCell.GridRow.Cells("GCol_To1So").Value = RetVal.sunday_v_to
                e.GridCell.GridRow.Cells("GCol_From2So").Value = RetVal.sunday_n_from
                If Not IsNothing(e.GridCell.GridRow.Cells("GCol_To2So")) Then
                    e.GridCell.GridRow.Cells("GCol_To2So").Value = RetVal.sunday_n_to
                End If
                e.GridCell.GridRow.Tag = RetVal
                Dim id As Integer = RetVal.id
                Call Helper_Logger.writelog(Level.Debug, "Der Regiestundeneintrag " & RetVal.employee_name & ", " & RetVal.KW & " im Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich bearbeitet.")

                Call MaterialChanged()
            End If


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor = Cursors.Default
    End Sub
    Private Sub CopyActiveRow(ByVal OrderRegie As clsLoadLists.OrderDataRegie, e As GridCellClickEventArgs)
        Dim Result As New List(Of clsLoadLists.MaterialListDef)
        Dim RetVal As New clsLoadLists.OrderDataRegie
        Try
            Cursor = Cursors.WaitCursor
            Result = clsLoadLists.materialList.FindAll(Function(p1)
                                               Return p1.gruppe.ToLower = "regiestunden"
                                           End Function)

            Using dlg_frmEditDirectedHours As New frmEditDirectedHours
                dlg_frmEditDirectedHours.customer_id = AktOrder.customer_id
                dlg_frmEditDirectedHours.Feiertage = Helper.GetAlleFeiertageAsDate(True)
                OrderRegie.id = -1
                dlg_frmEditDirectedHours.OrderRegie = OrderRegie
                dlg_frmEditDirectedHours.IsNew = True
                dlg_frmEditDirectedHours.ShowDialog(Me)
                RetVal = dlg_frmEditDirectedHours.OrderRegie
            End Using
            If RetVal.isReturn AndAlso (RetVal.Action = "inserted" OrElse RetVal.Action = "updated") Then
                Call SaveAddWorkingHours(RetVal)
                HelperLocal.popupNotifier("Duplizieren", "Der Regieeintrag " & RetVal.employee_name & ", " & RetVal.KW & " wurde zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")
                Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_WorkingHours, "GCol_Group")
                Call Helper_Logger.writelog(Level.Debug, "Der Regieeintrag " & RetVal.employee_name & ", " & RetVal.KW & " wurde zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")
                Call MaterialChanged()
            End If


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
            Cursor = Cursors.Default
    End Sub
    Private Sub Btn_OrderAddWorkingHours_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddWorkingHours.Click
        Dim TransferEditRegie As New clsstructures.TransferEditRegieDef
        Dim RetVal As New clsLoadLists.OrderDataRegie
        Dim NewOrderregie As New clsLoadLists.OrderDataRegie
        Dim Result As New List(Of clsLoadLists.MaterialListDef)

        Try
            Cursor = Cursors.WaitCursor
            Call Helper_Logger.writelog(Level.Debug, "Ein Regieeintrag wird zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")
            HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Fenster zum Hinzufügen eines Regieeintrages wird geöffnet.", "", "", "", "", False)
            Result = clsLoadLists.materialList.FindAll(Function(p1)
                                               Return p1.gruppe.ToLower = "regiestunden"
                                           End Function)
            NewOrderregie.order_id = CInt(Lbl_OrderId.Text)

            Using dlg_frmEditDirectedHours As New frmEditDirectedHours
                dlg_frmEditDirectedHours.customer_id = AktOrder.customer_id
                dlg_frmEditDirectedHours.Feiertage = Helper.GetAlleFeiertageAsDate(True)
                dlg_frmEditDirectedHours.OrderRegie = NewOrderregie
                dlg_frmEditDirectedHours.IsNew = True
                Cursor = Cursors.Default
                dlg_frmEditDirectedHours.ShowDialog(Me)
                RetVal = dlg_frmEditDirectedHours.OrderRegie
            End Using
            If RetVal.isReturn AndAlso (RetVal.Action = "inserted" OrElse RetVal.Action = "updated") Then
                Call SaveAddWorkingHours(RetVal)
                If RetVal.Action = "inserted" Then
                    HelperLocal.popupNotifier("Speichern", "Der Regieeintrag " & RetVal.employee_name & ", " & RetVal.KW & " wurde zum Auftrag hinzugefügt.")
                Else
                    HelperLocal.popupNotifier("Speichern", "Der Regieeintrag " & RetVal.employee_name & ", " & RetVal.KW & " wurde im Auftrag gespeichert.")
                End If
                Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_WorkingHours, "GCol_Group")
                Call Helper_Logger.writelog(Level.Debug, "Der Regieeintrag " & RetVal.employee_name & ", " & RetVal.KW & " wurde zum Auftrag hinzugefügt.")
                Call MaterialChanged()
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor = Cursors.Default
    End Sub
    Private Sub SaveAddWorkingHours(ByVal DirectedHours As clsLoadLists.OrderDataRegie)
        Try
            Dim NewRow As New GridRow
            Dim DldExportedSymbol As Char = Nothing
            Dim DldExportedSymbolColor As Color = Nothing
            Dim BackColor1 As New Color
            Dim BackColor2 As New Color
            Dim Result As New clsLoadLists.MaterialGroupListDef
            Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                Return p1.group_id = DirectedHours.group_id
                                            End Function)
            If Not IsNothing(Result.id) Then
                BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
            Else
                BackColor2 = Color.White
            End If
            BackColor1 = Color.White
            NewRow = Helper_SgcAddCell.addCell(NewRow, "", DldExportedSymbol, DldExportedSymbolColor)    'Symbol
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.employee_name, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.qualification, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.KW, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.monday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.tuesday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.wednesday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.thursday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.friday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.saturday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.sunday_hour.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.hour_total.ToString("0.00"), "", True, Color.DarkGreen,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.hourly_addition.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.percent_addition.ToString("0.00"), "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.comment, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, "Für Kalenderwoche:   " & DirectedHours.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            'NewRow = Helper_SgcAddCell.addCell(NewRow, "Regiestunden", "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.monday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.monday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.monday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.monday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.tuesday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.tuesday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.tuesday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.tuesday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.wednesday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.wednesday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.wednesday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.wednesday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.thursday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.thursday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.thursday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.thursday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.friday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.friday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.friday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.friday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.saturday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.saturday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.saturday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.saturday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.sunday_v_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.sunday_v_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.sunday_n_from, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, DirectedHours.sunday_n_to, "", False, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
            NewRow.Tag = DirectedHours
            Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_WorkingHours, NewRow)
            SGC_WorkingHours.Refresh()
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
#End Region
#Region "SuperGridControl (SGC_Material)"
    Private Sub SGC_Material_CellClick(sender As Object, e As GridCellClickEventArgs) Handles SGC_Material.CellClick
        Dim Col As Integer = e.GridCell.ColumnIndex
        Dim Row As Integer = e.GridCell.RowIndex
        Try
            If Col = 1 Then 'Edit
                Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wird bearbeitet.")
                Dim GridEntry As New clsLoadLists.OrderDataMaterial
                GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataMaterial)
                HelperLocal.popupNotifier("Bearbeiten", "Der Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.", "", "", "", "", False)
                If Not String.IsNullOrEmpty(GridEntry.sku_extern) Then
                    Call EditActiveRow(GridEntry, e)
                End If
            ElseIf Col = 2 Then 'Copy
                Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wird kopiert.")
                Dim GridEntry As New clsLoadLists.OrderDataMaterial
                GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataMaterial)
                HelperLocal.popupNotifier("Bearbeiten", "Der Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird dupliziert und zum Bearbeiten geöffnet.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird dupliziert und zum Bearbeiten geöffnet.", "", "", "", "", False)
                If Not String.IsNullOrEmpty(GridEntry.sku_extern) Then
                    Call CopyActiveRow(GridEntry, e)
                End If
            ElseIf Col = 3 Then 'Delete
                Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wird gelöscht.")
                Dim GridEntry As New clsLoadLists.OrderDataMaterial
                GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataMaterial)
                HelperLocal.popupNotifier("Bearbeiten", "Der Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird gelöscht.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird gelöscht.", "", "", "", "", False)
                If Not String.IsNullOrEmpty(GridEntry.sku_extern) Then
                    Call DeleteActiveRow(GridEntry, e)
                End If
            End If
            Call MaterialChanged()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SGC_Material_CellDoubleClick(sender As Object, e As GridCellDoubleClickEventArgs) Handles SGC_Material.CellDoubleClick
        Dim Col As Integer = e.GridCell.ColumnIndex
        Dim Row As Integer = e.GridCell.RowIndex
        Try
            If Col >= 1 Then 'Edit
                Application.DoEvents()
                Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wird bearbeitet.")
                Dim GridEntry As New clsLoadLists.OrderDataMaterial
                GridEntry = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataMaterial)
                HelperLocal.popupNotifier("Bearbeiten", "Der Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.")
                HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Materialeintrag " & GridEntry.sel_material & ", KW " & GridEntry.KW & " wird zum Bearbeiten geöffnet.", "", "", "", "", False)
                If Not String.IsNullOrEmpty(GridEntry.sku_extern) Then
                    Call EditActiveRow(GridEntry, e)
                End If
                Call MaterialChanged()
            End If
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub DeleteActiveRow(ByVal OrderMaterial As clsLoadLists.OrderDataMaterial, e As GridCellClickEventArgs)
        Dim ParamQuery As String = ""
        Dim query_feodar1p As String = "" 
        Dim TotalMaterial As Integer = 0
        Dim TotalWorkDescription As Integer = 0
        Dim QueryResultInteger As Integer = 0

        Try
            Select Case MessageBoxEx.Show(Me, "Den Eintrag" & Environment.NewLine & Environment.NewLine & New String(Chr(151), 20) & Environment.NewLine & OrderMaterial.sel_material & Environment.NewLine & Environment.NewLine & OrderMaterial.DateFrom.ToString("dd.MM.yyyy HH:mm:ss") & " bis " & OrderMaterial.DateTo.ToString("dd.MM.yyyy HH:mm:ss") & Environment.NewLine & New String(Chr(151), 20) & Environment.NewLine & "endgültig löschen?", "Eintrag löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                    Using feodar1p As New clsDBconnect
                        If feodar1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_feodar1p = "SELECT count(*) as `TotalMaterial` FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                            query_feodar1p = query_feodar1p & "`order_id` LIKE ?order_id? AND "
                            query_feodar1p = query_feodar1p & "`KW` LIKE ?KW? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderMaterial.order_id)
                            feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderMaterial.KW)
                            'Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            TotalMaterial = Helper_Convert.ConvertToInteger(feodar1p.cmd.ExecuteScalar, 0)

                            query_feodar1p = "SELECT count(*) as `TotalWorkDescription` FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                            query_feodar1p = query_feodar1p & "`order_id` LIKE ?order_id? and"
                            query_feodar1p = query_feodar1p & "`KW` LIKE ?KW? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderMaterial.order_id)
                            feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderMaterial.KW)
                            'Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            TotalWorkDescription = Helper_Convert.ConvertToInteger(feodar1p.cmd.ExecuteScalar, 0)
                            If TotalMaterial <= TotalWorkDescription Then
                                Select Case MessageBoxEx.Show(Me, "Sie löschen gerade den letzten Eintrag für die Kalenderwoche " & OrderMaterial.KW & "." & Environment.NewLine & "" & Environment.NewLine & "Soll die damit zusammenhängende Leistungsbeschreibung der Kalenderwoche " & OrderMaterial.KW & " ebenfalls gelöscht werden?", "Leistungsbeschreibung", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                                    Case DialogResult.Yes
                                        query_feodar1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                                        query_feodar1p = query_feodar1p & "`order_id` = ?order_id? AND "
                                        query_feodar1p = query_feodar1p & "`KW` = ?KW? "
                                        query_feodar1p = query_feodar1p & ";"
                                        feodar1p.cmd.CommandText = query_feodar1p
                                        feodar1p.cmd.Parameters.Clear()
                                        feodar1p.cmd.Parameters.AddWithValue("?order_id?", OrderMaterial.order_id)
                                        feodar1p.cmd.Parameters.AddWithValue("?KW?", OrderMaterial.KW)
                                        'Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                                        ParamQuery = clsHelperDB.ParameterQuery(feodar1p)
                                        QueryResultInteger=feodar1p.cmd.ExecuteNonQuery
                                        If QueryResultInteger > 0 Then
                                            Call Helper_Logger.writelog(Level.Debug, "Die verwaiste Leistungsbeschreibung für die gelöschte KW " & OrderMaterial.KW & " wurde erfolgreich aus dem Auftrag " & Lbl_OrderId.Text & " gelöscht.")
                                        Else
                                            Call Helper_Logger.writelog(Level.Debug, "Das Löschen der vie verwaiste Leistungsbeschreibung für die gelöschte KW " & OrderMaterial.KW & " aus dem Auftrag " & Lbl_OrderId.Text & " ist fehl geschlagen." & Environment.NewLine & "Query: " & ParamQuery)
                                        End If

                                    Case DialogResult.No
                                End Select

                            End If
                            query_feodar1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                            query_feodar1p = query_feodar1p & "`id` = ?id? "
                            query_feodar1p = query_feodar1p & ";"
                            feodar1p.cmd.CommandText = query_feodar1p
                            feodar1p.cmd.Parameters.Clear()
                            feodar1p.cmd.Parameters.AddWithValue("?id?", OrderMaterial.id)
                            'Debug.Print(clsHelperDB.ParameterQuery(feodar1p))
                            ParamQuery = clsHelperDB.ParameterQuery(feodar1p)
                            feodar1p.cmd.ExecuteNonQuery
                            If QueryResultInteger > 0 Then
                                SGC_Material.PrimaryGrid.ActiveRow.IsDeleted = True
                                SGC_Material.PrimaryGrid.PurgeDeletedRows()
                                Call MaterialChanged()
                                Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich gelöscht.")
                                HelperLocal.popupNotifier("Löschen", "Ein Materialeintrag vom Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich gelöscht.")
                            Else
                                Call Helper_Logger.writelog(Level.Debug, "Das Löschen des Materialeintrags vom Auftrag " & Lbl_OrderId.Text & " ist fehl geschlagen." & Environment.NewLine & "Query: " & ParamQuery)
                            End If
                        End If
                    End Using
            End Select
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CopyActiveRow(ByVal OrderMaterial As clsLoadLists.OrderDataMaterial, e As GridCellClickEventArgs)
        Dim NewOrderMaterial As New clsLoadLists.OrderDataMaterial
        Try
            Cursor = Cursors.WaitCursor
            Using dlg_frmEditMaterial As New frmEditMaterial
                dlg_frmEditMaterial.customer_id = AktOrder.customer_id
                dlg_frmEditMaterial.MaterialGroupList = clsLoadLists.materialGroupList
                dlg_frmEditMaterial.Material = clsLoadLists.materialList
                OrderMaterial.id = -1
                dlg_frmEditMaterial.OrderMaterial = OrderMaterial
                dlg_frmEditMaterial.IsNew = True
                dlg_frmEditMaterial.AddNew = True
                dlg_frmEditMaterial.ShowDialog(Me)
                NewOrderMaterial = dlg_frmEditMaterial.OrderMaterial
            End Using
            If NewOrderMaterial.isReturn AndAlso (NewOrderMaterial.Action = "inserted" OrElse NewOrderMaterial.Action = "updated") Then
                Dim AddMat As New clsstructures.AddMaterialRowDef

                Dim BackColor1 As New Color
                Dim BackColor2 As New Color
                Dim Result As New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                    Return p1.group_id = NewOrderMaterial.group_id
                                                End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White
                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                If NewOrderMaterial.isDldExportet Then
                    DldExportedSymbol = ChrW(&HF046)
                    DldExportedSymbolColor = Color.Red
                Else
                End If

                Dim ResultM As New clsLoadLists.MaterialGroupListDef
                ResultM = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                     Return p1.group_id = NewOrderMaterial.group_id
                                                 End Function)


                AddMat.BackColor1 = BackColor1
                AddMat.BackColor2 = BackColor2
                AddMat.beschreibung1 = NewOrderMaterial.beschreibung1
                AddMat.DateFrom = NewOrderMaterial.DateFrom
                AddMat.DateTo = NewOrderMaterial.DateTo
                AddMat.KW = NewOrderMaterial.KW
                AddMat.DldExportedSymbol = DldExportedSymbol
                AddMat.DldExportedSymbolColor = DldExportedSymbolColor
                AddMat.einheit = NewOrderMaterial.einheit
                AddMat.employee = NewOrderMaterial.employee
                AddMat.faktor01 = NewOrderMaterial.faktor01
                AddMat.group_id = NewOrderMaterial.group_id
                AddMat.ImgCopy = My.Resources.edit_16
                AddMat.ImgEdit = My.Resources.copy_16
                AddMat.ImgTrash = My.Resources.trash_full_16
                AddMat.MaterialGroup = ResultM.name
                AddMat.preis = NewOrderMaterial.preis
                AddMat.sel_material = NewOrderMaterial.sel_material
                AddMat.sel_menge = NewOrderMaterial.sel_menge
                AddMat.sku_extern = NewOrderMaterial.sku_extern
                AddMat.OrderMaterial = NewOrderMaterial
                Call AddMaterialRow(AddMat)
                Call Helper_Logger.writelog(Level.Debug, "Auftrag " & Lbl_OrderId.Text & " ==> Der Materialeintrag " & OrderMaterial.sel_material & " wurde erfolgreich zu " & NewOrderMaterial.sel_material & " kopiert.")
                HelperLocal.popupNotifier("Duplizieren", "Auftrag " & Lbl_OrderId.Text & " ==> Der Materialeintrag " & OrderMaterial.sel_material & " wurde erfolgreich zu " & NewOrderMaterial.sel_material & " kopiert.")

                Call MaterialChanged()
            End If
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor = Cursors.Default
    End Sub
    Private Sub EditActiveRow(ByVal OrderMaterial As clsLoadLists.OrderDataMaterial, e As GridCellClickEventArgs)
        Dim NewOrderMaterial As New clsLoadLists.OrderDataMaterial
        Try
            Cursor = Cursors.WaitCursor
            Using dlg_frmEditMaterial As New frmEditMaterial
                dlg_frmEditMaterial.customer_id = AktOrder.customer_id
                dlg_frmEditMaterial.MaterialGroupList = clsLoadLists.materialGroupList
                dlg_frmEditMaterial.Material = clsLoadLists.materialList
                dlg_frmEditMaterial.OrderMaterial = CType(e.GridCell.GridRow.Tag, clsLoadLists.OrderDataMaterial)
                dlg_frmEditMaterial.Order = AktOrder
                dlg_frmEditMaterial.IsNew = False
                dlg_frmEditMaterial.AddNew = False
                dlg_frmEditMaterial.ShowDialog(Me)
                NewOrderMaterial = dlg_frmEditMaterial.OrderMaterial
            End Using
            If NewOrderMaterial.isReturn AndAlso (NewOrderMaterial.Action = "inserted" OrElse NewOrderMaterial.Action = "updated") Then
                e.GridCell.GridRow.Cells("GCol_Position").Value = NewOrderMaterial.sku_extern
                e.GridCell.GridRow.Cells("GCol_DateFrom").Value = NewOrderMaterial.DateFrom
                e.GridCell.GridRow.Cells("GCol_DateTo").Value = NewOrderMaterial.DateTo
                e.GridCell.GridRow.Cells("GCol_KW").Value = NewOrderMaterial.KW
                e.GridCell.GridRow.Cells("GCol_Name").Value = NewOrderMaterial.employee
                e.GridCell.GridRow.Cells("GCol_Faktor").Value = NewOrderMaterial.faktor01
                e.GridCell.GridRow.Cells("GCol_Bezeichnung").Value = NewOrderMaterial.sel_material
                e.GridCell.GridRow.Cells("GCol_Comment").Value = NewOrderMaterial.beschreibung1
                e.GridCell.GridRow.Cells("GCol_Price").Value = NewOrderMaterial.preis
                e.GridCell.GridRow.Cells("GCol_Einheit").Value = NewOrderMaterial.einheit
                e.GridCell.GridRow.Cells("GCol_Menge").Value = NewOrderMaterial.sel_menge
                e.GridCell.GridRow.Tag = NewOrderMaterial
                Call Helper_Logger.writelog(Level.Debug, "Der Materialeintrag " & NewOrderMaterial.sel_material & " im Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich bearbeitet.")
                HelperLocal.popupNotifier("Bearbeiten", "Der Materialeintrag " & NewOrderMaterial.sel_material & " im Auftrag " & Lbl_OrderId.Text & " wurde erfolgreich bearbeitet.")
                Call MaterialChanged()
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor = Cursors.Default
    End Sub
    Private Sub Btn_OrderAddMaterial_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddMaterial.Click
        Dim NewOrderMaterial As New clsLoadLists.OrderDataMaterial
        Try
            Cursor = Cursors.WaitCursor
            Call Helper_Logger.writelog(Level.Debug, "Ein Materialeintrag wird zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")
            HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Fenster zum Hinzufügen eines Materialeintrages wird geöffnet.", "", "", "", "", False)
            Using dlg_frmEditMaterial As New frmEditMaterial
                dlg_frmEditMaterial.customer_id = AktOrder.customer_id
                dlg_frmEditMaterial.MaterialGroupList = clsLoadLists.materialGroupList
                dlg_frmEditMaterial.Material = clsLoadLists.materialList
                dlg_frmEditMaterial.OrderMaterial = NewOrderMaterial
                dlg_frmEditMaterial.Order = AktOrder
                dlg_frmEditMaterial.AddNew = True
                dlg_frmEditMaterial.IsNew = True
                dlg_frmEditMaterial.ShowDialog(Me)
                NewOrderMaterial = dlg_frmEditMaterial.OrderMaterial
            End Using
            If NewOrderMaterial.isReturn AndAlso (NewOrderMaterial.Action = "inserted" OrElse NewOrderMaterial.Action = "updated") Then
                Dim AddMat As New clsstructures.AddMaterialRowDef

                Dim BackColor1 As New Color
                Dim BackColor2 As New Color
                Dim Result As New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                    Return p1.group_id = NewOrderMaterial.group_id
                                                End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White
                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                If NewOrderMaterial.isDldExportet Then
                    DldExportedSymbol = ChrW(&HF046)
                    DldExportedSymbolColor = Color.Red
                Else
                End If

                Dim ResultM As New clsLoadLists.MaterialGroupListDef
                ResultM = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                     Return p1.group_id = NewOrderMaterial.group_id
                                                 End Function)


                AddMat.BackColor1 = BackColor1
                AddMat.BackColor2 = BackColor2
                AddMat.beschreibung1 = NewOrderMaterial.beschreibung1
                AddMat.DateFrom = NewOrderMaterial.DateFrom
                AddMat.DateTo = NewOrderMaterial.DateTo
                AddMat.DldExportedSymbol = DldExportedSymbol
                AddMat.DldExportedSymbolColor = DldExportedSymbolColor
                AddMat.einheit = NewOrderMaterial.einheit
                AddMat.employee = NewOrderMaterial.employee
                AddMat.faktor01 = NewOrderMaterial.faktor01
                AddMat.group_id = NewOrderMaterial.group_id
                AddMat.ImgCopy = My.Resources.edit_16
                AddMat.ImgEdit = My.Resources.copy_16
                AddMat.ImgTrash = My.Resources.trash_full_16
                AddMat.MaterialGroup = ResultM.name
                AddMat.preis = NewOrderMaterial.preis
                AddMat.sel_material = NewOrderMaterial.sel_material
                AddMat.sel_menge = NewOrderMaterial.sel_menge
                AddMat.sku_extern = NewOrderMaterial.sku_extern
                AddMat.OrderMaterial = NewOrderMaterial
                Call AddMaterialRow(AddMat)
                Call Helper_Logger.writelog(Level.Debug, "Der Materialeintrag " & NewOrderMaterial.sel_material & " wurde zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")
                HelperLocal.popupNotifier("Hinzufügen", "Der Materialeintrag " & NewOrderMaterial.sel_material & " wurde zum Auftrag " & Lbl_OrderId.Text & " hinzugefügt.")

                Call MaterialChanged()
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor = Cursors.Default
    End Sub
    Private Sub SaveAddMaterial(ByVal NewOrderMaterial As clsLoadLists.OrderDataMaterial)
        Try
            Dim WeekList As New List(Of String)
            Dim query As String = ""
            If NewOrderMaterial.isReturn Then
                'a = Format(NewOrderMaterial.DateFrom, "yyyy-MM-dd")
                'b = Format(NewOrderMaterial.DateTo, "yyyy-MM-dd")
                If Format(NewOrderMaterial.DateFrom, "yyyy-MM-dd") <> Format(NewOrderMaterial.DateTo, "yyyy-MM-dd") Then
                    Dim offset As Integer = 0
                    Dim newdate As Date = NewOrderMaterial.DateFrom
                    Do
                        newdate = DateAdd(DateInterval.Day, 1, newdate)
                        'Debug.Print(newdate & " - " & NewOrderMaterial.DateTo)
                        If newdate > NewOrderMaterial.DateTo Then
                            Exit Do
                        End If
                        Dim newweek As String = Format(newdate, "yyyy") & "-W" & Format(Helper.getWeekNumber(newdate), "00")

                        Dim Result As String = ""
                        Result = WeekList.Find(Function(p1)
                                                   Return p1.ToUpper = newweek.ToUpper
                                               End Function)
                        If Result = "" Then
                            WeekList.Add(newweek)
                        End If
                    Loop
                Else
                    Dim newweek As String = Format(NewOrderMaterial.DateFrom, "yyyy") & "-W" & Format(Helper.getWeekNumber(NewOrderMaterial.DateFrom), "00")
                    WeekList.Add(newweek)
                End If

                Dim WeekStartDate As New Date
                Dim WeekEndDate As New Date
                For Each Week As String In WeekList
                    WeekStartDate = New Date
                    WeekEndDate = New Date
                    WeekStartDate = Helper.GetWeekStartDate(CInt(Mid(Week, 1, 4)), CInt(Mid(Week, 7)))
                    WeekEndDate = DateAdd(DateInterval.Day, 7, WeekStartDate)
                    Dim YearWeekFrom As String = Format(NewOrderMaterial.DateFrom, "yyyy") & "-W" & Format(Helper.getWeekNumber(NewOrderMaterial.DateFrom), "00")
                    Dim YearWeekTo As String = Format(NewOrderMaterial.DateTo, "yyyy") & "-W" & Format(Helper.getWeekNumber(NewOrderMaterial.DateTo), "00")
                    If YearWeekFrom = Week Then
                        WeekStartDate = NewOrderMaterial.DateFrom
                    End If
                    If YearWeekTo = Week Then
                        WeekEndDate = NewOrderMaterial.DateTo
                    End If

                    Dim BackColor1 As New Color
                    Dim BackColor2 As New Color
                    Dim Result As New clsLoadLists.MaterialGroupListDef
                    Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                        Return p1.group_id = NewOrderMaterial.group_id
                                                    End Function)
                    If Not IsNothing(Result.id) Then
                        BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                    Else
                        BackColor2 = Color.White
                    End If
                    BackColor1 = Color.White

                    Dim ResultM As New clsLoadLists.MaterialGroupListDef
                    ResultM = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                         Return p1.group_id = NewOrderMaterial.group_id
                                                     End Function)
                    Dim NewRow As New GridRow
                    Dim DldExportedSymbol As Char = Nothing
                    Dim DldExportedSymbolColor As Color = Nothing
                    NewRow = Helper_SgcAddCell.addCell(NewRow, "", DldExportedSymbol, DldExportedSymbolColor)    'Symbol
                    NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.sku_extern, "", True, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, WeekStartDate.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, WeekEndDate.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.employee, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.faktor01.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.sel_material, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.beschreibung1, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.preis.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.einheit, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, NewOrderMaterial.sel_menge.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, "Material", "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow = Helper_SgcAddCell.addCell(NewRow, "Materialgruppe: " & CStr(ResultM.name), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                    NewRow.Tag = NewOrderMaterial
                    '! OrderMaterial ==> 
                    Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_Material, NewRow)

                    Using feosgc2cc1p As New clsDBconnect
                        If feosgc2cc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_material & "` SET "
                            query = query & "`id` = null, "
                            query = query & "`office_id` = ?office_id?, "
                            query = query & "`customer_id` = ?customer_id?, "
                            query = query & "`order_id` = ?order_id?, "
                            query = query & "`group_id` = ?group_id?, "
                            query = query & "`sku_extern` = ?sku_extern?, "
                            query = query & "`KW` = ?KW?, "
                            query = query & "`DateFrom` = ?DateFrom?, "
                            query = query & "`DateTo` = ?DateTo?, "
                            query = query & "`employee_id` = ?employee_id?, "
                            query = query & "`faktor01` = ?faktor01?, "
                            query = query & "`sel_material` = ?sel_material?, "
                            query = query & "`beschreibung1` = ?beschreibung1?, "
                            query = query & "`preis` = ?preis?, "
                            query = query & "`einheit` = ?einheit?, "
                            query = query & "`sel_menge` = ?sel_menge? "
                            query = query & ";"
                            feosgc2cc1p.cmd.CommandText = query
                            feosgc2cc1p.cmd.Parameters.Clear()
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?office_id?", CType(LabelX4.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData).office_id)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?customer_id?", CType(Tb_Purchaser.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData).customer_id)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?group_id?", NewOrderMaterial.group_id)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?sku_extern?", NewOrderMaterial.sku_extern)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?KW?", Week)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?DateFrom?", WeekStartDate)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?DateTo?", WeekEndDate)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?employee_id?", NewOrderMaterial.employee_id)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?faktor01?", NewOrderMaterial.faktor01)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?sel_material?", NewOrderMaterial.sel_material)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?beschreibung1?", NewOrderMaterial.beschreibung1)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?preis?", NewOrderMaterial.preis)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?einheit?", NewOrderMaterial.einheit)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?sel_menge?", NewOrderMaterial.sel_menge)
                            feosgc2cc1p.cmd.Parameters.AddWithValue("?id?", NewOrderMaterial.id)
                            'Debug.Print(clsHelperDB.ParameterQuery(feosgc2cc1p))
                            'x feosgc2cc1p.cmd.ExecuteNonQuery
                        End If
                    End Using
                Next

            End If
            Call changed()
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
#End Region
    Private Sub AddRows2GridControl(ByVal OrderRegieList1 As List(Of clsLoadLists.OrderDataRegie), ByVal OrderMaterialList1 As List(Of clsLoadLists.OrderDataMaterial))
        Dim BackColor1 As New Color
        Dim BackColor2 As New Color
        Dim Result As New clsLoadLists.MaterialGroupListDef

        Try
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_WorkingHours)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(SGC_WorkingHours)
            For Each OrderRegie As clsLoadLists.OrderDataRegie In OrderRegieList1
                BackColor1 = New Color
                BackColor2 = New Color
                Result = New clsLoadLists.MaterialGroupListDef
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
                NewRow = Helper_SgcAddCell.addCell(NewRow, "", DldExportedSymbol, DldExportedSymbolColor)    'Symbol
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.employee_name, "", True, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.qualification, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                Dim Std1 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.monday_v_from, OrderRegie.monday_v_to, OrderRegie.monday_n_from, OrderRegie.monday_n_to)
                Dim Std2 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.tuesday_v_from, OrderRegie.tuesday_v_to, OrderRegie.tuesday_n_from, OrderRegie.tuesday_n_to)
                Dim Std3 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.wednesday_v_from, OrderRegie.wednesday_v_to, OrderRegie.wednesday_n_from, OrderRegie.wednesday_n_to)
                Dim Std4 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.thursday_v_from, OrderRegie.thursday_v_to, OrderRegie.thursday_n_from, OrderRegie.thursday_n_to)
                Dim Std5 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.friday_v_from, OrderRegie.friday_v_to, OrderRegie.friday_n_from, OrderRegie.friday_n_to)
                Dim Std6 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.saturday_v_from, OrderRegie.saturday_v_to, OrderRegie.saturday_n_from, OrderRegie.saturday_n_to)
                Dim Std7 As Helper.TimeAddReturn = Helper.TimeDiff(OrderRegie.sunday_v_from, OrderRegie.sunday_v_to, OrderRegie.sunday_n_from, OrderRegie.sunday_n_to)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std1.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std2.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std3.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std4.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std5.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std6.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Std7.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                Dim Hours As Integer = Std1.Minutes + Std2.Minutes + Std3.Minutes + Std4.Minutes + Std5.Minutes + Std6.Minutes + Std7.Minutes
                Dim sTime As String = New TimeSpan(0, Hours, 0).ToString.Substring(0, 5)
                NewRow = Helper_SgcAddCell.addCell(NewRow, sTime, "", True, Color.DarkGreen, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.hourly_addition.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.percent_addition.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.comment, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, "Für Kalenderwoche: " & OrderRegie.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                Dim ResultR As New clsLoadLists.MaterialGroupListDef
                ResultR = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                  Return p1.group_id = OrderRegie.group_id
                                                              End Function)
                NewRow = Helper_SgcAddCell.addCell(NewRow, CStr(ResultR.name), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_WorkingHours, NewRow)
                NewRow.Tag = OrderRegie
            Next
            Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_WorkingHours, "GCol_Group")
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(SGC_WorkingHours)

            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_Material)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(SGC_Material)
            For Each OrderMaterial As clsLoadLists.OrderDataMaterial In OrderMaterialList1
                BackColor1 = New Color
                BackColor2 = New Color
                Result = New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                 Return p1.group_id = OrderMaterial.group_id
                                                             End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White
                Dim NewRow As New GridRow
                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                NewRow = Helper_SgcAddCell.addCell(NewRow, "", DldExportedSymbol, DldExportedSymbolColor)    'Symbol
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.sku_extern, "", True, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.DateFrom.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.DateTo.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.employee, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.faktor01.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.sel_material, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.beschreibung1, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.preis.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.einheit, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderMaterial.sel_menge.ToString, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, "Material", "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                Dim ResultM As New clsLoadLists.MaterialGroupListDef
                ResultM = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                  Return p1.group_id = OrderMaterial.group_id
                                                              End Function)
                NewRow = Helper_SgcAddCell.addCell(NewRow, "Materialgruppe: " & CStr(ResultM.name), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow.Tag = OrderMaterial
                '! OrderMaterial ==> 
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_Material, NewRow)
            Next
            Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_Material, "GCol_MaterialGroup")
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(SGC_Material)
            SGC_Material.PrimaryGrid.GroupHeaderHeight = 22
            Call changed()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub AddRows2GridControl_SGC_WorkingHours(ByVal OrderRegieList1 As List(Of clsLoadLists.OrderDataRegie))
        Dim BackColor1 As New Color
        Dim BackColor2 As New Color
        Dim Result As New clsLoadLists.MaterialGroupListDef

        Try
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(SGC_WorkingHours)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_WorkingHours)
            For Each OrderRegie As clsLoadLists.OrderDataRegie In OrderRegieList1
                BackColor1 = New Color
                BackColor2 = New Color
                Result = New clsLoadLists.MaterialGroupListDef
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
                NewRow = Helper_SgcAddCell.addCell(NewRow, "", DldExportedSymbol, DldExportedSymbolColor)    'Symbol
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.employee_name, "", True, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.qualification, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'Dim Std1 As TimeAddReturn = Helper.TimeDiff(OrderRegie.monday_v_from, OrderRegie.monday_v_to, OrderRegie.monday_n_from, OrderRegie.monday_n_to)
                'Dim Std2 As TimeAddReturn = Helper.TimeDiff(OrderRegie.tuesday_v_from, OrderRegie.tuesday_v_to, OrderRegie.tuesday_n_from, OrderRegie.tuesday_n_to)
                'Dim Std3 As TimeAddReturn = Helper.TimeDiff(OrderRegie.wednesday_v_from, OrderRegie.wednesday_v_to, OrderRegie.wednesday_n_from, OrderRegie.wednesday_n_to)
                'Dim Std4 As TimeAddReturn = Helper.TimeDiff(OrderRegie.thursday_v_from, OrderRegie.thursday_v_to, OrderRegie.thursday_n_from, OrderRegie.thursday_n_to)
                'Dim Std5 As TimeAddReturn = Helper.TimeDiff(OrderRegie.friday_v_from, OrderRegie.friday_v_to, OrderRegie.friday_n_from, OrderRegie.friday_n_to)
                'Dim Std6 As TimeAddReturn = Helper.TimeDiff(OrderRegie.saturday_v_from, OrderRegie.saturday_v_to, OrderRegie.saturday_n_from, OrderRegie.saturday_n_to)
                'Dim Std7 As TimeAddReturn = Helper.TimeDiff(OrderRegie.sunday_v_from, OrderRegie.sunday_v_to, OrderRegie.sunday_n_from, OrderRegie.sunday_n_to)

                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std1.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std2.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std3.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std4.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std5.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std6.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, Std7.Hours, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                'Dim Hours As Integer = Std1.Minutes + Std2.Minutes + Std3.Minutes + Std4.Minutes + Std5.Minutes + Std6.Minutes + Std7.Minutes
                'Dim sTime As String = New TimeSpan(0, Hours, 0).ToString.Substring(0, 5)
                'NewRow = Helper_SgcAddCell.addCell(NewRow, sTime, "", True, Color.DarkGreen, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)



                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_hour.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)

                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.hour_total.ToString("0.00"), "", True, Color.DarkGreen, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.hourly_addition.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.percent_addition.ToString("0.00"), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.comment, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, "Für Kalenderwoche:   " & OrderRegie.KW, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                Dim ResultR As New clsLoadLists.MaterialGroupListDef
                ResultR = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                  Return p1.group_id = OrderRegie.group_id
                                                              End Function)
                NewRow = Helper_SgcAddCell.addCell(NewRow, CStr(ResultR.name), "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.monday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.tuesday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.wednesday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.thursday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.friday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.saturday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_v_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_v_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_n_from, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, OrderRegie.sunday_n_to, "", False, Color.Black, BackColor1, BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_WorkingHours, NewRow)
                NewRow.Tag = OrderRegie
            Next
            'For Each row As GridRow In SGC_WorkingHours.PrimaryGrid.Rows
            '    Helper_Invoke.Invoke_SuperGridControl_Cell_Value(SGC_WorkingHours, row, 0, row.RowIndex)
            'Next
            Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_WorkingHours, "GCol_Group")
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(SGC_WorkingHours)
            Call changed()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub AddRows2GridControl_SGC_Material(ByVal OrderMaterialList1 As List(Of clsLoadLists.OrderDataMaterial))
        Dim BackColor1 As New Color
        Dim BackColor2 As New Color
        Dim Result As New clsLoadLists.MaterialGroupListDef
        Try
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(SGC_Material)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(SGC_Material)
            For Each OrderMaterial As clsLoadLists.OrderDataMaterial In OrderMaterialList1
                BackColor1 = New Color
                BackColor2 = New Color
                Result = New clsLoadLists.MaterialGroupListDef
                Result = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                 Return p1.group_id = OrderMaterial.group_id
                                                             End Function)
                If Not IsNothing(Result.id) Then
                    BackColor2 = ColorTranslator.FromHtml(Result.bkgcolor)
                Else
                    BackColor2 = Color.White
                End If
                BackColor1 = Color.White
                Dim DldExportedSymbol As Char = Nothing
                Dim DldExportedSymbolColor As Color = Nothing
                If OrderMaterial.isDldExportet Then
                    DldExportedSymbol = ChrW(&HF046)
                    DldExportedSymbolColor = Color.Red
                Else
                End If

                Dim ResultM As New clsLoadLists.MaterialGroupListDef
                ResultM = clsLoadLists.MaterialGroupList.Find(Function(p1)
                                                                  Return p1.group_id = OrderMaterial.group_id
                                                              End Function)

                Dim AddMat As New clsStructures.AddMaterialRowDef
                AddMat.BackColor1 = BackColor1
                AddMat.BackColor2 = BackColor2
                AddMat.DldExportedSymbol = DldExportedSymbol
                AddMat.DldExportedSymbolColor = DldExportedSymbolColor
                AddMat.ImgEdit = My.Resources.edit_16
                AddMat.ImgCopy = My.Resources.copy_16
                AddMat.ImgTrash = My.Resources.trash_full_16
                AddMat.sku_extern = OrderMaterial.sku_extern
                AddMat.DateFrom = OrderMaterial.DateFrom
                AddMat.DateTo = OrderMaterial.DateTo
                AddMat.KW = OrderMaterial.KW
                AddMat.employee = OrderMaterial.employee
                AddMat.faktor01 = OrderMaterial.faktor01
                AddMat.sel_material = OrderMaterial.sel_material
                AddMat.beschreibung1 = OrderMaterial.beschreibung1
                AddMat.preis = OrderMaterial.preis
                AddMat.einheit = OrderMaterial.einheit
                AddMat.sel_menge = OrderMaterial.sel_menge
                AddMat.MaterialGroup = ResultM.name
                AddMat.OrderMaterial = OrderMaterial
                Call AddMaterialRow(AddMat)

            Next
            Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_Material, "GCol_MaterialGroup")
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(SGC_Material)
            SGC_Material.PrimaryGrid.GroupHeaderHeight = 22
            Call changed()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub AddMaterialRow(ByVal AddMaterialRow As clsStructures.AddMaterialRowDef)
        Try
            Dim NewRow As New GridRow
            NewRow = Helper_SgcAddCell.addCell(NewRow, "", AddMaterialRow.DldExportedSymbol, AddMaterialRow.DldExportedSymbolColor)
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.edit_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.copy_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, My.Resources.trash_full_16)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.sku_extern, "", True, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.DateFrom.ToString, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.DateTo.ToString, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.KW, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.employee, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.faktor01.ToString, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.sel_material, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.beschreibung1, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.preis.ToString, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleRight)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.einheit, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, AddMaterialRow.sel_menge.ToString, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleCenter)
            NewRow = Helper_SgcAddCell.addCell(NewRow, "Material", "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow = Helper_SgcAddCell.addCell(NewRow, "Materialgruppe: " & AddMaterialRow.MaterialGroup, "", False, Color.Black, AddMaterialRow.BackColor1, AddMaterialRow.BackColor2, 90,,,,,,, Style.Alignment.MiddleLeft)
            NewRow.Tag = AddMaterialRow.OrderMaterial
            '! OrderMaterial ==> Load Form
            Helper_Invoke.Invoke_SuperGridControl_Rows_Add(SGC_Material, NewRow)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
#End Region
#Region "Aufträge speichern"
    Private Function SaveOrder() As Boolean
        Dim query_feoso1p As String = ""
        Dim total As Integer = 0
        Dim localaction As String = ""
        AktOrder = New clsLoadLists.OrderData
        Dim QueryResultInteger As Integer = 0

        Try
            SuperValidator1.Validate()
            If SuperValidator1.LastFailedValidationResults.Count > 0 Then
                'For Each valid As ValidatorControlPair In SuperValidator1.LastFailedValidationResults
                '    a = valid.Control
                '    a = valid.Control.Name
                'Next
                Return False
                'Exit Function
            End If
            Btn_Save.Enabled = False
            AktOrder = CType(Lbl_Headline.Tag, clsLoadLists.OrderData)
            Using feoso1p As New clsDBconnect
                If feoso1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_feoso1p = "SELECT count(*) as `total` FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    query_feoso1p = query_feoso1p & "`order_id` = ?order_id? "
                    query_feoso1p = query_feoso1p & ";"
                    feoso1p.cmd.CommandText = query_feoso1p
                    feoso1p.cmd.Parameters.Clear()
                    feoso1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                    'Debug.Print(clsHelperDB.ParameterQuery(feoso1p))
                    Using reader_feoso1p As MySqlDataReader = feoso1p.cmd.ExecuteReader
                        While reader_feoso1p.Read()
                            Application.DoEvents()
                            total = Helper_Convert.ConvertToInteger(reader_feoso1p("total"), 0)
                            If total = 0 Then   '? Insert
                                localaction = "insert"
                            Else
                                localaction = "update"
                            End If
                        End While
                    End Using

                    If localaction = "insert" Then   '? Insert
                        query_feoso1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_main & "` ("
                        query_feoso1p = query_feoso1p & "`id`, "
                        query_feoso1p = query_feoso1p & "`office_id`, "
                        query_feoso1p = query_feoso1p & "`customer_id`, "
                        query_feoso1p = query_feoso1p & "`order_id`, "
                        query_feoso1p = query_feoso1p & "`best_nr`, "
                        query_feoso1p = query_feoso1p & "`best_nr1`, "
                        query_feoso1p = query_feoso1p & "`order_date`, "
                        query_feoso1p = query_feoso1p & "`customer_name`, "
                        query_feoso1p = query_feoso1p & "`purchaser`, "
                        query_feoso1p = query_feoso1p & "`gerbestnr`, "
                        query_feoso1p = query_feoso1p & "`site`, "
                        query_feoso1p = query_feoso1p & "`construction`, "
                        query_feoso1p = query_feoso1p & "`kontrakt_nr`, "
                        query_feoso1p = query_feoso1p & "`ger_order_nr`, "
                        query_feoso1p = query_feoso1p & "`subproject`, "
                        query_feoso1p = query_feoso1p & "`cost_unit`, "
                        query_feoso1p = query_feoso1p & "`user`, "
                        query_feoso1p = query_feoso1p & "`cost_centre`, "
                        query_feoso1p = query_feoso1p & "`order_pos_nr`, "
                        query_feoso1p = query_feoso1p & "`project_nr`, "
                        query_feoso1p = query_feoso1p & "`build_height`, "
                        query_feoso1p = query_feoso1p & "`length`, "
                        query_feoso1p = query_feoso1p & "`width`, "
                        query_feoso1p = query_feoso1p & "`height`, "
                        query_feoso1p = query_feoso1p & "`place`, "
                        query_feoso1p = query_feoso1p & "`delivery_date`, "
                        query_feoso1p = query_feoso1p & "`dismounting_date`, "
                        query_feoso1p = query_feoso1p & "`ger_approval`, "
                        query_feoso1p = query_feoso1p & "`DirectedHours`, "
                        query_feoso1p = query_feoso1p & "`office`, "
                        query_feoso1p = query_feoso1p & "`work_description`, "
                        query_feoso1p = query_feoso1p & "`progress`, "
                        query_feoso1p = query_feoso1p & "`writeable_h_order`, "
                        query_feoso1p = query_feoso1p & "`writeable_b_order`, "
                        query_feoso1p = query_feoso1p & "`writeable_h_aufmass`, "
                        query_feoso1p = query_feoso1p & "`writeable_b_aufmass`, "
                        query_feoso1p = query_feoso1p & "`writeable_h_freigabe`, "
                        query_feoso1p = query_feoso1p & "`writeable_b_freigabe`, "
                        query_feoso1p = query_feoso1p & "`writeable_h_abbau`, "
                        query_feoso1p = query_feoso1p & "`writeable_b_abbau`, "
                        query_feoso1p = query_feoso1p & "`order_created_by`, "
                        query_feoso1p = query_feoso1p & "`order_created_date`, "
                        query_feoso1p = query_feoso1p & "`order_date_abbau`"
                        query_feoso1p = query_feoso1p & ") VALUES ("
                        query_feoso1p = query_feoso1p & "NULL, "
                        query_feoso1p = query_feoso1p & "?office_id?, "
                        query_feoso1p = query_feoso1p & "?customer_id?, "
                        query_feoso1p = query_feoso1p & "?order_id?, "
                        query_feoso1p = query_feoso1p & "?best_nr?, "
                        query_feoso1p = query_feoso1p & "?best_nr1?, "
                        query_feoso1p = query_feoso1p & "?order_date?, "
                        query_feoso1p = query_feoso1p & "?customer_name?, "
                        query_feoso1p = query_feoso1p & "?purchaser?, "
                        query_feoso1p = query_feoso1p & "?gerbestnr?, "
                        query_feoso1p = query_feoso1p & "?site?, "
                        query_feoso1p = query_feoso1p & "?construction?, "
                        query_feoso1p = query_feoso1p & "?kontrakt_nr?, "
                        query_feoso1p = query_feoso1p & "?ger_order_nr?, "
                        query_feoso1p = query_feoso1p & "?subproject?, "
                        query_feoso1p = query_feoso1p & "?cost_unit?, "
                        query_feoso1p = query_feoso1p & "?user?, "
                        query_feoso1p = query_feoso1p & "?cost_centre?, "
                        query_feoso1p = query_feoso1p & "?order_pos_nr?, "
                        query_feoso1p = query_feoso1p & "?project_nr?, "
                        query_feoso1p = query_feoso1p & "?build_height?, "
                        query_feoso1p = query_feoso1p & "?length?, "
                        query_feoso1p = query_feoso1p & "?width?, "
                        query_feoso1p = query_feoso1p & "?height?, "
                        query_feoso1p = query_feoso1p & "?place?, "
                        query_feoso1p = query_feoso1p & "?delivery_date?, "
                        query_feoso1p = query_feoso1p & "?dismounting_date?, "
                        query_feoso1p = query_feoso1p & "?ger_approval?, "
                        query_feoso1p = query_feoso1p & "?DirectedHours?, "
                        query_feoso1p = query_feoso1p & "?office?, "
                        query_feoso1p = query_feoso1p & "?work_description?, "
                        query_feoso1p = query_feoso1p & "?progress?, "
                        query_feoso1p = query_feoso1p & "?writeable_h_order?, "
                        query_feoso1p = query_feoso1p & "?writeable_b_order?, "
                        query_feoso1p = query_feoso1p & "?writeable_h_aufmass?, "
                        query_feoso1p = query_feoso1p & "?writeable_b_aufmass?, "
                        query_feoso1p = query_feoso1p & "?writeable_h_freigabe?, "
                        query_feoso1p = query_feoso1p & "?writeable_b_freigabe?, "
                        query_feoso1p = query_feoso1p & "?writeable_h_abbau?, "
                        query_feoso1p = query_feoso1p & "?writeable_b_abbau?, "
                        query_feoso1p = query_feoso1p & "?order_created_by?, "
                        query_feoso1p = query_feoso1p & "?order_created_date?, "
                        query_feoso1p = query_feoso1p & "?order_date_abbau?"
                        query_feoso1p = query_feoso1p & ");"

                    Else    '? Update
                        query_feoso1p = query_feoso1p & "UPDATE `" & clsDBconnectLocal.db_table_prost_order_main & "` SET "
                        query_feoso1p = query_feoso1p & "`office_id` = ?office_id?, "
                        query_feoso1p = query_feoso1p & "`customer_id` = ?customer_id?, "
                        query_feoso1p = query_feoso1p & "`order_id` = ?order_id?, "
                        query_feoso1p = query_feoso1p & "`best_nr` = ?best_nr?, "
                        query_feoso1p = query_feoso1p & "`best_nr1` = ?best_nr1?, "
                        query_feoso1p = query_feoso1p & "`order_date` = ?order_date?, "
                        query_feoso1p = query_feoso1p & "`customer_name` = ?customer_name?, "
                        query_feoso1p = query_feoso1p & "`purchaser` = ?purchaser?, "
                        query_feoso1p = query_feoso1p & "`gerbestnr` = ?gerbestnr?, "
                        query_feoso1p = query_feoso1p & "`site` = ?site?, "
                        query_feoso1p = query_feoso1p & "`construction` = ?construction?, "
                        query_feoso1p = query_feoso1p & "`kontrakt_nr` = ?kontrakt_nr?, "
                        query_feoso1p = query_feoso1p & "`ger_order_nr` = ?ger_order_nr?, "
                        query_feoso1p = query_feoso1p & "`subproject` = ?subproject?, "
                        query_feoso1p = query_feoso1p & "`cost_unit` = ?cost_unit?, "
                        query_feoso1p = query_feoso1p & "`user` = ?user?, "
                        query_feoso1p = query_feoso1p & "`cost_centre` = ?cost_centre?, "
                        query_feoso1p = query_feoso1p & "`order_pos_nr` = ?order_pos_nr?, "
                        query_feoso1p = query_feoso1p & "`project_nr` = ?project_nr?, "
                        query_feoso1p = query_feoso1p & "`build_height` = ?build_height?, "
                        query_feoso1p = query_feoso1p & "`length` = ?length?, "
                        query_feoso1p = query_feoso1p & "`width` = ?width?, "
                        query_feoso1p = query_feoso1p & "`height` = ?height?, "
                        query_feoso1p = query_feoso1p & "`place` = ?place?, "
                        query_feoso1p = query_feoso1p & "`delivery_date` = ?delivery_date?, "
                        query_feoso1p = query_feoso1p & "`dismounting_date` = ?dismounting_date?, "
                        query_feoso1p = query_feoso1p & "`ger_approval` = ?ger_approval?, "
                        query_feoso1p = query_feoso1p & "`DirectedHours` = ?DirectedHours?, "
                        query_feoso1p = query_feoso1p & "`office` = ?office?, "
                        query_feoso1p = query_feoso1p & "`work_description` = ?work_description?, "
                        query_feoso1p = query_feoso1p & "`progress` = ?progress?, "
                        query_feoso1p = query_feoso1p & "`writeable_h_order` = ?writeable_h_order?, "
                        query_feoso1p = query_feoso1p & "`writeable_b_order` = ?writeable_b_order?, "
                        query_feoso1p = query_feoso1p & "`writeable_h_aufmass` = ?writeable_h_aufmass?, "
                        query_feoso1p = query_feoso1p & "`writeable_b_aufmass` = ?writeable_b_aufmass?, "
                        query_feoso1p = query_feoso1p & "`writeable_h_freigabe` = ?writeable_h_freigabe?, "
                        query_feoso1p = query_feoso1p & "`writeable_b_freigabe` = ?writeable_b_freigabe?, "
                        query_feoso1p = query_feoso1p & "`writeable_h_abbau` = ?writeable_h_abbau?, "
                        query_feoso1p = query_feoso1p & "`writeable_b_abbau` = ?writeable_b_abbau?, "
                        query_feoso1p = query_feoso1p & "`order_created_by` = ?order_created_by?, "
                        query_feoso1p = query_feoso1p & "`order_created_date` = ?order_created_date?, "
                        query_feoso1p = query_feoso1p & "`order_date_abbau` = ?order_date_abbau? "
                        query_feoso1p = query_feoso1p & "WHERE "
                        query_feoso1p = query_feoso1p & "`order_id` LIKE ?order_id?"
                        query_feoso1p = query_feoso1p & ";"
                    End If
                    feoso1p.cmd.CommandText = query_feoso1p
                    feoso1p.cmd.Parameters.Clear()
                    Dim CustomerTag As TimeShare_SearchOrders.SearchOrders.CustomerData = CType(Tb_Purchaser.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                    feoso1p.cmd.Parameters.AddWithValue("?office_id?", AktOrder.office_id)
                    feoso1p.cmd.Parameters.AddWithValue("?customer_id?", CustomerTag.customer_id)
                    feoso1p.cmd.Parameters.AddWithValue("?customer_name?", Tb_Purchaser.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?best_nr?", Tb_ExternalOrderId.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?best_nr1?", Tb_ExternalOrderIdNumber.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?order_date?", Dti_OrderDate.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?purchaser?", Tb_Customer.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?gerbestnr?", Helper_Convert.ConvertToString(AktOrder.gerbestnr, False, ""))
                    feoso1p.cmd.Parameters.AddWithValue("?site?", Tb_ConstructionSite.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?construction?", Tb_LpNumber.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?kontrakt_nr?", Tb_ContractNumber.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?ger_order_nr?", Tb_JobNumber.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?subproject?", TextBoxX1.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?cost_unit?", TextBoxX9.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?user?", TextBoxX11.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?cost_centre?", TextBoxX12.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?order_pos_nr?", TextBoxX13.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?project_nr?", TextBoxX19.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?build_height?", TextBoxX14.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?length?", DblInp_Length.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?width?", DblInp_Width.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?height?", DblInp_Height.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?place?", TextBoxX18.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?delivery_date?", Dti_TimeOfSupply.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?dismounting_date?", DateTimeInput3.Value)
                    feoso1p.cmd.Parameters.AddWithValue("?ger_approval?", ComboBoxEx1.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?DirectedHours?", Helper_Convert.ConvertToString(AktOrder.DirectedHours, False, ""))
                    feoso1p.cmd.Parameters.AddWithValue("?office?", AktOrder.office)
                    feoso1p.cmd.Parameters.AddWithValue("?work_description?", TextBoxX20.Text)
                    feoso1p.cmd.Parameters.AddWithValue("?progress?", "open")
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_h_order?", AktOrder.writeable_h_order)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_b_order?", AktOrder.writeable_b_order)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_h_aufmass?", AktOrder.writeable_h_aufmass)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_b_aufmass?", AktOrder.writeable_b_aufmass)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_h_freigabe?", AktOrder.writeable_h_freigabe)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_b_freigabe?", AktOrder.writeable_b_freigabe)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_h_abbau?", AktOrder.writeable_h_abbau)
                    feoso1p.cmd.Parameters.AddWithValue("?writeable_b_abbau?", AktOrder.writeable_b_abbau)
                    feoso1p.cmd.Parameters.AddWithValue("?order_created_by?", MainProgram.clsMain.LoggedOnUser.fullname)
                    If IsDate(AktOrder.order_created_date) Then
                        feoso1p.cmd.Parameters.AddWithValue("?order_created_date?", AktOrder.order_created_date)
                    Else
                        feoso1p.cmd.Parameters.AddWithValue("?order_created_date?", Now)
                    End If
                    feoso1p.cmd.Parameters.AddWithValue("?order_date_abbau?", DateTimeInput3.Value)
                    'Debug.Print(clsHelperDB.ParameterQuery(feoso1p))
                    QueryResultInteger = feoso1p.cmd.ExecuteNonQuery
                    If QueryResultInteger > 0 Then
                        Call Helper_Logger.writelog(Level.Info, "Die allgemeinen Auftragsdaten zu Auftrag " & Lbl_OrderId.Text & " wurden gespeichert ( " & localaction & " ).")
                        HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Die allgemeinen Auftragsdaten zu Auftrag wurden gespeichert ( " & localaction & " ).", "", "", "", "", False)
                        HelperLocal.popupNotifier("Auftragsdaten speichern", "Die allgemeinen Auftragsdaten zu Auftrag wurden gespeichert ( " & localaction & " ).")
                    Else
                        Call Helper_Logger.writelog(Level.Warn, "Die allgemeinen Auftragsdaten zu Auftrag " & Lbl_OrderId.Text & " konnten nicht gespeichert werden ( " & localaction & " ).")
                        HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Die allgemeinen Auftragsdaten zu Auftrag konnten nicht gespeichert werden ( " & localaction & " ).", "", "", "", "", False)
                        HelperLocal.popupNotifier("Auftragsdaten speichern", "Die allgemeinen Auftragsdaten zu Auftrag konnten nicht gespeichert werden ( " & localaction & " ).")
                    End If

                    Dim allTxt As New List(Of Control)
                    allTxt = Helper.FindControlRecursive(allTxt, Me, GetType(TextBoxX), "TbKw_")

                    For Each tb As TextBoxX In allTxt
                        Dim KW As String = tb.Name.Replace("TbKw_", "")

                        query_feoso1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` ("
                        query_feoso1p = query_feoso1p & "`id`, "
                        query_feoso1p = query_feoso1p & "`uniqueval`, "
                        query_feoso1p = query_feoso1p & "`order_id`, "
                        query_feoso1p = query_feoso1p & "`kw`, "
                        query_feoso1p = query_feoso1p & "`text` "
                        query_feoso1p = query_feoso1p & ") VALUES ("
                        query_feoso1p = query_feoso1p & "null, "
                        query_feoso1p = query_feoso1p & "?uniqueval?, "
                        query_feoso1p = query_feoso1p & "?order_id?, "
                        query_feoso1p = query_feoso1p & "?kw?, "
                        query_feoso1p = query_feoso1p & "?text? "
                        query_feoso1p = query_feoso1p & ") ON DUPLICATE KEY UPDATE "
                        query_feoso1p = query_feoso1p & "`uniqueval`=VALUES(`uniqueval`), "
                        query_feoso1p = query_feoso1p & "`order_id`=VALUES(`order_id`), "
                        query_feoso1p = query_feoso1p & "`kw`=VALUES(`kw`), "
                        query_feoso1p = query_feoso1p & "`text`=VALUES(`text`) "
                        query_feoso1p = query_feoso1p & ";"

                        feoso1p.cmd.CommandText = query_feoso1p
                        feoso1p.cmd.Parameters.Clear()
                        feoso1p.cmd.Parameters.AddWithValue("?uniqueval?", Lbl_OrderId.Text & KW)
                        feoso1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                        feoso1p.cmd.Parameters.AddWithValue("?kw?", KW)
                        feoso1p.cmd.Parameters.AddWithValue("?text?", tb.Text)
                        'Debug.Print(clsHelperDB.ParameterQuery(feoso1p))
                        feoso1p.cmd.ExecuteNonQuery()

                        If QueryResultInteger < 1 Then
                            Call Helper_Logger.writelog(Level.Info, "Die Leistungsbeschreibung zu Auftrag " & Lbl_OrderId.Text & ", Woche " & KW & " konnte nicht gespeichert werden.")
                            HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Die Leistungsbeschreibung für die Woche " & KW & " konnte nicht gespeichert werden.", "", "", "", "", False)
                            HelperLocal.popupNotifier("Leistungsbeschreibungen speichern", "Die Leistungsbeschreibung für die Woche " & KW & " konnte nicht gespeichert werden.")
                        Else
                            Call Helper_Logger.writelog(Level.Info, "Die Leistungsbeschreibungen zu Auftrag " & Lbl_OrderId.Text & ", Woche " & KW & " wurden gespeichert.")
                            HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Die Leistungsbeschreibungen für die Woche " & KW & " wurden gespeichert.", "", "", "", "", False)
                            HelperLocal.popupNotifier("Leistungsbeschreibungen speichern", "Die Leistungsbeschreibungen für die Woche " & KW & " wurden gespeichert.")
                        End If
                    Next

                End If
            End Using

            Return True
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
            Return False
        End Try
        Btn_Save.Enabled = True
    End Function
    Private Sub SaveDirectedHours(ByVal order_id As Integer, ByVal localaction As String, ByVal DeleteOnly As Boolean)
        Dim dbquery As String = ""
        Dim query_feosdh1p As String = ""
        Dim SaveRowsList As New List(Of clsStructures.SaveGridRowHours)
        Dim EntryList As New List(Of String)
        Dim OisOk As Integer = 0
        Dim QueryResultInteger As Integer = 0

        Try
            Using feosdh1p As New clsDBconnect
                If feosdh1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then

                    '? Transaction starten
                    query_feosdh1p = "SET autocommit = 0; "
                    query_feosdh1p = query_feosdh1p & "START TRANSACTION; "
                    feosdh1p.cmd.CommandText = query_feosdh1p
                    feosdh1p.cmd.ExecuteNonQuery()

                    Try
                        '? Alle Datensätze dieses Auftrags entfernen
                        query_feosdh1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query_feosdh1p = query_feosdh1p & "`order_id` LIKE ?order_id? "
                        query_feosdh1p = query_feosdh1p & ";"
                        feosdh1p.cmd.CommandText = query_feosdh1p
                        feosdh1p.cmd.Parameters.Clear()
                        feosdh1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                        Debug.Print(clsHelperDB.ParameterQuery(feosdh1p))
                        dbquery = clsHelperDB.ParameterQuery(feosdh1p)
                        feosdh1p.cmd.ExecuteNonQuery()

                        If QueryResultInteger > 0 Then
                            OisOk += 1
                            Call Helper_Logger.writelog(Level.Info, "Die Regieeinträge zu Auftrag " & Lbl_OrderId.Text & " wurden aus der Datenbank gelöscht.")
                        Else
                            Call Helper_Logger.writelog(Level.Info, "Es war im Auftrag " & Lbl_OrderId.Text & " keine zu löschenden Regieeinträge auffindbar.")
                        End If
                    Catch ex As DataException
                        Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
                        If Helper.IsIDE() Then Stop
                    End Try

                    If Not DeleteOnly Then
                        Dim SaveRow As New clsStructures.SaveGridRowHours
                        Dim rowid As String = ""
                        Dim query As String = ""
                        Try
                            If SGC_WorkingHours.PrimaryGrid.Rows.Count > 0 Then
                                '? Alle Datensätze dieses Auftrags neu erstellen
                                Dim c As Integer = 0
                                For Each rowGroup As GridContainer In SGC_WorkingHours.PrimaryGrid.Rows
                                    For Each row As GridRow In rowGroup.Rows
                                        SaveRow = New clsStructures.SaveGridRowHours
                                        rowid = c.ToString
                                        query = "("
                                        query = query & "NULL, "
                                        query = query & "?" & rowid & "_order_id?, "
                                        query = query & "?" & rowid & "_material_group?, "
                                        query = query & "?" & rowid & "_group_id?, "
                                        query = query & "?" & rowid & "_employee_name?, "
                                        query = query & "?" & rowid & "_DirectedHours_pos?, "
                                        query = query & "?" & rowid & "_DirectedHours_bez?, "
                                        query = query & "?" & rowid & "_qualification?, "
                                        query = query & "?" & rowid & "_KW?, "
                                        query = query & "?" & rowid & "_hourly_addition?, "
                                        query = query & "?" & rowid & "_percent_addition?, "
                                        query = query & "?" & rowid & "_comment?, "
                                        query = query & "?" & rowid & "_monday_v_from?, "
                                        query = query & "?" & rowid & "_monday_v_to?, "
                                        query = query & "?" & rowid & "_monday_n_from?, "
                                        query = query & "?" & rowid & "_monday_n_to?, "
                                        query = query & "?" & rowid & "_monday_hour?, "
                                        query = query & "?" & rowid & "_tuesday_v_from?, "
                                        query = query & "?" & rowid & "_tuesday_v_to?, "
                                        query = query & "?" & rowid & "_tuesday_n_from?, "
                                        query = query & "?" & rowid & "_tuesday_n_to?, "
                                        query = query & "?" & rowid & "_tuesday_hour?, "
                                        query = query & "?" & rowid & "_wednesday_v_from?, "
                                        query = query & "?" & rowid & "_wednesday_v_to?, "
                                        query = query & "?" & rowid & "_wednesday_n_from?, "
                                        query = query & "?" & rowid & "_wednesday_n_to?, "
                                        query = query & "?" & rowid & "_wednesday_hour?, "
                                        query = query & "?" & rowid & "_thursday_v_from?, "
                                        query = query & "?" & rowid & "_thursday_v_to?, "
                                        query = query & "?" & rowid & "_thursday_n_from?, "
                                        query = query & "?" & rowid & "_thursday_n_to?, "
                                        query = query & "?" & rowid & "_thursday_hour?, "
                                        query = query & "?" & rowid & "_friday_v_from?, "
                                        query = query & "?" & rowid & "_friday_v_to?, "
                                        query = query & "?" & rowid & "_friday_n_from?, "
                                        query = query & "?" & rowid & "_friday_n_to?, "
                                        query = query & "?" & rowid & "_friday_hour?, "
                                        query = query & "?" & rowid & "_saturday_v_from?, "
                                        query = query & "?" & rowid & "_saturday_v_to?, "
                                        query = query & "?" & rowid & "_saturday_n_from?, "
                                        query = query & "?" & rowid & "_saturday_n_to?, "
                                        query = query & "?" & rowid & "_saturday_hour?, "
                                        query = query & "?" & rowid & "_sunday_v_from?, "
                                        query = query & "?" & rowid & "_sunday_v_to?, "
                                        query = query & "?" & rowid & "_sunday_n_from?, "
                                        query = query & "?" & rowid & "_sunday_n_to?, "
                                        query = query & "?" & rowid & "_sunday_hour?, "
                                        query = query & "?" & rowid & "_hour_total?, "
                                        query = query & "?" & rowid & "_isDldExportet?, "
                                        query = query & "?" & rowid & "_last_update? "

                                        query = query & ")"
                                        SaveRow.rowid = rowid
                                        SaveRow.query = query
                                        SaveRow.paramList = CType(row.Tag, clsLoadLists.OrderDataRegie)
                                        SaveRowsList.Add(SaveRow)
                                        c += 1
                                    Next
                                Next
                                query_feosdh1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` ("
                                query_feosdh1p = query_feosdh1p & "`id`, "
                                query_feosdh1p = query_feosdh1p & "`order_id`, "
                                query_feosdh1p = query_feosdh1p & "`material_group`, "
                                query_feosdh1p = query_feosdh1p & "`group_id`, "
                                query_feosdh1p = query_feosdh1p & "`employee_name`, "
                                query_feosdh1p = query_feosdh1p & "`DirectedHours_pos`, "
                                query_feosdh1p = query_feosdh1p & "`DirectedHours_bez`, "
                                query_feosdh1p = query_feosdh1p & "`qualification`, "
                                query_feosdh1p = query_feosdh1p & "`KW`, "
                                query_feosdh1p = query_feosdh1p & "`hourly_addition`, "
                                query_feosdh1p = query_feosdh1p & "`percent_addition`, "
                                query_feosdh1p = query_feosdh1p & "`comment`, "
                                query_feosdh1p = query_feosdh1p & "`monday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`monday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`monday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`monday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`monday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`tuesday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`tuesday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`tuesday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`tuesday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`tuesday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`wednesday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`wednesday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`wednesday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`wednesday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`wednesday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`thursday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`thursday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`thursday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`thursday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`thursday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`friday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`friday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`friday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`friday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`friday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`saturday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`saturday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`saturday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`saturday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`saturday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`sunday_v_from`, "
                                query_feosdh1p = query_feosdh1p & "`sunday_v_to`, "
                                query_feosdh1p = query_feosdh1p & "`sunday_n_from`, "
                                query_feosdh1p = query_feosdh1p & "`sunday_n_to`, "
                                query_feosdh1p = query_feosdh1p & "`sunday_hour`, "
                                query_feosdh1p = query_feosdh1p & "`hour_total`, "
                                query_feosdh1p = query_feosdh1p & "`isDldExportet`, "
                                query_feosdh1p = query_feosdh1p & "`last_update` "
                                query_feosdh1p = query_feosdh1p & ") VALUES "
                                For Each SaveRow1 As clsStructures.SaveGridRowHours In SaveRowsList
                                    query_feosdh1p = query_feosdh1p & SaveRow1.query
                                    If SaveRow1.rowid = SaveRowsList.Last.rowid Then
                                        query_feosdh1p = query_feosdh1p & ";"
                                    Else
                                        query_feosdh1p = query_feosdh1p & ", "
                                    End If
                                Next

                                feosdh1p.cmd.CommandText = query_feosdh1p
                                feosdh1p.cmd.Parameters.Clear()
                                For Each SaveRow1 As clsStructures.SaveGridRowHours In SaveRowsList
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_order_id?", Helper_Convert.ConvertToString(SaveRow1.paramList.order_id, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_material_group?", Helper_Convert.ConvertToInteger(SaveRow1.paramList.material_group, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_group_id?", Helper_Convert.ConvertToInteger(SaveRow1.paramList.group_id, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_employee_name?", Helper_Convert.ConvertToString(SaveRow1.paramList.employee_name, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_DirectedHours_pos?", Helper_Convert.ConvertToString(SaveRow1.paramList.DirectedHours_pos, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_DirectedHours_bez?", Helper_Convert.ConvertToString(SaveRow1.paramList.DirectedHours_bez, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_qualification?", Helper_Convert.ConvertToString(SaveRow1.paramList.qualification, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_KW?", Helper_Convert.ConvertToString(SaveRow1.paramList.KW, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_hourly_addition?", Helper_Convert.ConvertToString(SaveRow1.paramList.hourly_addition, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_percent_addition?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.percent_addition, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_comment?", Helper_Convert.ConvertToString(SaveRow1.paramList.comment, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_monday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.monday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_monday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.monday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_monday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.monday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_monday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.monday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_monday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.monday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_tuesday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.tuesday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_tuesday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.tuesday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_tuesday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.tuesday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_tuesday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.tuesday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_tuesday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.tuesday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_wednesday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.wednesday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_wednesday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.wednesday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_wednesday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.wednesday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_wednesday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.wednesday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_wednesday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.wednesday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_thursday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.thursday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_thursday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.thursday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_thursday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.thursday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_thursday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.thursday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_thursday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.thursday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_friday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.friday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_friday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.friday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_friday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.friday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_friday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.friday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_friday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.friday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_saturday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.saturday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_saturday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.saturday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_saturday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.saturday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_saturday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.saturday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_saturday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.saturday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_sunday_v_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.sunday_v_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_sunday_v_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.sunday_v_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_sunday_n_from?", Helper_Convert.ConvertToString(SaveRow1.paramList.sunday_n_from, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_sunday_n_to?", Helper_Convert.ConvertToString(SaveRow1.paramList.sunday_n_to, False, ""))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_sunday_hour?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.sunday_hour, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_hour_total?", Helper_Convert.ConvertToDouble(SaveRow1.paramList.hour_total, 0))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_isDldExportet?", Helper_Convert.ConvertToBoolean(SaveRow1.paramList.isDldExportet, False))
                                    feosdh1p.cmd.Parameters.AddWithValue("?" & SaveRow1.rowid & "_last_update?", Helper_Convert.ConvertToDate(SaveRow1.paramList.last_update, Nothing))
                                Next
                                'Debug.Print(clsHelperDB.ParameterQuery(feosdh1p))
                                dbquery = clsHelperDB.ParameterQuery(feosdh1p)
                                QueryResultInteger = feosdh1p.cmd.ExecuteNonQuery
                                If QueryResultInteger > 0 Then
                                    OisOk += 1
                                    Call Helper_Logger.writelog(Level.Info, "Es wurden " & QueryResultInteger.ToString & " Regieeinträge zu Auftrag " & Lbl_OrderId.Text & " in die Datenbank geschrieben.")
                                Else
                                End If
                            End If
                        Catch ex As DataException
                            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
                            If Helper.IsIDE() Then Stop
                        End Try
                    Else
                        OisOk += 1
                    End If

                    If OisOk > 1 Then
                        query_feosdh1p = "COMMIT; "
                        query_feosdh1p = query_feosdh1p & "SET autocommit = 1; "
                        feosdh1p.cmd.CommandText = query_feosdh1p
                        feosdh1p.cmd.ExecuteNonQuery()
                    Else
                        query_feosdh1p = "ROLLBACK; "
                        query_feosdh1p = query_feosdh1p & "SET autocommit = 1; "
                        feosdh1p.cmd.CommandText = query_feosdh1p
                        feosdh1p.cmd.ExecuteNonQuery()
                    End If

                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SaveMaterial(ByVal order_id As Integer, ByVal localaction As String, ByVal DeleteOnly As Boolean)
        Dim query_feosm1p As String = ""
        Dim dbquery As String = ""
        Dim SaveRowsList As New List(Of clsStructures.SaveGridRow)
        Dim OisOk As Integer = 0
        Dim QueryResultInteger As Integer = 0

        Try
            Using feosm1p As New clsDBconnect
                If feosm1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    '? Transaction starten
                    query_feosm1p = "SET autocommit = 0; "
                    query_feosm1p = query_feosm1p & "START TRANSACTION; "
                    feosm1p.cmd.CommandText = query_feosm1p
                    feosm1p.cmd.ExecuteNonQuery()

                    Try
                        '? Alle Datensätze dieses Auftrags entfernen
                        query_feosm1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query_feosm1p = query_feosm1p & "`order_id` LIKE ?order_id? "
                        query_feosm1p = query_feosm1p & ";"
                        feosm1p.cmd.CommandText = query_feosm1p
                        feosm1p.cmd.Parameters.Clear()
                        feosm1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                        'Debug.Print(clsHelperDB.ParameterQuery(feosm1p))
                        dbquery = clsHelperDB.ParameterQuery(feosm1p)
                        feosm1p.cmd.ExecuteNonQuery()

                        If QueryResultInteger > 0 Then
                            OisOk += 1
                            Call Helper_Logger.writelog(Level.Info, "Die Materialeinträge zu Auftrag " & Lbl_OrderId.Text & " wurden aus der Datenbank gelöscht.")
                        Else
                            Call Helper_Logger.writelog(Level.Info, "Es war im Auftrag " & Lbl_OrderId.Text & " keine zu löschenden Materialeinträge auffindbar.")
                        End If
                    Catch ex As DataException
                        Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
                        If Helper.IsIDE() Then Stop
                    End Try

                    If Not DeleteOnly Then
                        Try
                            If SGC_Material.PrimaryGrid.Rows.Count > 0 Then
                                '? Alle Datensätze dieses Auftrags neu erstellen
                                Dim c As Integer = 0
                                For Each rowGroup As GridContainer In SGC_Material.PrimaryGrid.Rows
                                    For Each row As GridRow In rowGroup.Rows
                                        Dim SaveRow As New clsStructures.SaveGridRow
                                        Dim rowid As String = c.ToString
                                        Dim query As String = "("
                                        query = query & "NULL, "
                                        query = query & "?" & rowid & "_office_id?, "
                                        query = query & "?" & rowid & "_customer_id?, "
                                        query = query & "?" & rowid & "_order_id?, "
                                        query = query & "?" & rowid & "_sku_extern?, "
                                        query = query & "?" & rowid & "_sel_material?, "
                                        query = query & "?" & rowid & "_material_group?, "
                                        query = query & "?" & rowid & "_group_id?, "
                                        query = query & "?" & rowid & "_KW?, "
                                        query = query & "?" & rowid & "_DateFrom?, "
                                        query = query & "?" & rowid & "_DateTo?, "
                                        query = query & "?" & rowid & "_Customer?, "
                                        query = query & "?" & rowid & "_employee_id?, "
                                        query = query & "?" & rowid & "_beschreibung1?, "
                                        query = query & "?" & rowid & "_einheit?, "
                                        query = query & "?" & rowid & "_sel_menge?, "
                                        query = query & "?" & rowid & "_sel_menge_abbau?, "
                                        query = query & "?" & rowid & "_preis?, "
                                        query = query & "?" & rowid & "_staffelpreis?, "
                                        query = query & "?" & rowid & "_faktor01?, "
                                        query = query & "?" & rowid & "_faktor02?, "
                                        query = query & "?" & rowid & "_faktor03?, "
                                        query = query & "?" & rowid & "_faktor04?, "
                                        query = query & "?" & rowid & "_faktor05?, "
                                        query = query & "?" & rowid & "_faktor06?, "
                                        query = query & "?" & rowid & "_faktor07?, "
                                        query = query & "?" & rowid & "_faktor08?, "
                                        query = query & "?" & rowid & "_faktor09?, "
                                        query = query & "?" & rowid & "_faktor10?, "
                                        query = query & "?" & rowid & "_faktor11?, "
                                        query = query & "?" & rowid & "_faktor12?, "
                                        query = query & "?" & rowid & "_faktor13?, "
                                        query = query & "?" & rowid & "_faktor14?, "
                                        query = query & "?" & rowid & "_faktor15?, "
                                        query = query & "?" & rowid & "_faktor16?, "
                                        query = query & "?" & rowid & "_faktor17?, "
                                        query = query & "?" & rowid & "_faktor18?, "
                                        query = query & "?" & rowid & "_faktor19?, "
                                        query = query & "?" & rowid & "_faktor20?, "
                                        query = query & "?" & rowid & "_isDldExportet? "
                                        query = query & ")"
                                        SaveRow.rowid = rowid
                                        SaveRow.query = query
                                        SaveRow.paramList = CType(row.Tag, clsLoadLists.OrderDataMaterial)
                                        SaveRowsList.Add(SaveRow)
                                        c += 1
                                    Next
                                Next
                                query_feosm1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_material & "` ("
                                query_feosm1p = query_feosm1p & "`id`, "
                                query_feosm1p = query_feosm1p & "`office_id`, "
                                query_feosm1p = query_feosm1p & "`customer_id`, "
                                query_feosm1p = query_feosm1p & "`order_id`, "
                                query_feosm1p = query_feosm1p & "`sku_extern`, "
                                query_feosm1p = query_feosm1p & "`sel_material`, "
                                query_feosm1p = query_feosm1p & "`material_group`, "
                                query_feosm1p = query_feosm1p & "`group_id`, "
                                query_feosm1p = query_feosm1p & "`KW`, "
                                query_feosm1p = query_feosm1p & "`DateFrom`, "
                                query_feosm1p = query_feosm1p & "`DateTo`, "
                                query_feosm1p = query_feosm1p & "`Customer`, "
                                query_feosm1p = query_feosm1p & "`employee_id`, "
                                query_feosm1p = query_feosm1p & "`beschreibung1`, "
                                query_feosm1p = query_feosm1p & "`einheit`, "
                                query_feosm1p = query_feosm1p & "`sel_menge`, "
                                query_feosm1p = query_feosm1p & "`sel_menge_abbau`, "
                                query_feosm1p = query_feosm1p & "`preis`, "
                                query_feosm1p = query_feosm1p & "`staffelpreis`, "
                                query_feosm1p = query_feosm1p & "`faktor01`, "
                                query_feosm1p = query_feosm1p & "`faktor02`, "
                                query_feosm1p = query_feosm1p & "`faktor03`, "
                                query_feosm1p = query_feosm1p & "`faktor04`, "
                                query_feosm1p = query_feosm1p & "`faktor05`, "
                                query_feosm1p = query_feosm1p & "`faktor06`, "
                                query_feosm1p = query_feosm1p & "`faktor07`, "
                                query_feosm1p = query_feosm1p & "`faktor08`, "
                                query_feosm1p = query_feosm1p & "`faktor09`, "
                                query_feosm1p = query_feosm1p & "`faktor10`, "
                                query_feosm1p = query_feosm1p & "`faktor11`, "
                                query_feosm1p = query_feosm1p & "`faktor12`, "
                                query_feosm1p = query_feosm1p & "`faktor13`, "
                                query_feosm1p = query_feosm1p & "`faktor14`, "
                                query_feosm1p = query_feosm1p & "`faktor15`, "
                                query_feosm1p = query_feosm1p & "`faktor16`, "
                                query_feosm1p = query_feosm1p & "`faktor17`, "
                                query_feosm1p = query_feosm1p & "`faktor18`, "
                                query_feosm1p = query_feosm1p & "`faktor19`, "
                                query_feosm1p = query_feosm1p & "`faktor20`, "
                                query_feosm1p = query_feosm1p & "`isDldExportet` "
                                query_feosm1p = query_feosm1p & ") VALUES "

                                For Each SaveRow As clsStructures.SaveGridRow In SaveRowsList
                                    query_feosm1p = query_feosm1p & SaveRow.query
                                    If SaveRow.rowid = SaveRowsList.Last.rowid Then
                                        query_feosm1p = query_feosm1p & ";"
                                    Else
                                        query_feosm1p = query_feosm1p & ", "
                                    End If
                                Next

                                feosm1p.cmd.CommandText = query_feosm1p
                                feosm1p.cmd.Parameters.Clear()
                                Dim Office As New TimeShare_SearchOrders.SearchOrders.OfficeData
                                Office = CType(LabelX4.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                                Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData
                                Customer = CType(Tb_Purchaser.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                                For Each SaveRow As clsStructures.SaveGridRow In SaveRowsList
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_office_id?", Helper_Convert.ConvertToInteger(Office.office_id, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_customer_id?", Helper_Convert.ConvertToString(Customer.customer_id, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_order_id?", Helper_Convert.ConvertToString(Lbl_OrderId.Text, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_sku_extern?", Helper_Convert.ConvertToString(SaveRow.paramList.sku_extern, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_sel_material?", Helper_Convert.ConvertToString(SaveRow.paramList.sel_material, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_material_group?", Helper_Convert.ConvertToInteger(SaveRow.paramList.material_group, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_group_id?", Helper_Convert.ConvertToInteger(SaveRow.paramList.group_id, 0))
                                    If SaveRow.paramList.KW = "" Then
                                        SaveRow.paramList.KW = Format(SaveRow.paramList.DateFrom, "yyyy") & "-W" & Helper.getWeekNumber(SaveRow.paramList.DateFrom).ToString("00")
                                    End If
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_KW?", Helper_Convert.ConvertToString(SaveRow.paramList.KW, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_DateFrom?", Helper_Convert.ConvertToDate(SaveRow.paramList.DateFrom, Nothing))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_DateTo?", Helper_Convert.ConvertToDate(SaveRow.paramList.DateTo, Nothing))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_Customer?", Helper_Convert.ConvertToString(SaveRow.paramList.customer_id, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_employee_id?", Helper_Convert.ConvertToInteger(SaveRow.paramList.employee_id, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_beschreibung1?", Helper_Convert.ConvertToString(SaveRow.paramList.beschreibung1, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_einheit?", Helper_Convert.ConvertToString(SaveRow.paramList.einheit, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_sel_menge?", Helper_Convert.ConvertToDouble(SaveRow.paramList.sel_menge, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_sel_menge_abbau?", Helper_Convert.ConvertToDouble(SaveRow.paramList.sel_menge_abbau, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_preis?", Helper_Convert.ConvertToDouble(SaveRow.paramList.preis, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_staffelpreis?", Helper_Convert.ConvertToDouble(SaveRow.paramList.staffelpreis, 0))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor01?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor01, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor02?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor02, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor03?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor03, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor04?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor04, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor05?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor05, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor06?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor06, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor07?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor07, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor08?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor08, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor09?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor09, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor10?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor10, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor11?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor11, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor12?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor12, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor13?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor13, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor14?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor14, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor15?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor15, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor16?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor16, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor17?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor17, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor18?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor18, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor19?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor19, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_faktor20?", Helper_Convert.ConvertToString(SaveRow.paramList.faktor20, False, ""))
                                    feosm1p.cmd.Parameters.AddWithValue("?" & SaveRow.rowid & "_isDldExportet?", Helper_Convert.ConvertToBoolean(SaveRow.paramList.isDldExportet, False))
                                Next
                                'Debug.Print(clsHelperDB.ParameterQuery(feosm1p))
                                dbquery = clsHelperDB.ParameterQuery(feosm1p)
                                QueryResultInteger = feosm1p.cmd.ExecuteNonQuery
                                If QueryResultInteger > 0 Then
                                    OisOk += 1
                                    Call Helper_Logger.writelog(Level.Info, "Es wurden " & QueryResultInteger.ToString & " Materialeinträge zu Auftrag " & Lbl_OrderId.Text & " in die Datenbank geschrieben.")
                                Else
                                End If
                            End If
                        Catch ex As DataException
                            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
                            If Helper.IsIDE() Then Stop
                        End Try
                    Else
                        OisOk += 1
                    End If

                    If OisOk > 1 Then
                        query_feosm1p = "COMMIT; "
                        query_feosm1p = query_feosm1p & "SET autocommit = 1; "
                        feosm1p.cmd.CommandText = query_feosm1p
                        feosm1p.cmd.ExecuteNonQuery()
                    Else
                        query_feosm1p = "ROLLBACK; "
                        query_feosm1p = query_feosm1p & "SET autocommit = 1; "
                        feosm1p.cmd.CommandText = query_feosm1p
                        feosm1p.cmd.ExecuteNonQuery()
                    End If

                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, dbquery)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

#End Region
#Region "Buttons"
    Private Sub Btn_Cancel_Click(sender As Object, e As EventArgs) Handles Btn_Cancel.Click, BtnI_Cancel.Click
        If HasChanges Then
            Select Case MessageBoxEx.Show(Me, "Es sind noch ungespeicherte Einträge in den allgemeinen Auftragsdaten vorhanden." & Environment.NewLine & "" & Environment.NewLine & "Änderungen jetzt speichern?", "Ungespeicherte Änderungen", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
                Case DialogResult.Yes
                    Call Helper_Logger.writelog(Level.Info, "Auftragsdaten werden jetzt nach Rückfrage beim Schliessen des Fensters gespeichert.")
                    SaveOrder()
                    Call changed(True)
                Case DialogResult.No
                Case DialogResult.Cancel
                    Exit Sub
            End Select
        End If
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Split_EditOrder_Distance", Split_EditOrder.SplitterDistance)
        HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Auftragsfenster wird geschlossen.", "", "", "", "", False)
        Me.Close()
    End Sub
    Private Sub Btn_SaveGoOn_Click(sender As Object, e As EventArgs) Handles Btn_SaveGoOn.Click, BtnI_SaveGoOn.Click
        If HasChanges Then
            Select Case MessageBoxEx.Show(Me, "Es sind noch ungespeicherte Einträge in den allgemeinen Auftragsdaten vorhanden." & Environment.NewLine & "" & Environment.NewLine & "Änderungen jetzt speichern?", "Ungespeicherte Änderungen", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Case DialogResult.Yes
                    Call Helper_Logger.writelog(Level.Info, "Auftragsdaten werden jetzt nach Rückfrage beim Fortfahren zur Auftragsbestätigung gespeichert.")
                    SaveOrder()
                    Call changed(True)
                Case DialogResult.No
            End Select
        End If

        HelperLocal.WriteHistory(CInt(Lbl_OrderId.Text), "Es wird die Auftragsbestätigung erstellt / geöffnet.", "", "", "", "", False)
        Using dlg_frmSalesConfirmation As New frmSalesConfirmation
            dlg_frmSalesConfirmation.NewOrderCustomer = Me.NewOrderCustomer
            dlg_frmSalesConfirmation.Id = Index
            dlg_frmSalesConfirmation.DefParentForm = Me
            If Not SwBtn_LeaveOrderOpen.Value Then
                Me.Hide()
                Me.Close()
            End If
            dlg_frmSalesConfirmation.ShowDialog(Me)
        End Using

    End Sub
    Private Sub Btn_Save_Click(sender As Object, e As EventArgs) Handles Btn_Save.Click, BtnI_Save.Click
        Call Helper_Logger.writelog(Level.Info, "Button <Speichern> wurde angeklickt!")
        SaveOrder()
        Call changed(True)
    End Sub

#End Region
    Private Sub TextBoxChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Call changed()
    End Sub
    Private Sub frmEditOrder_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
    End Sub
    Private Sub TextBoxX_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX1.TextChanged, Tb_Customer.TextChanged, Tb_ConstructionSite.TextChanged, Tb_LpNumber.TextChanged, Tb_ContractNumber.TextChanged, Tb_JobNumber.TextChanged, Tb_ExternalOrderId.TextChanged, Tb_ExternalOrderIdNumber.TextChanged, TextBoxX9.TextChanged, Tb_Purchaser.TextChanged, TextBoxX11.TextChanged, TextBoxX12.TextChanged, TextBoxX13.TextChanged, TextBoxX14.TextChanged, DblInp_Length.ValueChanged, DblInp_Width.ValueChanged, DblInp_Height.ValueChanged, TextBoxX18.TextChanged, TextBoxX19.TextChanged, TextBoxX20.TextChanged
        Call changed()
    End Sub
    Private Sub Tb_ExternalOrderId_TextChanged(sender As Object, e As EventArgs) Handles Tb_ExternalOrderId.TextChanged
        If Tb_ExternalOrderId.Text = "" Then
            LabelX11.ForeColor = Color.Red
        Else
            LabelX11.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Tb_Customer_TextChanged(sender As Object, e As EventArgs) Handles Tb_Customer.TextChanged
        If Tb_Customer.Text = "" Then
            LabelX6.ForeColor = Color.Red
        Else
            LabelX6.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Tb_Purchaser_TextChanged(sender As Object, e As EventArgs) Handles Tb_Purchaser.TextChanged
        If Tb_Purchaser.Text = "" Then
            LabelX15.ForeColor = Color.Red
        Else
            LabelX15.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Tb_ConstructionSite_TextChanged(sender As Object, e As EventArgs) Handles Tb_ConstructionSite.TextChanged
        If Tb_ConstructionSite.Text = "" Then
            LabelX7.ForeColor = Color.Red
        Else
            LabelX7.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Tb_LpNumber_TextChanged(sender As Object, e As EventArgs) Handles Tb_LpNumber.TextChanged
        If Tb_LpNumber.Text = "" Then
            LabelX8.ForeColor = Color.Red
        Else
            LabelX8.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Dti_OrderDate_ValueChanged(sender As Object, e As EventArgs) Handles Dti_OrderDate.ValueChanged
        If Dti_OrderDate.IsEmpty Then
            LabelX13.ForeColor = Color.Red
        Else
            LabelX13.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub Dti_TimeOfSupply_ValueChanged(sender As Object, e As EventArgs) Handles Dti_TimeOfSupply.ValueChanged, Dti_OrderDate.ValueChanged
        If Dti_TimeOfSupply.IsEmpty Then
            LabelX26.ForeColor = Color.Red
        Else
            LabelX26.ForeColor = Color.Blue
        End If
    End Sub
    Private Sub DateTimeInput1_ValueChanged(sender As Object, e As EventArgs) Handles Dti_OrderDate.ValueChanged, Dti_TimeOfSupply.ValueChanged, DateTimeInput3.ValueChanged
        Call changed()
    End Sub
    Private Sub ComboBoxEx1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEx1.SelectedIndexChanged
        Call changed()
    End Sub
    Private Sub changed(Optional ByVal ResetChange As Boolean = False)
        Try
            If ResetChange Then
                Lbl_Headline.Text = "Auftrag"
                Btn_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
                BtnI_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
                Btn_Save.Enabled = False
                Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_Save, False)
                Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_SaveGoOn, True)
                HasChanges = False
            Else
                Lbl_Headline.Text = "Auftrag (*)"
                Btn_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
                BtnI_SaveGoOn.Text = "Weiter zurAuftragsbestätigung"
                Btn_Save.Enabled = True
                Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_Save, True)
                Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_SaveGoOn, False)
                HasChanges = True
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub MaterialChanged()
        Dim query_feomc1p As String = ""
        Dim WeekList As New List(Of String)
        Dim order_id As String = Lbl_OrderId.Text

        Try
            If Not StilLoading Then
                Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_WorkingHours, "GCol_Group")
                Helper_Invoke.Invoke_SuperGridControl_SetGroup(SGC_Material, "GCol_MaterialGroup")

                Using feomc1p As New clsDBconnect
                    If feomc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_feomc1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query_feomc1p = query_feomc1p & "`order_id` LIKE ?order_id? "
                        query_feomc1p = query_feomc1p & ";"
                        feomc1p.cmd.CommandText = query_feomc1p
                        feomc1p.cmd.Parameters.Clear()
                        feomc1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        Debug.Print(clsHelperDB.ParameterQuery(feomc1p))
                        Using reader_feomc1p As MySqlDataReader = feomc1p.cmd.ExecuteReader
                            While reader_feomc1p.Read()
                                Application.DoEvents()
                                Dim KW As String = Helper_Convert.ConvertToString(reader_feomc1p("KW"), False, "")
                                If Not WeekList.Contains(KW) Then
                                    WeekList.Add(KW.ToUpper)
                                End If
                            End While
                        End Using

                        query_feomc1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query_feomc1p = query_feomc1p & "`order_id` LIKE ?order_id? "
                        query_feomc1p = query_feomc1p & ";"
                        feomc1p.cmd.CommandText = query_feomc1p
                        feomc1p.cmd.Parameters.Clear()
                        feomc1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        Debug.Print(clsHelperDB.ParameterQuery(feomc1p))
                        Using reader_feomc1p As MySqlDataReader = feomc1p.cmd.ExecuteReader
                            While reader_feomc1p.Read()
                                Application.DoEvents()
                                Dim KW As String = Helper_Convert.ConvertToString(reader_feomc1p("KW"), False, "")
                                If Not WeekList.Contains(KW) Then
                                    WeekList.Add(KW.ToUpper)
                                End If
                            End While
                        End Using

                    End If
                End Using

                Stc_WorkDescription.Tabs.Sort()
                Stc_WorkDescription.Refresh()

                Dim TabListStr As New List(Of String)
                Dim TabList As New List(Of SuperTabItem)
                For Each tab As SuperTabItem In Stc_WorkDescription.Tabs
                    TabListStr.Add(tab.Text.ToUpper)
                    TabList.Add(tab)
                Next
                For Each kw As String In WeekList
                    If Not TabListStr.Contains(kw) Then
                        Dim newTab As New SuperTabItem
                        newTab = Stc_WorkDescription.CreateTab(kw)
                        newTab.Name = "KW_" & kw
                        newTab.Tag = kw
                        newTab.StartsNewTabLine = False
                        newTab.BeginGroup = False
                        Dim NewPanel As New SuperTabControlPanel
                        NewPanel.Name = "Pan_" & "KW_" & kw
                        NewPanel.Dock = DockStyle.Fill
                        Dim newTextbox As New TextBoxX()
                        newTextbox.Location = New Point(0, 0)
                        newTextbox.Name = "TbKw_" & kw
                        newTextbox.Multiline = True
                        newTextbox.WordWrap = True
                        newTextbox.Dock = DockStyle.Fill

                        AddHandler newTextbox.TextChanged, AddressOf Me.TextBoxChanged
                        NewPanel.Padding = New System.Windows.Forms.Padding(3)
                        NewPanel.Controls.Add(newTextbox)
                        newTab.AttachedControl.Controls.Add(NewPanel)
                    End If
                Next
                For Each tab As SuperTabItem In TabList
                    tab.StartsNewTabLine = False
                    tab.BeginGroup = False
                    If Not WeekList.Contains(tab.Name.Replace("KW_", "")) Then
                        Stc_WorkDescription.Tabs.Remove(tab)
                    End If
                Next
                Stc_WorkDescription.Tabs.Sort()
                Stc_WorkDescription.Visible = True
                Stc_WorkDescription.Refresh()

            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub PopulateFields(ByVal AktOrder As clsLoadLists.OrderData)
        Try
            Helper_Invoke.Invoke_Control_Tag(Lbl_Headline, AktOrder)
            customer_id = AktOrder.customer_id
            Helper_Invoke.Invoke_Control_Text(Lbl_OrderId, AktOrder.order_id.ToString)
            Dim Result As New TimeShare_SearchOrders.SearchOrders.OfficeData
            Result = clsLoadLists.OfficeList.Find(Function(p1)
                                                      Return p1.office_id = AktOrder.office_id
                                                  End Function)
            If Not IsNothing(Result) Then
                Helper_Invoke.Invoke_Control_Text(LabelX4, Result.name)
            Else
                Helper_Invoke.Invoke_Control_Text(LabelX4, "")
            End If
            Lbl_OfficeID.Text = AktOrder.office_id.ToString
            Helper_Invoke.Invoke_Control_Text(Tb_Purchaser, AktOrder.customer_name, _newOrderCustomer)
            Helper_Invoke.Invoke_Control_Text(Tb_Customer, AktOrder.purchaser)
            Helper_Invoke.Invoke_DateTimeInput_value(Dti_OrderDate, CDate(AktOrder.order_date))

            Helper_Invoke.Invoke_Control_Text(Tb_ConstructionSite, AktOrder.site)
            Helper_Invoke.Invoke_Control_Text(Tb_LpNumber, AktOrder.construction)
            Helper_Invoke.Invoke_Control_Text(Tb_ContractNumber, AktOrder.kontrakt_nr)
            Helper_Invoke.Invoke_Control_Text(Tb_JobNumber, AktOrder.ger_order_nr)
            Helper_Invoke.Invoke_Control_Text(Tb_ExternalOrderId, AktOrder.best_nr)
            Helper_Invoke.Invoke_Control_Text(Tb_ExternalOrderIdNumber, AktOrder.best_nr1)

            Helper_Invoke.Invoke_Control_Text(TextBoxX1, AktOrder.subproject)
            Helper_Invoke.Invoke_Control_Text(TextBoxX9, AktOrder.cost_unit)
            Helper_Invoke.Invoke_Control_Text(TextBoxX11, AktOrder.user)
            Helper_Invoke.Invoke_Control_Text(TextBoxX12, AktOrder.cost_centre)
            Helper_Invoke.Invoke_Control_Text(TextBoxX13, AktOrder.order_pos_nr)
            Helper_Invoke.Invoke_Control_Text(TextBoxX14, AktOrder.build_height)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Length, AktOrder.length)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Width, AktOrder.width)
            Helper_Invoke.Invoke_DoubleInput_Value(DblInp_Height, AktOrder.height)
            Helper_Invoke.Invoke_Control_Text(TextBoxX20, AktOrder.work_description)

            Helper_Invoke.Invoke_Control_Text(TextBoxX18, AktOrder.place)

            Helper_Invoke.Invoke_Control_Text(TextBoxX19, AktOrder.project_nr)
            Helper_Invoke.Invoke_DateTimeInput_value(Dti_TimeOfSupply, CDate(AktOrder.delivery_date))
            Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput3, CDate(AktOrder.dismounting_date))
            Helper_Invoke.Invoke_ComboBoxEx_Text(ComboBoxEx1, AktOrder.ger_approval)
            If AktOrder.progress.ToLower = "new" Then
                Helper_Invoke.Invoke_LabelItem_Text(Auftragsstatus, "unbearbeitet")
                Helper_Invoke.Invoke_LabelItem_Image(Auftragsstatus, My.Resources.Traffic_red)
            ElseIf AktOrder.progress.ToLower = "open" Then
                Helper_Invoke.Invoke_LabelItem_Text(Auftragsstatus, "in Bearbeitung")
                Helper_Invoke.Invoke_LabelItem_Image(Auftragsstatus, My.Resources.Traffic_yellow)
            Else
                Helper_Invoke.Invoke_LabelItem_Text(Auftragsstatus, "")
                Helper_Invoke.Invoke_LabelItem_Image(Auftragsstatus, Nothing)
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_ExternalOrderId_LostFocus(sender As Object, e As EventArgs) Handles Tb_ExternalOrderId.LostFocus
        Dim query_feotbx7lf1p As String = ""
        Dim total As Integer = 0
        Dim MaxBestNr As Integer = 0
        Try
            Using feotbx7lf1p As New clsDBconnect
                If feotbx7lf1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_feotbx7lf1p = "SELECT count(*) FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    query_feotbx7lf1p = query_feotbx7lf1p & "`best_nr` LIKE ?best_nr? AND "
                    query_feotbx7lf1p = query_feotbx7lf1p & "`office_id` LIKE ?office_id? "
                    query_feotbx7lf1p = query_feotbx7lf1p & ";"
                    feotbx7lf1p.cmd.CommandText = query_feotbx7lf1p
                    feotbx7lf1p.cmd.Parameters.Clear()
                    feotbx7lf1p.cmd.Parameters.AddWithValue("?best_nr?", Tb_ExternalOrderId.Text)
                    feotbx7lf1p.cmd.Parameters.AddWithValue("?best_nr1?", Tb_ExternalOrderIdNumber.Text)
                    Dim OfficeData As New TimeShare_SearchOrders.SearchOrders.OfficeData
                    OfficeData = CType(LabelX4.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                    feotbx7lf1p.cmd.Parameters.AddWithValue("?office_id?", CType(LabelX4.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData).office_id)
                    query_feotbx7lf1p = query_feotbx7lf1p & "`office_id` LIKE ?office_id? "
                    'Debug.Print(clsHelperDB.ParameterQuery(feotbx7lf1p))
                    total = CInt(feotbx7lf1p.cmd.ExecuteScalar)
                    If total > 0 Then
                        query_feotbx7lf1p = "SELECT MAX(`best_nr1`) AS best_nr1 FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                        query_feotbx7lf1p = query_feotbx7lf1p & "`best_nr` LIKE ?best_nr? AND "
                        query_feotbx7lf1p = query_feotbx7lf1p & "`office_id` LIKE ?office_id? "
                        query_feotbx7lf1p = query_feotbx7lf1p & ";"
                        feotbx7lf1p.cmd.CommandText = query_feotbx7lf1p
                        feotbx7lf1p.cmd.Parameters.Clear()
                        feotbx7lf1p.cmd.Parameters.AddWithValue("?best_nr?", Tb_ExternalOrderId.Text)
                        feotbx7lf1p.cmd.Parameters.AddWithValue("?office_id?", CType(LabelX4.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData).office_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(feotbx7lf1p))
                        MaxBestNr = Helper_Convert.ConvertToInteger(feotbx7lf1p.cmd.ExecuteScalar, 0)
                        MaxBestNr += 1
                        Tb_ExternalOrderIdNumber.Text = MaxBestNr.ToString("000")
                    Else
                        Tb_ExternalOrderIdNumber.Text = 1.ToString("000")
                    End If

                End If
            End Using
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Stc_WorkDescription_TabItemClose(sender As Object, e As SuperTabStripTabItemCloseEventArgs) Handles Stc_WorkDescription.TabItemClose
                    Dim query_feoswdtic1p As String = ""
        Dim QueryResultInteger As integer=0
        Try
            Select Case MessageBoxEx.Show(Me, "Leistungsbeschreibung der Kalenderwoche " & e.Tab.Text & " jetzt löschen?", "Leistungsbeschreibung löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                    Using feoswdtic1p As New clsDBconnect
                        If feoswdtic1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_feoswdtic1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_order_WorkDescription & "` WHERE "
                            query_feoswdtic1p = query_feoswdtic1p & "`order_id` = ?order_id? AND "
                            query_feoswdtic1p = query_feoswdtic1p & "`KW` = ?KW? "
                            query_feoswdtic1p = query_feoswdtic1p & ";"
                            feoswdtic1p.cmd.CommandText = query_feoswdtic1p
                            feoswdtic1p.cmd.Parameters.Clear()
                            feoswdtic1p.cmd.Parameters.AddWithValue("?order_id?", Lbl_OrderId.Text)
                            feoswdtic1p.cmd.Parameters.AddWithValue("?KW?", e.Tab.Text)
                            Debug.Print(clsHelperDB.ParameterQuery(feoswdtic1p))
                            QueryResultInteger=feoswdtic1p.cmd.ExecuteNonQuery
                        End If
                    End Using
                    If QueryResultInteger > 0 Then
                        Dim itemToRemove As SuperTabItem = CType(e.Tab, SuperTabItem)
                        itemToRemove.AttachedControl.Text = ""
                        'Stc_WorkDescription.Controls.Remove(itemToRemove.AttachedControl)
                        'Stc_WorkDescription.Tabs.Remove(itemToRemove)
                        'Stc_WorkDescription.RecalcLayout()

                    Else
                        e.Cancel = True
                    End If
                Case DialogResult.No
                    e.Cancel = True
            End Select


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub

    Private Sub SwBtn_LeaveOrderOpen_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_LeaveOrderOpen.ValueChanged
        Helper.SelectWriteSettingsTo( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LeaveOrderOpen", SwBtn_LeaveOrderOpen.Value)

    End Sub

    Private Sub Btn_OpenHistory_Click(sender As Object, e As EventArgs) Handles Btn_OpenHistory.Click
        Using dlg_frmShowHistory As New frmShowHistory
            dlg_frmShowHistory.order_id = CInt(Lbl_OrderId.Text)
            dlg_frmShowHistory.ShowDialog(Me)
        End Using

    End Sub

End Class