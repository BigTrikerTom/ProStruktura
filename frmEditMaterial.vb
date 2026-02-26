Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports System.Globalization
Imports log4net
Imports MySql.Data.MySqlClient
Imports DevComponents.Editors
Imports System.ComponentModel
Imports DevComponents.DotNetBar.Validator
Imports DevComponents
Imports DevComponents.AdvTree
Imports System.Drawing
Imports log4net.Core
Imports TimeShare_Helper
Imports TimeShare_Error
Imports System.Threading
Imports DevComponents.Editors.DateTimeAdv

Friend Class frmEditMaterial

    Private StillLoading As Boolean = True
    Private DontCompute As Boolean = False

    'Private Declare Function ReleaseCapture Lib "user32" () As Integer
    'Private Declare Function SendMessage Lib "user32" Alias "SendMessageA" (ByVal hwnd As Integer, ByVal wMsg As Integer, ByVal wParam As Integer, ByRef lParam As Object) As Integer
    Private Const HTCAPTION As Short = 2
    Private Const WM_NCLBUTTONDOWN As Short = &HA1S
    Private Const WM_SYSCOMMAND As Short = &H112S

#Region "Properties"
    Private _order As clsLoadLists.OrderData
    Friend Property Order() As clsLoadLists.OrderData
        Get
            Return _order
        End Get
        Set(ByVal value As clsLoadLists.OrderData)
            _order = value
        End Set
    End Property
    Private _materialGroupList As List(Of clsLoadLists.MaterialGroupListDef)
    Friend Property MaterialGroupList() As List(Of clsLoadLists.MaterialGroupListDef)
        Get
            Return _materialGroupList
        End Get
        Set(ByVal value As List(Of clsLoadLists.MaterialGroupListDef))
            _materialGroupList = value
            _materialGroupList.Sort(Function(x, y) x.sort.CompareTo(y.sort))
        End Set
    End Property
    Private _orderMaterial As clsLoadLists.OrderDataMaterial
    Friend Property OrderMaterial() As clsLoadLists.OrderDataMaterial
        Get
            Return _orderMaterial
        End Get
        Set(ByVal value As clsLoadLists.OrderDataMaterial)
            _orderMaterial = value
            _orderMaterial.isReturn = False
        End Set
    End Property
    Private _material As New List(Of clsLoadLists.MaterialListDef)
    Friend Property Material() As List(Of clsLoadLists.MaterialListDef)
        Get
            Return _material
        End Get
        Set(ByVal value As List(Of clsLoadLists.MaterialListDef))
            _material = value
            _material = _material.OrderBy(Function(x) x.MaterialGroup).ThenBy(Function(x) x.bezeichnung).ToList()
        End Set
    End Property
    Private _isChanged As Boolean
    Friend ReadOnly Property IsChanged() As Boolean
        Get
            Return _isChanged
        End Get
    End Property
    Private _addNew As Boolean
    Friend Property AddNew() As Boolean
        Get
            Return _addNew
        End Get
        Set(ByVal value As Boolean)
            _addNew = value
        End Set
    End Property
    Private _isNew As Boolean
    Friend Property IsNew() As Boolean
        Get
            Return _isNew
        End Get
        Set(ByVal value As Boolean)
            _isNew = value
        End Set
    End Property
    Private _customer_id As Integer
    Friend Property customer_id() As Integer
        Get
            Return _customer_id
        End Get
        Set(ByVal value As Integer)
            _customer_id = value
        End Set
    End Property

