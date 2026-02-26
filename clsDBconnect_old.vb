Option Strict On

Imports System.ComponentModel
Imports System.Reflection
Imports System.Text.RegularExpressions
Imports System.Threading
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports srm = System.Reflection.MethodBase

Public Class clsDBconnect
    Implements IDisposable
    Private ReadOnly managedResource As Component
    Private unmanagedResource As IntPtr
    Protected disposed As Boolean = False
    Friend Shared CmdTimeout As Integer = 0

    Friend Shared Sub GetDBValues()
        Dim cCrypt As cCrypt = New cCrypt
        Try
            If clsHelper.KeyExist(RegistryHiveValue, RegistryPath & "\Database") Then
                db_table_prost_settings = CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database", "prost_settings"), clsHelper.VarType.Type_String))
                If db_table_prost_settings = "" Then
                    db_table_prost_settings = "prost_settings"
                    rb = clsHelper.RegistryWriteValue(RegistryHiveValue, RegistryPath & "\Database", "prost_settings", db_table_prost_settings)
                End If
                db_table_condrop_Settings = db_table_prost_settings
                DBRegFolder_ProStruktura = CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database", "DBRegFolder_ProStruktura"), clsHelper.VarType.Type_String))

                If String.IsNullOrEmpty(DBRegFolder_ProStruktura) OrElse Not clsHelper.KeyExist(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura) Then
                    rb = clsHelper.RenameSubKey(RegistryHiveValue, RegistryPath & "\Database", "prost_default_sicher", "prost_default")
                    DBRegFolder_ProStruktura = "prost_default"
                    rb = clsHelper.RegistryWriteValue(RegistryHiveValue, RegistryPath & "\Database", "DBRegFolder_ProStruktura", DBRegFolder_ProStruktura)
                End If

                frmSplash.LblI_InfoText.Text = "DB-Einstellung: User"
                cCrypt.Decrypt(256, CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_User"), clsHelper.VarType.Type_String)))
                user_prost = cCrypt.DecryptedString
                frmSplash.LblI_InfoText.Text = "DB-Einstellung: Password"
                cCrypt.Decrypt(256, CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_Password"), clsHelper.VarType.Type_String)))
                pass_prost = cCrypt.DecryptedString
                frmSplash.LblI_InfoText.Text = "DB-Einstellung: Host"
                cCrypt.Decrypt(256, CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_Host"), clsHelper.VarType.Type_String)))
                host_prost = cCrypt.DecryptedString
                frmSplash.LblI_InfoText.Text = "DB-Einstellung: DB-Name"
                cCrypt.Decrypt(256, CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_Databasename"), clsHelper.VarType.Type_String)))
                db_prost = cCrypt.DecryptedString
                port_prost = CInt(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_Databaseport"), clsHelper.VarType.Type_Integer))
                If port_prost = 0 Then
                    port_prost = 3306
                End If

                frmSplash.LblI_InfoText.Text = "DB-Einstellung: prefix"
                cCrypt.Decrypt(256, CStr(clsHelper.Checkvar(clsHelper.RegistryReadValue(RegistryHiveValue, RegistryPath & "\Database\" & DBRegFolder_ProStruktura, "db_prefix"), clsHelper.VarType.Type_String)))
                db_prefix_prost = cCrypt.DecryptedString
                db_prefix = db_prefix_prost

                MySqlCommandText = "set net_write_timeout=99999; set net_read_timeout=99999;MultipleActiveResultSets=True"
                ProStrukturaConnectionString = "Server=" & host_prost & "; UID=" & user_prost & "; Password=" & pass_prost & "; Database=" & db_prost & "; Port=" & port_prost.ToString & ";Convert Zero Datetime=True"
                UpdateConnectionString = "Server=" & host_upd & "; UID=" & user_upd & "; Password=" & pass_upd & "; Database=" & db_upd & "; Port=" & port_prost.ToString & ";ConvertZeroDatetime=True;UseCompression=True;"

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

                frmSplash.LblI_InfoText.Text = "Tabellen eingelesen!"
            Else

                Call frmMain.BtnI_Settings_Click(Nothing, Nothing)
            End If
        Catch ex As Exception
            rb = clsError.HandleErrorCatch(ex, clsHelper.GetCallingProc(), srm.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, False)
            If clsHelper.IsIDE() Then Stop
        End Try
    End Sub
    Private Shared Function TestDbConnection(user As String, pass As String, host As String, db As String) As Boolean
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
                clsLogger.writelog(Level.Info, "Datenbankverbindung zu " & db & " wurde erfolgreich aufgebaut.")
                result = True
                con_test.Close()
            Else
                clsLogger.writelog(Level.Info, "Datenbankverbindung zu " & db & " konnte nicht aufgebaut werden.")
                result = False
            End If

            Return result
        Catch ex As Exception
            Return False
        End Try
    End Function

    Protected Overridable Overloads Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposed Then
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
        Me.disposed = True
    End Sub

#Region "Zustandsvariablen"

    Private cmd_ As New MySqlCommand
    Private con_ As New MySqlConnection
    Private constr_ As String = ""
    Private DBIsOpen_ As Boolean = False

    Public Enum SelectDatabase
        ConDrop
        Progenerator
        Prostruktura
        Multiserver
        Updater
        License
    End Enum

#End Region

#Region "Methoden"

    Public Function connect(Optional ByVal Connection As SelectDatabase = SelectDatabase.Prostruktura) As Boolean
        If Me.disposed Then
            Throw New ObjectDisposedException(Me.GetType().ToString, "This object has been disposed.")
        End If
        Dim TestServer As String = ""
        Try
            Select Case Connection
                Case SelectDatabase.Prostruktura
                    constr_ = ProStrukturaConnectionString
                    Dim reg1 As Regex = New Regex("(Server=)(.*)(; UID.*)",
                                                  RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                    Dim res1 As Match = reg1.Match(ProStrukturaConnectionString)
                    If (res1.Success) Then
                        TestServer = res1.Groups(2).ToString
                    End If
                Case SelectDatabase.Updater
                    constr_ = UpdateConnectionString
                    Dim reg3 As Regex = New Regex("(Server=)(.*)(; UID.*)",
                                                  RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                    Dim res3 As Match = reg3.Match(UpdateConnectionString)
                    If (res3.Success) Then
                        TestServer = res3.Groups(2).ToString
                    End If
                Case SelectDatabase.License
                    constr_ = LicenseConnectionString
                    Dim reg3 As Regex = New Regex("(Server=)(.*)(; UID.*)",
                                                  RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                    Dim res3 As Match = reg3.Match(LicenseConnectionString)
                    If (res3.Success) Then
                        TestServer = res3.Groups(2).ToString
                    End If
            End Select
            con_.ConnectionString = constr_
            cmd_ = New MySqlCommand(MySqlCommandText, con_)
            cmd_.CommandTimeout = CmdTimeout
            For I As Integer = 1 To 10
                Try
                    con_.Open()
                    DBIsOpen_ = True
                    Exit For
                Catch ex As Exception
                    Host4InternetTest = TestServer
                    con_.Dispose()
                    DBIsOpen_ = False
                    If ex.Message <> "Timeout in IO operation" Then
                        Throw
                    End If
                End Try
                clsHelper.wait(500)
            Next
        Catch ex As MySqlException
            Dim info As String = "Connectionstring: " & constr_ & vbCrLf
            info = info & "MySqlCommandText: " & MySqlCommandText
            rb = clsError.HandleErrorCatch(ex, clsHelper.GetCallingProc(), MethodBase.GetCurrentMethod().Name, Thread.CurrentThread.ManagedThreadId, False, True, info)
            DBIsOpen_ = False
        End Try
        'frmMain.IsDBConnected = DBIsOpen_
        Return DBIsOpen_
    End Function

    Public Sub close()
        If Me.disposed Then
            Throw New ObjectDisposedException(Me.GetType().ToString, "This object has been disposed.")
        End If
        cmd_.Dispose()
        con_.Close()
        con_.Dispose()
        Me.Dispose()
        'frmMain.IsDBConnected = DBIsOpen_
        DBIsOpen_ = False
    End Sub

#End Region

#Region "Eigenschaften"

    Public ReadOnly Property cmd() As MySqlCommand
        Get
            Return cmd_
        End Get
    End Property

    Public ReadOnly Property DBIsOpen() As Boolean
        Get
            Return DBIsOpen_
        End Get
    End Property

#End Region

#Region " IDisposable Support "
    ' Do not change or add Overridable to these methods.
    ' Put cleanup code in Dispose(ByVal disposing As Boolean).
    Public Overloads Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

    Protected Overrides Sub Finalize()
        Dispose(False)
        MyBase.Finalize()
    End Sub

#End Region
End Class
