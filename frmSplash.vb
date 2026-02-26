Option Strict On
Imports System.Xml
Imports System.IO
Imports System.Net
Imports MySql.Data.MySqlClient
Imports Microsoft.Win32
Imports System.Threading.Tasks
Imports log4net
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports System.Drawing
Imports TimeShare_Helper
Imports TimeShare_Error
Imports System.Threading

Public NotInheritable Class frmSplash
#Region "Properties"
    Private _infoText As String
    Public Property InfoText() As String
        Get
            Return _infoText
        End Get
        Set(ByVal value As String)
            _infoText = value
            LblI_InfoText.Text = value
        End Set
    End Property
    Private _companyLogo As Image
    Public Property CompanyLogo() As Image
        Get
            Return _companyLogo
        End Get
        Set(ByVal value As Image)
            _companyLogo = value
            ReflectionImage1.Image = _companyLogo
            ReflectionImage1.Visible = True
            Application.DoEvents()
            ReflectionImage1.Refresh()
        End Set
    End Property

#End Region
    Public Schlieﬂenbar As Boolean = False
    Public Sub frmSplash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ApplicationTitle As String
        Dim Feiertag As List(Of Helper_FeierTage.TypeFeiertag)
        Try

            Using FormMain As New frmMain
                Call Helper.CenterFormOnParent(FormMain, Me, MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)

            End Using

            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))

            Dim style As String = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Style"), False, "")
            Using FormMain As New frmMain
                If style <> "" Then
                    formMain.StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
                    'StyleManager1.ManagerStyle = CType(eStyle.Parse(GetType(eStyle), style), eStyle)
                End If
                Dim ColorTint As Integer = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "StyleColorTint"), 0)
                If Not IsNothing(ColorTint) Then
                    formMain.StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
                    'StyleManager1.ManagerColorTint = Color.FromArgb(ColorTint)
                End If
            End Using

            Me.Show()
            Me.TopMost = True
            InfoText = "Die Anwendung wird gestartet."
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
            Me.TextBoxDescription.Text = My.Application.Info.Description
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
            Else
                If Not IsNothing(CompanyLogo) Then
                    ReflectionImage1.Image = CompanyLogo
                End If
            End If

            If Not IsNothing(ReflectionImage1.Image) Then
                ReflectionImage1.Visible = True
            Else
                ReflectionImage1.Visible = False
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
End Class
