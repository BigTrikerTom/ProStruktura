Imports System.ComponentModel
Imports System.Drawing
Imports System.Threading

Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors

Imports ikvm.extensions

Imports log4net
Imports log4net.Core

Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error
Imports TimeShare_SearchOrders

Public Class clsLoadLists
    Friend Shared Thread_LoadCustomerList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadOfficeList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadUserGroupsList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadOrderList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadMailPlaceholderList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadPersonalList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadPersonalGroupList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadUserList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadMaterialList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadMaterialGroupList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadEmploymentList As Thread = New Thread(Sub() dummy())
    Friend Shared Thread_LoadCountryList As Thread = New Thread(Sub() dummy())

    Private Shared LastCange_CustomerList As Date = Nothing
    Private Shared LastCange_OfficeList As Date = Nothing
    Private Shared ReadOnly LastCange_UserGroupsList As Date = Nothing
    Private Shared LastCange_OrderList As Date = Nothing
    Private Shared LastCange_MailPlaceholderList As Date = Nothing
    Private Shared LastCange_PersonalList As Date = Nothing
    Private Shared LastCange_PersonalGroupList As Date = Nothing
    Private Shared LastCange_UserList As Date = Nothing
    Private Shared LastCange_MaterialList As Date = Nothing
    Private Shared LastCange_MaterialGroupList As Date = Nothing
    Private Shared LastCange_EmploymentList As Date = Nothing
    Private Shared LastCange_CountryList As Date = Nothing

    Private ReadOnly _clsHelperDB As clsHelperDB
    'Private ReadOnly _clsDBconnectLocal As clsDBconnectLocal
    'Private ReadOnly _clsLoadLists As clsLoadLists
    Friend Sub New()
        ' Initialisiere eine Instanz von Ctl_SearchOrders1
        _clsHelperDB = New clsHelperDB()
        '_clsDBconnectLocal = New clsDBconnectLocal()
        '_clsLoadLists = New clsLoadLists()
    End Sub

    Public Structure MaterialListDef
        Friend id As Integer
        Friend customer_id As Integer
        Friend MaterialGroup As String
        Friend group_id As Integer
        Friend MaterialGroup_color As Color
        Friend MaterialGroup_colorString As String
        Friend sku_intern As String
        Friend sku_extern As String
        Friend gruppe As String
        Friend parentgroup As String
        Friend bezeichnung As String
        Friend beschreibung1 As String
        Friend beschreibung2 As String
        Friend einheit As String
        Friend preis As Double
        Friend staffelpreis As Double
        Friend availability As Boolean
        Friend AllowEmployee As Boolean
        Friend comment As String
        Friend sort As Integer
        Friend grsort As Integer
        Friend fixed As Integer
        Friend faktor01 As Double
        Friend faktor02 As Double
        Friend faktor03 As Double
        Friend faktor04 As Double
        Friend faktor05 As Double
        Friend faktor06 As Double
        Friend faktor07 As Double
        Friend faktor08 As Double
        Friend faktor09 As Double
        Friend faktor10 As Double
        Friend faktor11 As Double
        Friend faktor12 As Double
        Friend faktor13 As Double
        Friend faktor14 As Double
        Friend faktor15 As Double
        Friend faktor16 As Double
        Friend faktor17 As Double
        Friend faktor18 As Double
        Friend faktor19 As Double
        Friend faktor20 As Double
    End Structure

    Public Structure MaterialGroupListDef
        Friend id As Integer
        Friend group_id As Integer
        Friend name As String
        Friend sort As Integer
        Friend view As Boolean
        Friend bkgcolor As String
        Friend fullname As String
    End Structure

    Public Structure CustomerData
        Friend id As Integer
        Friend office_id As Integer
        Friend customer_id As Integer
        Friend vendor_id As String
        Friend order_pos_nr As Integer
        Friend display_name As String
        Friend firmenname As String
        Friend strasse As String
        Friend plz As String
        Friend ort As String
        Friend land As String
        Friend email As String
        Friend telefon As String
        Friend anspr_name As String
        Friend anspr_telefon As String
        Friend anspr_mobil As String
        Friend anspr_email As String
        Friend mail_orderaddress As String
        Friend mail_ordername As String
        Friend mail_orderconfirmaddress As String
        Friend mail_orderconfirmname As String
        Friend mail_dldaddress As String
        Friend mail_dldname As String
        Friend mail_reportingaddress As String
        Friend mail_reportingname As String

        Friend mail_freigabe As String
        Friend mail_aufmass As String
        Friend OpeningHours As String
        Friend deputy As String
        Friend mail_order_subject As String
        Friend mail_order_body_text As String
        Friend mail_order_body_html As String
        Friend mail_orderconfirm_subject As String
        Friend mail_orderconfirm_body_text As String
        Friend mail_orderconfirm_body_html As String
        Friend mail_dldexport_subject As String
        Friend mail_dldexport_body_text As String
        Friend mail_dldexport_body_html As String
        Friend mail_reporting_subject As String
        Friend mail_reporting_body_text As String
        Friend mail_reporting_body_html As String
    End Structure
    Public Structure OrderData
        Friend id As Integer
        Friend office_id As Integer
        Friend office As String
        Friend customer_id As Integer
        Friend order_id As Integer
        Friend best_nr As String
        Friend best_nr1 As String
        Friend order_date As Date
        Friend customer_name As String
        Friend purchaser As String
        Friend gerbestnr As String
        Friend site As String
        Friend construction As String
        Friend kontrakt_nr As String
        Friend ger_order_nr As String
        Friend subproject As String
        Friend cost_unit As String
        Friend user As String
        Friend cost_centre As String
        Friend order_pos_nr As String
        Friend project_nr As String
        Friend build_height As String
        Friend length As Double
        Friend width As Double
        Friend height As Double
        Friend place As String
        Friend delivery_date As Date
        Friend dismounting_date As Date
        Friend ger_approval As String
        Friend DirectedHours As String
        Friend work_description As String
        Friend progress As String
        Friend writeable_h_order As Boolean
        Friend writeable_b_order As Boolean
        Friend writeable_h_aufmass As Boolean
        Friend writeable_b_aufmass As Boolean
        Friend writeable_h_freigabe As Boolean
        Friend writeable_b_freigabe As Boolean
        Friend writeable_h_abbau As Boolean
        Friend writeable_b_abbau As Boolean
        Friend order_created_by As String
        Friend order_created_date As Date
        Friend order_date_abbau As Date

    End Structure
    Friend Structure OfficeData
        Friend id As Integer
        Friend office_id As Integer
        Friend name As String
        Friend strasse As String
        Friend hsnr As String
        Friend plz As String
        Friend ort As String
        Friend telefon As String
        Friend fax As String
        Friend email As String
        Friend comment As String
    End Structure
    Friend Structure UserGroupsData
        Friend id As Integer
        Friend groupname As String
        Friend friendlyname As String
        Friend comment As String
        Friend isdefault As Boolean
    End Structure
    Friend Structure MailPlaceholder
        Friend id As Integer
        Friend name As String
        Friend placeholder As String
        Friend tablename As String
        Friend tablefield1 As String
        Friend divider1 As String
        Friend tablefield2 As String
        Friend divider2 As String
        Friend tablefield3 As String

        Friend replace As String
    End Structure
    Friend Structure PersonalData
        Friend id As Integer
        'Friend status As String
        Friend name As String
        Friend vorname As String
        Friend fullname As String
        Friend office_id As String
        Friend groups As String
        'Friend group_short As String
        Friend employment As String
        Friend phone_office As String
        Friend phone_office_mobile As String
        Friend phone_private As String
        Friend phone_private_mobile As String
        Friend email_office As String
        Friend email_private As String
        Friend active As Boolean
    End Structure
    Friend Structure PersonalGroupDef
        Friend id As Integer
        'Friend status As String
        Friend groups As String
        'Friend group_short As String
        Friend creation As Boolean
        Friend revision As Boolean
        Friend finish As Boolean
        Friend approval As Boolean
        Friend foreman As Boolean
        Friend worker As Boolean
    End Structure
    Friend Structure UserData
        Friend id As Integer
        Friend username As String
        Friend pwd As String
        Friend fullname As String
        Friend groups As String
        Friend clients As String
        Friend email As String
        Friend office As String
        Friend active As String
        Friend image As Image
        Friend lastlogon_date As Date
        Friend logoncount As Integer
        Friend failedcount As Integer
        Friend isUser As Boolean
        Friend isAdmin As Boolean
        Friend isSysAdmin As Boolean
        Friend isDeveloper As Boolean
        Friend Signature As Byte()
        Friend SignatureFile As String
        Friend CertPassword As String
        Friend SignatureLength As Long
        Friend isSignatureActive As Boolean
    End Structure

    Friend Structure EmploymentDef
        Friend id As Integer
        Friend employment_id As Integer
        Friend name As String
        Friend sort As Integer
    End Structure
    Friend Structure CountryListDef
        Friend id As Integer
        Friend kontinent As String
        Friend name_de As String
        Friend name_en As String
        Friend iso_2 As String
        Friend iso_3 As String
        Friend waehrung As String
        Friend vorwahl As String
    End Structure
    Friend Structure OrderDataMaterial
        Friend id As Integer
        Friend office_id As Integer
        Friend MaterialGroup As String
        Friend group_id As Integer
        Friend customer_id As Integer
        Friend order_id As Integer
        Friend sku_extern As String
        Friend sel_material As String
        Friend material_group As Integer
        Friend KW As String
        Friend DateFrom As Date
        Friend DateTo As Date
        Friend employee As String
        Friend employee_id As Integer
        Friend beschreibung1 As String
        Friend einheit As String
        Friend sel_menge As Double
        Friend sel_menge_abbau As Double
        Friend preis As Double
        Friend staffelpreis As Double
        Friend faktor01 As Double
        Friend faktor02 As Double
        Friend faktor03 As Double
        Friend faktor04 As Double
        Friend faktor05 As Double
        Friend faktor06 As Double
        Friend faktor07 As Double
        Friend faktor08 As Double
        Friend faktor09 As Double
        Friend faktor10 As Double
        Friend faktor11 As Double
        Friend faktor12 As Double
        Friend faktor13 As Double
        Friend faktor14 As Double
        Friend faktor15 As Double
        Friend faktor16 As Double
        Friend faktor17 As Double
        Friend faktor18 As Double
        Friend faktor19 As Double
        Friend faktor20 As Double
        Friend isReturn As Boolean
        Friend isChanged As Boolean
        Friend isDldExportet As Boolean
        Friend Action As String
    End Structure
    Friend Structure OrderDataRegie
        Friend id As Integer
        Friend order_id As Integer
        Friend material_group As Integer
        Friend group_id As Integer
        Friend employee_name As String
        Friend DirectedHours_pos As String
        Friend DirectedHours_bez As String
        Friend qualification As String
        Friend KW As String
        Friend hourly_addition As Double
        Friend percent_addition As Double
        Friend comment As String
        Friend monday_v_from As String
        Friend monday_v_to As String
        Friend monday_n_from As String
        Friend monday_n_to As String
        Friend monday_hour As Double
        Friend tuesday_v_from As String
        Friend tuesday_v_to As String
        Friend tuesday_n_from As String
        Friend tuesday_n_to As String
        Friend tuesday_hour As Double
        Friend wednesday_v_from As String
        Friend wednesday_v_to As String
        Friend wednesday_n_from As String
        Friend wednesday_n_to As String
        Friend wednesday_hour As Double
        Friend thursday_v_from As String
        Friend thursday_v_to As String
        Friend thursday_n_from As String
        Friend thursday_n_to As String
        Friend thursday_hour As Double
        Friend friday_v_from As String
        Friend friday_v_to As String
        Friend friday_n_from As String
        Friend friday_n_to As String
        Friend friday_hour As Double
        Friend saturday_v_from As String
        Friend saturday_v_to As String
        Friend saturday_n_from As String
        Friend saturday_n_to As String
        Friend saturday_hour As Double
        Friend sunday_v_from As String
        Friend sunday_v_to As String
        Friend sunday_n_from As String
        Friend sunday_n_to As String
        Friend sunday_hour As Double
        Friend hour_total As Double
        Friend hour_price As Double
        Friend last_update As Date
        Friend isReturn As Boolean
        Friend isChanged As Boolean
        Friend isDldExportet As Boolean
        Friend FirstDate As Date
        Friend Action As String
    End Structure




