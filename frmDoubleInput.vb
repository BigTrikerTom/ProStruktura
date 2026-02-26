Imports System.Drawing
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Validator
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmDoubleInput



    Public Sub New()
        ' Dieser Aufruf ist für den Designer erforderlich.
        InitializeComponent()
        ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.

    End Sub
#Region "Properties"
    Private _inputValue1 As String = "Value1"
    Public Property InputValue1() As String
        Get
            Return _inputValue1
        End Get
        Set(ByVal value As String)
            _inputValue1 = value
            TextBoxX1.Text = _inputValue1
            If IsNothing(TextBoxX1.Text) Then
                TextBoxX1.Visible = False
            Else
                TextBoxX1.Visible = True
            End If

        End Set
    End Property
    Private _inputValue2 As String = Nothing
    Public Property InputValue2() As String
        Get
            Return _inputValue2
        End Get
        Set(ByVal value As String)
            _inputValue2 = value
            TextBoxX2.Text = _inputValue2
            If IsNothing(TextBoxX2.Text) Then
                TextBoxX2.Visible = False
            Else
                TextBoxX2.Visible = True
            End If
        End Set
    End Property
    Private _inputLabel1 As String = "Label1"
    Public WriteOnly Property InputLabel1() As String
        Set(ByVal value As String)
            _inputLabel1 = value
            LabelX1.Text = _inputLabel1
            If String.IsNullOrWhiteSpace(LabelX1.Text) Then
                LabelX1.Visible = False
            Else
                LabelX1.Visible = True
            End If
        End Set
    End Property
    Private _inputLabel2 As String = Nothing
    Public WriteOnly Property InputLabel2() As String
        Set(ByVal value As String)
            _inputLabel2 = value
            LabelX2.Text = _inputLabel2
            If String.IsNullOrWhiteSpace(LabelX2.Text) Then
                LabelX2.Visible = False
            Else
                LabelX2.Visible = True
            End If
        End Set
    End Property
    Private _cancelText As String = "Abbrechen"
    Public WriteOnly Property CancelText() As String
        Set(ByVal value As String)
            _cancelText = value
        End Set
    End Property
    Private _okText As String = "Übernehmen"
    Public WriteOnly Property OkText() As String
        Set(ByVal value As String)
            _okText = value
        End Set
    End Property
    Private _parentForm As Form
    Public Property P_Form() As Form
        Get
            Return _parentForm
        End Get
        Set(ByVal value As Form)
            _parentForm = value
        End Set
    End Property
    Private _headline As String
    Public WriteOnly Property Headline() As String
        Set(ByVal value As String)
            _headline = value
            Me.Text = _headline
        End Set
    End Property

    Private _input1History As New AutoCompleteStringCollection
    Public Property Input1History() As AutoCompleteStringCollection
        Get
            Return _input1History
        End Get
        Set(ByVal value As AutoCompleteStringCollection)
            _input1History = value
        End Set
    End Property
    Private _input2History As New AutoCompleteStringCollection
    Public Property Input2History() As AutoCompleteStringCollection
        Get
            Return _input2History
        End Get
        Set(ByVal value As AutoCompleteStringCollection)
            _input2History = value
        End Set
    End Property

#End Region
    Private Sub frmDoubleInput_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))

        If Not IsNothing(My.Settings.Input1HistoryList) Then
            For Each item As String In My.Settings.Input1HistoryList
                Input1History.Add(item)
            Next
        End If
        If Not IsNothing(My.Settings.Input2HistoryList) Then
            For Each item As String In My.Settings.Input2HistoryList
                Input2History.Add(item)
            Next
        End If

        TextBoxX1.AutoCompleteCustomSource = Input1History
        TextBoxX2.AutoCompleteCustomSource = Input2History
    End Sub
    Private Sub frmDoubleInput_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Not IsNothing(My.Settings.Input1HistoryList) Then
            My.Settings.Input1HistoryList.Clear()
        End If
        If Not IsNothing(My.Settings.Input2HistoryList) Then
            My.Settings.Input2HistoryList.Clear()
        End If

        For Each item As String In Input1History
            My.Settings.Input1HistoryList.Add(item)
        Next
        For Each item As String In Input2History
            My.Settings.Input2HistoryList.Add(item)
        Next

        My.Settings.Save()
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub
    Private Sub Btn_ok_Click(sender As Object, e As EventArgs) Handles Btn_ok.Click
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
        SuperValidator1.Validate()
        If SuperValidator1.LastFailedValidationResults.Count > 0 Then
            'For Each valid As ValidatorControlPair In SuperValidator1.LastFailedValidationResults
            '    a = valid.Control
            'Next
            Exit Sub
        End If
        _inputValue1 = TextBoxX1.Text
        If IsNothing(Input1History) OrElse Not Input1History.ToString.Contains(TextBoxX1.Text) Then
            _input1History.Add(TextBoxX1.Text)
        End If
        _inputValue2 = TextBoxX2.Text
        If Not Input2History.Contains(TextBoxX2.Text) Then
            _input2History.Add(TextBoxX2.Text)
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub
    Private Sub Btn_cancel_Click(sender As Object, e As EventArgs) Handles Btn_cancel.Click
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
        _inputValue1 = ""
        _inputValue2 = ""
        Me.DialogResult = DialogResult.Cancel
    End Sub

End Class