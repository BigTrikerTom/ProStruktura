Option Strict On
Imports System.Threading
Imports System.IO
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports System.Drawing
Imports TimeShare_Error
Imports TimeShare_Helper
'Imports System.Net
'Imports MySql.Data.MySqlClient
'Imports Microsoft.Win32
'Imports System.Threading.Tasks
'Imports log4net
'Imports System.Xml
'Imports TimeShare_Error

Friend NotInheritable Class frmAbout
#Region "Properties"
    Private _infoTextFile As String
    Public Property InfoTextFile() As String
        Get
            Return _infoTextFile
        End Get
        Set(ByVal value As String)
            _infoTextFile = value
            'ListBoxAdv1.Items.Clear()
            'If System.IO.File.Exists(_infoTextFile) = True Then
            '    Dim objReader As New System.IO.StreamReader(_infoTextFile)
            '    Do While objReader.Peek() <> -1
            '        ListBoxAdv1.Items.Add(objReader.ReadLine())
            '    Loop
            'End If


            Dim zeilen As String = File.ReadAllText(_infoTextFile)
            Tb_InfoText.Text = zeilen

        End Set
    End Property

#End Region
    friend Sub frmAbout_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ApplicationTitle As String
        Dim Feiertag As List(Of TimeShare_Helper.Helper_FeierTage.TypeFeiertag)
        Try

            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
            Using FormMain As New frmMain
                Call Helper.CenterFormOnParent(formMain, Me, MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)
            End Using


            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))

            Dim style As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style"), False, "") 
            If style <> "" Then
                MainProgram.clsMain.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
                'StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
            End If
            Dim ColorTint As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint"), 0) 
            If Not IsNothing(ColorTint) Then
                MainProgram.clsMain.ManagerColorTint = Color.FromArgb(ColorTint)
                'StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
            End If

            Me.Show()
            Me.TopMost = True
            If My.Application.Info.Title <> "" Then
                ApplicationTitle = My.Application.Info.Title
            Else
                ApplicationTitle = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
            End If
            Me.Text = String.Format("About {0}", ApplicationTitle)
            Me.LabelProductName.Text = My.Application.Info.ProductName
            Me.LabelVersion.Text = String.Format("Version {0}", My.Application.Info.Version.ToString)
            Me.LabelCopyright.Text = My.Application.Info.Copyright
            Me.LabelCompanyName.Text = My.Application.Info.CompanyName
            Me.Refresh()

            Feiertag = Helper.GetAlleFeiertage()

            Dim advent1 As Date = Feiertag.Find(Function(p) p.NameA = "1. Advent").DatumA
            Dim advent2 As Date = Feiertag.Find(Function(p) p.NameA = "2. Advent").DatumA
            Dim advent3 As Date = Feiertag.Find(Function(p) p.NameA = "3. Advent").DatumA
            Dim advent4 As Date = Feiertag.Find(Function(p) p.NameA = "4. Advent").DatumA
            Dim HA As Date = CDate(Format(Now, "yyyy") & "-12-24")

            Dim dn As Date = Now 'CDate("2015-12-23")
            If Helper.Day_between_days(advent1, advent2, dn, True) Then
                ReflectionImage1.Image = My.Resources.Advent_02_images_1
            ElseIf Helper.Day_between_days(advent2, advent3, dn, True) Then
                ReflectionImage1.Image = My.Resources.Advent_02_images_2
            ElseIf Helper.Day_between_days(advent3, advent4, dn, True) Then
                ReflectionImage1.Image = My.Resources.Advent_02_images_3
            ElseIf Helper.Day_between_days(advent4, HA, dn, True) Then
                ReflectionImage1.Image = My.Resources.Advent_02_images_4
            End If

            If Not IsNothing(ReflectionImage1.Image) Then
                ReflectionImage1.Visible = True
            Else
                ReflectionImage1.Visible = False
            End If

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmAbout_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub

    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        Me.Close()
    End Sub

End Class