#Region "Properties"
    Private Shared _units As List(Of ComboItem)
    Friend Shared Property Units() As List(Of ComboItem)
        Get
            Return _units
        End Get
        Set(ByVal value As List(Of ComboItem))
            _units = value
        End Set
    End Property
    Private Shared _groups As List(Of ComboItem)
    Friend Shared Property Groups() As List(Of ComboItem)
        Get
            Return _groups
        End Get
        Set(ByVal value As List(Of ComboItem))
            _groups = value
        End Set
    End Property
    Private Shared _CustomerList As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
    Friend Shared Property CustomerList(ByVal Optional WaitFor As Boolean = True) As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Get
            Thread_LoadCustomerList = New Thread(Sub() _CustomerList = LoadCustomerList(_CustomerList))
            Thread_LoadCustomerList.IsBackground = True
            Thread_LoadCustomerList.Name = "Thread_LoadCustomerList"
            Thread_LoadCustomerList.Start()
            If WaitFor Then
                Do While Thread_LoadCustomerList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _CustomerList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData))
            _CustomerList = value
        End Set
    End Property
    Private Shared _OfficeList As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
    Friend Shared Property OfficeList(ByVal Optional WaitFor As Boolean = True) As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
        Get
            Thread_LoadOfficeList = New Thread(Sub() _OfficeList = LoadOfficeList(_OfficeList))
            Thread_LoadOfficeList.IsBackground = True
            Thread_LoadOfficeList.Name = "Thread_LoadOfficeList"
            Thread_LoadOfficeList.Start()
            If WaitFor Then
                Do While Thread_LoadOfficeList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _OfficeList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData))
            _OfficeList = value
        End Set
    End Property
    Private Shared _UserGroupsList As List(Of UserGroupsData)
    Friend Shared Property UserGroupsList(ByVal Optional WaitFor As Boolean = True) As List(Of UserGroupsData)
        Get
            Thread_LoadUserGroupsList = New Thread(Sub() _UserGroupsList = LoadUserGroupsList(_UserGroupsList))
            Thread_LoadUserGroupsList.IsBackground = True
            Thread_LoadUserGroupsList.Name = "Thread_LoadUserGroupsList"
            Thread_LoadUserGroupsList.Start()
            If WaitFor Then
                Do While Thread_LoadUserGroupsList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _UserGroupsList
        End Get
        Set(ByVal value As List(Of UserGroupsData))
            _UserGroupsList = value
        End Set
    End Property
    Private Shared _OrderList As List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
    Friend Shared Property OrderList(ByVal Optional WaitFor As Boolean = True) As List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
        Get
            Thread_LoadOrderList = New Thread(Sub() _OrderList = LoadOrderList(_OrderList))
            Thread_LoadOrderList.IsBackground = True
            Thread_LoadOrderList.Name = "Thread_LoadOrderList"
            Thread_LoadOrderList.Start()
            If WaitFor Then
                Do While Thread_LoadOrderList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _OrderList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.OrderData))
            _OrderList = value
        End Set
    End Property
    Private Shared _mailPlaceholderList As List(Of MailPlaceholder)
    Friend Shared Property MailPlaceholderList(ByVal Optional WaitFor As Boolean = True) As List(Of MailPlaceholder)
        Get
            Thread_LoadMailPlaceholderList = New Thread(Sub() _mailPlaceholderList = LoadMailPlaceholderList(_mailPlaceholderList))
            Thread_LoadMailPlaceholderList.IsBackground = True
            Thread_LoadMailPlaceholderList.Name = "Thread_LoadMailPlaceholderList"
            Thread_LoadMailPlaceholderList.Start()
            If WaitFor Then
                Do While Thread_LoadMailPlaceholderList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _mailPlaceholderList
        End Get
        Set(ByVal value As List(Of MailPlaceholder))
            _mailPlaceholderList = value
        End Set
    End Property
    Private Shared _PersonalList As List(Of PersonalData)
    Friend Shared Property PersonalList(ByVal Optional WaitFor As Boolean = True) As List(Of PersonalData)
        Get
            Thread_LoadPersonalList = New Thread(Sub() _PersonalList = LoadPersonalList(_PersonalList))
            Thread_LoadPersonalList.IsBackground = True
            Thread_LoadPersonalList.Name = "Thread_LoadPersonalList"
            Thread_LoadPersonalList.Start()
            If WaitFor Then
                Do While Thread_LoadPersonalList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _PersonalList
        End Get
        Set(ByVal value As List(Of PersonalData))
            _PersonalList = value
        End Set
    End Property
    Private Shared _PersonalGroupList As List(Of PersonalGroupDef)
    Friend Shared Property PersonalGroupList(ByVal Optional WaitFor As Boolean = True) As List(Of PersonalGroupDef)
        Get
            Thread_LoadPersonalGroupList = New Thread(Sub() _PersonalGroupList = LoadPersonalGroupList(_PersonalGroupList))
            Thread_LoadPersonalGroupList.IsBackground = True
            Thread_LoadPersonalGroupList.Name = "Thread_LoadPersonalGroupList"
            Thread_LoadPersonalGroupList.Start()
            If WaitFor Then
                Do While Thread_LoadPersonalGroupList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _PersonalGroupList
        End Get
        Set(ByVal value As List(Of PersonalGroupDef))
            _PersonalGroupList = value
        End Set
    End Property
    Private Shared _UserList As List(Of UserData)
    Friend Shared Property UserList(ByVal Optional WaitFor As Boolean = True) As List(Of UserData)
        Get
            Thread_LoadUserList = New Thread(Sub() _UserList = LoadUserList(_UserList))
            Thread_LoadUserList.IsBackground = True
            Thread_LoadUserList.Name = "Thread_LoadUserList"
            Thread_LoadUserList.Start()
            If WaitFor Then
                Do While Thread_LoadUserList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _UserList
        End Get
        Set(ByVal value As List(Of UserData))
            _UserList = value
        End Set
    End Property
    Private Shared _MaterialList As List(Of MaterialListDef)
    Friend Shared Property MaterialList(ByVal Optional WaitFor As Boolean = True) As List(Of MaterialListDef)
        Get
            Thread_LoadMaterialList = New Thread(Sub() _MaterialList = LoadMaterialList(_MaterialList))
            Thread_LoadMaterialList.IsBackground = True
            Thread_LoadMaterialList.Name = "Thread_LoadMaterialList"
            Thread_LoadMaterialList.Start()
            If WaitFor Then
                Do While Thread_LoadMaterialList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _MaterialList
        End Get
        Set(ByVal value As List(Of MaterialListDef))
            _MaterialList = value
        End Set
    End Property
    Private Shared _MaterialGroupList As List(Of MaterialGroupListDef)
    Friend Shared Property MaterialGroupList(ByVal Optional WaitFor As Boolean = True) As List(Of MaterialGroupListDef)
        Get
            Thread_LoadMaterialGroupList = New Thread(Sub() _MaterialGroupList = LoadMaterialGroupList(_MaterialGroupList))
            Thread_LoadMaterialGroupList.IsBackground = True
            Thread_LoadMaterialGroupList.Name = "Thread_LoadMaterialGroupList"
            Thread_LoadMaterialGroupList.Start()
            If WaitFor Then
                Do While Thread_LoadMaterialGroupList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _MaterialGroupList
        End Get
        Set(ByVal value As List(Of MaterialGroupListDef))
            _MaterialGroupList = value
        End Set
    End Property
    Private Shared _EmploymentList As List(Of EmploymentDef)
    Friend Shared Property EmploymentList(ByVal Optional WaitFor As Boolean = True) As List(Of EmploymentDef)
        Get
            Thread_LoadEmploymentList = New Thread(Sub() _EmploymentList = LoadEmploymentList(_EmploymentList))
            Thread_LoadEmploymentList.IsBackground = True
            Thread_LoadEmploymentList.Name = "Thread_LoadEmploymentList"
            Thread_LoadEmploymentList.Start()
            If WaitFor Then
                Do While Thread_LoadEmploymentList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _EmploymentList
        End Get
        Set(ByVal value As List(Of EmploymentDef))
            _EmploymentList = value
        End Set
    End Property
    Private Shared _CountryList As List(Of CountryListDef)
    Friend Shared Property CountryList(ByVal Optional WaitFor As Boolean = True) As List(Of CountryListDef)
        Get
            Thread_LoadCountryList = New Thread(Sub() _CountryList = LoadCountryList(_CountryList))
            Thread_LoadCountryList.IsBackground = True
            Thread_LoadCountryList.Name = "Thread_LoadCountryList"
            Thread_LoadCountryList.Start()
            If WaitFor Then
                Do While Thread_LoadCountryList.IsAlive
                    Application.DoEvents()
                Loop
            End If
            Return _CountryList
        End Get
        Set(ByVal value As List(Of CountryListDef))
            _CountryList = value
        End Set
    End Property

    ' ===============================================================================

