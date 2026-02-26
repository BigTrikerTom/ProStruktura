Imports System.ComponentModel
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.Editors
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmNewMaterial
    'Private Declare Function ReleaseCapture Lib "user32" () As Integer
    'Private Declare Function SendMessage Lib "user32" Alias "SendMessageA" (ByVal hwnd As Integer, ByVal wMsg As Integer, ByVal wParam As Integer, ByRef lParam As Object) As Integer
    Private Const HTCAPTION As Short = 2
    Private Const WM_NCLBUTTONDOWN As Short = &HA1S
    Private Const WM_SYSCOMMAND As Short = &H112S

#Region "Properties"
    Private _adm_materialGroupList As List(Of clsLoadLists.MaterialGroupListDef)
    Public Property Adm_MaterialGroupList() As List(Of clsLoadLists.MaterialGroupListDef)
        Get
            Return _adm_materialGroupList
        End Get
        Set(ByVal value As List(Of clsLoadLists.MaterialGroupListDef))
            _adm_materialGroupList = value
            Cbb_Group.BeginUpdate()
            Cbb_Group.Items.Clear()
            For Each MatGroup As clsLoadLists.MaterialGroupListDef In _adm_materialGroupList
                Dim cbi As New ComboItem
                cbi.Tag = MatGroup
                cbi.Text = MatGroup.name
                Cbb_Group.Items.Add(cbi)
            Next
            Cbb_Group.EndUpdate()

        End Set
    End Property
    Private _units As List(Of ComboItem)
    Public Property Units() As List(Of ComboItem)
        Get
            Return _units
        End Get
        Set(ByVal value As List(Of ComboItem))
            _units = value
            Cbb_Units.BeginUpdate()
            Cbb_Units.Items.Clear()
            For Each Unit As ComboItem In _units
                Cbb_Units.Items.Add(Unit)
            Next
            Cbb_Units.EndUpdate()
        End Set
    End Property
    Private _adm_customerList As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
    Public Property Adm_customerList() As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Get
            Return _adm_customerList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData))
            _adm_customerList = value
        End Set
    End Property

