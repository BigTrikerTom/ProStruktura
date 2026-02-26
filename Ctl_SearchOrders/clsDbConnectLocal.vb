Imports System.Reflection
Imports System.Text.RegularExpressions
Imports System.Threading
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Public Class clsDBconnectLocal
    Public DBRegFolder_LizenzGenerator As String = ""

    Public CmdTimeout As Integer = 3600
    Public LizenzGeneratorConnectionString As String
    Public db_prefix As String = ""
    Public MySqlCommandText As String = ""
    Public db_prefix_prost As String = ""

    Public db_table_licenses As String = ""
    Public db_table_programs As String = ""
    Public db_table_customer As String = ""
    Public db_table_condrop_return_tracking As String = ""
    Public db_table_condrop_Origin As String = ""


    Public host_LizenzGenerator As String = ""
    Public pass_LizenzGenerator As String = ""
    Public user_LizenzGenerator As String = ""

    Public cmd_ As New MySqlCommand
    Public con_ As New MySqlConnection
    Public constr_ As String = ""
    Public DBIsOpen_ As Boolean = False
#Region "Database"
    Public db_table_condrop_changelog As String = ""
    Public db_table_condrop_Settings As String = ""
    Public db_table_prost_approval_checklist As String = ""
    Public db_table_prost_company As String = ""
    Public db_table_prost_documents As String = ""
    Friend db_table_prost_country As String = ""
    Friend db_table_prost_customers As String = ""
    Friend db_table_prost_employment As String = ""
    Public db_table_prost_load_classes As String = ""
    Public db_table_prost_logs As String = ""
    Friend Shared db_table_prost_mail_placeholder As String = ""
    Public db_table_prost_mail_recipients As String = ""
    Friend db_table_prost_material As String = ""
    Public db_table_prost_material_def As String = ""
    Friend db_table_prost_material_groups As String = ""
    Friend db_table_prost_offices As String = ""
    Public db_table_prost_order_approval_checklist As String = ""
    Friend db_table_prost_order_DirectedHours As String = ""
    Public db_table_prost_order_load_class As String = ""
    Public db_table_prost_order_log As String = ""
    Friend db_table_prost_order_main As String = ""
    Friend db_table_prost_order_material As String = ""
    Public db_table_prost_order_risk_assessment As String = ""
    Public db_table_prost_order_WorkDescription As String = ""
    Friend db_table_prost_personal As String = ""
    Friend db_table_prost_personal_groups As String = ""
    Private db_table_prost_settings As String = ""
    Friend db_table_prost_user As String = ""
    Friend db_table_prost_history As String = ""

    Friend ReadOnly db_table_condrop_country As String = ""

    Private ReadOnly host_prost As String = ""
    Private ReadOnly pass_prost As String = ""
    Private ReadOnly user_prost As String = ""
    Private ReadOnly port_prost As Integer = 3306

    '? Tabellen der Updater-DB
    Public db_table_updates As String = ""
    Public db_table_updater_logs As String = ""
    Public db_table_updater_changelog As String = ""

    'Public   db_prefix As String = ""
    Public DB_Query As String = ""
    Public DB_CountQuery As String = ""

    'Public   MySqlCommandText As String
    Public UpdateConnectionString As String
    Public LicenseConnectionString As String
    Public ProStrukturaConnectionString As String

    'Public    CmdTimeout As Integer = 0
    Public cmd_test As New MySqlCommand
    Public con_test As New MySqlConnection

    Public DBRegFolder_ProStruktura As String = ""

    Public Shared db_prost As String = ""
    'Public   db_prefix_prost As String