#End Region
    'Friend Shared MaterialGroupList As New List(Of MaterialGroupListDef)
    'Friend Shared MaterialList As New List(Of MaterialListDef)

#Region "Listen laden"
    Private Shared Sub dummy()

    End Sub

    Private Shared Function LoadMailPlaceholderList(ByVal MailPlaceholderLstExists As List(Of MailPlaceholder)) As List(Of MailPlaceholder)
        Dim query_clllmpl1p As String = ""
        Dim MailPlaceholderLst As New List(Of MailPlaceholder)
        Dim mp As New MailPlaceholder

        Try
            Using clllmpl1p As New clsDBconnect
                If clllmpl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_clllmpl1p = "SELECT update_time AS LastCange_MailPlaceholderList FROM information_schema.tables tab "
                    query_clllmpl1p = query_clllmpl1p & "WHERE table_type = 'BASE TABLE' "
                    query_clllmpl1p = query_clllmpl1p & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query_clllmpl1p = query_clllmpl1p & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query_clllmpl1p = query_clllmpl1p & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_mail_placeholder & "' "
                    query_clllmpl1p = query_clllmpl1p & ";"
                    clllmpl1p.cmd.CommandText = query_clllmpl1p
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(clllmpl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_MailPlaceholderList) OrElse IsNothing(MailPlaceholderLstExists) OrElse MailPlaceholderLstExists.Count = 0 OrElse LastUpdateTime > LastCange_MailPlaceholderList Then
                        query_clllmpl1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_mail_placeholder & "` "
                        query_clllmpl1p = query_clllmpl1p & "ORDER BY `name` ASC "
                        query_clllmpl1p = query_clllmpl1p & ";"
                        clllmpl1p.cmd.CommandText = query_clllmpl1p
                        'Debug.Print(clsHelperDB.ParameterQuery(clllmpl1p))
                        Using reader_clllmpl1p As MySqlDataReader = clllmpl1p.cmd.ExecuteReader
                            While reader_clllmpl1p.Read()
                                'Application.DoEvents()
                                mp = New MailPlaceholder
                                mp.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_clllmpl1p("id"), 0)
                                mp.name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("name"), False, "")
                                mp.placeholder = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("placeholder"), False, "")
                                mp.tablename = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("tablename"), False, "")
                                mp.tablefield1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("tablefield1"), False, "")
                                mp.divider1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("divider1"), False, "")
                                mp.tablefield2 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("tablefield2"), False, "")
                                mp.divider2 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("divider2"), False, "")
                                mp.tablefield3 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_clllmpl1p("tablefield3"), False, "")
                                MailPlaceholderLst.Add(mp)
                            End While
                        End Using
                    Else
                        MailPlaceholderLst = MailPlaceholderLstExists
                    End If
                    LastCange_MailPlaceholderList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return MailPlaceholderLst
    End Function
    Friend Shared Function LoadCustomerList(ByVal CustomerLstExists As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)) As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Dim CustomerLst As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Dim query As String = ""
        Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData

        Try
            Using fmlcl1p As New clsDBconnect
                If fmlcl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastUpdateTime FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_customers & "' "
                    query = query & ";"
                    fmlcl1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlcl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_CustomerList) OrElse IsNothing(CustomerLstExists) OrElse CustomerLstExists.Count = 0 OrElse LastUpdateTime > LastCange_CustomerList Then
                        query = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_customers & "` "
                        query = query & "WHERE "
                        query = query & "`display_name` NOT LIKE ?display_name? "
                        query = query & ";"
                        fmlcl1p.cmd.CommandText = query
                        fmlcl1p.cmd.Parameters.Clear()
                        fmlcl1p.cmd.Parameters.AddWithValue("?display_name?", "")
                        Dim total As Integer = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(fmlcl1p.cmd.ExecuteScalar, 0)
                        Dim count As Integer = 0
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` "
                        query = query & "WHERE "
                        query = query & "`display_name` NOT LIKE ?display_name? "
                        query = query & "ORDER BY `display_name` ASC "
                        query = query & ";"
                        fmlcl1p.cmd.CommandText = query
                        fmlcl1p.cmd.Parameters.Clear()
                        fmlcl1p.cmd.Parameters.AddWithValue("?display_name?", "")
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlcl1p))

                        Using reader_fmlcl1p As MySqlDataReader = fmlcl1p.cmd.ExecuteReader
                            While reader_fmlcl1p.Read()
                                'Application.DoEvents()
                                Customer = New TimeShare_SearchOrders.SearchOrders.CustomerData
                                Customer.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlcl1p("id"), 0)
                                Customer.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlcl1p("office_id"), 0)
                                Customer.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlcl1p("customer_id"), 0)
                                Customer.vendor_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("vendor_id"), False, "")
                                Customer.order_pos_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlcl1p("order_pos_nr"), 0)
                                Customer.display_name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("display_name"), False, "")
                                Customer.firmenname = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("firmenname"), False, "")
                                Customer.strasse = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("strasse"), False, "")
                                Customer.plz = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("plz"), False, "")
                                Customer.ort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("ort"), False, "")
                                Customer.land = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("Land"), False, "")
                                Customer.email = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("email"), False, "")
                                Customer.telefon = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("telefon"), False, "")
                                Customer.anspr_name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("anspr_name"), False, "")
                                Customer.anspr_telefon = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("anspr_telefon"), False, "")
                                Customer.anspr_mobil = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("anspr_mobil"), False, "")
                                Customer.anspr_email = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("anspr_email"), False, "")
                                Customer.mail_orderaddress = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_orderaddress"), False, "")
                                Customer.mail_orderconfirmaddress = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_orderconfirmaddress"), False, "")
                                Customer.mail_freigabe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_freigabe"), False, "")
                                Customer.mail_aufmass = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_aufmass"), False, "")
                                Customer.OpeningHours = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("OpeningHours"), False, "")
                                Customer.deputy = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("deputy"), False, "")
                                Customer.mail_order_subject = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_order_subject"), False, "")
                                Customer.mail_order_body_text = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_order_body_text"), False, "")
                                Customer.mail_order_body_html = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_order_body_html"), False, "")
                                Customer.mail_orderconfirm_subject = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_orderconfirm_subject"), False, "")
                                Customer.mail_orderconfirm_body_text = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_orderconfirm_body_text"), False, "")
                                Customer.mail_orderconfirm_body_html = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_orderconfirm_body_html"), False, "")
                                Customer.mail_dldexport_subject = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_dldexport_subject"), False, "")
                                Customer.mail_dldexport_body_text = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_dldexport_body_text"), False, "")
                                Customer.mail_dldexport_body_html = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("mail_dldexport_body_html"), False, "")
                                CustomerLst.Add(Customer)
                                count += 1
                            End While
                        End Using
                    Else
                        CustomerLst = CustomerLstExists
                    End If
                    LastCange_CustomerList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return CustomerLst
    End Function
    Friend Shared Function LoadOfficeList(ByVal OfficeListOfExists As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)) As List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
        Dim query As String = ""
        Dim OfficeListOf As New List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
        Dim Office As New TimeShare_SearchOrders.SearchOrders.OfficeData

        Try
            Using fmlol1p As New clsDBconnect
                If fmlol1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_OfficeList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_offices & "' "
                    query = query & ";"
                    fmlol1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlol1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_OfficeList) OrElse IsNothing(OfficeListOfExists) OrElse OfficeListOfExists.Count = 0 OrElse LastUpdateTime > LastCange_OfficeList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_offices & "` "
                        query = query & ";"
                        fmlol1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlol1p))
                        Using reader_fmlol1p As MySqlDataReader = fmlol1p.cmd.ExecuteReader
                            While reader_fmlol1p.Read()
                                'Application.DoEvents()
                                Office = New TimeShare_SearchOrders.SearchOrders.OfficeData
                                Office.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlol1p("id"), 0)
                                Office.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlol1p("office_id"), 0)
                                Office.name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("name"), False, "")
                                Office.strasse = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("strasse"), False, "")
                                Office.hsnr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("hsnr"), False, "")
                                Office.plz = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("plz"), False, "")
                                Office.ort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("ort"), False, "")
                                Office.telefon = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("telefon"), False, "")
                                Office.fax = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("fax"), False, "")
                                Office.email = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("email"), False, "")
                                Office.comment = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlol1p("comment"), False, "")
                                OfficeListOf.Add(Office)
                            End While
                        End Using
                    Else
                        OfficeListOf = OfficeListOfExists
                    End If
                    LastCange_OfficeList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return OfficeListOf
    End Function
    Friend Shared Function LoadUserGroupsList(ByVal UserGroupsLstExists As List(Of UserGroupsData)) As List(Of UserGroupsData)

        Dim query As String = ""
        Dim i As Integer = -1
        Dim UserGroupsLst As New List(Of UserGroupsData)
        Try
            Dim UserGroups(4) As UserGroupsData
            i += 1
            UserGroups(i).id = i
            UserGroups(i).groupname = "User"
            UserGroups(i).friendlyname = "Benutzer"
            UserGroups(i).comment = "Normale Benutzer"
            UserGroups(i).isdefault = True
            UserGroupsLst.Add(UserGroups(i))

            i += 1
            UserGroups(i).id = i
            UserGroups(i).groupname = "Admin"
            UserGroups(i).friendlyname = "Administrator"
            UserGroups(i).comment = "Administrator"
            UserGroups(i).isdefault = False
            UserGroupsLst.Add(UserGroups(i))

            i += 1
            UserGroups(i).id = i
            UserGroups(i).groupname = "SysAdmin"
            UserGroups(i).friendlyname = "System Administrator"
            UserGroups(i).comment = "Administrator mit erweiterten Rechten 	"
            UserGroups(i).isdefault = False
            UserGroupsLst.Add(UserGroups(i))

            i += 1
            UserGroups(i).id = i
            UserGroups(i).groupname = "Developer"
            UserGroups(i).friendlyname = "Entwickler"
            UserGroups(i).comment = "Entwickler"
            UserGroups(i).isdefault = False
            UserGroupsLst.Add(UserGroups(i))




        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return UserGroupsLst
    End Function
    Friend Shared Function LoadOrderList(ByVal OrderLstExists As List(Of TimeShare_SearchOrders.SearchOrders.OrderData)) As List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
        Dim query As String = ""
        Dim OrderLst As New List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
        Dim Order As New TimeShare_SearchOrders.SearchOrders.OrderData

        Try
            Using fmlorl1p As New clsDBconnect
                If fmlorl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_OrderList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_order_main & "' "
                    query = query & ";"
                    fmlorl1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlorl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_OrderList) OrElse IsNothing(OrderLstExists) OrElse OrderLstExists.Count = 0 OrElse LastUpdateTime > LastCange_OrderList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` "
                        query = query & ";"
                        fmlorl1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlorl1p))
                        Using reader_fmlorl1p As MySqlDataReader = fmlorl1p.cmd.ExecuteReader
                            While reader_fmlorl1p.Read()
                                'Application.DoEvents()
                                Order = New TimeShare_SearchOrders.SearchOrders.OrderData
                                Order.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlorl1p("id"), 0)
                                Order.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlorl1p("office_id"), 0)
                                Order.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlorl1p("customer_id"), 0)
                                Order.order_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlorl1p("order_id"), 0)
                                Order.best_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("best_nr"), False, "")
                                Order.best_nr1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("best_nr1"), False, "")
                                Order.order_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlorl1p("order_date"), Nothing)
                                Order.customer_name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("customer_name"), False, "")
                                Order.purchaser = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("purchaser"), False, "")
                                Order.gerbestnr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("gerbestnr"), False, "")
                                Order.site = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("site"), False, "")
                                Order.construction = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("construction"), False, "")
                                Order.kontrakt_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("kontrakt_nr"), False, "")
                                Order.ger_order_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("ger_order_nr"), False, "")
                                Order.subproject = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("subproject"), False, "")
                                Order.cost_unit = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("cost_unit"), False, "")
                                Order.user = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("user"), False, "")
                                Order.cost_centre = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("cost_centre"), False, "")
                                Order.order_pos_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("order_pos_nr"), False, "")
                                Order.project_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("project_nr"), False, "")
                                Order.build_height = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("build_height"), False, "")
                                Order.length = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_fmlorl1p("length"), 0)
                                Order.width = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_fmlorl1p("width"), 0)
                                Order.height = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_fmlorl1p("height"), 0)
                                Order.place = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("place"), False, "")
                                Order.delivery_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlorl1p("delivery_date"), Nothing)
                                Order.dismounting_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlorl1p("dismounting_date"), Nothing)
                                Order.ger_approval = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("ger_approval"), False, "")
                                Order.DirectedHours = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("DirectedHours"), False, "")
                                Order.office = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("office"), False, "")
                                Order.progress = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("progress"), False, "")
                                Order.writeable_h_order = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_h_order"), False)
                                Order.writeable_b_order = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_b_order"), False)
                                Order.writeable_h_aufmass = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_h_aufmass"), False)
                                Order.writeable_b_aufmass = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_b_aufmass"), False)
                                Order.writeable_h_freigabe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_h_freigabe"), False)
                                Order.writeable_b_freigabe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_b_freigabe"), False)
                                Order.writeable_h_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_h_abbau"), False)
                                Order.writeable_b_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlorl1p("writeable_b_abbau"), False)
                                Order.order_created_by = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlorl1p("order_created_by"), False, "")
                                Order.order_created_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlorl1p("order_created_date"), Nothing)
                                Order.order_date_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlorl1p("order_date_abbau"), Nothing)
                                OrderLst.Add(Order)
                            End While
                        End Using
                    Else
                        OrderLst = OrderLstExists
                    End If
                    LastCange_OrderList = LastUpdateTime
                End If
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return OrderLst
    End Function
    Friend Shared Function LoadPersonalList(ByVal PersonalLstExists As List(Of PersonalData)) As List(Of PersonalData)
        Dim query As String = ""
        Dim PersonalLst As New List(Of PersonalData)
        Dim Personal As New PersonalData

        Try
            Using fmljl1p As New clsDBconnect
                If fmljl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_PersonalList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_personal & "' "
                    query = query & ";"
                    fmljl1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmljl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_PersonalList) OrElse IsNothing(PersonalLstExists) OrElse PersonalLstExists.Count = 0 OrElse LastUpdateTime > LastCange_PersonalList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_personal & "` "
                        query = query & ";"
                        fmljl1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmljl1p))
                        Using reader_fmljl1p As MySqlDataReader = fmljl1p.cmd.ExecuteReader
                            While reader_fmljl1p.Read()
                                'Application.DoEvents()
                                Personal = New PersonalData
                                Personal.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmljl1p("id"), 0)
                                Personal.name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("name"), False, "")
                                Personal.vorname = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("vorname"), False, "")
                                Personal.fullname = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("fullname"), False, "")
                                Personal.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("office_id"), False, "")
                                Personal.groups = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("groups"), False, "")
                                Personal.employment = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("employment"), False, "")
                                Personal.phone_office = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("phone_office"), False, "")
                                Personal.phone_office_mobile = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("phone_office_mobile"), False, "")
                                Personal.phone_private = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("phone_private"), False, "")
                                Personal.phone_private_mobile = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("phone_private_mobile"), False, "")
                                Personal.email_office = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("email_office"), False, "")
                                Personal.email_private = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("email_private"), False, "")
                                Personal.active = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("active"), False)
                                PersonalLst.Add(Personal)
                            End While
                        End Using
                    Else
                        PersonalLst = PersonalLstExists
                    End If
                    LastCange_PersonalList = LastUpdateTime
                End If
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return PersonalLst
    End Function
    Friend Shared Function LoadPersonalGroupList(ByVal PersonalGroupLstExists As List(Of PersonalGroupDef)) As List(Of PersonalGroupDef)
        Dim query As String = ""
        Dim PersonalGroupLst As New List(Of PersonalGroupDef)
        Dim PersonalGrp As New PersonalGroupDef

        Try
            Using fmljl1p As New clsDBconnect
                If fmljl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_PersonalGroupList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_personal_groups & "' "
                    query = query & ";"
                    fmljl1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmljl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_PersonalGroupList) OrElse IsNothing(PersonalGroupLstExists) OrElse PersonalGroupLstExists.Count = 0 OrElse LastUpdateTime > LastCange_PersonalGroupList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_personal_groups & "` "
                        query = query & ";"
                        fmljl1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmljl1p))
                        Using reader_fmljl1p As MySqlDataReader = fmljl1p.cmd.ExecuteReader
                            While reader_fmljl1p.Read()
                                'Application.DoEvents()
                                PersonalGrp = New PersonalGroupDef
                                PersonalGrp.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmljl1p("id"), 0)
                                PersonalGrp.groups = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmljl1p("groups"), False, "")
                                PersonalGrp.creation = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("creation"), False)
                                PersonalGrp.revision = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("revision"), False)
                                PersonalGrp.finish = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("finish"), False)
                                PersonalGrp.approval = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("approval"), False)
                                PersonalGrp.foreman = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("foreman"), False)
                                PersonalGrp.worker = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmljl1p("worker"), False)
                                PersonalGroupLst.Add(PersonalGrp)
                            End While
                        End Using
                    Else
                        PersonalGroupLst = PersonalGroupLstExists
                    End If
                    LastCange_PersonalGroupList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return PersonalGroupLst
    End Function
    Friend Shared Function LoadUserList(ByVal UserLstExists As List(Of UserData)) As List(Of UserData)
        Dim query As String = ""
        Dim UserLst As New List(Of UserData)
        Dim User As New UserData

        Try
            Using fmlul1p As New clsDBconnect
                If fmlul1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_UserList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_user & "' "
                    query = query & ";"
                    fmlul1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlul1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_UserList) OrElse IsNothing(UserLstExists) OrElse UserLstExists.Count = 0 OrElse LastUpdateTime > LastCange_UserList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_user & "` "
                        query = query & ";"
                        fmlul1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlul1p))
                        Using reader_fmlul1p As MySqlDataReader = fmlul1p.cmd.ExecuteReader
                            While reader_fmlul1p.Read()
                                'Application.DoEvents()
                                User = New UserData
                                User.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlul1p("id"), 0)
                                User.username = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("username"), False, "")
                                User.pwd = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("pwd"), False, "")
                                User.fullname = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("fullname"), False, "")
                                TimeShare_SearchOrders.So_Helper_cCrypt.Decrypt(256, TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("groups"), False, ""))
                                User.groups = TimeShare_SearchOrders.So_Helper_cCrypt.DecryptedString
                                User.clients = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("clients"), False, "")
                                User.email = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("email"), False, "")
                                User.office = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("office"), False, "")
                                User.active = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlul1p("active"), False, "")
                                'User.image = TimeShare_SearchOrders.Helper_Convert.ConvertToString(reader_fmlul1p("image"), False, "") 
                                User.lastlogon_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_fmlul1p("lastlogon_date"), Nothing)
                                UserLst.Add(User)
                            End While
                        End Using
                    Else
                        UserLst = UserLstExists
                    End If
                    LastCange_UserList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return UserLst
    End Function
    Friend Shared Function LoadMaterialList(ByVal MaterialLstExists As List(Of MaterialListDef)) As List(Of MaterialListDef)
        Dim query_feolml1p As String = ""
        Dim Material As New MaterialListDef
        Dim MaterialLst As New List(Of MaterialListDef)

        Try
            Using feolml1p As New clsDBconnect
                If feolml1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_feolml1p = "SELECT update_time AS LastCange_MaterialList FROM information_schema.tables tab "
                    query_feolml1p = query_feolml1p & "WHERE table_type = 'BASE TABLE' "
                    query_feolml1p = query_feolml1p & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query_feolml1p = query_feolml1p & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query_feolml1p = query_feolml1p & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_material & "' "
                    query_feolml1p = query_feolml1p & ";"
                    feolml1p.cmd.CommandText = query_feolml1p
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(feolml1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_MaterialList) OrElse IsNothing(MaterialLstExists) OrElse MaterialLstExists.Count = 0 OrElse LastUpdateTime > LastCange_MaterialList Then
                        query_feolml1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_material & "` "
                        query_feolml1p = query_feolml1p & ";"
                        feolml1p.cmd.CommandText = query_feolml1p
                        Dim total As Integer = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(feolml1p.cmd.ExecuteScalar, 0)
                        'Helper_Invoke.Invoke_ProgressBarItem_Maximum(ParentWindow.ProgressBarItem1, total)
                        Dim count As Integer = 0
                        query_feolml1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_material & "` "
                        query_feolml1p = query_feolml1p & "ORDER BY `gruppe`, `bezeichnung` ASC"
                        query_feolml1p = query_feolml1p & ";"
                        feolml1p.cmd.CommandText = query_feolml1p
                        'Debug.Print(clsHelperDB.ParameterQuery(feolml1p))
                        Using reader_feolml1p As MySqlDataReader = feolml1p.cmd.ExecuteReader
                            While reader_feolml1p.Read()
                                Material = New MaterialListDef
                                Material.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("id"), 0)
                                Material.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("customer_id"), 0)
                                Material.sku_intern = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("sku_intern"), False, "")
                                Material.sku_extern = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("sku_extern"), False, "")
                                Material.gruppe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("gruppe"), False, "")
                                Material.group_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("group_id"), 0)
                                Material.grsort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("grsort"), 0)
                                Material.parentgroup = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("parentgroup"), False, "")
                                Material.bezeichnung = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("bezeichnung"), False, "")
                                Material.beschreibung1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("beschreibung1"), False, "")
                                Material.beschreibung2 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("beschreibung2"), False, "")
                                Material.einheit = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("einheit"), False, "")
                                Material.preis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("preis"), 0)
                                Material.staffelpreis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("staffelpreis"), 0)
                                Material.availability = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolml1p("availability"), False)
                                Material.AllowEmployee = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolml1p("AllowEmployee"), False)
                                Material.comment = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("comment"), False, "")
                                Material.sort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("sort"), 0)
                                Material.fixed = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("fixed"), 0)
                                Material.faktor01 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor01"), 0)
                                Material.faktor02 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor02"), 0)
                                Material.faktor03 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor03"), 0)
                                Material.faktor04 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor04"), 0)
                                Material.faktor05 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor05"), 0)
                                Material.faktor06 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor06"), 0)
                                Material.faktor07 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor07"), 0)
                                Material.faktor08 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor08"), 0)
                                Material.faktor09 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor09"), 0)
                                Material.faktor10 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor10"), 0)
                                Material.faktor11 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor11"), 0)
                                Material.faktor12 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor12"), 0)
                                Material.faktor13 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor13"), 0)
                                Material.faktor14 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor14"), 0)
                                Material.faktor15 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor15"), 0)
                                Material.faktor16 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor16"), 0)
                                Material.faktor17 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor17"), 0)
                                Material.faktor18 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor18"), 0)
                                Material.faktor19 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor19"), 0)
                                Material.faktor20 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor20"), 0)
                                MaterialLst.Add(Material)
                                count += 1
                                'Helper_Invoke.Invoke_ProgressBarItem_Value(ParentWindow.ProgressBarItem1, count)
                                'Helper_Invoke.Invoke_ProgressBarItem_Text(ParentWindow.ProgressBarItem1, "Materialliste geladen: " & count.ToString & "/" & total.ToString)

                            End While
                        End Using
                    Else
                        MaterialLst = MaterialLstExists
                    End If
                    LastCange_MaterialList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return MaterialLst
        'Helper_Invoke.Invoke_LabelItem_Text(ParentWindow.LblI_InfoText, "")
    End Function
    Friend Shared Function LoadMaterialList(ByVal MaterialGroupListParam As List(Of MaterialGroupListDef)) As List(Of MaterialListDef)
        Dim query_feolml1p As String = ""
        Dim Material As New MaterialListDef
        Dim Result As New MaterialGroupListDef
        Dim MaterialLst As New List(Of MaterialListDef)

        Try
            'Helper_Invoke.Invoke_LabelItem_Text(ParentWindow.LblI_InfoText, "Materialliste wird geladen")
            'Helper_Invoke.Invoke_ProgressBarItem_Minimum(ParentWindow.ProgressBarItem1, 0)
            'Helper_Invoke.Invoke_ProgressBarItem_Value(ParentWindow.ProgressBarItem1, 0)
            'Helper_Invoke.Invoke_ProgressBarItem_Text(ParentWindow.ProgressBarItem1, "")
            Using feolml1p As New clsDBconnect
                If feolml1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_feolml1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_material & "` "
                    query_feolml1p = query_feolml1p & ";"
                    feolml1p.cmd.CommandText = query_feolml1p
                    Dim total As Integer = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(feolml1p.cmd.ExecuteScalar, 0)
                    'Helper_Invoke.Invoke_ProgressBarItem_Maximum(ParentWindow.ProgressBarItem1, total)
                    Dim count As Integer = 0
                    query_feolml1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_material & "` "
                    query_feolml1p = query_feolml1p & "ORDER BY `gruppe`, `bezeichnung` ASC"
                    query_feolml1p = query_feolml1p & ";"
                    feolml1p.cmd.CommandText = query_feolml1p
                    'Debug.Print(clsHelperDB.ParameterQuery(feolml1p))
                    Using reader_feolml1p As MySqlDataReader = feolml1p.cmd.ExecuteReader
                        While reader_feolml1p.Read()
                            Material = New MaterialListDef
                            Material.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("id"), 0)
                            Material.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("customer_id"), 0)
                            Material.sku_intern = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("sku_intern"), False, "")
                            Material.sku_extern = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("sku_extern"), False, "")
                            Material.gruppe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("gruppe"), False, "")
                            Material.group_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("group_id"), 0)

                            Result = New MaterialGroupListDef
                            Result = MaterialGroupListParam.Find(Function(p1)
                                                                     Return p1.group_id = Material.group_id
                                                                 End Function)
                            If Not IsNothing(Result.name) Then
                                Material.MaterialGroup = Result.name
                                Material.MaterialGroup_colorString = Result.bkgcolor
                                Material.MaterialGroup_color = ColorTranslator.FromHtml(Result.bkgcolor)
                            Else
                                Material.MaterialGroup = ""
                                Material.MaterialGroup_colorString = "white"
                                Material.MaterialGroup_color = Color.White
                            End If

                            Material.grsort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("grsort"), 0)
                            Material.parentgroup = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("parentgroup"), False, "")
                            Material.bezeichnung = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("bezeichnung"), False, "")
                            Material.beschreibung1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("beschreibung1"), False, "")
                            Material.beschreibung2 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("beschreibung2"), False, "")
                            Material.einheit = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("einheit"), False, "")
                            Material.preis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("preis"), 0)
                            Material.staffelpreis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("staffelpreis"), 0)
                            Material.availability = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolml1p("availability"), False)
                            Material.AllowEmployee = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolml1p("AllowEmployee"), False)
                            Material.comment = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolml1p("comment"), False, "")
                            Material.sort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("sort"), 0)
                            Material.fixed = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolml1p("fixed"), 0)
                            Material.faktor01 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor01"), 0)
                            Material.faktor02 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor02"), 0)
                            Material.faktor03 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor03"), 0)
                            Material.faktor04 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor04"), 0)
                            Material.faktor05 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor05"), 0)
                            Material.faktor06 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor06"), 0)
                            Material.faktor07 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor07"), 0)
                            Material.faktor08 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor08"), 0)
                            Material.faktor09 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor09"), 0)
                            Material.faktor10 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor10"), 0)
                            Material.faktor11 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor11"), 0)
                            Material.faktor12 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor12"), 0)
                            Material.faktor13 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor13"), 0)
                            Material.faktor14 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor14"), 0)
                            Material.faktor15 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor15"), 0)
                            Material.faktor16 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor16"), 0)
                            Material.faktor17 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor17"), 0)
                            Material.faktor18 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor18"), 0)
                            Material.faktor19 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor19"), 0)
                            Material.faktor20 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolml1p("faktor20"), 0)
                            MaterialLst.Add(Material)
                            count += 1
                            'Helper_Invoke.Invoke_ProgressBarItem_Value(ParentWindow.ProgressBarItem1, count)
                            'Helper_Invoke.Invoke_ProgressBarItem_Text(ParentWindow.ProgressBarItem1, "Materialliste geladen: " & count.ToString & "/" & total.ToString)

                        End While
                    End Using
                End If
            End Using

            Dim cbilunit As New List(Of ComboItem)
            Dim cbilgroup As New List(Of ComboItem)
            Dim cbi As New ComboItem
            Dim UnitList As New List(Of MaterialListDef)
            UnitList = MaterialLst.GroupBy(Function(x) x.einheit).Select(Function(x) x.First).ToList
            For Each unit As MaterialListDef In UnitList
                cbi = New ComboItem
                cbi.Text = unit.einheit
                cbi.Tag = unit.einheit
                cbilunit.Add(cbi)
            Next
            Units = cbilunit

            Dim GroupList As New List(Of MaterialListDef)
            GroupList = MaterialLst.GroupBy(Function(x) x.gruppe).Select(Function(x) x.First).ToList
            For Each group As MaterialListDef In GroupList
                cbi = New ComboItem
                cbi.Text = group.gruppe
                cbi.Tag = group.gruppe
                cbilgroup.Add(cbi)
            Next
            Groups = cbilgroup

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return MaterialLst
        'Helper_Invoke.Invoke_LabelItem_Text(ParentWindow.LblI_InfoText, "")
    End Function
    Friend Shared Function LoadMaterialGroupList(ByVal MaterialGroupLstExists As List(Of MaterialGroupListDef)) As List(Of MaterialGroupListDef)
        Dim query_fmlmgl1p As String = ""
        Dim MaterialGrp As New MaterialGroupListDef
        Dim MaterialGroupLst As New List(Of MaterialGroupListDef)

        Try
            'Helper_Invoke.Invoke_LabelItem_Text(ParentWindow.LblI_InfoText, "Materialgruppenliste wird geladen.")
            'Helper_Invoke.Invoke_ProgressBarItem_Minimum(ParentWindow.ProgressBarItem2, 0)
            'Helper_Invoke.Invoke_ProgressBarItem_Value(ParentWindow.ProgressBarItem2, 0)
            'Helper_Invoke.Invoke_ProgressBarItem_Text(ParentWindow.ProgressBarItem2, "")
            Using fmlmgl1p As New clsDBconnect
                If fmlmgl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmlmgl1p = "SELECT update_time AS LastCange_MaterialGroupList FROM information_schema.tables tab "
                    query_fmlmgl1p = query_fmlmgl1p & "WHERE table_type = 'BASE TABLE' "
                    query_fmlmgl1p = query_fmlmgl1p & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query_fmlmgl1p = query_fmlmgl1p & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query_fmlmgl1p = query_fmlmgl1p & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_material_groups & "' "
                    query_fmlmgl1p = query_fmlmgl1p & ";"
                    fmlmgl1p.cmd.CommandText = query_fmlmgl1p
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlmgl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_MaterialGroupList) OrElse IsNothing(MaterialGroupLstExists) OrElse MaterialGroupLstExists.Count = 0 OrElse LastUpdateTime > LastCange_MaterialGroupList Then
                        query_fmlmgl1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_material_groups & "` "
                        query_fmlmgl1p = query_fmlmgl1p & ";"
                        fmlmgl1p.cmd.CommandText = query_fmlmgl1p
                        Dim total As Integer = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(fmlmgl1p.cmd.ExecuteScalar, 0)
                        'Helper_Invoke.Invoke_ProgressBarItem_Maximum(ParentWindow.ProgressBarItem2, total)
                        Dim count As Integer = 0
                        query_fmlmgl1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_material_groups & "` "
                        query_fmlmgl1p = query_fmlmgl1p & "ORDER BY `sort` ASC "
                        query_fmlmgl1p = query_fmlmgl1p & ";"
                        fmlmgl1p.cmd.CommandText = query_fmlmgl1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlmgl1p))
                        Using reader_fmlmgl1p As MySqlDataReader = fmlmgl1p.cmd.ExecuteReader
                            While reader_fmlmgl1p.Read()
                                'Application.DoEvents()
                                MaterialGrp = New MaterialGroupListDef
                                MaterialGrp.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlmgl1p("id"), 0)
                                MaterialGrp.group_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlmgl1p("group_id"), 0)
                                MaterialGrp.name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlmgl1p("name"), False, "")
                                MaterialGrp.sort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlmgl1p("sort"), 0)
                                MaterialGrp.view = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_fmlmgl1p("view"), False)
                                MaterialGrp.bkgcolor = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlmgl1p("bkgcolor"), False, "")
                                MaterialGrp.fullname = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlmgl1p("fullname"), False, "")
                                MaterialGroupLst.Add(MaterialGrp)
                                count += 1
                                'Helper_Invoke.Invoke_ProgressBarItem_Value(ParentWindow.ProgressBarItem2, count)
                                'Helper_Invoke.Invoke_ProgressBarItem_Text(ParentWindow.ProgressBarItem2, "Materialgruppen geladen: " & count.ToString & "/" & total.ToString)
                            End While
                        End Using
                    Else
                        MaterialGroupLst = MaterialGroupLstExists
                    End If
                    LastCange_MaterialGroupList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return MaterialGroupLst
        'Helper_Invoke.Invoke_LabelItem_Text(ParentWindow.LblI_InfoText, "")
    End Function
    Friend Shared Function LoadEmploymentList(ByVal EmploymentLstExists As List(Of EmploymentDef)) As List(Of EmploymentDef)
        Dim query As String = ""
        Dim EmploymentLst As New List(Of EmploymentDef)
        Dim Employment As New EmploymentDef

        Try
            Using fmlel1p As New clsDBconnect
                If fmlel1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_EmploymentList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_employment & "' "
                    query = query & ";"
                    fmlel1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlel1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_EmploymentList) OrElse IsNothing(EmploymentLstExists) OrElse EmploymentLstExists.Count = 0 OrElse LastUpdateTime > LastCange_EmploymentList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_employment & "` "
                        query = query & "ORDER BY `sort` ASC "
                        query = query & ";"
                        fmlel1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlel1p))
                        Using reader_fmlel1p As MySqlDataReader = fmlel1p.cmd.ExecuteReader
                            While reader_fmlel1p.Read()
                                'Application.DoEvents()
                                Employment = New EmploymentDef
                                Employment.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlel1p("id"), 0)
                                Employment.employment_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlel1p("employment_id"), 0)
                                Employment.name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlel1p("name"), False, "")
                                Employment.sort = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlel1p("sort"), 0)
                                EmploymentLst.Add(Employment)
                            End While
                        End Using
                    Else
                        EmploymentLst = EmploymentLstExists
                    End If
                    LastCange_EmploymentList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return EmploymentLst
    End Function
    Friend Shared Function LoadCountryList(ByVal CountryLstExists As List(Of CountryListDef)) As List(Of CountryListDef)
        Dim query As String = ""
        Dim CountryLst As New List(Of CountryListDef)
        Dim Country As New CountryListDef

        Try
            Using fmlcl1p As New clsDBconnect
                If fmlcl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT update_time AS LastCange_CountryList FROM information_schema.tables tab "
                    query = query & "WHERE table_type = 'BASE TABLE' "
                    query = query & "AND table_schema not in ('information_schema', 'sys', 'performance_schema','mysql') "
                    query = query & "AND table_schema = '" & clsDBconnectLocal.db_prost & "' "
                    query = query & "AND TABLE_NAME LIKE '" & clsDBconnectLocal.db_table_prost_country & "' "
                    query = query & ";"
                    fmlcl1p.cmd.CommandText = query
                    Dim LastUpdateTime As Date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(fmlcl1p.cmd.ExecuteScalar, Nothing)

                    If IsNothing(LastCange_CountryList) OrElse IsNothing(CountryLstExists) OrElse CountryLstExists.Count = 0 OrElse LastUpdateTime > LastCange_CountryList Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_country & "` "
                        query = query & "ORDER BY `kontinent`,`name_de` ASC "
                        query = query & ";"
                        fmlcl1p.cmd.CommandText = query
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlcl1p))
                        Using reader_fmlcl1p As MySqlDataReader = fmlcl1p.cmd.ExecuteReader
                            While reader_fmlcl1p.Read()
                                'Application.DoEvents()
                                Country = New CountryListDef
                                Country.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_fmlcl1p("id"), 0)
                                Country.kontinent = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("kontinent"), False, "")
                                Country.name_de = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("name_de"), False, "")
                                Country.name_en = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("name_en"), False, "")
                                Country.iso_2 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("iso_2"), False, "")
                                Country.iso_3 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("iso_3"), False, "")
                                Country.waehrung = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("waehrung"), False, "")
                                Country.vorwahl = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_fmlcl1p("vorwahl"), False, "")
                                CountryLst.Add(Country)
                            End While
                        End Using
                    Else
                        CountryLst = CountryLstExists
                    End If
                    LastCange_CountryList = LastUpdateTime
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return CountryLst
    End Function
    Friend Shared Function LoadOrderMaterialList(ByVal order_id As Integer) As List(Of OrderDataMaterial)
        Dim query As String = ""
        Dim OrderMaterialLst As New List(Of OrderDataMaterial)
        Dim OrderMaterial As New OrderDataMaterial
        Dim Result As New PersonalData

        Try
            Using feolorl1p As New clsDBconnect
                Using feolorl2p As New clsDBconnect
                    If feolorl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso feolorl2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query = query & "`order_id` = ?order_id? "
                        query = query & ";"
                        feolorl1p.cmd.CommandText = query
                        feolorl1p.cmd.Parameters.Clear()
                        feolorl1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                        Debug.Print(clsHelperDB.ParameterQuery(feolorl1p))
                        Using reader_feolorl1p As MySqlDataReader = feolorl1p.cmd.ExecuteReader
                            While reader_feolorl1p.Read()
                                'Application.DoEvents()
                                OrderMaterial = New OrderDataMaterial
                                OrderMaterial.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("id"), 0)
                                OrderMaterial.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("office_id"), 0)
                                OrderMaterial.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("customer_id"), 0)
                                OrderMaterial.order_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("order_id"), 0)
                                OrderMaterial.sku_extern = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sku_extern"), False, "")
                                OrderMaterial.sel_material = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sel_material"), False, "")
                                OrderMaterial.material_group = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("material_group"), 0)
                                OrderMaterial.group_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("group_id"), 0)
                                OrderMaterial.KW = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("KW"), False, "")
                                OrderMaterial.DateFrom = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolorl1p("DateFrom"), Nothing)
                                OrderMaterial.DateTo = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolorl1p("DateTo"), Nothing)
                                OrderMaterial.employee_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("employee_id"), 0)
                                Result = New PersonalData
                                Result = clsLoadLists.PersonalList(True).Find(Function(p1)
                                                                                  Return p1.id = OrderMaterial.employee_id
                                                                              End Function)
                                OrderMaterial.employee = Result.fullname
                                OrderMaterial.beschreibung1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("beschreibung1"), False, "")
                                OrderMaterial.einheit = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("einheit"), False, "")
                                OrderMaterial.sel_menge = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("sel_menge"), 0)
                                OrderMaterial.sel_menge_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("sel_menge_abbau"), 0)
                                OrderMaterial.preis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("preis"), 0)
                                OrderMaterial.staffelpreis = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("staffelpreis"), 0)
                                OrderMaterial.faktor01 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor01"), 0)
                                OrderMaterial.faktor02 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor02"), 0)
                                OrderMaterial.faktor03 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor03"), 0)
                                OrderMaterial.faktor04 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor04"), 0)
                                OrderMaterial.faktor05 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor05"), 0)
                                OrderMaterial.faktor06 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor06"), 0)
                                OrderMaterial.faktor07 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor07"), 0)
                                OrderMaterial.faktor08 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor08"), 0)
                                OrderMaterial.faktor09 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor09"), 0)
                                OrderMaterial.faktor10 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor10"), 0)
                                OrderMaterial.faktor11 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor11"), 0)
                                OrderMaterial.faktor12 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor12"), 0)
                                OrderMaterial.faktor13 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor13"), 0)
                                OrderMaterial.faktor14 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor14"), 0)
                                OrderMaterial.faktor15 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor15"), 0)
                                OrderMaterial.faktor16 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor16"), 0)
                                OrderMaterial.faktor17 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor17"), 0)
                                OrderMaterial.faktor18 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor18"), 0)
                                OrderMaterial.faktor19 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor19"), 0)
                                OrderMaterial.faktor20 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("faktor20"), 0)
                                OrderMaterial.isDldExportet = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolorl1p("isDldExportet"), False)

                                OrderMaterialLst.Add(OrderMaterial)
                            End While
                        End Using
                    End If
                End Using
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return OrderMaterialLst
    End Function
    Friend Shared Function LoadOrderRegieList(ByVal order_id As Integer) As List(Of OrderDataRegie)
        Dim query As String = ""
        Dim OrderRegieList As New List(Of OrderDataRegie)
        Dim OrderRegie As New OrderDataRegie

        Try
            Using feolorl1p As New clsDBconnect
                If feolorl1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                    query = query & "`order_id` = ?order_id? "
                    query = query & ";"
                    feolorl1p.cmd.CommandText = query
                    feolorl1p.cmd.Parameters.Clear()
                    feolorl1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(feolorl1p))
                    Using reader_feolorl1p As MySqlDataReader = feolorl1p.cmd.ExecuteReader
                        While reader_feolorl1p.Read()
                            'Application.DoEvents()
                            OrderRegie = New OrderDataRegie
                            OrderRegie.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("id"), 0)
                            OrderRegie.order_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("order_id"), 0)
                            OrderRegie.material_group = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("material_group"), 0)
                            OrderRegie.group_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolorl1p("group_id"), 0)
                            OrderRegie.employee_name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("employee_name"), False, "")
                            OrderRegie.DirectedHours_pos = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("DirectedHours_pos"), False, "")
                            OrderRegie.DirectedHours_bez = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("DirectedHours_bez"), False, "")
                            OrderRegie.qualification = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("qualification"), False, "")
                            OrderRegie.KW = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("KW"), False, "")
                            OrderRegie.hourly_addition = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("hourly_addition"), 0)
                            OrderRegie.percent_addition = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("percent_addition"), 0)
                            OrderRegie.comment = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("comment"), False, "")
                            OrderRegie.monday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("monday_v_from"), False, "")
                            OrderRegie.monday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("monday_v_to"), False, "")
                            OrderRegie.monday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("monday_n_from"), False, "")
                            OrderRegie.monday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("monday_n_to"), False, "")
                            OrderRegie.monday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("monday_hour"), 0)
                            OrderRegie.tuesday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("tuesday_v_from"), False, "")
                            OrderRegie.tuesday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("tuesday_v_to"), False, "")
                            OrderRegie.tuesday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("tuesday_n_from"), False, "")
                            OrderRegie.tuesday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("tuesday_n_to"), False, "")
                            OrderRegie.tuesday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("tuesday_hour"), 0)
                            OrderRegie.wednesday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("wednesday_v_from"), False, "")
                            OrderRegie.wednesday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("wednesday_v_to"), False, "")
                            OrderRegie.wednesday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("wednesday_n_from"), False, "")
                            OrderRegie.wednesday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("wednesday_n_to"), False, "")
                            OrderRegie.wednesday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("wednesday_hour"), 0)
                            OrderRegie.thursday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("thursday_v_from"), False, "")
                            OrderRegie.thursday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("thursday_v_to"), False, "")
                            OrderRegie.thursday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("thursday_n_from"), False, "")
                            OrderRegie.thursday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("thursday_n_to"), False, "")
                            OrderRegie.thursday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("thursday_hour"), 0)
                            OrderRegie.friday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("friday_v_from"), False, "")
                            OrderRegie.friday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("friday_v_to"), False, "")
                            OrderRegie.friday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("friday_n_from"), False, "")
                            OrderRegie.friday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("friday_n_to"), False, "")
                            OrderRegie.friday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("friday_hour"), 0)
                            OrderRegie.saturday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("saturday_v_from"), False, "")
                            OrderRegie.saturday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("saturday_v_to"), False, "")
                            OrderRegie.saturday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("saturday_n_from"), False, "")
                            OrderRegie.saturday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("saturday_n_to"), False, "")
                            OrderRegie.saturday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("saturday_hour"), 0)
                            OrderRegie.sunday_v_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sunday_v_from"), False, "")
                            OrderRegie.sunday_v_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sunday_v_to"), False, "")
                            OrderRegie.sunday_n_from = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sunday_n_from"), False, "")
                            OrderRegie.sunday_n_to = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolorl1p("sunday_n_to"), False, "")
                            OrderRegie.sunday_hour = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("sunday_hour"), 0)
                            OrderRegie.hour_total = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolorl1p("hour_total"), 0)
                            OrderRegie.last_update = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolorl1p("last_update"), Nothing)
                            OrderRegie.isDldExportet = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolorl1p("isDldExportet"), False)

                            OrderRegieList.Add(OrderRegie)
                        End While
                    End Using
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return OrderRegieList
    End Function
    Friend Shared Function LoadOrderData(ByVal order_id As Integer) As OrderData
        Dim query As String = ""
        Dim AktOrder As New OrderData

        Try
            Using feolod1p As New clsDBconnect
                If feolod1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                    query = query & "`order_id` = ?order_id? "
                    query = query & ";"
                    feolod1p.cmd.CommandText = query
                    feolod1p.cmd.Parameters.Clear()
                    feolod1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(feolod1p))
                    Using reader_feolod1p As MySqlDataReader = feolod1p.cmd.ExecuteReader
                        While reader_feolod1p.Read()
                            'Application.DoEvents()
                            AktOrder.id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolod1p("id"), 0)
                            AktOrder.office_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolod1p("office_id"), 0)
                            AktOrder.customer_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolod1p("customer_id"), 0)
                            AktOrder.customer_name = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("customer_name"), False, "")
                            AktOrder.order_id = TimeShare_SearchOrders.So_Helper_Convert.ConvertToInteger(reader_feolod1p("order_id"), 0)
                            AktOrder.best_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("best_nr"), False, "")
                            AktOrder.best_nr1 = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("best_nr1"), False, "")
                            AktOrder.order_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolod1p("order_date"), Nothing)
                            AktOrder.purchaser = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("purchaser"), False, "")
                            AktOrder.gerbestnr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("gerbestnr"), False, "")
                            AktOrder.site = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("site"), False, "")
                            AktOrder.construction = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("construction"), False, "")
                            AktOrder.kontrakt_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("kontrakt_nr"), False, "")
                            AktOrder.ger_order_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("ger_order_nr"), False, "")
                            AktOrder.subproject = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("subproject"), False, "")
                            AktOrder.cost_unit = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("cost_unit"), False, "")
                            AktOrder.user = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("user"), False, "")
                            AktOrder.cost_centre = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("cost_centre"), False, "")
                            AktOrder.order_pos_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("order_pos_nr"), False, "")
                            AktOrder.project_nr = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("project_nr"), False, "")
                            AktOrder.build_height = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("build_height"), False, "")
                            AktOrder.length = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolod1p("length"), 0)
                            AktOrder.width = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolod1p("width"), 0)
                            AktOrder.height = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDouble(reader_feolod1p("height"), 0)
                            AktOrder.place = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("place"), False, "")
                            AktOrder.delivery_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolod1p("delivery_date"), Nothing)
                            AktOrder.dismounting_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolod1p("dismounting_date"), Nothing)
                            AktOrder.ger_approval = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("ger_approval"), False, "")
                            AktOrder.DirectedHours = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("DirectedHours"), False, "")
                            AktOrder.office = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("office"), False, "")
                            AktOrder.work_description = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("work_description"), False, "")
                            AktOrder.progress = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("progress"), False, "")
                            AktOrder.writeable_h_order = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_h_order"), False)
                            AktOrder.writeable_b_order = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_b_order"), False)
                            AktOrder.writeable_h_aufmass = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_h_aufmass"), False)
                            AktOrder.writeable_b_aufmass = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_b_aufmass"), False)
                            AktOrder.writeable_h_freigabe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_h_freigabe"), False)
                            AktOrder.writeable_b_freigabe = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_b_freigabe"), False)
                            AktOrder.writeable_h_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_h_abbau"), False)
                            AktOrder.writeable_b_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToBoolean(reader_feolod1p("writeable_b_abbau"), False)
                            AktOrder.order_created_by = TimeShare_SearchOrders.So_Helper_Convert.ConvertToString(reader_feolod1p("order_created_by"), False, "")
                            AktOrder.order_created_date = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolod1p("order_created_date"), Nothing)
                            AktOrder.order_date_abbau = TimeShare_SearchOrders.So_Helper_Convert.ConvertToDate(reader_feolod1p("order_date_abbau"), Nothing)
                        End While
                    End Using
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, So_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return AktOrder
    End Function

    Friend Shared Function GetDistinctFromOrderRegieList(ByVal Liste As List(Of OrderDataRegie)) As List(Of String)
        Dim newlist As List(Of OrderDataRegie) = Liste.GroupBy(Function(x) x.KW).Select(Function(x) x.First).ToList
        Dim Returnlist As New List(Of String)
        For Each nl As OrderDataRegie In newlist
            Returnlist.Add(nl.KW)
        Next
        Returnlist.Sort()
        Return Returnlist
    End Function
    Friend Shared Function GetDistinctFromOrderMaterialList(ByVal Liste As List(Of OrderDataMaterial)) As List(Of String)
        Dim newlist As List(Of OrderDataMaterial) = Liste.GroupBy(Function(x) x.KW).Select(Function(x) x.First).ToList
        Dim Returnlist As New List(Of String)
        For Each nl As OrderDataMaterial In newlist
            Returnlist.Add(nl.KW)
        Next
        Returnlist.Sort()
        Return Returnlist
    End Function
    Friend Shared Function GetDistinctFromStringList(ByVal Liste As List(Of String)) As List(Of String)
        Dim newlist As List(Of String) = Liste.GroupBy(Function(x) x).Select(Function(x) x.First).ToList
        Dim Returnlist As New List(Of String)
        For Each nl As String In newlist
            Returnlist.Add(nl)
        Next
        Returnlist.Sort()
        Return Returnlist
    End Function
#End Region
End Class
