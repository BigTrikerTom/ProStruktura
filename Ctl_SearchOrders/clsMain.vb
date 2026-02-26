Imports DevComponents.DotNetBar.Controls

Imports Microsoft.Win32

Namespace Ctl_SearchOrder
    Public Class clsMain
#Region "Enums"
        Public Enum CheckBoxUctlSearchOrder
            FreeEntry
            Last30Days
            Last30Orders
        End Enum

#End Region

#Region "Properties"
        Private _preSelect As String
        Public WriteOnly Property PreSelect() As String
            Set(ByVal value As String)
                _preSelect = value
                If _preSelect <> "" Then
                    Ctl_SearchOrders1.Tb_SearchFor.Text = _preSelect
                    Dim sender As New Object
                    Dim e As New EventArgs
                    Call Ctl_SearchOrders1.Tb_SearchFor_ButtonCustomClick(sender, e)
                End If
            End Set
        End Property
        Private _headline As String
        Public WriteOnly Property Headline() As String
            Set(ByVal value As String)
                _headline = value
                Ctl_SearchOrders1.GroupPanel1.Text = _headline
            End Set
        End Property
        Private _buttontext As String
        Public WriteOnly Property ButtonText() As String
            Set(ByVal value As String)
                _buttontext = value
                Ctl_SearchOrders1.Btn_OpenOrder.Text = _buttontext
            End Set
        End Property
        Private _circularProgress_IsRunning As Boolean
        Public WriteOnly Property CircularProgress_IsRunning() As Boolean
            Set(ByVal value As Boolean)
                _circularProgress_IsRunning = value
                Ctl_SearchOrders1.CircularProgress1.IsRunning = _circularProgress_IsRunning
            End Set
        End Property
        Private _circularProgress_Visible As Boolean
        Public WriteOnly Property CircularProgress_Visible() As Boolean
            Set(ByVal value As Boolean)
                _circularProgress_Visible = value
                Ctl_SearchOrders1.CircularProgress1.Visible = _circularProgress_Visible
            End Set
        End Property

        Private _initialSelected As clsMain.CheckBoxUctlSearchOrder
        Public Property InitialSelected() As clsMain.CheckBoxUctlSearchOrder
            Get
                Return _initialSelected
            End Get
            Set(ByVal value As clsMain.CheckBoxUctlSearchOrder)
                _initialSelected = value
                If value = clsMain.CheckBoxUctlSearchOrder.FreeEntry Then
                    Ctl_SearchOrders1.Cb_Search.Checked = True
                ElseIf value = clsMain.CheckBoxUctlSearchOrder.Last30Days Then
                    Ctl_SearchOrders1.Cb_Last30Days.Checked = True
                ElseIf value = clsMain.CheckBoxUctlSearchOrder.Last30Orders Then
                    Ctl_SearchOrders1.Cb_Last30Orders.Checked = True
                End If
            End Set
        End Property
        Private _CustomerList As List(Of clsLoadLists.CustomerData)
        Public Property CustomerList() As List(Of clsLoadLists.CustomerData)
            Get
                '_CustomerList = clsLoadLists.LoadCustomerList(_CustomerList)
                _CustomerList = clsLoadLists.CustomerList
                Return _CustomerList
            End Get
            Set(ByVal value As List(Of clsLoadLists.CustomerData))
                _CustomerList = value
            End Set
        End Property
        Private _OrderList As List(Of clsLoadLists.OrderData)
        Public Property OrderList() As List(Of clsLoadLists.OrderData)
            Get
                _OrderList = clsLoadLists.OrderList
                Return _OrderList
            End Get
            Set(ByVal value As List(Of clsLoadLists.OrderData))
                _OrderList = value
            End Set
        End Property
        Private _registryPath As String
        Public Shared Property RegistryPath() As String
            Get
                Return _registryPath
            End Get
            Set(ByVal value As String)
                _registryPath = value
            End Set
        End Property
        Private Shared _registryHiveValue As RegistryHive
        Public Shared Property RegistryHiveValue As RegistryHive
            Get
                Return _registryHiveValue
            End Get
            Set(ByVal value As RegistryHive)
                _registryHiveValue = value
            End Set
        End Property


#End Region



    End Class
End Namespace
