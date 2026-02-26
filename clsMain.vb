' ######################################################################
' ## Copyright (c) 2021 TimeShareIt GdbR
' ## by Thomas Steger
' ## File creation Date: 11.09.2021 18:31:26
' ## File update Date: 11.09.2021 18:31:26
' ## Filename: MainProgram.clsMain.vb (F:\ConDrop\$safeprojectname$\MainProgram.clsMain.vb)
' ## Filename: MainProgram.clsMain.vb ($targetfilename$)
' ## Project: ProStruktura
' ## Last User: BUERO - stegert
' ##
' ##
' ## clrversion             -- 4.0.30319.42000
' ## guid1                  -- 8c502675-8052-417c-a05d-06802bc33b0a
' ## guid2                  -- 1b67eeed-593c-4eaf-9f69-5821fd017483
' ## guid3                  -- 82c59817-95d6-4e37-8758-888fd43de415
' ## guid4                  -- 47949c31-a5d2-40ec-8093-db14d826b4fc
' ## guid5                  -- c0b1d933-787c-4720-a498-264850cade9c
' ## guid6                  -- 48a36c62-df29-4853-826d-562d1c16f575
' ## guid7                  -- 9fb3780b-c61b-4ec8-803a-84005c7df91c
' ## guid8                  -- 8747cd84-c566-4f76-81b9-c76c6152b5f9
' ## guid9                  -- 0599a944-d269-4279-b06a-986f9a1ed456
' ## guid10                 -- 85663abb-8219-492d-a309-6759f9c051c9
' ## itemname               -- clsMain
' ## machinename            -- CSCVIL01W
' ## projectname            -- $projectname$
' ## registeredorganization -- 
' ## rootnamespace          -- ProStruktura
' ## safeitemname           -- clsMain
' ## safeitemrootname       -- clsMain
' ## safeprojectname        -- $safeprojectname$
' ## time                   -- 11.09.2021 18:31:26
' ## specifiedsolutionname  -- $specifiedsolutionname$
' ## userdomain             -- BUERO
' ## username               -- stegert
' ## year                   -- 2021
' ##
' ##
' ######################################################################
'
'

Imports System.Collections.ObjectModel
Imports DevComponents.DotNetBar
Imports iText.Signatures.Validation
Imports Microsoft.Win32
Imports TimeShare_Helper
Imports TimeShare_Error
Imports TimeShare_SearchOrders

Imports System.Drawing
Imports System.Globalization
Imports System.Threading
Imports System.IO
Imports System.Reflection
Imports PdfSharp.Drawing
Imports PdfSharp
Imports PdfSharp.Pdf
Imports log4net.Core
Imports Microsoft.VisualBasic.ApplicationServices

