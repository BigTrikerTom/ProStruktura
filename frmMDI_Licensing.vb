Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Licensing
#Region "Properties"

#End Region
#Region "Form"
    Private Sub frmMDI_Licensing_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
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
    Private Sub frmMDI_Licensing_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Me.Opacity = 1
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.Default)

        End Using
    End Sub
    Private Sub InitForm()
        Call ShowLicenseList()
    End Sub
    Private Sub frmMDI_Licensing_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
    End Sub

#End Region

    Private Sub ShowLicenseList()
        Dim ModulesList As New List(Of clsCheckLicense.LicenseModuleDef)
        Try
            ModulesList = clsCheckLicense.LicenseComponentsList
            Lvw_ListModuleLicense.Items.Clear()
            For Each PModule As clsCheckLicense.LicenseModuleDef In ModulesList
                Dim lvi As New ListViewItem
                Dim lviS1 As New ListViewItem.ListViewSubItem
                Dim lviS2 As New ListViewItem.ListViewSubItem
                Dim lviS3 As New ListViewItem.ListViewSubItem

                Dim lickey As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", PModule.Component), False, "") 
                PModule.LicKey = lickey
                Dim IsLizenzValid As clsCheckLicense.LicenseCheckDef = clsCheckLicense.checkLicense(lickey)
                Dim LicenseData As New clsCheckLicense.LicenseDataDef
                LicenseData = IsLizenzValid.LicenseData
                If lickey <> "" Then
                    PModule.LicQuantity = LicenseData.lic_quantity
                    PModule.ModulName = LicenseData.lic_friendlyname
                    PModule.ValidTo = LicenseData.lic_valid_to
                End If
                lvi.Text = PModule.ModulName
                lvi.Tag = PModule
                lviS1.Text = PModule.LicKey
                If PModule.LicQuantity = 0 Then
                    lviS2.Text = ""
                Else
                    lviS2.Text = PModule.LicQuantity.ToString
                End If
                If PModule.ValidTo < CDate("2000-01-01") Then
                    lviS3.Text = ""
                Else
                    lviS3.Text = PModule.ValidTo.ToString("yyyy-MM-dd")
                End If
                lvi.SubItems.Add(lviS1)
                lvi.SubItems.Add(lviS2)
                lvi.SubItems.Add(lviS3)
                Lvw_ListModuleLicense.Items.Add(lvi)
            Next

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Lvw_ListModuleLicense_ItemSelectionChanged(sender As Object, e As ListViewItemSelectionChangedEventArgs) Handles Lvw_ListModuleLicense.ItemSelectionChanged
        Dim lvi As New ListViewItem
        lvi = e.Item
        TextBoxX3.Tag = lvi.Tag
        TextBoxX3.Text = lvi.Text
        TextBoxX6.Text = lvi.SubItems(1).Text
    End Sub
    Private Sub Btn_InsertLicenseKey_Click(sender As Object, e As EventArgs) Handles Btn_InsertLicenseKey.Click
        Dim PModule As New clsCheckLicense.LicenseModuleDef
        PModule = CType(TextBoxX3.Tag, clsCheckLicense.LicenseModuleDef)
        Helper.SelectWriteSettingsTo( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", PModule.Component, TextBoxX6.Text)
        Call ShowLicenseList()
        TextBoxX3.Text = ""
        TextBoxX6.Text = ""
    End Sub
    Private Sub Btn_RefreshLicenseList_Click(sender As Object, e As EventArgs) Handles Btn_RefreshLicenseList.Click
        Call ShowLicenseList()
    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        HelperLocal.CloseForms(Me)
    End Sub
End Class