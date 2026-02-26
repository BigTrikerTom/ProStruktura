Imports System.Drawing
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports log4net.Core
Imports TimeShare_Helper
'Imports TimeShare_Error

Friend Class frmMainError
    Private ReadOnly frmStartWait As New frmWait
    Private ReadOnly dlg_frmSplash As New frmSplash
    Private ReadOnly swEV2 As New Stopwatch
    Private ev2Time As New TimeSpan(0, 0, 0, 0, 400)    ' Zeitanzeige aktualisieren
    Private ev2 As New Thread(AddressOf event2)
    Private Sub TickTock(state As Object)
        Try
            If swEV2.Elapsed >= ev2Time Then
                If Not ev2.IsAlive Then
                    swEV2.Reset()
                    swEV2.Start()
                    ev2 = New Threading.Thread(AddressOf event2)
                    ev2.Name = "Timer ev2"
                    ev2.IsBackground = True
                    ev2.Start()
                End If
            End If
        Catch ex As Exception
            swEV2.Reset()
        End Try

    End Sub
    Private Sub event2()
        Dim lbi As LabelItem = LabelItemInfo
        lbi.Text = ""
        swEV2.Stop()
    End Sub

    Private _closeWaitForm As Boolean
    Public WriteOnly Property CloseWaitForm() As Boolean
        Set(ByVal value As Boolean)
            _closeWaitForm = value
            If _closeWaitForm Then
                Call Task_EndWait()
                _closeWaitForm = False
            End If
        End Set
    End Property
    Private _frmWaitText As String
    Public WriteOnly Property FrmWaitText() As String
        Set(ByVal value As String)
            _frmWaitText = value
        End Set
    End Property
    Private _labelItemInfo As LabelItem
    Private Property LabelItemInfo() As LabelItem
        Get
            Return _labelItemInfo
        End Get
        Set(ByVal value As LabelItem)
            _labelItemInfo = value
        End Set
    End Property

    Private Sub frmMainError_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        
        Me.Cursor = Cursors.AppStarting
        dlg_frmSplash.ReflectionImage1.Image = Nothing
        dlg_frmSplash.Show()
        Call Helperlocal.WriteInfoSplitter( "Programm wird gestartet.", 1)

        dlg_frmSplash.InfoText = "Programm wird gestartet."

        MainProgram.clsMain.MainTitle = "ProStruktura Version: " & String.Format("{0}" & " (" & Helper.GetArchitecture() & ")", My.Application.Info.Version.ToString)
        MainProgram.clsMain.MainWindowTitle = MainProgram.clsMain.MainTitle & " (DB: " & clsDBconnectLocal.DBRegFolder_ProStruktura.Replace("prost_", "") & ")"
        Me.Text = MainProgram.clsMain.MainWindowTitle
        Dim style As String = Helper_Convert.ConvertToString(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style"), False, "")
        If style <> "" Then
            StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
        End If
        Dim ColorTint As Integer = Helper_Convert.ConvertToInteger(Helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint"), 0)
        If Not IsNothing(ColorTint) Then
            StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
        End If
        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))
        Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
        Call Helper.SetCtrlBackground(Me, GetType(Line))
        Me.Show()

    End Sub
    Private Sub frmMainError_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        MainProgram.clsMain.StartupComplete = True
        Using FormMain As New frmMain
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, FormMain, True, True, True, 900, 605)
        End Using


        dlg_frmSplash.InfoText = ""
        dlg_frmSplash.Close()

        Dim StartWaitThread As Thread = New Thread(AddressOf Task_StartWait)
        StartWaitThread.SetApartmentState(ApartmentState.STA)
        StartWaitThread.Name = "StartWaitThread"
        FrmWaitText = "Einstellungen öffnen"
        CloseWaitForm = False
        StartWaitThread.Start()

        Dim dlg_frmMDI_Settings As New frmMDI_Settings()
        dlg_frmMDI_Settings.MdiParent = Me
        dlg_frmMDI_Settings.Show()

    End Sub
    Public Sub WriteInfo(ByVal LabelItem As LabelItem, ByVal Text2write As String, ByVal Optional TimeOut As Integer = 0)
        Helper_Invoke.Invoke_LabelItem_Text(LabelItem, Text2write)
        If TimeOut > 0 Then
            ev2Time = New TimeSpan(0, 0, 0, TimeOut, 0)
            LabelItemInfo = LabelItem
            swEV2.Start()
        End If
    End Sub
    Private Sub Task_StartWait()
        frmStartWait.DefParentForm = Me
        frmStartWait.StartPosition = FormStartPosition.CenterParent
        frmStartWait.StatusText = _frmWaitText
        frmStartWait.ShowDialog()
    End Sub
    Private Sub Task_EndWait()
        If frmStartWait.InvokeRequired Then
            frmStartWait.BeginInvoke(New Action(Sub()
                                                    frmStartWait.Close()
                                                End Sub))
        Else
            frmStartWait.Close()
        End If
        Me.Activate()
    End Sub
    Public Sub TerminateProgram()
        Call Helper_Logger.writelog(Level.Info, "Application " & Application.ProductName & " wird beendet.")
        Call Helper_Logger.writelog(Level.Info, "Hintergrundthreads werden beendet.")
        Call HelperLocal.WriteInfoSplitter("Programm wird geschlossen - Hintergrundthreads werden beendet.", 0)
        'Call Helper.WriteWindowPosition( MainProgram.clsMain.RegistryHiveValue,Me, True, True, True, True)
        'Dim lickey As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\License", "_MainProgram"), False, "") 
        'Call clsCheckLicense.DeleteAliveFromDb(lickey)
        Call Helper_Logger.writelog(Level.Info, "goodbye...")
        Call Helperlocal.WriteInfoSplitter( "goodbye...", 0)
        Application.Exit()
    End Sub

End Class