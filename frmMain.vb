Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.Threading
Imports ADFScanner
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports log4net.Core
Imports MySql.Data.MySqlClient
Imports NotificationWindow
Imports PdfSharp.Drawing
Imports PdfSharp
Imports PdfSharp.Pdf
Imports WIA
Imports System.ComponentModel.Design
Imports System.Configuration
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography.X509Certificates
Imports System.Text.RegularExpressions
Imports DevComponents.AdvTree
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports Microsoft.Win32
Imports MSHTML
Imports nUpdate.Updating
Imports nUpdate.UI.WindowsForms
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMain
#Region "Declarations"
    Friend popupNotifier1 As New PopupNotifier
    Private ReportingListCache As New List(Of frmMDI_Reporting.ReportingListDef)
    'Private Test_best_nr As String = "9103725042"
    'Private _startStopwatch As Boolean
    'Private showLicensKeys As Boolean = False
    Private CreatingNewCustomer As Boolean = False
    Private CreatingNewEmployee As Boolean = False
    Private CreatingNewUser As Boolean = False
    Private DBCheckOk As Boolean = False
    Private DateCache As String = ""
    Private Emp_ImagePath As String = ""
    Private MA_ImagePath As String = ""
    Private StartUpDebug As Boolean = False
    Private StillLoading As Boolean = False
    Friend Shared Test_best_nr As String = "test*"
    Private TimeCache As String = ""
    'Private dlg_frmStartWait As New frmWait
    Private showLicensKeys As Boolean = True
    'Private Shared frmStartWait As New frmWait
    Private dlg_frmSplash As New frmSplash
    Private isDebugMode As Boolean = False

#End Region

    'Private Shared _isHandleCreated As Boolean
    'Friend Shared Property IsHandleCreated() As Boolean
    '    Get
    '        Return _isHandleCreated
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _isHandleCreated = value
    '    End Set
    'End Property
    Private _startStopwatch As Boolean
    Friend Property StartStopwatch() As Boolean
        Get
            Return _startStopwatch
        End Get
        Set(ByVal value As Boolean)
            If Not value Then
                swEV1.Stop()
                Do While ev1.IsAlive
                    Application.DoEvents()
                Loop
            Else
                swEV1.Start()
            End If
            _startStopwatch = value

        End Set
    End Property
    'Private Shared _closeWaitForm As Boolean
    'Friend Shared WriteOnly Property CloseWaitForm() As Boolean
    '    Set(ByVal value As Boolean)
    '        _closeWaitForm = value
    '        If _closeWaitForm Then
    '            Call Task_EndWait()
    '            _closeWaitForm = False
    '        End If
    '    End Set
    'End Property

