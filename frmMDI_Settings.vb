Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Imports DevComponents.AdvTree
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports log4net
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports ADFScanner
Imports WIA
Imports System.Globalization
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Settings
    Private StillLoading As Boolean = True
    Private DBCheckOk As Boolean = False

#Region "Properties"

#End Region
#Region "Form"
    Private Sub frmMDI_Settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'If Me.MdiParent.MdiChildren.Length > 0 Then
        '    ActiveMdiChild.Close()
        'End If
        If Not IsNothing(Me.MdiParent.ActiveMdiChild) Then
            Me.MdiParent.ActiveMdiChild.Close()
        End If
        Me.Opacity = 0
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False

        End Using
        Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)

        Dim CurrentCulture As CultureInfo = CultureInfo.CurrentCulture
        Dim CurrentFirstDayOfWeek As Integer = CurrentCulture.DateTimeFormat.FirstDayOfWeek
        Dim WeekStartDay As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek"), CurrentFirstDayOfWeek)

        Dim allCultures As CultureInfo() = CultureInfo.GetCultures(CultureTypes.AllCultures)
        Cbb_Culture.Items.Clear()
        Cbb_SelectFirstDayOfWeek.Items.Clear()
        'Cbb_SelectFirstWeekOfYear.Items.Clear()

        '? Cultures laden
        Dim cbi As New ComboItem
        Dim cbis As New ComboItem
        '? Culture Infos laden
        For Each ci As CultureInfo In allCultures
            cbi = New ComboItem
            cbi.Text = ci.DisplayName
            cbi.Tag = ci.Name
            Cbb_Culture.Items.Add(cbi)
            If ci.Name = CurrentCulture.Name Then
                cbis = cbi
            End If
        Next
        Cbb_Culture.SelectedItem = cbis
        'Cbb_Culture.SelectedIndex = Cbb_Culture.FindString(CultureInfo.CurrentCulture.DisplayName)


        '? Wochentage laden
        'Dim Tage1 As Array = System.Enum.GetNames(GetType(FirstDayOfWeek))
        Dim Tage1 As Array = CurrentCulture.DateTimeFormat.DayNames
        Dim c As Integer = 0
        cbis = New ComboItem
        For Each fdow As Object In Tage1
            cbi = New ComboItem
            cbi.Text = fdow.ToString
            cbi.Tag = c
            Cbb_SelectFirstDayOfWeek.Items.Add(cbi)
            If c = CurrentFirstDayOfWeek Then
                cbis = cbi
            End If
            c += 1
        Next
        Cbb_SelectFirstDayOfWeek.SelectedItem = cbis

        '? CalendarWeekRule laden
        Dim cbi1 As New ComboItem
        Dim cbi2 As New ComboItem
        Dim cbi3 As New ComboItem

        cbi1.Text = "erster Tag"
        cbi1.Tag = 0
        cbi2.Text = "erste volle Woche"
        cbi2.Tag = 1
        cbi3.Text = "erste 4-Tageswoche"
        cbi3.Tag = 2
        Cbb_SelectFirstWeekOfYear.Items.Add(cbi1)
        Cbb_SelectFirstWeekOfYear.Items.Add(cbi2)
        Cbb_SelectFirstWeekOfYear.Items.Add(cbi3)
        Cbb_SelectFirstWeekOfYear.SelectedIndex = 0


        Me.WindowState = FormWindowState.Maximized
        Me.Show()
        Me.Opacity = 100
    End Sub
    Private Sub frmMDI_Settings_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        StillLoading = True
        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))
        Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
        Call InitForm()

        Btn_ViewPassword.Checked = False
        Tb_Settings_DbPwd.PasswordChar = CChar("*")
        Btn_ViewPassword.Image = My.Resources.eye_16

        StillLoading = False
        Using FormMain As New frmMain
            FormMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

            Me.Opacity = 1
            If FormMain.IsHandleCreated Then
                HelperLocal.CloseWaitForm = True
            End If

        End Using
        HelperLocal.CloseWaitForm = True

    End Sub
    Private Sub InitForm()
        Try
            If MainProgram.clsMain.LoggedOnUser.isAdmin Then
                LabelX122.Visible = True
                Swb_RegistryHive.Visible = True
            Else
                LabelX122.Visible = False
                Swb_RegistryHive.Visible = False
            End If

            Cbb_DayStartTime.Items.Clear()
            Cbb_DayEndTime.Items.Clear()
            For i As Integer = 0 To 23
                Dim cbi As New ComboItem
                cbi.Text = String.Format("{0:00}", i)
                Cbb_DayStartTime.Items.Add(cbi)
                Cbb_DayEndTime.Items.Add(cbi)
            Next

            Dim Minutes As New List(Of Integer)({1, 5, 10, 15, 30})
            For Each min As Integer In Minutes
                Dim cbi As New ComboItem
                cbi.Text = String.Format("{0:00}", min)
                Cbb_TimeSteps.Items.Add(cbi)
            Next
            Call LoadSettings()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Private Sub frmMDI_Settings_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
    End Sub

