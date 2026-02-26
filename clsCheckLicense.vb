Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions
Imports System.Net
Imports System.Management
Imports System.Threading
Imports TimeShare_Helper
Imports TimeShare_Error
'Imports MySql.Data
'Imports System.Security.Cryptography
'Imports System.Text
'Imports System.Configuration
'Imports Microsoft.Win32
'Imports DevComponents.DotNetBar

Friend Class clsCheckLicense
    'WICHTIG für Lizenzsystem: Referenz zu System.Management in den Anwendungseinstellungen hinzufügen!
    'WICHTIG für Lizenzsystem: "clsCheckLicense.HardwareId = clsComputerInfo.Get_HWID" zur Programm Startroutine hinzufügen

#Region "Enum"
    Friend Enum LicenseValidation
        valid
        grace
        expired
        overflow
        locked
    End Enum

#End Region
#Region "Structure"
    Friend Structure LicenseCheckDef
        Friend Result As Boolean
        Friend Detail As LicenseValidation
        Friend LicenseData As LicenseDataDef
        Friend RemainingDays As Long
        Friend CustomerName As String
    End Structure
    Friend Structure LicenseModuleDef
        Friend ModulName As String
        Friend Component As String
        Friend LicKey As String
        Friend ValidTo As Date
        Friend LicQuantity As Integer
        Friend Control1 As Object
        Friend Control2 As Object
        Friend Control3 As Object
    End Structure
    Friend Structure LicenseDataDef
        Friend customer_id As Integer
        Friend lic_active As Boolean
        Friend lic_active_changed_date As DateTime
        Friend lic_component As String
        Friend lic_date As DateTime
        Friend lic_friendlyname As String
        Friend lic_grace_days As Integer
        Friend lic_id As Integer
        Friend lic_key As String
        Friend lic_program As String
        Friend lic_quantity As Integer
        Friend lic_renewed_date As DateTime
        Friend lic_update As Boolean
        Friend lic_update_to As DateTime
        Friend lic_valid_to As DateTime
        Friend program_component As String
        Friend program_friendlyname As String
        Friend program_id As Integer
        Friend program_name As String
    End Structure

#End Region
#Region "Properties"
    Private Shared _hardwareId As String
    Friend Shared Property HardwareId() As String
        Get
            Return _hardwareId
        End Get
        Set(ByVal value As String)
            _hardwareId = value
        End Set
    End Property
    Private Shared _licenseComponentsList As List(Of LicenseModuleDef)
    Friend Shared Property LicenseComponentsList() As List(Of LicenseModuleDef)
        Get
            Return _licenseComponentsList
        End Get
        Set(ByVal value As List(Of LicenseModuleDef))
            _licenseComponentsList = value
        End Set
    End Property
    Private Shared _customerName As String
    Friend Shared Property CustomerName() As String
        Get
            Return _customerName
        End Get
        Set(ByVal value As String)
            _customerName = value
        End Set
    End Property

#End Region
#Region "Definitions"
    ' **************** Variablen für License-DB ****************
    Private Shared host_lic1 As String = "lv4K+wquJNH23RecYfRqOFJW6iJV7hzdO5E3Qz6hOMU="
    Private Shared db_lic1 As String = "S9X88SnwZ9jXMnBshRoy799H4yM/bvQOuFnVsyWrS8U="
    Private Shared user_lic1 As String = "A+HANhhy1crzH9gDrHfrgQ=="
    Private Shared pass_lic1 As String = "OAQsNrARWxd0Oy71eNJ6aiyd9/kgtBAomTxeObu8XiU="

    Private Shared host_lic As String = ""
    Private Shared db_lic As String = ""
    Private Shared user_lic As String = ""
    Private Shared pass_lic As String = ""
    ' **************** Variablen für License-DB ****************

