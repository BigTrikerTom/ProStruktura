Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Dismounting
#Region "Properties"

#End Region
#Region "Form"
    Private Sub frmMDI_Dismounting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()
        End Using



    End Sub
    Private Sub frmMDI_Dismounting_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.Default)

            HelperLocal.CloseWaitForm = True
        End Using



    End Sub
    Private Sub InitForm()

    End Sub
    Private Sub frmMDI_Dismounting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
    End Sub

#End Region

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub
End Class