#End Region

    Private Sub LoadSettings()
        Dim c As Integer = 0
        Dim d As String = ""
        Dim query As String = ""
        Dim varKey As String = ""

        'Dim Local_ReturnConditionList As New List(Of ReturnConditionDef)
        Dim Local_ReturnActionList As New List(Of String)
        Helper_Invoke.Invoke_Me_Cursor(Me, Cursors.WaitCursor)
        Try
            StillLoading = True

            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SettingsSelectTemplate)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SettingsSelectTemplate)
            For Each est As eStyle In eStyle.GetValues(GetType(eStyle))
                If Not est.ToString.ToUpper.Contains("METRO") Then
                    Dim cbi As New ComboItem
                    cbi.Text = est.ToString
                    cbi.Tag = est
                    Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_SettingsSelectTemplate, cbi)
                End If
            Next
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SettingsSelectTemplate)

            '? Datenbankeinstellungen
            Helper_Invoke.Invoke_ComboBoxEx_by_Text(Cbb_SettingsSelectDbConfig, clsDBconnectLocal.DBRegFolder_ProStruktura.Replace("prost_", ""))

            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_User"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Settings_DbUser, Helper_cCrypt.DecryptedString)
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Password"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Settings_DbPwd, Helper_cCrypt.DecryptedString)
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Host"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Settings_DbHost, Helper_cCrypt.DecryptedString)
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Databasename"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Settings_DbName, Helper_cCrypt.DecryptedString)
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_prefix"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Settings_DbPrefix, Helper_cCrypt.DecryptedString)

            clsDBconnectLocal.db_prefix_prost = Tb_Settings_DbPrefix.Text
            clsDBconnectLocal.db_prost = Tb_Settings_DbName.Text

            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SettingsSelectPrinter)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SettingsSelectPrinter)
            For Each sPrinter As String In PrinterSettings.InstalledPrinters
                Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_SettingsSelectPrinter, sPrinter)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SettingsSelectPrinter)

            Using FormSplash As New frmSplash
                Helper_Invoke.Invoke_LabelItem_Text(FormSplash.LblI_InfoText, "Registry lesen")
            End Using

            'regkey = Registry.LocalMachine.OpenSubKey (MainProgram.clsMain.RegistryPath, False)
            Helper_Invoke.Invoke_Control_Text(Cbb_SettingsSelectPrinter, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Printer"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Cbb_SettingsPaperTray, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "PaperTray"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Cbb_SettingsSelectPaperSize, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Paper"), False, ""))

            Helper_Invoke.Invoke_Control_Text(Tb_Path_XLSX_Export, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_XLSX_Export"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Path_DLD_Export, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_DLD_Export"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Path_PDF_Export, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Path_Auswertung, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_Auswertung"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Path_OrderConfirm, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_OrderConfirm"), False, ""))
            Helper_Invoke.Invoke_CheckBoxX_Checked(RBtn_PathDate, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathDate"), False))
            Helper_Invoke.Invoke_CheckBoxX_Checked(RBtn_PathOrderId, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathOrder"), False))

            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_CreateDirSignedPDF, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateDirSignedPDF"), False))
            Helper_Invoke.Invoke_Control_Text(Tb_NameDirSignedPDF, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "NameDirSignedPDF"), False, ""))

            Dim LogLevel As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LogLevel"), False, "")
            Helper_Invoke.Invoke_Control_Text(Cbb_SettingsLogLevel, LogLevel)
            If LogLevel = "ALL" Then
                LogManager.GetRepository().Threshold = Level.All
            ElseIf LogLevel = "DEBUG" Then
                LogManager.GetRepository().Threshold = Level.Debug
            ElseIf LogLevel = "INFO" Then
                LogManager.GetRepository().Threshold = Level.Info
            ElseIf LogLevel = "WARN" Then
                LogManager.GetRepository().Threshold = Level.Warn
            ElseIf LogLevel = "ERROR" Then
                LogManager.GetRepository().Threshold = Level.Error
            ElseIf LogLevel = "FATAL" Then
                LogManager.GetRepository().Threshold = Level.Fatal
            ElseIf LogLevel = "OFF" Then
                LogManager.GetRepository().Threshold = Level.Off
            End If
            Helper_Invoke.Invoke_Control_Text(Cbb_SettingsLogSize, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LogSize"), False, ""))
            Helper_Invoke.Invoke_SwitchButton_Value(Sb_SoundOnOff, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Sound"), False))

            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_EnableMailTransport, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False))

            Dim Timer2Interval As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Timer2Interval"), 0)
            If Timer2Interval < 100 Then
                Timer2Interval = 300
            End If

            Helper_Invoke.Invoke_IntegerInput_Value(NumericUpDown11, Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SMTP_max_attachement"), 0))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_SmtpServer, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RelayServer"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_SmtpUser, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_User"), False, ""))
            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_Password"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_Pwd, Helper_cCrypt.DecryptedString)
            Helper_Invoke.Invoke_CheckBoxX_Checked(RadioButton1, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL"), False))
            Helper_Invoke.Invoke_CheckBoxX_Checked(RadioButton2, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL"), False))
            Helper_Invoke.Invoke_CheckBoxX_Checked(RadioButton3, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS"), False))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_SenderAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderAddress"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_SenderName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderName"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_RecAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RecipientAddress"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_RecName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RecipientName"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_RecCC, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_CC"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_RecBCC, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_BCC"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_NoSSL, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL_Port"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_SSL, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL_Port"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_SettingsMail_STARTTLS, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS_Port"), False, ""))

            Helper_Invoke.Invoke_CheckBoxX_Checked(RBtn_OrderIdYearContinuing, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId1"), False))
            Helper_Invoke.Invoke_CheckBoxX_Checked(RBtn_OrderIdContinuing, Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId2"), False))
            Helper_Invoke.Invoke_IntegerInput_Value(IntegerInput1, Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderContinuingFrom"), 0))
            Helper_Invoke.Invoke_IntegerInput_Value(IntegerInput3, Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits1"), 0))
            Helper_Invoke.Invoke_IntegerInput_Value(IntegerInput4, Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits2"), 0))


            Helper_Invoke.Invoke_Control_Text(Tb_OrderSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursSubject"), False, ""))
            Call HelperLocal.HtmlEditorText(Editor_Order,
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyHtml", Helper.VarTypeEnu.Type_String)),
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyText", Helper.VarTypeEnu.Type_String)))
            Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientAddress, CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientAddress", Helper.VarTypeEnu.Type_String)))
            Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientName, CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientName", Helper.VarTypeEnu.Type_String)))

            Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirmSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfSubject"), False, ""))
            Call HelperLocal.HtmlEditorText(Editor_OrderConfirm,
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyHtml", Helper.VarTypeEnu.Type_String)),
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyText", Helper.VarTypeEnu.Type_String)))
            Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientAddress"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientName"), False, ""))

            '! Tb_DldExportSubject
            Helper_Invoke.Invoke_Control_Text(Tb_DldExportSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldSubject"), False, ""))
            Call HelperLocal.HtmlEditorText(Editor_DldExport,
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyHtml", Helper.VarTypeEnu.Type_String)),
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyText", Helper.VarTypeEnu.Type_String)))
            Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientAddress"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientName"), False, ""))

            '! Tb_ReportingSubject
            Helper_Invoke.Invoke_Control_Text(Tb_ReportingSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingSubject"), False, ""))
            Call HelperLocal.HtmlEditorText(Editor_Reporting,
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyHtml", Helper.VarTypeEnu.Type_String)),
                                               CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyText", Helper.VarTypeEnu.Type_String)))
            Helper_Invoke.Invoke_Control_Text(Tb_Reporting_RecipientAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientAddress"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Tb_Reporting_RecipientName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientName"), False, ""))

            If Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadText"), False, "") = "" Then
                Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadText", "DodgerBlue")
            End If
            If Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadNumber"), False, "") = "" Then
                Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadNumber", "Crimson")
            End If
            If Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadParent"), False, "") = "" Then
                Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "TreeNodeColorUnreadParent", "Green")
            End If

            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_NewCustomerFillMaterial, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMaterial", Helper.VarTypeEnu.Type_Boolean)))
            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_NewCustomerFillMailText, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMailText", Helper.VarTypeEnu.Type_Boolean)))
            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_NewCustomerCreateCustomerId, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerCreateCustomerId", Helper.VarTypeEnu.Type_Boolean)))

            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_CheckBookingMaterial, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingMaterial", Helper.VarTypeEnu.Type_Boolean)))
            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_CheckBookingDirectedHour, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingDirectedHour", Helper.VarTypeEnu.Type_Boolean)))

            Helper_Invoke.Invoke_IntegerInput_Value(IntIn_RecentListLength, CInt(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "RecentListLength", Helper.VarTypeEnu.Type_Integer)))


            Using FormMain As New frmMain
                Dim style As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style"), False, "")
                If style <> "" AndAlso FormMain.StyleManager1.ManagerStyle.ToString <> style Then
                    FormMain.StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
                End If
                Helper_Invoke.Invoke_ComboBoxEx_SelectedText(Cbb_SettingsSelectTemplate, style)
                Dim ColorTint As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint"), 0)
                If Not IsNothing(ColorTint) Then
                    Helper_Invoke.Invoke_ColorPickerButton_SelectedColor(ColorPickerButton4, Color.FromArgb(ColorTint))
                    Dim OldColor As Color = FormMain.StyleManager1.ManagerColorTint
                    Helper_Invoke.Invoke_Control_BackColor(PictureBox3, Color.FromArgb(ColorTint))
                    FormMain.StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
                End If
            End Using

            If Helper.KeyExist(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database") Then
                Call InitDatabaseList()
            End If
            If Helper.IsIDE() Then
                Helper_Invoke.Invoke_Control_Visible(ChkB_ShowPasswords, True)
            Else
                Helper_Invoke.Invoke_Control_Visible(ChkB_ShowPasswords, False)
            End If

            Dim user As String = Tb_Settings_DbUser.Text
            Dim pass As String = Tb_Settings_DbPwd.Text
            Dim host As String = Tb_Settings_DbHost.Text
            Dim db As String = Tb_Settings_DbName.Text
            Dim TestResult As New Helper_CheckConnect.DBTestResult
            TestResult = Helper_CheckConnect.TestDbConnection(user, pass, host, db)
            Helper_Invoke.Invoke_Control_Text(Lbl_CeckDBResultText, TestResult.Message)
            If TestResult.Result Then
                Helper_Invoke.Invoke_Control_Text(Btn_SettingsTestDBConnection, "Anbindung OK!")
                Btn_SettingsTestDBConnection.Image = My.Resources.check_16
            Else
                Helper_Invoke.Invoke_Control_Text(Btn_SettingsTestDBConnection, "Anbindung testen")
                Btn_SettingsTestDBConnection.Image = My.Resources.cancel_16
            End If

            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSave, False)
            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSaveClose, False)

            Helper_Invoke.Invoke_Form_Text(Me, "Einstellungen")
            StillLoading = False
            If MainProgram.clsMain.LoggedOnUser.isUser Then
                Cbb_SettingsLogLevel.Enabled = False
                Cbb_SettingsLogSize.Enabled = False
                ChkB_ShowPasswords.Visible = False
                Btn_SettingsSendSystemTestMail.Visible = False
            End If
            If MainProgram.clsMain.LoggedOnUser.isAdmin Then
                Cbb_SettingsLogLevel.Enabled = True
                Cbb_SettingsLogSize.Enabled = True
                ChkB_ShowPasswords.Visible = False
                Btn_SettingsSendSystemTestMail.Visible = False
            End If
            If MainProgram.clsMain.LoggedOnUser.isSysAdmin Then
                Cbb_SettingsLogLevel.Enabled = True
                Cbb_SettingsLogSize.Enabled = True
                ChkB_ShowPasswords.Visible = False
                Btn_SettingsSendSystemTestMail.Visible = True
            End If
            If MainProgram.clsMain.LoggedOnUser.isDeveloper Then
                Cbb_SettingsLogLevel.Enabled = True
                Cbb_SettingsLogSize.Enabled = True
                ChkB_ShowPasswords.Visible = True
                Btn_SettingsSendSystemTestMail.Visible = True
            End If

            '! Platzhalter laden
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_DldExportMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_ReportingMailPlaceholder)

            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_DldExportMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_ReportingMailPlaceholder)

            For Each mp As clsLoadLists.MailPlaceholder In clsLoadLists.MailPlaceholderList
                Dim NewRowOrder As New GridRow
                NewRowOrder = Helper_SgcAddCell.addCell(NewRowOrder, mp.name, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowOrder = Helper_SgcAddCell.addCell(NewRowOrder, mp.placeholder, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowOrder.Tag = mp
                Dim NewRowOrderConfirm As New GridRow
                NewRowOrderConfirm = Helper_SgcAddCell.addCell(NewRowOrderConfirm, mp.name, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowOrderConfirm = Helper_SgcAddCell.addCell(NewRowOrderConfirm, mp.placeholder, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowOrderConfirm.Tag = mp
                Dim NewRowDldExport As New GridRow
                NewRowDldExport = Helper_SgcAddCell.addCell(NewRowDldExport, mp.name, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowDldExport = Helper_SgcAddCell.addCell(NewRowDldExport, mp.placeholder, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowDldExport.Tag = mp

                Dim NewRowReporting As New GridRow
                NewRowReporting = Helper_SgcAddCell.addCell(NewRowReporting, mp.name, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowReporting = Helper_SgcAddCell.addCell(NewRowReporting, mp.placeholder, "", True, Color.Black,,,,,,,,,, SuperGrid.Style.Alignment.MiddleLeft)
                NewRowReporting.Tag = mp

                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_OrderMailPlaceholder, NewRowOrder)
                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_OrderConfirmMailPlaceholder, NewRowOrderConfirm)
                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_DldExportMailPlaceholder, NewRowDldExport)
                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_ReportingMailPlaceholder, NewRowReporting)
            Next
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_DldExportMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_ReportingMailPlaceholder)

            '! Load Defaults from Customer 
            Dim cbil As New List(Of ComboItem)
            For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In clsLoadLists.CustomerList(True)
                Dim cbi As New ComboItem
                cbi.Text = Customer.display_name
                cbi.Tag = Customer
                cbil.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_LoadDefaultsFromCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_LoadDefaultsFromCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_LoadDefaultsFromCustomer, cbil)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_LoadDefaultsFromCustomer)

            Dim Searchfor As Integer = CInt(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CustomerCopyFrom", Helper.VarTypeEnu.Type_Integer))
            For Each cbi As ComboItem In Cbb_LoadDefaultsFromCustomer.Items
                Dim tagvalue As New TimeShare_SearchOrders.SearchOrders.CustomerData
                tagvalue = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                If tagvalue.customer_id = Searchfor Then
                    Cbb_LoadDefaultsFromCustomer.SelectedItem = cbi
                    Exit For
                End If
            Next

            Helper_Invoke.Invoke_Control_Text(Cbb_DayStartTime, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayStartTime"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Cbb_DayEndTime, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayEndTime"), False, ""))
            Helper_Invoke.Invoke_Control_Text(Cbb_TimeSteps, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayTimeStep"), False, ""))

            Dim rb As Boolean = DbTesting(True)
            If rb Then
                Btn_SettingsSave.Enabled = True
                Btn_SettingsSaveClose.Enabled = True
                Cbb_LoadDefaultsFromCustomer.Enabled = True
                Btn_LoadDefaultsFromCustomer.Enabled = True
            Else
                Btn_SettingsSave.Enabled = False
                Btn_SettingsSaveClose.Enabled = False
                Cbb_LoadDefaultsFromCustomer.Enabled = False
                Btn_LoadDefaultsFromCustomer.Enabled = False
            End If

            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_Search4Update, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Search4Updates", Helper.VarTypeEnu.Type_Boolean)))
            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_UpdateIncludesAlpha, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesAlphaUpdates", Helper.VarTypeEnu.Type_Boolean)))
            Helper_Invoke.Invoke_SwitchButton_Value(SwBtn_UpdateIncludesBeta, CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesBetaUpdates", Helper.VarTypeEnu.Type_Boolean)))

            '? Scannereinstellungen laden
            Dim DefaultScanner As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Scanner", "DefaultScannerName"), False, "")
            Lba_ScannerList.BeginUpdate()
            Lba_ScannerList.Items.Clear()

            Dim Scanner As New ADFScan()
            Dim DeviceList As New List(Of DeviceInfo)
            DeviceList = Scanner.DeviceList
            For Each Device As DeviceInfo In DeviceList
                Dim Lbi As New ListBoxItem
                Dim deviceName As String = ""
                For Each p As WIA.Property In Device.Properties
                    If p.Name = "Name" Then
                        deviceName = p.Value.ToString()
                        If DefaultScanner = deviceName Then
                            Lbi.Symbol = ChrW(&HF046)
                            Lbi.SymbolColor = Color.Green
                        Else
                            Lbi.Symbol = ChrW(&HF096)
                            Lbi.SymbolColor = Color.Silver
                        End If
                        Lbi.Text = deviceName
                        Lbi.Tag = Device
                        Lba_ScannerList.Items.Add(Lbi)
                    End If
                Next
            Next
            Lba_ScannerList.EndUpdate()


            '? Laden beendet...
            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSave, False)
            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSaveClose, False)
            Helper_Invoke.Invoke_Form_Text(Me, "Einstellungen")

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Helper_Invoke.Invoke_Me_Cursor(Me, Cursors.Default)
    End Sub
    Private Sub SaveSettings()

        Dim query As String = ""

        Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSave, False)
        Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSaveClose, False)

        Try
            Helper_Invoke.Invoke_Me_Cursor(Me, Cursors.WaitCursor)
            Helper_Invoke.Invoke_Form_Text(Me, "Einstellungen")

            clsDBconnectLocal.DBRegFolder_ProStruktura = "prost_" & Cbb_SettingsSelectDbConfig.Text
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", "DBRegFolder_ProStruktura", clsDBconnectLocal.DBRegFolder_ProStruktura)

            Helper_cCrypt.Encrypt(256, Tb_Settings_DbUser.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_User", Helper_cCrypt.EncryptedString)
            Helper_cCrypt.Encrypt(256, Tb_Settings_DbPwd.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Password", Helper_cCrypt.EncryptedString)
            Helper_cCrypt.Encrypt(256, Tb_Settings_DbHost.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Host", Helper_cCrypt.EncryptedString)
            Helper_cCrypt.Encrypt(256, Tb_Settings_DbName.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Databasename", Helper_cCrypt.EncryptedString)
            Helper_cCrypt.Encrypt(256, Tb_Settings_DbPrefix.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_prefix", Helper_cCrypt.EncryptedString)

            Helper_cCrypt.Decrypt(256, helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_prefix").ToString)
            clsDBconnectLocal.db_prefix_prost = Helper_cCrypt.DecryptedString
            Helper_cCrypt.Decrypt(256, helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Databasename").ToString)
            clsDBconnectLocal.db_prost = Helper_cCrypt.DecryptedString

            Call clsDBconnectLocal.GetDBValues()
            Call InitDatabaseList()
            MainProgram.clsMain.MainWindowTitle = MainProgram.clsMain.MainTitle & " (DB: " & clsDBconnectLocal.DBRegFolder_ProStruktura.Replace("prost_", "") & ")"
            MainProgram.clsMain.MainWindowTitle = MainProgram.clsMain.MainWindowTitle

            Dim rk As RegistryKey = Helper.RegistryCreateSubKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Printer", Cbb_SettingsSelectPrinter.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "PaperTray", Cbb_SettingsPaperTray.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Printer", "Paper", Cbb_SettingsSelectPaperSize.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_XLSX_Export", Tb_Path_XLSX_Export.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_DLD_Export", Tb_Path_DLD_Export.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export", Tb_Path_PDF_Export.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_OrderConfirm", Tb_Path_OrderConfirm.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_Auswertung", Tb_Path_Auswertung.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathDate", RBtn_PathDate.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathOrder", RBtn_PathOrderId.Checked)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateDirSignedPDF", SwBtn_CreateDirSignedPDF.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "NameDirSignedPDF", Tb_NameDirSignedPDF.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId1", RBtn_OrderIdYearContinuing.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderId2", RBtn_OrderIdContinuing.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderContinuingFrom", IntegerInput1.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits1", IntegerInput3.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreateOrderDigits2", IntegerInput4.Value)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Sound", Sb_SoundOnOff.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail", SwBtn_EnableMailTransport.Value)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LogLevel", Cbb_SettingsLogLevel.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "LogSize", Cbb_SettingsLogSize.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SMTP_max_attachement", NumericUpDown11.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RelayServer", Tb_SettingsMail_SmtpServer.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL_Port", Tb_SettingsMail_NoSSL.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL_Port", Tb_SettingsMail_SSL.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS_Port", Tb_SettingsMail_STARTTLS.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_User", Tb_SettingsMail_SmtpUser.Text)
            Helper_cCrypt.Encrypt(256, Tb_SettingsMail_Pwd.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_Password", Helper_cCrypt.EncryptedString)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL", RadioButton1.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL", RadioButton2.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS", RadioButton3.Checked)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderAddress", Tb_SettingsMail_SenderAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderName", Tb_SettingsMail_SenderName.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RecipientAddress", Tb_SettingsMail_RecAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RecipientName", Tb_SettingsMail_RecName.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_CC", Tb_SettingsMail_RecCC.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_BCC", Tb_SettingsMail_RecBCC.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style", Cbb_SettingsSelectTemplate.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint", ColorPickerButton4.SelectedColor.ToArgb)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursSubject", Tb_OrderSubject.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyText", Editor_Order.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyHtml", Editor_Order.Html)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientAddress", Tb_Order_RecipientAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientName", Tb_Order_RecipientName.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfSubject", Tb_OrderConfirmSubject.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyText", Editor_OrderConfirm.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyHtml", Editor_OrderConfirm.Html)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientAddress", Tb_OrderConfirm_RecipientAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientName", Tb_OrderConfirm_RecipientName.Text)

            '! Tb_DldExportSubject
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldSubject", Tb_DldExportSubject.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyText", Editor_DldExport.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyHtml", Editor_DldExport.Html)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientAddress", Tb_DldExport_RecipientAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientName", Tb_DldExport_RecipientName.Text)

            '! Tb_ReportingSubject
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingSubject", Tb_ReportingSubject.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyText", Editor_Reporting.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyHtml", Editor_Reporting.Html)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientAddress", Tb_Reporting_RecipientAddress.Text)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingRecipientName", Tb_Reporting_RecipientName.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMaterial", SwBtn_NewCustomerFillMaterial.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMailText", SwBtn_NewCustomerFillMailText.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerCreateCustomerId", SwBtn_NewCustomerCreateCustomerId.Value)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingMaterial", SwBtn_CheckBookingMaterial.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingDirectedHour", SwBtn_CheckBookingDirectedHour.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "RecentListLength", IntIn_RecentListLength.Value)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayStartTime", String.Format("{0:00}", Cbb_DayStartTime.Text))
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayEndTime", String.Format("{0:00}", Cbb_DayEndTime.Text))
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "DayTimeStep", Cbb_TimeSteps.Text)

            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Search4Updates", SwBtn_Search4Update.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesAlphaUpdates", SwBtn_UpdateIncludesAlpha.Value)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "IncludesBetaUpdates", SwBtn_UpdateIncludesBeta.Value)

            Dim cbi As New ComboItem
            cbi = CType(Cbb_Culture.SelectedItem, ComboItem)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "SelectedCulture", cbi.Tag.ToString)
            Dim cc As String = cbi.Tag.ToString
            cbi = New ComboItem
            cbi = CType(Cbb_SelectFirstDayOfWeek.SelectedItem, ComboItem)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek", CInt(cbi.Tag))
            cbi = New ComboItem
            cbi = CType(Cbb_SelectFirstWeekOfYear.SelectedItem, ComboItem)
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule", CInt(cbi.Tag))

            Dim culture As CultureInfo = CultureInfo.CurrentCulture
            If culture.Name <> cc Then
                culture = CultureInfo.CreateSpecificCulture(cc)
            End If

            Dim dateTimeInfo As New DateTimeFormatInfo()
            ' Defining various date and time formats.
            dateTimeInfo = culture.DateTimeFormat
            dateTimeInfo.CalendarWeekRule = CType(Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CalendarWeekRule"), 0), CalendarWeekRule)
            dateTimeInfo.FirstDayOfWeek = CType(Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "FirstDayOfWeek"), 0), DayOfWeek)
            ' Setting application wide date time format.
            culture.DateTimeFormat = dateTimeInfo

            CultureInfo.CurrentCulture = culture

            '? Scannereinstellungen laden
            Dim DefaultScannerFound As Boolean = False
            For Each lbi As ListBoxItem In Lba_ScannerList.Items
                If lbi.Symbol = ChrW(&HF046) Then
                    Dim DefaultScanner As String = lbi.Text
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Scanner", "DefaultScannerName", DefaultScanner)
                    DefaultScannerFound = True
                    Exit For
                End If
            Next
            If Not DefaultScannerFound Then
                Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Scanner", "DefaultScannerName", "")
            End If

            Call frmMain.LoadCompanyData()

            '? Speichern beendet
            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSave, False)
            Helper_Invoke.Invoke_Control_Enabled(Btn_SettingsSaveClose, False)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Helper_Invoke.Invoke_Form_Text(Me, "Einstellungen")
        Helper_Invoke.Invoke_Me_Cursor(Me, Cursors.Default)

    End Sub
    Private Sub Btn_SettingsTestDBConnection_Click(sender As Object, e As EventArgs) Handles Btn_SettingsTestDBConnection.Click
        Dim rb As Boolean = DbTesting(True)
        If rb Then
            Btn_SettingsSave.Enabled = True
            Btn_SettingsSaveClose.Enabled = True
            Cbb_LoadDefaultsFromCustomer.Enabled = True
            Btn_LoadDefaultsFromCustomer.Enabled = True
        Else
            Btn_SettingsSave.Enabled = False
            Btn_SettingsSaveClose.Enabled = False
            Cbb_LoadDefaultsFromCustomer.Enabled = False
            Btn_LoadDefaultsFromCustomer.Enabled = False
        End If
    End Sub
    Private Sub SettingsChanged()
        If Not StillLoading Then
            Dim rb As Boolean = DbTesting(True)
            If rb Then
                Btn_SettingsSave.Enabled = True
                Btn_SettingsSaveClose.Enabled = True
                Cbb_LoadDefaultsFromCustomer.Enabled = True
                Btn_LoadDefaultsFromCustomer.Enabled = True
            Else
                Btn_SettingsSave.Enabled = False
                Btn_SettingsSaveClose.Enabled = False
                Cbb_LoadDefaultsFromCustomer.Enabled = False
                Btn_LoadDefaultsFromCustomer.Enabled = False
            End If
            'Btn_SettingsSave.Enabled = True
            'Cbb_LoadDefaultsFromCustomer.Enabled = True
            'Btn_LoadDefaultsFromCustomer.Enabled = True
            Helper_Invoke.Invoke_Form_Text(Me, "Einstellungen (*)")
        End If

    End Sub
    Private Sub Btn_LoadDefaultsFromCustomer_Click(sender As Object, e As EventArgs) Handles Btn_LoadDefaultsFromCustomer.Click
        Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Dim query_fsbldfcc1p As String = ""
        Dim CustomerSelect As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Try
            Dim cbi As New ComboItem
            cbi = CType(Cbb_LoadDefaultsFromCustomer.SelectedItem, ComboItem)
            CustomerSelect = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)


            Using fsbldfcc1p As New clsDBconnect
                If fsbldfcc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fsbldfcc1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                    query_fsbldfcc1p = query_fsbldfcc1p & "`customer_id` = ?customer_id? "
                    query_fsbldfcc1p = query_fsbldfcc1p & ";"
                    fsbldfcc1p.cmd.CommandText = query_fsbldfcc1p
                    fsbldfcc1p.cmd.Parameters.Clear()
                    fsbldfcc1p.cmd.Parameters.AddWithValue("?customer_id?", CustomerSelect.customer_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fsbldfcc1p))
                    Using reader_fsbldfcc1p As MySqlDataReader = fsbldfcc1p.cmd.ExecuteReader
                        While reader_fsbldfcc1p.Read()
                            Application.DoEvents()
                            Customer.id = Helper_Convert.ConvertToInteger(reader_fsbldfcc1p("id"), 0)
                            Customer.office_id = Helper_Convert.ConvertToInteger(reader_fsbldfcc1p("office_id"), 0)
                            Customer.customer_id = Helper_Convert.ConvertToInteger(reader_fsbldfcc1p("customer_id"), 0)
                            Customer.vendor_id = Helper_Convert.ConvertToString(reader_fsbldfcc1p("vendor_id"), False, "")
                            Customer.order_pos_nr = Helper_Convert.ConvertToInteger(reader_fsbldfcc1p("order_pos_nr"), 0)
                            Customer.display_name = Helper_Convert.ConvertToString(reader_fsbldfcc1p("display_name"), False, "")
                            Customer.firmenname = Helper_Convert.ConvertToString(reader_fsbldfcc1p("firmenname"), False, "")
                            Customer.strasse = Helper_Convert.ConvertToString(reader_fsbldfcc1p("strasse"), False, "")
                            Customer.plz = Helper_Convert.ConvertToString(reader_fsbldfcc1p("plz"), False, "")
                            Customer.ort = Helper_Convert.ConvertToString(reader_fsbldfcc1p("ort"), False, "")
                            Customer.land = Helper_Convert.ConvertToString(reader_fsbldfcc1p("Land"), False, "")
                            Customer.email = Helper_Convert.ConvertToString(reader_fsbldfcc1p("email"), False, "")
                            Customer.telefon = Helper_Convert.ConvertToString(reader_fsbldfcc1p("telefon"), False, "")
                            Customer.anspr_name = Helper_Convert.ConvertToString(reader_fsbldfcc1p("anspr_name"), False, "")
                            Customer.anspr_telefon = Helper_Convert.ConvertToString(reader_fsbldfcc1p("anspr_telefon"), False, "")
                            Customer.anspr_mobil = Helper_Convert.ConvertToString(reader_fsbldfcc1p("anspr_mobil"), False, "")
                            Customer.anspr_email = Helper_Convert.ConvertToString(reader_fsbldfcc1p("anspr_email"), False, "")
                            Customer.mail_orderaddress = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderaddress"), False, "")
                            Customer.mail_orderconfirmaddress = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderconfirmaddress"), False, "")
                            Customer.mail_dldaddress = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_dldaddress"), False, "")
                            Customer.mail_ordername = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_ordername"), False, "")
                            Customer.mail_orderconfirmname = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderconfirmname"), False, "")
                            Customer.mail_dldname = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_dldname"), False, "")
                            Customer.mail_freigabe = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_freigabe"), False, "")
                            Customer.mail_aufmass = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_aufmass"), False, "")
                            Customer.OpeningHours = Helper_Convert.ConvertToString(reader_fsbldfcc1p("OpeningHours"), False, "")
                            Customer.deputy = Helper_Convert.ConvertToString(reader_fsbldfcc1p("deputy"), False, "")
                            Customer.mail_order_subject = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_order_subject"), False, "")
                            Customer.mail_order_body_text = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_order_body_text"), False, "")
                            Customer.mail_order_body_html = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_order_body_html"), False, "")
                            Customer.mail_orderconfirm_subject = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderconfirm_subject"), False, "")
                            Customer.mail_orderconfirm_body_text = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderconfirm_body_text"), False, "")
                            Customer.mail_orderconfirm_body_html = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_orderconfirm_body_html"), False, "")
                            Customer.mail_dldexport_subject = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_dldexport_subject"), False, "")
                            Customer.mail_dldexport_body_text = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_dldexport_body_text"), False, "")
                            Customer.mail_dldexport_body_html = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_dldexport_body_html"), False, "")

                            Customer.mail_reporting_subject = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_reporting_subject"), False, "")
                            Customer.mail_reporting_body_text = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_reporting_body_text"), False, "")
                            Customer.mail_reporting_body_html = Helper_Convert.ConvertToString(reader_fsbldfcc1p("mail_reporting_body_html"), False, "")

                        End While
                    End Using
                End If
            End Using
            Tb_OrderSubject.Text = Customer.mail_order_subject
            Call HelperLocal.HtmlEditorText(Editor_Order,
                                               Customer.mail_order_body_html,
                                               Customer.mail_order_body_text)

            Tb_OrderConfirmSubject.Text = Customer.mail_orderconfirm_subject
            Call HelperLocal.HtmlEditorText(Editor_OrderConfirm,
                                               Customer.mail_orderconfirm_body_html,
                                               Customer.mail_orderconfirm_body_text)

            Tb_DldExportSubject.Text = Customer.mail_dldexport_subject
            Call HelperLocal.HtmlEditorText(Editor_DldExport,
                                               Customer.mail_dldexport_body_html,
                                               Customer.mail_dldexport_body_text)

            Tb_ReportingSubject.Text = Customer.mail_reporting_subject
            Call HelperLocal.HtmlEditorText(Editor_Reporting,
                                               Customer.mail_reporting_body_html,
                                               Customer.mail_reporting_body_text)

            Tb_Order_RecipientAddress.Text = Customer.mail_orderaddress
            Tb_Order_RecipientName.Text = Customer.mail_ordername
            Tb_OrderConfirm_RecipientAddress.Text = Customer.mail_orderconfirmaddress
            Tb_OrderConfirm_RecipientName.Text = Customer.mail_orderconfirmname
            Tb_DldExport_RecipientAddress.Text = Customer.mail_dldaddress
            Tb_DldExport_RecipientName.Text = Customer.mail_dldname

            Tb_Reporting_RecipientAddress.Text = Customer.mail_reportingaddress
            Tb_Reporting_RecipientName.Text = Customer.mail_reportingname

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Stc_Settings_SelectedTabChanged(sender As Object, e As SuperTabStripSelectedTabChangedEventArgs) Handles Stc_Settings.SelectedTabChanged
        If e.NewValue.Name = "Sti_Settings_Database" Then
            Dim rb As Boolean = DbTesting(True)
            If rb Then
                Btn_SettingsSave.Enabled = True
                Btn_SettingsSaveClose.Enabled = True
                Cbb_LoadDefaultsFromCustomer.Enabled = True
                Btn_LoadDefaultsFromCustomer.Enabled = True
            Else
                Btn_SettingsSave.Enabled = False
                Btn_SettingsSaveClose.Enabled = False
                Cbb_LoadDefaultsFromCustomer.Enabled = False
                Btn_LoadDefaultsFromCustomer.Enabled = False
            End If
        End If
    End Sub
    Private Function DbTesting(Optional ByVal BtnClicked As Boolean = False) As Boolean
        If Tb_Settings_DbHost.Text <> "" AndAlso
           Tb_Settings_DbUser.Text <> "" AndAlso
           Tb_Settings_DbPwd.Text <> "" AndAlso
           Tb_Settings_DbName.Text <> "" AndAlso
           Tb_Settings_DbPrefix.Text <> "" AndAlso
           (Not CBool(Lbl_CeckDBResultSymbol.Tag) OrElse BtnClicked) Then
            If DoDbTest() Then
                If Btn_SettingsTestDBConnection.Text = "Anbindung OK!" Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Private Function DoDbTest() As Boolean
        If Not MainProgram.clsMain.StartupComplete Then
            Return False
            Exit Function
        End If
        Dim user As String = Tb_Settings_DbUser.Text
        Dim pass As String = Tb_Settings_DbPwd.Text
        Dim host As String = Tb_Settings_DbHost.Text
        Dim db As String = Tb_Settings_DbName.Text
        Dim TestResult As New Helper_CheckConnect.DBTestResult
        TestResult = Helper_CheckConnect.TestDbConnection(user, pass, host, db)
        Lbl_CeckDBResultText.Text = TestResult.Message
        Lbl_CeckDBResultSymbol.SymbolColor = TestResult.SymbolColor
        Lbl_CeckDBResultSymbol.Symbol = TestResult.Symbol
        If TestResult.Result Then
            Btn_SettingsTestDBConnection.Text = "Anbindung OK!"
            Btn_SettingsTestDBConnection.Image = My.Resources.check_16
            Lbl_CeckDBResultSymbol.Tag = True
            DBCheckOk = True
        Else
            Btn_SettingsTestDBConnection.Text = "Anbindung testen"
            DBCheckOk = False
            Lbl_CeckDBResultSymbol.Tag = False
            Btn_SettingsTestDBConnection.Image = My.Resources.cancel_16
        End If
        Return DBCheckOk
    End Function
    Private Sub Cbb_SettingsSelectDbConfig_SelectedIndexChanged1(sender As Object, e As EventArgs) Handles Cbb_SettingsSelectDbConfig.SelectedIndexChanged
        If StillLoading Then
            Exit Sub
        End If

        clsDBconnectLocal.DBRegFolder_ProStruktura = "prost_" & Cbb_SettingsSelectDbConfig.Text
        'Cbb_SettingsSelectDbConfig.Text = clsDBconnectLocal. DBRegFolder_ProStruktura.Replace("prost_", "")
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_User"), False, ""))
        Tb_Settings_DbUser.Text = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Password"), False, ""))
        Tb_Settings_DbPwd.Text = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Host"), False, ""))
        Tb_Settings_DbHost.Text = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Databasename"), False, ""))
        Tb_Settings_DbName.Text = Helper_cCrypt.DecryptedString
        Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_prefix"), False, ""))
        Tb_Settings_DbPrefix.Text = Helper_cCrypt.DecryptedString

        Btn_SettingsTestDBConnection.Enabled = True
        Btn_SettingsTestDBConnection.Image = My.Resources.cancel_16
        Btn_SettingsTestDBConnection.Text = "Anbindung testen"
        If Cbb_SettingsSelectDbConfig.Text = "Default" Then
            Btn_SettingsDBDeleteConfig.Enabled = False
        Else
            Btn_SettingsDBDeleteConfig.Enabled = True
        End If
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsSelectTemplate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SettingsSelectTemplate.SelectedIndexChanged
        Using FormMain As New frmMain
            If Cbb_SettingsSelectTemplate.SelectedItem.ToString <> "" AndAlso FormMain.StyleManager1.ManagerStyle.ToString <> Cbb_SettingsSelectTemplate.SelectedItem.ToString Then
                Dim cbi As New ComboItem
                cbi = CType(Cbb_SettingsSelectTemplate.SelectedItem, ComboItem)
                FormMain.StyleManager1.ManagerStyle = CType(cbi.Tag, eStyle)
            End If
            Call SettingsChanged()
        End Using
    End Sub
    Private Sub InitDatabaseList()
        Dim ProStrukturaDBConfigs As New List(Of String)
        ProStrukturaDBConfigs = Helper.RegistryReadSubKeys(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", "prost_")
        Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SettingsSelectDbConfig)
        Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SettingsSelectDbConfig)
        For Each db As String In ProStrukturaDBConfigs
            Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_SettingsSelectDbConfig, db.Replace("prost_", ""))
        Next
        Helper_Invoke.Invoke_ComboBoxEx_by_Text(Cbb_SettingsSelectDbConfig, clsDBconnectLocal.DBRegFolder_ProStruktura.Replace("prost_", ""))
        Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SettingsSelectDbConfig)
    End Sub
    Private Sub Sb_SoundOnOff_ValueChanged(sender As Object, e As EventArgs) Handles Sb_SoundOnOff.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsSelectPrinter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SettingsSelectPrinter.SelectedIndexChanged
        Dim prtlist As New PrintDocument()
        Dim cbi As New ComboItem
        cbi = CType(Cbb_SettingsSelectPrinter.SelectedItem, ComboItem)
        prtlist.PrinterSettings.PrinterName = cbi.Text
        Dim pTray As New PaperSource
        Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SettingsPaperTray)
        Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SettingsPaperTray)
        For Each pTray In prtlist.PrinterSettings.PaperSources
            Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_SettingsPaperTray, pTray.SourceName)
        Next
        Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SettingsPaperTray)

        Dim pSize As New PaperSize
        Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SettingsSelectPaperSize)
        Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SettingsSelectPaperSize)
        For Each pSize In prtlist.PrinterSettings.PaperSizes
            Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cbb_SettingsSelectPaperSize, pSize.PaperName)
        Next
        Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SettingsSelectPaperSize)
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsSelectPaperSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SettingsSelectPaperSize.SelectedIndexChanged
        Call SettingsChanged()
    End Sub
    Private Sub ColorPickerButton4_SelectedColorChanged(sender As Object, e As EventArgs) Handles ColorPickerButton4.SelectedColorChanged
        Using FormMain As New frmMain
            FormMain.StyleManager1.ManagerColorTint = ColorPickerButton4.SelectedColor
            Helper_Invoke.Invoke_PictureBox_BackColor(PictureBox3, ColorPickerButton4.SelectedColor)
            Call SettingsChanged()
        End Using
    End Sub
    Private Sub Btn_SettingsResetColors_Click(sender As Object, e As EventArgs) Handles Btn_SettingsResetColors.Click
        Using FormMain As New frmMain
            FormMain.StyleManager1.ManagerColorTint = Color.FromArgb(0)
            Helper_Invoke.Invoke_ColorPickerButton_SelectedColor(ColorPickerButton4, Color.FromArgb(0))
            FormMain.StyleManager1.ManagerStyle = eStyle.Office2010Blue
            Helper_Invoke.Invoke_PictureBox_BackColor(PictureBox3, Color.Transparent)
            Helper_Invoke.Invoke_ComboBoxEx_Text(Cbb_SettingsSelectTemplate, eStyle.Office2010Blue.ToString)
            Call SettingsChanged()
        End Using
    End Sub
    Private Sub Tb_Path_DLD_Export_TextChanged(sender As Object, e As EventArgs) Handles Tb_Path_DLD_Export.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Path_XLSX_Export_TextChanged(sender As Object, e As EventArgs) Handles Tb_Path_XLSX_Export.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Btn_SaveDLDExportPath_Click(sender As System.Object, e As System.EventArgs) Handles Btn_SaveDLDExportPath.Click
        If Trim(Tb_Path_DLD_Export.Text) <> "" AndAlso Directory.Exists(Tb_Path_DLD_Export.Text) Then
            FolderBrowserDialog1.SelectedPath = Tb_Path_DLD_Export.Text
        Else
            FolderBrowserDialog1.SelectedPath = Helper.GetAppPath()
        End If
        If FolderBrowserDialog1.ShowDialog = DialogResult.OK Then
            Tb_Path_DLD_Export.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
    Private Sub Btn_SaveXLSXExportPath_Click(sender As Object, e As EventArgs) Handles Btn_SaveXLSXExportPath.Click
        If Trim(Tb_Path_XLSX_Export.Text) <> "" AndAlso Directory.Exists(Tb_Path_XLSX_Export.Text) Then
            FolderBrowserDialog1.SelectedPath = Tb_Path_XLSX_Export.Text
        Else
            FolderBrowserDialog1.SelectedPath = Helper.GetAppPath()
        End If
        If FolderBrowserDialog1.ShowDialog = DialogResult.OK Then
            Tb_Path_XLSX_Export.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
    Private Sub Btn_SavePDFExportPath_Click(sender As Object, e As EventArgs) Handles Btn_SavePDFExportPath.Click
        If Trim(Tb_Path_PDF_Export.Text) <> "" AndAlso Directory.Exists(Tb_Path_PDF_Export.Text) Then
            FolderBrowserDialog1.SelectedPath = Tb_Path_PDF_Export.Text
        Else
            FolderBrowserDialog1.SelectedPath = Helper.GetAppPath()
        End If
        If FolderBrowserDialog1.ShowDialog = DialogResult.OK Then
            Tb_Path_PDF_Export.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
    Private Sub Tb_Path_Auswertung_TextChanged(sender As Object, e As EventArgs) Handles Tb_Path_Auswertung.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Path_OrderConfirm_TextChanged(sender As Object, e As EventArgs) Handles Tb_Path_OrderConfirm.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsPaperTray_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SettingsPaperTray.SelectedIndexChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Path_PDF_Export_TextChanged(sender As Object, e As EventArgs) Handles Tb_Path_PDF_Export.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Btn_SaveReportingPath_Click(sender As System.Object, e As System.EventArgs) Handles Btn_SaveReportingPath.Click
        If Trim(Tb_Path_Auswertung.Text) <> "" AndAlso Directory.Exists(Tb_Path_Auswertung.Text) Then
            FolderBrowserDialog1.SelectedPath = Tb_Path_Auswertung.Text
        Else
            FolderBrowserDialog1.SelectedPath = Helper.GetAppPath()
        End If
        If FolderBrowserDialog1.ShowDialog = DialogResult.OK Then
            Tb_Path_Auswertung.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
    Private Sub Btn_SaveOrderConfirmPath_Click(sender As System.Object, e As System.EventArgs) Handles Btn_SaveOrderConfirmPath.Click
        If Trim(Tb_Path_OrderConfirm.Text) <> "" AndAlso Directory.Exists(Tb_Path_OrderConfirm.Text) Then
            FolderBrowserDialog1.SelectedPath = Tb_Path_OrderConfirm.Text
        Else
            FolderBrowserDialog1.SelectedPath = Helper.GetAppPath()
        End If
        If FolderBrowserDialog1.ShowDialog = DialogResult.OK Then
            Tb_Path_OrderConfirm.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
    Private Sub SwBtn_EnableMailTransport_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_EnableMailTransport.ValueChanged
        If SwBtn_EnableMailTransport.Value Then
            Btn_SettingsSendSystemTestMail.Enabled = True
            Btn_SettingsSendTestMail.Enabled = True
        Else
            Btn_SettingsSendSystemTestMail.Enabled = False
            Btn_SettingsSendTestMail.Enabled = False
        End If
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsLogLevel_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles Cbb_SettingsLogLevel.SelectedIndexChanged
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_SettingsLogSize_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles Cbb_SettingsLogSize.SelectedIndexChanged
        Call SettingsChanged()
    End Sub
    Private Sub Btn_SettingsDBDeleteConfig_Click(sender As Object, e As EventArgs) Handles Btn_SettingsDBDeleteConfig.Click
        Select Case MessageBoxEx.Show(Me, "Sie sind dabei, die aktuell ausgewählte Datenbank-Konfiguration zu löschen." & Environment.NewLine & "Dieser Vorgang ist endgültig und kann nicht wiederhergestellt werden." & Environment.NewLine & "" & Environment.NewLine & "Fortfahren?", "Datenbank-Konfiguration löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Call Helper.RegistryDeleteKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database", "prost_" & Cbb_SettingsSelectDbConfig.Text)
                Call InitDatabaseList()
                Cbb_SettingsSelectDbConfig.Text = "Default"
            Case DialogResult.No
        End Select
    End Sub
    Private Sub Btn_SettingsDBNewConfig_Click(sender As Object, e As EventArgs) Handles Btn_SettingsDBNewConfig.Click
        Cbb_SettingsSelectDbConfig.Text = ""
        If Not CheckBoxX2.Checked Then
            Tb_Settings_DbHost.Text = ""
            Tb_Settings_DbUser.Text = ""
            Tb_Settings_DbPwd.Text = ""
            Tb_Settings_DbName.Text = ""
            Tb_Settings_DbPrefix.Text = ""
        End If
        Btn_SettingsTestDBConnection.Text = "Anbindung testen && speichern"
    End Sub
    Private Sub Tb_DatabaseName_TextChanged(sender As Object, e As EventArgs) Handles Tb_Settings_DbName.TextChanged
        'Call SettingsChanged()
    End Sub
    Private Sub Tb_Settings_DbPwd_TextChanged(sender As Object, e As EventArgs) Handles Tb_Settings_DbPwd.TextChanged
        'Call SettingsChanged()
    End Sub
    Private Sub Tb_Settings_DbUser_TextChanged(sender As Object, e As EventArgs) Handles Tb_Settings_DbUser.TextChanged
        'Call SettingsChanged()
    End Sub
    Private Sub Tb_Settings_DbHost_TextChanged(sender As Object, e As EventArgs) Handles Tb_Settings_DbHost.TextChanged
        'Call SettingsChanged()
    End Sub
    Private Sub Tb_Settings_DbPrefix_TextChanged_1(sender As Object, e As EventArgs) Handles Tb_Settings_DbPrefix.TextChanged
        'Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_SmtpServer_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_SmtpServer.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_SmtpUser_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_SmtpUser.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_Pwd_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_Pwd.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_SenderAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_SenderAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_SenderName_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_SenderName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_RecAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_RecAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_RecName_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_RecName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_RecCC_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_RecCC.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_RecBCC_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_RecBCC.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_NoSSL_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_NoSSL.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_SSL_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_SSL.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_SettingsMail_STARTTLS_TextChanged(sender As Object, e As EventArgs) Handles Tb_SettingsMail_STARTTLS.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub NumericUpDown11_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown11.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        Call SettingsChanged()
        Tb_SettingsMail_NoSSL.Text = "587"
    End Sub
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        Call SettingsChanged()
        Tb_SettingsMail_NoSSL.Text = "465"
    End Sub
    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        Call SettingsChanged()
        Tb_SettingsMail_NoSSL.Text = "587"
    End Sub
    Private Sub Btn_SettingsSendTestMail_Click(sender As Object, e As EventArgs) Handles Btn_SettingsSendTestMail.Click, Btn_SettingsSendSystemTestMail.Click
        Dim SMTP_RecipientAddress As String = ""
        Dim SMTP_RecipientName As String = ""
        Dim SMTP_CC As String = ""
        Dim SMTP_BCC As String = ""
        Dim SMTPCred As New Helper.SMTPCredentials
        Dim Ctrl As ButtonX = CType(sender, ButtonX)
        Dim MsgRecipient As String = ""
        If Ctrl.Name = "Btn_SettingsSendSystemTestMail" Then
            SMTP_RecipientAddress = Helper_Convert.ConvertToString(My.Settings.SysMailRecipientAddress, False, "")
            SMTP_RecipientName = Helper_Convert.ConvertToString(My.Settings.SysMailRecipientName, False, "")
            SMTP_CC = Helper_Convert.ConvertToString(My.Settings.SysMailRecipientCC, False, "")
            SMTP_BCC = Helper_Convert.ConvertToString(My.Settings.SysMailRecipientBCC, False, "")
            MsgRecipient = "den Systemaccount"
        Else
            SMTP_RecipientAddress = Helper_Convert.ConvertToString(Tb_SettingsMail_RecAddress.Text, False, "")
            SMTP_RecipientName = Helper_Convert.ConvertToString(Tb_SettingsMail_RecName.Text, False, "")
            SMTP_CC = Helper_Convert.ConvertToString(Tb_SettingsMail_RecCC.Text, False, "")
            SMTP_BCC = Helper_Convert.ConvertToString(Tb_SettingsMail_RecBCC.Text, False, "")
            MsgRecipient = SMTP_RecipientName & "(" & SMTP_RecipientAddress & ")"
        End If
        Try
            If Not String.IsNullOrWhiteSpace(SMTP_RecipientAddress) AndAlso Not String.IsNullOrWhiteSpace(SMTP_RecipientAddress) Then
                SMTPCred.SMTP_Password = Tb_SettingsMail_Pwd.Text
                SMTPCred.SMTP_User = Tb_SettingsMail_SmtpUser.Text
                SMTPCred.SMTP_Server = Tb_SettingsMail_SmtpServer.Text
                SMTPCred.SMTP_NoSSL = RadioButton1.Checked
                SMTPCred.SMTP_SSL = RadioButton2.Checked
                SMTPCred.SMTP_STARTTLS = RadioButton3.Checked
                SMTPCred.SMTP_SenderAddress = Tb_SettingsMail_SenderAddress.Text
                SMTPCred.SMTP_SenderName = Tb_SettingsMail_SenderName.Text
                SMTPCred.SMTP_RecipientAddress = SMTP_RecipientAddress
                SMTPCred.SMTP_RecipientName = SMTP_RecipientName
                SMTPCred.SMTP_CC = Tb_SettingsMail_RecCC.Text
                SMTPCred.SMTP_BCC = Tb_SettingsMail_RecBCC.Text
                SMTPCred.SMTP_NoSSL_Port = Helper_Convert.ConvertToInteger(Tb_SettingsMail_NoSSL.Text, 0)
                SMTPCred.SMTP_SSL_Port = Helper_Convert.ConvertToInteger(Tb_SettingsMail_SSL.Text, 0)
                SMTPCred.SMTP_STARTTLS_Port = Helper_Convert.ConvertToInteger(Tb_SettingsMail_STARTTLS.Text, 0)

                Dim mailbodytext As String = "Lorem ipsum dolor sit" & Environment.NewLine & "amet, consectetur adipiscing elit. Vestibulum placerat dictum iaculis. Ut ut sollicitudin nibh. Nullam at nisl enim. Praesent semper commodo mauris, eu placerat ex imperdiet congue. Quisque enim ligula, tempor vitae varius a, dignissim eleifend enim. Quisque eleifend tortor feugiat tincidunt consectetur. Aenean vitae tempor diam. Ut tempor quam pulvinar tristique suscipit!" & Environment.NewLine & "" & Environment.NewLine & "Nunc sit amet viverra felis, sit amet tincidunt arcu. Nullam mattis efficitur nisi vitae cursus. Morbi at felis facilisis, ultricies augue id, mattis nunc. Etiam ligula sapien, venenatis vitae lectus eu, pharetra condimentum leo. Sed arcu metus, tempus In ipsum In, molestie sagittis ex. Sed dignissim odio id lorem tincidunt, non euismod arcu rhoncus. Curabitur odio eros, porta In laoreet ac, auctor sit amet leo. Suspendisse eleifend dui vel nisl ultrices, non commodo tortor eleifend. In ut dictum ex. Suspendisse risus est, porta vitae eros id, commodo gravida lorem. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Aliquam eget semper ligula. Maecenas velit ante, efficitur vestibulum lacus ac, luctus tincidunt risus! Aliquam tristique, metus quis pharetra maximus, mauris sapien congue nibh, In luctus ante dolor vel dui. Aenean nec mi egestas, sollicitudin est id, luctus lectus. Cras ornare elementum tempus." & Environment.NewLine & "" & Environment.NewLine & "Pellentesque sagittis diam id quam volutpat, et vestibulum tellus efficitur. Aliquam justo erat, ultrices semper lacus sit amet, ullamcorper vehicula ipsum. Proin quis ex consequat ante finibus pretium In tristique ex. Aliquam aliquam quis metus quis eleifend. Curabitur nec ante tempor, ullamcorper nisi eu, hendrerit justo. Aliquam erat volutpat. In hac habitasse platea dictumst. Nam nec facilisis arcu." & Environment.NewLine & "" & Environment.NewLine & "Sed ullamcorper mauris non feugiat rhoncus. Aliquam finibus neque nibh, a auctor urna porttitor id. Nullam semper aliquam nunc, non maximus sem dignissim at. Etiam felis lectus; molestie sed finibus ac; sodales sed erat. Phasellus efficitur vel ligula et venenatis. Etiam euismod tellus diam, semper cursus est ornare quis? Sed tristique dolor a odio pulvinar, eleifend pharetra massa dignissim! Fusce tincidunt, purus In vulputate tristique, tellus est volutpat nisl; at vestibulum dolor sem a tellus. Cras viverra auctor sapien eget rhoncus. Pellentesque non condimentum sapien. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. In nec placerat orci; eget euismod nisi. Mauris ac leo vestibulum, tincidunt arcu ut, posuere lectus." & Environment.NewLine & "" & Environment.NewLine & "Morbi non viverra tortor. Pellentesque at nisi sapien. Sed euismod, leo et semper elementum, velit ligula molestie arcu, ac lobortis lacus massa ac metus. Aliquam vel risus a felis sodales euismod. Aenean dui tortor, ullamcorper at dolor et, venenatis ullamcorper sem. Cras imperdiet scelerisque ante, porttitor vestibulum sapien ultrices ut. In viverra massa et gravida lobortis. Phasellus hendrerit fermentum ex et ultrices. Vivamus pharetra nec tellus nec sagittis. Donec quis pretium nulla. Duis vestibulum nulla lorem, auctor facilisis tortor ultricies sit amet? Cras laoreet a turpis a efficitur."
                Dim mailbodyhtml As String = "<p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Vestibulum placerat dictum iaculis. Ut ut sollicitudin nibh. Nullam at nisl enim. Praesent semper commodo mauris, eu placerat ex imperdiet congue. Quisque enim ligula, tempor vitae varius a, dignissim eleifend enim. Quisque eleifend tortor feugiat tincidunt consectetur. Aenean vitae tempor diam. Ut tempor quam pulvinar tristique suscipit!</p><p>Nunc sit amet viverra felis, sit amet tincidunt arcu. Nullam mattis efficitur nisi vitae cursus. Morbi at felis facilisis, ultricies augue id, mattis nunc. Etiam ligula sapien, venenatis vitae lectus eu, pharetra condimentum leo. Sed arcu metus, tempus in ipsum in, molestie sagittis ex. Sed dignissim odio id lorem tincidunt, non euismod arcu rhoncus. Curabitur odio eros, porta in laoreet ac, auctor sit amet leo. Suspendisse eleifend dui vel nisl ultrices, non commodo tortor eleifend. In ut dictum ex. Suspendisse risus est, porta vitae eros id, commodo gravida lorem. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Aliquam eget semper ligula. Maecenas velit ante, efficitur vestibulum lacus ac, luctus tincidunt risus! Aliquam tristique, metus quis pharetra maximus, mauris sapien congue nibh, in luctus ante dolor vel dui. Aenean nec mi egestas, sollicitudin est id, luctus lectus. Cras ornare elementum tempus.</p><p>Pellentesque sagittis diam id quam volutpat, et vestibulum tellus efficitur. Aliquam justo erat, ultrices semper lacus sit amet, ullamcorper vehicula ipsum. Proin quis ex consequat ante finibus pretium in tristique ex. Aliquam aliquam quis metus quis eleifend. Curabitur nec ante tempor, ullamcorper nisi eu, hendrerit justo. Aliquam erat volutpat. In hac habitasse platea dictumst. Nam nec facilisis arcu.</p><p>Sed ullamcorper mauris non feugiat rhoncus. Aliquam finibus neque nibh, a auctor urna porttitor id. Nullam semper aliquam nunc, non maximus sem dignissim at. Etiam felis lectus; molestie sed finibus ac; sodales sed erat. Phasellus efficitur vel ligula et venenatis. Etiam euismod tellus diam, semper cursus est ornare quis? Sed tristique dolor a odio pulvinar, eleifend pharetra massa dignissim! Fusce tincidunt, purus in vulputate tristique, tellus est volutpat nisl; at vestibulum dolor sem a tellus. Cras viverra auctor sapien eget rhoncus. Pellentesque non condimentum sapien. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. In nec placerat orci; eget euismod nisi. Mauris ac leo vestibulum, tincidunt arcu ut, posuere lectus.</p><p>Morbi non viverra tortor. Pellentesque at nisi sapien. Sed euismod, leo et semper elementum, velit ligula molestie arcu, ac lobortis lacus massa ac metus. Aliquam vel risus a felis sodales euismod. Aenean dui tortor, ullamcorper at dolor et, venenatis ullamcorper sem. Cras imperdiet scelerisque ante, porttitor vestibulum sapien ultrices ut. In viverra massa et gravida lobortis. Phasellus hendrerit fermentum ex et ultrices. Vivamus pharetra nec tellus nec sagittis. Donec quis pretium nulla. Duis vestibulum nulla lorem, auctor facilisis tortor ultricies sit amet? Cras laoreet a turpis a efficitur.</p>"
                Dim mailbodytext1 As String = mailbodytext.Replace(Environment.NewLine, Chr(10))
                For i As Integer = 1 To 30
                    'Debug.Print(Asc(Mid(mailbodytext1, i, 1)).ToString & " ==>  " & Mid(mailbodytext1, i, 1))
                Next
                Dim NachrichtHeader1 As String = "ProStruktura Test-Email 1/2 (Plain-Text)"
                Dim NachrichtHeader2 As String = "ProStruktura Test-Email 2/2 (HTML-Text)"

                Dim rb1 As Boolean = Helper.SendSystemEmailUniversal(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, NachrichtHeader1, mailbodytext1, mailbodyhtml, New List(Of String), SMTPCred)
                Dim rb2 As Boolean = Helper.SendSystemEmailUniversal(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, NachrichtHeader2, mailbodytext1, "", New List(Of String), SMTPCred)
                If Ctrl.Name = "Btn_SettingsSendSystemTestMail" Then
                Else
                End If
                If rb1 AndAlso rb2 Then
                    MessageBoxEx.Show(Me, "Es wurden erfolgreich 2 Testemails an " & MsgRecipient & " gesendet.", "Test Email", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBoxEx.Show(Me, "Die Testemail konnte nicht an " & MsgRecipient & " gesendet werden.", "Test Email", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_Settings_DbName_GotFocus(sender As Object, e As System.EventArgs) Handles Tb_Settings_DbName.GotFocus
        Tb_Settings_DbName.SelectAll()
    End Sub
    Private Sub Tb_Settings_DbPwd_GotFocus(sender As Object, e As System.EventArgs) Handles Tb_Settings_DbPwd.GotFocus
        Tb_Settings_DbPwd.SelectAll()
    End Sub
    Private Sub Tb_Settings_DbUser_GotFocus(sender As Object, e As System.EventArgs) Handles Tb_Settings_DbUser.GotFocus
        Tb_Settings_DbUser.SelectAll()
    End Sub
    Private Sub Tb_Settings_DbHost_GotFocus(sender As Object, e As System.EventArgs) Handles Tb_Settings_DbHost.GotFocus
        Tb_Settings_DbHost.SelectAll()
    End Sub
    Private Sub Btn_SettingsSave_Click(sender As Object, e As EventArgs) Handles Btn_SettingsSave.Click
        SuVal_Sett.Enabled = True
        SuVal_Sett.Validate()
        If SuVal_Sett.LastFailedValidationResults.Count > 0 Then
            For Each valid As ValidatorControlPair In SuVal_Sett.LastFailedValidationResults
                Dim parentControl As Object = valid.Control.Parent
                Dim parentControlName As String = valid.Control.Parent.Name
                MessageBoxEx.Show(Me, valid.Validator.ErrorMessage, "Fehlende Einstellung", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Next
            Exit Sub
        End If

        Call SaveSettings()
        Btn_SettingsTestDBConnection.Text = "Anbindung testen"
        Btn_SettingsTestDBConnection.Image = My.Resources.cancel_16
        Btn_SettingsTestDBConnection.Enabled = True
        Dim CtrlSender As ButtonX = CType(sender, ButtonX)
    End Sub
    Private Sub Btn_SettingsSaveClose_Click(sender As Object, e As EventArgs) Handles Btn_SettingsSaveClose.Click
        SuVal_Sett.Enabled = True
        SuVal_Sett.Validate()
        If SuVal_Sett.LastFailedValidationResults.Count > 0 Then
            For Each valid As ValidatorControlPair In SuVal_Sett.LastFailedValidationResults
                Dim parentControl As Object = valid.Control.Parent
                Dim parentControlName As String = valid.Control.Parent.Name
                MessageBoxEx.Show(Me, valid.Validator.ErrorMessage, "Fehlende Einstellung", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Next
            Exit Sub
        End If

        Call SaveSettings()
        Btn_SettingsTestDBConnection.Text = "Anbindung testen"
        Btn_SettingsTestDBConnection.Image = My.Resources.cancel_16
        Btn_SettingsTestDBConnection.Enabled = True
        Dim CtrlSender As ButtonX = CType(sender, ButtonX)
        Using FormMain As New frmMain
            If FormMain.IsHandleCreated Then
                HelperLocal.CloseForms(Me)
            End If
        End Using
    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        'Using FormMain As New frmMain
        'If FormMain.IsHandleCreated Then
        '    Using FormMDI_Settings As New frmMDI_Settings
        'Me.Close()
        HelperLocal.CloseForms(Me)
        '    End Using
        'End If
        'End Using


    End Sub
    Private Sub ChkB_ShowPasswords_CheckedChanged(sender As Object, e As EventArgs) Handles ChkB_ShowPasswords.CheckedChanged
        If ChkB_ShowPasswords.Checked Then
            Tb_SettingsMail_Pwd.PasswordChar = CChar("")
            Tb_Settings_DbPwd.PasswordChar = CChar("")
        Else
            Tb_SettingsMail_Pwd.PasswordChar = CChar("*")
            Tb_Settings_DbPwd.PasswordChar = CChar("*")
        End If
    End Sub
    Private Sub SwBtn_SignPdfOnOff_ValueChanged(sender As Object, e As EventArgs)
        Call SettingsChanged()
    End Sub
    Private Sub RBtn_PathDate_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_PathDate.CheckedChanged
        Call SettingsChanged()
    End Sub
    Private Sub RBtn_PathOrderId_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_PathOrderId.CheckedChanged
        Call SettingsChanged()
    End Sub
    Private Sub RBtn_OrderIdYearContinuing_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_OrderIdYearContinuing.CheckedChanged
        Call SettingsChanged()
    End Sub
    Private Sub RBtn_OrderIdContinuing_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_OrderIdContinuing.CheckedChanged
        Call SettingsChanged()
    End Sub
    Private Sub IntegerInput1_ValueChanged(sender As Object, e As EventArgs) Handles IntegerInput1.ValueChanged
        Call SettingsChanged()
        IntegerInput4.Value = IntegerInput1.Value.ToString.Length
    End Sub
    Private Sub IntegerInput3_ValueChanged(sender As Object, e As EventArgs) Handles IntegerInput3.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub IntIn_RecentListLength_ValueChanged(sender As Object, e As EventArgs) Handles IntIn_RecentListLength.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub IntegerInput4_ValueChanged(sender As Object, e As EventArgs) Handles IntegerInput4.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub Swb_RegistryHive_ValueChanged(sender As Object, e As EventArgs) Handles Swb_RegistryHive.ValueChanged
        Dim RegistryHiveValueOld As New RegistryHive
        RegistryHiveValueOld = MainProgram.clsMain.RegistryHiveValue

        If StillLoading Then
        Else
            If Swb_RegistryHive.Value Then  'all user
                MainProgram.clsMain.RegistryHiveValue = RegistryHive.LocalMachine
                Helper.RegistryHiveValue = MainProgram.clsMain.RegistryHiveValue

                Dim ini As New IniFile
                ini.Load(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
                ini.AddSection("Registry").AddKey("Scope").Value = "LocalMachine"
                ini.Save(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")

            Else    'current user only
                MainProgram.clsMain.RegistryHiveValue = RegistryHive.CurrentUser
                Helper.RegistryHiveValue = MainProgram.clsMain.RegistryHiveValue
                Dim ini As New IniFile
                ini.Load(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
                ini.AddSection("Registry").AddKey("Scope").Value = "CurrentUser"
                ini.Save(Helper.ValPath(Application.StartupPath, True) & "ProStruktura.ini")
            End If

            'If MainProgram.clsMain.RegistryHiveValueOld <> MainProgram.clsMain.RegistryHiveValue AndAlso Helper.KeyExist( MainProgram.clsMain.RegistryHiveValueOld, MainProgram.clsMain.RegistryPath) Then
            If RegistryHiveValueOld <> MainProgram.clsMain.RegistryHiveValue Then
                'If Not Helper.KeyExist( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter") AndAlso Helper.KeyExist( MainProgram.clsMain.RegistryHiveValueOld, MainProgram.clsMain.RegistryPath) Then
                'End If
                Select Case MessageBoxEx.Show(Me, "Sollen die Einstellungen an den neuen Speicherplatz kopiert werden?" & Environment.NewLine & Environment.NewLine & "Achtung: Dadurch können wichtige Einstellungen überschrieben werden!", "Einstellungen kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    Case DialogResult.Yes
                        Helper.CopyRecursive(RegistryHiveValueOld, MainProgram.clsMain.RegistryPath, "", MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, "")
                    Case DialogResult.No
                End Select

                If Not Helper.IsIDE Then
                    Select Case MessageBoxEx.Show(Me, "Damit die geänderten Einstellungen wirksam werden, muss das Programm jetzt neu gestartet werden." & Environment.NewLine & Environment.NewLine & "Soll der Neustart jetzt durchgeführt werden?", "Einstellungen geändert", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        Case DialogResult.Yes
                            Application.Restart()
                        Case DialogResult.No
                    End Select
                ElseIf Helper.IsIDE Then
                    MessageBoxEx.Show(Me, "Damit die geänderten Einstellungen wirksam werden, müsste das Programm jetzt neu gestartet werden." & Environment.NewLine & "Das ist in der Entwicklungsumgebung aber nicht automatisiert möglich." & Environment.NewLine, "Einstellungen geändert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                Else
                    'MessageBoxEx.Show(Me,"Aufforderung zum Neustart wurde übersprungen.", "Programm neu starten", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If


        End If
    End Sub
    Private Sub Btn_OrderAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddPlaceholder2Subject.Click
        Dim CacheText As String = Tb_OrderSubject.Text
        If IsNothing(Btn_OrderAddPlaceholder2Body.Tag) Then
            Btn_OrderAddPlaceholder2Body.Enabled = False
        Else
            Dim Cpos As Integer = Tb_OrderSubject.SelectionStart
            Dim Clen As Integer = Tb_OrderSubject.SelectionLength
            Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
            Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
            If Clen > 0 Then
                Tb_OrderSubject.Text = d1 & " " & Btn_OrderAddPlaceholder2Body.Tag.ToString & " " & d2
            Else
                Tb_OrderSubject.Text = d1 & " " & Btn_OrderAddPlaceholder2Body.Tag.ToString & " " & d2
            End If
        End If
    End Sub
    Private Sub Btn_OrderAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddPlaceholder2Body.Click
        If IsNothing(Btn_OrderAddPlaceholder2Body.Tag) Then
            Btn_OrderAddPlaceholder2Body.Enabled = False
        Else
            Editor_Order.InsertText(Btn_OrderAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Btn_OrderConfirmAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_OrderConfirmAddPlaceholder2Subject.Click
        Dim CacheText As String = Tb_OrderConfirmSubject.Text
        If IsNothing(Btn_OrderConfirmAddPlaceholder2Body.Tag) Then
            Btn_OrderConfirmAddPlaceholder2Body.Enabled = False
        Else
            Dim Cpos As Integer = Tb_OrderConfirmSubject.SelectionStart
            Dim Clen As Integer = Tb_OrderConfirmSubject.SelectionLength
            Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
            Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
            If Clen > 0 Then
                Tb_OrderConfirmSubject.Text = d1 & " " & Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString & " " & d2
            Else
                Tb_OrderConfirmSubject.Text = d1 & " " & Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString & " " & d2
            End If
        End If

    End Sub
    Private Sub Btn_OrderConfirmAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_OrderConfirmAddPlaceholder2Body.Click
        If IsNothing(Btn_OrderConfirmAddPlaceholder2Body.Tag) Then
            Btn_OrderConfirmAddPlaceholder2Body.Enabled = False
        Else
            Editor_OrderConfirm.InsertText(Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Btn_DLDAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_DLDExportAddPlaceholder2Subject.Click
        Try
            Dim CacheText As String = Tb_DldExportSubject.Text
            If IsNothing(Btn_DLDExportAddPlaceholder2Body.Tag) Then
                Btn_DLDExportAddPlaceholder2Body.Enabled = False
            Else
                Dim Cpos As Integer = Tb_DldExportSubject.SelectionStart
                Dim Clen As Integer = Tb_DldExportSubject.SelectionLength
                Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
                Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
                If Clen > 0 Then
                    Tb_DldExportSubject.Text = d1 & " " & Btn_DLDExportAddPlaceholder2Body.Tag.ToString & " " & d2
                Else
                    Tb_DldExportSubject.Text = d1 & " " & Btn_DLDExportAddPlaceholder2Body.Tag.ToString & " " & d2
                End If
            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_DLDAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_DLDExportAddPlaceholder2Body.Click
        If IsNothing(Btn_DLDExportAddPlaceholder2Body.Tag) Then
            Btn_DLDExportAddPlaceholder2Body.Enabled = False
        Else
            Editor_DldExport.InsertText(Btn_DLDExportAddPlaceholder2Body.Tag.ToString)
        End If

    End Sub

    Private Sub Tb_OrderSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderSubject.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Order_RecipientAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_Order_RecipientAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Order_RecipientName_TextChanged(sender As Object, e As EventArgs) Handles Tb_Order_RecipientName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_OrderConfirmSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderConfirmSubject.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_OrderConfirm_RecipientAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderConfirm_RecipientAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_OrderConfirm_RecipientName_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderConfirm_RecipientName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_DldExportSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_DldExportSubject.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_DldExport_RecipientAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_DldExport_RecipientAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_DldExport_RecipientName_TextChanged(sender As Object, e As EventArgs) Handles Tb_DldExport_RecipientName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX39_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX39.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX29_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX29.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX1_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX1.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX41_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX41.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX27_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX27.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub TextBoxX25_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX25.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Editor_Order_TextChanged(sender As Object, e As EventArgs) Handles Editor_Order.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Editor_DldExport_TextChanged(sender As Object, e As EventArgs) Handles Editor_DldExport.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Editor5_TextChanged(sender As Object, e As EventArgs) Handles Editor5.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Editor6_TextChanged(sender As Object, e As EventArgs) Handles Editor6.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub SwBtn_NewCustomerFillMaterial_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_NewCustomerFillMaterial.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub SwBtn_NewCustomerFillMailText_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_NewCustomerFillMailText.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub SwBtn_NewCustomerCreateCustomerId_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_NewCustomerCreateCustomerId.ValueChanged
        Call SettingsChanged()
    End Sub

    Private Sub Btn_RegieCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_RegieCopyMailToAll.Click
        Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Dim query_fmbcmta1c1p As String = ""
                Using fmbcmta1c1p As New clsDBconnect
                    If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_subject` = ?mail_order_subject?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_body_text` = ?mail_order_body_text?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_body_html` = ?mail_order_body_html? "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                        fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                        fmbcmta1c1p.cmd.Parameters.Clear()
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_subject?", Tb_OrderSubject.Text)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_body_text?", Editor_Order.BodyText)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_body_html?", Editor_Order.BodyHtml)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                        fmbcmta1c1p.cmd.ExecuteNonQuery()
                    End If
                End Using
        End Select
        Btn_RegieCopyMailToAll.Enabled = False

    End Sub
    Private Sub Btn_OrderPdfCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_OrderPdfCopyMailToAll.Click
        Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Dim query_fmbcmta1c1p As String = ""
                Using fmbcmta1c1p As New clsDBconnect
                    If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_subject` = ?mail_orderconfirm_subject?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_body_text` = ?mail_orderconfirm_body_text?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_body_html` = ?mail_orderconfirm_body_html? "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                        fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                        fmbcmta1c1p.cmd.Parameters.Clear()
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_subject?", Tb_OrderConfirmSubject.Text)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_text?", Editor_OrderConfirm.BodyText)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_html?", Editor_OrderConfirm.BodyHtml)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                        fmbcmta1c1p.cmd.ExecuteNonQuery()
                    End If
                End Using
        End Select
        Btn_OrderPdfCopyMailToAll.Enabled = False

    End Sub
    Private Sub Btn_ExportDldCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_ExportDldCopyMailToAll.Click
        Try
            Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                    Dim query_fmbcmta1c1p As String = ""
                    Using fmbcmta1c1p As New clsDBconnect
                        If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_subject` = ?mail_dldexport_subject?, "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_body_text` = ?mail_dldexport_body_text?, "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_body_html` = ?mail_dldexport_body_html? "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                            fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                            fmbcmta1c1p.cmd.Parameters.Clear()
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_subject?", Tb_DldExportSubject.Text)
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_text?", Editor_DldExport.BodyText)
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_html?", Editor_DldExport.BodyHtml)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                            fmbcmta1c1p.cmd.ExecuteNonQuery()
                        End If
                    End Using
            End Select
            Btn_ExportDldCopyMailToAll.Enabled = False


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Cbb_LoadDefaultsFromCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_LoadDefaultsFromCustomer.SelectedIndexChanged
        Dim DefaultCustomer As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Dim cbi As New ComboItem
        cbi = CType(Cbb_LoadDefaultsFromCustomer.SelectedItem, ComboItem)
        DefaultCustomer = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
        Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CustomerCopyFrom", DefaultCustomer.customer_id.ToString)

    End Sub
    Private Sub SwBtn_CheckBookingDirectedHour_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_CheckBookingDirectedHour.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub SwBtn_CheckBookingMaterial_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_CheckBookingMaterial.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub Cbb_DayStartTime_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_DayStartTime.SelectedIndexChanged,
                                                                                                Cbb_DayEndTime.SelectedIndexChanged,
                                                                                                Cbb_TimeSteps.SelectedIndexChanged,
                                                                                                Cbb_Culture.SelectedIndexChanged,
                                                                                                Cbb_SelectFirstDayOfWeek.SelectedIndexChanged,
                                                                                                Cbb_SelectFirstWeekOfYear.SelectedIndexChanged
        Call SettingsChanged()

    End Sub
    Private Sub Cbb_SelectFirstWeekOfYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Culture.SelectedIndexChanged,
                                                                                                         Cbb_SelectFirstDayOfWeek.SelectedIndexChanged,
                                                                                                         Cbb_SelectFirstWeekOfYear.SelectedIndexChanged
        Call CheckChangedWeek()
    End Sub
    Private Sub CheckChangedWeek()
        Dim cbiTag As New ComboItem
        cbiTag = CType(Cbb_SelectFirstDayOfWeek.SelectedItem, ComboItem)
        Dim cbi As New ComboItem
        cbi = CType(Cbb_SelectFirstWeekOfYear.SelectedItem, ComboItem)
        If Not IsNothing(cbi) Then
            Dim t As Integer = CInt(cbi.Tag)
            If t = 0 Then
                Lbl_Info4FirstCalendarWeek.Text = "Gibt an, dass die erste Woche des Jahres am ersten Tag des Jahres beginnt und vor dem folgenden " & cbiTag.Text & " endet."
            ElseIf t = 1 Then
                Lbl_Info4FirstCalendarWeek.Text = "Gibt an, dass die erste Woche des Jahres beim ersten Vorkommen des Tages " & cbiTag.Text & " an oder nach dem ersten Tag des Jahres beginnt."
            ElseIf t = 2 Then
                Lbl_Info4FirstCalendarWeek.Text = "Gibt an, dass die erste Woche des Jahres die erste Woche mit vier oder mehr Tagen vor dem " & cbiTag.Text & " ist."
            End If
        End If

    End Sub
    Private Sub LabelX16_Click(sender As Object, e As EventArgs) Handles LabelX16.Click

    End Sub
    Private Sub SwBtn_Search4Update_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_Search4Update.ValueChanged
        Call SettingsChanged()
    End Sub
    Private Sub SwBtn_UpdateIncludes_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_UpdateIncludesAlpha.ValueChanged, SwBtn_UpdateIncludesBeta.ValueChanged, SwBtn_UpdateIncludesAlpha.ValueChanged
        If SwBtn_UpdateIncludesAlpha.Value Then
            SwBtn_UpdateIncludesBeta.Value = True
        End If
        Call SettingsChanged()
    End Sub
    Private Sub Btn_ReportingCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_ReportingCopyMailToAll.Click
        Try
            Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                    Dim query_fmbcmta1c1p As String = ""
                    Using fmbcmta1c1p As New clsDBconnect
                        If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_reporting_subject`   = ?mail_reporting_subject?, "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_reporting_body_text` = ?mail_reporting_body_text?, "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_reporting_body_html` = ?mail_reporting_body_html? "
                            query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                            fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                            fmbcmta1c1p.cmd.Parameters.Clear()
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_reporting_subject?", Tb_ReportingSubject.Text)
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_reporting_body_text?", Editor_Reporting.BodyText)
                            fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_reporting_body_html?", Editor_Reporting.BodyHtml)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                            fmbcmta1c1p.cmd.ExecuteNonQuery()
                        End If
                    End Using
            End Select
            Btn_ExportDldCopyMailToAll.Enabled = False


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_ReportingAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_ReportingAddPlaceholder2Subject.Click
        Try
            Dim CacheText As String = Tb_ReportingSubject.Text
            If IsNothing(Btn_ReportingAddPlaceholder2Body.Tag) Then
                Btn_ReportingAddPlaceholder2Body.Enabled = False
            Else
                Dim Cpos As Integer = Tb_ReportingSubject.SelectionStart
                Dim Clen As Integer = Tb_ReportingSubject.SelectionLength
                Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
                Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
                If Clen > 0 Then
                    Tb_ReportingSubject.Text = d1 & " " & Btn_ReportingAddPlaceholder2Body.Tag.ToString & " " & d2
                Else
                    Tb_ReportingSubject.Text = d1 & " " & Btn_ReportingAddPlaceholder2Body.Tag.ToString & " " & d2
                End If
            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_ReportingAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_ReportingAddPlaceholder2Body.Click
        If IsNothing(Btn_ReportingAddPlaceholder2Body.Tag) Then
            Btn_ReportingAddPlaceholder2Body.Enabled = False
        Else
            Editor_Reporting.InsertText(Btn_ReportingAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Tb_Reporting_RecipientAddress_TextChanged(sender As Object, e As EventArgs) Handles Tb_Reporting_RecipientAddress.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_Reporting_RecipientName_TextChanged(sender As Object, e As EventArgs) Handles Tb_Reporting_RecipientName.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Tb_ReportingSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_ReportingSubject.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Editor_Reporting_TextChanged(sender As Object, e As EventArgs) Handles Editor_Reporting.TextChanged
        Call SettingsChanged()
    End Sub
    Private Sub Lba_ScannerList_ItemClick(sender As Object, e As EventArgs) Handles Lba_ScannerList.ItemClick
        Dim lbic As New ListBoxItem
        lbic = CType(Lba_ScannerList.SelectedItem, ListBoxItem)
        For Each lbi As ListBoxItem In Lba_ScannerList.Items
            If lbi.Text = lbic.Text Then
                lbi.Symbol = ChrW(&HF046)
                lbi.SymbolColor = Color.Green
            Else
                lbi.Symbol = ChrW(&HF096)
                lbi.SymbolColor = Color.Silver
            End If
        Next
        Call SettingsChanged()
    End Sub
    'Private Sub Btn_ViewPassword_MouseDown(sender As Object, e As MouseEventArgs) Handles Btn_ViewPassword.MouseDown
    '    Tb_Settings_DbPwd.PasswordChar = CChar("")
    'End Sub
    'Private Sub Btn_ViewPassword_MouseUp(sender As Object, e As MouseEventArgs) Handles Btn_ViewPassword.MouseUp
    '    Tb_Settings_DbPwd.PasswordChar = CChar("*")
    'End Sub
    Private Sub Btn_ViewPassword_Click(sender As Object, e As EventArgs) Handles Btn_ViewPassword.Click
        If Btn_ViewPassword.Checked Then
            Btn_ViewPassword.Checked = False
            Btn_ViewPassword.Image = My.Resources.eye_16
            Tb_Settings_DbPwd.PasswordChar = CChar("*")
        Else
            Btn_ViewPassword.Checked = True
            Btn_ViewPassword.Image = My.Resources.eye_16_closed
            Tb_Settings_DbPwd.PasswordChar = CChar("")
        End If
    End Sub

End Class