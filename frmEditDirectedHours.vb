Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports System.Globalization
Imports log4net
Imports DevComponents.Editors.DateTimeAdv
Imports DevComponents.DotNetBar.Validator
Imports System.Drawing
Imports DevComponents.Editors
Imports MySql.Data.MySqlClient
Imports log4net.Core
Imports TimeShare_Helper
Imports TimeShare_Error
Imports System.Threading

Friend Class frmEditDirectedHours

    'Private Declare Function ReleaseCapture Lib "user32" () As Integer
    'Private Declare Function SendMessage Lib "user32" Alias "SendMessageA" (ByVal hwnd As Integer, ByVal wMsg As Integer, ByVal wParam As Integer, ByRef lParam As Object) As Integer
    Private Const HTCAPTION As Short = 2
    Private Const WM_NCLBUTTONDOWN As Short = &HA1S
    Private Const WM_SYSCOMMAND As Short = &H112S
    Private StillLoading As Boolean = True
    Private TimeStep As Integer = 15
    Private working As Boolean = False

    Friend Structure SimpleHourList
        Friend hour_v_from As String
        Friend hour_v_to As String
        Friend hour_n_from As String
        Friend hour_n_to As String
        Friend field_v_from As String
        Friend field_v_to As String
        Friend field_n_from As String
        Friend field_n_to As String
        Friend FormField_v_from As Control
        Friend FormField_v_to As Control
        Friend FormField_n_from As Control
        Friend FormField_n_to As Control
        Friend day As String
    End Structure
    Friend Structure ReturnValStrInt
        Friend StrValue As String
        Friend IntValue As Integer
    End Structure
    Friend Structure BookingResult
        Friend booked As Boolean
        Friend BookedText As String
    End Structure



#Region "Properties"
    Private _orderRegie As clsloadlists.OrderDataRegie
    Public Property OrderRegie() As clsloadlists.OrderDataRegie
        Get
            Return _orderRegie
        End Get
        Set(ByVal value As clsloadlists.OrderDataRegie)
            _orderRegie = value

        End Set
    End Property
    Private _feiertage As List(Of Date)
    Public WriteOnly Property Feiertage() As List(Of Date)
        Set(ByVal value As List(Of Date))
            _feiertage = value
            DateTimeInput_KW.MonthCalendar.AnnuallyMarkedDates = _feiertage.ToArray
        End Set
    End Property
    Private _timeInputControls As List(Of Control)
    Public Property TimeInputControls() As List(Of Control)
        Get
            Return _timeInputControls
        End Get
        Set(ByVal value As List(Of Control))
            _timeInputControls = value
        End Set
    End Property
    Private _dailyHourList As List(Of SimpleHourList)
    Public Property DailyHourList() As List(Of SimpleHourList)
        Get
            Return _dailyHourList
        End Get
        Set(ByVal value As List(Of SimpleHourList))
            _dailyHourList = value
        End Set
    End Property
    Private _isChanged As Boolean
    Public ReadOnly Property IsChanged() As Boolean
        Get
            Return _isChanged
        End Get
    End Property
    Private _isNew As Boolean
    Public Property IsNew() As Boolean
        Get
            Return _isNew
        End Get
        Set(ByVal value As Boolean)
            _isNew = value
        End Set
    End Property
    Private _customer_id As Integer
    Friend Property customer_id() As Integer
        Get
            Return _customer_id
        End Get
        Set(ByVal value As Integer)
            _customer_id = value
        End Set
    End Property