Namespace MainProgram
    ' ReSharper disable once MemberCanBeInternal
    Public Class clsMain
        Friend Declare Function SendARP Lib "iphlpapi.dll" (ByVal DestIP As UInt32, ByVal SrcIP As UInt32, ByVal pMacAddr As Byte(), ByRef PhyAddrLen As Integer) As Integer
        'Friend Declare Function GetAsyncKeyState Lib "user32" Alias "GetAsyncKeyState" (ByVal vKey As Keys) As Short
        Friend WithEvents inettest As New Helper_InternetTester

        Friend Shared AlwaysNotIsIde As Boolean = False
        Friend Shared RegistryPath As String = "SOFTWARE\TimeShareIT\ProStruktura"
        Friend Shared RegistryBasePath As String = "SOFTWARE\TimeShareIT"
        Friend Shared ReadOnly RegistryPathUpdater As String = "SOFTWARE\TimeShareIT\Updater"
        Friend Shared RegistryHiveValue As New RegistryHive
        Friend Shared ErrorMailFromAddress As String = "ts@thomas-steger.com"
        Friend Shared ErrorMailFromName As String = "Thomas Steger"
        Friend Shared StopUhr As New Stopwatch()
        Friend Shared elapsedTime As String = ""
        Friend Shared ReadOnly ReadWriteSettingForApp As clsHelperDB.ReadWriteSettingFor = clsHelperDB.ReadWriteSettingFor.all

        Friend Delegate Sub DLoggedOnUserChanged()

        Friend Shared Event LoggedOnUserChanged As DLoggedOnUserChanged

        ' **************** Variablen für Auto-Updater ****************
        Friend Shared ReadOnly host_upd As String = "bayernreich.de"
        Friend Shared ReadOnly db_upd As String = "updater_db"
        Friend Shared ReadOnly user_upd As String = "updater_dbu"
        Friend Shared ReadOnly pass_upd As String = "AIhierb3eb9"
        Friend Shared ReadOnly ftp_user As String = "updater"
        Friend Shared ReadOnly ftp_pass As String = "2ig95FESunFA"
        Friend Shared ReadOnly ftp_host As String = "bayernreich.de"
        Friend Shared ReadOnly ftp_dir As String = "/ProStruktura/"
        ' **************** Variablen für Auto-Updater ****************

        ' **************** Variablen für License-DB ****************
        Friend Shared ReadOnly host_lic As String = "db01.timeshareit.de"
        Friend Shared ReadOnly db_lic As String = "timeshare_licenses"
        Friend Shared ReadOnly user_lic As String = "LicenseDbu"
        Friend Shared ReadOnly pass_lic As String = "yeicweOGGOBETkoc81ea"
        ' **************** Variablen für License-DB ****************

        Friend Shared Host4InternetTest As String = "logonme.de"
        Friend Shared ReadOnly TimeOut4InternetTest As Integer = 1000
        Friend Shared ProgramStartTime As Date = Now
        Friend Shared ProgramVersionIst As String = ""
        Friend Shared ProgramVersionSoll As String = ""
        'Friend StopUhr As New Stopwatch()
        'Friend elapsedTime As String = ""
        Friend Shared TimeSpan As New TimeSpan
        Friend Shared UserIsAdmin As Boolean = False
        Friend Shared UserIsUser As Boolean = False
        Friend Shared UpdateMessageShown As Boolean = False
        Friend Shared ReadOnly MachineName As String = System.Environment.MachineName
        Friend Shared StartupComplete As Boolean = False
        Friend Shared MainTitle As String = ""
        Friend Shared SendAlwaysErrorEmail As Boolean = True
        Friend Shared ReadOnly De_culture As New CultureInfo("de-DE")
        Friend Shared ReadOnly TempSource As String = "windows"

        Friend Shared IniFileName As String = ""
        Friend Shared XmlFileName As String = ""


#Region "Application-Info definieren"
        Friend Shared AppInformation As New ApplicationInfo

        Friend Structure ApplicationInfo
            Friend Architecture As String
            Friend AssemblyName As String
            Friend CompanyName As String
            Friend CompanyNameCondensed As String
            Friend Copyright As String
            Friend Description As String
            Friend DirectoryPath As String
            Friend Hostname As String
            Friend LoadedAssemblies As ReadOnlyCollection(Of Assembly)
            Friend MemoryConsumption As Long
            Friend ProductName As String
            Friend StartTime As DateTime
            Friend Title As String
            Friend Trademark As String
            Friend Version As String
        End Structure

#End Region