#Region "Timer"
    Public WithEvents aTimer As New Timer(AddressOf TickTock, Nothing, 0, 250)
    Private ReadOnly swEV1 As New Stopwatch
    Private Shared ReadOnly swEV2 As New Stopwatch
    Private ReadOnly swEV3 As New Stopwatch
    Private ReadOnly swEV4 As New Stopwatch
    Private ReadOnly ev1Time As New TimeSpan(0, 0, 0, 0, 400)    ' Zeitanzeige aktualisieren
    Private Shared ev2Time As New TimeSpan(0, 0, 0, 0, 400)    ' Zeitanzeige aktualisieren
    Private ReadOnly ev3Time As New TimeSpan(0, 0, 0, 30, 0)     ' Alive
    Private ReadOnly ev4Time As New TimeSpan(0, 0, 0, 20, 0)     ' ConnectionCheck
    Private ev1 As New Thread(AddressOf event1)
    Private ev2 As New Thread(AddressOf event2)
    Private ev3 As New Thread(AddressOf event3)
    Private ev4 As New Thread(AddressOf event4)
    Private Sub TickTock(state As Object)
        Try
            If swEV1.Elapsed >= ev1Time Then
                If Not ev1.IsAlive Then
                    swEV1.Reset()
                    swEV1.Start()
                    ev1 = New Threading.Thread(AddressOf event1)
                    ev1.Name = "Timer ev1"
                    ev1.IsBackground = True
                    ev1.Start()
                End If
            End If
        Catch ex As Exception
            swEV1.Reset()
        End Try
        Try
            If swEV2.Elapsed >= ev2Time Then
                If Not ev2.IsAlive Then
                    swEV2.Reset()
                    swEV2.Start()
                    ev2 = New Threading.Thread(AddressOf event2)
                    ev2.Name = "Timer ev2"
                    ev2.IsBackground = True
                    ev2.Start()
                End If
            End If
        Catch ex As Exception
            swEV2.Reset()
        End Try
        Try
            If swEV3.Elapsed >= ev3Time Then
                If Not ev3.IsAlive Then
                    swEV3.Reset()
                    swEV3.Start()
                    ev3 = New Threading.Thread(AddressOf event3)
                    ev3.Name = "Timer ev3"
                    ev3.IsBackground = True
                    ev3.Start()
                End If
            End If
        Catch ex As Exception
            swEV3.Reset()
        End Try
        Try
            If swEV4.Elapsed >= ev4Time Then
                If Not ev4.IsAlive Then
                    swEV4.Reset()
                    swEV4.Start()
                    ev4 = New Threading.Thread(AddressOf event4)
                    ev4.Name = "Timer ev4"
                    ev4.IsBackground = True
                    ev4.Start()
                End If
            End If
        Catch ex As Exception
            swEV4.Reset()
        End Try

    End Sub
    Private Sub event1()
        If IsNothing(Thread.CurrentThread.Name) Then
            Thread.CurrentThread.Name = "Thread_frmMDI_Main_event1_" & CStr(Environment.CurrentManagedThreadId)
        End If
        Dim DateNow As String = Format(Now, "dd.MM.yyyy")
        Dim TimeNow As String = Format(Now, "HH:mm:ss")
        If DateCache <> DateNow Then
            DateCache = DateNow
            Helper_Invoke.Invoke_Bar_LabelItem_Text(Bar1, Lbl_Date, DateNow.ToString)
        End If
        If TimeCache <> TimeNow Then
            TimeCache = TimeNow
            Helper_Invoke.Invoke_Bar_LabelItem_Text(Bar1, Lbl_Time, TimeNow.ToString)
        End If
    End Sub
    Private Sub event2()
        Dim lbi As LabelItem = MainProgram.clsMain.LabelItemInfo
        lbi.Text = ""
        swEV2.Stop()
    End Sub
    Private Sub event3()
        Call clsCheckLicense.WriteAlive2Db("U9HNP-OAFU3-MHY66-7L8B6-8MVZ3")
    End Sub
    Private Sub event4()
        Call ConnectionCheck()
    End Sub
    Private Sub ConnectionCheck()

        Dim CheckResult As New Helper_CheckConnect.CheckResults
        Dim DbCredential As New Helper_CheckConnect.DbCredentials
        Dim DbRegFolder As String = ""
        Dim DbRegFolderDefName As String = ""
        Helper_CheckConnect.CheckInternet = True
        Helper_CheckConnect.CheckRegistry = True
        Helper_CheckConnect.CheckDb = True

        DbRegFolderDefName = "DBRegFolder_ProStruktura"
        DbRegFolder = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", DbRegFolderDefName), False, "")
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_User"), False, ""))
        DbCredential.user = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Password"), False, ""))
        DbCredential.pass = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Host"), False, ""))
        DbCredential.host = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Databasename"), False, ""))
        DbCredential.db = Helper_cCrypt.DecryptedString
        DbCredential.port = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_port"), 0)

        Call Helper_CheckConnect.DoCheck()
        CheckResult = Helper_CheckConnect.CheckResult
        If Not CheckResult.InetResult Then
            MessageBox.Show(CheckResult.InetMessage, CheckResult.InetMessageCaption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
            Call Helper_Logger.writelog(Level.Fatal, "Internetanbindung ist fehlgeschlagen." & CheckResult.InetMessage)
            'Application.Exit()
        End If
        If Not CheckResult.DbResult Then
            MessageBox.Show(CheckResult.DbMessage, CheckResult.DbMessageCaption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
            Call Helper_Logger.writelog(Level.Fatal, "Datenbankanbindung ist fehlgeschlagen." & CheckResult.DbMessage)
            'Application.Exit()
        End If
        If Not CheckResult.RegResult Then
            MessageBox.Show(CheckResult.RegMessage, CheckResult.RegMessageCaption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
            Call Helper_Logger.writelog(Level.Fatal, "Registry ist nicht lesbar." & CheckResult.RegMessage)
            'Application.Exit()
        End If

    End Sub
    Public Shared Sub WriteInfo(ByVal LabelItem As LabelItem, ByVal Text As String, ByVal Optional TimeOut As Integer = 0)
        Helper_Invoke.Invoke_LabelItem_Text(LabelItem, Text)
        If TimeOut > 0 Then
            ev2Time = New TimeSpan(0, 0, 0, TimeOut, 0)
            MainProgram.clsMain.LabelItemInfo = LabelItem
            swEV2.Start()
        End If
    End Sub

#End Region

    '   <STAThread>
#Region "Form"
    Friend Sub New()
        InitializeComponent()
        HelperLocal.CloseWaitForm = False
    End Sub
    'Private Shared Sub Task_StartWait(ByVal Optional ParentWindow As Form = Nothing)
    '    Using FormMain As New frmMain
    '        If HelperLocal.FormIsLoaded("frmStartWait") Then
    '            frmStartWait.Close()
    '        End If
    '        If IsNothing(ParentWindow) Then
    '            frmStartWait.DefParentForm = FormMain
    '        Else
    '            frmStartWait.DefParentForm = ParentWindow
    '        End If
    '        frmStartWait.StatusText = MainProgram.clsMain.FrmWaitText
    '        frmStartWait.ShowDialog()

    '    End Using

    'End Sub
    'Friend Shared Sub Task_EndWait()
    '    Using FormMain As New frmMain
    '        If frmStartWait.InvokeRequired Then
    '            frmStartWait.BeginInvoke(New Action(Sub()
    '                                                    frmStartWait.Close()
    '                                                End Sub))
    '        Else
    '            frmStartWait.Close()
    '        End If
    '        FormMain.Activate()
    '    End Using
    'End Sub

    Private Sub frmMDI_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddHandler MainProgram.clsMain.LoggedOnUserChanged, AddressOf UserLoggedOnOff
        Try
            Dim ResultFileAccessRights As New HelperLocal.ResultFileAccessRights
            ResultFileAccessRights = HelperLocal.CheckFileAccessRights(True)
            If Not ResultFileAccessRights.AccessRightsShort = HelperLocal.FileAccessRights.RW_access Then
                Dim CurrentUser As String = WindowsIdentity.GetCurrent().Name
                Select Case MessageBoxEx.Show("Das Programm hat keine Schreibberechtigung im Programmverzeichnis." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Bitte informieren Sie umgehend Ihren Administrator." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Der Benutzer " & CurrentUser & " hat folgende Rechte:" & Environment.NewLine & Environment.NewLine & ResultFileAccessRights.AccessRightsLong & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "!! ACHTUNG !! - Bei Programmfortsetzung drohen vermehrte Programmabstürze" & Environment.NewLine &
                                        "und/oder Datenveränderungen bis hin zum vollständigen Datenverlust." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Soll die Programmausführung dennoch auf eigene Gefahr fortgesetzt werden?",
                                        "Fehlende Dateiberechtigung",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Error,
                                        MessageBoxDefaultButton.Button2)
                    Case DialogResult.No
                        Call TerminateProgram(Me, "ungenügende Datei-Berechtigungen")
                End Select
            End If

            Dim ResultRegistryAccessRights As HelperLocal.ResultRegistryAccessRights
            ResultRegistryAccessRights = HelperLocal.CheckRegistryAccessRights(MainProgram.clsMain.RegistryPath, True)
            If Not ResultRegistryAccessRights.Rights = RegistryRights.FullControl OrElse
               Not (ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.ReadKey) AndAlso
                ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.WriteKey)) Then
                Select Case MessageBoxEx.Show("Das Programm hat keine ausreichende Berechtigung in der Registry." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Bitte informieren Sie umgehend Ihren Administrator." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Der Benutzer " & ResultRegistryAccessRights.User & " hat folgende Rechte:" &
                                        Environment.NewLine & Environment.NewLine &
                                        "FullControl: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.FullControl).ToString & Environment.NewLine &
                                        "CreateSubKey: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.CreateSubKey).ToString & Environment.NewLine &
                                        "Delete: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.Delete).ToString & Environment.NewLine &
                                        "EnumerateSubKeys: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.EnumerateSubKeys).ToString & Environment.NewLine &
                                        "QueryValues: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.QueryValues).ToString & Environment.NewLine &
                                        "ReadKey: " & ResultRegistryAccessRights.Rights.HasFlag(RegistryRights.ReadKey).ToString & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "!! ACHTUNG !! - Bei Programmfortsetzung drohen vermehrte Programmabstürze" & Environment.NewLine &
                                        "und/oder Datenveränderungen bis hin zum vollständigen Datenverlust." & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "" & Environment.NewLine &
                                        "Soll die Programmausführung dennoch auf eigene Gefahr fortgesetzt werden?",
                                        "Fehlende Berechtigung in der Registry",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Error,
                                        MessageBoxDefaultButton.Button2)
                    Case DialogResult.No
                        Call TerminateProgram(Me, "ungenügende Registry-Berechtigungen")
                End Select

            End If


            Me.Cursor = Cursors.AppStarting
            dlg_frmSplash.ReflectionImage1.Image = Nothing
            dlg_frmSplash.Show()
            Call HelperLocal.WriteInfoSplitter("Programm wird gestartet.", 1)
            dlg_frmSplash.InfoText = "Programm wird gestartet."
            Call Helper_Logger.writelog(Level.Info, "Programm wird gestartet.")
            clsCheckLicense.HardwareId = clsComputerInfo.Get_HWID

            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, 900, 605)

            Me.Show()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmMain_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