#End Region


    Public Enum SelectDatabase
        ConDrop
        Progenerator
        Prostruktura
        Multiserver
        Updater
        License
    End Enum
    Public Structure ConnStringDef
        Friend MySqlConString As String
        Public TestServer As String
        Public Sub New(ByVal Optional constr As String = "",
                       ByVal Optional TestServer As String = "")
            MySqlConString = constr
            Me.TestServer = TestServer
        End Sub
    End Structure
    Public Sub GetDBValues()

        Try
            If Helper.KeyExist(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database") Then
                db_table_prost_settings = Helper_Convert.ConvertToString(Helper.RegistryReadValue(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database", "prost_settings"), False, "")
                If db_table_prost_settings = "" Then
                    db_table_prost_settings = "prost_settings"
                    Helper.RegistryWriteValue(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database", "prost_settings", db_table_prost_settings)
                End If
                db_table_condrop_Settings = db_table_prost_settings
                DBRegFolder_ProStruktura = Helper_Convert.ConvertToString(Helper.RegistryReadValue(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database", "DBRegFolder_ProStruktura"), False, "")

                If String.IsNullOrEmpty(DBRegFolder_ProStruktura) OrElse Not Helper.KeyExist(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database\" & DBRegFolder_ProStruktura) Then
                    Helper.RenameSubKey(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database", "prost_default_sicher", "prost_default")
                    DBRegFolder_ProStruktura = "prost_default"
                    Helper.RegistryWriteValue(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database", "DBRegFolder_ProStruktura", DBRegFolder_ProStruktura)
                End If

                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(Helper.RegistryReadValue(clsMain.RegistryHiveValue, clsMain.RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_prefix"), False, ""))
                db_prefix_prost = Helper_cCrypt.DecryptedString
                db_prefix = db_prefix_prost

                MySqlCommandText = "set net_write_timeout=99999; set net_read_timeout=99999;MultipleActiveResultSets=True"
                ProStrukturaConnectionString = "Server=" & host_prost & "; UID=" & user_prost & "; Password=" & pass_prost & "; Database=" & db_prost & "; Port=" & port_prost.ToString & ";Convert Zero Datetime=True;SslMode=none"

                db_table_prost_approval_checklist = db_prefix_prost & "_approval_checklist"
                db_table_prost_customers = db_prefix_prost & "_customers"
                db_table_prost_mail_placeholder = db_prefix_prost & "_mail_placeholder"
                db_table_prost_load_classes = db_prefix_prost & "_load_classes"
                db_table_prost_logs = db_prefix_prost & "_logs"
                db_table_prost_mail_recipients = db_prefix_prost & "_mail_recipients"
                db_table_prost_material = db_prefix_prost & "_material"
                db_table_prost_material_def = db_prefix_prost & "_material_def"
                db_table_prost_material_groups = db_prefix_prost & "_material_groups"
                db_table_prost_offices = db_prefix_prost & "_offices"
                db_table_prost_order_approval_checklist = db_prefix_prost & "_order_approval_checklist"
                db_table_prost_order_load_class = db_prefix_prost & "_order_load_class"
                db_table_prost_order_log = db_prefix_prost & "_order_log"
                db_table_prost_order_main = db_prefix_prost & "_order_main"
                db_table_prost_order_material = db_prefix_prost & "_order_material"
                db_table_prost_order_DirectedHours = db_prefix_prost & "_order_DirectedHours"
                db_table_prost_order_risk_assessment = db_prefix_prost & "_order_risk_assessment"
                db_table_prost_personal = db_prefix_prost & "_personal"
                db_table_prost_personal_groups = db_prefix_prost & "_personal_groups"
                db_table_prost_user = db_prefix_prost & "_user"
                db_table_prost_country = db_prefix_prost & "_country"
                db_table_prost_company = db_prefix_prost & "_company"
                db_table_prost_employment = db_prefix_prost & "_employment"
                db_table_prost_order_WorkDescription = db_prefix_prost & "_order_WorkDescription"
                db_table_prost_history = db_prefix_prost & "_history"
                db_table_prost_documents = db_prefix_prost & "_documents"

            Else



            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Function GetConnectionString(ByVal ConnectionString As String) As ConnStringDef
        Dim RetVal As New ConnStringDef
        RetVal.MySqlConString = ConnectionString
        Dim reg3 As Regex = New Regex("(Server=)(.*)(; UID.*)",
                                      RegexOptions.IgnoreCase Or RegexOptions.Singleline)
        Dim res3 As Match = reg3.Match(ConnectionString)
        If (res3.Success) Then
            RetVal.TestServer = res3.Groups(2).ToString
        End If
        Return RetVal
    End Function
    Public Sub ConnectionCheck(ByVal user As String, ByVal pass As String, ByVal host As String, ByVal db As String, ByVal port As Integer)
        Dim CheckResult As New Helper_CheckConnect.CheckResults
        Dim DbCredential As New Helper_CheckConnect.DbCredentials

        Try
            Helper_CheckConnect.CheckInternet = True
            Helper_CheckConnect.CheckRegistry = True
            Helper_CheckConnect.CheckDb = True

            DbCredential.user = user
            DbCredential.pass = pass
            DbCredential.host = host
            DbCredential.db = db
            DbCredential.port = port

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

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Function TestDbConnection(user As String, pass As String, host As String, db As String) As Boolean
        Dim result As Boolean = False
        Try
            If IsNothing(cmd_test.Connection) = False Then
                If cmd_test.Connection.State = ConnectionState.Open Then
                    con_test.Close()
                End If
            End If

            con_test.ConnectionString = "Server=" & host & "; UID=" & user & "; Password=" & pass & "; Database=" & db & ";Convert Zero Datetime=True"
            cmd_test = New MySqlCommand("set net_write_timeout=99999; set net_read_timeout=99999", con_test)
            '        cmd_test.Connection = con_test
            cmd_test.CommandTimeout = CmdTimeout
            con_test.Open()

            If cmd_test.Connection.State = ConnectionState.Open Then
                Helper_Logger.writelog(Level.Info, "Datenbankverbindung zu " & db & " wurde erfolgreich aufgebaut.")
                result = True
                con_test.Close()
            Else
                Helper_Logger.writelog(Level.Info, "Datenbankverbindung zu " & db & " konnte nicht aufgebaut werden.")
                result = False
            End If

            Return result
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function SelectCaseConnection(ByVal Connection As SelectDatabase) As ConnStringDef
        Dim RetVal As New ConnStringDef
        Select Case Connection
            'Case SelectDatabase.ConDrop
            '    ResVal = GetConnectionString(ConDropConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Progenerator
            '    ResVal = GetConnectionString(ProgenConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Multiserver
            '    ResVal = GetConnectionString(MultiserverConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Updater
            '    ResVal = GetConnectionString(UpdateConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.LizenzGenerator
            '    ResVal = GetConnectionString(LizenzGeneratorConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            Case SelectDatabase.License
                RetVal = GetConnectionString(LicenseConnectionString)
            Case SelectDatabase.Prostruktura
                RetVal = GetConnectionString(ProStrukturaConnectionString)
        End Select
        Return RetVal
    End Function
    Public Function GetDataBaseName(ByVal Connection As SelectDatabase) As String
        Dim RetVal As String = ""
        Select Case Connection
            'Case SelectDatabase.ConDrop
            '    ResVal = GetConnectionString(ConDropConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Progenerator
            '    ResVal = GetConnectionString(ProgenConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Multiserver
            '    ResVal = GetConnectionString(MultiserverConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.Updater
            '    ResVal = GetConnectionString(UpdateConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            'Case SelectDatabase.LizenzGenerator
            '    ResVal = GetConnectionString(LizenzGeneratorConnectionString)
            '    constr_ = ResVal.constr_
            '    TestServer = ResVal.TestServer
            Case SelectDatabase.License
                RetVal = "licgen_licenses"
            Case SelectDatabase.Prostruktura
                RetVal = db_prost
        End Select
        Return RetVal
    End Function


End Class
