Imports System.Drawing
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Text.RegularExpressions
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports log4net.Core
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_User
    Private CreatingNewUser As Boolean = False
    Private MA_ImagePath As String = ""

#Region "Properties"

#End Region

#Region "Form"
    Private Sub frmMDI_User_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
            formMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Helper.wait(500)
            Me.Show()

        End Using
    End Sub
    Private Sub frmMDI_User_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Call InitForm()
            formMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

            Me.Opacity = 1
            HelperLocal.CloseWaitForm = True

        End Using
    End Sub
    Private Sub InitForm()
        Using FormMain As New frmMain
            CircularProgress2.IsRunning = True
            CircularProgress2.Visible = True
            Call frmMain.WriteInfo(formMain.Lbl_Info, "Listen werden aufgebaut.")
            Call ClearUserFields(False, True)
            Call frmMain.WriteInfo(formMain.Lbl_Info, "")

            Call ClearUserFields(False, False)
            Call CheckUserManagementEnable()

            CircularProgress2.IsRunning = False
            CircularProgress2.Visible = False
        End Using
    End Sub
    Private Sub frmMDI_User_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_ManageUser, True)
        End Using
    End Sub
#End Region


    Private Sub CheckUserManagementEnable()
        If MainProgram.clsMain.LoggedOnUser.isUser Then
            ListBoxAdv1.Enabled = False
            ListBoxAdv2.Enabled = False
            Btn_UserGroupNew.Enabled = False
            Btn_UserGroupRemove.Enabled = False
            Btn_UserAddGroupToList.Enabled = False
            TextBoxX37.Enabled = False
            Btn_UserOfficeNew.Enabled = False
            Btn_UserOfficeRemove.Enabled = False
            Btn_UserAddOfficeToList.Enabled = False
            TextBoxX38.Enabled = False
        End If
        If MainProgram.clsMain.LoggedOnUser.isAdmin AndAlso MainProgram.clsMain.LoggedOnUser.username.ToLower = Tb_UserUsername.Text.ToLower Then
            ListBoxAdv1.Enabled = False
            Btn_UserGroupNew.Enabled = False
            Btn_UserGroupRemove.Enabled = False
            Btn_UserAddGroupToList.Enabled = False
            TextBoxX37.Enabled = False
            ListBoxAdv2.Enabled = False
            Btn_UserOfficeNew.Enabled = False
            Btn_UserOfficeRemove.Enabled = False
            Btn_UserAddOfficeToList.Enabled = False
            TextBoxX38.Enabled = False
        ElseIf MainProgram.clsMain.LoggedOnUser.isAdmin AndAlso MainProgram.clsMain.LoggedOnUser.username.ToLower <> Tb_UserUsername.Text.ToLower Then
            ListBoxAdv1.Enabled = True
            ListBoxAdv2.Enabled = True
            Btn_UserGroupNew.Enabled = False
            Btn_UserGroupRemove.Enabled = False
            Btn_UserAddGroupToList.Enabled = False
            TextBoxX37.Enabled = False
            Btn_UserOfficeNew.Enabled = False
            Btn_UserOfficeRemove.Enabled = False
            Btn_UserAddOfficeToList.Enabled = False
            TextBoxX38.Enabled = False
        End If
        If MainProgram.clsMain.LoggedOnUser.isSysAdmin AndAlso MainProgram.clsMain.LoggedOnUser.username.ToLower = Tb_UserUsername.Text.ToLower Then
            ListBoxAdv1.Enabled = False
            ListBoxAdv2.Enabled = False
            Btn_UserGroupNew.Enabled = False
            Btn_UserGroupRemove.Enabled = False
            Btn_UserAddGroupToList.Enabled = False
            TextBoxX37.Enabled = False
            Btn_UserOfficeNew.Enabled = False
            Btn_UserOfficeRemove.Enabled = False
            Btn_UserAddOfficeToList.Enabled = False
            TextBoxX38.Enabled = False
        ElseIf MainProgram.clsMain.LoggedOnUser.isSysAdmin AndAlso MainProgram.clsMain.LoggedOnUser.username.ToLower <> Tb_UserUsername.Text.ToLower Then
            ListBoxAdv1.Enabled = True
            ListBoxAdv2.Enabled = True
            Btn_UserGroupNew.Enabled = True
            Btn_UserGroupRemove.Enabled = True
            Btn_UserAddGroupToList.Enabled = True
            TextBoxX37.Enabled = True
            Btn_UserOfficeNew.Enabled = True
            Btn_UserOfficeRemove.Enabled = True
            Btn_UserAddOfficeToList.Enabled = True
            TextBoxX38.Enabled = True
        End If
        If MainProgram.clsMain.LoggedOnUser.isDeveloper Then
            ListBoxAdv1.Enabled = True
            ListBoxAdv2.Enabled = True
            Btn_UserGroupNew.Enabled = True
            Btn_UserGroupRemove.Enabled = True
            Btn_UserAddGroupToList.Enabled = True
            TextBoxX37.Enabled = True
            Btn_UserOfficeNew.Enabled = True
            Btn_UserOfficeRemove.Enabled = True
            Btn_UserAddOfficeToList.Enabled = True
            TextBoxX38.Enabled = True
        End If
    End Sub
    Private Sub ClearUserFields(Optional OnlyClearTags As Boolean = False, Optional ByVal IncludeComboBox As Boolean = True)
        If Not OnlyClearTags Then
            Helper_Invoke.Invoke_Control_Text(Tb_UserUsername, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserPassword, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserPasswordRepeat, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserSurename, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserFirstname, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserPhoneCompany, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserPhoneMobile, "")
            Helper_Invoke.Invoke_Control_Text(Tb_UserEmail, "")
            Helper_Invoke.Invoke_Control_Text(TextBoxX37, "")
            Helper_Invoke.Invoke_Control_Text(TextBoxX38, "")
            Helper_Invoke.Invoke_Control_Text(LabelX27, "")
            Helper_Invoke.Invoke_Control_Text(LabelX32, "")
            Helper_Invoke.Invoke_Control_Text(LabelX28, "")
            Helper_Invoke.Invoke_Control_Text(LabelX30, "")
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv1)
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv2)
            Helper_Invoke.Invoke_PictureBox_Image(PictB_UserUserImage, My.Resources.Person_Undefined, "")
        End If
        Helper_Invoke.Invoke_Control_Tag(Tb_UserUsername, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserPassword, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserPasswordRepeat, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserSurename, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserFirstname, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserPhoneCompany, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserPhoneMobile, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_UserEmail, Nothing)
        Helper_Invoke.Invoke_Control_Tag(TextBoxX37, Nothing)
        Helper_Invoke.Invoke_Control_Tag(TextBoxX38, Nothing)
        Helper_Invoke.Invoke_Control_Tag(LabelX27, Nothing)
        Helper_Invoke.Invoke_Control_Tag(LabelX32, Nothing)
        Helper_Invoke.Invoke_Control_Tag(LabelX28, Nothing)
        Helper_Invoke.Invoke_Control_Tag(LabelX30, Nothing)
        Helper_Invoke.Invoke_Control_Tag(ListBoxAdv1, Nothing)
        Helper_Invoke.Invoke_Control_Tag(ListBoxAdv2, Nothing)
        Helper_Invoke.Invoke_Control_Tag(PictB_UserUserImage, Nothing)

        If IncludeComboBox Then
            Dim cbil As New List(Of ComboItem)
            For Each User As clsLoadLists.UserData In clsLoadLists.UserList
                Dim cbi1 As New ComboItem
                cbi1.Text = User.fullname
                cbi1.Tag = User
                cbil.Add(cbi1)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectUser)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectUser)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectUser, cbil)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectUser)

        End If
    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If Not IsNothing(Btn_Close.Tag) AndAlso Btn_Close.Tag.ToString = "changed" Then
            Select Case MessageBox.Show("Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Diese Daten jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                Case DialogResult.Yes
                    Call Btn_SaveUser_Click(Nothing, Nothing)
                Case DialogResult.No
                    Call Helper_Logger.writelog(Level.Debug, "User: Frage nach Speichern ungespeicherter Daten wurde verneint.")
            End Select
        End If
        HelperLocal.CloseForms(Me)
    End Sub
    Private Sub LoadUserData()
        CreatingNewUser = False
        Dim username As String = ""
        Dim pwd As String = ""
        Dim groups As String = ""
        Dim clients As String = ""
        Dim email As String = ""
        Dim office As String = ""
        Dim active As Boolean = False
        Dim lastlogon_date As Date = Nothing
        Dim nachname As String = ""
        Dim vorname As String = ""
        Dim telefon As String = ""
        Dim mobil As String = ""
        Dim CertPassword As String = ""
        Dim logoncount As Integer = 0
        Dim Created As Date = Nothing
        Dim total As Integer = 0


        Try
            Call Helper_Logger.writelog(Level.Debug, "Die Daten des Benutzers " & Cbb_SelectUser.Text & " werden zum Bearbeiten geladen.")

            Call ClearUserFields(False, False)
            Tb_UserUsername.ReadOnly = True
            Tb_UserUsername.Border.BorderColor = Nothing
            Tb_UserPassword.Border.BorderColor = Nothing
            Tb_UserSurename.Border.BorderColor = Nothing
            Tb_UserFirstname.Border.BorderColor = Nothing
            Tb_UserPasswordRepeat.Border.BorderColor = Nothing
            Tb_UserEmail.Border.BorderColor = Nothing
            Dim fullname As String = Cbb_SelectUser.Text
            Dim query As String = ""
            Dim tmpPath As String = Helper.ValPath(Helper.ValPath(Application.StartupPath) & "temp\")
            Dim filename As String = "Mitarbeiter.jpg"

            If fullname = "" Then
                Call EnableUserFields(False)
            Else
                Using fmcbe7sic1p As New clsDBconnect
                    If fmcbe7sic1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query = "Select * FROM `" & clsDBconnectLocal.db_table_prost_user & "` WHERE "
                        query = query & "`fullname` Like ?fullname?"
                        query = query & ";"
                        fmcbe7sic1p.cmd.CommandText = query
                        fmcbe7sic1p.cmd.Parameters.Clear()
                        fmcbe7sic1p.cmd.Parameters.AddWithValue("?fullname?", fullname)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcbe7sic1p))
                        Using reader_fmcbe7sic1p As MySqlDataReader = fmcbe7sic1p.cmd.ExecuteReader
                            While reader_fmcbe7sic1p.Read()
                                Application.DoEvents()
                                username = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("username"), False, "")
                                pwd = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("pwd"), False, "")
                                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(reader_fmcbe7sic1p("groups"), False, ""))
                                groups = Helper_cCrypt.DecryptedString
                                clients = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("clients"), False, "")
                                email = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("email"), False, "")
                                office = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("office"), False, "")
                                If Helper_Convert.ConvertToString(reader_fmcbe7sic1p("active"), False, "") = "active" Then
                                    active = True
                                Else
                                    active = False
                                End If
                                lastlogon_date = Helper_Convert.ConvertToDate(reader_fmcbe7sic1p("lastlogon_date"), Nothing)
                                nachname = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("nachname"), False, "")
                                vorname = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("vorname"), False, "")
                                telefon = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("telefon"), False, "")
                                mobil = Helper_Convert.ConvertToString(reader_fmcbe7sic1p("mobil"), False, "")
                                logoncount = Helper_Convert.ConvertToInteger(reader_fmcbe7sic1p("logoncount"), 0)
                                Created = Helper_Convert.ConvertToDate(reader_fmcbe7sic1p("Created"), Nothing)
                                Swb_UserActivateSignature.Value = Helper_Convert.ConvertToBoolean(reader_fmcbe7sic1p("signatureactive"), False)

                                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(reader_fmcbe7sic1p("CertPassword"), False, ""))
                                CertPassword = Helper_cCrypt.DecryptedString
                                Dim SignatureFile As String = ""
                                'Dim sigbytes As Byte() = Nothing
                                Dim digsignaturelength As Integer = 0
                                Dim TempPath As String = HelperLocal.GetTempPath
                                Dim TempFileName As String = TempPath & "signature.pfx"
                                digsignaturelength = Helper_Convert.ConvertToInteger(reader_fmcbe7sic1p("digsignaturelength"), 0)
                                If digsignaturelength > 0 Then
                                    Dim sigbytes(digsignaturelength) As Byte
                                    reader_fmcbe7sic1p.GetBytes(reader_fmcbe7sic1p.GetOrdinal("digsignature"), 0, sigbytes, 0, digsignaturelength)
                                    If fullname = MainProgram.clsMain.LoggedOnUser.fullname Then
                                        If TempFileName <> "" AndAlso File.Exists(TempFileName) Then
                                            File.Delete(TempFileName)
                                        End If
                                        My.Computer.FileSystem.WriteAllBytes(TempFileName, sigbytes, True)
                                    End If

                                    Tb_UserDigSigPwd1.Text = CertPassword
                                    Tb_UserDigSigPwd2.Text = CertPassword
                                    Dim CertInfo As New clsStructures.CertificateInfo
                                    CertInfo = CheckCertInfo(TempFileName)
                                    If CertInfo.CertIsValid Then
                                        LabelX100.SymbolColor = Color.Green
                                        LabelX100.Symbol = ChrW(CInt("&Hf00c"))
                                        LabelX105.Text = CertInfo.OwnerName
                                        LabelX107.Text = CertInfo.OwnerOrg
                                        LabelX109.Text = CertInfo.OwnerEmail
                                        LabelX111.Text = CertInfo.ValidDate.ToString("yyyy-MM-dd") & " - " & CertInfo.ExpiryDate.ToString("yyyy-MM-dd")
                                        LabelX113.Text = CertInfo.SerialNumber
                                        LabelX115.Text = CertInfo.Version.ToString()

                                    Else
                                        LabelX100.SymbolColor = Color.Red
                                        LabelX100.Symbol = ChrW(CInt("&Hf00d"))
                                    End If
                                Else
                                    Tb_UserDigSigPwd1.Text = ""
                                    Tb_UserDigSigPwd2.Text = ""
                                End If

                                Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(ListBoxAdv1)
                                Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv1)
                                Dim groupsSplit() As String = groups.Split(CType(",", Char()))
                                For Each UserGroups As clsLoadLists.UserGroupsData In clsLoadLists.UserGroupsList
                                    Dim lbi As New ListBoxItem
                                    lbi.Text = UserGroups.groupname
                                    lbi.Tag = UserGroups
                                    If groupsSplit.ToList.Contains(CStr(UserGroups.groupname)) Then
                                        lbi.CheckState = CheckState.Checked
                                    End If
                                    Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv1, lbi)
                                Next
                                Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(ListBoxAdv1)

                                Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(ListBoxAdv2)
                                Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv2)
                                Dim officeSplit() As String = office.Split(CType(",", Char()))
                                For Each buero As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                                    Dim lbi As New ListBoxItem
                                    lbi.Text = buero.name
                                    lbi.Tag = buero
                                    If officeSplit.ToList.Contains(CStr(buero.office_id)) Then
                                        lbi.CheckState = CheckState.Checked
                                    End If
                                    Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv2, lbi)
                                Next
                                Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(ListBoxAdv2)

                                Tb_UserUsername.Text = username
                                Tb_UserPassword.Text = "**********"
                                Tb_UserPasswordRepeat.Text = "**********"
                                Tb_UserSurename.Text = nachname
                                Tb_UserFirstname.Text = vorname
                                Tb_UserPhoneCompany.Text = telefon
                                Tb_UserPhoneMobile.Text = mobil
                                Tb_UserEmail.Text = email
                                'DateTime.UtcNow.AddHours(-2).Humanize() => "2 hours ago"

                                'Debug.Print(lastlogon_date.Humanize(False, Now, Globalization.CultureInfo.CurrentCulture))
                                LabelX27.Text = Format(lastlogon_date, "dd.MM.yyyy")
                                LabelX32.Text = Format(lastlogon_date, "HH:mm:ss")
                                LabelX28.Text = CStr(logoncount)
                                LabelX30.Text = Format(Created, "dd.MM.yyyy")
                                SwitchButton1.Value = active

                                Dim FileSize As Integer = Helper_Convert.ConvertToInteger(reader_fmcbe7sic1p("imagesize"), 0)
                                If FileSize <> 0 Then
                                    Dim byteImage(CInt(FileSize)) As Byte
                                    reader_fmcbe7sic1p.GetBytes(reader_fmcbe7sic1p.GetOrdinal("image"), 0, byteImage, 0, CInt(FileSize))
                                    Dim Image As Image = Helper.byteArrayToImage(byteImage)
                                    Helper_Invoke.Invoke_PictureBox_Image(PictB_UserUserImage, Image)
                                End If

                            End While
                        End Using

                        If username = MainProgram.clsMain.LoggedOnUser.username Then
                            '! Sich selbst löschen ist nicht möglich.
                            Btn_DeleteUser.Enabled = False
                            Btn_DeleteUser.Tooltip = "Der gerade angemeldete Benutzer kann nicht gelöscht werden!"
                        Else
                            '! Den letzten Administrator löschen ist nicht möglich.
                            If MainProgram.clsMain.LoggedOnUser.groups.Contains("Admin") OrElse MainProgram.clsMain.LoggedOnUser.groups.Contains("SysAdmin") OrElse MainProgram.clsMain.LoggedOnUser.groups.Contains("Developer") Then
                                query = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_user & "` WHERE "
                                query = query & "(`groups` LIKE ?groups1? OR "
                                query = query & "`groups` LIKE ?groups2?) AND "
                                query = query & "`username` NOT LIKE ?username? "
                                query = query & ";"
                                fmcbe7sic1p.cmd.CommandText = query
                                fmcbe7sic1p.cmd.Parameters.Clear()
                                fmcbe7sic1p.cmd.Parameters.AddWithValue("?groups1?", "%Admin%")
                                fmcbe7sic1p.cmd.Parameters.AddWithValue("?groups2?", "%Developer%")
                                fmcbe7sic1p.cmd.Parameters.AddWithValue("?username?", MainProgram.clsMain.LoggedOnUser.username)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmcbe7sic1p))
                                Using reader_fmcbe7sic1p As MySqlDataReader = fmcbe7sic1p.cmd.ExecuteReader
                                    While reader_fmcbe7sic1p.Read()
                                        Application.DoEvents()
                                        total = Helper_Convert.ConvertToInteger(reader_fmcbe7sic1p("total"), 0)
                                    End While
                                End Using
                                If total > 0 Then
                                    Btn_DeleteUser.Enabled = True
                                    Btn_DeleteUser.Tooltip = "Ausgewählten Benutzer löschen."
                                Else
                                    Btn_DeleteUser.Enabled = False
                                    Btn_DeleteUser.Tooltip = "Der letzte Administrator kann nicht gelöscht werden!"
                                End If
                            End If
                        End If
                    End If
                End Using
                Call ClearUserFields(True, False)
                Call EnableUserFields(True)
                Call CheckUserManagementEnable()
                LabelX9.Text = "Benutzerverwaltung"
                Btn_SaveUser.Enabled = False
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SaveUserData()
        Dim query As String = ""
        Dim bytes As Byte() = Nothing
        Dim FileSize As Long = 0
        Dim cbi As New ComboItem
        Dim Udata As New clsLoadLists.UserData
        Dim groups As String = ""
        Dim office As String = ""

        Dim SignatureFile As String = ""
        Dim sigbytes As Byte() = Nothing
        Dim digsignaturelength As Long = 0

        Try
            If Not IsNothing(Btn_UserSelectDigitalSignatureFile.Tag) Then
                SignatureFile = Btn_UserSelectDigitalSignatureFile.Tag.ToString
            End If
            If Tb_UserPasswordRepeat.Text = "" Then
                Tb_UserPassword.Text = ""
            End If
            SuperValidator1.Enabled = True
            SuperValidator1.Validate()
            If SuperValidator1.LastFailedValidationResults.Count > 0 Then
                For Each valid As ValidatorControlPair In SuperValidator1.LastFailedValidationResults
                    dim ctrl as control = valid.Control
                Next
                Exit Sub
            End If
            If Not String.IsNullOrEmpty(MA_ImagePath) AndAlso File.Exists(MA_ImagePath) Then
                Using fs As Stream = File.Open(MA_ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    FileSize = fs.Length
                    Using br As New BinaryReader(fs)
                        bytes = br.ReadBytes(CInt(FileSize))
                    End Using
                End Using
            End If
            If Not String.IsNullOrEmpty(SignatureFile) AndAlso File.Exists(SignatureFile) Then
                Using fs As Stream = File.Open(SignatureFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                    digsignaturelength = fs.Length
                    Using br As New BinaryReader(fs)
                        sigbytes = br.ReadBytes(CInt(digsignaturelength))
                    End Using
                End Using
            End If

            Using fmbx7c1p As New clsDBconnect
                If fmbx7c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    If CreatingNewUser = False Then
                        '? ************************* Bestehenden Benutzer updaten *************************
                        cbi = CType(Cbb_SelectUser.SelectedItem, ComboItem)
                        Udata = CType(cbi.Tag, clsLoadLists.UserData)
                        query = "UPDATE `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                        If CStr(Tb_UserUsername.Tag) = "changed" Then
                            query = query & "`username` = ?username?, "
                        End If
                        If Tb_UserPassword.Text <> "**********" AndAlso Tb_UserPassword.Text = Tb_UserPasswordRepeat.Text Then
                            query = query & "`pass` = ?pass?, "
                            query = query & "`salt` = ?salt?, "
                        End If
                        If CStr(Tb_UserSurename.Tag) = "changed" Then query = query & "`nachname` = ?nachname?, "
                        If CStr(Tb_UserFirstname.Tag) = "changed" Then query = query & "`vorname` = ?vorname?, "
                        If CStr(Tb_UserPhoneCompany.Tag) = "changed" Then query = query & "`telefon` = ?telefon?, "
                        If CStr(Tb_UserPhoneMobile.Tag) = "changed" Then query = query & "`mobil` = ?mobil?, "
                        If CStr(Tb_UserEmail.Tag) = "changed" Then query = query & "`email` = ?email?, "
                        If CStr(SwitchButton1.Tag) = "changed" Then query = query & "`active` = ?active?, "
                        If CStr(ListBoxAdv1.Tag) = "changed" Then
                            Dim tmpList As New List(Of String)
                            For Each lbi As ListBoxItem In ListBoxAdv1.CheckedItems
                                Dim UserGroups As New clsLoadLists.UserGroupsData
                                UserGroups = CType(lbi.Tag, clsLoadLists.UserGroupsData)
                                tmpList.Add(UserGroups.groupname)
                            Next
                            groups = String.Join(",", tmpList)
                            query = query & "`groups` = ?groups?, "
                        End If

                        If CStr(ListBoxAdv2.Tag) = "changed" Then
                            Dim tmpList As New List(Of Integer)
                            For Each lbi As ListBoxItem In ListBoxAdv2.CheckedItems
                                Dim buero As New TimeShare_SearchOrders.SearchOrders.OfficeData
                                buero = CType(lbi.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                                tmpList.Add(buero.office_id)
                            Next
                            office = String.Join(",", tmpList)
                            query = query & "`office` = ?office?, "
                        End If

                        If CStr(PictB_UserUserImage.Tag) = "changed" Then
                            query = query & "`image` = ?image?, "
                            query = query & "`imagesize` = ?imagesize?, "
                        End If
                        If digsignaturelength > 0 Then
                            query = query & "`digsignature` = ?digsignature?, "
                            query = query & "`digsignaturelength` = ?digsignaturelength?, "
                        Else
                            Swb_UserActivateSignature.Value = False
                        End If
                        query = query & "`signatureactive` = ?signatureactive?, "
                        If Tb_UserDigSigPwd1.Text <> "**********" Then
                            query = query & "`CertPassword` = ?CertPassword?, "
                        End If
                        query = query & "`changed` = ?changed? "
                        query = query & "WHERE "
                        query = query & "`id` LIKE ?id? "
                        query = query & ";"
                        fmbx7c1p.cmd.CommandText = query
                        fmbx7c1p.cmd.Parameters.Clear()
                        fmbx7c1p.cmd.Parameters.AddWithValue("?username?", Tb_UserUsername.Text)

                        Dim RetVal As New Helper_Secure.ReturnStruct
                        RetVal = Helper_Secure.DoPwd(Tb_UserUsername.Text, Tb_UserPassword.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?pass?", RetVal.StrValue)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?salt?", RetVal.SaltValue)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?nachname?", Tb_UserSurename.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?vorname?", Tb_UserFirstname.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?telefon?", Tb_UserPhoneCompany.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?mobil?", Tb_UserPhoneMobile.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?email?", Tb_UserEmail.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?active?", SwitchButton1.ValueObject)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?imagesize?", FileSize)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?image?", bytes)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?changed?", Now)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?digsignature?", sigbytes)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?digsignaturelength?", digsignaturelength)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?signatureactive?", Swb_UserActivateSignature.Value)
                        If Tb_UserDigSigPwd1.Text.Trim <> "" Then
                            Helper_cCrypt.Encrypt(256, Tb_UserDigSigPwd1.Text)
                            fmbx7c1p.cmd.Parameters.AddWithValue("?CertPassword?", Helper_cCrypt.EncryptedString)
                        Else
                            fmbx7c1p.cmd.Parameters.AddWithValue("?CertPassword?", Tb_UserDigSigPwd1.Text.Trim)
                        End If

                        Helper_cCrypt.Encrypt(256, groups)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?groups?", Helper_cCrypt.EncryptedString)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?office?", office)

                        fmbx7c1p.cmd.Parameters.AddWithValue("?id?", Udata.id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbx7c1p))
                        fmbx7c1p.cmd.ExecuteNonQuery
                        RetVal = Nothing

                    ElseIf CreatingNewUser = True Then
                        '? ************************* Neuen Benutzer anlegen *************************
                        If Tb_UserPassword.Text <> Tb_UserPasswordRepeat.Text OrElse
                                Tb_UserUsername.Text = "" OrElse
                                Tb_UserPassword.Text = "" OrElse
                                Tb_UserSurename.Text = "" OrElse
                                Tb_UserFirstname.Text = "" OrElse
                                Tb_UserPasswordRepeat.Text = "" OrElse
                                Tb_UserPasswordRepeat.Text = "" OrElse
                                Tb_UserEmail.Text = "" Then
                            MessageBoxEx.Show(Me, "Es müssen alle rot markierten Felder ausgefüllt werden!", "Unvollständige Daten", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, True)
                            Exit Sub
                        End If
                        If ListBoxAdv1.CheckedItems.Count = 0 Then
                            MessageBoxEx.Show(Me, "Es wurde keine Berechtigungsgruppe ausgewählt.", "Unvollständige Daten", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, True)
                            Exit Sub
                        End If
                        If ListBoxAdv2.CheckedItems.Count = 0 Then
                            MessageBoxEx.Show(Me, "Es wurde keine Niederlassung ausgewählt.", "Unvollständige Daten", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, True)
                            Exit Sub
                        End If
                        If Tb_UserUsername.Text.ToUpper = Tb_UserPassword.Text.ToUpper Then
                            MessageBoxEx.Show(Me, "Benutzername und Passwort dürfen nicht übereinstimmen.", "Unvollständige Daten", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, True)
                            Exit Sub
                        End If
                        If Tb_UserPassword.Text = "**********" OrElse Tb_UserPasswordRepeat.Text = "**********" OrElse Tb_UserPassword.Text = "" OrElse Tb_UserPasswordRepeat.Text = "" Then
                            MessageBoxEx.Show(Me, "Es muss ein Passwort eingegeben werden.", "Unvollständige Daten", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, True)
                            Exit Sub
                        End If

                        query = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                        query = query & "`username` = ?username?, "
                        query = query & "`pass` = ?pass?, "
                        query = query & "`salt` = ?salt?, "
                        query = query & "`nachname` = ?nachname?, "
                        query = query & "`vorname` = ?vorname?, "
                        query = query & "`fullname` = ?fullname?, "
                        query = query & "`telefon` = ?telefon?, "
                        query = query & "`mobil` = ?mobil?, "
                        query = query & "`email` = ?email?, "
                        query = query & "`active` = ?active?, "

                        Dim tmpList As New List(Of String)
                        For Each lbi As ListBoxItem In ListBoxAdv1.CheckedItems
                            Dim UserGroups As New clsLoadLists.UserGroupsData
                            UserGroups = CType(lbi.Tag, clsLoadLists.UserGroupsData)
                            tmpList.Add(UserGroups.groupname)
                        Next
                        groups = String.Join(",", tmpList)
                        query = query & "`groups` = ?groups?, "

                        Dim tmpListI As New List(Of Integer)
                        For Each lbi As ListBoxItem In ListBoxAdv2.CheckedItems
                            Dim buero As New TimeShare_SearchOrders.SearchOrders.OfficeData
                            buero = CType(lbi.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                            tmpListI.Add(buero.office_id)
                        Next
                        office = String.Join(",", tmpListI.ToString)
                        query = query & "`office` = ?office?, "
                        query = query & "`image` = ?image?, "
                        query = query & "`imagesize` = ?imagesize?, "
                        If digsignaturelength > 0 Then
                            query = query & "`digsignature` = ?digsignature?, "
                            query = query & "`digsignaturelength` = ?digsignaturelength?, "
                        Else
                            Swb_UserActivateSignature.Value = False
                        End If
                        query = query & "`signatureactive` = ?signatureactive?, "
                        query = query & "`CertPassword` = ?CertPassword?, "

                        query = query & "`changed` = ?changed? "
                        query = query & ";"
                        fmbx7c1p.cmd.CommandText = query
                        fmbx7c1p.cmd.Parameters.Clear()
                        fmbx7c1p.cmd.Parameters.AddWithValue("?username?", Tb_UserUsername.Text)
                        Dim RetVal As New Helper_Secure.ReturnStruct
                        RetVal = Helper_Secure.DoPwd(Tb_UserUsername.Text, Tb_UserPassword.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?pass?", RetVal.StrValue)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?salt?", RetVal.SaltValue)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?nachname?", Tb_UserSurename.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?vorname?", Tb_UserFirstname.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?fullname?", Trim(Trim(Tb_UserSurename.Text) & " " & Trim(Tb_UserFirstname.Text)))
                        fmbx7c1p.cmd.Parameters.AddWithValue("?telefon?", Tb_UserPhoneCompany.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?mobil?", Tb_UserPhoneMobile.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?email?", Tb_UserEmail.Text)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?active?", SwitchButton1.ValueObject)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?imagesize?", FileSize)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?image?", bytes)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?changed?", Now)

                        fmbx7c1p.cmd.Parameters.AddWithValue("?digsignature?", sigbytes)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?digsignaturelength?", digsignaturelength)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?signatureactive?", Swb_UserActivateSignature.Value)
                        If Tb_UserDigSigPwd1.Text = "**********" OrElse Tb_UserDigSigPwd2.Text = "**********" Then
                            Tb_UserDigSigPwd1.Text = ""
                            Tb_UserDigSigPwd2.Text = ""
                        End If

                        If Tb_UserDigSigPwd1.Text.Trim <> "" Then
                            Helper_cCrypt.Encrypt(256, Tb_UserDigSigPwd1.Text)
                            fmbx7c1p.cmd.Parameters.AddWithValue("?CertPassword?", Helper_cCrypt.EncryptedString)
                        Else
                            fmbx7c1p.cmd.Parameters.AddWithValue("?CertPassword?", Tb_UserDigSigPwd1.Text.Trim)
                        End If
                        Helper_cCrypt.Encrypt(256, groups)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?groups?", Helper_cCrypt.EncryptedString)
                        fmbx7c1p.cmd.Parameters.AddWithValue("?office?", office)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbx7c1p))
                        fmbx7c1p.cmd.ExecuteNonQuery

                        RetVal = New Helper_Secure.ReturnStruct
                        Dim cbil As New List(Of ComboItem)
                        For Each User As clsLoadLists.UserData In clsLoadLists.UserList
                            Dim cbi1 As New ComboItem
                            cbi1.Text = User.fullname
                            cbi1.Tag = User
                            cbil.Add(cbi1)
                        Next
                        Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectUser)
                        Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectUser)
                        Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectUser, cbil)
                        Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectUser)

                        Call ClearUserFields(False, True)
                    End If
                End If
            End Using
            CreatingNewUser = False

            LabelX9.Text = "Mitarbeiterverwaltung"
            Btn_SaveUser.Enabled = False
            Btn_Close.Tag = ""


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub EnableUserFields(ByVal Enabled As Boolean)
        Tb_UserPassword.Enabled = Enabled
        Tb_UserPasswordRepeat.Enabled = Enabled
        Tb_UserSurename.Enabled = Enabled
        Tb_UserFirstname.Enabled = Enabled
        Tb_UserPhoneCompany.Enabled = Enabled
        Tb_UserPhoneMobile.Enabled = Enabled
        Tb_UserEmail.Enabled = Enabled
        SwitchButton1.Enabled = Enabled
        ListBoxAdv1.Enabled = Enabled
        ListBoxAdv2.Enabled = Enabled
        Btn_UserLoadPicture.Enabled = Enabled
        Btn_UserDeletePicture.Enabled = Enabled
        Btn_SaveUser.Enabled = Enabled

    End Sub
    Private Sub UserChanged(ByVal Control As Control)
        If Control.Name = "Tb_UserPwd1" OrElse Control.Name = "Tb_UserPwd2" Then
            If Tb_UserPassword.Text = Tb_UserPasswordRepeat.Text AndAlso Tb_UserPassword.Text <> "**********" Then
                Btn_SaveUser.Enabled = True
            Else
                Btn_SaveUser.Enabled = False
            End If
        ElseIf Control.Name = "Tb_UserDigSigPwd1" OrElse Control.Name = "Tb_UserDigSigPwd2" Then
            If Tb_UserDigSigPwd1.Text = Tb_UserDigSigPwd2.Text AndAlso Tb_UserDigSigPwd1.Text <> "**********" Then
                Btn_SaveUser.Enabled = True
            Else
                Btn_SaveUser.Enabled = False
            End If
        Else
            Btn_SaveUser.Enabled = True
        End If

        LabelX9.Text = "Benutzerverwaltung *"
        Control.Tag = "changed"
        Btn_Close.Tag = "changed"

    End Sub
    Public Function CheckCertInfo(ByVal FileName As String) As clsStructures.CertificateInfo
        Dim CheckCert As New X509Certificate2
        Dim GoOn As Boolean = False
        Dim CertPassword As String = Tb_UserDigSigPwd1.Text
        Dim CertIsValid As Boolean = False
        Dim CertInfo As New clsStructures.CertificateInfo

        Try
            CertInfo.CertIsValid = False
            Do
                Application.DoEvents()
                Try
                    CheckCert = New X509Certificate2(FileName, CertPassword)
                    GoOn = True
                    CertInfo.CertIsValid = True
                Catch ex As Exception
                    Dim hresult As Integer = ex.HResult
                    If hresult = -2147024810 AndAlso ex.Message.Contains("Das angegebene Netzwerkkennwort ist falsch") Then
                        Using dlg_frmPasswordinput As New frmPasswordInput
                            dlg_frmPasswordinput.InfoText = "Bitte geben sie hier das Passwort für die digitale Signatur ein:"
                            Dim result as DialogResult = dlg_frmPasswordinput.ShowDialog(Me)
                            If result = DialogResult.OK Then
                                CertPassword = dlg_frmPasswordinput.Password
                            Else
                                Return CertInfo
                                Exit Function
                            End If
                        End Using

                        GoOn = False
                    Else
                        'Stop
                        MessageBoxEx.Show(Me, "Es ist ein Fehler bei der Zertifikatsprüfung aufgetreten." & Environment.NewLine & "Fehlernummer: " & hresult.ToString & Environment.NewLine & "Message: " & ex.Message & Environment.NewLine & Environment.NewLine & "Es wird versucht, das Programm weiter auszuführen.", "Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return Nothing
                        Exit Function
                        'End
                    End If
                End Try
                If GoOn Then Exit Do
            Loop

            If CertInfo.CertIsValid Then
                CertInfo.Subject = CheckCert.Subject.ToString
                Dim Regex1 As New Regex("(C=[ ""A-Za-z@._-]+)(, )", RegexOptions.IgnoreCase)
                Dim res1 As Match = Regex1.Match(CertInfo.Subject & ", ")
                If (res1.Success) Then
                    CertInfo.OwnerCountry = Mid(res1.Groups(1).ToString, 3)
                End If
                Dim Regex2 As New Regex("(E=[ ""A-Za-z@._-]+)(, )", RegexOptions.IgnoreCase)
                Dim res2 As Match = Regex2.Match(CertInfo.Subject & ", ")
                If (res2.Success) Then
                    CertInfo.OwnerEmail = Mid(res2.Groups(1).ToString, 3)
                End If
                Dim Regex3 As New Regex("(OU=[ ""A-Za-z@._-]+)(, )", RegexOptions.IgnoreCase)
                Dim res3 As Match = Regex3.Match(CertInfo.Subject & ", ")
                If (res3.Success) Then
                    CertInfo.OwnerOrgUnit = Mid(res3.Groups(1).ToString, 4)
                End If
                Dim Regex4 As New Regex("(O=[ ""A-Za-z@._-]+)(, )", RegexOptions.IgnoreCase)
                Dim res4 As Match = Regex4.Match(CertInfo.Subject & ", ")
                If (res4.Success) Then
                    CertInfo.OwnerOrg = Mid(res4.Groups(1).ToString, 3)
                End If
                Dim Regex5 As New Regex("(CN=[ ""A-Za-z@._-]+)(, )", RegexOptions.IgnoreCase)
                Dim res5 As Match = Regex5.Match(CertInfo.Subject & ", ")
                If (res5.Success) Then
                    CertInfo.OwnerName = Mid(res5.Groups(1).ToString, 4)
                End If

                CertInfo.Issuer = CheckCert.Issuer
                CertInfo.Version = CheckCert.Version
                CertInfo.ValidDate = CheckCert.NotBefore
                CertInfo.ExpiryDate = CheckCert.NotAfter
                CertInfo.Thumbprint = CheckCert.Thumbprint
                CertInfo.SerialNumber = CheckCert.SerialNumber
                CertInfo.FriendlyName = CheckCert.FriendlyName
                CertInfo.PublicKeyFormat = CheckCert.PublicKey.EncodedKeyValue.Format(True)
                CertInfo.RawDataLength = CheckCert.RawData.Length
                CertInfo.CertificateToString = CheckCert.ToString
                CertInfo.CertificateToXMLString = CheckCert.PublicKey.Key.ToXmlString(False)
                Tb_UserDigSigPwd1.Text = CertPassword
                Tb_UserDigSigPwd2.Text = CertPassword
            Else
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return CertInfo
    End Function

    Private Sub Cbb_SelectUser_TextChanged(sender As Object, e As EventArgs) Handles Cbb_SelectUser.TextChanged
        If Cbb_SelectUser.Text = "" Then
            Call EnableUserFields(False)
        End If
    End Sub
    Private Sub Cbb_SelectUser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SelectUser.SelectedIndexChanged

        Try
            Call LoadUserData()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub ListBoxAdv1_ItemCheck(sender As Object, e As ListBoxAdvItemCheckEventArgs) Handles ListBoxAdv1.ItemCheck
        Call UserChanged(ListBoxAdv1)
    End Sub
    Private Sub ListBoxAdv2_ItemCheck(sender As Object, e As ListBoxAdvItemCheckEventArgs) Handles ListBoxAdv2.ItemCheck
        Call UserChanged(ListBoxAdv2)
    End Sub
    Private Sub TextBoxX2_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserUsername.TextChanged
        Call UserChanged(Tb_UserUsername)
    End Sub
    Private Sub Tb_UserPwd1_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserPassword.TextChanged
        Call UserChanged(Tb_UserPassword)
    End Sub
    Private Sub Tb_UserPwd2_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserPasswordRepeat.TextChanged
        Call UserChanged(Tb_UserPasswordRepeat)
    End Sub
    Private Sub TextBoxX4_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserSurename.TextChanged
        Call UserChanged(Tb_UserSurename)
    End Sub
    Private Sub TextBoxX5_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserFirstname.TextChanged
        Call UserChanged(Tb_UserFirstname)
    End Sub
    Private Sub TextBoxX7_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserPhoneCompany.TextChanged
        Call UserChanged(Tb_UserPhoneCompany)
    End Sub
    Private Sub TextBoxX8_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserPhoneMobile.TextChanged
        Call UserChanged(Tb_UserPhoneMobile)
    End Sub
    Private Sub TextBoxX9_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserEmail.TextChanged
        Call UserChanged(Tb_UserEmail)
    End Sub
    Private Sub SwitchButton1_ValueChanged(sender As Object, e As EventArgs) Handles SwitchButton1.ValueChanged
        Call UserChanged(SwitchButton1)
    End Sub
    Private Sub Btn_UserLoadPicture_Click(sender As Object, e As EventArgs) Handles Btn_UserLoadPicture.Click
        OpenFileDialog1.Title = "Benutzerbild laden"
        OpenFileDialog1.DefaultExt = ".jpg"
        OpenFileDialog1.Filter = "Bilder|*.jpg|Alle Dateien|*.*"
        If OpenFileDialog1.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim filename As String = OpenFileDialog1.FileName
            MA_ImagePath = filename
            PictB_UserUserImage.Load(filename)
            Call UserChanged(PictB_UserUserImage)
        End If
    End Sub
    Private Sub Btn_UserDeletePicture_Click(sender As Object, e As EventArgs) Handles Btn_UserDeletePicture.Click
        PictB_UserUserImage.Image = Nothing
        Call UserChanged(PictB_UserUserImage)
    End Sub
    Private Sub Btn_SaveUser_Click(sender As Object, e As EventArgs) Handles Btn_SaveUser.Click

        Try
            Call SaveUserData()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_DeleteUser_Click(sender As Object, e As EventArgs) Handles Btn_DeleteUser.Click

        Dim query As String = ""
        Dim total As Integer = 0
        Dim DoDelete As Boolean = False
        Try
            Using fmbx81p As New clsDBconnect
                If fmbx81p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    Select Case MessageBoxEx.Show(Me, "Bitte bestätigen Sie mit OK, dass der aktuelle Benutzer gelöscht werden soll." & Environment.NewLine & "" & Environment.NewLine & "Die Löschung ist nicht rückgängig zu machen.", "Benutzer löschen", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, True)
                        Case DialogResult.OK
                            query = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_user & "` WHERE "
                            query = query & "`fullname` LIKE ?fullname? "
                            query = query & ";"
                            fmbx81p.cmd.CommandText = query
                            fmbx81p.cmd.Parameters.Clear()
                            fmbx81p.cmd.Parameters.AddWithValue("?fullname?", Cbb_SelectUser.Text)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbx81p))
                            fmbx81p.cmd.ExecuteNonQuery()
                            Call ClearUserFields(False, True)
                            Dim cbil As New List(Of ComboItem)
                            For Each Office As clsLoadLists.UserData In clsLoadLists.UserList
                                Dim cbi As New ComboItem
                                cbi.Text = Office.fullname
                                cbi.Tag = Office
                                cbil.Add(cbi)
                            Next
                            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectUser)
                            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectUser)
                            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectUser, cbil)
                            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectUser)
                        Case DialogResult.Cancel

                    End Select

                End If
            End Using
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_NewUser_Click(sender As Object, e As EventArgs) Handles Btn_NewUser.Click
        CreatingNewUser = True

        Try
            Cbb_SelectUser.Text = ""
            Call ClearUserFields(False, True)
            Call EnableUserFields(True)
            Tb_UserUsername.ReadOnly = False

            Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(ListBoxAdv1)
            Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(ListBoxAdv2)
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv1)
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(ListBoxAdv2)
            For Each UserGroups As clsLoadLists.UserGroupsData In clsLoadLists.UserGroupsList
                Dim lbi As New ListBoxItem
                lbi.Text = UserGroups.groupname
                lbi.Tag = UserGroups
                If UserGroups.isdefault Then
                    lbi.CheckState = CheckState.Checked
                Else
                    lbi.CheckState = CheckState.Unchecked
                End If
                Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv1, lbi)
            Next

            For Each buero As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                Dim lbi As New ListBoxItem
                lbi.Text = buero.name
                lbi.Tag = buero
                lbi.CheckState = CheckState.Checked
                Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv2, lbi)
            Next
            Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(ListBoxAdv1)
            Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(ListBoxAdv2)
            Call ListBoxAdv1_ItemClick(New Object, New EventArgs)
            Call ListBoxAdv2_ItemClick(New Object, New EventArgs)
            Tb_UserUsername.Focus()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub ListBoxAdv1_ItemClick(sender As Object, e As EventArgs) Handles ListBoxAdv1.ItemClick
        'ListBoxAdv1.BackgroundStyle.Border = eStyleBorderType.Solid
        'ListBoxAdv1.BackgroundStyle.BorderWidth = 1
        'If ListBoxAdv1.CheckedItems.Count = 0 Then
        '    ListBoxAdv1.BackgroundImage = My.Resources.cancel_16
        '    ListBoxAdv1.BackgroundStyle.BorderColor = Color.Red
        'Else
        '    ListBoxAdv1.BackgroundImage = My.Resources.save_blue_16
        '    ListBoxAdv1.BackgroundStyle.BorderColor = Color.Lime
        'End If
    End Sub
    Private Sub ListBoxAdv2_ItemClick(sender As Object, e As EventArgs) Handles ListBoxAdv2.ItemClick
        'ListBoxAdv2.BackgroundStyle.Border = eStyleBorderType.Solid
        'If ListBoxAdv2.CheckedItems.Count = 0 Then
        '    ListBoxAdv2.BackgroundImage = My.Resources.cancel_16
        '    ListBoxAdv2.BackgroundStyle.BorderColor = Color.Red
        'Else
        '    ListBoxAdv2.BackgroundImage = My.Resources.save_blue_16
        '    ListBoxAdv2.BackgroundStyle.BorderColor = Color.Lime
        'End If

    End Sub
    Private Sub TextBoxX37_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX37.TextChanged
        If Not String.IsNullOrWhiteSpace(TextBoxX37.Text) Then
            Btn_UserAddGroupToList.Enabled = True
        Else
            Btn_UserAddGroupToList.Enabled = False
        End If
    End Sub
    Private Sub Btn_UserAddGroupToList_Click(sender As Object, e As EventArgs) Handles Btn_UserAddGroupToList.Click
        Dim NewUserGroup As New clsLoadLists.UserGroupsData
        NewUserGroup.groupname = TextBoxX37.Text
        NewUserGroup.friendlyname = TextBoxX37.Text
        Dim lbi As New ListBoxItem
        lbi.Text = NewUserGroup.groupname
        lbi.Tag = NewUserGroup
        lbi.CheckState = CheckState.Checked
        Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv1, lbi)

        TextBoxX37.Enabled = False
        TextBoxX37.Text = ""
        Btn_UserAddGroupToList.Enabled = False
        Call UserChanged(ListBoxAdv1)
    End Sub
    Private Sub TextBoxX38_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX38.TextChanged
        If Not String.IsNullOrWhiteSpace(TextBoxX38.Text) Then
            Btn_UserAddOfficeToList.Enabled = True
        Else
            Btn_UserAddOfficeToList.Enabled = False
        End If
    End Sub
    Private Sub Btn_UserAddOfficeToList_Click(sender As Object, e As EventArgs) Handles Btn_UserAddOfficeToList.Click
        Dim NewBuero As New TimeShare_SearchOrders.SearchOrders.OfficeData
        NewBuero.name = TextBoxX38.Text
        Dim lbi As New ListBoxItem
        lbi.Text = NewBuero.name
        lbi.Tag = NewBuero
        lbi.CheckState = CheckState.Checked
        Helper_Invoke.Invoke_ListBoxAdv_Items_Add(ListBoxAdv2, lbi)

        TextBoxX38.Enabled = False
        TextBoxX38.Text = ""
        Call UserChanged(ListBoxAdv2)
        Btn_UserAddOfficeToList.Enabled = False
    End Sub
    Private Sub Btn_UserSelectDigitalSignatureFile_Click(sender As Object, e As EventArgs) Handles Btn_UserSelectDigitalSignatureFile.Click
        Call UserChanged(Btn_UserSelectDigitalSignatureFile)
        Dim SignatureFile As String = ""
        Dim sigbytes As Byte() = Nothing
        Dim digsignaturelength As Long = 0
        Dim cbi As New ComboItem
        Dim Udata As New clsLoadLists.UserData
        Dim fullname As String = Cbb_SelectUser.Text

        OpenFileDialog1.Title = "persönl. Signaturdatei"
        OpenFileDialog1.DefaultExt = ".pfx"
        OpenFileDialog1.Filter = "Signaturen|*.pfx|Alle Dateien|*.*"
        OpenFileDialog1.InitialDirectory = Helper.GetAppPath()
        If OpenFileDialog1.ShowDialog(Me) = DialogResult.OK Then
            SignatureFile = OpenFileDialog1.FileName
            Btn_UserSelectDigitalSignatureFile.Tag = SignatureFile

            If Not String.IsNullOrEmpty(SignatureFile) AndAlso File.Exists(SignatureFile) Then
                Using fs As Stream = File.Open(SignatureFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                    digsignaturelength = fs.Length
                    Using br As New BinaryReader(fs)
                        sigbytes = br.ReadBytes(CInt(digsignaturelength))
                    End Using
                End Using
                Dim query_fmbusdsfc1p As String = ""
                Using fmbusdsfc1p As New clsDBconnect
                    If fmbusdsfc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        If CreatingNewUser = False Then
                            cbi = CType(Cbb_SelectUser.SelectedItem, ComboItem)
                            Udata = CType(cbi.Tag, clsLoadLists.UserData)
                            query_fmbusdsfc1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & "`digsignaturelength` = ?digsignaturelength?, "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & "`digsignature` = ?digsignature?, "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & "`signatureactive` = ?signatureactive? "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & "WHERE "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & "`id` = ?id? "
                            query_fmbusdsfc1p = query_fmbusdsfc1p & ";"
                            fmbusdsfc1p.cmd.CommandText = query_fmbusdsfc1p
                            fmbusdsfc1p.cmd.Parameters.Clear()
                            fmbusdsfc1p.cmd.Parameters.AddWithValue("?digsignaturelength?", digsignaturelength)
                            fmbusdsfc1p.cmd.Parameters.AddWithValue("?digsignature?", sigbytes)
                            fmbusdsfc1p.cmd.Parameters.AddWithValue("?signatureactive?", Swb_UserActivateSignature.Value)
                            fmbusdsfc1p.cmd.Parameters.AddWithValue("?id?", Udata.id)
                        Else
                        End If
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbusdsfc1p))
                        fmbusdsfc1p.cmd.ExecuteNonQuery
                        'LabelX100.SymbolColor = Color.Green
                        'LabelX100.Symbol = ChrW(CInt("&Hf00c"))
                        'LabelX100.SymbolColor = Color.Red
                        'LabelX100.Symbol = ChrW(CInt("&Hf00d"))
                        If digsignaturelength > 0 Then
                            If fullname = MainProgram.clsMain.LoggedOnUser.fullname Then
                                Dim TempPath As String = HelperLocal.GetTempPath
                                Dim TempFileName As String = TempPath & "signature.pfx"
                                If TempFileName <> "" AndAlso File.Exists(TempFileName) Then
                                    File.Delete(TempFileName)
                                End If
                                My.Computer.FileSystem.WriteAllBytes(TempFileName, sigbytes, True)
                            End If
                            LabelX100.SymbolColor = Color.Green
                            LabelX100.Symbol = ChrW(CInt("&Hf00c"))
                        Else
                            LabelX100.SymbolColor = Color.Red
                            LabelX100.Symbol = ChrW(CInt("&Hf00d"))
                        End If
                    End If
                End Using

            End If

        End If
    End Sub
    Private Sub Swb_UserActivateSignature_ValueChanged(sender As Object, e As EventArgs) Handles Swb_UserActivateSignature.ValueChanged
        Call UserChanged(Swb_UserActivateSignature)
    End Sub
    Private Sub Tb_UserDigSigPwd1_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserDigSigPwd1.TextChanged
        Call UserChanged(Tb_UserDigSigPwd1)
    End Sub
    Private Sub Tb_UserDigSigPwd2_TextChanged(sender As Object, e As EventArgs) Handles Tb_UserDigSigPwd2.TextChanged
        Call UserChanged(Tb_UserDigSigPwd2)
    End Sub
    Private Sub Btn_UserGroupNew_Click(sender As Object, e As EventArgs) Handles Btn_UserGroupNew.Click

    End Sub
    Private Sub Btn_UserGroupRemove_Click(sender As Object, e As EventArgs) Handles Btn_UserGroupRemove.Click

    End Sub
    Private Sub Btn_UserOfficeNew_Click(sender As Object, e As EventArgs) Handles Btn_UserOfficeNew.Click

    End Sub
    Private Sub Btn_UserOfficeRemove_Click(sender As Object, e As EventArgs) Handles Btn_UserOfficeRemove.Click

    End Sub

End Class