#End Region

    Private Sub frmNewMaterial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, 637, 174)

        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))

    End Sub
    Private Sub frmNewMaterial_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub
    Private Sub frmNewMaterial_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        'ReleaseCapture()
        'SendMessage(Me.Handle.ToInt32, WM_NCLBUTTONDOWN, HTCAPTION, 0)

    End Sub
    Private Sub Tb_SkuExtern_TextChanged(sender As Object, e As EventArgs) Handles Tb_SkuExtern.TextChanged
        Dim skuExtern As String = Tb_SkuExtern.Text
        Dim skuIntern As String = Mid(skuExtern, 5)
        Tb_SkuIntern.Text = skuIntern
    End Sub
    Private Sub Btn_close_Click(sender As Object, e As EventArgs) Handles Btn_close.Click
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Me.Close()
    End Sub
    Private Sub Btn_SaveClose_Click(sender As Object, e As EventArgs) Handles Btn_SaveClose.Click
        Call SaveMaterial()
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Me.Close()
    End Sub
    Private Sub Tb_SkuExtern_ButtonClearClick(sender As Object, e As CancelEventArgs) Handles Tb_SkuExtern.ButtonClearClick
        Tb_SkuExtern.Text = ""
    End Sub
    Private Sub Tb_SkuIntern_ButtonClearClick(sender As Object, e As CancelEventArgs) Handles Tb_SkuIntern.ButtonClearClick
        Tb_SkuIntern.Text = ""
    End Sub
    Private Sub SaveMaterial()
        Dim query_fnmsm1p As String = ""

        Dim SaveMaterial As New frmAdminMaterial.SaveMaterialDef
        SaveMaterial.beschreibung1 = Tb_Beschreibung1.Text
        SaveMaterial.beschreibung2 = Tb_Beschreibung2.Text
        SaveMaterial.comment = Tb_Comment.Text
        SaveMaterial.einheit = Cbb_Units.Text
        SaveMaterial.preis = Di_Price.Value
        SaveMaterial.availability = SwBtn_Active.Value
        SaveMaterial.AllowEmployee = SwBtn_Employees.Value
        SaveMaterial.faktor01 = 0
        SaveMaterial.customer_id = 0
        SaveMaterial.sku_intern = Tb_SkuIntern.Text
        SaveMaterial.sku_extern = Tb_SkuExtern.Text
        SaveMaterial.uniqueval = SaveMaterial.sku_intern & SaveMaterial.sku_extern

        Dim group As New clsLoadLists.MaterialGroupListDef
        Dim cbi As New ComboItem
        cbi = CType(Cbb_Group.SelectedItem, ComboItem)
        group = CType(cbi.Tag, clsLoadLists.MaterialGroupListDef)

        SaveMaterial.parentgroup = group.name
        SaveMaterial.gruppe = group.name
        SaveMaterial.group_id = group.group_id
        SaveMaterial.bezeichnung = Tb_Bezeichnung.Text
        SaveMaterial.grsort = group.sort
        SaveMaterial.sort = 10
        SaveMaterial.fixed = 0

        Using fnmsm1p As New clsDBconnect
            If fnmsm1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then

                query_fnmsm1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_material_def & "` ("
                query_fnmsm1p = query_fnmsm1p & "`id`, "
                query_fnmsm1p = query_fnmsm1p & "`uniqueval`, "
                query_fnmsm1p = query_fnmsm1p & "`customer_id`, "
                query_fnmsm1p = query_fnmsm1p & "`sku_intern`, "
                query_fnmsm1p = query_fnmsm1p & "`sku_extern`, "
                query_fnmsm1p = query_fnmsm1p & "`parentgroup`, "
                query_fnmsm1p = query_fnmsm1p & "`gruppe`, "
                query_fnmsm1p = query_fnmsm1p & "`group_id`, "
                query_fnmsm1p = query_fnmsm1p & "`bezeichnung`, "
                query_fnmsm1p = query_fnmsm1p & "`beschreibung1`, "
                query_fnmsm1p = query_fnmsm1p & "`beschreibung2`, "
                query_fnmsm1p = query_fnmsm1p & "`comment`, "
                query_fnmsm1p = query_fnmsm1p & "`einheit`, "
                query_fnmsm1p = query_fnmsm1p & "`preis`, "
                query_fnmsm1p = query_fnmsm1p & "`availability`, "
                query_fnmsm1p = query_fnmsm1p & "`AllowEmployee`, "
                query_fnmsm1p = query_fnmsm1p & "`grsort`, "
                query_fnmsm1p = query_fnmsm1p & "`sort`, "
                query_fnmsm1p = query_fnmsm1p & "`fixed`, "
                query_fnmsm1p = query_fnmsm1p & "`staffelpreis`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor01`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor02`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor03`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor04`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor05`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor06`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor07`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor08`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor09`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor10`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor11`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor12`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor13`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor14`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor15`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor16`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor17`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor18`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor19`, "
                query_fnmsm1p = query_fnmsm1p & "`faktor20` "
                query_fnmsm1p = query_fnmsm1p & ") VALUES ("
                query_fnmsm1p = query_fnmsm1p & "null, "
                query_fnmsm1p = query_fnmsm1p & "?uniqueval?, "
                query_fnmsm1p = query_fnmsm1p & "?customer_id?, "
                query_fnmsm1p = query_fnmsm1p & "?sku_intern?, "
                query_fnmsm1p = query_fnmsm1p & "?sku_extern?, "
                query_fnmsm1p = query_fnmsm1p & "?parentgroup?, "
                query_fnmsm1p = query_fnmsm1p & "?gruppe?, "
                query_fnmsm1p = query_fnmsm1p & "?group_id?, "
                query_fnmsm1p = query_fnmsm1p & "?bezeichnung?, "
                query_fnmsm1p = query_fnmsm1p & "?beschreibung1?, "
                query_fnmsm1p = query_fnmsm1p & "?beschreibung2?, "
                query_fnmsm1p = query_fnmsm1p & "?comment?, "
                query_fnmsm1p = query_fnmsm1p & "?einheit?, "
                query_fnmsm1p = query_fnmsm1p & "?preis?, "
                query_fnmsm1p = query_fnmsm1p & "?availability?, "
                query_fnmsm1p = query_fnmsm1p & "?AllowEmployee?, "
                query_fnmsm1p = query_fnmsm1p & "?grsort?, "
                query_fnmsm1p = query_fnmsm1p & "?sort?, "
                query_fnmsm1p = query_fnmsm1p & "?fixed?, "
                query_fnmsm1p = query_fnmsm1p & "?staffelpreis?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "?faktor01? "
                query_fnmsm1p = query_fnmsm1p & ") ON DUPLICATE KEY UPDATE "
                query_fnmsm1p = query_fnmsm1p & "`uniqueval` = ?uniqueval?, "
                query_fnmsm1p = query_fnmsm1p & "`customer_id` = ?customer_id?, "
                query_fnmsm1p = query_fnmsm1p & "`sku_intern` = ?sku_intern?, "
                query_fnmsm1p = query_fnmsm1p & "`sku_extern` = ?sku_extern?, "
                query_fnmsm1p = query_fnmsm1p & "`parentgroup` = ?parentgroup?, "
                query_fnmsm1p = query_fnmsm1p & "`gruppe` = ?gruppe?, "
                query_fnmsm1p = query_fnmsm1p & "`group_id` = ?group_id?, "
                query_fnmsm1p = query_fnmsm1p & "`bezeichnung` = ?bezeichnung?, "
                query_fnmsm1p = query_fnmsm1p & "`beschreibung1` = ?beschreibung1?, "
                query_fnmsm1p = query_fnmsm1p & "`beschreibung2` = ?beschreibung2?, "
                query_fnmsm1p = query_fnmsm1p & "`comment` = ?comment?, "
                query_fnmsm1p = query_fnmsm1p & "`einheit` = ?einheit?, "
                query_fnmsm1p = query_fnmsm1p & "`preis` = ?preis?, "
                query_fnmsm1p = query_fnmsm1p & "`availability` = ?availability?, "
                query_fnmsm1p = query_fnmsm1p & "`AllowEmployee` = ?AllowEmployee?, "
                query_fnmsm1p = query_fnmsm1p & "`grsort` = ?grsort?, "
                query_fnmsm1p = query_fnmsm1p & "`sort` = ?sort?, "
                query_fnmsm1p = query_fnmsm1p & "`fixed` = ?fixed?, "
                query_fnmsm1p = query_fnmsm1p & "`staffelpreis` = ?staffelpreis?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor01` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor02` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor03` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor04` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor05` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor06` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor07` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor08` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor09` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor10` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor11` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor12` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor13` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor14` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor15` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor16` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor17` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor18` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor19` = ?faktor01?, "
                query_fnmsm1p = query_fnmsm1p & "`faktor20` = ?faktor01? "
                query_fnmsm1p = query_fnmsm1p & ";"

                fnmsm1p.cmd.Parameters.Clear()
                fnmsm1p.cmd.CommandText = query_fnmsm1p
                fnmsm1p.cmd.Parameters.AddWithValue("?uniqueval?", SaveMaterial.uniqueval)
                fnmsm1p.cmd.Parameters.AddWithValue("?customer_id?", SaveMaterial.customer_id)
                fnmsm1p.cmd.Parameters.AddWithValue("?sku_intern?", SaveMaterial.sku_intern)
                fnmsm1p.cmd.Parameters.AddWithValue("?sku_extern?", SaveMaterial.sku_extern)
                fnmsm1p.cmd.Parameters.AddWithValue("?parentgroup?", SaveMaterial.parentgroup)
                fnmsm1p.cmd.Parameters.AddWithValue("?gruppe?", SaveMaterial.gruppe)
                fnmsm1p.cmd.Parameters.AddWithValue("?group_id?", SaveMaterial.group_id)
                fnmsm1p.cmd.Parameters.AddWithValue("?bezeichnung?", SaveMaterial.bezeichnung)
                fnmsm1p.cmd.Parameters.AddWithValue("?beschreibung1?", SaveMaterial.beschreibung1)
                fnmsm1p.cmd.Parameters.AddWithValue("?beschreibung2?", SaveMaterial.beschreibung2)
                fnmsm1p.cmd.Parameters.AddWithValue("?comment?", SaveMaterial.comment)
                fnmsm1p.cmd.Parameters.AddWithValue("?einheit?", SaveMaterial.einheit)
                fnmsm1p.cmd.Parameters.AddWithValue("?preis?", SaveMaterial.preis)
                fnmsm1p.cmd.Parameters.AddWithValue("?availability?", SaveMaterial.availability)
                fnmsm1p.cmd.Parameters.AddWithValue("?AllowEmployee?", SaveMaterial.AllowEmployee)
                fnmsm1p.cmd.Parameters.AddWithValue("?grsort?", SaveMaterial.grsort)
                fnmsm1p.cmd.Parameters.AddWithValue("?sort?", SaveMaterial.sort)
                fnmsm1p.cmd.Parameters.AddWithValue("?fixed?", SaveMaterial.fixed)
                fnmsm1p.cmd.Parameters.AddWithValue("?staffelpreis?", SaveMaterial.preis)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor01?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor02?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor03?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor04?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor05?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor06?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor07?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor08?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor09?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor10?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor11?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor12?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor13?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor14?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor15?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor16?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor17?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor18?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor19?", SaveMaterial.faktor01)
                fnmsm1p.cmd.Parameters.AddWithValue("?faktor20?", SaveMaterial.faktor01)
                'Debug.Print(clsHelperDB.ParameterQuery(fnmsm1p))
                fnmsm1p.cmd.ExecuteNonQuery()

                For Each customer As TimeShare_SearchOrders.SearchOrders.CustomerData In Adm_customerList
                    SaveMaterial.customer_id = customer.customer_id
                    SaveMaterial.uniqueval = customer.customer_id.ToString.Trim & SaveMaterial.sku_intern.Trim & SaveMaterial.sku_extern.Trim

                    query_fnmsm1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_material & "` ("
                    query_fnmsm1p = query_fnmsm1p & "`id`, "
                    query_fnmsm1p = query_fnmsm1p & "`uniqueval`, "
                    query_fnmsm1p = query_fnmsm1p & "`customer_id`, "
                    query_fnmsm1p = query_fnmsm1p & "`sku_intern`, "
                    query_fnmsm1p = query_fnmsm1p & "`sku_extern`, "
                    query_fnmsm1p = query_fnmsm1p & "`parentgroup`, "
                    query_fnmsm1p = query_fnmsm1p & "`gruppe`, "
                    query_fnmsm1p = query_fnmsm1p & "`group_id`, "
                    query_fnmsm1p = query_fnmsm1p & "`bezeichnung`, "
                    query_fnmsm1p = query_fnmsm1p & "`beschreibung1`, "
                    query_fnmsm1p = query_fnmsm1p & "`beschreibung2`, "
                    query_fnmsm1p = query_fnmsm1p & "`comment`, "
                    query_fnmsm1p = query_fnmsm1p & "`einheit`, "
                    query_fnmsm1p = query_fnmsm1p & "`preis`, "
                    query_fnmsm1p = query_fnmsm1p & "`availability`, "
                    query_fnmsm1p = query_fnmsm1p & "`AllowEmployee`, "
                    query_fnmsm1p = query_fnmsm1p & "`grsort`, "
                    query_fnmsm1p = query_fnmsm1p & "`sort`, "
                    query_fnmsm1p = query_fnmsm1p & "`fixed`, "
                    query_fnmsm1p = query_fnmsm1p & "`staffelpreis`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor01`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor02`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor03`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor04`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor05`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor06`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor07`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor08`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor09`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor10`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor11`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor12`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor13`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor14`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor15`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor16`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor17`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor18`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor19`, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor20` "
                    query_fnmsm1p = query_fnmsm1p & ") VALUES ("
                    query_fnmsm1p = query_fnmsm1p & "null, "
                    query_fnmsm1p = query_fnmsm1p & "?uniqueval?, "
                    query_fnmsm1p = query_fnmsm1p & "?customer_id?, "
                    query_fnmsm1p = query_fnmsm1p & "?sku_intern?, "
                    query_fnmsm1p = query_fnmsm1p & "?sku_extern?, "
                    query_fnmsm1p = query_fnmsm1p & "?parentgroup?, "
                    query_fnmsm1p = query_fnmsm1p & "?gruppe?, "
                    query_fnmsm1p = query_fnmsm1p & "?group_id?, "
                    query_fnmsm1p = query_fnmsm1p & "?bezeichnung?, "
                    query_fnmsm1p = query_fnmsm1p & "?beschreibung1?, "
                    query_fnmsm1p = query_fnmsm1p & "?beschreibung2?, "
                    query_fnmsm1p = query_fnmsm1p & "?comment?, "
                    query_fnmsm1p = query_fnmsm1p & "?einheit?, "
                    query_fnmsm1p = query_fnmsm1p & "?preis?, "
                    query_fnmsm1p = query_fnmsm1p & "?availability?, "
                    query_fnmsm1p = query_fnmsm1p & "?AllowEmployee?, "
                    query_fnmsm1p = query_fnmsm1p & "?grsort?, "
                    query_fnmsm1p = query_fnmsm1p & "?sort?, "
                    query_fnmsm1p = query_fnmsm1p & "?fixed?, "
                    query_fnmsm1p = query_fnmsm1p & "?staffelpreis?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "?faktor01? "
                    query_fnmsm1p = query_fnmsm1p & ") ON DUPLICATE KEY UPDATE "
                    query_fnmsm1p = query_fnmsm1p & "`uniqueval` = ?uniqueval?, "
                    query_fnmsm1p = query_fnmsm1p & "`customer_id` = ?customer_id?, "
                    query_fnmsm1p = query_fnmsm1p & "`sku_intern` = ?sku_intern?, "
                    query_fnmsm1p = query_fnmsm1p & "`sku_extern` = ?sku_extern?, "
                    query_fnmsm1p = query_fnmsm1p & "`parentgroup` = ?parentgroup?, "
                    query_fnmsm1p = query_fnmsm1p & "`gruppe` = ?gruppe?, "
                    query_fnmsm1p = query_fnmsm1p & "`group_id` = ?group_id?, "
                    query_fnmsm1p = query_fnmsm1p & "`bezeichnung` = ?bezeichnung?, "
                    query_fnmsm1p = query_fnmsm1p & "`beschreibung1` = ?beschreibung1?, "
                    query_fnmsm1p = query_fnmsm1p & "`beschreibung2` = ?beschreibung2?, "
                    query_fnmsm1p = query_fnmsm1p & "`comment` = ?comment?, "
                    query_fnmsm1p = query_fnmsm1p & "`einheit` = ?einheit?, "
                    query_fnmsm1p = query_fnmsm1p & "`preis` = ?preis?, "
                    query_fnmsm1p = query_fnmsm1p & "`availability` = ?availability?, "
                    query_fnmsm1p = query_fnmsm1p & "`AllowEmployee` = ?AllowEmployee?, "
                    query_fnmsm1p = query_fnmsm1p & "`grsort` = ?grsort?, "
                    query_fnmsm1p = query_fnmsm1p & "`sort` = ?sort?, "
                    query_fnmsm1p = query_fnmsm1p & "`fixed` = ?fixed?, "
                    query_fnmsm1p = query_fnmsm1p & "`staffelpreis` = ?staffelpreis?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor01` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor02` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor03` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor04` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor05` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor06` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor07` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor08` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor09` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor10` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor11` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor12` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor13` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor14` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor15` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor16` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor17` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor18` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor19` = ?faktor01?, "
                    query_fnmsm1p = query_fnmsm1p & "`faktor20` = ?faktor01? "
                    query_fnmsm1p = query_fnmsm1p & ";"

                    fnmsm1p.cmd.Parameters.Clear()
                    fnmsm1p.cmd.CommandText = query_fnmsm1p
                    fnmsm1p.cmd.Parameters.AddWithValue("?uniqueval?", SaveMaterial.uniqueval)
                    fnmsm1p.cmd.Parameters.AddWithValue("?customer_id?", SaveMaterial.customer_id)
                    fnmsm1p.cmd.Parameters.AddWithValue("?sku_intern?", SaveMaterial.sku_intern)
                    fnmsm1p.cmd.Parameters.AddWithValue("?sku_extern?", SaveMaterial.sku_extern)
                    fnmsm1p.cmd.Parameters.AddWithValue("?parentgroup?", SaveMaterial.parentgroup)
                    fnmsm1p.cmd.Parameters.AddWithValue("?gruppe?", SaveMaterial.gruppe)
                    fnmsm1p.cmd.Parameters.AddWithValue("?group_id?", SaveMaterial.group_id)
                    fnmsm1p.cmd.Parameters.AddWithValue("?bezeichnung?", SaveMaterial.bezeichnung)
                    fnmsm1p.cmd.Parameters.AddWithValue("?beschreibung1?", SaveMaterial.beschreibung1)
                    fnmsm1p.cmd.Parameters.AddWithValue("?beschreibung2?", SaveMaterial.beschreibung2)
                    fnmsm1p.cmd.Parameters.AddWithValue("?comment?", SaveMaterial.comment)
                    fnmsm1p.cmd.Parameters.AddWithValue("?einheit?", SaveMaterial.einheit)
                    fnmsm1p.cmd.Parameters.AddWithValue("?preis?", SaveMaterial.preis)
                    fnmsm1p.cmd.Parameters.AddWithValue("?availability?", SaveMaterial.availability)
                    fnmsm1p.cmd.Parameters.AddWithValue("?AllowEmployee?", SaveMaterial.AllowEmployee)
                    fnmsm1p.cmd.Parameters.AddWithValue("?grsort?", SaveMaterial.grsort)
                    fnmsm1p.cmd.Parameters.AddWithValue("?sort?", SaveMaterial.sort)
                    fnmsm1p.cmd.Parameters.AddWithValue("?fixed?", SaveMaterial.fixed)
                    fnmsm1p.cmd.Parameters.AddWithValue("?staffelpreis?", SaveMaterial.preis)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor01?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor02?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor03?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor04?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor05?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor06?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor07?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor08?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor09?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor10?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor11?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor12?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor13?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor14?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor15?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor16?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor17?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor18?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor19?", SaveMaterial.faktor01)
                    fnmsm1p.cmd.Parameters.AddWithValue("?faktor20?", SaveMaterial.faktor01)
                    'Debug.Print(clsHelperDB.ParameterQuery(fnmsm1p))
                    fnmsm1p.cmd.ExecuteNonQuery()

                Next


            End If
        End Using

        Dim MaterialGroupLst As New List(Of clsLoadLists.MaterialGroupListDef)
        MaterialGroupLst = clsLoadLists.MaterialGroupList()
        Dim Thread_LoadMaterialGroupList As Thread = New Thread(Sub() clsLoadLists.LoadMaterialGroupList(MaterialGroupLst))
        Thread_LoadMaterialGroupList.IsBackground = True
        Thread_LoadMaterialGroupList.Start()
        Do While Thread_LoadMaterialGroupList.IsAlive
            Application.DoEvents()
        Loop
        Dim Thread_LoadMaterialList As Thread = New Thread(Sub() clsLoadLists.LoadMaterialList(clsLoadLists.MaterialGroupList))
        Thread_LoadMaterialList.IsBackground = True
        Thread_LoadMaterialList.Start()
        Do While Thread_LoadMaterialList.IsAlive
            Application.DoEvents()
        Loop
        Using FormAdminMaterial As New frmAdminMaterial
            Helper_Invoke.Invoke_ProgressBarItem_Value(FormAdminMaterial.ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(FormAdminMaterial.ProgressBarItem1, "")
            Helper_Invoke.Invoke_ProgressBarItem_Value(FormAdminMaterial.ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(FormAdminMaterial.ProgressBarItem2, "")
        End Using



    End Sub
End Class