#Region "Settings lesen"
            'RegistryHiveValue = RegistryHive.CurrentUser
            dlg_frmSplash.InfoText = "Einstellungen lesen..."

#End Region
#Region "Temp-Directory leeren"
            dlg_frmSplash.InfoText = "Temp-Verzeichnis aufräumen."
            Call Helper_Logger.writelog(Level.Info, "Temp-Verzeichnis aufräumen.")
            Application.DoEvents()
            Dim TempPath As String = HelperLocal.GetTempPath
            For Each deleteFile as string In Directory.GetFiles(TempPath, "*.pdf", SearchOption.TopDirectoryOnly)
                Try
                    File.Delete(deleteFile)
                Catch
                End Try
            Next
            For Each deleteFile as string In Directory.GetFiles(TempPath, "*.jpg", SearchOption.TopDirectoryOnly)
                Try
                    File.Delete(deleteFile)
                Catch
                End Try
            Next
#End Region
#Region "Companydaten lesen"
            dlg_frmSplash.InfoText = "Firmendaten laden."
            Call Helper_Logger.writelog(Level.Info, "Firmendaten laden.")
            Application.DoEvents()
            Call LoadCompanyData()
            Using FormChangePassword As New frmChangePassword
                dlg_frmSplash.CompanyLogo = formChangePassword.CompanyInfo.CompanyLogo
            End Using
#End Region