#End Region

    Private Sub frmEditDirectedHours_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Cursor = Cursors.WaitCursor
            Enabled = False
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Me.Show()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmEditDirectedHours1_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Call FillHourList()
            Call fillTimeInputControls()
            Call FillFormShown()

            StillLoading = False
            Me.Enabled = True
            Cursor = Cursors.Default

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub FillFormShown()
        Dim TimeStart As Integer = 5
        Dim TimeEnd As Integer = 18
        Dim TimeList As New AutoCompleteStringCollection
        Dim TimeItem As New List(Of String)

        Try
            '? Stopuhr starten 
            'MainProgram.clsMain.StopUhr.Reset()
            'MainProgram.clsMain.StopUhr.Start()
            '? Stopuhr starten 
            
            Lbl_Info.Text = "Prüfung auf geänderte Eingabefelder."

            Call CheckChanged()
            _isChanged = False
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_HourDef)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_HourDef)

            Dim Result As New List(Of clsloadlists.MaterialListDef)
            Result = clsLoadLists.MaterialList.FindAll(Function(p1)
                                                           Return p1.customer_id = customer_id
                                                       End Function)
            Lbl_Info.Text = "Stundenart-Liste füllen."

            Dim cbi0 As New ComboItem
            For Each Material As clsloadlists.MaterialListDef In Result
                Application.DoEvents()
                cbi0 = New ComboItem
                cbi0.Text = Material.bezeichnung & " (" & Material.sku_extern & ")"
                cbi0.Tag = Material
                Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_HourDef, cbi0)
            Next
            
            '? Stopuhr: Zwischenzeit 
            'MainProgram.clsMain.elapsedTime = Helper.FormatElapsedTime(MainProgram.clsMain.StopUhr.Elapsed)
            'Debug.Print(MainProgram.clsMain.elapsedTime & " - Zwischenzeit (Zeiten laden)")
            '? Stopuhr: Zwischenzeit 
            
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_HourDef)
            Dim index As Integer = Cbb_HourDef.FindString("Technische Transportleistungen")
            If Cbb_HourDef.Items.Count > 0 AndAlso Cbb_HourDef.Items.Count >= index Then
                Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(Cbb_HourDef, index)
            ElseIf Cbb_HourDef.Items.Count > 0 Then
                Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(Cbb_HourDef, 0)
            End If

            '! xxxxxxxxxxxxxxxxxxxxxxxxx
            Lbl_Info.Text = "Tagesstart- und endzeiten holen." 

            TimeStart = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayStartTime"), 0)
                TimeEnd = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayEndTime"), 0)
                TimeStep = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayTimeStep"), 0)
                If TimeStart = 0 Then
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayStartTime", String.Format("{0:00}", TimeStart))
                End If
                If TimeEnd = 0 Then
                    TimeEnd = 23
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayEndTime", String.Format("{0:00}", TimeEnd))
                End If
                If TimeStep = 0 Then
                    TimeStep = 15
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayTimeStep", TimeStep)
                End If
            Lbl_Info.Text = "Zeiteingabelisten auffüllen."
                For std As Integer = TimeStart To TimeEnd
                    For min As Integer = 0 To 59 Step TimeStep
                        TimeList.Add(String.Format("{0:00}", std) & ":" & String.Format("{0:00}", min))
                        TimeItem.Add(String.Format("{0:00}", std) & ":" & String.Format("{0:00}", min))
                    Next
                Next
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mo_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mo_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mo_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mo_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Di_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Di_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Di_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Di_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mi_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mi_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mi_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Mi_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Do_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Do_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Do_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Do_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Fr_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Fr_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Fr_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Fr_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Sa_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Sa_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Sa_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_Sa_4, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_So_1, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_So_2, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_So_3, TimeList)
                Helper_Invoke.Invoke_ComboBoxEx_AutoCompleteCustomSource(Cbb_So_4, TimeList)

                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mo_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mo_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mo_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mo_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Di_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Di_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Di_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Di_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mi_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mi_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mi_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Mi_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Do_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Do_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Do_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Do_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Fr_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Fr_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Fr_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Fr_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Sa_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Sa_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Sa_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Sa_4)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_So_1)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_So_2)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_So_3)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_So_4)

                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mo_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mo_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mo_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mo_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Di_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Di_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Di_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Di_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mi_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mi_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mi_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Mi_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Do_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Do_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Do_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Do_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Fr_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Fr_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Fr_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Fr_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Sa_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Sa_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Sa_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Sa_4, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_So_1, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_So_2, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_So_3, TimeItem)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_So_4, TimeItem)
                '! xxxxxxxxxxxxxxxxxxxxxxxxx

            '? Stopuhr: Zwischenzeit 
            'MainProgram.clsMain.elapsedTime = Helper.FormatElapsedTime(MainProgram.clsMain.StopUhr.Elapsed)
            'Debug.Print(MainProgram.clsMain.elapsedTime & " - Zwischenzeit (AutoComplete befüllen)")
            '? Stopuhr: Zwischenzeit 
            

            If Not IsNothing(OrderRegie.employee_name) Then
                Lbl_Info.Text = "Einträge laden."
                _orderRegie.isReturn = False
                If Cbb_HourDef.Items.Count > 0 Then
                    Helper_Invoke.Invoke_ComboBoxEx_SelectedIndex(Cbb_HourDef, 0)
                    Dim cbitag As New clsloadlists.MaterialListDef
                    For Each cbi1 As ComboItem In Cbb_HourDef.Items
                        Application.DoEvents()
                        cbitag = New clsloadlists.MaterialListDef
                        cbitag = CType(cbi1.Tag, clsloadlists.MaterialListDef)
                        If cbitag.bezeichnung = OrderRegie.DirectedHours_bez Then
                            Helper_Invoke.Invoke_ComboBoxEx_SelectedItem(Cbb_HourDef, cbi1)
                            Exit For
                        End If
                    Next
                End If
                Helper_Invoke.Invoke_Control_Text(Tb_Qualification, OrderRegie.qualification)
                Helper_Invoke.Invoke_Control_Text(Tb_CalendarWeek, OrderRegie.KW)
                Helper_Invoke.Invoke_Control_Text(Tb_HourlyAddition, OrderRegie.hourly_addition.ToString("0.00"))
                Helper_Invoke.Invoke_Control_Text(Tb_PercentAddition, OrderRegie.percent_addition.ToString("0.00"))
                Helper_Invoke.Invoke_Control_Text(Tb_Comment, OrderRegie.comment)

                Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput_KW, Helper.GetWeekStartDate(CInt(Split(OrderRegie.KW, "-W")(1)), CInt(Split(OrderRegie.KW, "-W")(0))))

                Tb_Sum_Monday.Text = Helper.CalcHours(Cbb_Mo_1, Cbb_Mo_2, Cbb_Mo_3, Cbb_Mo_4)
                Tb_Sum_Tuesday.Text = Helper.CalcHours(Cbb_Di_1, Cbb_Di_2, Cbb_Di_3, Cbb_Di_4)
                Tb_Sum_Wednesday.Text = Helper.CalcHours(Cbb_Mi_1, Cbb_Mi_2, Cbb_Mi_3, Cbb_Mi_4)
                Tb_Sum_Thursday.Text = Helper.CalcHours(Cbb_Do_1, Cbb_Do_2, Cbb_Do_3, Cbb_Do_4)
                Tb_Sum_Friday.Text = Helper.CalcHours(Cbb_Fr_1, Cbb_Fr_2, Cbb_Fr_3, Cbb_Fr_4)
                Tb_Sum_Saturday.Text = Helper.CalcHours(Cbb_Sa_1, Cbb_Sa_2, Cbb_Sa_3, Cbb_Sa_4)
                Tb_Sum_Sunday.Text = Helper.CalcHours(Cbb_So_1, Cbb_So_2, Cbb_So_3, Cbb_So_4)



                Dim tmp() As String = Split(OrderRegie.KW, "-W")
                Dim nd As Date = Helper.getFirstDayOfWeek(Helper.GetWeekStartDate(CInt(tmp(1)), CInt(tmp(0))))

                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mo_1, Helper.ValidateTime(OrderRegie.monday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mo_2, Helper.ValidateTime(OrderRegie.monday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mo_3, Helper.ValidateTime(OrderRegie.monday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mo_4, Helper.ValidateTime(OrderRegie.monday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Di_1, Helper.ValidateTime(OrderRegie.tuesday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Di_2, Helper.ValidateTime(OrderRegie.tuesday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Di_3, Helper.ValidateTime(OrderRegie.tuesday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Di_4, Helper.ValidateTime(OrderRegie.tuesday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mi_1, Helper.ValidateTime(OrderRegie.wednesday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mi_2, Helper.ValidateTime(OrderRegie.wednesday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mi_3, Helper.ValidateTime(OrderRegie.wednesday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Mi_4, Helper.ValidateTime(OrderRegie.wednesday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Do_1, Helper.ValidateTime(OrderRegie.thursday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Do_2, Helper.ValidateTime(OrderRegie.thursday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Do_3, Helper.ValidateTime(OrderRegie.thursday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Do_4, Helper.ValidateTime(OrderRegie.thursday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Fr_1, Helper.ValidateTime(OrderRegie.friday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Fr_2, Helper.ValidateTime(OrderRegie.friday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Fr_3, Helper.ValidateTime(OrderRegie.friday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Fr_4, Helper.ValidateTime(OrderRegie.friday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Sa_1, Helper.ValidateTime(OrderRegie.saturday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Sa_2, Helper.ValidateTime(OrderRegie.saturday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Sa_3, Helper.ValidateTime(OrderRegie.saturday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Sa_4, Helper.ValidateTime(OrderRegie.saturday_n_to))

                nd = DateAdd(DateInterval.Day, 1, nd)
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_So_1, Helper.ValidateTime(OrderRegie.sunday_v_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_So_2, Helper.ValidateTime(OrderRegie.sunday_v_to))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_So_3, Helper.ValidateTime(OrderRegie.sunday_n_from))
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_So_4, Helper.ValidateTime(OrderRegie.sunday_n_to))

            Else
                Lbl_Info.Text = "Eingabefelder initialisieren."
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Employee, "")
                Helper_Invoke.Invoke_Control_Text(Cbb_HourDef, "")
                Helper_Invoke.Invoke_Control_Text(Tb_Qualification, "")
                Helper_Invoke.Invoke_Control_Text(Tb_CalendarWeek, "")
                Helper_Invoke.Invoke_Control_Text(Tb_HourlyAddition, "")
                Helper_Invoke.Invoke_Control_Text(Tb_PercentAddition, "")
                Helper_Invoke.Invoke_Control_Text(Tb_Comment, "")
                Helper_Invoke.Invoke_DateTimeInput_value(DateTimeInput_KW, Now)

                'Dim tmp() As String = Split(OrderRegie.KW, "-W")
                'Dim nd As Date = Helper.getFirstDayOfWeek(Helper.GetWeekStartDate(CInt(Helper.getWeekNumber(Now)), CInt(Format(Now, "yyyy"))))

                Helper_Invoke.Invoke_Control_Text(Cbb_Mo_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mo_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mo_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mo_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Di_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Di_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Di_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Di_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mi_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mi_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mi_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Mi_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Do_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Do_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Do_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Do_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Fr_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Fr_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Fr_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Fr_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Sa_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Sa_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Sa_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_Sa_4, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_So_1, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_So_2, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_So_3, "00:00")
                Helper_Invoke.Invoke_Control_Text(Cbb_So_4, "00:00")

            End If
            '? Stopuhr: Zwischenzeit 
            'MainProgram.clsMain.elapsedTime = Helper.FormatElapsedTime(MainProgram.clsMain.StopUhr.Elapsed)
            'Debug.Print(MainProgram.clsMain.elapsedTime & " - Zwischenzeit (Felder befüllt)")
            '? Stopuhr: Zwischenzeit 
            
            '? Mitarbeiterliste füllen
            Lbl_Info.Text = "Mitarbeiterliste auffüllen."
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_Employee)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Employee)
            Dim cbi As New ComboItem
            For Each Personal As clsloadlists.PersonalData In clsLoadLists.PersonalList(True)
                Application.DoEvents()
                If Personal.active Then
                    cbi = New ComboItem
                    cbi.Text = Personal.fullname
                    cbi.Tag = Personal
                    Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_Employee, cbi)
                End If
            Next
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_Employee)
            dim ri As integer= Cbb_Employee.FindStringExact(OrderRegie.employee_name)
            If ri >= 0 Then
                Cbb_Employee.SelectedIndex = ri
                Helper_Invoke.Invoke_LabelX_Symbol(LabelX1, "")
                SuperTooltip1.SetSuperTooltip(LabelX1, Nothing)
            Else
                Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Employee, OrderRegie.employee_name)
                Helper_Invoke.Invoke_LabelX_Symbol(LabelX1, ChrW(&HE002), Color.Red, 0, eSymbolSet.Material)
                Dim superTooltip As New SuperTooltipInfo()
                superTooltip.HeaderText = "Mitarbeiter nicht gefunden"
                superTooltip.BodyText = "Dieser Mitarbeiter befindet sich nicht (mehr) in der Liste!"
                SuperTooltip1.SetSuperTooltip(LabelX1, superTooltip)
            End If
            '? Stopuhr: Endergebnis
            'StopUhr.Stop()
            'MainProgram.clsMain.elapsedTime = Helper.FormatElapsedTime(MainProgram.clsMain.StopUhr.Elapsed)
            'Debug.Print(MainProgram.clsMain.elapsedTime & " - Gesamtlaufzeit (Mitarbeiterliste befüllt - ENDE)")
            '? Stopuhr: Endergebnis
            Lbl_Info.Text = ""

            Btn_SaveClose.Enabled = False
            Cbb_Employee.Focus()


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub FillHourList()
        Dim hourlist As New List(Of SimpleHourList)
        Dim hour As New SimpleHourList
        Try
            Lbl_Info.Text = "Stundenlisten befüllen."
            If (Cbb_Mo_1.Text <> "00:00" AndAlso Cbb_Mo_2.Text <> "00:00") OrElse (Cbb_Mo_3.Text <> "00:00" AndAlso Cbb_Mo_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Mo_1.Text
                hour.hour_v_to = Cbb_Mo_2.Text
                hour.field_v_from = "monday_v_from"
                hour.field_v_to = "monday_v_to"
                hour.FormField_v_from = Cbb_Mo_1
                hour.FormField_v_to = Cbb_Mo_2
                hour.hour_n_from = Cbb_Mo_3.Text
                hour.hour_n_to = Cbb_Mo_4.Text
                hour.field_n_from = "monday_n_from"
                hour.field_n_to = "monday_n_to"
                hour.FormField_n_from = Cbb_Mo_3
                hour.FormField_n_to = Cbb_Mo_4
                hour.day = "Montag"
                hourlist.Add(hour)
            End If
            If (Cbb_Di_1.Text <> "00:00" AndAlso Cbb_Di_2.Text <> "00:00") OrElse (Cbb_Di_3.Text <> "00:00" AndAlso Cbb_Di_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Di_1.Text
                hour.hour_v_to = Cbb_Di_2.Text
                hour.field_v_from = "tuesday_v_from"
                hour.field_v_to = "tuesday_v_to"
                hour.FormField_v_from = Cbb_Di_1
                hour.FormField_v_to = Cbb_Di_2
                hour.hour_n_from = Cbb_Di_3.Text
                hour.hour_n_to = Cbb_Di_4.Text
                hour.field_n_from = "tuesday_n_from"
                hour.field_n_to = "tuesday_n_to"
                hour.FormField_n_from = Cbb_Di_3
                hour.FormField_n_to = Cbb_Di_4
                hour.day = "Dienstag"
                hourlist.Add(hour)
            End If
            If (Cbb_Mi_1.Text <> "00:00" AndAlso Cbb_Mi_2.Text <> "00:00") OrElse (Cbb_Mi_3.Text <> "00:00" AndAlso Cbb_Mi_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Mi_1.Text
                hour.hour_v_to = Cbb_Mi_2.Text
                hour.field_v_from = "wednesday_v_from"
                hour.field_v_to = "wednesday_v_to"
                hour.FormField_v_from = Cbb_Mi_1
                hour.FormField_v_to = Cbb_Mi_2
                hour.hour_n_from = Cbb_Mi_3.Text
                hour.hour_n_to = Cbb_Mi_4.Text
                hour.field_n_from = "wednesday_n_from"
                hour.field_n_to = "wednesday_n_to"
                hour.FormField_n_from = Cbb_Mi_3
                hour.FormField_n_to = Cbb_Mi_4
                hour.day = "Mittwoch"
                hourlist.Add(hour)
            End If
            If (Cbb_Do_1.Text <> "00:00" AndAlso Cbb_Do_2.Text <> "00:00") OrElse (Cbb_Do_3.Text <> "00:00" AndAlso Cbb_Do_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Do_1.Text
                hour.hour_v_to = Cbb_Do_2.Text
                hour.field_v_from = "thursday_v_from"
                hour.field_v_to = "thursday_v_to"
                hour.FormField_v_from = Cbb_Do_1
                hour.FormField_v_to = Cbb_Do_2
                hour.hour_n_from = Cbb_Do_3.Text
                hour.hour_n_to = Cbb_Do_4.Text
                hour.field_n_from = "thursday_n_from"
                hour.field_n_to = "thursday_n_to"
                hour.FormField_n_from = Cbb_Do_3
                hour.FormField_n_to = Cbb_Do_4
                hour.day = "Donnerstag"
                hourlist.Add(hour)
            End If
            If (Cbb_Fr_1.Text <> "00:00" AndAlso Cbb_Fr_2.Text <> "00:00") OrElse (Cbb_Fr_3.Text <> "00:00" AndAlso Cbb_Fr_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Fr_1.Text
                hour.hour_v_to = Cbb_Fr_2.Text
                hour.field_v_from = "friday_v_from"
                hour.field_v_to = "friday_v_to"
                hour.FormField_v_from = Cbb_Fr_1
                hour.FormField_v_to = Cbb_Fr_2
                hour.hour_n_from = Cbb_Fr_3.Text
                hour.hour_n_to = Cbb_Fr_4.Text
                hour.field_n_from = "friday_n_from"
                hour.field_n_to = "friday_n_to"
                hour.FormField_n_from = Cbb_Fr_3
                hour.FormField_n_to = Cbb_Fr_4
                hour.day = "Freitag"
                hourlist.Add(hour)
            End If
            If (Cbb_Sa_1.Text <> "00:00" AndAlso Cbb_Sa_2.Text <> "00:00") OrElse (Cbb_Sa_3.Text <> "00:00" AndAlso Cbb_Sa_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_Sa_1.Text
                hour.hour_v_to = Cbb_Sa_2.Text
                hour.field_v_from = "saturday_v_from"
                hour.field_v_to = "saturday_v_to"
                hour.FormField_v_from = Cbb_Sa_1
                hour.FormField_v_to = Cbb_Sa_2
                hour.hour_n_from = Cbb_Sa_3.Text
                hour.hour_n_to = Cbb_Sa_4.Text
                hour.field_n_from = "saturday_n_from"
                hour.field_n_to = "saturday_n_to"
                hour.FormField_n_from = Cbb_Sa_3
                hour.FormField_n_to = Cbb_Sa_4
                hour.day = "Samstag"
                hourlist.Add(hour)
            End If
            If (Cbb_So_1.Text <> "00:00" AndAlso Cbb_So_2.Text <> "00:00") OrElse (Cbb_So_3.Text <> "00:00" AndAlso Cbb_So_4.Text <> "00:00") Then
                hour.hour_v_from = Cbb_So_1.Text
                hour.hour_v_to = Cbb_So_2.Text
                hour.field_v_from = "sunday_v_from"
                hour.field_v_to = "sunday_v_to"
                hour.FormField_v_from = Cbb_So_1
                hour.FormField_v_to = Cbb_So_2
                hour.hour_n_from = Cbb_So_3.Text
                hour.hour_n_to = Cbb_So_4.Text
                hour.field_n_from = "sunday_n_from"
                hour.field_n_to = "sunday_n_to"
                hour.FormField_n_from = Cbb_So_3
                hour.FormField_n_to = Cbb_So_4
                hour.day = "Sonntag"
                hourlist.Add(hour)
            End If
            DailyHourList = hourlist
            Lbl_Info.Text = ""

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub fillTimeInputControls()
        Dim allTxt As New List(Of Control)
        Lbl_Info.Text = "Liste aller Zeiteingabefelder erstellen."
        allTxt = Helper.FindControlRecursive(allTxt, Panel1, GetType(ComboBoxEx), "Cbb_")
        TimeInputControls = allTxt
        Lbl_Info.Text = ""

    End Sub

    Private Sub SetDate(ByVal Week As Integer, ByVal Year As Integer)
        Try
            Dim nd_base As Date = Helper.GetWeekStartDate(Week, Year)
            For i As Integer = 0 To 6
                Dim DestControl1 As DateTimeInput = Nothing
                Dim DestControl2 As DateTimeInput = Nothing
                Dim DestControl3 As DateTimeInput = Nothing
                Dim DestControl4 As DateTimeInput = Nothing
                Dim nd1 As Date = DateAdd(DateInterval.Day, i, nd_base)
                Dim WoTa As String = nd1.ToString("ddd", CultureInfo.CreateSpecificCulture("de-DE"))

                If WoTa = "Sa" OrElse WoTa = "So" Then
                    DestControl1 = CType(Me.Gp_Weekend.Controls.Find("DTI_" & WoTa & "_1", True)(0), DateTimeInput)
                    DestControl2 = CType(Me.Gp_Weekend.Controls.Find("DTI_" & WoTa & "_2", True)(0), DateTimeInput)
                    DestControl3 = CType(Me.Gp_Weekend.Controls.Find("DTI_" & WoTa & "_3", True)(0), DateTimeInput)
                    DestControl4 = CType(Me.Gp_Weekend.Controls.Find("DTI_" & WoTa & "_4", True)(0), DateTimeInput)
                Else
                    DestControl1 = CType(Me.Gp_Weekdays.Controls.Find("DTI_" & WoTa & "_1", True)(0), DateTimeInput)
                    DestControl2 = CType(Me.Gp_Weekdays.Controls.Find("DTI_" & WoTa & "_2", True)(0), DateTimeInput)
                    DestControl3 = CType(Me.Gp_Weekdays.Controls.Find("DTI_" & WoTa & "_3", True)(0), DateTimeInput)
                    DestControl4 = CType(Me.Gp_Weekdays.Controls.Find("DTI_" & WoTa & "_4", True)(0), DateTimeInput)
                End If
                DestControl1.MinDate = CDate(Format(nd1, "yyyy-MM-dd") & " 00:00")
                DestControl2.MinDate = CDate(Format(nd1, "yyyy-MM-dd") & " 00:00")
                DestControl3.MinDate = CDate(Format(nd1, "yyyy-MM-dd") & " 00:00")
                DestControl4.MinDate = CDate(Format(nd1, "yyyy-MM-dd") & " 00:00")
                DestControl1.MaxDate = CDate(Format(nd1, "yyyy-MM-dd") & " 23:59")
                DestControl2.MaxDate = CDate(Format(nd1, "yyyy-MM-dd") & " 23:59")
                DestControl3.MaxDate = CDate(Format(nd1, "yyyy-MM-dd") & " 23:59")
                DestControl4.MaxDate = CDate(Format(nd1, "yyyy-MM-dd") & " 23:59")

            Next

            Dim ft As List(Of TimeShare_Helper.Helper_FeierTage.TypeFeiertag) = Helper.GetAlleFeiertage
            For i As Integer = 0 To 6
                Dim DestControl1 As Control = Nothing
                Dim DestControl2 As Control = Nothing
                Dim DestControl3 As Control = Nothing
                Dim Result As TimeShare_Helper.Helper_FeierTage.TypeFeiertag 
                Dim nd1 As Date = DateAdd(DateInterval.Day, i, nd_base)
                'Debug.Print(nd1.ToString)
                Dim WoTa As String = nd1.ToString("ddd", CultureInfo.CreateSpecificCulture("de-DE"))

                If WoTa = "Sa" OrElse WoTa = "So" Then
                    DestControl1 = Me.Gp_Weekend.Controls.Find("Lbl_" & WoTa & "_1", True)(0)
                    DestControl2 = Me.Gp_Weekend.Controls.Find("Lbl_" & WoTa & "_2", True)(0)
                    DestControl3 = Me.Gp_Weekend.Controls.Find("Lbl_" & WoTa & "_3", True)(0)
                    DestControl1.BackColor = Color.FromArgb(255, 255, 192)
                    DestControl2.BackColor = Color.FromArgb(255, 255, 192)
                    DestControl3.BackColor = Color.FromArgb(255, 255, 192)
                    ToolTip1.SetToolTip(DestControl1, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Wochenende")
                    ToolTip1.SetToolTip(DestControl2, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Wochenende")
                    ToolTip1.SetToolTip(DestControl3, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Wochenende")
                Else
                    DestControl1 = Me.Gp_Weekdays.Controls.Find("Lbl_" & WoTa & "_1", True)(0)
                    DestControl2 = Me.Gp_Weekdays.Controls.Find("Lbl_" & WoTa & "_2", True)(0)
                    DestControl3 = Me.Gp_Weekdays.Controls.Find("Lbl_" & WoTa & "_3", True)(0)
                    DestControl1.BackColor = Color.Transparent
                    DestControl2.BackColor = Color.Transparent
                    DestControl3.BackColor = Color.Transparent
                    ToolTip1.SetToolTip(DestControl1, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")))
                    ToolTip1.SetToolTip(DestControl2, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")))
                    ToolTip1.SetToolTip(DestControl3, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")))
                End If
                Result = ft.Find(Function(p1)
                                     Return (CDate(Format(p1.DatumA, "yyyy-MM-dd")) = CDate(Format(nd1, "yyyy-MM-dd")) AndAlso p1.arbeitsfrei)
                                 End Function)
                If Not IsNothing(Result.NameA) Then
                    DestControl1.BackColor = Color.FromArgb(255, 192, 192)
                    DestControl2.BackColor = Color.FromArgb(255, 192, 192)
                    DestControl3.BackColor = Color.FromArgb(255, 192, 192)
                    ToolTip1.SetToolTip(DestControl1, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Feiertag (" & Result.NameA & ")")
                    ToolTip1.SetToolTip(DestControl2, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Feiertag (" & Result.NameA & ")")
                    ToolTip1.SetToolTip(DestControl3, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Feiertag (" & Result.NameA & ")")
                End If
                If CDate(Format(nd1, "yyyy-MM-dd")) = CDate(Format(Now, "yyyy-MM-dd")) Then
                    DestControl1.BackColor = Color.FromArgb(192, 255, 192)
                    DestControl2.BackColor = Color.FromArgb(192, 255, 192)
                    DestControl3.BackColor = Color.FromArgb(192, 255, 192)
                    ToolTip1.SetToolTip(DestControl1, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Heute")
                    ToolTip1.SetToolTip(DestControl2, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Heute")
                    ToolTip1.SetToolTip(DestControl3, nd1.ToString("dd.MM.yyyy", CultureInfo.CreateSpecificCulture("de-DE")) & "- Heute")
                End If
            Next


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmEditDirectedHours_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        'ReleaseCapture()
        'SendMessage(Me.Handle.ToInt32, WM_NCLBUTTONDOWN, HTCAPTION, 0)
    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If _isChanged Then
            Select Case MessageBoxEx.Show(Me, "Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                Case DialogResult.Yes
                    Call Btn_SaveClose_Click(Nothing, Nothing)
                Case DialogResult.No
                    HelperLocal.WriteHistory(_orderRegie.order_id, "Ungespeicherte Regiestundeneingabe wird nicht gespeichert (Abbruch).", "", "", "", "", False)
            End Select
        End If
        Me.Close()
    End Sub
    Private Sub Btn_SaveClose_Click(sender As Object, e As EventArgs) Handles Btn_SaveClose.Click
        Try
            _orderRegie.employee_name = Cbb_Employee.Text
            HelperLocal.WriteHistory(_orderRegie.order_id, "Regiestundeneingabe für " & _orderRegie.employee_name & " und KW " & Format(DateTimeInput_KW.Value, "yyyy") & "-W" & Helper.getWeekNumber(DateTimeInput_KW.Value).ToString("00") & " wird gespeichert.", "", "", "", "", False)

            Dim cbi As ComboItem = CType(Cbb_HourDef.SelectedItem, ComboItem)
            Dim tag As clsloadlists.MaterialListDef = CType(cbi.Tag, clsloadlists.MaterialListDef)
            _orderRegie.DirectedHours_bez = tag.bezeichnung
            _orderRegie.DirectedHours_pos = tag.sku_extern
            _orderRegie.qualification = Tb_Qualification.Text
            _orderRegie.hourly_addition = Helper_Convert.ConvertToDouble(Tb_HourlyAddition.Text, 0)
            _orderRegie.percent_addition = Helper_Convert.ConvertToDouble(Tb_PercentAddition.Text, 0)
            _orderRegie.comment = Tb_Comment.Text

            _orderRegie.hour_price = tag.preis

            _orderRegie.monday_v_from = Helper.String2Time(Cbb_Mo_1.Text)
            _orderRegie.monday_v_to = Helper.String2Time(Cbb_Mo_2.Text)
            _orderRegie.monday_n_from = Helper.String2Time(Cbb_Mo_3.Text)
            _orderRegie.monday_n_to = Helper.String2Time(Cbb_Mo_4.Text)
            _orderRegie.tuesday_v_from = Helper.String2Time(Cbb_Di_1.Text)
            _orderRegie.tuesday_v_to = Helper.String2Time(Cbb_Di_2.Text)
            _orderRegie.tuesday_n_from = Helper.String2Time(Cbb_Di_3.Text)
            _orderRegie.tuesday_n_to = Helper.String2Time(Cbb_Di_4.Text)
            _orderRegie.wednesday_v_from = Helper.String2Time(Cbb_Mi_1.Text)
            _orderRegie.wednesday_v_to = Helper.String2Time(Cbb_Mi_2.Text)
            _orderRegie.wednesday_n_from = Helper.String2Time(Cbb_Mi_3.Text)
            _orderRegie.wednesday_n_to = Helper.String2Time(Cbb_Mi_4.Text)
            _orderRegie.thursday_v_from = Helper.String2Time(Cbb_Do_1.Text)
            _orderRegie.thursday_v_to = Helper.String2Time(Cbb_Do_2.Text)
            _orderRegie.thursday_n_from = Helper.String2Time(Cbb_Do_3.Text)
            _orderRegie.thursday_n_to = Helper.String2Time(Cbb_Do_4.Text)
            _orderRegie.friday_v_from = Helper.String2Time(Cbb_Fr_1.Text)
            _orderRegie.friday_v_to = Helper.String2Time(Cbb_Fr_2.Text)
            _orderRegie.friday_n_from = Helper.String2Time(Cbb_Fr_3.Text)
            _orderRegie.friday_n_to = Helper.String2Time(Cbb_Fr_4.Text)
            _orderRegie.saturday_v_from = Helper.String2Time(Cbb_Sa_1.Text)
            _orderRegie.saturday_v_to = Helper.String2Time(Cbb_Sa_2.Text)
            _orderRegie.saturday_n_from = Helper.String2Time(Cbb_Sa_3.Text)
            _orderRegie.saturday_n_to = Helper.String2Time(Cbb_Sa_4.Text)
            _orderRegie.sunday_v_from = Helper.String2Time(Cbb_So_1.Text)
            _orderRegie.sunday_v_to = Helper.String2Time(Cbb_So_2.Text)
            _orderRegie.sunday_n_from = Helper.String2Time(Cbb_So_3.Text)
            _orderRegie.sunday_n_to = Helper.String2Time(Cbb_So_4.Text)

            _orderRegie.monday_hour = Helper.Time2Double(Tb_Sum_Monday.Text)
            _orderRegie.tuesday_hour = Helper.Time2Double(Tb_Sum_Tuesday.Text)
            _orderRegie.wednesday_hour = Helper.Time2Double(Tb_Sum_Wednesday.Text)
            _orderRegie.thursday_hour = Helper.Time2Double(Tb_Sum_Thursday.Text)
            _orderRegie.friday_hour = Helper.Time2Double(Tb_Sum_Friday.Text)
            _orderRegie.saturday_hour = Helper.Time2Double(Tb_Sum_Saturday.Text)
            _orderRegie.sunday_hour = Helper.Time2Double(Tb_Sum_Sunday.Text)
            _orderRegie.hour_total = Helper.Time2Double(Tb_Sum_WeekTotal.Text)

            If _orderRegie.id = -1 Then
                _orderRegie.id = 0
            ElseIf _orderRegie.id = 0 Then
                '_orderRegie.id =
            End If
            '_orderRegie.order_id = ""
            _orderRegie.material_group = 7
            _orderRegie.KW = Format(DateTimeInput_KW.Value, "yyyy") & "-W" & Helper.getWeekNumber(DateTimeInput_KW.Value).ToString("00")
            _orderRegie.last_update = Now
            _orderRegie.isChanged = True

            _orderRegie.isReturn = True

            Dim ReturnVal As New ReturnValStrInt
            ReturnVal = SaveDirectedHours()
            _orderRegie.Action = ReturnVal.StrValue
            _orderRegie.id = ReturnVal.IntValue
            Me.Close()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Function SaveDirectedHours() As ReturnValStrInt
        Dim query_fedhsdh1p As String = ""
        Dim ParamQuery As String = ""
        Dim OisOk As Boolean = False
        Dim ReturnVal As New ReturnValStrInt
        Dim QueryResultInteger As Integer=0

        Try
            If Not IsChanged Then
                Call Helper_Logger.writelog(Level.Debug, "Regiespeichern für " & _orderRegie.order_id & " wurde trotz fehlender Änderung aufgerufen.")
                Return ReturnVal
                Exit Function
            End If
            Using fedhsdh1p As New clsDBconnect
                If fedhsdh1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fedhsdh1p = "SET autocommit = 0; "
                    query_fedhsdh1p = query_fedhsdh1p & "START TRANSACTION; "
                    query_fedhsdh1p = query_fedhsdh1p & "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` ("
                    query_fedhsdh1p = query_fedhsdh1p & "`id`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`order_id`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`material_group`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`group_id`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`employee_name`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`DirectedHours_pos`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`DirectedHours_bez`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`qualification`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`KW`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`hourly_addition`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`percent_addition`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`comment`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`price`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_v_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_v_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_n_from`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_n_to`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_hour`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`hour_total`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`isDldExportet`, "
                    query_fedhsdh1p = query_fedhsdh1p & "`last_update` "
                    query_fedhsdh1p = query_fedhsdh1p & ") VALUES ("
                    query_fedhsdh1p = query_fedhsdh1p & "?idin?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?order_id?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?material_group?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?group_id?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?employee_name?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?DirectedHours_pos?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?DirectedHours_bez?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?qualification?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?KW?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?hourly_addition?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?percent_addition?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?comment?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?price?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?monday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?monday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?monday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?monday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?monday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?tuesday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?tuesday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?tuesday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?tuesday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?tuesday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?wednesday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?wednesday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?wednesday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?wednesday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?wednesday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?thursday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?thursday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?thursday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?thursday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?thursday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?friday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?friday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?friday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?friday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?friday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?saturday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?saturday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?saturday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?saturday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?saturday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?sunday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?sunday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?sunday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?sunday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?sunday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?hour_total?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?isDldExportet?, "
                    query_fedhsdh1p = query_fedhsdh1p & "?last_update? "
                    query_fedhsdh1p = query_fedhsdh1p & ") ON DUPLICATE KEY UPDATE "
                    query_fedhsdh1p = query_fedhsdh1p & "`id` = ?idup?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`order_id` = ?order_id?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`material_group` = ?material_group?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`group_id` = ?group_id?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`employee_name` = ?employee_name?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`DirectedHours_pos` = ?DirectedHours_pos?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`DirectedHours_bez` = ?DirectedHours_bez?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`qualification` = ?qualification?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`KW` = ?KW?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`hourly_addition` = ?hourly_addition?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`percent_addition` = ?percent_addition?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`comment` = ?comment?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`price` = ?price?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_v_from` = ?monday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_v_to` = ?monday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_n_from` = ?monday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_n_to` = ?monday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`monday_hour` = ?monday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_v_from` = ?tuesday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_v_to` = ?tuesday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_n_from` = ?tuesday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_n_to` = ?tuesday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`tuesday_hour` = ?tuesday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_v_from` = ?wednesday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_v_to` = ?wednesday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_n_from` = ?wednesday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_n_to` = ?wednesday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`wednesday_hour` = ?wednesday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_v_from` = ?thursday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_v_to` = ?thursday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_n_from` = ?thursday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_n_to` = ?thursday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`thursday_hour` = ?thursday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_v_from` = ?friday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_v_to` = ?friday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_n_from` = ?friday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_n_to` = ?friday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`friday_hour` = ?friday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_v_from` = ?saturday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_v_to` = ?saturday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_n_from` = ?saturday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_n_to` = ?saturday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`saturday_hour` = ?saturday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_v_from` = ?sunday_v_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_v_to` = ?sunday_v_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_n_from` = ?sunday_n_from?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_n_to` = ?sunday_n_to?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`sunday_hour` = ?sunday_hour?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`hour_total` = ?hour_total?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`isDldExportet` = ?isDldExportet?, "
                    query_fedhsdh1p = query_fedhsdh1p & "`last_update` = ?last_update? "
                    query_fedhsdh1p = query_fedhsdh1p & ";"


                    fedhsdh1p.cmd.CommandText = query_fedhsdh1p
                    fedhsdh1p.cmd.Parameters.Clear()

                    If Not _isNew Then
                        fedhsdh1p.cmd.Parameters.AddWithValue("?idin?", Helper_Convert.ConvertToInteger(_orderRegie.id, 0))
                        fedhsdh1p.cmd.Parameters.AddWithValue("?idup?", Helper_Convert.ConvertToInteger(_orderRegie.id, 0))
                    Else
                        fedhsdh1p.cmd.Parameters.AddWithValue("?idin?", DBNull.Value)
                        fedhsdh1p.cmd.Parameters.AddWithValue("?idup?", Helper_Convert.ConvertToInteger(_orderRegie.id, 0))
                    End If

                    fedhsdh1p.cmd.Parameters.AddWithValue("?order_id?", Helper_Convert.ConvertToString(_orderRegie.order_id, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?material_group?", Helper_Convert.ConvertToInteger(_orderRegie.material_group, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?group_id?", Helper_Convert.ConvertToInteger(_orderRegie.group_id, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?employee_name?", Helper_Convert.ConvertToString(_orderRegie.employee_name, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?DirectedHours_pos?", Helper_Convert.ConvertToString(_orderRegie.DirectedHours_pos, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?DirectedHours_bez?", Helper_Convert.ConvertToString(_orderRegie.DirectedHours_bez, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?qualification?", Helper_Convert.ConvertToString(_orderRegie.qualification, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?KW?", Helper_Convert.ConvertToString(_orderRegie.KW, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?hourly_addition?", Helper_Convert.ConvertToString(_orderRegie.hourly_addition, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?percent_addition?", Helper_Convert.ConvertToDouble(_orderRegie.percent_addition, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?comment?", Helper_Convert.ConvertToString(_orderRegie.comment, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?price?", Helper_Convert.ConvertToDouble(_orderRegie.hour_price, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?monday_v_from?", Helper_Convert.ConvertToString(_orderRegie.monday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?monday_v_to?", Helper_Convert.ConvertToString(_orderRegie.monday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?monday_n_from?", Helper_Convert.ConvertToString(_orderRegie.monday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?monday_n_to?", Helper_Convert.ConvertToString(_orderRegie.monday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?monday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.monday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?tuesday_v_from?", Helper_Convert.ConvertToString(_orderRegie.tuesday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?tuesday_v_to?", Helper_Convert.ConvertToString(_orderRegie.tuesday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?tuesday_n_from?", Helper_Convert.ConvertToString(_orderRegie.tuesday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?tuesday_n_to?", Helper_Convert.ConvertToString(_orderRegie.tuesday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?tuesday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.tuesday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?wednesday_v_from?", Helper_Convert.ConvertToString(_orderRegie.wednesday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?wednesday_v_to?", Helper_Convert.ConvertToString(_orderRegie.wednesday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?wednesday_n_from?", Helper_Convert.ConvertToString(_orderRegie.wednesday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?wednesday_n_to?", Helper_Convert.ConvertToString(_orderRegie.wednesday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?wednesday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.wednesday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?thursday_v_from?", Helper_Convert.ConvertToString(_orderRegie.thursday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?thursday_v_to?", Helper_Convert.ConvertToString(_orderRegie.thursday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?thursday_n_from?", Helper_Convert.ConvertToString(_orderRegie.thursday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?thursday_n_to?", Helper_Convert.ConvertToString(_orderRegie.thursday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?thursday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.thursday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?friday_v_from?", Helper_Convert.ConvertToString(_orderRegie.friday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?friday_v_to?", Helper_Convert.ConvertToString(_orderRegie.friday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?friday_n_from?", Helper_Convert.ConvertToString(_orderRegie.friday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?friday_n_to?", Helper_Convert.ConvertToString(_orderRegie.friday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?friday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.friday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?saturday_v_from?", Helper_Convert.ConvertToString(_orderRegie.saturday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?saturday_v_to?", Helper_Convert.ConvertToString(_orderRegie.saturday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?saturday_n_from?", Helper_Convert.ConvertToString(_orderRegie.saturday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?saturday_n_to?", Helper_Convert.ConvertToString(_orderRegie.saturday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?saturday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.saturday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?sunday_v_from?", Helper_Convert.ConvertToString(_orderRegie.sunday_v_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?sunday_v_to?", Helper_Convert.ConvertToString(_orderRegie.sunday_v_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?sunday_n_from?", Helper_Convert.ConvertToString(_orderRegie.sunday_n_from, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?sunday_n_to?", Helper_Convert.ConvertToString(_orderRegie.sunday_n_to, False, ""))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?sunday_hour?", Helper_Convert.ConvertToDouble(_orderRegie.sunday_hour, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?hour_total?", Helper_Convert.ConvertToDouble(_orderRegie.hour_total, 0))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?isDldExportet?", Helper_Convert.ConvertToBoolean(_orderRegie.isDldExportet, False))
                    fedhsdh1p.cmd.Parameters.AddWithValue("?last_update?", Helper_Convert.ConvertToDate(_orderRegie.last_update, Nothing))
                    'Debug.Print(clsHelperDB.ParameterQuery(fedhsdh1p))
                    ParamQuery = clsHelperDB.ParameterQuery(fedhsdh1p)
                    QueryResultInteger=fedhsdh1p.cmd.ExecuteNonQuery
                    If QueryResultInteger = 1 Then
                        'inserted
                        ReturnVal.StrValue = "inserted"
                        query_fedhsdh1p = "SELECT LAST_INSERT_ID();"
                        fedhsdh1p.cmd.CommandText = query_fedhsdh1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fedhsdh1p))
                        ReturnVal.IntValue = Helper_Convert.ConvertToInteger(fedhsdh1p.cmd.ExecuteScalar, 0)
                        OisOk = True
                        HelperLocal.popupNotifier("Regieeintrag speichern", "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wird im Auftrag " & _orderRegie.order_id & " gespeichert.")
                        Call Helper_Logger.writelog(Level.Debug, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wurde zum Auftrag " & _orderRegie.order_id & " hinzugefügt.")
                        HelperLocal.WriteHistory(_orderRegie.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wurde zum Auftrag hinzugefügt.", "", "", "", "", False)
                    ElseIf QueryResultInteger = 2 Then
                        'updated
                        ReturnVal.StrValue = "updated"
                        ReturnVal.IntValue = Helper_Convert.ConvertToInteger(_orderRegie.id, 0)
                        OisOk = True
                        HelperLocal.popupNotifier("Regieeintrag speichern", "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wurde im Auftrag " & _orderRegie.order_id & " aktualisiert.")
                        Call Helper_Logger.writelog(Level.Debug, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wurde im Auftrag " & _orderRegie.order_id & " aktualisiert.")
                        HelperLocal.WriteHistory(_orderRegie.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " wurde im Auftrag aktualisiert.", "", "", "", "", False)
                    Else
                        ReturnVal.StrValue = "error"
                        ReturnVal.IntValue = 0
                        OisOk = False
                        HelperLocal.popupNotifier("Regieeintrag speichern", "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " konnte nicht zum Auftrag " & _orderRegie.order_id & " gespeichert werden.")
                        Call Helper_Logger.writelog(Level.Error, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " konnte nicht zum Auftrag " & _orderRegie.order_id & " gespeichert werden." & Environment.NewLine & Environment.NewLine & "Query: " & ParamQuery)
                        HelperLocal.WriteHistory(_orderRegie.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderRegie.employee_name & ", KW " & _orderRegie.KW & " konnte nicht zum Auftrag gespeichert werden.", "", "", "", "", False)
                    End If

                    If OisOk Then
                        query_fedhsdh1p = "COMMIT; "
                        query_fedhsdh1p = query_fedhsdh1p & "SET autocommit = 1; "
                        fedhsdh1p.cmd.CommandText = query_fedhsdh1p
                        fedhsdh1p.cmd.ExecuteNonQuery
                    Else
                        query_fedhsdh1p = "ROLLBACK; "
                        query_fedhsdh1p = query_fedhsdh1p & "SET autocommit = 1; "
                        fedhsdh1p.cmd.CommandText = query_fedhsdh1p
                        fedhsdh1p.cmd.ExecuteNonQuery
                    End If
                Else
                    ReturnVal.StrValue = "error"
                    ReturnVal.IntValue = 0
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "Query: " & ParamQuery)
            If Helper.IsIDE() Then Stop
            ReturnVal.StrValue = "error"
            ReturnVal.IntValue = 0
        End Try
        Return ReturnVal
    End Function

    Private Sub Cbb_Employee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Employee.SelectedIndexChanged
        Dim Personal As New clsloadlists.PersonalData
        Personal = CType(CType(Cbb_Employee.SelectedItem, ComboItem).Tag, clsloadlists.PersonalData)
        Dim Booking As New BookingResult
        Booking = CheckBooking()
        If Not Booking.booked Then
            Btn_SaveClose.Enabled = False
            MessageBoxEx.Show(Me, Booking.BookedText, "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Cbb_Employee.Focus()
        End If

        Tb_Qualification.Text = Personal.groups(0).ToString
        Call CheckChanged()
    End Sub
    Private Sub TimeSum_Changed(sender As Object, e As EventArgs) Handles Tb_Sum_Monday.TextChanged, Tb_Sum_Tuesday.TextChanged, Tb_Sum_Wednesday.TextChanged, Tb_Sum_Thursday.TextChanged, Tb_Sum_Friday.TextChanged, Tb_Sum_Saturday.TextChanged, Tb_Sum_Sunday.TextChanged
        Dim minX6 As Integer = Helper.convert2Minutes(Tb_Sum_Monday.Text)
        Dim minX7 As Integer = Helper.convert2Minutes(Tb_Sum_Tuesday.Text)
        Dim minX8 As Integer = Helper.convert2Minutes(Tb_Sum_Wednesday.Text)
        Dim minX9 As Integer = Helper.convert2Minutes(Tb_Sum_Thursday.Text)
        Dim minX10 As Integer = Helper.convert2Minutes(Tb_Sum_Friday.Text)
        Dim minX11 As Integer = Helper.convert2Minutes(Tb_Sum_Saturday.Text)
        Dim minX12 As Integer = Helper.convert2Minutes(Tb_Sum_Sunday.Text)
        Dim MinGes As Integer = minX6 + minX7 + minX8 + minX9 + minX10 + minX11 + minX12

        Dim hours As Integer = MinGes \ 60
        Dim minutes As Integer = MinGes - (hours * 60)
        Tb_Sum_WeekTotal.Text = Format(hours, "00") & ":" & Format(minutes, "00")
        Tb_Sum_WeekTotal.Tag = MinGes
    End Sub
    Private Sub FullSelect(ByVal MaskedTextBoxAdv As MaskedTextBoxAdv)
        MaskedTextBoxAdv.Focus()
        MaskedTextBoxAdv.SelectionStart = 0
        MaskedTextBoxAdv.SelectionLength = 10
    End Sub
    Private Sub DateTimeInput_KW_ValueChanged(sender As Object, e As EventArgs) Handles DateTimeInput_KW.ValueChanged
        Dim YearWeek As String = Format(DateTimeInput_KW.Value, "yyyy") & "-W" & Format(Helper.getWeekNumber(DateTimeInput_KW.Value), "00")
        Tb_CalendarWeek.Text = YearWeek
        'Call SetDate(Helper.getWeekNumber(DateTimeInput_KW.Value), CInt(Format(DateTimeInput_KW.Value, "yyyy")))
        Call CheckChanged()
    End Sub

    Private Sub CheckTimeInput(ByVal Datetimeinput1 As DateTimeInput, ByVal Datetimeinput2 As DateTimeInput, ByVal Datetimeinput3 As DateTimeInput, ByVal Datetimeinput4 As DateTimeInput)
        Datetimeinput2.MonthCalendar.MinDate = CDate(Format(Datetimeinput1.Value, "yyyy-MM-dd"))
        If Datetimeinput2.Value < Datetimeinput1.Value Then
            Datetimeinput2.Value = Datetimeinput1.Value
        End If
        If Datetimeinput1.Text = "00:00" Then
            Datetimeinput2.Text = "00:00"
        End If

        Datetimeinput4.MonthCalendar.MinDate = CDate(Format(Datetimeinput3.Value, "yyyy-MM-dd"))
        If Datetimeinput4.Value < Datetimeinput3.Value Then
            Datetimeinput4.Value = Datetimeinput3.Value
        End If
        If Datetimeinput3.Text = "00:00" Then
            Datetimeinput4.Text = "00:00"
        End If

        Dim Booking As New BookingResult
        Booking = CheckBooking()
        If Not Booking.booked Then
            Btn_SaveClose.Enabled = False
            MessageBoxEx.Show(Me, Booking.BookedText, "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub
    Private Sub CheckTimeInput(ByVal TextControl As TextBoxX, ByVal Datetimeinput1 As ComboBoxEx, ByVal Datetimeinput2 As ComboBoxEx, ByVal Datetimeinput3 As ComboBoxEx, ByVal Datetimeinput4 As ComboBoxEx, sender As Object)
        Try
            '? Stopuhr starten 
            'MainProgram.clsMain.StopUhr.Reset()
            'MainProgram.clsMain.StopUhr.Start()
            'Lbl_Info.Text = "Prüfe Zeiteingabe..."
            '? Stopuhr starten 

            If Helper.String2Time(Datetimeinput2.Text) < Helper.String2Time(Datetimeinput1.Text) Then
                Datetimeinput2.Text = Datetimeinput1.Text
            End If
            If Datetimeinput1.Text = "00:00" Then
                Datetimeinput2.Text = "00:00"
            End If

            If Helper.String2Time(Datetimeinput4.Text) < Helper.String2Time(Datetimeinput3.Text) Then
                Datetimeinput4.Text = Datetimeinput3.Text
            End If
            If Datetimeinput3.Text = "00:00" Then
                Datetimeinput4.Text = "00:00"
            End If

            TextControl.Text = Helper.CalcHours(Datetimeinput1, Datetimeinput2, Datetimeinput3, Datetimeinput4)

            If Not Cbb_HourDef.Text.Contains("zuschlag") Then
                Dim Booking As New BookingResult
                Booking = CheckBooking()
                If Not Booking.booked Then
                    Btn_SaveClose.Enabled = False
                    MessageBoxEx.Show(Me, Booking.BookedText, "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            End If

            Call CheckChanged()
            '? Stopuhr: Endergebnis
            'StopUhr.Stop()
            'MainProgram.clsMain.elapsedTime = Helper.FormatElapsedTime(MainProgram.clsMain.StopUhr.Elapsed)
            'Debug.Write(MainProgram.clsMain.elapsedTime & " - Gesamtlaufzeit (aaaa)")
            'Lbl_Info.Text="Gesamtlaufzeit der Zeitprüfung: " & MainProgram.clsMain.elapsedTime
            '? Stopuhr: Endergebnis
            

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub FillTimeCombo(ByVal Datetimeinput1 As ComboBoxEx, ByVal Datetimeinput2 As ComboBoxEx, ByVal Datetimeinput3 As ComboBoxEx, ByVal Datetimeinput4 As ComboBoxEx, sender As Object)
        Dim TimeList As New AutoCompleteStringCollection
        Dim TimeItem As New List(Of String)
        Dim t_base() As String = Nothing
        Dim cbb_target As New ComboBoxEx
        Dim cbb_changed As New ComboBoxEx
        Dim TimeStartMin As Integer = 0
        Dim TimeStartStd As Integer = 0
        Dim TimeEndMin As Integer = 0
        Dim TimeEndStd As Integer = 0

        'a = cbb_target.Name
        cbb_changed = CType(sender, ComboBoxEx)
        If cbb_changed.Name = Datetimeinput1.Name Then
            t_base = Datetimeinput1.Text.Split(CType(":", Char()))
            cbb_target = Datetimeinput2
            TimeStartMin = CInt(t_base(1))
            TimeStartStd = CInt(t_base(0))
            TimeEndMin = 59
            TimeEndStd = 23
        ElseIf cbb_changed.Name = Datetimeinput2.Name Then
            t_base = Datetimeinput2.Text.Split(CType(":", Char()))
            cbb_target = Datetimeinput1
            TimeStartMin = 0
            TimeStartStd = 0
            TimeEndMin = CInt(t_base(0))
            TimeEndStd = CInt(t_base(1))
        ElseIf cbb_changed.Name = Datetimeinput3.Name Then
            t_base = Datetimeinput3.Text.Split(CType(":", Char()))
            cbb_target = Datetimeinput4
            TimeStartMin = CInt(t_base(0))
            TimeStartStd = CInt(t_base(1))
            TimeEndMin = 0
            TimeEndStd = 23
        ElseIf cbb_changed.Name = Datetimeinput4.Name Then
            t_base = Datetimeinput4.Text.Split(CType(":", Char()))
            cbb_target = Datetimeinput3
            TimeStartMin = 0
            TimeStartStd = 0
            TimeEndMin = CInt(t_base(0))
            TimeEndStd = CInt(t_base(1))
        End If


        For std As Integer = TimeStartStd To TimeEndStd
            For min As Integer = TimeStartMin To TimeEndMin Step TimeStep
                TimeList.Add(String.Format("{0:00}", std) & ":" & String.Format("{0:00}", min))
                TimeItem.Add(String.Format("{0:00}", std) & ":" & String.Format("{0:00}", min))
            Next
        Next
        cbb_target.AutoCompleteCustomSource = TimeList
        cbb_target.Items.AddRange(TimeItem.ToArray)

    End Sub

    'Private Sub ComboBox_Mo_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Mo_1.LostFocus, Cbb_Mo_2.LostFocus, Cbb_Mo_3.LostFocus, Cbb_Mo_4.LostFocus
    '    Tb_Sum_Monday.Text = Helper.CalcHours(Cbb_Mo_1, Cbb_Mo_2, Cbb_Mo_3, Cbb_Mo_4)
    'End Sub
    'Private Sub ComboBox_Di_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Di_1.LostFocus, Cbb_Di_2.LostFocus, Cbb_Di_3.LostFocus, Cbb_Di_4.LostFocus
    '    Tb_Sum_Tuesday.Text = Helper.CalcHours(Cbb_Di_1, Cbb_Di_2, Cbb_Di_3, Cbb_Di_4)
    'End Sub
    'Private Sub ComboBox_Mi_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Mi_1.LostFocus, Cbb_Mi_2.LostFocus, Cbb_Mi_3.LostFocus, Cbb_Mi_4.LostFocus
    '    Tb_Sum_Wednesday.Text = Helper.CalcHours(Cbb_Mi_1, Cbb_Mi_2, Cbb_Mi_3, Cbb_Mi_4)
    'End Sub
    'Private Sub ComboBox_Do_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Do_1.LostFocus, Cbb_Do_2.LostFocus, Cbb_Do_3.LostFocus, Cbb_Do_4.LostFocus
    '    Tb_Sum_Thursday.Text = Helper.CalcHours(Cbb_Do_1, Cbb_Do_2, Cbb_Do_3, Cbb_Do_4)
    'End Sub
    'Private Sub ComboBox_Fr_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Fr_1.LostFocus, Cbb_Fr_2.LostFocus, Cbb_Fr_3.LostFocus, Cbb_Fr_4.LostFocus
    '    Tb_Sum_Friday.Text = Helper.CalcHours(Cbb_Fr_1, Cbb_Fr_2, Cbb_Fr_3, Cbb_Fr_4)
    'End Sub
    'Private Sub ComboBox_Sa_LostFocus(sender As Object, e As EventArgs) Handles Cbb_Sa_1.LostFocus, Cbb_Sa_2.LostFocus, Cbb_Sa_3.LostFocus, Cbb_Sa_4.LostFocus
    '    Tb_Sum_Saturday.Text = Helper.CalcHours(Cbb_Sa_1, Cbb_Sa_2, Cbb_Sa_3, Cbb_Sa_4)
    'End Sub
    'Private Sub ComboBox_So_LostFocus(sender As Object, e As EventArgs) Handles Cbb_So_1.LostFocus, Cbb_So_2.LostFocus, Cbb_So_3.LostFocus, Cbb_So_4.LostFocus
    '    Tb_Sum_Sunday.Text = Helper.CalcHours(Cbb_So_1, Cbb_So_2, Cbb_So_3, Cbb_So_4)
    'End Sub
    Private Sub Cbb_Mo_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Mo_1.SelectedIndexChanged, Cbb_Mo_2.SelectedIndexChanged, Cbb_Mo_3.SelectedIndexChanged, Cbb_Mo_4.SelectedIndexChanged, Cbb_Mo_1.TextChanged, Cbb_Mo_2.TextChanged, Cbb_Mo_3.TextChanged, Cbb_Mo_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Monday, Cbb_Mo_1, Cbb_Mo_2, Cbb_Mo_3, Cbb_Mo_4, sender)
    End Sub
    Private Sub Cbb_Di_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Di_1.SelectedIndexChanged, Cbb_Di_2.SelectedIndexChanged, Cbb_Di_3.SelectedIndexChanged, Cbb_Di_4.SelectedIndexChanged, Cbb_Di_1.TextChanged, Cbb_Di_2.TextChanged, Cbb_Di_3.TextChanged, Cbb_Di_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Tuesday, Cbb_Di_1, Cbb_Di_2, Cbb_Di_3, Cbb_Di_4, sender)
    End Sub
    Private Sub Cbb_Mi_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Mi_1.SelectedIndexChanged, Cbb_Mi_2.SelectedIndexChanged, Cbb_Mi_3.SelectedIndexChanged, Cbb_Mi_4.SelectedIndexChanged, Cbb_Mi_1.TextChanged, Cbb_Mi_2.TextChanged, Cbb_Mi_3.TextChanged, Cbb_Mi_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Wednesday, Cbb_Mi_1, Cbb_Mi_2, Cbb_Mi_3, Cbb_Mi_4, sender)
    End Sub
    Private Sub Cbb_Do_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Do_1.SelectedIndexChanged, Cbb_Do_2.SelectedIndexChanged, Cbb_Do_3.SelectedIndexChanged, Cbb_Do_4.SelectedIndexChanged, Cbb_Do_1.TextChanged, Cbb_Do_2.TextChanged, Cbb_Do_3.TextChanged, Cbb_Do_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Thursday, Cbb_Do_1, Cbb_Do_2, Cbb_Do_3, Cbb_Do_4, sender)
    End Sub
    Private Sub Cbb_Fr_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Fr_1.SelectedIndexChanged, Cbb_Fr_2.SelectedIndexChanged, Cbb_Fr_3.SelectedIndexChanged, Cbb_Fr_4.SelectedIndexChanged, Cbb_Fr_1.TextChanged, Cbb_Fr_2.TextChanged, Cbb_Fr_3.TextChanged, Cbb_Fr_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Friday, Cbb_Fr_1, Cbb_Fr_2, Cbb_Fr_3, Cbb_Fr_4, sender)
    End Sub
    Private Sub Cbb_Sa_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Sa_1.SelectedIndexChanged, Cbb_Sa_2.SelectedIndexChanged, Cbb_Sa_3.SelectedIndexChanged, Cbb_Sa_4.SelectedIndexChanged, Cbb_Sa_1.TextChanged, Cbb_Sa_2.TextChanged, Cbb_Sa_3.TextChanged, Cbb_Sa_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Saturday, Cbb_Sa_1, Cbb_Sa_2, Cbb_Sa_3, Cbb_Sa_4, sender)
    End Sub
    Private Sub Cbb_So_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_So_1.SelectedIndexChanged, Cbb_So_2.SelectedIndexChanged, Cbb_So_3.SelectedIndexChanged, Cbb_So_4.SelectedIndexChanged, Cbb_So_1.TextChanged, Cbb_So_2.TextChanged, Cbb_So_3.TextChanged, Cbb_So_4.TextChanged
        Call CheckTimeInput(Tb_Sum_Sunday, Cbb_So_1, Cbb_So_2, Cbb_So_3, Cbb_So_4, sender)
    End Sub
    Private Sub DateTimeInput_KW_ButtonCustomClick(sender As Object, e As EventArgs) Handles DateTimeInput_KW.ButtonCustomClick
        DateTimeInput_KW.Value = Now
    End Sub
    Private Sub DateTimeInput_KW_Click(sender As Object, e As EventArgs) Handles DateTimeInput_KW.Click
        Dim Booking As New BookingResult
        Booking = CheckBooking()
        If Not Booking.booked Then
            Btn_SaveClose.Enabled = False
            MessageBoxEx.Show(Me, Booking.BookedText, "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            DateTimeInput_KW.Text = ""
            DateTimeInput_KW.Focus()
        End If
        Call CheckChanged()

    End Sub
    Private Sub Cbb_HourDef_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_HourDef.SelectedIndexChanged
        Call CheckChanged()

    End Sub
    Private Sub Tb_Sum_WeekTotal_TextChanged(sender As Object, e As EventArgs) Handles Tb_Sum_WeekTotal.TextChanged
        Call CheckChanged()
    End Sub
    Private Function CheckBooking() As BookingResult
        Dim Returnval As New BookingResult
        Returnval.booked = True 'Frei
        dim rb As boolean= CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingDirectedHour", Helper.VarTypeEnu.Type_Boolean))

        If StillLoading OrElse Cbb_Employee.Text = "" OrElse Not rb Then
            Return Returnval
            Exit Function
        End If
        Dim query As String = ""
        Dim Personal As New clsloadlists.PersonalData
        Personal = CType(CType(Cbb_Employee.SelectedItem, ComboItem).Tag, clsloadlists.PersonalData)
        Dim employee As String = Personal.fullname

        Try
            Call FillHourList()
            Call fillTimeInputControls()

            For Each ctrl As Control In TimeInputControls
                Highlighter1.SetHighlightColor(ctrl, eHighlightColor.None)
            Next

            Using fedhcb1p As New clsDBconnect
                If fedhcb1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then

                    For Each dummy As SimpleHourList In DailyHourList
                        query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query = query & "`KW` LIKE ?KW? and "
                        query = query & "`employee_name` LIKE ?employee_name? and ("

                        If dummy.hour_v_from <> "00:00" And dummy.hour_v_to <> "00:00" Then
                            query = query & "(CAST(`" & dummy.field_v_from & "` AS TIME) > CAST(?mon_f_1? AS TIME) and CAST(`" & dummy.field_v_from & "` AS TIME) < CAST(?mon_t_1? AS TIME)) or "
                            query = query & "(CAST(`" & dummy.field_v_to & "` AS TIME) > CAST(?mon_f_1? AS TIME) and CAST(`" & dummy.field_v_to & "` AS TIME) < CAST(?mon_t_1? AS TIME)) or "
                            query = query & "(CAST(?mon_f_1? AS TIME) > CAST(`" & dummy.field_v_from & "` AS TIME) and CAST(?mon_f_1? AS TIME) < CAST(`" & dummy.field_v_to & "` AS TIME)) or "
                            query = query & "(CAST(?mon_t_1? AS TIME) > CAST(`" & dummy.field_v_from & "` AS TIME) and CAST(?mon_t_1? AS TIME) < CAST(`" & dummy.field_v_to & "` AS TIME)) "
                            query = query & "OR "
                            query = query & "(CAST(`" & dummy.field_n_from & "` AS TIME) > CAST(?mon_f_1? AS TIME) and CAST(`" & dummy.field_n_from & "` AS TIME) < CAST(?mon_t_1? AS TIME)) or "
                            query = query & "(CAST(`" & dummy.field_n_to & "` AS TIME) > CAST(?mon_f_1? AS TIME) and CAST(`" & dummy.field_n_to & "` AS TIME) < CAST(?mon_t_1? AS TIME)) or "
                            query = query & "(CAST(?mon_f_1? AS TIME) > CAST(`" & dummy.field_n_from & "` AS TIME) and CAST(?mon_f_1? AS TIME) < CAST(`" & dummy.field_n_to & "` AS TIME)) or "
                            query = query & "(CAST(?mon_t_1? AS TIME) > CAST(`" & dummy.field_n_from & "` AS TIME) and CAST(?mon_t_1? AS TIME) < CAST(`" & dummy.field_n_to & "` AS TIME)) "

                        End If

                        If dummy.hour_v_from <> "00:00" And dummy.hour_v_to <> "00:00" And dummy.hour_n_from <> "00:00" And dummy.hour_n_to <> "00:00" Then
                            query = query & "OR "
                        End If

                        If dummy.hour_n_from <> "00:00" And dummy.hour_n_to <> "00:00" Then
                            query = query & "(CAST(`" & dummy.field_v_from & "` AS TIME) > CAST(?mon_f_2? AS TIME) and CAST(`" & dummy.field_v_from & "` AS TIME) < CAST(?mon_t_2? AS TIME)) or "
                            query = query & "(CAST(`" & dummy.field_v_to & "` AS TIME) > CAST(?mon_f_2? AS TIME) and CAST(`" & dummy.field_v_to & "` AS TIME) < CAST(?mon_t_2? AS TIME)) or "
                            query = query & "(CAST(?mon_f_2? AS TIME) > CAST(`" & dummy.field_v_from & "` AS TIME) and CAST(?mon_f_2? AS TIME) < CAST(`" & dummy.field_v_to & "` AS TIME)) or "
                            query = query & "(CAST(?mon_t_2? AS TIME) > CAST(`" & dummy.field_v_from & "` AS TIME) and CAST(?mon_t_2? AS TIME) < CAST(`" & dummy.field_v_to & "` AS TIME)) "
                            query = query & "OR "
                            query = query & "(CAST(`" & dummy.field_n_from & "` AS TIME) > CAST(?mon_f_2? AS TIME) and CAST(`" & dummy.field_n_from & "` AS TIME) < CAST(?mon_t_2? AS TIME)) or "
                            query = query & "(CAST(`" & dummy.field_n_to & "` AS TIME) > CAST(?mon_f_2? AS TIME) and CAST(`" & dummy.field_n_to & "` AS TIME) < CAST(?mon_t_2? AS TIME)) or "
                            query = query & "(CAST(?mon_f_2? AS TIME) > CAST(`" & dummy.field_n_from & "` AS TIME) and CAST(?mon_f_2? AS TIME) < CAST(`" & dummy.field_n_to & "` AS TIME)) or "
                            query = query & "(CAST(?mon_t_2? AS TIME) > CAST(`" & dummy.field_n_from & "` AS TIME) and CAST(?mon_t_2? AS TIME) < CAST(`" & dummy.field_n_to & "` AS TIME)) "

                        End If

                        query = query & ") and "
                        query = query & "`id` != ?id? "
                        query = query & ";"
                        fedhcb1p.cmd.CommandText = query
                        fedhcb1p.cmd.Parameters.Clear()
                        fedhcb1p.cmd.Parameters.AddWithValue("?id?", OrderRegie.id)
                        fedhcb1p.cmd.Parameters.AddWithValue("?KW?", Tb_CalendarWeek.Text)
                        fedhcb1p.cmd.Parameters.AddWithValue("?employee_name?", employee)
                        fedhcb1p.cmd.Parameters.AddWithValue("?mon_f_1?", dummy.hour_v_from)
                        fedhcb1p.cmd.Parameters.AddWithValue("?mon_t_1?", dummy.hour_v_to)
                        fedhcb1p.cmd.Parameters.AddWithValue("?mon_f_2?", dummy.hour_n_from)
                        fedhcb1p.cmd.Parameters.AddWithValue("?mon_t_2?", dummy.hour_n_to)
                        'Debug.Print(clsHelperDB.ParameterQuery(fedhcb1p))

                        Dim field_v_from As String = ""
                        Dim field_v_to As String = ""
                        Dim field_n_from As String = ""
                        Dim field_n_to As String = ""
                        Dim BookedText1 As String = ""
                        Dim BookedText2 As String = ""
                        Dim OtherEmployeeName As String = ""
                        Dim OtherOrderId As Integer = 0

                        Using reader_fedhcb1p As MySqlDataReader = fedhcb1p.cmd.ExecuteReader
                            While reader_fedhcb1p.Read()
                                Application.DoEvents()
                                Highlighter1.SetHighlightColor(dummy.FormField_v_from, eHighlightColor.Red)
                                Highlighter1.SetHighlightColor(dummy.FormField_v_to, eHighlightColor.Red)
                                Highlighter1.SetHighlightColor(dummy.FormField_n_from, eHighlightColor.Red)
                                Highlighter1.SetHighlightColor(dummy.FormField_n_to, eHighlightColor.Red)

                                field_v_from = Helper_Convert.ConvertToString(reader_fedhcb1p(dummy.field_v_from), False, "")
                                field_v_to = Helper_Convert.ConvertToString(reader_fedhcb1p(dummy.field_v_to), False, "")
                                field_n_from = Helper_Convert.ConvertToString(reader_fedhcb1p(dummy.field_n_from), False, "")
                                field_n_to = Helper_Convert.ConvertToString(reader_fedhcb1p(dummy.field_n_to), False, "")

                                OtherOrderId = Helper_Convert.ConvertToInteger(reader_fedhcb1p("order_id"), 0)
                                OtherEmployeeName = Helper_Convert.ConvertToString(reader_fedhcb1p("employee_name"), False, "")

                                BookedText1 = Environment.NewLine & Environment.NewLine & "Bereits gebuchter Zeitraum: " & dummy.day & " von " & field_v_from & " bis " & field_v_to & " Uhr."
                                BookedText2 = Environment.NewLine & Environment.NewLine & "Bereits gebuchter Zeitraum: " & dummy.day & " von " & field_v_from & " bis " & field_v_to & " Uhr."
                                If BookedText1 = BookedText2 Then
                                    Returnval.BookedText = "Der Mitarbeiter " & OtherEmployeeName & " ist im Auftrag " & OtherOrderId.ToString & " für den eingegebenen Zeitraum schon gebucht." & BookedText1
                                Else
                                    Returnval.BookedText = "Der Mitarbeiter " & OtherEmployeeName & " ist im Auftrag " & OtherOrderId.ToString & " für den eingegebenen Zeitraum schon gebucht." & BookedText1 & BookedText2
                                End If
                                Returnval.booked = False 'Belegt
                                Exit While
                            End While
                        End Using
                    Next

                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return Returnval
    End Function
    Private Sub CheckChanged()
        Try
            If Not StillLoading Then
                _isChanged = True
                Dim errors As Integer = 0
                If DateTimeInput_KW.Text = "" Then
                    Highlighter1.SetHighlightColor(DateTimeInput_KW, eHighlightColor.Red)
                    LabelX2.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(DateTimeInput_KW, eHighlightColor.None)
                    LabelX2.ForeColor = Color.Black
                End If

                If Cbb_Employee.Text = "" Then
                    Highlighter1.SetHighlightColor(Cbb_Employee, eHighlightColor.Red)
                    LabelX1.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(Cbb_Employee, eHighlightColor.None)
                    LabelX1.ForeColor = Color.Black
                    dim ri As integer = Cbb_Employee.FindStringExact(Cbb_Employee.Text)
                    If ri >= 0 Then
                        Cbb_Employee.SelectedIndex = ri
                        Helper_Invoke.Invoke_LabelX_Symbol(LabelX1, "")
                        SuperTooltip1.SetSuperTooltip(LabelX1, Nothing)
                    Else
                        Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_Employee, OrderRegie.employee_name)
                        Helper_Invoke.Invoke_LabelX_Symbol(LabelX1, ChrW(&HE002), Color.Red, 0, eSymbolSet.Material)
                        Dim superTooltip As New SuperTooltipInfo()
                        superTooltip.HeaderText = "Mitarbeiter nicht gefunden"
                        superTooltip.BodyText = "Dieser Mitarbeiter befindet sich nicht (mehr) in der Liste!"
                        SuperTooltip1.SetSuperTooltip(LabelX1, superTooltip)
                    End If
                End If

                If Cbb_HourDef.Text = "" Then
                    Highlighter1.SetHighlightColor(Cbb_HourDef, eHighlightColor.Red)
                    LabelX4.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(Cbb_HourDef, eHighlightColor.None)
                    LabelX4.ForeColor = Color.Black
                End If

                If Tb_Sum_WeekTotal.Text = "00:00" Then
                    Highlighter1.SetHighlightColor(Gp_Weekdays, eHighlightColor.Red)
                    'Gp_Weekdays.ColorTable = ePanelColorTable.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(Gp_Weekdays, eHighlightColor.None)
                    'Gp_Weekdays.ColorTable = ePanelColorTable.Default
                End If

                If errors = 0 Then
                    Btn_SaveClose.Enabled = True
                Else
                    Btn_SaveClose.Enabled = False
                End If
            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_HourlyAddition_TextChanged(sender As Object, e As EventArgs) Handles Tb_HourlyAddition.TextChanged
        Call CheckChanged()
    End Sub
    Private Sub Tb_Comment_TextChanged(sender As Object, e As EventArgs) Handles Tb_Comment.TextChanged
        Call CheckChanged()
    End Sub
    Private Sub Tb_PercentAddition_TextChanged(sender As Object, e As EventArgs) Handles Tb_PercentAddition.TextChanged
        Call CheckChanged()
    End Sub
    Private Sub Tb_HourlyAddition_ValueChanged(sender As Object, e As EventArgs) Handles Tb_HourlyAddition.ValueChanged
        Call CheckChanged()
    End Sub
    Private Sub Tb_PercentAddition_ValueChanged(sender As Object, e As EventArgs) Handles Tb_PercentAddition.ValueChanged
        Call CheckChanged()
    End Sub

    Private Sub Btn_DelMon1_Click(sender As Object, e As EventArgs) Handles Btn_DelMon1.Click
        Cbb_Mo_1.Text = "00:00"
        Cbb_Mo_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelMon2_Click(sender As Object, e As EventArgs) Handles Btn_DelMon2.Click
        Cbb_Mo_3.Text = "00:00"
        Cbb_Mo_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelDi1_Click(sender As Object, e As EventArgs) Handles Btn_DelDi1.Click
        Cbb_Di_1.Text = "00:00"
        Cbb_Di_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelDi2_Click(sender As Object, e As EventArgs) Handles Btn_DelDi2.Click
        Cbb_Di_3.Text = "00:00"
        Cbb_Di_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelMi1_Click(sender As Object, e As EventArgs) Handles Btn_DelMi1.Click
        Cbb_Mi_1.Text = "00:00"
        Cbb_Mi_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelMi2_Click(sender As Object, e As EventArgs) Handles Btn_DelMi2.Click
        Cbb_Mi_3.Text = "00:00"
        Cbb_Mi_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelDo1_Click(sender As Object, e As EventArgs) Handles Btn_DelDo1.Click
        Cbb_Do_1.Text = "00:00"
        Cbb_Do_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelDo2_Click(sender As Object, e As EventArgs) Handles Btn_DelDo2.Click
        Cbb_Do_3.Text = "00:00"
        Cbb_Do_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelFr1_Click(sender As Object, e As EventArgs) Handles Btn_DelFr1.Click
        Cbb_Fr_1.Text = "00:00"
        Cbb_Fr_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelFr2_Click(sender As Object, e As EventArgs) Handles Btn_DelFr2.Click
        Cbb_Fr_3.Text = "00:00"
        Cbb_Fr_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelSa1_Click(sender As Object, e As EventArgs) Handles Btn_DelSa1.Click
        Cbb_Sa_1.Text = "00:00"
        Cbb_Sa_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelSa2_Click(sender As Object, e As EventArgs) Handles Btn_DelSa2.Click
        Cbb_Sa_3.Text = "00:00"
        Cbb_Sa_4.Text = "00:00"
    End Sub
    Private Sub Btn_DelSo1_Click(sender As Object, e As EventArgs) Handles Btn_DelSo1.Click
        Cbb_So_1.Text = "00:00"
        Cbb_So_2.Text = "00:00"
    End Sub
    Private Sub Btn_DelSo2_Click(sender As Object, e As EventArgs) Handles Btn_DelSo2.Click
        Cbb_So_3.Text = "00:00"
        Cbb_So_4.Text = "00:00"
    End Sub

End Class