#End Region

    Friend Shared Function checkLicense(ByVal lickey As String) As LicenseCheckDef

        Dim RetVal As New LicenseCheckDef
        Dim total As Integer = 0
        Dim query_cclcl1l As String = ""
        Dim LicenseData2Check As New LicenseDataDef

        'cCrypt.Encrypt(256, "db01.timeshareit.de")
        'Debug.Print("db01.timeshareit.de: " & Helper_cCrypt.EncryptedString)
        'cCrypt.Encrypt(256, "timeshare_licenses")
        'Debug.Print("timeshare_licenses: " & Helper_cCrypt.EncryptedString)

        Try
            Call GetConnectionString()
            Using cclcl1l As New clsDBconnect
                If cclcl1l.connect(clsDBconnectLocal.SelectDatabase.License) Then
                    query_cclcl1l = "SELECT * FROM `licgen_licenses` WHERE "
                    query_cclcl1l = query_cclcl1l & "`Lic_key` LIKE ?Lic_key?"
                    query_cclcl1l = query_cclcl1l & ";"
                    cclcl1l.cmd.CommandText = query_cclcl1l
                    cclcl1l.cmd.Parameters.Clear()
                    cclcl1l.cmd.Parameters.AddWithValue("?Lic_key?", lickey)
                    'Debug.Print(clsHelperDB.ParameterQuery(cclcl1l))
                    Using reader_cclcl1l As MySqlDataReader = cclcl1l.cmd.ExecuteReader
                        While reader_cclcl1l.Read()
                            Application.DoEvents()
                            LicenseData2Check.lic_key = Helper_Convert.ConvertToString(reader_cclcl1l("lic_key"), False, "")
                            LicenseData2Check.lic_quantity = Helper_Convert.ConvertToInteger(reader_cclcl1l("lic_quantity"), 0)
                            LicenseData2Check.lic_valid_to = Helper_Convert.ConvertToDate(reader_cclcl1l("lic_valid_to"), Nothing)
                            LicenseData2Check.lic_grace_days = Helper_Convert.ConvertToInteger(reader_cclcl1l("lic_grace_days"), 0)
                            LicenseData2Check.lic_component = Helper_Convert.ConvertToString(reader_cclcl1l("lic_component"), False, "")
                            LicenseData2Check.lic_update = Helper_Convert.ConvertToBoolean(reader_cclcl1l("lic_update"), False)
                            LicenseData2Check.lic_update_to = Helper_Convert.ConvertToDate(reader_cclcl1l("lic_update_to"), Nothing)
                            LicenseData2Check.lic_program = Helper_Convert.ConvertToString(reader_cclcl1l("lic_programname"), False, "")
                            LicenseData2Check.customer_id = Helper_Convert.ConvertToInteger(reader_cclcl1l("customer_id"), 0)
                            LicenseData2Check.lic_active = Helper_Convert.ConvertToBoolean(reader_cclcl1l("lic_active"), False)
                            LicenseData2Check.lic_active_changed_date = Helper_Convert.ConvertToDate(reader_cclcl1l("lic_active_changed_date"), Nothing)
                            LicenseData2Check.lic_date = Helper_Convert.ConvertToDate(reader_cclcl1l("lic_date"), Nothing)
                            LicenseData2Check.lic_id = Helper_Convert.ConvertToInteger(reader_cclcl1l("id"), 0)
                            LicenseData2Check.lic_renewed_date = Helper_Convert.ConvertToDate(reader_cclcl1l("lic_renewed_date"), Nothing)
                            LicenseData2Check.program_component = Helper_Convert.ConvertToString(reader_cclcl1l("lic_component"), False, "")
                            LicenseData2Check.program_name = Helper_Convert.ConvertToString(reader_cclcl1l("lic_programname"), False, "")
                        End While
                    End Using
                    query_cclcl1l = "SELECT * FROM `licgen_programs` WHERE "
                    query_cclcl1l = query_cclcl1l & "`program_name` LIKE ?program_name? AND "
                    query_cclcl1l = query_cclcl1l & "`program_component` LIKE ?program_component? "
                    query_cclcl1l = query_cclcl1l & ";"
                    cclcl1l.cmd.CommandText = query_cclcl1l
                    cclcl1l.cmd.Parameters.Clear()
                    cclcl1l.cmd.Parameters.AddWithValue("?program_name?", LicenseData2Check.lic_program)
                    cclcl1l.cmd.Parameters.AddWithValue("?program_component?", LicenseData2Check.lic_component)
                    'Debug.Print(clsHelperDB.ParameterQuery(cclcl1l))
                    Using reader_cclcl1l As MySqlDataReader = cclcl1l.cmd.ExecuteReader
                        While reader_cclcl1l.Read()
                            Application.DoEvents()
                            LicenseData2Check.lic_friendlyname = Helper_Convert.ConvertToString(reader_cclcl1l("friendlyname"), False, "")
                        End While
                    End Using
                    query_cclcl1l = "SELECT count(*) as total FROM `licgen_active` WHERE "
                    query_cclcl1l = query_cclcl1l & "`lickey` = ?lickey? AND "
                    query_cclcl1l = query_cclcl1l & "`hwid` = ?hwid? AND "
                    query_cclcl1l = query_cclcl1l & "`last_seen` >= ?last_seen? "
                    query_cclcl1l = query_cclcl1l & ";"
                    cclcl1l.cmd.CommandText = query_cclcl1l
                    cclcl1l.cmd.Parameters.Clear()
                    cclcl1l.cmd.Parameters.AddWithValue("?lickey?", LicenseData2Check.lic_key)
                    cclcl1l.cmd.Parameters.AddWithValue("?hwid?", HardwareId)
                    cclcl1l.cmd.Parameters.AddWithValue("?last_seen?", DateAdd(DateInterval.Minute, -3, Now))
                    'Debug.Print(clsDBconnect.ParameterQuery(cclcl1l))
                    total = CInt(cclcl1l.cmd.ExecuteScalar)

                    query_cclcl1l = "SELECT * FROM `licgen_customers` WHERE "
                    query_cclcl1l = query_cclcl1l & "`id` = ?id? "
                    query_cclcl1l = query_cclcl1l & ";"
                    cclcl1l.cmd.CommandText = query_cclcl1l
                    cclcl1l.cmd.Parameters.Clear()
                    cclcl1l.cmd.Parameters.AddWithValue("?id?", LicenseData2Check.customer_id)
                    'Debug.Print(clsDBconnect.ParameterQuery(cclcl1l))
                    Using reader_cclcl1l As MySqlDataReader = cclcl1l.cmd.ExecuteReader
                        While reader_cclcl1l.Read()
                            Application.DoEvents()
                            CustomerName = Helper_Convert.ConvertToString(reader_cclcl1l("customer_name1"), False, "")
                        End While
                    End Using

                    RetVal.LicenseData = LicenseData2Check
                    RetVal.CustomerName = CustomerName
                    Dim DateNow As Date = DateAdd(DateInterval.Day, LicenseData2Check.lic_grace_days, LicenseData2Check.lic_valid_to)
                    If LicenseData2Check.lic_valid_to > Now Then
                        '? Lizenz ist nicht abgelaufen
                        RetVal.Result = True
                        RetVal.Detail = LicenseValidation.valid
                    Else
                        If DateNow > Now Then
                            '? Lizenz ist abgelaufen und befindet sich in der GracePeriod
                            If LicenseData2Check.lic_component = "_MainProgram" Then
                                RetVal.RemainingDays = DateDiff(DateInterval.Day, Now, DateNow)
                                MessageBox.Show("Die Lizenz für das Programm läuft in " & CStr(RetVal.RemainingDays) & " Tagen ab." & Environment.NewLine & "" & Environment.NewLine & "Bitte verlängern Sie die Lizenz!" & Environment.NewLine & "" & Environment.NewLine & "Ansonsten können Sie das Programm nach Ablauf der verbleibenden " & CStr(RetVal.RemainingDays) & " Tage nicht mehr nutzen!", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                            End If
                            RetVal.Result = True
                            RetVal.Detail = LicenseValidation.grace
                            Return RetVal
                        End If
                        '? Lizenz ist endgültig abgelaufen
                        If LicenseData2Check.lic_component = "_MainProgram" Then
                            MessageBox.Show("Die Lizenz für das Programm ist abgelaufen." & Environment.NewLine & "" & Environment.NewLine & "Bitte erwerben Sie eine neue Lizenz.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                        End If
                        RetVal.Result = False
                        RetVal.Detail = LicenseValidation.expired
                        Return RetVal
                    End If
                    If total >= LicenseData2Check.lic_quantity Then
                        '? Zu viele lizenzen in Gebrauch.
                        If LicenseData2Check.lic_component = "_MainProgram" Then
                            MessageBox.Show("Es sind derzeit alle Lizenzen in Verwendung." & Environment.NewLine & "" & Environment.NewLine & "Bitte schließen Sie das Programm auf einem anderen Rechner oder erwerben Sie weitere Lizenzen.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                        End If
                        RetVal.Result = False
                        RetVal.Detail = LicenseValidation.overflow
                        Return RetVal
                    End If
                End If
            End Using
            If IsNothing(LicenseData2Check.lic_component) Then
                RetVal.Result = True
                RetVal.Detail = LicenseValidation.valid
            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return RetVal
    End Function
    Private Shared Function GetIP() As IPAddress
        Dim thisIp As IPAddress = Nothing

        Dim strHostName As String = Dns.GetHostName()
        Dim iphostentry As IPHostEntry = Dns.GetHostEntry(strHostName)
        ' Find host name
        For Each ipAddress As IPAddress In iphostentry.AddressList
            ' Grab the first IP addresses
            If ipAddress.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
                thisIp = ipAddress
            End If
        Next
        Return thisIp
    End Function
    Private Shared Sub GetConnectionString()

        Try
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(host_lic1, False, ""))
            host_lic = Helper_cCrypt.DecryptedString
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(db_lic1, False, ""))
            db_lic = Helper_cCrypt.DecryptedString
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(user_lic1, False, ""))
            user_lic = Helper_cCrypt.DecryptedString
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(pass_lic1, False, ""))
            pass_lic = Helper_cCrypt.DecryptedString
            clsDBconnectLocal.LicenseConnectionString = "Server=" & host_lic & "; UID=" & user_lic & "; Password=" & pass_lic & "; Database=" & db_lic & ";ConvertZeroDatetime=True;UseCompression=True;SslMode=none;"

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Friend Shared Sub WriteAlive2Db(ByVal lickey As String)
        Dim query_cclwa2d1l As String = ""
        Try
            Call GetConnectionString()
            Using cclwa2d1l As New clsDBconnect
                If cclwa2d1l.connect(clsDBconnectLocal.SelectDatabase.License) Then
                    query_cclwa2d1l = "INSERT INTO `licgen_active` ("
                    query_cclwa2d1l = query_cclwa2d1l & "`id`, "
                    query_cclwa2d1l = query_cclwa2d1l & "`lickey`, "
                    query_cclwa2d1l = query_cclwa2d1l & "`last_seen`, "
                    query_cclwa2d1l = query_cclwa2d1l & "`hwid` "
                    query_cclwa2d1l = query_cclwa2d1l & ") VALUES ("
                    query_cclwa2d1l = query_cclwa2d1l & "null, "
                    query_cclwa2d1l = query_cclwa2d1l & "?lickey?, "
                    query_cclwa2d1l = query_cclwa2d1l & "?last_seen?, "
                    query_cclwa2d1l = query_cclwa2d1l & "?hwid? "
                    query_cclwa2d1l = query_cclwa2d1l & ") ON DUPLICATE KEY UPDATE "
                    query_cclwa2d1l = query_cclwa2d1l & "`lickey`=VALUES(`lickey`), "
                    query_cclwa2d1l = query_cclwa2d1l & "`last_seen`=VALUES(`last_seen`), "
                    query_cclwa2d1l = query_cclwa2d1l & "`hwid`=VALUES(`hwid`) "
                    query_cclwa2d1l = query_cclwa2d1l & ";"

                    cclwa2d1l.cmd.CommandText = query_cclwa2d1l
                    cclwa2d1l.cmd.Parameters.Clear()
                    cclwa2d1l.cmd.Parameters.AddWithValue("?lickey?", lickey)
                    cclwa2d1l.cmd.Parameters.AddWithValue("?last_seen?", Now)
                    cclwa2d1l.cmd.Parameters.AddWithValue("?hwid?", HardwareId)
                    'Debug.Print(clsHelperDB.ParameterQuery(cclwa2d1l))
                    cclwa2d1l.cmd.ExecuteNonQuery
                End If
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Friend Shared Sub DeleteAliveFromDb(ByVal lickey As String)
        Dim query_ccldafd1l As String = ""
        Try
            Call GetConnectionString()
            Using ccldafd1l As New clsDBconnect
                If ccldafd1l.connect(clsDBconnectLocal.SelectDatabase.License) Then
                    query_ccldafd1l = "DELETE FROM `licgen_active` WHERE "
                    query_ccldafd1l = query_ccldafd1l & "`lickey` = ?lickey? "
                    query_ccldafd1l = query_ccldafd1l & ";"

                    ccldafd1l.cmd.CommandText = query_ccldafd1l
                    ccldafd1l.cmd.Parameters.Clear()
                    ccldafd1l.cmd.Parameters.AddWithValue("?lickey?", lickey)
                    'Debug.Print(clsHelperDB.ParameterQuery(ccldafd1l))
                    ccldafd1l.cmd.ExecuteNonQuery()
                End If
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Friend Shared Sub ActivateControlsByLicense(ByVal FormMain As frmMain)
        Try
            For Each PModule As clsCheckLicense.LicenseModuleDef In LicenseComponentsList
                Dim lickey As String = Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", PModule.Component), False, "")
                'Debug.Print(lickey)
                If lickey <> "" Then
                    PModule.LicKey = lickey
                    Dim IsLizenzValid As clsCheckLicense.LicenseCheckDef = clsCheckLicense.checkLicense(lickey)
                    'Debug.Print(IsLizenzValid.CustomerName & " - " & PModule.ModulName)
                    Select Case PModule.Component
                        Case "_MainProgram"
                            If IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.valid Then

                            ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.grace Then
                                MessageBox.Show("Die Lizenz für das Programm läuft in " & CStr(IsLizenzValid.RemainingDays) & " Tagen ab." & Environment.NewLine & "" & Environment.NewLine & "Bitte verlängern Sie die Lizenz!" & Environment.NewLine & "" & Environment.NewLine & "Ansonsten können Sie das Programm nach Ablauf der verbleibenden " & CStr(IsLizenzValid.RemainingDays) & " Tage nicht mehr nutzen!", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                            ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.overflow Then
                                MessageBox.Show("Es sind derzeit alle Lizenzen in Verwendung." & Environment.NewLine & "" & Environment.NewLine & "Bitte schließen Sie das Programm auf einem anderen Rechner oder erwerben Sie weitere Lizenzen.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                            ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.expired Then
                                MessageBox.Show("Die Lizenz für das Programm ist abgelaufen." & Environment.NewLine & "" & Environment.NewLine & "Bitte erwerben Sie eine neue Lizenz.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                                Call frmMain.TerminateProgram(FormMain, "ungültige Lizenz")


                            End If
                        Case Else
                            If IsLizenzValid.Result Then
                                Call Helper.SetControlVisible(PModule.Control1, True)
                                Call Helper.SetControlVisible(PModule.Control2, True)
                                If IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.grace Then
                                    MessageBox.Show("Die Lizenz für die Komponente " & PModule.ModulName & " läuft in " & CStr(IsLizenzValid.RemainingDays) & " Tagen ab." & Environment.NewLine & "" & Environment.NewLine & "Bitte verlängern Sie die Lizenz!" & Environment.NewLine & "" & Environment.NewLine & "Ansonsten können Sie das Programm nach Ablauf der verbleibenden " & CStr(IsLizenzValid.RemainingDays) & " Tage nicht mehr nutzen!", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                                ElseIf IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.overflow Then
                                    MessageBox.Show("Es sind derzeit alle Lizenzen für die Komponente " & PModule.ModulName & " in Verwendung." & Environment.NewLine & "" & Environment.NewLine & "Bitte schließen Sie das Programm auf einem anderen Rechner oder erwerben Sie weitere Lizenzen.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                                End If
                            Else
                                Call Helper.SetControlVisible(PModule.Control1, False)
                                Call Helper.SetControlVisible(PModule.Control2, False)
                                If IsLizenzValid.Detail = clsCheckLicense.LicenseValidation.expired Then
                                    MessageBox.Show("Die Lizenz für die Komponente " & PModule.ModulName & " ist abgelaufen." & Environment.NewLine & "" & Environment.NewLine & "Bitte erwerben Sie eine neue Lizenz.", "Lizensierung", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                                End If
                            End If
                    End Select
                Else
                    Call Helper.SetControlVisible(PModule.Control1, False)
                    Call Helper.SetControlVisible(PModule.Control2, False)
                End If
            Next
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub


End Class


Friend Class clsDBconnectLicense
    Implements IDisposable
    Private Shared managedResource As System.ComponentModel.Component
    Private Shared unmanagedResource As New IntPtr
    Private Shared disposed As Boolean = False

    Friend Shared Function ParameterQuery(ByVal TempDBConnection As clsDBconnect) As String
        Dim tmp As String = ""
        Try
            If TempDBConnection.DBIsOpen Then
                tmp = TempDBConnection.cmd.CommandText
                For Each p As MySqlParameter In TempDBConnection.cmd.Parameters
                    If p.MySqlDbType.ToString.Contains("VarChar") Then
                        tmp = tmp.Replace(p.ParameterName, "'" & CStr(p.Value) & "'")
                    ElseIf p.MySqlDbType.ToString.Contains("Blob") Then
                        tmp = tmp.Replace(p.ParameterName, "'BLOB'")
                    Else
                        tmp = tmp.Replace(CStr(p.ParameterName), CStr(p.Value))
                    End If
                Next
            End If
            Return tmp
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
            Return ex.Message
        End Try
    End Function
    Protected Overridable Overloads Sub Dispose(ByVal disposing As Boolean)
        If Not disposed Then
            If disposing Then
                'managedResource.Dispose()
                con_.Close()
                cmd_.Dispose()
                con_.Dispose()
                con_ = Nothing
                cmd_ = Nothing
                constr_ = Nothing
                DBIsOpen_ = False
                unmanagedResource = IntPtr.Zero
            End If
        End If
        disposed = True
    End Sub

#Region "Zustandsvariablen"
    Private Shared cmd_ As New MySqlCommand
    Private Shared con_ As New MySqlConnection
    Private Shared constr_ As String
    Private Shared DBIsOpen_ As Boolean
    Friend Enum SelectDatabase
        License
    End Enum
#End Region

#Region "Methoden"
    Friend Shared Function connect(Optional ByVal Connection As SelectDatabase = SelectDatabase.License) As Boolean
        'If disposed Then
        '    Throw New ObjectDisposedException(GetType().ToString, "This object has been disposed.")
        'End If
        Dim TestServer As String = ""
        Try
            Select Case Connection
                Case SelectDatabase.License
                    constr_ = clsDBconnectLocal.LicenseConnectionString
                    Dim reg3 As Regex = New Regex("(Server=)(.*)(; UID.*)", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                    Dim res3 As Match = reg3.Match(clsDBconnectLocal.LicenseConnectionString)
                    If (res3.Success) Then
                        TestServer = res3.Groups(2).ToString
                    End If
            End Select
            con_.ConnectionString = constr_
            cmd_ = New MySqlCommand(clsDBconnectLocal.MySqlCommandText, con_)
            cmd_.CommandTimeout = clsDBconnectLocal.CmdTimeout
            For I As Integer = 1 To 10
                Try
                    con_.Open()
                    DBIsOpen_ = True
                    Exit For
                Catch ex As Exception
                    MainProgram.clsMain.Host4InternetTest = TestServer
                    'Dim iTest As Boolean = inettest.Test(TestServer, TimeOut4InternetTest)
                    con_.Dispose()
                    DBIsOpen_ = False
                    Throw
                End Try
            Next
        Catch ex As MySqlException
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            DBIsOpen_ = False
        End Try
        Return DBIsOpen_

    End Function
    Friend Shared Sub close()
        'If disposed Then
        '    Throw New ObjectDisposedException(Me.GetType().ToString, "This object has been disposed.")
        'End If
        cmd_.Dispose()
        con_.Close()
        con_.Dispose()
        'Me.Dispose()
        DBIsOpen_ = False
    End Sub

#End Region

#Region "Eigenschaften"
    Friend ReadOnly Property cmd() As MySqlCommand
        Get
            Return cmd_
        End Get
    End Property
    Friend ReadOnly Property DBIsOpen() As Boolean
        Get
            Return DBIsOpen_
        End Get
    End Property

#End Region
#Region " IDisposable Support "
    ' Do not change or add Overridable to these methods.
    ' Put cleanup code in Dispose(ByVal disposing As Boolean).
    Friend Overloads Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
    Protected Overrides Sub Finalize()
        Dispose(False)
        MyBase.Finalize()
    End Sub
#End Region

End Class
Friend Class clsComputerInfo
    Friend Shared Function Get_HWID() As String
        Dim hwid As String = ""
        'Dim hw As New clsComputerInfo
        Dim hdd As String = ""
        Dim cpu As String = ""
        Dim mb As String = ""
        Dim mac As String = ""
        Try
            cpu = GetProcessorId()
            hdd = GetVolumeSerial("C")
            mb = GetMotherBoardID()
            mac = GetMACAddress()
        Catch ex As Exception

        End Try
        hwid = Helper.GenerateSHA512String(cpu & hdd & mb & mac)
        Return hwid
    End Function
    Private Shared Function GetProcessorId() As String
        Dim strProcessorId As String = String.Empty
        Dim query As New SelectQuery("Win32_processor")
        Dim search As New ManagementObjectSearcher(query)
        Dim info As ManagementObject
        For Each info In search.Get()
            strProcessorId = info("processorId").ToString()
        Next
        Return strProcessorId
    End Function
    Private Shared Function GetMACAddress() As String
        Dim mc As ManagementClass = New ManagementClass("Win32_NetworkAdapterConfiguration")
        Dim moc As ManagementObjectCollection = mc.GetInstances()
        Dim MACAddress As String = String.Empty
        For Each mo As ManagementObject In moc
            If (MACAddress.Equals(String.Empty)) Then
                If CBool(mo("IPEnabled")) Then MACAddress = mo("MacAddress").ToString()
                mo.Dispose()
            End If
            MACAddress = MACAddress.Replace(":", String.Empty)
        Next
        Return MACAddress
    End Function
    Private Shared Function GetVolumeSerial(Optional ByVal strDriveLetter As String = "C") As String
        Dim disk As ManagementObject = New ManagementObject(String.Format("win32_logicaldisk.deviceid=""{0}:""", strDriveLetter))
        disk.Get()
        Return disk("VolumeSerialNumber").ToString()
    End Function
    Private Shared Function GetMotherBoardID() As String
        Dim strMotherBoardID As String = String.Empty
        Dim query As New SelectQuery("Win32_BaseBoard")
        Dim search As New ManagementObjectSearcher(query)
        Dim info As ManagementObject
        For Each info In search.Get()
            strMotherBoardID = info("SerialNumber").ToString()
        Next
        Return strMotherBoardID
    End Function
End Class