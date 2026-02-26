Imports System.Drawing
Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports log4net.Core
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_CompanyData
#Region "Properties"
#End Region

#Region "Form"
    Private Sub frmMDI_Customize_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()
        End Using
    End Sub
    Private Shared Sub frmMDI_Customize_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

            FormMain.Opacity = 1
            HelperLocal.CloseWaitForm = True
        End Using
    End Sub
    Private Shared Sub InitForm()
        Using FormMDI_CompanyData As New frmMDI_CompanyData

            FormMDI_CompanyData.CircularProgress4.IsRunning = True
            FormMDI_CompanyData.CircularProgress4.Visible = True
            'Dim Thread_StartCompanyData As Thread = New Thread(AddressOf StartCompanyData)
            'Thread_StartCompanyData.IsBackground = True
            'Thread_StartCompanyData.Start()
            'Do While Thread_StartCompanyData.IsAlive
            '    Application.DoEvents()
            'Loop
            Call ClearCompanyFields(False, True)

            Call StartCompanyData()

            FormMDI_CompanyData.CircularProgress4.IsRunning = False
            FormMDI_CompanyData.CircularProgress4.Visible = False
        End Using
    End Sub
    Private Sub frmMDI_Customize_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_CompanyDaten, True)
        End Using
    End Sub

