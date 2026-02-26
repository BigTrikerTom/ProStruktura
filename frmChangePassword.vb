Imports System.IO
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports log4net
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error
Imports ProStruktura.frmSalesConfirmation

Friend Class frmChangePassword
    Friend bTimerFlag As Boolean = False

#Region "Properties"
    Private _companyInfo As frmSalesConfirmation.CompanyInfoDef
    Friend Property CompanyInfo() As frmSalesConfirmation.CompanyInfoDef
        Get
            Return _companyInfo
        End Get
        Set(ByVal value As frmSalesConfirmation.CompanyInfoDef)
            _companyInfo = value
            ReflectionImage_CompanyLogo.Image = _companyInfo.CompanyLogo
        End Set
    End Property
    'Private _minPassWordLength As Integer = 4
    'Friend Property MinPassWordLength() As Integer
    '    Get
    '        Return _minPassWordLength
    '    End Get
    '    Set(ByVal value As Integer)
    '        _minPassWordLength = value
    '    End Set
    'End Property
    'Private _loggedOnUser As clsLoadLists.UserData = Nothing
    'Friend Property LoggedOnUser() As ProStruktura.clsLoadLists.UserData
    '    Get
    '        Return _loggedOnUser
    '    End Get
    '    Set(ByVal value As ProStruktura.clsLoadLists.UserData)
    '        _loggedOnUser = value
    '    End Set
    'End Property