#End Region

    Public Sub New()
        ' Dieser Aufruf ist für den Designer erforderlich.
        InitializeComponent()

        AddHandler CbTree_MatName.AdvTree.VisibleChanged, AddressOf CbTree_MatName_AdvTree_VisibleChanged
        AddHandler CbTree_MatPositionNumber.AdvTree.VisibleChanged, AddressOf CbTree_MatPositionNumber_AdvTree_VisibleChanged
    End Sub
    Private Sub CbTree_MatName_AdvTree_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs)
        If CbTree_MatName.AdvTree.Visible Then
            CbTree_MatName.AdvTree.Focus()
        End If
    End Sub
    Private Sub CbTree_MatPositionNumber_AdvTree_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs)
        If CbTree_MatPositionNumber.AdvTree.Visible Then
            CbTree_MatPositionNumber.AdvTree.Focus()
        End If
    End Sub

    Private Sub frmEditMaterial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))
        Me.Enabled = False
        Me.Show()
        Me.Refresh()
    End Sub
    Private Sub frmEditMaterial_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim style As New ElementStyle
        Dim MatGroupListName As New List(Of Node)
        Dim MatGroupListPos As New List(Of Node)
        Dim node0 As New Node
        Dim node1 As New Node
        Dim GrpStyle As New ElementStyle
        Dim query_femom1p As String = ""
        Try
            Cursor.Current = Cursors.WaitCursor
            StillLoading = True
            style.BackColor = Drawing.Color.White
            CbTree_MatName.Nodes.Clear()
            CbTree_MatPositionNumber.Nodes.Clear()

            For Each MatGrp As clsLoadLists.MaterialGroupListDef In MaterialGroupList
                If Not MatGrp.name.ToUpper.Contains("Regie".ToUpper) Then
                    node0 = New Node
                    node1 = New Node
                    node0.Text = MatGrp.name.Trim
                    node0.Name = MatGrp.group_id.ToString.Trim
                    node0.Tag = MatGrp
                    node0.Expand()
                    node1.Text = MatGrp.name.Trim
                    node1.Name = MatGrp.group_id.ToString.Trim
                    node1.Tag = MatGrp
                    node1.Expand()
                    GrpStyle = New ElementStyle
                    GrpStyle.BackColor = ColorTranslator.FromHtml(MatGrp.bkgcolor)
                    node0.Style = GrpStyle
                    node0.Selectable = False
                    node1.Style = GrpStyle
                    node1.Selectable = False
                    MatGroupListName.Add(node0)
                    MatGroupListPos.Add(node1)
                End If
            Next
            CbTree_MatName.Nodes.AddRange(MatGroupListName.ToArray)
            CbTree_MatPositionNumber.Nodes.AddRange(MatGroupListPos.ToArray)
            Dim Result As New List(Of clsLoadLists.MaterialListDef)
            Result = clsLoadLists.MaterialList.FindAll(Function(p1)
                                                           Return p1.customer_id = customer_id
                                                       End Function)
            Dim GroupName As String = ""
            Dim node_mat As New Node
            For Each Mat As clsLoadLists.MaterialListDef In Result
                Application.DoEvents()
                GroupName = Mat.gruppe
                node_mat = New Node
                node_mat.Text = Mat.bezeichnung.Trim
                node_mat.Name = Mat.bezeichnung.Trim
                node_mat.Tag = Mat
                For Each Node2 As Node In CbTree_MatName.Nodes
                    If Node2.Text = GroupName Then
                        node_mat.Style = Node2.Style
                        Node2.Nodes.Add(node_mat)
                        Exit For
                    End If
                Next
                Dim node_pos As New Node
                node_pos.Text = Mat.sku_extern.Trim
                node_pos.Name = Mat.sku_extern.Trim
                node_pos.Tag = Mat
                For Each Node2 As Node In CbTree_MatPositionNumber.Nodes
                    If Node2.Text = GroupName Then
                        node_pos.Style = Node2.Style
                        Node2.Nodes.Add(node_pos)
                        Exit For
                    End If
                Next
            Next
            Cbb_Employee.BeginUpdate()
            Cbb_Employee.Items.Clear()
            For Each Personal As clsLoadLists.PersonalData In clsLoadLists.PersonalList(True)
                Application.DoEvents()
                If Personal.active Then
                    Dim cbi As New ComboItem
                    cbi.Text = Personal.fullname
                    cbi.Tag = Personal
                    Cbb_Employee.Items.Add(cbi)
                End If
            Next
            Cbb_Employee.EndUpdate()

            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cb_Unit)
            Using femom1p As New clsDBconnect
                If femom1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_femom1p = "SELECT distinct(`einheit`) FROM `" & clsDBconnectLocal.db_table_prost_material & "` "
                    query_femom1p = query_femom1p & "ORDER BY `einheit` ASC;"
                    query_femom1p = query_femom1p & ";"
                    femom1p.cmd.CommandText = query_femom1p
                    'Debug.Print(clsHelperDB.Parameterquery_femom1p(femom1p))
                    Using reader_femom1p As MySqlDataReader = femom1p.cmd.ExecuteReader
                        While reader_femom1p.Read()
                            Application.DoEvents()
                            Dim cbi As New ComboItem
                            cbi.Text = Helper_Convert.ConvertToString(reader_femom1p("einheit"), False, "")
                            cbi.Tag = Helper_Convert.ConvertToString(reader_femom1p("einheit"), False, "")
                            Helper_Invoke.Invoke_ComboBoxEx_Items_Add(Cb_Unit, cbi)
                        End While
                    End Using
                End If
            End Using

            If Not IsNothing(orderMaterial.order_id) AndAlso Not orderMaterial.order_id = 0 Then
                Cbb_Employee.Tag = orderMaterial.customer_id
                Cbb_Employee.Text = orderMaterial.employee
                DateTimeInput_DateFrom.Value = orderMaterial.DateFrom
                DateTimeInput_DateTo.Value = orderMaterial.DateTo
                Tb_Description.Text = orderMaterial.beschreibung1
                DoubleInput_Price.Value = Helper_Convert.ConvertToDouble(orderMaterial.preis, 0)
                DoubleInput_Quantity.Value = Helper_Convert.ConvertToDouble(orderMaterial.sel_menge, 0)
                Cb_Unit.Text = orderMaterial.einheit
                Tb_Factor.Text = orderMaterial.faktor01.ToString
                Dim Result1 As New clsLoadLists.MaterialListDef
                Result1 = Material.Find(Function(p1)
                                            Return p1.sku_extern.ToUpper = OrderMaterial.sku_extern.ToUpper
                                        End Function)

                Dim resNodeMatPositionNumber0() As Node = CbTree_MatPositionNumber.Nodes.Find(OrderMaterial.sku_extern, True)
                If resNodeMatPositionNumber0.Count > 0 Then
                    CbTree_MatPositionNumber.SelectedNode = resNodeMatPositionNumber0(0)
                End If
                Dim resNodeMatPositionNumber1() As Node = CbTree_MatPositionNumber.Nodes.Find(OrderMaterial.sel_material, True)
                If resNodeMatPositionNumber1.Count > 0 Then
                    CbTree_MatName.SelectedNode = resNodeMatPositionNumber1(0)
                End If
                If Result1.bezeichnung.ToUpper = "Freie Eingabe".ToUpper Then
                    Tb_FreeText.Text = OrderMaterial.sel_material
                    Tb_FreeText.Enabled = True
                    Tb_FreeText.ReadOnly = False
                Else
                    Tb_FreeText.Text = ""
                    Tb_FreeText.Enabled = False
                    Tb_FreeText.ReadOnly = True
                End If
            Else
                Cbb_Employee.Tag = ""
                Cbb_Employee.Text = ""
                DateTimeInput_DateFrom.Value = Now
                DateTimeInput_DateTo.Value = Now
                CbTree_MatPositionNumber.SelectedNode = Nothing
                CbTree_MatName.SelectedNode = Nothing
                Tb_Description.Text = ""
                DoubleInput_Price.Value = 0
                DoubleInput_Quantity.Value = 0
                Cb_Unit.Text = ""
                Tb_Factor.Text = "0"
            End If

            Call CheckChanged()
            _isChanged = False
            Btn_SaveClose.Enabled = False
            StillLoading = False

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Cursor.Current = Cursors.Default
        Me.Enabled = True
    End Sub
    Private Sub frmEditMaterial_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        'ReleaseCapture()
        'SendMessage(Me.Handle.ToInt32, WM_NCLBUTTONDOWN, HTCAPTION, 0)
    End Sub


    Private Sub DateTimeInput_DateFrom_ValueChanged(sender As Object, e As EventArgs) Handles DateTimeInput_DateFrom.ValueChanged
        Dim value As DateTime = Me.DateTimeInput_DateFrom.Value
        Dim dateTime As DateTime = New DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0)
        DateTimeInput_DateFrom.Value = dateTime
        DateTimeInput_DateTo.MinDate = CDate(Strings.Format(Helper.GetMondayFromDate(Me.DateTimeInput_DateFrom.Value), "yyyy-MM-dd"))
        Dim dateTimeInputDateTo As DateTimeInput = Me.DateTimeInput_DateTo
        Dim minDate As DateTime = Me.DateTimeInput_DateTo.MinDate
        dateTimeInputDateTo.MaxDate = CDate(Strings.Format(minDate.AddDays(6), "yyyy-MM-dd"))
        Dim YearWeek As String = Format(DateTimeInput_DateFrom.Value, "yyyy") & "-W" & Format(Helper.getWeekNumber(DateTimeInput_DateFrom.Value), "00")
        If DateTimeInput_DateTo.Value < DateTimeInput_DateFrom.Value Then
            DateTimeInput_DateTo.MinDate = DateTimeInput_DateFrom.Value
            DateTimeInput_DateTo.Value = DateTimeInput_DateFrom.Value
        End If
        Tb_WeekFrom.Text = YearWeek
        Call CheckChanged(True)


    End Sub
    Private Sub DateTimeInput_DateFrom_TextChanged(sender As Object, e As EventArgs) Handles DateTimeInput_DateFrom.TextChanged
        Call CheckChanged(True)
    End Sub
    Private Sub DateTimeInput_DateTo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimeInput_DateTo.ValueChanged
        'a = DateTimeInput_DateTo.Value
        Dim YearWeek As String = Format(DateTimeInput_DateTo.Value, "yyyy") & "-W" & Format(Helper.getWeekNumber(DateTimeInput_DateTo.Value), "00")
        If YearWeek > Tb_WeekFrom.Text Then
            Tb_WeekTo.Text = YearWeek
            Tb_WeekTo.Visible = True
        Else
            Tb_WeekTo.Text = ""
            Tb_WeekTo.Visible = False
        End If
        Call CheckChanged(True)
    End Sub
    Private Sub DateTimeInput_DateTo_TextChanged(sender As Object, e As EventArgs) Handles DateTimeInput_DateTo.TextChanged
        'a = DateTimeInput_DateTo.Text
        Call CheckChanged()
    End Sub
    Private Sub DateTimeInput_DateTo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimeInput_DateTo.Validating
        'a = DateTimeInput_DateTo.Text
        'stop
    End Sub



    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If _isChanged Then
            Select Case MessageBoxEx.Show(Me, "Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                Case DialogResult.Yes
                    Call Btn_SaveClose_Click(Nothing, Nothing)
                Case DialogResult.No
                    HelperLocal.WriteHistory(_orderMaterial.order_id, "Ungespeicherte Materialeingabe wird nicht gespeichert (Abbruch).", "", "", "", "", False)
            End Select
        End If
        Me.Close()
    End Sub
    Private Sub Btn_SaveClose_Click(sender As Object, e As EventArgs) Handles Btn_SaveClose.Click
        Dim pd As New clsLoadLists.PersonalData
        Dim MatTag As New clsLoadLists.MaterialListDef
        Try
            HelperLocal.WriteHistory(_orderMaterial.order_id, "Materialeingabe für " & _orderMaterial.sel_material & " wird gespeichert.", "", "", "", "", False)
            If Not IsNothing(Cbb_Employee.SelectedItem) Then
                Dim cbi As New ComboItem
                cbi = CType(Cbb_Employee.SelectedItem, ComboItem)
                pd = CType(cbi.Tag, clsLoadLists.PersonalData)
            Else
                pd.fullname = ""
                pd.id = 0
            End If
            CbTree_MatName.SelectedNode.ToString()

            If Not IsNothing(CbTree_MatName.SelectedNode) Then
                MatTag = CType(CbTree_MatName.SelectedNode.Tag, clsLoadLists.MaterialListDef)
            End If
            If _orderMaterial.id = -1 Then
                _orderMaterial.id = 0
            ElseIf _orderMaterial.id = 0 Then
                _orderMaterial.id = MatTag.id
            End If
            If _orderMaterial.office_id = 0 Then
                _orderMaterial.office_id = Order.office_id
            End If
            If _orderMaterial.group_id = 0 Then
                _orderMaterial.group_id = MatTag.group_id
            End If
            If _orderMaterial.customer_id = 0 Then
                _orderMaterial.customer_id = Order.customer_id
            End If
            If _orderMaterial.order_id = 0 Then
                _orderMaterial.order_id = Order.order_id
            End If


            _orderMaterial.employee = pd.fullname
            _orderMaterial.employee_id = CInt(pd.id)
            _orderMaterial.sku_extern = CbTree_MatPositionNumber.SelectedNode.ToString

            If CbTree_MatName.SelectedNode.ToString.ToUpper.Contains("Freie Eingabe".ToUpper) Then
                _orderMaterial.sel_material = Tb_FreeText.Text
            Else
                _orderMaterial.sel_material = CbTree_MatName.SelectedNode.ToString
            End If
            'a = CbTree_MatName.SelectedNode.Tag
            _orderMaterial.beschreibung1 = Tb_Description.Text
            _orderMaterial.preis = CDbl(DoubleInput_Price.Value)
            _orderMaterial.sel_menge = DoubleInput_Quantity.Value
            _orderMaterial.einheit = Cb_Unit.Text
            _orderMaterial.faktor01 = Helper_Convert.ConvertToDouble(Tb_Factor.Text, 0)
            _orderMaterial.DateFrom = DateTimeInput_DateFrom.Value
            _orderMaterial.DateTo = DateTimeInput_DateTo.Value
            Dim KW_start As String = Tb_WeekFrom.Text
            Dim KW_end As String = Tb_WeekTo.Text

            _orderMaterial.KW = KW_start
            _orderMaterial.isReturn = True

            Dim ReturnVal As New frmEditDirectedHours.ReturnValStrInt
            ReturnVal = SaveMaterial()
            _orderMaterial.Action = ReturnVal.StrValue
            _orderMaterial.id = ReturnVal.IntValue

            Me.Close()

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Function SaveMaterial() As frmEditDirectedHours.ReturnValStrInt
        Dim query_femsm1p As String = ""
        Dim ParamQuery As String = ""
        Dim OisOk As Boolean = False
        Dim ReturnVal As New frmEditDirectedHours.ReturnValStrInt
        Dim QueryResultInteger As Integer = 0

        Try
            If Not _isChanged Then
                Call Helper_Logger.writelog(Level.Debug, "Materialspeichern für " & _orderMaterial.order_id & " wurde trotz fehlender Änderung aufgerufen.")
                Return ReturnVal
                Exit Function
            End If
            Using femsm1p As New clsDBconnect
                If femsm1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_femsm1p = "SET autocommit = 0; "
                    query_femsm1p = query_femsm1p & "START TRANSACTION; "
                    query_femsm1p = query_femsm1p & "INSERT INTO `" & clsDBconnectLocal.db_table_prost_order_material & "` ("
                    query_femsm1p = query_femsm1p & "`id`, "
                    query_femsm1p = query_femsm1p & "`office_id`, "
                    query_femsm1p = query_femsm1p & "`customer_id`, "
                    query_femsm1p = query_femsm1p & "`order_id`, "
                    query_femsm1p = query_femsm1p & "`sku_extern`, "
                    query_femsm1p = query_femsm1p & "`sel_material`, "
                    query_femsm1p = query_femsm1p & "`material_group`, "
                    query_femsm1p = query_femsm1p & "`group_id`, "
                    query_femsm1p = query_femsm1p & "`KW`, "
                    query_femsm1p = query_femsm1p & "`DateFrom`, "
                    query_femsm1p = query_femsm1p & "`DateTo`, "
                    query_femsm1p = query_femsm1p & "`Customer`, "
                    query_femsm1p = query_femsm1p & "`employee_id`, "
                    query_femsm1p = query_femsm1p & "`beschreibung1`, "
                    query_femsm1p = query_femsm1p & "`einheit`, "
                    query_femsm1p = query_femsm1p & "`sel_menge`, "
                    query_femsm1p = query_femsm1p & "`sel_menge_abbau`, "
                    query_femsm1p = query_femsm1p & "`preis`, "
                    query_femsm1p = query_femsm1p & "`staffelpreis`, "
                    query_femsm1p = query_femsm1p & "`faktor01`, "
                    query_femsm1p = query_femsm1p & "`faktor02`, "
                    query_femsm1p = query_femsm1p & "`faktor03`, "
                    query_femsm1p = query_femsm1p & "`faktor04`, "
                    query_femsm1p = query_femsm1p & "`faktor05`, "
                    query_femsm1p = query_femsm1p & "`faktor06`, "
                    query_femsm1p = query_femsm1p & "`faktor07`, "
                    query_femsm1p = query_femsm1p & "`faktor08`, "
                    query_femsm1p = query_femsm1p & "`faktor09`, "
                    query_femsm1p = query_femsm1p & "`faktor10`, "
                    query_femsm1p = query_femsm1p & "`faktor11`, "
                    query_femsm1p = query_femsm1p & "`faktor12`, "
                    query_femsm1p = query_femsm1p & "`faktor13`, "
                    query_femsm1p = query_femsm1p & "`faktor14`, "
                    query_femsm1p = query_femsm1p & "`faktor15`, "
                    query_femsm1p = query_femsm1p & "`faktor16`, "
                    query_femsm1p = query_femsm1p & "`faktor17`, "
                    query_femsm1p = query_femsm1p & "`faktor18`, "
                    query_femsm1p = query_femsm1p & "`faktor19`, "
                    query_femsm1p = query_femsm1p & "`faktor20`, "
                    query_femsm1p = query_femsm1p & "`isDldExportet` "
                    query_femsm1p = query_femsm1p & ") VALUES ( "
                    query_femsm1p = query_femsm1p & "?idin?, "
                    query_femsm1p = query_femsm1p & "?office_id?, "
                    query_femsm1p = query_femsm1p & "?customer_id?, "
                    query_femsm1p = query_femsm1p & "?order_id?, "
                    query_femsm1p = query_femsm1p & "?sku_extern?, "
                    query_femsm1p = query_femsm1p & "?sel_material?, "
                    query_femsm1p = query_femsm1p & "?material_group?, "
                    query_femsm1p = query_femsm1p & "?group_id?, "
                    query_femsm1p = query_femsm1p & "?KW?, "
                    query_femsm1p = query_femsm1p & "?DateFrom?, "
                    query_femsm1p = query_femsm1p & "?DateTo?, "
                    query_femsm1p = query_femsm1p & "?Customer?, "
                    query_femsm1p = query_femsm1p & "?employee_id?, "
                    query_femsm1p = query_femsm1p & "?beschreibung1?, "
                    query_femsm1p = query_femsm1p & "?einheit?, "
                    query_femsm1p = query_femsm1p & "?sel_menge?, "
                    query_femsm1p = query_femsm1p & "?sel_menge_abbau?, "
                    query_femsm1p = query_femsm1p & "?preis?, "
                    query_femsm1p = query_femsm1p & "?staffelpreis?, "
                    query_femsm1p = query_femsm1p & "?faktor01?, "
                    query_femsm1p = query_femsm1p & "?faktor02?, "
                    query_femsm1p = query_femsm1p & "?faktor03?, "
                    query_femsm1p = query_femsm1p & "?faktor04?, "
                    query_femsm1p = query_femsm1p & "?faktor05?, "
                    query_femsm1p = query_femsm1p & "?faktor06?, "
                    query_femsm1p = query_femsm1p & "?faktor07?, "
                    query_femsm1p = query_femsm1p & "?faktor08?, "
                    query_femsm1p = query_femsm1p & "?faktor09?, "
                    query_femsm1p = query_femsm1p & "?faktor10?, "
                    query_femsm1p = query_femsm1p & "?faktor11?, "
                    query_femsm1p = query_femsm1p & "?faktor12?, "
                    query_femsm1p = query_femsm1p & "?faktor13?, "
                    query_femsm1p = query_femsm1p & "?faktor14?, "
                    query_femsm1p = query_femsm1p & "?faktor15?, "
                    query_femsm1p = query_femsm1p & "?faktor16?, "
                    query_femsm1p = query_femsm1p & "?faktor17?, "
                    query_femsm1p = query_femsm1p & "?faktor18?, "
                    query_femsm1p = query_femsm1p & "?faktor19?, "
                    query_femsm1p = query_femsm1p & "?faktor20?, "
                    query_femsm1p = query_femsm1p & "?isDldExportet? "
                    query_femsm1p = query_femsm1p & ") ON DUPLICATE KEY UPDATE "
                    query_femsm1p = query_femsm1p & "`id` = ?idup?, "
                    query_femsm1p = query_femsm1p & "`office_id` = ?office_id?, "
                    query_femsm1p = query_femsm1p & "`customer_id` = ?customer_id?, "
                    query_femsm1p = query_femsm1p & "`order_id` = ?order_id?, "
                    query_femsm1p = query_femsm1p & "`sku_extern` = ?sku_extern?, "
                    query_femsm1p = query_femsm1p & "`sel_material` = ?sel_material?, "
                    query_femsm1p = query_femsm1p & "`material_group` = ?material_group?, "
                    query_femsm1p = query_femsm1p & "`group_id` = ?group_id?, "
                    query_femsm1p = query_femsm1p & "`KW` = ?KW?, "
                    query_femsm1p = query_femsm1p & "`DateFrom` = ?DateFrom?, "
                    query_femsm1p = query_femsm1p & "`DateTo` = ?DateTo?, "
                    query_femsm1p = query_femsm1p & "`Customer` = ?Customer?, "
                    query_femsm1p = query_femsm1p & "`employee_id` = ?employee_id?, "
                    query_femsm1p = query_femsm1p & "`beschreibung1` = ?beschreibung1?, "
                    query_femsm1p = query_femsm1p & "`einheit` = ?einheit?, "
                    query_femsm1p = query_femsm1p & "`sel_menge` = ?sel_menge?, "
                    query_femsm1p = query_femsm1p & "`sel_menge_abbau` = ?sel_menge_abbau?, "
                    query_femsm1p = query_femsm1p & "`preis` = ?preis?, "
                    query_femsm1p = query_femsm1p & "`staffelpreis` = ?staffelpreis?, "
                    query_femsm1p = query_femsm1p & "`faktor01` = ?faktor01?, "
                    query_femsm1p = query_femsm1p & "`faktor02` = ?faktor02?, "
                    query_femsm1p = query_femsm1p & "`faktor03` = ?faktor03?, "
                    query_femsm1p = query_femsm1p & "`faktor04` = ?faktor04?, "
                    query_femsm1p = query_femsm1p & "`faktor05` = ?faktor05?, "
                    query_femsm1p = query_femsm1p & "`faktor06` = ?faktor06?, "
                    query_femsm1p = query_femsm1p & "`faktor07` = ?faktor07?, "
                    query_femsm1p = query_femsm1p & "`faktor08` = ?faktor08?, "
                    query_femsm1p = query_femsm1p & "`faktor09` = ?faktor09?, "
                    query_femsm1p = query_femsm1p & "`faktor10` = ?faktor10?, "
                    query_femsm1p = query_femsm1p & "`faktor11` = ?faktor11?, "
                    query_femsm1p = query_femsm1p & "`faktor12` = ?faktor12?, "
                    query_femsm1p = query_femsm1p & "`faktor13` = ?faktor13?, "
                    query_femsm1p = query_femsm1p & "`faktor14` = ?faktor14?, "
                    query_femsm1p = query_femsm1p & "`faktor15` = ?faktor15?, "
                    query_femsm1p = query_femsm1p & "`faktor16` = ?faktor16?, "
                    query_femsm1p = query_femsm1p & "`faktor17` = ?faktor17?, "
                    query_femsm1p = query_femsm1p & "`faktor18` = ?faktor18?, "
                    query_femsm1p = query_femsm1p & "`faktor19` = ?faktor19?, "
                    query_femsm1p = query_femsm1p & "`faktor20` = ?faktor20?, "
                    query_femsm1p = query_femsm1p & "`isDldExportet` = ?isDldExportet? "
                    query_femsm1p = query_femsm1p & ";"

                    femsm1p.cmd.CommandText = query_femsm1p
                    femsm1p.cmd.Parameters.Clear()

                    If Not _isNew Then
                        femsm1p.cmd.Parameters.AddWithValue("?idin?", Helper_Convert.ConvertToInteger(_orderMaterial.id, 0))
                        femsm1p.cmd.Parameters.AddWithValue("?idup?", Helper_Convert.ConvertToInteger(_orderMaterial.id, 0))
                    Else
                        femsm1p.cmd.Parameters.AddWithValue("?idin?", DBNull.Value)
                        femsm1p.cmd.Parameters.AddWithValue("?idup?", Helper_Convert.ConvertToInteger(_orderMaterial.id, 0))
                    End If
                    femsm1p.cmd.Parameters.AddWithValue("?office_id?", Helper_Convert.ConvertToInteger(_orderMaterial.office_id, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?customer_id?", Helper_Convert.ConvertToString(_orderMaterial.customer_id, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?order_id?", Helper_Convert.ConvertToString(_orderMaterial.order_id, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?sku_extern?", Helper_Convert.ConvertToString(_orderMaterial.sku_extern, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?sel_material?", Helper_Convert.ConvertToString(_orderMaterial.sel_material, False, ""))
                    Dim SelMat As New clsLoadLists.MaterialListDef
                    SelMat = CType(CbTree_MatName.SelectedNode.Tag, clsLoadLists.MaterialListDef)
                    'a = SelMat.MaterialGroup
                    femsm1p.cmd.Parameters.AddWithValue("?material_group?", Helper_Convert.ConvertToInteger(SelMat.group_id, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?group_id?", Helper_Convert.ConvertToInteger(SelMat.group_id, 0))
                    If _orderMaterial.KW = "" Then
                        _orderMaterial.KW = Format(_orderMaterial.DateFrom, "yyyy") & "-W" & Helper.getWeekNumber(_orderMaterial.DateFrom).ToString("00")
                    End If
                    femsm1p.cmd.Parameters.AddWithValue("?KW?", Helper_Convert.ConvertToString(_orderMaterial.KW, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?DateFrom?", Helper_Convert.ConvertToDate(_orderMaterial.DateFrom, Nothing))
                    femsm1p.cmd.Parameters.AddWithValue("?DateTo?", Helper_Convert.ConvertToDate(_orderMaterial.DateTo, Nothing))
                    femsm1p.cmd.Parameters.AddWithValue("?Customer?", Helper_Convert.ConvertToString(_orderMaterial.customer_id, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?employee_id?", Helper_Convert.ConvertToInteger(_orderMaterial.employee_id, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?beschreibung1?", Helper_Convert.ConvertToString(_orderMaterial.beschreibung1, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?einheit?", Helper_Convert.ConvertToString(_orderMaterial.einheit, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?sel_menge?", Helper_Convert.ConvertToDouble(_orderMaterial.sel_menge, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?sel_menge_abbau?", Helper_Convert.ConvertToDouble(_orderMaterial.sel_menge_abbau, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?preis?", Helper_Convert.ConvertToDouble(_orderMaterial.preis, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?staffelpreis?", Helper_Convert.ConvertToDouble(_orderMaterial.staffelpreis, 0))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor01?", Helper_Convert.ConvertToString(_orderMaterial.faktor01, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor02?", Helper_Convert.ConvertToString(_orderMaterial.faktor02, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor03?", Helper_Convert.ConvertToString(_orderMaterial.faktor03, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor04?", Helper_Convert.ConvertToString(_orderMaterial.faktor04, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor05?", Helper_Convert.ConvertToString(_orderMaterial.faktor05, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor06?", Helper_Convert.ConvertToString(_orderMaterial.faktor06, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor07?", Helper_Convert.ConvertToString(_orderMaterial.faktor07, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor08?", Helper_Convert.ConvertToString(_orderMaterial.faktor08, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor09?", Helper_Convert.ConvertToString(_orderMaterial.faktor09, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor10?", Helper_Convert.ConvertToString(_orderMaterial.faktor10, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor11?", Helper_Convert.ConvertToString(_orderMaterial.faktor11, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor12?", Helper_Convert.ConvertToString(_orderMaterial.faktor12, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor13?", Helper_Convert.ConvertToString(_orderMaterial.faktor13, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor14?", Helper_Convert.ConvertToString(_orderMaterial.faktor14, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor15?", Helper_Convert.ConvertToString(_orderMaterial.faktor15, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor16?", Helper_Convert.ConvertToString(_orderMaterial.faktor16, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor17?", Helper_Convert.ConvertToString(_orderMaterial.faktor17, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor18?", Helper_Convert.ConvertToString(_orderMaterial.faktor18, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor19?", Helper_Convert.ConvertToString(_orderMaterial.faktor19, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?faktor20?", Helper_Convert.ConvertToString(_orderMaterial.faktor20, False, ""))
                    femsm1p.cmd.Parameters.AddWithValue("?isDldExportet?", Helper_Convert.ConvertToBoolean(_orderMaterial.isDldExportet, False))
                    Debug.Print(clsHelperDB.ParameterQuery(femsm1p))
                    ParamQuery = clsHelperDB.ParameterQuery(femsm1p)
                    QueryResultInteger=femsm1p.cmd.ExecuteNonQuery

                    If QueryResultInteger = 1 Then
                        'inserted
                        ReturnVal.StrValue = "inserted"
                        query_femsm1p = "SELECT LAST_INSERT_ID();"
                        femsm1p.cmd.CommandText = query_femsm1p
                        Debug.Print(clsHelperDB.ParameterQuery(femsm1p))
                        ReturnVal.IntValue = Helper_Convert.ConvertToInteger(femsm1p.cmd.ExecuteScalar, 0)
                        OisOk = True
                        Call Helper_Logger.writelog(Level.Debug, "INSERT: Der Materialeintrag " & _orderMaterial.sel_material & " wurde zum Auftrag " & _orderMaterial.order_id & " hinzugefügt.")
                        HelperLocal.WriteHistory(_orderMaterial.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderMaterial.sel_material & " wurde zum Auftrag hinzugefügt.", "", "", "", "", False)
                    ElseIf QueryResultInteger = 2 Then
                        'updated
                        ReturnVal.StrValue = "updated"
                        ReturnVal.IntValue = Helper_Convert.ConvertToInteger(_orderMaterial.id, 0)
                        OisOk = True
                        Call Helper_Logger.writelog(Level.Debug, "UPDATE: Der Materialeintrag " & _orderMaterial.sel_material & " wurde im Auftrag " & _orderMaterial.order_id & " aktualisiert.")
                        HelperLocal.WriteHistory(_orderMaterial.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderMaterial.sel_material & " wurde im Auftrag aktualisiert.", "", "", "", "", False)
                    Else
                        ReturnVal.StrValue = "error"
                        ReturnVal.IntValue = 0
                        OisOk = False
                        Call Helper_Logger.writelog(Level.Error, "ERROR: Der Materialeintrag " & _orderMaterial.sel_material & " konnte nicht zum Auftrag " & _orderMaterial.order_id & " gespeichert werden." & Environment.NewLine & Environment.NewLine & "Query: " & ParamQuery)
                        HelperLocal.WriteHistory(_orderMaterial.order_id, "Der Regieeintrag für den Mitarbeiter " & _orderMaterial.sel_material & " konnte nicht zum Auftrag gespeichert werden.", "", "", "", "", False)
                    End If

                    If OisOk Then
                        query_femsm1p = "COMMIT; "
                        query_femsm1p = query_femsm1p & "SET autocommit = 1; "
                        femsm1p.cmd.CommandText = query_femsm1p
                        Debug.Print(clsHelperDB.ParameterQuery(femsm1p))
                        femsm1p.cmd.ExecuteNonQuery
                    Else
                        query_femsm1p = "ROLLBACK; "
                        query_femsm1p = query_femsm1p & "SET autocommit = 1; "
                        femsm1p.cmd.CommandText = query_femsm1p
                        Debug.Print(clsHelperDB.ParameterQuery(femsm1p))
                        femsm1p.cmd.ExecuteNonQuery
                    End If

                Else
                    ReturnVal.StrValue = "error"
                    ReturnVal.IntValue = 0
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "Query: " & ParamQuery)
            If Helper.IsIDE() Then Stop
            ReturnVal.StrValue = "error"
            ReturnVal.IntValue = 0
        End Try
        Return ReturnVal
    End Function

    Private Sub DateTimeInput_DateFrom_ButtonCustomClick(sender As Object, e As EventArgs) Handles DateTimeInput_DateFrom.ButtonCustomClick
        DateTimeInput_DateFrom.Value = Now
    End Sub
    Private Sub DateTimeInput_DateTo_ButtonCustomClick(sender As Object, e As EventArgs) Handles DateTimeInput_DateTo.ButtonCustomClick
        DateTimeInput_DateTo.Value = Now
    End Sub


    Private Function FindNode(ByVal tv As ComboTree, ByVal NodeText As String, ByVal SubNodes As Boolean) As Node
        Dim tc As Node() = tv.Nodes.Find(NodeText, SubNodes)
        If tc.Length > 0 Then
            tv.SelectedNode = tc(0)
        End If
        Return tv.SelectedNode
    End Function
    Private Sub CbTree_MatName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTree_MatName.SelectedIndexChanged
        Try
            If DontCompute Then
                DontCompute = False
            Else
                If CbTree_MatName.SelectedNode.Text.ToUpper.Contains("Freie Eingabe".ToUpper) Then
                    Tb_FreeText.Enabled = True
                    Tb_FreeText.ReadOnly = False
                    Tb_FreeText.WatermarkText = "Hier die ""Freie Eingabe"" erstellen"
                Else
                    Tb_FreeText.Enabled = False
                    Tb_FreeText.ReadOnly = True
                    Tb_FreeText.WatermarkText = ""
                End If
                Dim sm As clsLoadLists.MaterialListDef = CType(CbTree_MatName.SelectedNode.Tag, clsLoadLists.MaterialListDef)
                Dim foundMat As Node = FindNode(CbTree_MatName, sm.bezeichnung, True)
                Dim foundPos As Node = FindNode(CbTree_MatPositionNumber, sm.sku_extern, True)

                If IsNothing(foundMat) Then
                    CbTree_MatPositionNumber.Text = ""
                Else
                    CbTree_MatPositionNumber.SelectedNode = foundMat
                    CbTree_MatPositionNumber.Text = foundMat.Text
                End If
                Call CheckChanged()
                Dim SelMat As New clsLoadLists.MaterialListDef
                SelMat = CType(foundMat.Tag, clsLoadLists.MaterialListDef)
                If SelMat.AllowEmployee Then
                    Cbb_Employee.Enabled = True
                Else
                    Cbb_Employee.Text = ""
                    Cbb_Employee.Enabled = False
                End If
                If CbTree_MatName.SelectedNode.ToString.ToUpper.Contains("Freie Eingabe".ToUpper) Then
                    Tb_FreeText.Focus()
                End If
                Dim ml As New clsLoadLists.MaterialListDef
                ml = CType(CbTree_MatName.SelectedNode.Tag, clsLoadLists.MaterialListDef)
                'DontCompute = True
                DoubleInput_Price.Value = Helper_Convert.ConvertToDouble(ml.preis, 0)
                Cb_Unit.Text = ml.einheit
            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CbTree_MatPositionNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTree_MatPositionNumber.SelectedIndexChanged
        Try
            If DontCompute Then
                DontCompute = False
            Else
                Dim sm As clsLoadLists.MaterialListDef = CType(CbTree_MatPositionNumber.SelectedNode.Tag, clsLoadLists.MaterialListDef)
                Dim foundPos As Node = FindNode(CbTree_MatPositionNumber, sm.sku_extern, True)
                Dim foundMat As Node = FindNode(CbTree_MatName, sm.bezeichnung, True)

                If IsNothing(foundPos) Then
                    CbTree_MatPositionNumber.Text = ""
                Else
                    CbTree_MatPositionNumber.SelectedNode = foundPos
                    CbTree_MatPositionNumber.Text = foundPos.Text
                End If

                Call CheckChanged()
                If CbTree_MatName.SelectedNode.Text.ToUpper.Contains("Freie Eingabe".ToUpper) Then
                    Tb_FreeText.Enabled = True
                    Tb_FreeText.ReadOnly = False
                    Tb_FreeText.WatermarkText = "Hier die ""Freie Eingabe"" erstellen"
                Else
                    Tb_FreeText.Enabled = False
                    Tb_FreeText.ReadOnly = True
                    Tb_FreeText.WatermarkText = ""
                End If
                Dim SelMat As New clsLoadLists.MaterialListDef
                SelMat = CType(foundMat.Tag, clsLoadLists.MaterialListDef)
                If SelMat.AllowEmployee Then
                    Cbb_Employee.Enabled = True
                Else
                    Cbb_Employee.Text = ""
                    Cbb_Employee.Enabled = False
                End If
                If CbTree_MatName.SelectedNode.Text.ToUpper.Contains("Freie Eingabe".ToUpper) Then
                    Tb_FreeText.Focus()
                End If

                Dim ml As New clsLoadLists.MaterialListDef
                ml = CType(CbTree_MatPositionNumber.SelectedNode.Tag, clsLoadLists.MaterialListDef)
                'DontCompute = True
                DoubleInput_Price.Value = Helper_Convert.ConvertToDouble(ml.preis, 0)
                Cb_Unit.Text = ml.einheit

            End If


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Cb_Unit_Leave(sender As Object, e As EventArgs) Handles Cb_Unit.Leave
        Cb_Unit.Text = Cb_Unit.Text.ToUpper
    End Sub

    Private Sub Tb_Description_TextChanged(sender As Object, e As EventArgs) Handles Tb_Description.TextChanged
        Call CheckChanged()
    End Sub
    Private Sub DoubleInput_Price_ValueChanged(sender As Object, e As EventArgs) Handles DoubleInput_Price.ValueChanged
        Call CheckChanged()
    End Sub
    Private Sub Cb_Unit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cb_Unit.SelectedIndexChanged
        If Cb_Unit.Text.ToUpper <> "STD" Then
            DateTimeInput_DateFrom.CustomFormat = "dd.MM.yyyy"
            DateTimeInput_DateTo.CustomFormat = "dd.MM.yyyy"
        Else
            DateTimeInput_DateFrom.CustomFormat = "dd.MM.yyyy HH:mm"
            DateTimeInput_DateTo.CustomFormat = "dd.MM.yyyy HH:mm"
        End If
        Call CheckChanged(True)
    End Sub
    Private Sub DoubleInput_Quantity_ValueChanged(sender As Object, e As EventArgs) Handles DoubleInput_Quantity.ValueChanged
        Call CheckChanged()
    End Sub
    Private Sub Tb_Factor_TextChanged(sender As Object, e As EventArgs) Handles Tb_Factor.TextChanged
        Call CheckChanged()
    End Sub
    Private Sub Btn_ClearCbb_Employee_Click(sender As Object, e As EventArgs) Handles Btn_ClearCbb_Employee.Click
        'Cbb_Employee.Text = ""
        Cbb_Employee.ResetText()
        Cbb_Employee.SelectedItem = Nothing
    End Sub
    Private Sub Cbb_Employee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Employee.SelectedIndexChanged
        If Not CheckBooking() Then
            'MessageBox.Show("Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht.", "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Select Case MessageBoxEx.Show(Me, "Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht." & Environment.NewLine & "" & Environment.NewLine & "Buchung dennoch eintragen?", "Überbuchung", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                Case DialogResult.No
                    Cbb_Employee.SelectedIndex = -1
                    Cbb_Employee.Text = ""
                    Cbb_Employee.Focus()
            End Select
        End If
        Call CheckChanged()
    End Sub
    Private Sub DateTimeInput_DateFrom_Leave(sender As Object, e As EventArgs) Handles DateTimeInput_DateFrom.Leave
        If Not CheckBooking() Then
            'MessageBox.Show("Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht.", "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Select Case MessageBoxEx.Show(Me, "Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht." & Environment.NewLine & "" & Environment.NewLine & "Buchung dennoch eintragen?", "Überbuchung", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                Case DialogResult.No
                    DateTimeInput_DateFrom.Text = ""
                    DateTimeInput_DateFrom.Focus()
            End Select
        End If
        Call CheckChanged()
    End Sub
    Private Sub DateTimeInput_DateTo_Leave(sender As Object, e As EventArgs) Handles DateTimeInput_DateTo.Leave
        If Not CheckBooking() Then
            'MessageBox.Show("Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht.", "Überbuchung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Select Case MessageBoxEx.Show(Me, "Dieser Mitarbeiter ist für den eingegebene Zeitraum schon gebucht." & Environment.NewLine & "" & Environment.NewLine & "Buchung dennoch eintragen?", "Überbuchung", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                Case DialogResult.Yes
                Case DialogResult.No
                    DateTimeInput_DateTo.Text = ""
                    DateTimeInput_DateTo.Focus()
            End Select
        End If
        Call CheckChanged()
    End Sub
    Private Function CheckBooking() As Boolean

        Dim ReturnVal As Boolean = True 'Frei
        dim rb As boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CheckBookingMaterial", Helper.VarTypeEnu.Type_Boolean))
        If StillLoading OrElse Cbb_Employee.Text = "" OrElse Not rb Then
            Return ReturnVal
            Exit Function
        End If
        Dim DateFrom As Date = DateTimeInput_DateFrom.Value
        Dim DateTo As Date = DateTimeInput_DateTo.Value
        Dim employee As String = Cbb_Employee.Text
        Dim cbi As New ComboItem
        cbi = CType(Cbb_Employee.SelectedItem, ComboItem)
        Dim employee_data As clsLoadLists.PersonalData = CType(cbi.Tag, clsLoadLists.PersonalData)
        Dim employee_id As Integer = employee_data.id
        Dim query As String = ""
        Try
            Using femcb1p As New clsDBconnect
                If femcb1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                    query = query & "("
                    query = query & "(CAST(?DateFrom? AS DATE) > `DateFrom` AND CAST(?DateFrom? AS DATE) < `DateTo`) OR "
                    query = query & "(CAST(?DateTo? AS DATE) > `DateFrom` AND CAST(?DateTo? AS DATE) < `DateTo`)"
                    query = query & ") AND "
                    query = query & "`employee_id` LIKE ?employee_id? "
                    query = query & ";"
                    femcb1p.cmd.CommandText = query
                    femcb1p.cmd.Parameters.Clear()
                    femcb1p.cmd.Parameters.AddWithValue("?DateFrom?", Format(DateFrom, "yyyy-MM-dd HH:mm") & ":00")
                    femcb1p.cmd.Parameters.AddWithValue("?DateTo?", Format(DateTo, "yyyy-MM-dd HH:mm") & ":00")
                    femcb1p.cmd.Parameters.AddWithValue("?employee_id?", employee_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(femcb1p))
                    Using reader_femcb1p As MySqlDataReader = femcb1p.cmd.ExecuteReader
                        While reader_femcb1p.Read()
                            Application.DoEvents()
                            ReturnVal = False
                        End While
                    End Using
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ReturnVal
    End Function
    Private Sub CheckChanged(Optional ByVal DoAlways As Boolean = False)
        Try
            If Not StillLoading Then
                _isChanged = True
                Dim errors As Integer = 0
                If DateTimeInput_DateFrom.Text = "" Then
                    Highlighter1.SetHighlightColor(DateTimeInput_DateFrom, eHighlightColor.Red)
                    LabelX2.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(DateTimeInput_DateFrom, eHighlightColor.None)
                    LabelX2.ForeColor = Color.Black
                End If

                If DateTimeInput_DateTo.Text = "" Then
                    Highlighter1.SetHighlightColor(DateTimeInput_DateTo, eHighlightColor.Red)
                    LabelX4.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(DateTimeInput_DateTo, eHighlightColor.None)
                    LabelX4.ForeColor = Color.Black
                End If

                If IsNothing(CbTree_MatName.SelectedNode) Then
                    Highlighter1.SetHighlightColor(CbTree_MatName, eHighlightColor.Red)
                    LabelX6.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(CbTree_MatName, eHighlightColor.None)
                    LabelX6.ForeColor = Color.Black
                End If

                If IsNothing(CbTree_MatPositionNumber.SelectedNode) Then
                    Highlighter1.SetHighlightColor(CbTree_MatPositionNumber, eHighlightColor.Red)
                    LabelX1.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(CbTree_MatPositionNumber, eHighlightColor.None)
                    LabelX1.ForeColor = Color.Black
                End If

                If DoubleInput_Price.Value <= 0 Then
                    Highlighter1.SetHighlightColor(DoubleInput_Price, eHighlightColor.Red)
                    LabelX3.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(DoubleInput_Price, eHighlightColor.None)
                    LabelX3.ForeColor = Color.Black
                End If

                If DoubleInput_Quantity.Value <= 0 Then
                    Highlighter1.SetHighlightColor(DoubleInput_Quantity, eHighlightColor.Red)
                    LabelX10.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(DoubleInput_Quantity, eHighlightColor.None)
                    LabelX10.ForeColor = Color.Black
                End If

                If Cb_Unit.Text = "" Then
                    Highlighter1.SetHighlightColor(Cb_Unit, eHighlightColor.Red)
                    LabelX5.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(Cb_Unit, eHighlightColor.None)
                    LabelX5.ForeColor = Color.Black
                End If

                If Tb_Factor.Text = "" Then
                    Highlighter1.SetHighlightColor(Tb_Factor, eHighlightColor.Red)
                    LabelX8.ForeColor = Color.Red
                    errors += 1
                Else
                    Highlighter1.SetHighlightColor(Tb_Factor, eHighlightColor.None)
                    LabelX8.ForeColor = Color.Black
                End If

                If errors = 0 Then
                    Btn_SaveClose.Enabled = True
                Else
                    Btn_SaveClose.Enabled = False
                End If
            End If
            Call CheckChangedCalculate(DoAlways)


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CheckChangedCalculate(ByVal DoAlways As Boolean)
        Try
            _isChanged = True
            Dim dd As Double = DoubleInput_Quantity.Value
            If dd = 0 OrElse DoAlways Then
                If Cb_Unit.Text.ToUpper = "STD" Then
                    dd = Math.Abs(DateDiff(DateInterval.Minute, DateTimeInput_DateTo.Value, DateTimeInput_DateFrom.Value))
                    DoubleInput_Quantity.Value = Helper.FormatTimeDez(dd)
                ElseIf Cb_Unit.Text.ToUpper = "TAG" Then
                    If DateTimeInput_DateTo.Value >= DateTimeInput_DateFrom.Value Then
                        dd = Math.Abs(DateDiff(DateInterval.Day, DateTimeInput_DateTo.Value, DateTimeInput_DateFrom.Value)) + 1
                    End If
                    DoubleInput_Quantity.Value = dd
                ElseIf Cb_Unit.Text.ToUpper = "WCH" Then
                    dd = Math.Abs(DateDiff(DateInterval.Day, DateTimeInput_DateTo.Value, DateTimeInput_DateFrom.Value))
                    DoubleInput_Quantity.Value = dd / 7
                ElseIf Cb_Unit.Text.ToUpper = "MON" Then
                    dd = Math.Abs(DateDiff(DateInterval.Month, DateTimeInput_DateTo.Value, DateTimeInput_DateFrom.Value))
                    DoubleInput_Quantity.Value = dd
                End If
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

End Class