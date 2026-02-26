Imports System.Drawing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports log4net.Core
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Employees
    Private CreatingNewEmployee As Boolean = False
    Private Emp_ImagePath As String = ""
    Private StillLoading As Boolean = False

#Region "Properties"

#End Region

#Region "Form"
    Private Sub frmMDI_Employees_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            StillLoading = True
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Btn_Close.Tag = ""

            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Me.Show()
        End Using



    End Sub
    Private Sub frmMDI_Employees_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            HelperLocal.CloseWaitForm = True
            StillLoading = False
            Call EnableEmployeeFields(False)
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.Default)
            Me.Opacity = 1
        End Using



    End Sub
    Private Sub InitForm()
        Using FormMain As New frmMain
            CircularProgress1.IsRunning = True
            CircularProgress1.Visible = True
            Call frmMain.WriteInfo(formMain.Lbl_Info, "Listen werden aufgebaut.")
            Call ClearEmployeeFields(False, True)
            Call frmMain.WriteInfo(formMain.Lbl_Info, "")
            Call ClearEmployeeFields(False, False)
            CircularProgress1.IsRunning = False
            CircularProgress1.Visible = False
        End Using
    End Sub
    Private Sub frmMDI_Employees_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_ManageEmployee, True)
        End Using

    End Sub

