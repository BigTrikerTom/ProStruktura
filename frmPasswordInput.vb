Imports System.Threading
Imports DevComponents.DotNetBar
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmPasswordInput
    Private _password As String
    Public Property Password() As String
        Get
            Return _password
        End Get
        Set(ByVal value As String)
            _password = value
        End Set
    End Property
    Private _infoText As String
    Public Property InfoText() As String
        Get
            Return _infoText
        End Get
        Set(ByVal value As String)
            _infoText = value
            Lbl_InfoText.Text = value
        End Set
    End Property
    Private _passwordChar As Char
    Public Property PasswordChar() As Char
        Get
            Return _passwordChar
        End Get
        Set(ByVal value As Char)
            _passwordChar = value
            Tb_InputPasswort.PasswordChar = value
        End Set
    End Property

    Public Sub New()
        InitializeComponent()
        Lbl_InfoText.Text = ""
        Tb_InputPasswort.Text = ""

    End Sub

    Private Sub frmPasswordInput_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Using FormMain As New frmMain
                Call Helper.SetCtrlBackground(Me, GetType(LabelX))
                Call Helper.CenterFormOnParent(FormMain, Me, MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)
                Using FormChangePassword As New frmChangePassword
                    ReflectionImage_CompanyLogo.Image = FormChangePassword.CompanyInfo.CompanyLogo
                End Using


            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_InputPasswort_TextChanged(sender As Object, e As EventArgs) Handles Tb_InputPasswort.TextChanged
        _password = Tb_InputPasswort.Text
    End Sub
    Private Sub BtnPasswordCancel_Click(sender As Object, e As EventArgs) Handles BtnPasswordCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub Btn_PasswortOk_Click(sender As Object, e As EventArgs) Handles Btn_PasswortOk.Click
        Me.DialogResult = DialogResult.OK
    End Sub

End Class