#End Region

    Private Shared Sub StartCompanyData()
        Using FormMain As New frmMain
            Call frmMain.WriteInfo(FormMain.Lbl_Info, "Listen werden aufgebaut.")
            Call ClearCompanyFields(False, True)
            Call LoadCompanyData()
            Call frmMain.WriteInfo(FormMain.Lbl_Info, "")
        End Using

    End Sub
    Private Shared Sub LoadCompanyData()
        Dim cpyInfo As New frmSalesConfirmation.CompanyInfoDef
        Dim query_fmlcd1p As String = ""
        Dim CName As String = ""

        Try
            Dim Setting As New HelperLocal.ReadSettingReturn
            Setting = HelperLocal.ReadSettingsFromDB(HelperLocal.ReadWriteSettingFor.all, "CompanyName", "", clsDBconnectLocal.SelectDatabase.Prostruktura, clsDBconnectLocal.db_table_prost_settings)
            CName = Setting.Value
            Using FormMDI_CompanyData As New frmMDI_CompanyData
                Using FormChangePassword As New frmChangePassword

                    Using fmlcd1p As New clsDBconnect
                        If fmlcd1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_fmlcd1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_company & "` WHERE "
                            query_fmlcd1p = query_fmlcd1p & "`companyname` LIKE ?companyname? "
                            query_fmlcd1p = query_fmlcd1p & ";"
                            fmlcd1p.cmd.CommandText = query_fmlcd1p
                            fmlcd1p.cmd.Parameters.Clear()
                            fmlcd1p.cmd.Parameters.AddWithValue("?companyname?", CName)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmlcd1p))
                            Using reader_fmlcd1p As MySqlDataReader = fmlcd1p.cmd.ExecuteReader
                                While reader_fmlcd1p.Read()
                                    Application.DoEvents()
                                    cpyInfo = New frmSalesConfirmation.CompanyInfoDef
                                    cpyInfo.id = Helper_Convert.ConvertToInteger(reader_fmlcd1p("id"), 0)
                                    cpyInfo.companyname = Helper_Convert.ConvertToString(reader_fmlcd1p("companyname"), False, "")
                                    cpyInfo.street = Helper_Convert.ConvertToString(reader_fmlcd1p("street"), False, "")
                                    cpyInfo.postalcode = Helper_Convert.ConvertToString(reader_fmlcd1p("postalcode"), False, "")
                                    cpyInfo.city = Helper_Convert.ConvertToString(reader_fmlcd1p("city"), False, "")
                                    cpyInfo.country = Helper_Convert.ConvertToString(reader_fmlcd1p("country"), False, "")
                                    cpyInfo.phone = Helper_Convert.ConvertToString(reader_fmlcd1p("phone"), False, "")
                                    cpyInfo.mail = Helper_Convert.ConvertToString(reader_fmlcd1p("mail"), False, "")
                                    cpyInfo.mailsignatureText = Helper_Convert.ConvertToString(reader_fmlcd1p("mailsignatureText"), False, "")
                                    cpyInfo.mailsignatureHtml = Helper_Convert.ConvertToString(reader_fmlcd1p("mailsignatureHtml"), False, "")
                                    cpyInfo.logoname = Helper_Convert.ConvertToString(reader_fmlcd1p("logoname"), False, "")
                                    cpyInfo.logosize = Helper_Convert.ConvertToInteger(reader_fmlcd1p("logosize"), 0)
                                    Dim LogoTempFile As String = HelperLocal.GetTempPath & "CompanyLogo.jpg"
                                    Dim LogoImage As Image = Nothing
                                    If cpyInfo.logosize <> 0 Then
                                        Dim byteImage(CInt(cpyInfo.logosize)) As Byte
                                        reader_fmlcd1p.GetBytes(reader_fmlcd1p.GetOrdinal("logo"), 0, byteImage, 0, CInt(cpyInfo.logosize))
                                        'Company.CompanyLogo = Helper.byteArrayToImage(byteImage)
                                        Try
                                            Using mStream As New MemoryStream(byteImage)
                                                LogoImage = Image.FromStream(mStream)
                                                LogoImage.Save(LogoTempFile)
                                                cpyInfo.CompanyLogo = LogoImage
                                            End Using
                                        Catch ex As Exception
                                            LogoImage = My.Resources.EmptyLogo
                                            cpyInfo.CompanyLogo = LogoImage
                                        End Try
                                    Else
                                        LogoImage = My.Resources.EmptyLogo
                                        LogoImage.Save(LogoTempFile)
                                        cpyInfo.CompanyLogo = LogoImage
                                    End If
                                    FormMDI_CompanyData.PictureBox_Logo.Tag = LogoTempFile
                                    FormMDI_CompanyData.LabelX56.Tag = cpyInfo.logoname
                                    FormMDI_CompanyData.Tb_Ci_CompanyName.Text = cpyInfo.companyname
                                    FormMDI_CompanyData.Tb_Ci_Street.Text = cpyInfo.street
                                    FormMDI_CompanyData.Tb_Ci_City.Text = cpyInfo.city
                                    FormMDI_CompanyData.Tb_Ci_PostalCode.Text = cpyInfo.postalcode
                                    FormMDI_CompanyData.Cbb_CompanyCountry.Text = cpyInfo.country
                                    FormMDI_CompanyData.Tb_Ci_MailOffice.Text = cpyInfo.mail
                                    FormMDI_CompanyData.Tb_Ci_Phone.Text = cpyInfo.phone
                                    FormMDI_CompanyData.PictureBox_Logo.Image = cpyInfo.CompanyLogo

                                    'TextBoxX1.Text =  cpyInfo.mailsignatureText
                                    FormMDI_CompanyData.Editor2.BodyHtml = cpyInfo.mailsignatureHtml
                                    FormChangePassword.CompanyInfo = cpyInfo
                                    Exit While
                                End While
                            End Using
                        End If
                    End Using
                    FormMDI_CompanyData.Btn_Close.Tag = ""
                    FormMDI_CompanyData.Lbl_HeadCustomize.Text = "Firmendaten"
                    FormMDI_CompanyData.Btn_SaveCompanyData.Enabled = False
                End Using
            End Using
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Shared Sub SaveCompanyData()
        Dim query_fmscd1p As String = ""
        Dim FileSize As Long = 0
        Dim bytes As Byte() = Nothing
        Dim logoname As String = ""

        Try
            Dim TempLogoPath As String = ""
            Using FormMDI_CompanyData As New frmMDI_CompanyData
                TempLogoPath = FormMDI_CompanyData.PictureBox_Logo.Tag.ToString
            End Using
            If Not IsNothing(TempLogoPath) AndAlso Not String.IsNullOrEmpty(TempLogoPath) AndAlso File.Exists(TempLogoPath) Then
                Using fs As Stream = File.Open(TempLogoPath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    FileSize = fs.Length
                    Using br As New BinaryReader(fs)
                        bytes = br.ReadBytes(CInt(FileSize))
                    End Using
                End Using
                logoname = Path.GetFileName(TempLogoPath)
            End If

            Using FormMDI_CompanyData As New frmMDI_CompanyData
                Using fmscd1p As New clsDBconnect
                    If fmscd1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmscd1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_company & "` ("
                        query_fmscd1p = query_fmscd1p & "`id`, "
                        query_fmscd1p = query_fmscd1p & "`companyname`, "
                        query_fmscd1p = query_fmscd1p & "`street`, "
                        query_fmscd1p = query_fmscd1p & "`postalcode`, "
                        query_fmscd1p = query_fmscd1p & "`city`, "
                        query_fmscd1p = query_fmscd1p & "`country`, "
                        query_fmscd1p = query_fmscd1p & "`phone`, "
                        query_fmscd1p = query_fmscd1p & "`mail`, "
                        query_fmscd1p = query_fmscd1p & "`mailsignatureHtml`, "
                        query_fmscd1p = query_fmscd1p & "`mailsignatureText`, "
                        query_fmscd1p = query_fmscd1p & "`logoname`, "
                        query_fmscd1p = query_fmscd1p & "`logosize`, "
                        query_fmscd1p = query_fmscd1p & "`logo` "
                        query_fmscd1p = query_fmscd1p & ") VALUES ("
                        query_fmscd1p = query_fmscd1p & "null, "
                        query_fmscd1p = query_fmscd1p & "?companyname?, "
                        query_fmscd1p = query_fmscd1p & "?street?, "
                        query_fmscd1p = query_fmscd1p & "?postalcode?, "
                        query_fmscd1p = query_fmscd1p & "?city?, "
                        query_fmscd1p = query_fmscd1p & "?country?, "
                        query_fmscd1p = query_fmscd1p & "?phone?, "
                        query_fmscd1p = query_fmscd1p & "?mail?, "
                        query_fmscd1p = query_fmscd1p & "?mailsignatureHtml?, "
                        query_fmscd1p = query_fmscd1p & "?mailsignatureText?, "
                        query_fmscd1p = query_fmscd1p & "?logoname?, "
                        query_fmscd1p = query_fmscd1p & "?logosize?, "
                        query_fmscd1p = query_fmscd1p & "?logo? "
                        query_fmscd1p = query_fmscd1p & ") ON DUPLICATE KEY UPDATE "
                        query_fmscd1p = query_fmscd1p & "`companyname`=VALUES(`companyname`), "
                        query_fmscd1p = query_fmscd1p & "`street`=VALUES(`street`), "
                        query_fmscd1p = query_fmscd1p & "`postalcode`=VALUES(`postalcode`), "
                        query_fmscd1p = query_fmscd1p & "`city`=VALUES(`city`), "
                        query_fmscd1p = query_fmscd1p & "`country`=VALUES(`country`), "
                        query_fmscd1p = query_fmscd1p & "`phone`=VALUES(`phone`), "
                        query_fmscd1p = query_fmscd1p & "`mail`=VALUES(`mail`), "
                        query_fmscd1p = query_fmscd1p & "`mailsignatureHtml`=VALUES(`mailsignatureHtml`), "
                        query_fmscd1p = query_fmscd1p & "`mailsignatureText`=VALUES(`mailsignatureText`), "
                        query_fmscd1p = query_fmscd1p & "`logoname`=VALUES(`logoname`), "
                        query_fmscd1p = query_fmscd1p & "`logosize`=VALUES(`logosize`), "
                        query_fmscd1p = query_fmscd1p & "`logo`=VALUES(`logo`) "
                        query_fmscd1p = query_fmscd1p & ";"
                        fmscd1p.cmd.CommandText = query_fmscd1p
                        fmscd1p.cmd.Parameters.Clear()
                        fmscd1p.cmd.Parameters.AddWithValue("?companyname?", FormMDI_CompanyData.Tb_Ci_CompanyName.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?street?", FormMDI_CompanyData.Tb_Ci_Street.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?postalcode?", FormMDI_CompanyData.Tb_Ci_PostalCode.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?city?", FormMDI_CompanyData.Tb_Ci_City.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?country?", FormMDI_CompanyData.Cbb_CompanyCountry.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?phone?", FormMDI_CompanyData.Tb_Ci_Phone.Text.Trim)
                        fmscd1p.cmd.Parameters.AddWithValue("?mail?", FormMDI_CompanyData.Tb_Ci_MailOffice.Text.Trim)
                        'fmscd1p.cmd.Parameters.AddWithValue("?mailsignatureText?", TextBoxX1.Text)
                        'Dim d As String = TextBoxX1.Text.Replace(Environment.NewLine, "<br>")
                        'fmscd1p.cmd.Parameters.AddWithValue("?mailsignatureHtml?", d)


                        fmscd1p.cmd.Parameters.AddWithValue("?mailsignatureText?", Helper_Convert.ConvertToString(FormMDI_CompanyData.Editor2.BodyText, False, ""))
                        fmscd1p.cmd.Parameters.AddWithValue("?mailsignatureHtml?", Helper_Convert.ConvertToString(FormMDI_CompanyData.Editor2.BodyHtml, False, ""))

                        fmscd1p.cmd.Parameters.AddWithValue("?logoname?", logoname)
                        fmscd1p.cmd.Parameters.AddWithValue("?logosize?", FileSize)
                        fmscd1p.cmd.Parameters.AddWithValue("?logo?", bytes)
                        Debug.Print(clsHelperDB.ParameterQuery(fmscd1p))
                        fmscd1p.cmd.ExecuteNonQuery()

                        HelperLocal.WriteSetting2DB(HelperLocal.ReadWriteSettingFor.all, "CompanyName", "", FormMDI_CompanyData.Tb_Ci_CompanyName.Text.Trim, "", clsDBconnectLocal.SelectDatabase.Prostruktura, clsDBconnectLocal.db_table_prost_settings)

                        Call frmMain.LoadCompanyData()
                    End If
                End Using
            End Using


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Shared Sub ClearCompanyFields(Optional OnlyClearTags As Boolean = False, Optional ByVal IncludeComboBox As Boolean = True)
        Using FormMDI_CompanyData As New frmMDI_CompanyData
            If Not OnlyClearTags Then
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_CompanyName, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_MailOffice, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_City, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_PostalCode, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_Phone, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Tb_Ci_Street, "")
                'Helper_Invoke.Invoke_Control_Text(TextBoxX1, "")
                Helper_InvokeLocal.Invoke_WebEditor_TextHtml(FormMDI_CompanyData.Editor2, "")
                Helper_Invoke.Invoke_Control_Text(FormMDI_CompanyData.Cbb_CompanyCountry, "")
            End If
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_CompanyName, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_MailOffice, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_City, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_PostalCode, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_Phone, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Tb_Ci_Street, Nothing)
            'Helper_Invoke.Invoke_Control_Tag(TextBoxX1, Nothing)
            Helper_InvokeLocal.Invoke_WebEditor_Tag(FormMDI_CompanyData.Editor2, Nothing)
            Helper_Invoke.Invoke_Control_Tag(FormMDI_CompanyData.Cbb_CompanyCountry, Nothing)
            If IncludeComboBox Then
                Dim cbil As New List(Of ComboItem)
                For Each Country As clsLoadLists.CountryListDef In clsLoadLists.CountryList
                    Dim cbi As New ComboItem
                    cbi.Text = Country.name_de
                    cbi.Tag = Country
                    cbil.Add(cbi)
                Next
                Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(FormMDI_CompanyData.Cbb_CompanyCountry)
                Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(FormMDI_CompanyData.Cbb_CompanyCountry)
                Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(FormMDI_CompanyData.Cbb_CompanyCountry, cbil)
                Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(FormMDI_CompanyData.Cbb_CompanyCountry)
            End If
        End Using
    End Sub
    Private Sub Btn_CompanyLoadLogo_Click(sender As Object, e As EventArgs) Handles Btn_CompanyLoadLogo.Click
        OpenFileDialog1.Title = "Firmenlogo laden"
        OpenFileDialog1.DefaultExt = ".jpg"
        OpenFileDialog1.Filter = "Bilder|*.jpg|Alle Dateien|*.*"
        If OpenFileDialog1.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim filename As String = OpenFileDialog1.FileName
            LabelX56.Tag = filename
            PictureBox_Logo.Load(filename)
            PictureBox_Logo.Tag = filename
            Call CustomizeChanged()
        End If
    End Sub
    Private Shared Sub Btn_CompanyDeleteLogo_Click(sender As Object, e As EventArgs) Handles Btn_CompanyDeleteLogo.Click
        Using FormMDI_CompanyData As New frmMDI_CompanyData
            FormMDI_CompanyData.PictureBox_Logo.Image = Nothing
        End Using
        Call CustomizeChanged()
    End Sub
    Private Shared Sub Btn_SaveCompanyData_Click(sender As Object, e As EventArgs) Handles Btn_SaveCompanyData.Click
        Call SaveCompanyData()
        Using FormMDI_CompanyData As New frmMDI_CompanyData
            FormMDI_CompanyData.Btn_Close.Tag = ""
            FormMDI_CompanyData.Lbl_HeadCustomize.Text = "Firmendaten"
            FormMDI_CompanyData.Btn_SaveCompanyData.Enabled = False
        End Using
    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If Not IsNothing(Btn_Close.Tag) AndAlso Btn_Close.Tag.ToString = "changed" Then
            Select Case MessageBox.Show("Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Diese Daten jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                Case DialogResult.Yes
                    Call Btn_SaveCompanyData_Click(Nothing, Nothing)
                Case DialogResult.No
                    Call Helper_Logger.writelog(Level.Debug, "Firmendaten: Frage nach Speichern ungespeicherter Daten wurde verneint.")
            End Select
        End If
        HelperLocal.CloseForms(Me)
    End Sub
    Private Shared Sub Tb_Ci_CompanyName_TextChanged(sender As Object, e As EventArgs) Handles Tb_Ci_CompanyName.TextChanged,
                                                                                        Tb_Ci_MailOffice.TextChanged,
                                                                                        Tb_Ci_PostalCode.TextChanged,
                                                                                        Tb_Ci_City.TextChanged,
                                                                                        Tb_Ci_Phone.TextChanged,
                                                                                        Tb_Ci_Street.TextChanged
        Call CustomizeChanged()
    End Sub
    Private Shared Sub Editor2_TextChanged(sender As Object, e As EventArgs) Handles Editor2.TextChanged
        Call CustomizeChanged()
    End Sub
    Private Shared Sub Cbb_CompanyCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_CompanyCountry.SelectedIndexChanged
        Call CustomizeChanged()
    End Sub
    Private Shared Sub CustomizeChanged()
        Using FormMDI_CompanyData As New frmMDI_CompanyData
            FormMDI_CompanyData.Btn_Close.Tag = "changed"
            FormMDI_CompanyData.Lbl_HeadCustomize.Text = "Firmendaten *"
            FormMDI_CompanyData.Btn_SaveCompanyData.Enabled = True
        End Using
    End Sub
End Class