#End Region

    Private Sub frmChangePassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            ReflectionImage_CompanyLogo.Image = CompanyInfo.CompanyLogo
            Tb_Username.Text = MainProgram.clsMain.LoggedOnUser.username
            Tb_NewPassword.Text = ""
            Tb_NewPasswordRepeat.Text = ""
            Tb_NewPasswordRepeat.Text = ""
            Tb_NewPassword.Enabled = False
            Tb_NewPasswordRepeat.Enabled = False
            Btn_ChangePassword.Enabled = False
            Btn_ChangePassword.Text = "Änderung nicht möglich"
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try


    End Sub
    Private Sub frmChangePassword_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_ChangePassword, True)
        End Using
    End Sub
    Private Sub TB_OldPassword_GotFocus(sender As Object, e As EventArgs) Handles TB_OldPassword.GotFocus
        TB_OldPassword.SelectAll()
    End Sub
    Private Sub TB_OldPassword_MouseClick(sender As Object, e As MouseEventArgs) Handles TB_OldPassword.MouseClick
        TB_OldPassword.SelectAll()
    End Sub
    Private Sub TB_OldPassword_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles TB_OldPassword.TextChanged
        If bTimerFlag = False Then
            bTimerFlag = True
            Timer_ChangePassword.Start()
        End If
    End Sub
    Private Sub Timer_ChangePassword_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles Timer_ChangePassword.Tick
        bTimerFlag = False
        Timer_ChangePassword.Stop()

        Call ValidatePassWord()
    End Sub
    Private Sub ValidatePassWord()

        Dim RetVal As New Helper_Secure.ReturnStruct
        Dim query As String = ""
        Try
            Using fcptx2tc1p As New clsDBconnect
                If fcptx2tc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_user & "` WHERE "
                    query = query & "`username` LIKE ?username?"
                    query = query & ";"
                    fcptx2tc1p.cmd.CommandText = query
                    fcptx2tc1p.cmd.Parameters.Clear()
                    fcptx2tc1p.cmd.Parameters.AddWithValue("?username?", Tb_Username.Text)
                    'Debug.Print(clsHelperDB.ParameterQuery(fcptx2tc1p))
                    Using reader_fcptx2tc1p As MySqlDataReader = fcptx2tc1p.cmd.ExecuteReader
                        While reader_fcptx2tc1p.Read()
                            Application.DoEvents()
                            Dim pass As String = Helper_Convert.ConvertToString(reader_fcptx2tc1p("pass"), False, "")
                            Dim salt As String = Helper_Convert.ConvertToString(reader_fcptx2tc1p("salt"), False, "")
                            RetVal = Helper_Secure.DoPwd(Tb_Username.Text, TB_OldPassword.Text, pass, salt)
                            If RetVal.Success Then
                                Tb_NewPassword.Enabled = True
                                Tb_NewPasswordRepeat.Enabled = True
                            Else
                                Tb_NewPassword.Enabled = False
                                Tb_NewPasswordRepeat.Enabled = False
                            End If
                            Exit While
                        End While
                    End Using
                End If
            End Using
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_NewPassword_GotFocus(sender As Object, e As EventArgs) Handles Tb_NewPassword.GotFocus
        Tb_NewPassword.SelectAll()
    End Sub
    Private Sub Tb_NewPassword_MouseClick(sender As Object, e As MouseEventArgs) Handles Tb_NewPassword.MouseClick
        Tb_NewPassword.SelectAll()
    End Sub
    Private Sub Tb_NewPassword_TextChanged(sender As Object, e As EventArgs) Handles Tb_NewPassword.TextChanged
        If Tb_NewPassword.Text = Tb_NewPasswordRepeat.Text AndAlso Tb_NewPassword.Text.Length >= MainProgram.clsMain.MinPassWordLength And TB_OldPassword.Text.ToUpper <> Tb_NewPassword.Text.ToUpper Then
            Btn_ChangePassword.Enabled = True
            Btn_ChangePassword.Text = "jetzt ändern"
        Else
            Btn_ChangePassword.Enabled = False
            Btn_ChangePassword.Text = "Änderung nicht möglich"
        End If
    End Sub
    Private Sub Tb_NewPasswordRepeat_TextChanged(sender As Object, e As EventArgs) Handles Tb_NewPasswordRepeat.TextChanged
        If Tb_NewPassword.Text = Tb_NewPasswordRepeat.Text AndAlso Tb_NewPassword.Text.Length >= MainProgram.clsMain.MinPassWordLength And TB_OldPassword.Text.ToUpper <> Tb_NewPassword.Text.ToUpper Then
            Btn_ChangePassword.Enabled = True
            Btn_ChangePassword.Text = "jetzt ändern"
        Else
            Btn_ChangePassword.Enabled = False
            Btn_ChangePassword.Text = "Änderung nicht möglich"
        End If
    End Sub
    Private Sub Tb_NewPasswordRepeat_GotFocus(sender As Object, e As EventArgs) Handles Tb_NewPasswordRepeat.GotFocus
        Tb_NewPasswordRepeat.SelectAll()
    End Sub
    Private Sub Tb_NewPasswordRepeat_MouseClick(sender As Object, e As MouseEventArgs) Handles Tb_NewPasswordRepeat.MouseClick
        Tb_NewPasswordRepeat.SelectAll()
    End Sub

    Private Sub Btn_ChangePassword_Click(sender As Object, e As EventArgs) Handles Btn_ChangePassword.Click
        Dim QueryResultInteger As Integer = 0
        Dim query As String = ""
        Dim RetVal As New Helper_Secure.ReturnStruct
        Try
            Using fcpbx1c1p As New clsDBconnect
                If fcpbx1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "UPDATE `" & clsDBconnectLocal.db_table_prost_user & "` SET "
                    query = query & "`pass` = ?pass?, "
                    query = query & "`salt` = ?salt?, "
                    query = query & "`changed` = ?changed? "
                    query = query & "WHERE "
                    query = query & "`id` LIKE ?id? "
                    query = query & ";"
                    fcpbx1c1p.cmd.CommandText = query
                    fcpbx1c1p.cmd.Parameters.Clear()
                    fcpbx1c1p.cmd.Parameters.AddWithValue("?username?", Tb_Username.Text)
                    RetVal = Helper_Secure.DoPwd(Tb_Username.Text, Tb_NewPassword.Text)
                    fcpbx1c1p.cmd.Parameters.AddWithValue("?pass?", RetVal.StrValue)
                    fcpbx1c1p.cmd.Parameters.AddWithValue("?salt?", RetVal.SaltValue)
                    fcpbx1c1p.cmd.Parameters.AddWithValue("?changed?", Now)
                    fcpbx1c1p.cmd.Parameters.AddWithValue("?id?", MainProgram.clsMain.LoggedOnUser.id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fcpbx1c1p))
                    QueryResultInteger = fcpbx1c1p.cmd.ExecuteNonQuery
                    If QueryResultInteger > 0 Then
                        Me.Close()
                    Else
                        Btn_ChangePassword.Enabled = False
                        Btn_ChangePassword.Text = "Änderung nicht möglich"
                    End If
                End If
            End Using
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

End Class