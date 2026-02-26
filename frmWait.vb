Imports System.Drawing
Imports System.Threading
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmWait
#Region "Properties"
    Private _defParentForm As Form
    Public Property DefParentForm() As Form
        Get
            Return _defParentForm
        End Get
        Set(ByVal value As Form)
            _defParentForm = value
            'Me.Parent = value
        End Set
    End Property
    Private _statusText As String
    Public WriteOnly Property StatusText() As String
        Set(ByVal value As String)
            _statusText = value
            Lbl_InfoText.Text = _statusText
            Bar1.Visible = True
        End Set
    End Property
    Private _ProgressValue As Integer
    Public WriteOnly Property ProgressValue() As Integer
        Set(ByVal value As Integer)
            _ProgressValue = value
            CircularProgress1.Value = _ProgressValue
        End Set
    End Property
    Private _ProgressColor As Color
    Public WriteOnly Property ProgressColor() As Color
        Set(ByVal value As Color)
            _ProgressColor = value
            CircularProgress1.ProgressColor = _ProgressColor
        End Set
    End Property
    Private _setWaitClosed As Boolean
    Public WriteOnly Property SetWaitClosed() As Boolean
        Set(ByVal value As Boolean)
            _setWaitClosed = value
            If value Then
                Debug.Print("frmWait Current Thread: " & Thread.CurrentThread.Name)
                Me.Focus()

                If Me.InvokeRequired Then
                    Me.BeginInvoke(New Action(Sub()
                                                  Debug.Print("frmWait Form closed per Property invoke")
                                                  Me.Close()
                                              End Sub))
                Else
                    Debug.Print("frmWait Form closed per Property")
                    Me.Close()
                End If
            End If
        End Set
    End Property

#End Region
    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub frmWait_Load(sender As Object, e As EventArgs) Handles Me.Load
        Debug.Print("frmWait Current Thread: " & Thread.CurrentThread.Name)
        Me.AllowTransparency = False
        'Me.BackColor = Color.Transparent
        Helper.CenterFormOnParent(_defParentForm, Me,MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath)
        CircularProgress1.IsRunning = True
        Lbl_InfoText.Focus()
    End Sub
    Private Sub CircularProgress1_DoubleClick(sender As Object, e As EventArgs) Handles CircularProgress1.DoubleClick
        CircularProgress1.IsRunning = False
        CircularProgress1.Visible = False
        Application.DoEvents()
        Helper.wait(200)
        Application.DoEvents()
        Me.Close()
    End Sub
End Class