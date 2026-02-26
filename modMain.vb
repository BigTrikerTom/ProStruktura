Imports Microsoft.Win32
Imports System.IO
Imports log4net.Core
Imports System.Globalization
Imports System.Threading
Imports DevComponents.DotNetBar
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class modMain
    'Friend a, b, c, d As Object
    'Friend ri As Integer
    'Friend rl As Long
    'Friend rs As String
    'Friend rb As Boolean
    'Friend rd As Double

    '    <STAThread>
    '    Friend Shared Sub Main(args As String())
    '        Application.EnableVisualStyles()
    '        Application.SetCompatibleTextRenderingDefault(False)
    '        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
    '        AddHandler Application.ThreadException, AddressOf ErrorHandling.GeneralErrorHandler
    '        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf ErrorHandling.UnhandledErrorHandler

    '        '
    '        Dim CheckResult As New Helper_CheckConnect.CheckResults
    '        Dim DbCredential As New Helper_CheckConnect.DbCredentials
    '        Dim DbRegFolder As String = ""
    '        Dim DbRegFolderDefName As String = ""

    '        If IsNothing(Thread.CurrentThread.Name) Then
    '            Thread.CurrentThread.Name = "GUI-Thread"
    '        End If

    '        Dim ini As New IniFile
    '        If Not File.Exists(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini") Then
    '            ini.AddSection("Registry").AddKey("Scope").Value = "CurrentUser"
    '            ini.Save(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
    '        End If

    '        ini.Load(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
    '        Dim RegHive As String = ini.GetKeyValue("Registry", "Scope")

    '        If UCase(RegHive) = UCase("LocalMachine") Then
    '            MainProgram.clsMain.RegistryHiveValue = RegistryHive.LocalMachine
    '        Else
    '            MainProgram.clsMain.RegistryHiveValue = RegistryHive.CurrentUser
    '        End If
    '        Helper.RegistryHiveValue = MainProgram.clsMain.RegistryHiveValue
    '        Helper.RegistryPath = MainProgram.clsMain.RegistryPath
    '        Error_Helper.RegistryHiveValue = MainProgram.clsMain.RegistryHiveValue
    '        Error_Helper.RegistryPath = MainProgram.clsMain.RegistryPath

    '#Region "Application-Info definieren"
    '        With MainProgram.clsMain.AppInformation
    '            If CInt(IntPtr.Size) > 4 Then
    '                .Architecture = "64 Bit"
    '            Else
    '                .Architecture = "32 Bit"
    '            End If
    '            .StartTime = Now
    '            .AssemblyName = My.Application.Info.AssemblyName & " (" & .Architecture & ")"
    '            .CompanyName = My.Application.Info.CompanyName
    '            .Copyright = My.Application.Info.Copyright
    '            .Hostname = SystemInformation.ComputerName
    '            .Description = My.Application.Info.Description
    '            .DirectoryPath = My.Application.Info.DirectoryPath
    '            .LoadedAssemblies = My.Application.Info.LoadedAssemblies
    '            .ProductName = My.Application.Info.ProductName
    '            .Title = My.Application.Info.Title
    '            .Trademark = My.Application.Info.Trademark
    '            .Version = My.Application.Info.Version.ToString
    '            .MemoryConsumption = My.Application.Info.WorkingSet
    '            .Hostname = SystemInformation.ComputerName
    '        End With

    '#End Region

    '        ErrorHandling.SendCrashReport = True
    '        Call ErrorHandling.InitializeCrashReport("ts@thomas-steger.com",
    '                                            Helper.AdjustString(MainProgram.clsMain.AppInformation.ProductName) & "_" & Helper.AdjustString(MainProgram.clsMain.AppInformation.Hostname) & "@timeshareit.de",
    '                                            True,
    '                                            True,
    '                                            True,
    '                                            True,
    '                                            True
    '                                            )

    '#Region "Localization"

    '        Dim culture As CultureInfo
    '        Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture", Helper.VarTypeEnu.Type_String, "de-DE")

    '        Dim culturename As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture"), False, "")
    '        If String.IsNullOrWhiteSpace(culturename) Then
    '            culture = CultureInfo.CurrentCulture
    '            culturename = culture.Name
    '            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture", culturename)
    '        End If
    '        culture = CultureInfo.CreateSpecificCulture(culturename)

    '        Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek", Helper.VarTypeEnu.Type_Integer, culture.DateTimeFormat.FirstDayOfWeek)
    '        Call Helper.CheckRegistryKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule", Helper.VarTypeEnu.Type_Integer, culture.DateTimeFormat.CalendarWeekRule)

    '        Dim dateTimeInfo As New DateTimeFormatInfo()
    '        ' Defining various date and time formats.
    '        dateTimeInfo = culture.DateTimeFormat
    '        dateTimeInfo.DateSeparator = "."
    '        dateTimeInfo.LongDatePattern = "dd.MM.yyyy"
    '        dateTimeInfo.ShortDatePattern = "dd.MM.yy"
    '        dateTimeInfo.LongTimePattern = "HH:mm:ss"
    '        dateTimeInfo.ShortTimePattern = "HH:mm"
    '        dateTimeInfo.CalendarWeekRule = CType(Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule"), 0), CalendarWeekRule)
    '        dateTimeInfo.FirstDayOfWeek = CType(Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek"), 0), DayOfWeek)
    '        ' Setting application wide date time format.
    '        culture.DateTimeFormat = dateTimeInfo

    '        CultureInfo.DefaultThreadCurrentCulture = culture
    '        CultureInfo.DefaultThreadCurrentUICulture = culture

    '        Thread.CurrentThread.CurrentCulture = culture
    '        Thread.CurrentThread.CurrentUICulture = culture
    '        Application.CurrentCulture = culture

    '        AddHandler DevComponents.DotNetBar.LocalizationKeys.LocalizeString, AddressOf Helper.LocalizeString

    '#End Region

    '#Region "Logging starten"
    '        ' ********************* Logging starten *********************
    '        Helper_Logger.DbTableSettings = clsDBconnectLocal.db_table_prost_settings
    '        Helper_Logger.DatabaseName = clsHelperDbConnectLocal.SelectDatabase.Prostruktura
    '        Call Helper_Logger.InitializeLogger(Level.Info)


    '        Call Helper_Logger.writelog(Level.Info, "Setze feste Einstellungen.")
    '        clsDBconnectLocal.db_table_condrop_Settings = "condrop_settings"
    '        clsDBconnectLocal.db_table_updates = "updates"
    '        clsDBconnectLocal.db_table_updater_logs = "update_logs"
    '        clsDBconnectLocal.db_table_condrop_changelog = "changelog"
    '        clsDBconnectLocal.db_table_prost_settings = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", "prost_settings"), False, "")
    '        If clsDBconnectLocal.db_table_prost_settings = "" Then
    '            clsDBconnectLocal.db_table_prost_settings = "prost_settings"
    '        End If

    '#End Region

    '#Region "Database"

    '        Call Helper_Logger.writelog(Level.Info, "DB-Tabelle mit Einstellungen: " & clsDBconnectLocal.db_table_prost_settings)
    '        If clsDBconnectLocal.db_table_prost_settings = "" Then
    '            MessageBoxEx.Show("Fehler 24234: Die Settings-Tabelle konnte nicht zugeordnet werden!" & Environment.NewLine & "" & Environment.NewLine & "Bitte informieren Sie Ihren Administrator.", "Fataler Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            Call Helper_Logger.writelog(Level.Error, "Die Tabelle <prefix>_settings konnte nicht zugeordnet werden.")
    '            Throw New System.Exception("Die Tabelle <prefix>_settings konnte nicht zugeordnet werden.")
    '        End If
    '        Call Helper_Logger.writelog(Level.Info, "Datenbankverbindung wird hergestellt.")
    '        Call clsDBconnectLocal.GetDBValues()

    '        If Not HelperLocal.DoDbTestRegular() Then
    '            MessageBoxEx.Show("Fehler 24221: Es besteht keine Verbindung zur Datenbank!" & Environment.NewLine & "" & Environment.NewLine & "Bitte informieren Sie Ihren Administrator.", "Fataler Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            Call Helper_Logger.writelog(Level.Error, "Es besteht keine Verbindung zur Datenbank!")


    '            Dim RunningProcesses As Process() = Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)
    '            If (RunningProcesses.Length > 1) Then
    '                Helper.wait(2000)
    '                Dim RunningProcesses1 As Process() = Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)
    '                If (RunningProcesses1.Length > 1) Then
    '                    MessageBoxEx.Show("Diese Anwendung kann nur einmal gestartet werden!", "Doppelter Programmstart", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                    GC.Collect()
    '                    Application.Exit()
    '                    End
    '                End If
    '            End If

    '            Helper_CheckConnect.CheckInternet = True
    '            Helper_CheckConnect.CheckRegistry = True
    '            Helper_CheckConnect.CheckDb = True

    '            DbRegFolderDefName = "DBRegFolder_ProStruktura"
    '            DbRegFolder = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", DbRegFolderDefName), False, "")
    '            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_User"), False, ""))
    '            DbCredential.user = Helper_cCrypt.DecryptedString
    '            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Password"), False, ""))
    '            DbCredential.pass = Helper_cCrypt.DecryptedString
    '            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Host"), False, ""))
    '            DbCredential.host = Helper_cCrypt.DecryptedString
    '            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_Databasename"), False, ""))
    '            DbCredential.db = Helper_cCrypt.DecryptedString
    '            DbCredential.port = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & DbRegFolder, "db_port"), 0)




    '            Application.Run()
    '            MessageBoxEx.Show("Es besteht keine Verbindung zur Datenbank!" & Environment.NewLine & Environment.NewLine & "Informieren Sie bitte Ihren Administrator." & Environment.NewLine & Environment.NewLine & "Das Programm wird beendet.", "Netzwerkproblem", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            Application.Exit()

    '        Else
    '        End If
    '        If args.Length > 0 Then
    '            For Each arg As String In args
    '                If arg = "update_success" Then
    '                    Dim architecture As String = ""
    '                    Dim ri As Integer = CInt(IntPtr.Size)
    '                    If ri > 4 Then
    '                        architecture = "64 Bit"
    '                    Else
    '                        architecture = "32 Bit"
    '                    End If
    '                    Call Helper_Logger.writelog(Level.Notice, "Das Programmupdate auf Version " & String.Format("{0}", My.Application.Info.Version.ToString) & " (" & architecture & ")" & " war erfolgreich.")
    '                ElseIf arg = "update_failed" Then
    '                    Call Helper_Logger.writelog(Level.Notice, "Das Programmupdate ist fehlgeschlagen.")
    '                End If
    '            Next
    '        End If
    '#End Region

    '        Using FormMain As New frmMain
    '            Application.Run(FormMain)
    '        End Using

    '        My.Settings.Save()

    '    End Sub

End Class