#Region "Properties"
        Private Shared _companyInfo As frmSalesConfirmation.CompanyInfoDef
        Friend Shared Property CompanyInfo() As frmSalesConfirmation.CompanyInfoDef
            Get
                Return _companyInfo
            End Get
            Set(ByVal value As frmSalesConfirmation.CompanyInfoDef)
                _companyInfo = value
            End Set
        End Property
        Private Shared _minPassWordLength As Integer = 4
        Friend Shared Property MinPassWordLength() As Integer
            Get
                Return _minPassWordLength
            End Get
            Set(ByVal value As Integer)
                _minPassWordLength = value
            End Set
        End Property
        Private Shared _loggedOnUser As clsLoadLists.UserData = Nothing
        Friend Shared Property LoggedOnUser() As clsLoadLists.UserData
            Get
                Return _loggedOnUser
            End Get
            Set(ByVal value As clsLoadLists.UserData)
                If (value.username <> _loggedOnUser.username) Then
                    _loggedOnUser = value
                    RaiseEvent LoggedOnUserChanged()
                End If
                _loggedOnUser = value
                CertificatePassword = value.CertPassword
            End Set
        End Property
        Private Shared _loggedIn As Boolean = False
        Friend Shared Property LoggedIn() As Boolean
            Get
                Return _loggedIn
            End Get
            Set(ByVal value As Boolean)
                _loggedIn = value
            End Set
        End Property
        Private Shared _mainWindowTitle As String
        Friend Shared Property MainWindowTitle() As String
            Get
                Using FormMain As New frmMain
                    _mainWindowTitle = FormMain.Text
                    Return _mainWindowTitle
                End Using
            End Get
            Set(ByVal value As String)
                _mainWindowTitle = value
                Using FormMain As New frmMain
                    FormMain.Text = value
                End Using
            End Set
        End Property
        Private Shared _managerColorTint As Color
        Friend Shared Property ManagerColorTint() As Color
            Get
                Using FormMain As New frmMain
                    _managerColorTint = FormMain.StyleManager1.ManagerColorTint
                End Using
                Return _managerColorTint
            End Get
            Set(ByVal value As Color)
                Try
                    _managerColorTint = value
                    Using FormMain As New frmMain
                        FormMain.StyleManager1.ManagerColorTint = value
                    End Using
                    'Helper_Invoke.Invoke_StyleManager_ManagerColorTint(Me, StyleManager1, value)

                Catch ex As Exception
                    Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
                    If Helper.IsIDE() Then Stop
                End Try
            End Set
        End Property
        Private Shared _managerStyle As eStyle
        Friend Shared Property ManagerStyle() As eStyle
            Get
                Using FormMain As New frmMain
                    _managerStyle = FormMain.StyleManager1.ManagerStyle
                End Using
                Return _managerStyle
            End Get
            Set(ByVal value As eStyle)
                _managerStyle = value
                Using FormMain As New frmMain
                    FormMain.StyleManager1.ManagerStyle = value
                End Using
            End Set
        End Property
        Private _alwaysOnTop As Boolean
        Friend Property AlwaysOnTop() As Boolean
            Get
                Return _alwaysOnTop
            End Get
            Set(ByVal value As Boolean)
                _alwaysOnTop = value
            End Set
        End Property
        Private Shared _labelItemInfo As LabelItem
        Friend Shared Property LabelItemInfo() As LabelItem
            Get
                Return _labelItemInfo
            End Get
            Set(ByVal value As LabelItem)
                _labelItemInfo = value
            End Set
        End Property
        Private _printedLineCount As Integer
        Friend Property PrintedLineCount() As Integer
            Get
                Return _printedLineCount
            End Get
            Set(ByVal value As Integer)
                _printedLineCount = value
            End Set
        End Property
        Private _pageNumber As Integer
        Friend Property PageNumber() As Integer
            Get
                Return _pageNumber
            End Get
            Set(ByVal value As Integer)
                _pageNumber = value
            End Set
        End Property
        Private _linesTotal As Integer
        Friend Property LinesTotal() As Integer
            Get
                Return _linesTotal
            End Get
            Set(ByVal value As Integer)
                _linesTotal = value
            End Set
        End Property
        Private Shared _certificatePassword As String
        Friend Shared Property CertificatePassword() As String
            Get
                Return _certificatePassword
            End Get
            Set(ByVal value As String)
                _certificatePassword = value
            End Set
        End Property
        Private _blankPdf As String
        Private ReadOnly Property BlankPdf() As String
            Get
                Dim BlankPdfFile As String = Helper.ValPath(Application.StartupPath, True) & "\blank.pdf"
                If Not File.Exists(BlankPdfFile) Then
                    Using document As New PdfDocument(BlankPdfFile)
                        document.Info.Title = "Blank.pdf - Do Not delete!"
                        document.Info.Author = "Prostruktura"
                        document.Info.Creator = "Prostruktura"
                        document.Info.Subject = "Blank.pdf - Do Not delete!"
                        document.Info.Keywords = ""
                        document.Info.CreationDate = Now
                        document.Language = "German"

                        Dim page As PdfPage = document.AddPage
                        page.Size = PageSize.A4
                        page.Orientation = PageOrientation.Portrait
                        document.Close()
                        If Not File.Exists(BlankPdfFile) Then
                            MessageBox.Show("Error 25331 : Es konnte kein leeres PDF erstellt werden." & Environment.NewLine & "Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", "PDF erstellen", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            Call ErrorHandling.HandleErrorCatch("Error 25331 : Es konnte kein leeres PDF erstellt werden. Bitte prüfen sie die Schreibberechtigungen im Programmverzeichnis.", Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "", ErrorHandling.ErrorLogLevel.el_Error)
                            Return ""
                        End If
                    End Using
                End If
                _blankPdf = BlankPdfFile
                Return _blankPdf
            End Get
        End Property
        Private Shared _pwdCache As String
        Friend Shared Property PwdCache() As String
            Get
                Return _pwdCache
            End Get
            Set(ByVal value As String)
                _pwdCache = value
            End Set
        End Property
        Private Shared _frmWaitText As String
        Friend Shared Property FrmWaitText() As String
            Get
                Return _frmWaitText
            End Get
            Set(ByVal value As String)
                _frmWaitText = value
            End Set
        End Property

        'Friend Property Ini1 As IniFile
        '    Get
        '        Return ini
        '    End Get
        '    Set(value As IniFile)
        '        ini = value
        '    End Set
        'End Property






#End Region



        <STAThread>
        Public Shared Sub Main(args As String())
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
            AddHandler Application.ThreadException, AddressOf ErrorHandling.GeneralErrorHandler
            AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf ErrorHandling.UnhandledErrorHandler

#Region "Application-Info definieren"
            With MainProgram.clsMain.AppInformation
                If CInt(IntPtr.Size) > 4 Then
                    .Architecture = "64 Bit"
                Else
                    .Architecture = "32 Bit"
                End If
                .StartTime = Now
                .AssemblyName = My.Application.Info.AssemblyName & " (" & .Architecture & ")"
                .CompanyName = My.Application.Info.CompanyName
                .CompanyNameCondensed = My.Application.Info.CompanyName.Replace(" ", "").Replace(".", "").Replace("-", "").Replace("_", "").Replace("GdbR", "")
                .Copyright = My.Application.Info.Copyright
                .Hostname = SystemInformation.ComputerName
                .Description = My.Application.Info.Description
                .DirectoryPath = My.Application.Info.DirectoryPath
                .LoadedAssemblies = My.Application.Info.LoadedAssemblies
                .ProductName = My.Application.Info.ProductName
                .Title = My.Application.Info.Title
                .Trademark = My.Application.Info.Trademark
                .Version = My.Application.Info.Version.ToString
                .MemoryConsumption = My.Application.Info.WorkingSet
                .Hostname = SystemInformation.ComputerName
            End With

#End Region


            RegistryBasePath = Path.Combine("SOFTWARE", AppInformation.CompanyNameCondensed)
            RegistryPath = Path.Combine(RegistryBasePath, Application.ProductName)

            Helper.RegistryBasePath = RegistryBasePath
            Helper.RegistryFullPath = RegistryPath

            Helper.SelectedSettingSaveLocation = Helper.SettingSaveLocation.ini

            'Helper.IniFileName = System.IO.Path.GetDirectoryName(Application.ExecutablePath)
            Helper.IniFileName = My.Application.Info.AssemblyName & ".ini"
            Helper.XmlFileName = My.Application.Info.AssemblyName & ".xml"
            Helper.MainProgPath = Application.StartupPath
            '
            'Dim CheckResult As New Helper_CheckConnect.CheckResultsKF
            Dim DbCredential As New Helper_CheckConnect.DbCredentials
            Dim DbRegFolder As String = ""
            Dim DbRegFolderDefName As String = ""

            If IsNothing(Thread.CurrentThread.Name) Then
                Thread.CurrentThread.Name = "GUI-Thread"
            End If


            'Dim RegHive As String = ini.GetKeyValue("Registry", "Scope")

            Dim FormMDI_Settings As New frmMDI_Settings
            If MainProgram.clsMain.RegistryHiveValue = RegistryHive.CurrentUser Then
                FormMDI_Settings.Swb_RegistryHive.Value = False
                MainProgram.clsMain.RegistryHiveValue = RegistryHive.CurrentUser
            Else
                FormMDI_Settings.Swb_RegistryHive.Value = True
                MainProgram.clsMain.RegistryHiveValue = RegistryHive.LocalMachine
            End If


            Helper.RegistryPath = MainProgram.clsMain.RegistryPath
            Error_Helper.RegistryHiveValue = MainProgram.clsMain.RegistryHiveValue
            Error_Helper.RegistryPath = MainProgram.clsMain.RegistryPath

            ErrorHandling.SendCrashReport = True
            Call ErrorHandling.InitializeCrashReport("ts@thomas-steger.com",
                                            Helper.AdjustString(MainProgram.clsMain.AppInformation.ProductName) & "_" & Helper.AdjustString(MainProgram.clsMain.AppInformation.Hostname) & "@timeshareit.de",
                                            True,
                                            True,
                                            True,
                                            True,
                                            True
                                            )

#Region "Localization"

            Dim culture As CultureInfo
            Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture", Helper.VarTypeEnu.Type_String, "de-DE")

            Dim culturename As String = Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture"), False, "")
            If String.IsNullOrWhiteSpace(culturename) Then
                culture = CultureInfo.CurrentCulture
                culturename = culture.Name
                Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture", culturename)
            End If
            culture = CultureInfo.CreateSpecificCulture(culturename)

            Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek", Helper.VarTypeEnu.Type_Integer, culture.DateTimeFormat.FirstDayOfWeek)
            Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule", Helper.VarTypeEnu.Type_Integer, culture.DateTimeFormat.CalendarWeekRule)

            Dim dateTimeInfo As New DateTimeFormatInfo()
            ' Defining various date and time formats.
            dateTimeInfo = culture.DateTimeFormat
            dateTimeInfo.DateSeparator = "."
            dateTimeInfo.LongDatePattern = "dd.MM.yyyy"
            dateTimeInfo.ShortDatePattern = "dd.MM.yy"
            dateTimeInfo.LongTimePattern = "HH:mm:ss"
            dateTimeInfo.ShortTimePattern = "HH:mm"
            dateTimeInfo.CalendarWeekRule = CType(Helper_Convert.ConvertToInteger(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule"), 0), CalendarWeekRule)
            dateTimeInfo.FirstDayOfWeek = CType(Helper_Convert.ConvertToInteger(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek"), 0), DayOfWeek)
            ' Setting application wide date time format.
            culture.DateTimeFormat = dateTimeInfo

            CultureInfo.DefaultThreadCurrentCulture = culture
            CultureInfo.DefaultThreadCurrentUICulture = culture

            Thread.CurrentThread.CurrentCulture = culture
            Thread.CurrentThread.CurrentUICulture = culture
            Application.CurrentCulture = culture

            AddHandler DevComponents.DotNetBar.LocalizationKeys.LocalizeString, AddressOf Helper.LocalizeString

#End Region

#Region "Logging starten"
            ' ********************* Logging starten *********************
            Helper_Logger.DbTableSettings = clsDBconnectLocal.db_table_prost_settings
            Helper_Logger.DatabaseName = clsHelperDbConnectLocal.SelectDatabase.Prostruktura
            Call Helper_Logger.InitializeLogger(Level.Info)


            Call Helper_Logger.writelog(Level.Info, "Setze feste Einstellungen.")
            clsDBconnectLocal.db_table_condrop_Settings = "condrop_settings"
            clsDBconnectLocal.db_table_updates = "updates"
            clsDBconnectLocal.db_table_updater_logs = "update_logs"
            clsDBconnectLocal.db_table_condrop_changelog = "changelog"
            clsDBconnectLocal.db_table_prost_settings = Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", "prost_settings"), False, "")
            If clsDBconnectLocal.db_table_prost_settings = "" Then
                clsDBconnectLocal.db_table_prost_settings = "prost_settings"
            End If

#End Region

#Region "Database"

            Call Helper_Logger.writelog(Level.Info, "DB-Tabelle mit Einstellungen: " & clsDBconnectLocal.db_table_prost_settings)
            If clsDBconnectLocal.db_table_prost_settings = "" Then
                MessageBoxEx.Show("Fehler 24234: Die Settings-Tabelle konnte nicht zugeordnet werden!" & Environment.NewLine & "" & Environment.NewLine & "Bitte informieren Sie Ihren Administrator.", "Fataler Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Call Helper_Logger.writelog(Level.Error, "Die Tabelle <prefix>_settings konnte nicht zugeordnet werden.")
                Throw New System.Exception("Die Tabelle <prefix>_settings konnte nicht zugeordnet werden.")
            End If
            Call Helper_Logger.writelog(Level.Info, "Datenbankverbindung wird hergestellt.")
            Call clsDBconnectLocal.GetDBValues()

            If Not HelperLocal.DoDbTestRegular() Then
                MessageBoxEx.Show("Fehler 24221: Es besteht keine Verbindung zur Datenbank!" & Environment.NewLine & "" & Environment.NewLine & "Bitte informieren Sie Ihren Administrator.", "Fataler Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Call Helper_Logger.writelog(Level.Error, "Es besteht keine Verbindung zur Datenbank!")


                Dim RunningProcesses As Process() = Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)
                If (RunningProcesses.Length > 1) Then
                    Helper.wait(2000)
                    Dim RunningProcesses1 As Process() = Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)
                    If (RunningProcesses1.Length > 1) Then
                        MessageBoxEx.Show("Diese Anwendung kann nur einmal gestartet werden!", "Doppelter Programmstart", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        GC.Collect()
                        Application.Exit()
                        End
                    End If
                End If

                Helper_CheckConnect.CheckInternet = True
                Helper_CheckConnect.CheckRegistry = True
                Helper_CheckConnect.CheckDb = True

                DbRegFolderDefName = "DBRegFolder_ProStruktura"
                DbRegFolder = Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", DbRegFolderDefName), False, "")
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_User"), False, ""))
                DbCredential.user = Helper_cCrypt.DecryptedString
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Password"), False, ""))
                DbCredential.pass = Helper_cCrypt.DecryptedString
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Host"), False, ""))
                DbCredential.host = Helper_cCrypt.DecryptedString
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Databasename"), False, ""))
                DbCredential.db = Helper_cCrypt.DecryptedString
                DbCredential.port = Helper_Convert.ConvertToInteger(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_port"), 0)




                Application.Run()
                MessageBoxEx.Show("Es besteht keine Verbindung zur Datenbank!" & Environment.NewLine & Environment.NewLine & "Informieren Sie bitte Ihren Administrator." & Environment.NewLine & Environment.NewLine & "Das Programm wird beendet.", "Netzwerkproblem", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()

            Else
            End If
            If args.Length > 0 Then
                For Each arg As String In args
                    If arg = "update_success" Then
                        Dim architecture As String = ""
                        Dim ri As Integer = CInt(IntPtr.Size)
                        If ri > 4 Then
                            architecture = "64 Bit"
                        Else
                            architecture = "32 Bit"
                        End If
                        Call Helper_Logger.writelog(Level.Notice, "Das Programmupdate auf Version " & String.Format("{0}", My.Application.Info.Version.ToString) & " (" & architecture & ")" & " war erfolgreich.")
                    ElseIf arg = "update_failed" Then
                        Call Helper_Logger.writelog(Level.Notice, "Das Programmupdate ist fehlgeschlagen.")
                    End If
                Next
            End If
#End Region

            Using FormMain As New frmMain
                Application.Run(FormMain)
            End Using

            My.Settings.Save()

        End Sub

    End Class
End Namespace