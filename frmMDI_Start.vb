Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Start
#Region "Properties"

#End Region

#Region "Form"
    Private Sub frmMDI_Start_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.WaitCursor)
            formMain.RibbonPanel1.Enabled = False
            Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_Home, False)
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()

        End Using
    End Sub
    Private  Sub frmMDI_Start_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Lbl_LicFor.Text = formMain.LblI_LicFor.Text
            Lbl_LicQuantity.Text = formMain.LblI_LicQuantity.Text
            If Not IsNothing(MainProgram.clsMain.LoggedOnUser.fullname) Then
                Lbl_LoggedOnUser.Text = MainProgram.clsMain.LoggedOnUser.fullname
                Lbl_LoggedOnUser.Image = My.Resources.Login_16
            Else
                Lbl_LoggedOnUser.Text = ""
                Lbl_LoggedOnUser.Image = My.Resources.Logout_16
            End If
            formMain.RibbonPanel1.Enabled = True
            me.Opacity = 1
            Helper_Invoke.Invoke_Me_Cursor(FormMain, Cursors.Default)

        End Using
    End Sub
    Private Sub frmMDI_Start_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_Home, True)
        End Using
    End Sub

#End Region


#Region "Buttons Allgemein"
    Private Sub Btn_NewLogin_Click(sender As Object, e As EventArgs) Handles Btn_NewLogin.Click
        MainProgram.clsMain.LoggedOnUser = Nothing
        Lbl_LoggedOnUser.Image = My.Resources.Logout_16

        Using dlg_frmLogin As New frmLogin
            dlg_frmLogin.UseRemembered = False
            dlg_frmLogin.ShowDialog(Me)
        End Using
    End Sub
    Private Sub Btn_EndProgram_Click(sender As Object, e As EventArgs) Handles Btn_EndProgram.Click
        Using FormMain As new frmMain
            Call frmMain.TerminateProgram(FormMain, "click auf frmMain.Btn_EndProgram")
        End Using
    End Sub
    Private Sub Btn_Test_Click(sender As Object, e As EventArgs)
        Using dlg_frmTest As New frmTest
            dlg_frmTest.ShowDialog(Me)
        End Using
    End Sub



#End Region


End Class