#Region "Lizensierung"
            dlg_frmSplash.InfoText = "Lizensierung prüfen."
            Call Helper_Logger.writelog(Level.Info, "Lizensierung prüfen.")
            Application.DoEvents()
            Dim lickey As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", "_MainProgram"), False, "")
            Dim IsLizenzValid As clsCheckLicense.LicenseCheckDef = clsCheckLicense.checkLicense(lickey)
            If Not IsLizenzValid.Result Then
                Me.dlg_frmSplash.Close()
                Dim MessageText As String = ""
                If IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.expired Then
                    MessageText = "Die Lizenz für das Programm ist abgelaufen." & Environment.NewLine & "Bitte erwerben Sie eine Verlängerung Ihrer Lizenz."
                ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.grace Then
                    MessageText = "Die Lizenz für das Programm ist abgelaufen." & Environment.NewLine & "Sie können das Programm heute aus Kulanz noch verwenden." & Environment.NewLine & Environment.NewLine & "Bitte erwerben Sie eine Verlängerung Ihrer Lizenz."
                ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.locked Then
                    MessageText = "Die Lizenz für das Programm wurde gesperrt." & Environment.NewLine & "Bitte wenden Sie sich an den Verkäufer Ihrer Lizenz."
                ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.overflow Then
                    MessageText = "Sie verwenden mehr Lizenzen als erworben wurden." & Environment.NewLine & "Bitte wenden Sie sich an den Verkäufer Ihrer Lizenz und erwerben Sie zusätzliche Lizenzen."
                ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.valid Then
                    MessageText = ""
                End If
                MessageBoxEx.Show(String.Concat("Es ist ein Problem mit der Programmlizenz aufgetreten." & Environment.NewLine & "" & Environment.NewLine & "", MessageText), "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                frmmain.TerminateProgram(Me, "ungültige Lizenz")
            Else
                LblI_LicFor.Text = IsLizenzValid.CustomerName
                LblI_LicQuantity.Text = "(" & IsLizenzValid.LicenseData.lic_quantity.ToString & " Lizenzen)"
                LblI_ValidTo.Text = IsLizenzValid.LicenseData.lic_valid_to.ToString("dd.MM.yyyy")
                Dim dd As Date = DateAdd(DateInterval.Day, IsLizenzValid.LicenseData.lic_grace_days, IsLizenzValid.LicenseData.lic_valid_to)
                If dd <= Now Then
                    LblI_ValidToText.BackColor = Color.OrangeRed
                    LblI_ValidTo.BackColor = Color.OrangeRed
                End If
            End If
            Call clsCheckLicense.WriteAlive2Db(lickey)

            Dim ModulesList As New List(Of clsCheckLicense.LicenseModuleDef)
            Dim NewModule As New clsCheckLicense.LicenseModuleDef
            NewModule.ModulName = "Hauptprogramm"
            NewModule.Component = "_MainProgram"
            NewModule.Control1 = BtnI_CreateRelease
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Export_DLD"
            NewModule.Component = "DLD_Export"
            NewModule.Control1 = BtnI_DldExport
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Export_PDF"
            NewModule.Component = "PDF_Export"
            NewModule.Control1 = BtnI_PdfExport
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Auswertung"
            NewModule.Component = "Auswertung"
            NewModule.Control1 = BtnI_Reporting
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            'NewModule.ModulName = "OrderAttachments"
            'NewModule.Component = "OrderAttachments"
            'NewModule.Control1 = frmEditOrder.Tlp_OrderAttachement
            'NewModule.Control2 = Nothing
            'ModulesList.Add(NewModule)

            NewModule.ModulName = "Freigabe"
            NewModule.Component = "Freigabe"
            NewModule.Control1 = BtnI_CreateRelease
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Abnahme"
            NewModule.Component = "Abnahme"
            NewModule.Control1 = BtnI_CreateApproval
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Abbau"
            NewModule.Component = "Abbau"
            NewModule.Control1 = BtnI_CreateDismounting
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            NewModule.ModulName = "Auftrag-PDF"
            NewModule.Component = "Auftrag-PDF"
            NewModule.Control1 = BtnI_Order_Pdf
            NewModule.Control2 = Nothing
            ModulesList.Add(NewModule)

            clsCheckLicense.LicenseComponentsList = ModulesList
            Call clsCheckLicense.ActivateControlsByLicense(Me)


#End Region

#Region "Updateprüfung"
            dlg_frmSplash.TopMost = False
            dlg_frmSplash.InfoText = "Auf Aktualisierung prüfen..."
            Call Helper_Logger.writelog(Level.Info, "Auf Aktualisierung prüfen...")
            Application.DoEvents()
            Call CheckUpdate()

#End Region

#Region "Listen laden"
            dlg_frmSplash.InfoText = "Listen laden."
            Call Helper_Logger.writelog(Level.Info, "Listen laden.")
            Application.DoEvents()
            Dim CustomerLst As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
            Dim OfficeLst As New List(Of TimeShare_SearchOrders.SearchOrders.OfficeData)
            Dim UserGroupsLst As New List(Of clsLoadLists.UserGroupsData)
            Dim OrderLst As New List(Of TimeShare_SearchOrders.SearchOrders.OrderData)
            Dim mailPlaceholderLst As New List(Of clsLoadLists.MailPlaceholder)
            Dim PersonalLst As New List(Of clsLoadLists.PersonalData)
            Dim PersonalGroupLst As New List(Of clsLoadLists.PersonalGroupDef)
            Dim UserLst As New List(Of clsLoadLists.UserData)
            Dim MaterialLst As New List(Of clsLoadLists.MaterialListDef)
            Dim MaterialGroupLst As New List(Of clsLoadLists.MaterialGroupListDef)
            Dim EmploymentLst As New List(Of clsLoadLists.EmploymentDef)
            Dim CountryLst As New List(Of clsLoadLists.CountryListDef)
            CustomerLst = clsLoadLists.CustomerList(False)
            OfficeLst = clsLoadLists.OfficeList(False)
            UserGroupsLst = clsLoadLists.UserGroupsList(False)
            OrderLst = clsLoadLists.OrderList(False)
            mailPlaceholderLst = clsLoadLists.MailPlaceholderList(False)
            PersonalLst = clsLoadLists.PersonalList(False)
            PersonalGroupLst = clsLoadLists.PersonalGroupList(False)
            UserLst = clsLoadLists.UserList(False)
            MaterialLst = clsLoadLists.MaterialList(False)
            MaterialGroupLst = clsLoadLists.MaterialGroupList(False)
            EmploymentLst = clsLoadLists.EmploymentList(False)
            CountryLst = clsLoadLists.CountryList(False)

            Do While clsLoadLists.Thread_LoadCustomerList.IsAlive OrElse
                     clsLoadLists.Thread_LoadOfficeList.IsAlive OrElse
                     clsLoadLists.Thread_LoadUserGroupsList.IsAlive OrElse
                     clsLoadLists.Thread_LoadOrderList.IsAlive OrElse
                     clsLoadLists.Thread_LoadMailPlaceholderList.IsAlive OrElse
                     clsLoadLists.Thread_LoadPersonalList.IsAlive OrElse
                     clsLoadLists.Thread_LoadPersonalGroupList.IsAlive OrElse
                     clsLoadLists.Thread_LoadUserList.IsAlive OrElse
                     clsLoadLists.Thread_LoadMaterialList.IsAlive OrElse
                     clsLoadLists.Thread_LoadMaterialGroupList.IsAlive OrElse
                     clsLoadLists.Thread_LoadEmploymentList.IsAlive OrElse
                     clsLoadLists.Thread_LoadCountryList.IsAlive
                Dim RunningThreads As Integer = 0
                If clsLoadLists.Thread_LoadCustomerList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadOfficeList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadUserGroupsList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadOrderList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadMailPlaceholderList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadPersonalList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadPersonalGroupList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadUserList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadMaterialList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadMaterialGroupList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadEmploymentList.IsAlive Then RunningThreads = RunningThreads + 1
                If clsLoadLists.Thread_LoadCountryList.IsAlive Then RunningThreads = RunningThreads + 1
                If RunningThreads = 1 Then
                    dlg_frmSplash.InfoText = "Es wird noch " & RunningThreads.ToString & " Liste geladen."
                Else
                    dlg_frmSplash.InfoText = "Es werden noch " & RunningThreads.ToString & " Listen geladen."
                End If
                Application.DoEvents()
            Loop
            dlg_frmSplash.InfoText = ""

            'Stop

#End Region

#Region "Oberfläche einrichten"
            dlg_frmSplash.InfoText = "Programmoberfläche einrichten."
            Call Helper_Logger.writelog(Level.Info, "Programmoberfläche einrichten.")
            Application.DoEvents()
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, 900, 605)
            MainProgram.clsMain.MainTitle = "ProStruktura Version: " & String.Format("{0}" & " (" & Helper.GetArchitecture() & ")", My.Application.Info.Version.ToString)
            MainProgram.clsMain.MainWindowTitle = MainProgram.clsMain.MainTitle & " (DB: " & clsDBconnectLocal.DBRegFolder_ProStruktura.Replace("prost_", "") & ")"
            Me.Text = MainProgram.clsMain.MainWindowTitle


            Dim style As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style"), False, "")
            If style <> "" Then
                StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
            End If
            Dim ColorTint As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint"), 0)
            If Not IsNothing(ColorTint) Then
                StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
            End If
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Call Helper.SetCtrlBackground(Me, GetType(Line))

#If DEBUG Then
            isDebugMode = True
#End If
            If Helper.IsIDE() Then
                Call Helper_Logger.writelog(Level.Info, "Application läuft in der IDE.")
                Btn_Test.Visible = True
            ElseIf Environment.MachineName.ToUpper.Contains("GSEGI02S") Then
                Call Helper_Logger.writelog(Level.Info, "Application läuft als Anwendung auf dem " & Environment.MachineName.ToUpper & " (Testsystem).")
                Btn_Test.Visible = True
            Else
                Call Helper_Logger.writelog(Level.Info, "Application läuft als Anwendung.")
                Btn_Test.Visible = False
            End If

            Me.Cursor = Cursors.Default