#End Region

    Private Sub LoadEmployeeData()
        Dim groups As String = ""
        Dim office As String = ""
        Dim personal1 As String = ""
        Dim personal As New clsLoadLists.PersonalData
        Dim cbi As New ComboItem
        Dim query_fmcbe5sic1p As String = ""

        Try
            CreatingNewEmployee = False
            Call ClearEmployeeFields(False, False)
            cbi = CType(Cbb_SelectEmployee.SelectedItem, ComboItem)
            Call Helper_Logger.writelog(Level.Debug, "Lade Mitarbeiterdaten von " & cbi.Text)

            Using fmcbe5sic1p As New clsDBconnect
                If fmcbe5sic1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmcbe5sic1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_personal & "` WHERE "
                    query_fmcbe5sic1p = query_fmcbe5sic1p & "`fullname` LIKE ?fullname? "
                    query_fmcbe5sic1p = query_fmcbe5sic1p & ";"
                    fmcbe5sic1p.cmd.CommandText = query_fmcbe5sic1p
                    fmcbe5sic1p.cmd.Parameters.Clear()
                    fmcbe5sic1p.cmd.Parameters.AddWithValue("?fullname?", cbi.Text)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmcbe5sic1p))
                    Using reader_fmcbe5sic1p As MySqlDataReader = fmcbe5sic1p.cmd.ExecuteReader
                        While reader_fmcbe5sic1p.Read()
                            Application.DoEvents()
                            personal.id = Helper_Convert.ConvertToInteger(reader_fmcbe5sic1p("id"), 0) 
                            personal.name = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("name"), False, "") 
                            personal.vorname = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("vorname"), False, "") 
                            personal.fullname = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("fullname"), False, "") 
                            personal.office_id = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("office_id"), False, "") 
                            personal.groups = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("groups"), False, "") 
                            personal.employment = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("employment"), False, "") 
                            personal.phone_office = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("phone_office"), False, "") 
                            personal.phone_office_mobile = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("phone_office_mobile"), False, "") 
                            personal.phone_private = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("phone_private"), False, "") 
                            personal.phone_private_mobile = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("phone_private_mobile"), False, "") 
                            personal.email_office = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("email_office"), False, "") 
                            personal.email_private = Helper_Convert.ConvertToString(reader_fmcbe5sic1p("email_private"), False, "") 
                            personal.active = Helper_Convert.ConvertToBoolean(reader_fmcbe5sic1p("active"), False) 

                            Dim FileSize As Integer = Helper_Convert.ConvertToInteger(reader_fmcbe5sic1p("imagesize"), 0) 
                            If FileSize <> 0 Then
                                Dim byteImage(CInt(FileSize)) As Byte
                                reader_fmcbe5sic1p.GetBytes(reader_fmcbe5sic1p.GetOrdinal("image"), 0, byteImage, 0, CInt(FileSize))
                                Dim Image As Image = Helper.byteArrayToImage(byteImage)
                                Helper_Invoke.Invoke_PictureBox_Image(PictureBox2, Image)
                            End If

                            Tb_Firstname.Text = personal.vorname
                            Tb_Surename.Text = personal.name
                            Tb_FullName.Text = personal.fullname
                            Tb_PhoneWork.Text = personal.phone_office
                            Tb_PhoneMobile1.Text = personal.phone_office_mobile
                            Tb_PhonePrivate.Text = personal.phone_private
                            Tb_PhoneMobile2.Text = personal.phone_private_mobile
                            Tb_EmailWork.Text = personal.email_office
                            Tb_EmailPrivate.Text = personal.email_private
                            SwBtn_EmployeeActive.Value = personal.active

                        End While
                    End Using
                End If
            End Using

            Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(Lba_AdminEmployee_Offices)
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(Lba_AdminEmployee_Offices)
            Dim officeSplit() As String = personal.office_id.Split(CType(",", Char()))
            For Each buero As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                Dim lbi As New ListBoxItem
                lbi.Text = buero.name
                lbi.Tag = buero
                If officeSplit.ToList.Contains(buero.office_id.ToString) Then
                    lbi.CheckState = CheckState.Checked
                End If
                Helper_Invoke.Invoke_ListBoxAdv_Items_Add(Lba_AdminEmployee_Offices, lbi)
            Next
            Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(Lba_AdminEmployee_Offices)

            Dim lbif As Integer = -1
            Dim SuchStr As String = ""
            Helper_InvokeLocal.Invoke_RadioListBox_BeginUpdate(Rlb_AdminEmployee_Groups)
            Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Groups)
            Dim groupsSplit() As String = personal.groups.Split(CType(",", Char()))
            For Each PersonalGroup As clsLoadLists.PersonalGroupDef In clsLoadLists.PersonalGroupList
                Dim lbi As New ListBoxItem
                lbi.Text = PersonalGroup.groups
                lbi.Tag = PersonalGroup
                If groupsSplit.ToList.Contains(CStr(PersonalGroup.groups)) Then
                    SuchStr = PersonalGroup.groups
                End If
                Helper_InvokeLocal.Invoke_RadioListBox_Items_Add(Rlb_AdminEmployee_Groups, lbi)
            Next
            Helper_InvokeLocal.Invoke_RadioListBox_EndUpdate(Rlb_AdminEmployee_Groups)
            For Each lbi1 As ListBoxItem In Rlb_AdminEmployee_Groups.Items
                If lbi1.Text = SuchStr Then
                    Rlb_AdminEmployee_Groups.SelectedItem = lbi1
                    Exit For
                End If
            Next
            If IsNothing(Rlb_AdminEmployee_Groups.SelectedItem) AndAlso Rlb_AdminEmployee_Groups.Items.Count > 0 Then
                Rlb_AdminEmployee_Groups.SetSelected(0, True)
            End If

            Helper_InvokeLocal.Invoke_RadioListBox_BeginUpdate(Rlb_AdminEmployee_Employment)
            Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Employment)
            Dim employmentSplit() As String = personal.employment.Split(CType(",", Char()))
            For Each employment As clsLoadLists.EmploymentDef In clsLoadLists.EmploymentList
                Dim lbi As New ListBoxItem
                lbi.Text = employment.name
                lbi.Tag = employment
                Helper_InvokeLocal.Invoke_RadioListBox_Items_Add(Rlb_AdminEmployee_Employment, lbi)
                If employmentSplit.ToList.Contains(CStr(employment.employment_id)) Then
                    SuchStr = employment.name
                End If
            Next
            Helper_InvokeLocal.Invoke_RadioListBox_EndUpdate(Rlb_AdminEmployee_Employment)
            For Each lbi1 As ListBoxItem In Rlb_AdminEmployee_Employment.Items
                If lbi1.Text = SuchStr Then
                    Rlb_AdminEmployee_Employment.SelectedItem = lbi1
                    Exit For
                End If
            Next
            If IsNothing(Rlb_AdminEmployee_Employment.SelectedItem) AndAlso Rlb_AdminEmployee_Employment.Items.Count > 0 Then
                Rlb_AdminEmployee_Employment.SetSelected(0, True)
            End If

            Call EnableEmployeeFields(True)
            LabelX11.Text = "Mitarbeiterverwaltung"
            Btn_SaveEmployeeData.Enabled = False

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SaveEmployeeData()
        Dim cbi As New ComboItem
        Dim query_fmbx5c1p As String = ""
        Dim groups As String = ""
        Dim Office As String = ""
        Dim Employment As String = ""
        Dim bytes As Byte() = Nothing
        Dim FileSize As Long = 0
        Try
            Call Helper_Logger.writelog(Level.Debug, "Speichere Mitarbeiterdaten von " & Tb_FullName.Text)

            SuperValidator1.Enabled = True
            SuperValidator1.Validate()
            If SuperValidator1.LastFailedValidationResults.Count > 0 Then
                'For Each valid As ValidatorControlPair In SuperValidator1.LastFailedValidationResults
                '    a = valid.Control.Name
                'Next
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(Emp_ImagePath) AndAlso File.Exists(Emp_ImagePath) Then
                Using fs As Stream = File.Open(Emp_ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    FileSize = fs.Length
                    Using br As New BinaryReader(fs)
                        bytes = br.ReadBytes(CInt(FileSize))
                    End Using
                End Using
            End If

            cbi = CType(Cbb_SelectEmployee.SelectedItem, ComboItem)
            Using fmbx5c1p As New clsDBconnect
                If fmbx5c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    If Not CreatingNewEmployee Then 'update
                        query_fmbx5c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_personal & "` SET "
                        If CStr(Tb_Firstname.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`name` = ?name?, "
                        If CStr(Tb_Surename.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`vorname` = ?vorname?, "
                        If CStr(Lba_AdminEmployee_Offices.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`office_id` = ?office_id?, "
                        If CStr(Rlb_AdminEmployee_Groups.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`groups` = ?groups?, "
                        If CStr(Rlb_AdminEmployee_Employment.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`employment` = ?employment?, "
                        If CStr(Tb_PhoneWork.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`phone_office` = ?phone_office?, "
                        If CStr(Tb_PhoneMobile1.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`phone_office_mobile` = ?phone_office_mobile?, "
                        If CStr(Tb_PhonePrivate.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`phone_private` = ?phone_private?, "
                        If CStr(Tb_PhoneMobile2.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`phone_private_mobile` = ?phone_private_mobile?, "
                        If CStr(Tb_EmailWork.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`email_office` = ?email_office?, "
                        If CStr(Tb_EmailPrivate.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`email_private` = ?email_private?, "
                        If CStr(SwBtn_EmployeeActive.Tag) = "changed" Then query_fmbx5c1p = query_fmbx5c1p & "`active` = ?active?, "
                        If CStr(PictureBox2.Tag) = "changed" Then
                            query_fmbx5c1p = query_fmbx5c1p & "`image` = ?image?, "
                            query_fmbx5c1p = query_fmbx5c1p & "`imagesize` = ?imagesize?, "
                        End If
                        query_fmbx5c1p = query_fmbx5c1p & "`fullname` = ?fullname? "
                        query_fmbx5c1p = query_fmbx5c1p & "WHERE "
                        query_fmbx5c1p = query_fmbx5c1p & "`id` = ?id?"
                        query_fmbx5c1p = query_fmbx5c1p & ";"
                    Else    'insert
                        query_fmbx5c1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_personal & "` ("
                        query_fmbx5c1p = query_fmbx5c1p & "`id`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`name`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`vorname`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`fullname`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`office_id`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`groups`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`employment`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`phone_office`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`phone_office_mobile`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`phone_private`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`phone_private_mobile`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`email_office`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`email_private`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`image`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`imagesize`, "
                        query_fmbx5c1p = query_fmbx5c1p & "`active` "
                        query_fmbx5c1p = query_fmbx5c1p & ") VALUES ( "
                        query_fmbx5c1p = query_fmbx5c1p & "NULL, "
                        query_fmbx5c1p = query_fmbx5c1p & "?name?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?vorname?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?fullname?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?office_id?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?groups?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?employment?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?phone_office?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?phone_office_mobile?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?phone_private?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?phone_private_mobile?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?email_office?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?email_private?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?image?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?imagesize?, "
                        query_fmbx5c1p = query_fmbx5c1p & "?active? "
                        query_fmbx5c1p = query_fmbx5c1p & ") "
                        query_fmbx5c1p = query_fmbx5c1p & "; "

                    End If
                    fmbx5c1p.cmd.CommandText = query_fmbx5c1p
                    fmbx5c1p.cmd.Parameters.Clear()
                    Dim id As Integer = 0
                    If Not IsNothing(cbi) Then
                        Dim cbiTag As New clsLoadLists.PersonalData
                        cbiTag = CType(cbi.Tag, clsLoadLists.PersonalData)
                        id = cbiTag.id
                    End If

                    If CStr(Lba_AdminEmployee_Offices.Tag) = "changed" Then
                        Dim tmpList As New List(Of String)
                        For Each lbi As ListBoxItem In Lba_AdminEmployee_Offices.CheckedItems
                            Dim Offices As New TimeShare_SearchOrders.SearchOrders.OfficeData
                            Offices = CType(lbi.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                            tmpList.Add(CStr(Offices.office_id))
                        Next
                        Office = String.Join(",", tmpList)
                    End If

                    Dim rlbi As New ListBoxItem
                    rlbi = CType(Rlb_AdminEmployee_Groups.SelectedItem, ListBoxItem)
                    Dim PersonalGroups As New clsLoadLists.PersonalGroupDef
                    PersonalGroups = CType(rlbi.Tag, clsLoadLists.PersonalGroupDef)
                    groups = CStr(PersonalGroups.groups)

                    rlbi = CType(Rlb_AdminEmployee_Employment.SelectedItem, ListBoxItem)
                    Dim Employments As New clsLoadLists.EmploymentDef
                    Employments = CType(rlbi.Tag, clsLoadLists.EmploymentDef)
                    Employment = CStr(Employments.employment_id)

                    fmbx5c1p.cmd.Parameters.AddWithValue("?id?", id)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?name?", Tb_Surename.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?vorname?", Tb_Firstname.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?fullname?", Tb_FullName.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?office_id?", Office)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?groups?", groups)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?employment?", Employment)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?phone_office?", Tb_PhoneWork.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?phone_office_mobile?", Tb_PhoneMobile1.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?phone_private?", Tb_PhonePrivate.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?phone_private_mobile?", Tb_PhoneMobile2.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?email_office?", Tb_EmailWork.Text)
                    fmbx5c1p.cmd.Parameters.AddWithValue("?email_private?", Tb_EmailPrivate.Text)
                    If FileSize > 0 AndAlso Not IsNothing(bytes) Then
                        fmbx5c1p.cmd.Parameters.AddWithValue("?image?", bytes)
                        fmbx5c1p.cmd.Parameters.AddWithValue("?imagesize?", FileSize)
                    Else
                        fmbx5c1p.cmd.Parameters.AddWithValue("?image?", vbNull)
                        fmbx5c1p.cmd.Parameters.AddWithValue("?imagesize?", 0)
                    End If
                    fmbx5c1p.cmd.Parameters.AddWithValue("?active?", SwBtn_EmployeeActive.Value)
                    'Debug.Print(clsHelperDB.ParameterQuery(fmbx5c1p))
                    fmbx5c1p.cmd.ExecuteNonQuery
                End If
            End Using
            If CreatingNewEmployee Then 'insert
                Dim tmp As String = Tb_FullName.Text
                Call ClearEmployeeFields(True, True)

                Dim cbil As New List(Of ComboItem)
                For Each Personal As clsLoadLists.PersonalData In clsLoadLists.PersonalList(true)
                    Dim cbi1 As New ComboItem
                    cbi1.Text = Personal.fullname
                    cbi1.Tag = Personal
                    cbil.Add(cbi1)
                Next
                Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectEmployee)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectEmployee)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectEmployee, cbil)
                Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectEmployee)



                tmp = ""
            End If
            LabelX11.Text = "Mitarbeiterverwaltung"
            Btn_SaveEmployeeData.Enabled = False

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SwBtn_EmployeeActive_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_EmployeeActive.ValueChanged
        Call EmployeesChanged(SwBtn_EmployeeActive)
    End Sub
    Private Sub EmployeesChanged(ByVal Control As Control)
        If Not StillLoading Then
            Control.Tag = "changed"
            Btn_Close.Tag = "changed"
            Call Helper_Logger.writelog(Level.Debug, "Geändert wurde: " & Control.Name)
            Helper_Invoke.Invoke_Control_Text(LabelX11, "Mitarbeiterverwaltung *")
            Helper_Invoke.Invoke_Control_Enabled(Btn_SaveEmployeeData, True)
            If Control.Name = "Tb_Surename" OrElse Control.Name = "Tb_Firstname" Then
                Tb_FullName.Text = Tb_Surename.Text & " " & Tb_Firstname.Text
            End If
        End If

    End Sub
    Private Sub EnableEmployeeFields(ByVal Enabled As Boolean)
        StillLoading = True
        Tb_Surename.Enabled = Enabled
        Tb_Firstname.Enabled = Enabled
        Tb_FullName.Enabled = Enabled
        Tb_PhoneWork.Enabled = Enabled
        Tb_PhoneMobile1.Enabled = Enabled
        Tb_PhonePrivate.Enabled = Enabled
        Tb_PhoneMobile2.Enabled = Enabled
        Tb_EmailWork.Enabled = Enabled
        Tb_EmailPrivate.Enabled = Enabled
        Lba_AdminEmployee_Offices.Enabled = Enabled
        Rlb_AdminEmployee_Groups.Enabled = Enabled
        Rlb_AdminEmployee_Employment.Enabled = Enabled
        Btn_EmployeeLoadPicture.Enabled = Enabled
        Btn_EmployeeDeletePicture.Enabled = Enabled
        SwBtn_EmployeeActive.Enabled = Enabled

        StillLoading = False
    End Sub
    Private Sub ClearEmployeeFields(Optional OnlyClearTags As Boolean = False, Optional ByVal IncludeComboBox As Boolean = True)
        Try
            StillLoading = True
            If Not OnlyClearTags Then
                Helper_Invoke.Invoke_Control_Text(Tb_Surename, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_Firstname, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_FullName, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_PhoneWork, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_PhoneMobile1, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_PhonePrivate, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_PhoneMobile2, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_EmailWork, "", "")
                Helper_Invoke.Invoke_Control_Text(Tb_EmailPrivate, "", "")
                For Each lbi As ListBoxItem In Lba_AdminEmployee_Offices.CheckedItems
                    lbi.CheckState = CheckState.Unchecked
                Next
                Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Groups)
                Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Employment)
                Helper_InvokeLocal.Invoke_RadioListBox_SelectedItem(Rlb_AdminEmployee_Groups, Nothing)
                Helper_InvokeLocal.Invoke_RadioListBox_SelectedItem(Rlb_AdminEmployee_Employment, Nothing)
                Helper_Invoke.Invoke_PictureBox_Image(PictureBox2, My.Resources.Person_Undefined, "")
                Emp_ImagePath = ""
            End If
            Helper_Invoke.Invoke_Control_Tag(Lba_AdminEmployee_Offices, "")
            Helper_Invoke.Invoke_Control_Tag(Rlb_AdminEmployee_Groups, "")
            Helper_Invoke.Invoke_Control_Tag(Rlb_AdminEmployee_Employment, "")
            Helper_Invoke.Invoke_Control_Tag(PictureBox2, "")

            Helper_Invoke.Invoke_Control_Text(LabelX11, "Mitarbeiterverwaltung", "")
            Helper_Invoke.Invoke_Control_Enabled(Btn_SaveEmployeeData, False)

            If IncludeComboBox Then
                Dim cbil As New List(Of ComboItem)
                For Each Personal As clsLoadLists.PersonalData In clsLoadLists.PersonalList(true)
                    Dim cbi As New ComboItem
                    cbi.Text = Personal.fullname
                    cbi.Tag = Personal
                    cbil.Add(cbi)
                Next
                Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectEmployee)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectEmployee)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectEmployee, cbil)
                Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectEmployee)
            End If
            StillLoading = False

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Sub Cbb_SelectEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SelectEmployee.SelectedIndexChanged
        Try
            Call LoadEmployeeData()
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_EmployeeLoadPicture_Click(sender As Object, e As EventArgs) Handles Btn_EmployeeLoadPicture.Click
        OpenFileDialog1.Title = "Mitarbeiterbild laden"
        OpenFileDialog1.DefaultExt = ".jpg"
        OpenFileDialog1.Filter = "Bilder|*.jpg|Alle Dateien|*.*"
        If OpenFileDialog1.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim filename As String = OpenFileDialog1.FileName
            Emp_ImagePath = filename
            PictureBox2.Load(filename)
            Call EmployeesChanged(PictureBox2)
        End If
    End Sub
    Private Sub Btn_EmployeeDeletePicture_Click(sender As Object, e As EventArgs) Handles Btn_EmployeeDeletePicture.Click
        PictureBox2.Image = Nothing
        PictureBox2.Tag = "changed"
    End Sub
    Private Sub Btn_SaveEmployeeData_Click(sender As Object, e As EventArgs) Handles Btn_SaveEmployeeData.Click
        Try
            Call SaveEmployeeData()
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub TextBoxX26_TextChanged(sender As Object, e As EventArgs) Handles Tb_Firstname.TextChanged
        Call EmployeesChanged(Tb_Firstname)
    End Sub
    Private Sub TextBoxX35_TextChanged(sender As Object, e As EventArgs) Handles Tb_EmailPrivate.TextChanged
        Call EmployeesChanged(Tb_EmailPrivate)
    End Sub
    Private Sub TextBoxX36_TextChanged(sender As Object, e As EventArgs) Handles Tb_FullName.TextChanged
        Call EmployeesChanged(Tb_FullName)
    End Sub
    Private Sub TextBoxX30_TextChanged(sender As Object, e As EventArgs) Handles Tb_PhoneWork.TextChanged
        Call EmployeesChanged(Tb_PhoneWork)
    End Sub
    Private Sub TextBoxX32_TextChanged(sender As Object, e As EventArgs) Handles Tb_PhoneMobile1.TextChanged
        Call EmployeesChanged(Tb_PhoneMobile1)
    End Sub
    Private Sub TextBoxX33_TextChanged(sender As Object, e As EventArgs) Handles Tb_PhonePrivate.TextChanged
        Call EmployeesChanged(Tb_PhonePrivate)
    End Sub
    Private Sub TextBoxX34_TextChanged(sender As Object, e As EventArgs) Handles Tb_PhoneMobile2.TextChanged
        Call EmployeesChanged(Tb_PhoneMobile2)
    End Sub
    Private Sub TextBoxX28_TextChanged(sender As Object, e As EventArgs) Handles Tb_EmailWork.TextChanged
        Call EmployeesChanged(Tb_EmailWork)
    End Sub
    Private Sub TextBoxX20_TextChanged(sender As Object, e As EventArgs) Handles Tb_Surename.TextChanged
        Call EmployeesChanged(Tb_Surename)
    End Sub
    Private Sub ListBoxAdv3_ItemCheck(sender As Object, e As EventArgs) Handles Lba_AdminEmployee_Offices.ItemCheck
        Call EmployeesChanged(Lba_AdminEmployee_Offices)
    End Sub
    Private Sub RadioListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Rlb_AdminEmployee_Groups.SelectedIndexChanged
        Call EmployeesChanged(Rlb_AdminEmployee_Groups)
    End Sub
    Private Sub RadioListBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Rlb_AdminEmployee_Employment.SelectedIndexChanged
        Call EmployeesChanged(Rlb_AdminEmployee_Employment)
    End Sub
    Private Sub Btn_NewEmployee_Click(sender As Object, e As EventArgs) Handles Btn_NewEmployee.Click
        Try
            CreatingNewEmployee = True
            Call ClearEmployeeFields(False, True)
            Call EnableEmployeeFields(True)

            Helper_InvokeLocal.Invoke_RadioListBox_BeginUpdate(Rlb_AdminEmployee_Groups)
            Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Groups)
            For Each PersonalGroup As clsLoadLists.PersonalGroupDef In clsLoadLists.PersonalGroupList
                Dim lbi As New ListBoxItem
                lbi.Text = PersonalGroup.groups
                lbi.Tag = PersonalGroup
                Helper_InvokeLocal.Invoke_RadioListBox_Items_Add(Rlb_AdminEmployee_Groups, lbi)
            Next
            Helper_InvokeLocal.Invoke_RadioListBox_EndUpdate(Rlb_AdminEmployee_Groups)
            If Rlb_AdminEmployee_Groups.Items.Count > 0 Then
                Rlb_AdminEmployee_Groups.SetSelected(0, True)
            End If

            'Helper_Invoke.Invoke_ListBoxAdv_BeginUpdate(ListBoxAdv3)
            Helper_Invoke.Invoke_ListBoxAdv_ItemsClear(Lba_AdminEmployee_Offices)
            For Each buero As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                Dim lbi As New ListBoxItem
                lbi.Text = buero.name
                lbi.Tag = buero
                Helper_Invoke.Invoke_ListBoxAdv_Items_Add(Lba_AdminEmployee_Offices, lbi)
            Next
            'Helper_Invoke.Invoke_ListBoxAdv_EndUpdate(ListBoxAdv3)

            Helper_InvokeLocal.Invoke_RadioListBox_BeginUpdate(Rlb_AdminEmployee_Employment)
            Helper_InvokeLocal.Invoke_RadioListBox_ItemsClear(Rlb_AdminEmployee_Employment)
            For Each employment As clsLoadLists.EmploymentDef In clsLoadLists.EmploymentList
                Dim lbi As New ListBoxItem
                lbi.Text = employment.name
                lbi.Tag = employment
                Helper_InvokeLocal.Invoke_RadioListBox_Items_Add(Rlb_AdminEmployee_Employment, lbi)
            Next
            Helper_InvokeLocal.Invoke_RadioListBox_EndUpdate(Rlb_AdminEmployee_Employment)
            If Rlb_AdminEmployee_Employment.Items.Count > 0 Then
                Rlb_AdminEmployee_Employment.SetSelected(0, True)
            End If
            Tb_Surename.Focus()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_DeleteEmployee_Click(sender As Object, e As EventArgs) Handles Btn_DeleteEmployee.Click
        Dim query As String = ""
        Dim total As Integer = 0
        Dim DoDelete As Boolean = False
        Dim cbi As New ComboItem
        Try
            If Not IsNothing(Cbb_SelectEmployee.SelectedItem) Then
                cbi = CType(Cbb_SelectEmployee.SelectedItem, ComboItem)
                Dim TagEmployee As New clsLoadLists.PersonalData
                TagEmployee = CType(cbi.Tag, clsLoadLists.PersonalData)
                Using fmbdec1p As New clsDBconnect
                    If fmbdec1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        Select Case MessageBoxEx.Show(Me, "Bitte bestätigen Sie mit OK, dass der aktuelle Mitarbeiter gelöscht werden soll." & Environment.NewLine & "" & Environment.NewLine & "Die Löschung ist nicht rückgängig zu machen.", "Benutzer löschen", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, True)
                            Case DialogResult.OK
                                query = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_personal & "` WHERE "
                                query = query & "`id` LIKE ?id? "
                                query = query & ";"
                                fmbdec1p.cmd.CommandText = query
                                fmbdec1p.cmd.Parameters.Clear()
                                fmbdec1p.cmd.Parameters.AddWithValue("?id?", TagEmployee.id)
                                'Debug.Print(clsHelperDB.ParameterQuery(fmbdec1p))
                                fmbdec1p.cmd.ExecuteNonQuery()

                                Call ClearEmployeeFields(False, True)
                            Case DialogResult.Cancel

                        End Select

                    End If
                End Using
            End If


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub RadioListBox1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles Rlb_AdminEmployee_Groups.SelectedIndexChanged
        Call EmployeesChanged(Rlb_AdminEmployee_Groups)
    End Sub
    Private Sub RadioListBox2_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles Rlb_AdminEmployee_Employment.SelectedIndexChanged
        Call EmployeesChanged(Rlb_AdminEmployee_Employment)
    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If Not IsNothing(Btn_Close.Tag) AndAlso Btn_Close.Tag.ToString = "changed" Then
            Select Case MessageBox.Show("Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Diese Daten jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                Case DialogResult.Yes
                    Call Btn_SaveEmployeeData_Click(Nothing, Nothing)
                Case DialogResult.No
                    Call Helper_Logger.writelog(Level.Debug, "Employee: Frage nach Speichern ungespeicherter Daten wurde verneint.")
            End Select
        End If
        HelperLocal.CloseForms(Me)
    End Sub


End Class