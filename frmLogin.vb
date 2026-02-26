Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.Validator
Imports log4net
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmLogin
    Private _useRemembered As Boolean = True

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim CheckValue As String = ""
        Try
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Using FormChangePassword As new frmChangePassword
                ReflectionImage_CompanyLogo.Image = formChangePassword.CompanyInfo.CompanyLogo
            End Using
            
            Me.Show()
            'Helper.Wait(500)

            CheckValue = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "RememberLastLogin"), False, "")
            If Not _useRemembered Then
                CheckValue = "false"
            End If
            If CheckValue = "true" Then
                CheckBoxX1.Checked = True
            Else
                CheckBoxX1.Checked = False
            End If
            If CheckBoxX1.Checked Then
                Tb_LoginUsername.Text = Helper_cCrypt.DecryptedString
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "LastUser"), False, ""))
                Tb_LoginUsername.Text = Helper_cCrypt.DecryptedString
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "Password"), False, ""))
                Tb_LoginPassword.Text = Helper_cCrypt.DecryptedString
                If Not String.IsNullOrEmpty(Tb_LoginUsername.Text) AndAlso Not String.IsNullOrEmpty(Tb_LoginPassword.Text) Then
                    Call Btn_DoLogin_Click(sender, e)
                End If
            End If
            Tb_LoginUsername.Focus()
            'Helper.Wait(500)
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try


    End Sub
    Private Sub frmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_Mnu_NewLogin, True)

        End Using



    End Sub
    Private Sub CheckBoxX1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxX1.CheckedChanged
        If CheckBoxX1.Checked Then
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "RememberLastLogin", "true")
        Else
            Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "RememberLastLogin", "false")
        End If
    End Sub
    Private Sub TextBoxX2_TextChanged(sender As Object, e As EventArgs) Handles Tb_LoginPassword.TextChanged
        Tb_LoginPassword.BackColor = Tb_LoginUsername.BackColor

    End Sub
    Private Sub TextBoxX1_MouseClick(sender As Object, e As MouseEventArgs) Handles Tb_LoginUsername.MouseClick
        Tb_LoginUsername.SelectAll()
    End Sub
    Private Sub TextBoxX1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles Tb_LoginUsername.MouseDoubleClick
        Tb_LoginUsername.SelectAll()
    End Sub
    Private Sub TextBoxX2_MouseClick(sender As Object, e As MouseEventArgs) Handles Tb_LoginPassword.MouseClick
        Tb_LoginPassword.SelectAll()
    End Sub
    Private Sub TextBoxX2_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles Tb_LoginPassword.MouseDoubleClick
        Tb_LoginPassword.SelectAll()
    End Sub
    Private Sub Btn_DoLogin_Click(sender As Object, e As EventArgs) Handles Btn_DoLogin.Click


        Dim RetVal As New Helper_Secure.ReturnStruct
        Dim query As String = ""
        Dim tmpPath As String = Helper.ValPath(Helper.ValPath(Application.StartupPath) & "temp\")
        Dim filename As String = "Mitarbeiter.jpg"
        Dim User As New clsLoadLists.UserData
        Try
            Using flbx11p As New clsDBconnect
                If flbx11p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_user & "` WHERE "
                    query = query & "`username` LIKE ?username?"
                    query = query & ";"
                    flbx11p.cmd.CommandText = query
                    flbx11p.cmd.Parameters.Clear()
                    flbx11p.cmd.Parameters.AddWithValue("?username?", Tb_LoginUsername.Text)
                    'Debug.Print(clsHelperDB.ParameterQuery(flbx11p))
                    Using reader_flbx11p As MySqlDataReader = flbx11p.cmd.ExecuteReader
                        While reader_flbx11p.Read()
                            Application.DoEvents()
                            Dim pass As String = Helper_Convert.ConvertToString(reader_flbx11p("pass"), False, "")
                            Dim salt As String = Helper_Convert.ConvertToString(reader_flbx11p("salt"), False, "")
                            RetVal = Helper_Secure.DoPwd(Tb_LoginUsername.Text, Tb_LoginPassword.Text, pass, salt)
                            User.active = Helper_Convert.ConvertToString(reader_flbx11p("active"), False, "")
                            User.email = Helper_Convert.ConvertToString(reader_flbx11p("email"), False, "")
                            User.fullname = Helper_Convert.ConvertToString(reader_flbx11p("fullname"), False, "")
                            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(reader_flbx11p("groups"), False, ""))
                            User.groups = Helper_cCrypt.DecryptedString
                            If User.groups.Contains("User") Then
                                User.isUser = True
                            End If
                            If User.groups.Contains("Admin") Then
                                User.isAdmin = True
                            End If
                            If User.groups.Contains("SysAdmin") Then
                                User.isSysAdmin = True
                            End If
                            If User.groups.Contains("Developer") Then
                                User.isDeveloper = True
                            End If
                            User.id = Helper_Convert.ConvertToInteger(reader_flbx11p("id"), 0)
                            Dim FileSize As Integer = Helper_Convert.ConvertToInteger(reader_flbx11p("imagesize"), 0)
                            If FileSize <> 0 Then
                                Dim byteImage(CInt(FileSize)) As Byte
                                reader_flbx11p.GetBytes(reader_flbx11p.GetOrdinal("image"), 0, byteImage, 0, CInt(FileSize))
                                User.image = Helper.byteArrayToImage(byteImage)
                            End If
                            User.lastlogon_date = Helper_Convert.ConvertToDate(reader_flbx11p("lastlogon_date"), Nothing)
                            User.office = Helper_Convert.ConvertToString(reader_flbx11p("office"), False, "")
                            User.username = Helper_Convert.ConvertToString(reader_flbx11p("username"), False, "")

                            User.isSignatureActive = Helper_Convert.ConvertToBoolean(reader_flbx11p("signatureactive"), False)
                            User.SignatureLength = Helper_Convert.ConvertToLong(reader_flbx11p("digsignaturelength"), 0)
                            'Dim sigbytes As Byte() = Nothing
                            If User.SignatureLength > 0 Then
                                Dim sigbytes(CInt(User.SignatureLength)) As Byte
                                reader_flbx11p.GetBytes(reader_flbx11p.GetOrdinal("digsignature"), 0, sigbytes, 0, CInt(User.SignatureLength))
                                Dim TempPath As String = HelperLocal.GetTempPath
                                Dim TempFileName As String = TempPath & "signature.pfx"
                                If TempFileName <> "" AndAlso File.Exists(TempFileName) Then
                                    File.Delete(TempFileName)
                                End If
                                My.Computer.FileSystem.WriteAllBytes(TempFileName, sigbytes, True)
                                User.SignatureFile = TempFileName
                            End If
                            Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(reader_flbx11p("CertPassword"), False, ""))
                            User.CertPassword = Helper_cCrypt.DecryptedString


                            If RetVal.Success Then
                                User.logoncount = Helper_Convert.ConvertToInteger(reader_flbx11p("logoncount"), 0) + 1
                            Else
                                User.failedcount = Helper_Convert.ConvertToInteger(reader_flbx11p("failedcount"), 0) + 1
                            End If
                            Exit While
                        End While
                    End Using
                    If RetVal.Success Then
                        query = "UPDATE `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                        query = query & "`logoncount` = ?logoncount?, "
                        query = query & "`lastlogon_date` = ?lastlogon_date? "
                        query = query & "WHERE "
                        query = query & "`id` = ?id? "
                        query = query & ";"
                    Else
                        query = "UPDATE `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                        query = query & "`failedcount` = ?failedcount?, "
                        query = query & "`lastfailed_date` = ?lastfailed_date? "
                        query = query & "WHERE "
                        query = query & "`id` = ?id? "
                        query = query & ";"
                    End If
                    flbx11p.cmd.CommandText = query
                    flbx11p.cmd.Parameters.Clear()
                    flbx11p.cmd.Parameters.AddWithValue("?logoncount?", User.logoncount)
                    flbx11p.cmd.Parameters.AddWithValue("?lastlogon_date?", Now)
                    flbx11p.cmd.Parameters.AddWithValue("?lastfailed_date?", Now)
                    flbx11p.cmd.Parameters.AddWithValue("?failedcount?", User.failedcount)
                    flbx11p.cmd.Parameters.AddWithValue("?id?", User.id)
                    'Debug.Print(clsHelperDB.ParameterQuery(flbx11p))
                    flbx11p.cmd.ExecuteNonQuery()
                End If
            End Using
            MainProgram.clsMain.LoggedIn = RetVal.Success


            If RetVal.Success Then
                MainProgram.clsMain.LoggedOnUser = User
                If CheckBoxX1.Checked Then
                    Helper_cCrypt.Encrypt(256, Tb_LoginUsername.Text)
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "LastUser", Helper_cCrypt.EncryptedString)
                    Helper_cCrypt.Encrypt(256, Tb_LoginPassword.Text)
                    Helper.SelectWriteSettingsTo(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "Password", Helper_cCrypt.EncryptedString)
                End If
                Highlighter1.SetHighlightColor(Tb_LoginPassword, eHighlightColor.None)
                Me.Close()
            Else
                MainProgram.clsMain.LoggedOnUser = User
                Tb_LoginPassword.Text = ""
                'TextBoxX2.BackColor = Color.LightSalmon
                Highlighter1.SetHighlightColor(Tb_LoginPassword, eHighlightColor.Red)
                Tb_LoginPassword.Focus()
                Helper.RegistryDeleteKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "LastUser")
                Helper.RegistryDeleteKey(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter\Recent", "Password")
                MessageBoxEx.Show(Me, "Sie konnten nicht angemeldet werden." & Environment.NewLine & "" & Environment.NewLine & "Bitte geben sie die korrekteKombination aus Benutzername und Passwort ein.", "Anmeldung fehlgeschlagen", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Property UseRemembered() As Boolean
        Get
            Return _useRemembered
        End Get
        Set(ByVal value As Boolean)
            _useRemembered = value
        End Set
    End Property

End Class