#End Region

#Region "Anmelden"
            dlg_frmSplash.InfoText = "Benutzeranmeldung starten."
            Call HelperLocal.WriteInfoSplitter("Benutzeranmeldung starten.", 10)
            Call Helper_Logger.writelog(Level.Info, "Benutzeranmeldung starten.")
            Application.DoEvents()

            Using dlg_frmLogin As New frmLogin
                dlg_frmLogin.ShowDialog(Me)
            End Using
            If Not MainProgram.clsMain.LoggedIn Then
                Call TerminateProgram(Me, "ungültige Benutzeranmeldung")
            Else
            End If

#End Region

#Region "StartStopwatches"
            swEV3.Start()
            swEV4.Start()

#End Region

            dlg_frmSplash.InfoText = ""
            dlg_frmSplash.Close()

            StartStopwatch = True
            MainProgram.clsMain.StartupComplete = True

#Region "PopupNotifier"
            popupNotifier1.BodyColor = System.Drawing.SystemColors.GradientActiveCaption
            popupNotifier1.BorderColor = System.Drawing.Color.Aqua
            popupNotifier1.ButtonBorderColor = System.Drawing.Color.FromArgb(CInt(CByte(192)), CInt(CByte(255)), CInt(CByte(255)))
            popupNotifier1.ContentFont = New System.Drawing.Font("Tahoma", 8.0F)
            popupNotifier1.ContentPadding = New System.Windows.Forms.Padding(0, 20, 20, 0)
            popupNotifier1.ContentText = Nothing
            popupNotifier1.GradientPower = 300
            popupNotifier1.HeaderColor = System.Drawing.Color.SteelBlue
            popupNotifier1.HeaderFont = New System.Drawing.Font("Bookman Old Style", 9.75F, (((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, (CByte((0))))
            popupNotifier1.HeaderHeight = 20
            popupNotifier1.HeaderPadding = New System.Windows.Forms.Padding(0)
            popupNotifier1.HeaderText = "ProStruktura"
            popupNotifier1.ImagePadding = New System.Windows.Forms.Padding(10, 13, 0, 0)
            popupNotifier1.ImageSize = New System.Drawing.Size(30, 30)
            popupNotifier1.OptionsMenu = Nothing
            popupNotifier1.Scroll = True
            popupNotifier1.ShowCloseButton = True
            popupNotifier1.Size = New System.Drawing.Size(220, 75)
            popupNotifier1.TitleColor = System.Drawing.Color.Black
            popupNotifier1.TitleFont = New System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, (CByte((0))))
            popupNotifier1.TitlePadding = New System.Windows.Forms.Padding(0, 2, 0, 0)
            popupNotifier1.ShowOptionsButton = False
            popupNotifier1.ShowGripText = True
            popupNotifier1.AnimationDuration = 1000
            popupNotifier1.AnimationInterval = 1
            popupNotifier1.Delay = 50000

#End Region



            Call HelperLocal.WriteInfoSplitter("Programm wurde vollständig gestartet.", 10)
            Call Helper_Logger.writelog(Level.Info, "Programm wurde vollständig gestartet.")
            Me.Cursor = Cursors.Default


            'If Helper.IsIDE() Then
            '    Dim dlg_frmMDI_Main As New frmMDI_Main
            '    dlg_frmMDI_Main.Show()

            'End If


            Dim dlg_frmMDI_Start As New frmMDI_Start()
            dlg_frmMDI_Start.MdiParent = Me
            dlg_frmMDI_Start.Show()
            '################################################


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Helper_Invoke.Invoke_LabelItem_Text(Lbl_Info, "")
    End Sub

    Private Sub frmMDI_Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
    End Sub
    Private Sub CheckUpdate()
        Dim Search4Update As Object = helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Search4Updates", Helper.VarTypeEnu.Type_Boolean, True)
        Dim UpdateIncludesBeta As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesBetaUpdates", Helper.VarTypeEnu.Type_Boolean, True))
        Dim UpdateIncludesAlpha As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesAlphaUpdates", Helper.VarTypeEnu.Type_Boolean, True))
        Dim succededArgument As New UpdateArgument("update_success", UpdateArgumentExecutionOptions.OnlyOnSucceeded)
        Dim failedArgument As New UpdateArgument("update_failed", UpdateArgumentExecutionOptions.OnlyOnFaulted)
        Dim ini As New IniFile
        Try
            If Not Helper.IsIDE() Then

                If File.Exists(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini") Then
                    ini.Load(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
                    Dim StartFlag As String = ini.GetKeyValue("Startup", "alpha").Trim.ToUpper
                    If StartFlag = UCase("yes") Then
                        UpdateIncludesAlpha = True
                    ElseIf StartFlag = UCase("no") Then
                        UpdateIncludesAlpha = False
                    End If

                    StartFlag = ini.GetKeyValue("Startup", "beta").Trim.ToUpper
                    If StartFlag = UCase("yes") Then
                        UpdateIncludesBeta = True
                    ElseIf StartFlag = UCase("no") Then
                        UpdateIncludesBeta = False
                    End If
                End If


                If IsNothing(Search4Update) OrElse CBool(Search4Update) Then
                    Dim manager As New UpdateManager(New Uri("https://nupdater.bayernreich.de/ProStruktura/updates.json"), "<RSAKeyValue><Modulus>qHK5S/83sCrmmZySDjoJ/OYnJMV0ymgfDfHPHoW2NIkCanclZSgGNgy8nhjEEV6sXbs9MQS2DfRQvz+Zvo8yxQvWrlaxWNXIth+dzaVziiwW9oYhxbL3yIvcByJ2FKUwd6yps4HS+pTEkcsU4HlIrbXQLEdnpgYeyjXQ/2h+/rFELF1CMOGMjAfdssJTBMD8kJxtWDI0iyL5QsKn9i/6Kokv26rMVfPx2eREBEKM2sIl+cQ0q0ajRlygTgQSJl91UPmt3wjzSNYc+VYTfCXpPFipBkDL07JRNYPg57wkdxTB6Z3VzB7PQzmsyKJ9aTs9YdTkyRqvjscz6H1ICUlc70e5b3wJi4OB1ONqisIFnZM9QytwR5aRcEXahp2VP4NCbYHPHiGj5OQ5TtCdki+BaL9XqGS8/c3Zd+wLHjXJmho7As61w3H/+cAcS9A+vQ/vZvMsyWuJmgKka1lZZpLTuwIun7b+SK4Kls5D1ASqIa+RfvoXkTGkzVNwCzQdS1SPIObwtU9Ply3IJulg1efytl05/637qxHyYsf/67z34tmedccjS0KmKiubGxGp+1R6MH/rghvNGxDub5ZvCjUohQBmlxGMySj4cSb699HmDf0Y4sxK83p3KwpZYKckjrFpfoL/JGG4EXT8QbHHiA0Pe4BByzOeDsU5Tr6y2m12kZ6eRqzjVbK24DHSwiIsV4YGGfwuBsIrRPGUdrXeQuvXnN/R/KH9L8aPdfOCJ87rV+NWX9YB0622vyeWRQBbqn2ZRzaobz/ya7TfvXlsYWXwwJlngR7XsZ6ikyv7ZEiBIrYwWBO/mcLiQHe668iNKS4AhtsFm0SSnf7Tqgbb1E6nVtte+sqQZkrEh4m6n4Rgq82SIu6fsqNp3qwcxo4+QSmpI5K5L2Nz6hMOWwKLkS0fb45bgySCLnwFhC59MI0Sff/3RerNqf8TS3t7IYAM3TcrQsRR8W1vYOisgEpVb0kDNO4zi8vhJD+fV763U/75Km16pM+8G6I1mUPFJmSSO+FhvnYuLHbHl7vQZilRvao706NZFQGiOZ45/q54PaQD3b56aN3HJlMtMQOskhqIvfsNLZfh9HDenY4ZHhibyfn3GmHEWDu9EZiFm8IAJHLPiAKoJV85nVgtz1ZeCJvStHEZdGOy12xMwlXKijWwGF7mR10HSuJkP0YKIBmkSxtNUNsN7yEP0+p/p64fvojutY3qFF7uk8GsPkHHdszFI6Thi3z2AV88ED0pVUMiSzaf/nF9oGCWqwtTHe5DwL+aCDRAM095NCz7Oc7esPhobyQ8DgYwNP1s3eAn9CUGHkAR9ws+s06h1rfGndrGY0vaHSgSddrqCR9KBI8pw0wZsrOfwQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>", New CultureInfo("en"))
                    manager.Arguments.Add(succededArgument)
                    manager.Arguments.Add(failedArgument)
                    If UpdateIncludesAlpha Then
                        manager.IncludeAlpha = True
                    Else
                        manager.IncludeAlpha = False
                    End If
                    If UpdateIncludesBeta Then
                        manager.IncludeBeta = True
                    Else
                        manager.IncludeBeta = False
                    End If
                    Dim updaterUI As New UpdaterUI(manager, SynchronizationContext.Current)
                    updaterUI.UseHiddenSearch = True
                    updaterUI.ShowUserInterface()
                End If
                'rb = Check4Update(InvokeFrom.Main, False)
            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    'Public Sub Label_StartWait(ByVal StatusText As String)
    '    Application.DoEvents()
    '    If dlg_frmStartWait.InvokeRequired Then
    '        dlg_frmStartWait.BeginInvoke(Sub()
    '                                         dlg_frmStartWait.StatusText = StatusText
    '                                     End Sub)
    '    Else
    '        dlg_frmStartWait.StatusText = StatusText
    '    End If

    'End Sub
    Public Shared Sub TerminateProgram(ByVal FormMain As Form, ByVal Optional reason As String = "Automatisches Programmende")
        Call Helper_Logger.writelog(Level.Info, "Application " & Application.ProductName & " wird beendet." & Environment.NewLine & "Begründung: " & reason)
        Call Helper_Logger.writelog(Level.Info, "Hintergrundthreads werden beendet.")
        Call HelperLocal.WriteInfoSplitter("Programm wird geschlossen - Hintergrundthreads werden beendet.", 0)
        Do
            If FormMain.MdiChildren.Length > 0 Then
                Helper_Logger.writelog(Level.Notice, String.Concat("Programmende ==> Das MdiChild ", FormMain.MdiChildren(0).Name, " wird geschlossen."), Nothing)
                FormMain.MdiChildren(0).Close()
            Else
                Exit Do
            End If

        Loop
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, FormMain, True, True, True, True)
        Dim lickey As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", "_MainProgram"), False, "")
        Call clsCheckLicense.DeleteAliveFromDb(lickey)
        Call Helper_Logger.writelog(Level.Info, "goodbye...")
        Call HelperLocal.WriteInfoSplitter("goodbye...", 0)
        Environment.Exit(0)
        'End
    End Sub
    Private Sub BtnI_Info_Click(sender As Object, e As EventArgs) Handles BtnI_Info.Click
        Try
            Using dlg_frmAbout As New frmAbout
                Using FormChangePassword As new frmChangePassword
                dlg_frmAbout.ReflectionImage1.Image = formChangePassword.CompanyInfo.CompanyLogo
                dlg_frmAbout.InfoTextFile = Application.StartupPath & "\Release History.txt"
                dlg_frmAbout.ShowDialog(Me)
            End Using
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
#End Region

    Public Sub BtnI_Settings_Click(sender As Object, e As EventArgs) Handles BtnI_File_Settings.Click, BtnI_Mnu_Settings.Click
        Dim Form2Open As New frmMDI_Settings()
        Dim FrmWaitText As String = "Einstellungen öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private  Sub BtnI_Home_Click(sender As Object, e As EventArgs) Handles BtnI_Home.Click
        Dim Form2Open As New frmMDI_Start()
        Dim FrmWaitText As String = ""
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
        'Using FormMain As New frmMain
        '    For Each child As Form In FormMain.MdiChildren
        '        child.Close()
        '        child.Dispose()
        '    Next
        'End Using
    End Sub

#Region "Buttons Order"
    Private Sub BtnI_CreateOrder_Click(sender As Object, e As EventArgs) Handles BtnI_CreateOrder.Click
        Dim Form2Open As New frmMDI_Order()
        Dim FrmWaitText As String = "Auftrag erfassen/bearbeiten öffnen"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Sub BtnI_XLSX_Export_Click(sender As Object, e As EventArgs) Handles BtnI_XLSX_Export.Click
        Dim Form2Open As New frmMDI_Export_XLSX()
        Dim FrmWaitText As String = "XLSX-Abrechnung öffnen"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Sub BtnI_DldExport_Click(sender As Object, e As EventArgs) Handles BtnI_DldExport.Click
        Dim Form2Open As New frmMDI_Export_DLD()
        Dim FrmWaitText As String = "StartWaitThread"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)

    End Sub
    Private Sub BtnI_CreateRelease_Click(sender As Object, e As EventArgs) Handles BtnI_CreateRelease.Click
        Dim Form2Open As New frmMDI_Release()
        Dim FrmWaitText As String = "Mitarbeiterverwaltung öffnen"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)

    End Sub
    Private Sub BtnI_CreateApproval_Click(sender As Object, e As EventArgs) Handles BtnI_CreateApproval.Click
        Dim Form2Open As New frmMDI_Approval()
        Dim FrmWaitText As String = "Mitarbeiterverwaltung öffnen"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)

    End Sub
    Private Sub BtnI_CreateDismounting_Click(sender As Object, e As EventArgs) Handles BtnI_CreateDismounting.Click
        Dim Form2Open As New frmMDI_Dismounting()
        Dim FrmWaitText As String = "Mitarbeiterverwaltung öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub

#End Region

#Region "Buttons Exporte"
    Private Sub BtnI_PdfExport_Click(sender As Object, e As EventArgs) Handles BtnI_PdfExport.Click
        Dim Form2Open As New frmMDI_Export_PDF()
        Dim FrmWaitText As String = "PDF-Export öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Sub BtnI_Order_Pdf_Click(sender As Object, e As EventArgs) Handles BtnI_Order_Pdf.Click
        Dim Form2Open As New frmMDI_OrderPDF()
        Dim FrmWaitText As String = ""
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
            'For Each child As Form In Me.MdiChildren
            '    child.Close()
            '    child.Dispose()
            'Next
    End Sub
    Private  Sub BtnI_OrderDocuments_Click(sender As Object, e As EventArgs) Handles BtnI_OrderDocuments.Click
        Dim Form2Open As New frmMDI_OrderDocuments()
        Dim FrmWaitText As String = ""
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
            'For Each child As Form In Me.MdiChildren
            '    child.Close()
            '    child.Dispose()
            'Next
    End Sub

#End Region

#Region "Buttons Reporting"
    Private  Sub BtnI_Reporting_Click(sender As Object, e As EventArgs) Handles BtnI_Reporting.Click
        Dim Form2Open As New frmMDI_Reporting()
        Dim FrmWaitText As String = "Auswertung öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub

#End Region

#Region "Buttons CompanyData"
    Private  Sub BtnI_CompanyDaten_Click(sender As Object, e As EventArgs) Handles BtnI_CompanyDaten.Click
        Dim Form2Open As New frmMDI_CompanyData()
        Dim FrmWaitText As String = "Firmendaten öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private  Sub BtnI_ManageUser_Click(sender As Object, e As EventArgs) Handles BtnI_ManageUser.Click
        Dim Form2Open As New frmMDI_User()
        Dim FrmWaitText As String = "Benutzerverwaltung öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Shared Sub BtnI_ChangePassword_Click(sender As Object, e As EventArgs) Handles BtnI_ChangePassword.Click
        Try
            Using FormMain As New frmMain
                If String.IsNullOrEmpty(MainProgram.clsMain.LoggedOnUser.username) Then
                    Exit Sub
                End If
                Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_ChangePassword, False)

                Using dlg_frmChangePassword As New frmChangePassword
                    dlg_frmChangePassword.ShowDialog(FormMain)
                End Using

            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub BtnI_Mnu_NewLogin_Click(sender As Object, e As EventArgs) Handles BtnI_Mnu_NewLogin.Click
        Try
            MainProgram.clsMain.LoggedOnUser = Nothing
            Helper_Invoke.Invoke_ButtonItem_Enabled(BtnI_Mnu_NewLogin, False)

            Using dlg_frmLogin As New frmLogin
                dlg_frmLogin.UseRemembered = False
                dlg_frmLogin.ShowDialog(Me)
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

#End Region

#Region "Buttons Manage"
    Private Sub BtnI_ManageCustomer_Click(sender As Object, e As EventArgs) Handles BtnI_ManageCustomer.Click
        Dim Form2Open As New frmMDI_Customer()
        Dim FrmWaitText As String = "Kundenverwaltung öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Sub BtnI_ManageEmployee_Click(sender As Object, e As EventArgs) Handles BtnI_ManageEmployee.Click
        Dim Form2Open As New frmMDI_Employees()
        Dim FrmWaitText As String = "Mitarbeiterverwaltung öffnen"
                Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, False)
    End Sub
    Private Sub BtnI_ManageMaterial_Click(sender As Object, e As EventArgs) Handles BtnI_ManageMaterial.Click
        Dim Form2Open As New frmAdminMaterial()
        Dim FrmWaitText As String = "Materialverwaltung öffnen"
        Call HelperLocal.OpenMdiForm(CType(sender, ButtonItem), Me, Form2Open, FrmWaitText, True)
    End Sub

#End Region

    Friend Shared Sub LoadCompanyData()
        Dim query_fmlcd1p As String = ""
        Dim CName As String = ""
        dim cpInfo As new frmSalesConfirmation.CompanyInfoDef
        Try
            Dim Setting As New HelperLocal.ReadSettingReturn
            Setting = HelperLocal.ReadSettingsFromDB(HelperLocal.ReadWriteSettingFor.all, "CompanyName", "", clsDBconnectLocal.SelectDatabase.Prostruktura, clsDBconnectLocal.db_table_prost_settings)
            CName = Setting.Value
            If CName <> "" Then
                Using FormMain As New frmMain
                    Using fmlcd1p As New clsDBconnect
                        If fmlcd1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_fmlcd1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_company & "` WHERE "
                            query_fmlcd1p = query_fmlcd1p & "`companyname` LIKE ?companyname? "
                            query_fmlcd1p = query_fmlcd1p & ";"
                            fmlcd1p.cmd.CommandText = query_fmlcd1p
                            fmlcd1p.cmd.Parameters.Clear()
                            fmlcd1p.cmd.Parameters.AddWithValue("?companyname?", CName)
                            Debug.Print(clsHelperDB.ParameterQuery(fmlcd1p))
                            Using reader_fmlcd1p As MySqlDataReader = fmlcd1p.cmd.ExecuteReader
                                While reader_fmlcd1p.Read()
                                    Application.DoEvents()
                                    cpInfo = new frmSalesConfirmation.CompanyInfoDef
                                    cpInfo.id = Helper_Convert.ConvertToInteger(reader_fmlcd1p("id"), 0)
                                    cpInfo.companyname = Helper_Convert.ConvertToString(reader_fmlcd1p("companyname"), False, "")
                                    cpInfo.street = Helper_Convert.ConvertToString(reader_fmlcd1p("street"), False, "")
                                    cpInfo.postalcode = Helper_Convert.ConvertToString(reader_fmlcd1p("postalcode"), False, "")
                                    cpInfo.city = Helper_Convert.ConvertToString(reader_fmlcd1p("city"), False, "")
                                    cpInfo.country = Helper_Convert.ConvertToString(reader_fmlcd1p("country"), False, "")
                                    cpInfo.phone = Helper_Convert.ConvertToString(reader_fmlcd1p("phone"), False, "")
                                    cpInfo.mail = Helper_Convert.ConvertToString(reader_fmlcd1p("mail"), False, "")
                                    cpInfo.mailsignatureText = Helper_Convert.ConvertToString(reader_fmlcd1p("mailsignatureText"), False, "")
                                    cpInfo.mailsignatureHtml = Helper_Convert.ConvertToString(reader_fmlcd1p("mailsignatureHtml"), False, "")
                                    cpInfo.logoname = Helper_Convert.ConvertToString(reader_fmlcd1p("logoname"), False, "")
                                    cpInfo.logosize = Helper_Convert.ConvertToInteger(reader_fmlcd1p("logosize"), 0)
                                    Dim LogoTempFile As String = HelperLocal.GetTempPath & "CompanyLogo.jpg"
                                    Dim LogoImage As Image = Nothing
                                    If cpInfo.logosize <> 0 Then
                                        Dim byteImage(CInt(cpInfo.logosize)) As Byte
                                        reader_fmlcd1p.GetBytes(reader_fmlcd1p.GetOrdinal("logo"), 0, byteImage, 0, CInt(cpInfo.logosize))
                                        'Company.CompanyLogo = Helper.byteArrayToImage(byteImage)
                                        Try
                                            Using mStream As New MemoryStream(byteImage)
                                                LogoImage = Image.FromStream(mStream)
                                                LogoImage.Save(LogoTempFile)
                                                cpInfo.CompanyLogo = LogoImage
                                                FormMain.ReflectionImage_CompanyLogo.Image = LogoImage
                                            End Using
                                        Catch ex As Exception
                                            LogoImage = My.Resources.EmptyLogo
                                            cpInfo.CompanyLogo = LogoImage
                                            FormMain.ReflectionImage_CompanyLogo.Image = LogoImage
                                        End Try
                                    Else
                                        LogoImage = My.Resources.EmptyLogo
                                        LogoImage.Save(LogoTempFile)
                                        cpInfo.CompanyLogo = LogoImage
                                    End If
                                    FormMain.ReflectionImage_CompanyLogo.Image = LogoImage
                                    MainProgram.clsMain.CompanyInfo = cpInfo
                                    Exit While
                                End While
                            End Using
                        End If
                    End Using
                End Using
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub BtnI_Mnu_End_Click(sender As Object, e As EventArgs) Handles BtnI_Mnu_End.Click
        Call TerminateProgram(Me, "click auf frmMain.BtnI_Mnu_End")
    End Sub
    Private Sub UserLoggedOnOff()
        If Not IsNothing(MainProgram.clsMain.LoggedOnUser.fullname) Then
        Else
            Using dlg_frmLogin As New frmLogin
                dlg_frmLogin.ShowDialog(Me)
            End Using
        End If
    End Sub
    Private Sub BtnI_License_Click(sender As Object, e As EventArgs) Handles BtnI_License.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
            child.Dispose()
        Next

        Dim dlg_frmMDI_Licensing As New frmMDI_Licensing()
        dlg_frmMDI_Licensing.MdiParent = Me
        dlg_frmMDI_Licensing.Show()
        dlg_frmMDI_Licensing.WindowState = FormWindowState.Maximized

    End Sub
    Private Sub BtnI_File_NewLogin_Click(sender As Object, e As EventArgs) Handles BtnI_File_NewLogin.Click
        MainProgram.clsMain.LoggedOnUser = Nothing
        Using dlg_frmLogin As New frmLogin
            dlg_frmLogin.UseRemembered = False
            dlg_frmLogin.ShowDialog(Me)
        End Using
    End Sub
    Private Sub BtnI_File_End_Click(sender As Object, e As EventArgs) Handles BtnI_File_End.Click
        Call TerminateProgram(Me, "click auf frmMain.BtnI_File_End")
    End Sub

    Private Sub Btn_Test_Click(sender As Object, e As EventArgs) Handles Btn_Test.Click
        Btn_Test.Enabled = False
        'Call Test()
        Btn_Test.Enabled = True
    End Sub
    Private Sub Scanner_ScanComplete(ByVal sender As Object, ByVal e As EventArgs)
        'MessageBox.Show("Scan Complete")
    End Sub
    Private Sub Scanner_Scanning(ByVal sender As Object, ByVal e As WiaImageEventArgs)
        Dim filename As String = Helper.ValPath(Application.StartupPath) & "TestScan.png"
        e.ScannedImage.Save(filename, ImageFormat.Png)
        'PictureBox1.Image = Image.FromFile(filename)

        Dim PdfPath As String = Helper.ValPath(Application.StartupPath) & "TestScan.pdf"
        Dim ms as New MemoryStream()
        e.ScannedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg) ' Use appropriate format here
        convertToPDF(ms, PdfPath)
        Process.Start(PdfPath)
    End Sub
    Public Sub convertToPDF(ms As Stream, sPfad As String)
        Dim pdf As New PdfSharp.Pdf.PdfDocument
        Dim page As PdfSharp.Pdf.PdfPage = pdf.AddPage
        Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
        drawImage(gfx, ms, 0, 0, 605, 850)
        pdf.Save(sPfad)
    End Sub
    Public Sub drawImage(gfx As XGraphics, ms As Stream, x As Integer, y As Integer, DrawWidth As Integer, DrawHeight As Integer)
        Dim image As XImage = XImage.FromStream(ms)
        gfx.DrawImage(image, x, y, DrawWidth, DrawHeight)
    End Sub

    Private Sub frmMain_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub

End Class