Imports System.Drawing
Imports System.Linq
Imports System.Threading

Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.DotNetBar.SuperGrid.Style
Imports DevComponents.Editors

Imports log4net
Imports log4net.Core

Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmAdminMaterial

    Private DistinctMaterialList As New List(Of clsLoadLists.MaterialListDef)
    Private DistinctGroupList As New List(Of clsLoadLists.MaterialListDef)
    Private NewColList As New List(Of GridCellDef)
    Private frmStartWait As New frmWait
    Private FormLoading As Boolean = False

    Friend Structure GridCellDef
        Friend AutoSizeMode As ColumnAutoSizeMode
        Friend HeaderText As String
        Friend Name As String
        Friend EditorType As String
    End Structure

    Structure SaveMaterialDef
        Public beschreibung1 As String
        Public beschreibung2 As String
        Public comment As String
        Public einheit As String
        Public preis As Double
        Public availability As Boolean
        Public AllowEmployee As Boolean
        Public faktor01 As Double
        Public customer_id As Integer
        Public sku_intern As String
        Public sku_extern As String
        Public uniqueval As String

        Public parentgroup As String
        Public gruppe As String
        Public group_id As Integer
        Public bezeichnung As String
        Public grsort As Integer
        Public sort As Integer
        Public fixed As Integer
    End Structure


#Region "Properties"
    Private _adm_material As New List(Of clsLoadLists.MaterialListDef)
    Public Property Adm_Material() As List(Of clsLoadLists.MaterialListDef)
        Get
            Return _adm_material
        End Get
        Set(ByVal value As List(Of clsLoadLists.MaterialListDef))
            _adm_material = value
        End Set
    End Property
    Private _adm_customerList As New List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
    Public Property Adm_customerList() As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData)
        Get
            Return _adm_customerList
        End Get
        Set(ByVal value As List(Of TimeShare_SearchOrders.SearchOrders.CustomerData))
            _adm_customerList = value

            Cbb_CustomerList.BeginUpdate()
            Cbb_CustomerList.Items.Clear()
            Dim cbi1 As New ComboItem
            Dim cbi As New ComboItem
            cbi1.Tag = Nothing
            cbi1.Text = "alle Kunden"
            Cbb_CustomerList.Items.Add(cbi1)
            For Each customer As TimeShare_SearchOrders.SearchOrders.CustomerData In _adm_customerList
                If Not String.IsNullOrWhiteSpace(customer.display_name) Then
                    cbi = New ComboItem
                    cbi.Tag = customer
                    cbi.Text = customer.display_name
                    Cbb_CustomerList.Items.Add(cbi)
                End If
            Next
            Cbb_CustomerList.EndUpdate()
            Cbb_CustomerList.Text = "alle Kunden"
        End Set
    End Property
    Private _adm_materialGroupList As List(Of clsLoadLists.MaterialGroupListDef)
    Public Property Adm_MaterialGroupList() As List(Of clsLoadLists.MaterialGroupListDef)
        Get
            Return _adm_materialGroupList
        End Get
        Set(ByVal value As List(Of clsLoadLists.MaterialGroupListDef))
            _adm_materialGroupList = value
        End Set
    End Property

#End Region

    Private Sub frmAdminMaterial_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            FormLoading = True
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)
            NewColList = NewPanelAddColumns()

            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))

            ProgressBarItem1.Value = 0
            ProgressBarItem1.Text = ""
            ProgressBarItem2.Value = 0
            ProgressBarItem2.Text = ""
            LblI_InfoText.Text = ""
            Sgc_Material.PrimaryGrid.Rows.Clear()

            Me.Show()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        FormLoading = False
    End Sub
    Private Sub frmAdminMaterial_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        Try

            Call LoadMaterialLists()

            Lbl_Check.Visible = False
            SwBtn_SelectPriceChangeArt.Value = False
            Cbb_CustomerList.Text = "alle Kunden"
            DblInp_ChangeAmount.Value = 0
            DblInp_ChangeAmount.DisplayFormat = "0.00"
            DblInp_ChangeAmount.MinValue = -100
            DblInp_ChangeAmount.MaxValue = 100
            Btn_ChangePrices.Enabled = False
            PictureBox1.Visible = False

            HelperLocal.CloseWaitForm = True
            Me.Activate()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub frmAdminMaterial_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
            FormMain.Activate()
            Helper_Invoke.Invoke_ButtonItem_Enabled(FormMain.BtnI_ManageMaterial, True)
            Me.Dispose()

        End Using

    End Sub

    Private Sub Btn_close_Click(sender As Object, e As EventArgs) Handles Btn_close.Click
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue,MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Me.Close()
    End Sub
    Private Sub Btn_Save_Click(sender As Object, e As EventArgs) Handles Btn_Save.Click
        Dim Thread_SaveMaterialGroupList As Thread = New Thread(Sub() SaveMaterial())
        Thread_SaveMaterialGroupList.IsBackground = True
        Thread_SaveMaterialGroupList.Start()
        Do While Thread_SaveMaterialGroupList.IsAlive
            Application.DoEvents()
        Loop
    End Sub
    Private Sub Btn_SaveClose_Click(sender As Object, e As EventArgs) Handles Btn_SaveClose.Click
        Dim Thread_SaveMaterialGroupList As Thread = New Thread(Sub() SaveMaterial())
        Thread_SaveMaterialGroupList.IsBackground = True
        Thread_SaveMaterialGroupList.Start()
        Do While Thread_SaveMaterialGroupList.IsAlive
            Application.DoEvents()
        Loop
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue,MainProgram.clsMain.RegistryPath, Me, True, True, True, True)
        Me.Close()
    End Sub
    Private Sub SaveMaterial()
        Dim query_famsm1p As String = ""
        Dim query_famsm1p_str As String = ""
        Dim rc As Integer = 0
        Dim rgc As Integer = 0
        Dim QueryResultInteger As Integer = 0
        Try
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "Materialliste wird gespeichert")
            Call EnDisAbleControls(False)
            Helper_Invoke.Invoke_ProgressBarItem_ShowText(ProgressBarItem1, True)
            Helper_Invoke.Invoke_ProgressBarItem_ShowText(ProgressBarItem2, True)
            rgc = Sgc_Material.PrimaryGrid.Rows.Count
            Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem1, rgc)
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, rgc)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "noch " & rgc.ToString & " Gruppen zu schreiben")
            Using famsm1p As New clsDBconnect
                If famsm1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                        Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem2, rowGroup.Rows.Count)
                        rc = rowGroup.Rows.Count
                        Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem2, rc)
                        Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, rc)
                        Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "noch " & rc.ToString & " Zeilen zu schreiben")
                        For Each row As GridRow In rowGroup.Rows
                            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, rc)
                            If row.RowDirty Then
                                Dim MaterialLine As clsLoadLists.MaterialListDef = CType(row.Tag, clsLoadLists.MaterialListDef)

                                MaterialLine.bezeichnung = row.Cells("GCol_bezeichnung").Value.ToString
                                MaterialLine.beschreibung1 = row.Cells("GCol_beschreibung1").Value.ToString
                                MaterialLine.beschreibung2 = row.Cells("GCol_beschreibung2").Value.ToString
                                MaterialLine.comment = row.Cells("GCol_comment").Value.ToString
                                MaterialLine.einheit = row.Cells("GCol_einheit").Value.ToString
                                MaterialLine.availability = CBool(row.Cells("GCol_availability").Value)
                                MaterialLine.AllowEmployee = CBool(row.Cells("GCol_AllowEmployee").Value)

                                Dim OldValue As Double = CDbl(row.Cells(9).Value)
                                For Each panel As GridPanel In row.Rows
                                    Application.DoEvents()
                                    query_famsm1p = ""
                                    Dim smatList As New List(Of SaveMaterialDef)
                                    For Each subrow As GridRow In panel.Rows
                                        Application.DoEvents()
                                        Dim CustomerData As TimeShare_SearchOrders.SearchOrders.CustomerData = CType(subrow.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)
                                        Dim customer_id As Integer = CustomerData.customer_id
                                        Dim cid As String = customer_id.ToString.Trim
                                        Dim NewPrice As Double = CDbl(subrow.Cells(1).Value)
                                        Dim NewFactor As Double = CDbl(subrow.Cells(2).Value)
                                        Dim NewActive As Boolean = CBool(subrow.Cells(3).Value)
                                        Dim NewMaterialLine As clsLoadLists.MaterialListDef = MaterialLine
                                        NewMaterialLine.customer_id = customer_id
                                        NewMaterialLine.preis = NewPrice
                                        NewMaterialLine.faktor01 = NewFactor
                                        NewMaterialLine.availability = NewActive

                                        Dim SaveMaterial As New SaveMaterialDef
                                        SaveMaterial.bezeichnung = NewMaterialLine.bezeichnung
                                        SaveMaterial.beschreibung1 = NewMaterialLine.beschreibung1
                                        SaveMaterial.beschreibung2 = NewMaterialLine.beschreibung2
                                        SaveMaterial.comment = NewMaterialLine.comment
                                        SaveMaterial.einheit = NewMaterialLine.einheit
                                        SaveMaterial.preis = NewMaterialLine.preis
                                        SaveMaterial.availability = NewMaterialLine.availability
                                        SaveMaterial.AllowEmployee = NewMaterialLine.AllowEmployee
                                        SaveMaterial.faktor01 = NewMaterialLine.faktor01
                                        SaveMaterial.customer_id = NewMaterialLine.customer_id
                                        SaveMaterial.sku_intern = NewMaterialLine.sku_intern
                                        SaveMaterial.sku_extern = NewMaterialLine.sku_extern

                                        SaveMaterial.parentgroup = NewMaterialLine.parentgroup
                                        SaveMaterial.gruppe = NewMaterialLine.gruppe
                                        SaveMaterial.group_id = NewMaterialLine.group_id
                                        SaveMaterial.bezeichnung = NewMaterialLine.bezeichnung
                                        SaveMaterial.grsort = NewMaterialLine.grsort
                                        SaveMaterial.sort = NewMaterialLine.sort
                                        SaveMaterial.fixed = NewMaterialLine.fixed

                                        SaveMaterial.uniqueval = customer_id.ToString.Trim & SaveMaterial.sku_intern.Trim & SaveMaterial.sku_extern.Trim
                                        smatList.Add(SaveMaterial)

                                        query_famsm1p = query_famsm1p & "INSERT INTO `" & clsDBconnectLocal.db_table_prost_material & "` "
                                        query_famsm1p = query_famsm1p & "("
                                        query_famsm1p = query_famsm1p & "`id`,  "
                                        query_famsm1p = query_famsm1p & "`uniqueval`,  "
                                        query_famsm1p = query_famsm1p & "`customer_id`,  "
                                        query_famsm1p = query_famsm1p & "`sku_intern`,  "
                                        query_famsm1p = query_famsm1p & "`sku_extern`,  "
                                        query_famsm1p = query_famsm1p & "`parentgroup`,  "
                                        query_famsm1p = query_famsm1p & "`gruppe`,  "
                                        query_famsm1p = query_famsm1p & "`group_id`,  "
                                        query_famsm1p = query_famsm1p & "`bezeichnung`,  "
                                        query_famsm1p = query_famsm1p & "`beschreibung1`,  "
                                        query_famsm1p = query_famsm1p & "`beschreibung2`,  "
                                        query_famsm1p = query_famsm1p & "`comment`,  "
                                        query_famsm1p = query_famsm1p & "`einheit`,  "
                                        query_famsm1p = query_famsm1p & "`preis`,  "
                                        query_famsm1p = query_famsm1p & "`availability`,  "
                                        query_famsm1p = query_famsm1p & "`AllowEmployee`,  "
                                        query_famsm1p = query_famsm1p & "`grsort`,  "
                                        query_famsm1p = query_famsm1p & "`sort`,  "
                                        query_famsm1p = query_famsm1p & "`fixed`,  "
                                        query_famsm1p = query_famsm1p & "`staffelpreis`,  "
                                        query_famsm1p = query_famsm1p & "`faktor01`,  "
                                        query_famsm1p = query_famsm1p & "`faktor02`,  "
                                        query_famsm1p = query_famsm1p & "`faktor03`,  "
                                        query_famsm1p = query_famsm1p & "`faktor04`,  "
                                        query_famsm1p = query_famsm1p & "`faktor05`,  "
                                        query_famsm1p = query_famsm1p & "`faktor06`,  "
                                        query_famsm1p = query_famsm1p & "`faktor07`,  "
                                        query_famsm1p = query_famsm1p & "`faktor08`,  "
                                        query_famsm1p = query_famsm1p & "`faktor09`,  "
                                        query_famsm1p = query_famsm1p & "`faktor10`,  "
                                        query_famsm1p = query_famsm1p & "`faktor11`,  "
                                        query_famsm1p = query_famsm1p & "`faktor12`,  "
                                        query_famsm1p = query_famsm1p & "`faktor13`,  "
                                        query_famsm1p = query_famsm1p & "`faktor14`,  "
                                        query_famsm1p = query_famsm1p & "`faktor15`,  "
                                        query_famsm1p = query_famsm1p & "`faktor16`,  "
                                        query_famsm1p = query_famsm1p & "`faktor17`,  "
                                        query_famsm1p = query_famsm1p & "`faktor18`,  "
                                        query_famsm1p = query_famsm1p & "`faktor19`,  "
                                        query_famsm1p = query_famsm1p & "`faktor20`, "
                                        query_famsm1p = query_famsm1p & "`lastchanged` "
                                        query_famsm1p = query_famsm1p & ") VALUES ("
                                        query_famsm1p = query_famsm1p & "null, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_uniqueval?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_customer_id?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_sku_intern?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_sku_extern?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_parentgroup?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_gruppe?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_group_id?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_bezeichnung?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_beschreibung1?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_beschreibung2?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_comment?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_einheit?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_preis?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_availability?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_AllowEmployee?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_grsort?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_sort?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_fixed?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_staffelpreis?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor02?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor03?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor04?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor05?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor06?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor07?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor08?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor09?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor10?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor11?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor12?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor13?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor14?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor15?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor16?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor17?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor18?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor19?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_faktor20?, "
                                        query_famsm1p = query_famsm1p & "?" & cid & "_lastchanged? "
                                        query_famsm1p = query_famsm1p & ") ON DUPLICATE KEY UPDATE "
                                        query_famsm1p = query_famsm1p & "`bezeichnung` = ?" & cid & "_bezeichnung?, "
                                        query_famsm1p = query_famsm1p & "`beschreibung1` = ?" & cid & "_beschreibung1?, "
                                        query_famsm1p = query_famsm1p & "`beschreibung2` = ?" & cid & "_beschreibung2?, "
                                        query_famsm1p = query_famsm1p & "`comment` = ?" & cid & "_comment?, "
                                        query_famsm1p = query_famsm1p & "`einheit` = ?" & cid & "_einheit?, "
                                        query_famsm1p = query_famsm1p & "`preis` = ?" & cid & "_preis?, "
                                        query_famsm1p = query_famsm1p & "`availability` = ?" & cid & "_availability?, "
                                        query_famsm1p = query_famsm1p & "`AllowEmployee` = ?" & cid & "_AllowEmployee?, "
                                        query_famsm1p = query_famsm1p & "`staffelpreis` = ?" & cid & "_preis?, "
                                        query_famsm1p = query_famsm1p & "`faktor01` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor02` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor03` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor04` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor05` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor06` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor07` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor08` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor09` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor10` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor11` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor12` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor13` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor14` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor15` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor16` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor17` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor18` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor19` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`faktor20` = ?" & cid & "_faktor01?, "
                                        query_famsm1p = query_famsm1p & "`lastchanged` = ?" & cid & "_lastchanged? "
                                        query_famsm1p = query_famsm1p & ";"

                                    Next
                                    famsm1p.cmd.Parameters.Clear()
                                    For Each smat As SaveMaterialDef In smatList
                                        famsm1p.cmd.CommandText = query_famsm1p
                                        Dim cid1 As String = smat.customer_id.ToString.Trim

                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_uniqueval?", smat.uniqueval)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_customer_id?", smat.customer_id)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_sku_intern?", smat.sku_intern)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_sku_extern?", smat.sku_extern)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_parentgroup?", smat.parentgroup)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_gruppe?", smat.gruppe)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_group_id?", smat.group_id)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_bezeichnung?", smat.bezeichnung)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_beschreibung1?", smat.beschreibung1)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_beschreibung2?", smat.beschreibung2)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_comment?", smat.comment)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_einheit?", smat.einheit)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_preis?", smat.preis)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_availability?", smat.availability)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_AllowEmployee?", smat.AllowEmployee)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_grsort?", smat.grsort)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_sort?", smat.sort)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_fixed?", smat.fixed)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_staffelpreis?", smat.preis)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor01?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor02?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor03?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor04?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor05?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor06?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor07?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor08?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor09?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor10?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor11?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor12?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor13?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor14?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor15?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor16?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor17?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor18?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor19?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_faktor20?", smat.faktor01)
                                        famsm1p.cmd.Parameters.AddWithValue("?" & cid1 & "_lastchanged?", Now)

                                    Next
                                    'Debug.Print(clsHelperDB.ParameterQuery(famsm1p))
                                    query_famsm1p_str = clsHelperDB.ParameterQuery(famsm1p)
                                    QueryResultInteger=famsm1p.cmd.ExecuteNonQuery
                                    If QueryResultInteger > 0 Then
                                        row.RowDirty = False
                                    End If
                                Next

                            End If
                            rc -= 1
                            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, rc)
                            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "noch " & rc.ToString & " Zeilen zu schreiben")
                        Next
                        rgc -= 1
                        Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, rgc)
                        Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "noch " & rgc.ToString & " Gruppen zu schreiben")
                    Next
                End If
            End Using
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "")
            Helper_Invoke.Invoke_ProgressBarItem_ShowText(ProgressBarItem1, False)
            Helper_Invoke.Invoke_ProgressBarItem_ShowText(ProgressBarItem2, False)
            Call EnDisAbleControls(True)

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, query_famsm1p_str)
            If Helper.IsIDE() Then Stop
        End Try
        Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "")
    End Sub


#Region "Load Lists"
#End Region



    Private Function NewPanelAddColumns() As List(Of GridCellDef)
        Dim NewColList As New List(Of GridCellDef)
        Dim NewCol As New GridCellDef
        '
        'GridColumn40
        '
        NewCol.AutoSizeMode = ColumnAutoSizeMode.AllCells
        NewCol.HeaderText = "Kunde"
        NewCol.Name = "SGCol_customer_id"
        NewColList.Add(NewCol)
        '
        'GridColumn51
        '
        NewCol.AutoSizeMode = ColumnAutoSizeMode.AllCells
        NewCol.HeaderText = "Preis"
        NewCol.Name = "SGCol_preis"
        NewColList.Add(NewCol)
        '
        'GridColumn57
        '
        NewCol.AutoSizeMode = ColumnAutoSizeMode.AllCells
        NewCol.HeaderText = "Faktor"
        NewCol.Name = "SGCol_faktor01"
        NewColList.Add(NewCol)

        ''
        ''GridColumn58
        ''
        NewCol.AutoSizeMode = ColumnAutoSizeMode.AllCells
        NewCol.HeaderText = "Aktiv"
        NewCol.Name = "SGCol_active"
        NewCol.EditorType = "GridCheckBoxXEditControl"
        NewColList.Add(NewCol)

        Return NewColList
    End Function
    Private Sub SuperGridControl1_CellValueChanged(sender As Object, e As GridCellValueChangedEventArgs) Handles Sgc_Material.CellValueChanged
        If FormLoading Then
            Exit Sub
        End If
        Dim row As New GridRow
        Dim col As New GridColumn
        col = e.GridCell.GridColumn
        If col.Name = "GCol_preis" Then
            row = e.GridCell.GridRow
            For Each panel As GridPanel In row.Rows
                For Each subrow As GridRow In panel.Rows
                    subrow.Cells(1).Value = e.NewValue
                Next
            Next
        ElseIf col.Name = "GCol_availability" Then
            row = e.GridCell.GridRow
            For Each panel As GridPanel In row.Rows
                For Each subrow As GridRow In panel.Rows
                    subrow.Cells(3).Value = e.NewValue
                Next
            Next
        End If
    End Sub
    Private Sub SwitchButton1_ValueChanged(sender As Object, e As EventArgs) Handles SwBtn_SelectPriceChangeArt.ValueChanged
        Lbl_Check.Visible = False
        If SwBtn_SelectPriceChangeArt.Value Then
            Lbl_ChangeSign.Text = "€"
            DblInp_ChangeAmount.DisplayFormat = "0.00"
            DblInp_ChangeAmount.MinValue = -10000
            DblInp_ChangeAmount.MaxValue = 10000
        Else
            Lbl_ChangeSign.Text = "%"
            DblInp_ChangeAmount.DisplayFormat = "0.00"
            DblInp_ChangeAmount.MinValue = -100
            DblInp_ChangeAmount.MaxValue = 100
        End If
        Btn_ChangePrices.Text = "ausführen ( " & PictureBox1.Tag.ToString & " " & Math.Abs(DblInp_ChangeAmount.Value).ToString("0.00") & " " & Lbl_ChangeSign.Text & ")"
    End Sub
    Private Sub DblInp_ChangeAmount_ValueChanged(sender As Object, e As EventArgs) Handles DblInp_ChangeAmount.ValueChanged, DblInp_ChangeAmount.TextChanged
        Lbl_Check.Visible = False
        If DblInp_ChangeAmount.Value <> 0 Then
            Btn_ChangePrices.Enabled = True
            If DblInp_ChangeAmount.Value > 0 Then
                PictureBox1.Image = My.Resources.arrow_up_green_16
                PictureBox1.Visible = True
                PictureBox1.Tag = "+"
                Btn_ChangePrices.Text = "ausführen ( " & PictureBox1.Tag.ToString & " " & Math.Abs(DblInp_ChangeAmount.Value).ToString("0.00") & " " & Lbl_ChangeSign.Text & ")"
            ElseIf DblInp_ChangeAmount.Value < 0 Then
                PictureBox1.Image = My.Resources.arrow_down_red_16
                PictureBox1.Visible = True
                PictureBox1.Tag = "-"
                Btn_ChangePrices.Text = "ausführen ( " & PictureBox1.Tag.ToString & " " & Math.Abs(DblInp_ChangeAmount.Value).ToString("0.00") & " " & Lbl_ChangeSign.Text & ")"
            Else
                Btn_ChangePrices.Text = "ausführen"
            End If
        Else
            Btn_ChangePrices.Enabled = False
            PictureBox1.Image = Nothing
            PictureBox1.Visible = False
            Btn_ChangePrices.Text = "ausführen"
        End If

    End Sub
    Private Sub Cbb_CustomerList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_CustomerList.SelectedIndexChanged
        Lbl_Check.Visible = False
        If Cbb_CustomerList.Text <> "" Then
            Btn_ChangePrices.Enabled = True
        Else
            Btn_ChangePrices.Enabled = False
        End If
    End Sub
    Private Sub Btn_ChangePrices_Click(sender As Object, e As EventArgs) Handles Btn_ChangePrices.Click
        Try
            Call EnDisAbleControls(False)
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "Preise werden geändert")
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    Dim RowOneValue As Double = 0

                    For Each panel As GridPanel In row.Rows
                        For Each subrow As GridRow In panel.Rows
                            If Cbb_CustomerList.Text = "alle Kunden" OrElse Cbb_CustomerList.Text = subrow.Cells(0).Value.ToString Then
                                Dim OldValue As Double = CDbl(subrow.Cells(1).Value)
                                Dim NewValue As Double = 0
                                If SwBtn_SelectPriceChangeArt.Value Then
                                    NewValue = OldValue + DblInp_ChangeAmount.Value
                                Else
                                    NewValue = OldValue + OldValue / 100 * DblInp_ChangeAmount.Value
                                End If
                                subrow.Cells(1).Value = NewValue
                                If RowOneValue = 0 Then
                                    RowOneValue = NewValue
                                End If
                            End If
                        Next
                    Next

                    ' Dim OldValue_m As Double = CDbl(row.Cells("GCol_preis").Value)
                    ' Dim NewValue_m As Double = 0
                    ' If SwitchButton1.Value Then
                    '     NewValue_m = OldValue_m + DblInp_ChangeAmount.Value
                    ' Else
                    '     NewValue_m = OldValue_m + OldValue_m / 100 * DblInp_ChangeAmount.Value
                    ' End If
                    row.Cells("GCol_preis").Value = RowOneValue 'NewValue_m
                    row.RowDirty = True

                Next
            Next
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "")

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Call EnDisAbleControls(True)
    End Sub
    Private Sub Btn_InsertMissingPrices_Click(sender As Object, e As EventArgs) Handles Btn_InsertMissingPrices.Click
        Try
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "Fehlende Preise werden nachgetraqgen")
            Call EnDisAbleControls(False)
            Dim RowsCount As Integer = Sgc_Material.PrimaryGrid.Rows.Count
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    For Each panel As GridPanel In row.Rows
                        For Each subrow As GridRow In panel.Rows
                            RowsCount += 1
                        Next
                    Next
                Next
            Next
            ProgressBarItem1.Maximum = RowsCount
            Dim ActRowCount As Integer = 0
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    Dim OldValue As Double = CDbl(row.Cells(9).Value)
                    For Each panel As GridPanel In row.Rows
                        Application.DoEvents()
                        For Each subrow As GridRow In panel.Rows
                            ActRowCount += 1
                            ProgressBarItem1.Value = ActRowCount
                            ProgressBarItem1.Text = ActRowCount.ToString & " / " & RowsCount.ToString
                            If CDbl(subrow.Cells(1).Value) = 0 Then
                                subrow.Cells(1).Value = OldValue
                                subrow.Cells(3).Value = True
                            End If
                        Next
                    Next
                Next
            Next
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "")

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        ProgressBarItem1.Value = 0
        ProgressBarItem1.Text = ""
        Call EnDisAbleControls(True)
    End Sub
    Private Sub Btn_UseOverallMainPrice_Click(sender As Object, e As EventArgs) Handles Btn_UseOverallMainPrice.Click
        Try
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "Alle Preise werden auf den Hauptpreis gesetzt")
            Call EnDisAbleControls(False)
            Dim RowsCount As Integer = Sgc_Material.PrimaryGrid.Rows.Count
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    For Each panel As GridPanel In row.Rows
                        For Each subrow As GridRow In panel.Rows
                            RowsCount += 1
                        Next
                    Next
                Next
            Next
            ProgressBarItem1.Maximum = RowsCount
            Dim ActRowCount As Integer = 0
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    Dim OldValue As Double = CDbl(row.Cells(9).Value)
                    For Each panel As GridPanel In row.Rows
                        Application.DoEvents()
                        For Each subrow As GridRow In panel.Rows
                            ActRowCount += 1
                            ProgressBarItem1.Value = ActRowCount
                            ProgressBarItem1.Text = ActRowCount.ToString & " / " & RowsCount.ToString
                            If CDbl(subrow.Cells(1).Value) <> OldValue Then
                                subrow.Cells(1).Value = OldValue
                                subrow.Cells(3).Value = True
                            End If
                        Next
                    Next
                Next
            Next
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "")
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        ProgressBarItem1.Value = 0
        ProgressBarItem1.Text = ""
        Call EnDisAbleControls(True)
    End Sub
    Private Sub Btn_NewMaterial_Click(sender As Object, e As EventArgs) Handles Btn_NewMaterial.Click
        Using dlg_frmNewMaterial As New frmNewMaterial
            dlg_frmNewMaterial.Adm_MaterialGroupList = clsLoadLists.MaterialGroupList
            dlg_frmNewMaterial.Units = clsLoadLists.Units
            dlg_frmNewMaterial.Adm_customerList = Adm_customerList
            dlg_frmNewMaterial.ShowDialog(Me)
        End Using
        LblI_InfoText.Text = "Materialliste wird aktualisiert - bitte warten..."
        Call Btn_Refresh_Click(Nothing, Nothing)

    End Sub
    Private Sub EnDisAbleControls(ByVal state As Boolean)
        Helper_Invoke.Invoke_Control_Enabled(SwBtn_SelectPriceChangeArt, state)
        Helper_Invoke.Invoke_Control_Enabled(Cbb_CustomerList, state)
        Helper_Invoke.Invoke_Control_Enabled(DblInp_ChangeAmount, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_ChangePrices, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_Refresh, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_DeleteMaterial, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_NewMaterial, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_Save, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_SaveClose, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_close, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_UseOverallMainPrice, state)
        Helper_Invoke.Invoke_Control_Enabled(Btn_InsertMissingPrices, state)
        Helper_Invoke.Invoke_Control_Enabled(Sgc_Material, state)

    End Sub
    Private Sub Btn_Refresh_Click(sender As Object, e As EventArgs) Handles Btn_Refresh.Click
        Call LoadMaterialLists()
    End Sub
    Private Sub LoadMaterialLists()
        Try
            Call EnDisAbleControls(False)
            Helper_Invoke.Invoke_SuperGridControl_BeginDataUpdate(Sgc_Material)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_Material)
            Sgc_Material.PrimaryGrid.Rows.Clear()

            LblI_InfoText.Text = "Lade die Materialliste"

            Dim MaterialGroupLst As New List(Of clsLoadLists.MaterialGroupListDef)
            MaterialGroupLst = clsLoadLists.MaterialGroupList()
            Dim Thread_LoadMaterialGroupList As Thread = New Thread(Sub() clsLoadLists.LoadMaterialGroupList(MaterialGroupLst))
            Thread_LoadMaterialGroupList.IsBackground = True
            Thread_LoadMaterialGroupList.Start()
            Do While Thread_LoadMaterialGroupList.IsAlive
                Application.DoEvents()
            Loop
            Dim Thread_LoadMaterialList As Thread = New Thread(Sub() clsLoadLists.LoadMaterialList( clsLoadLists.MaterialGroupList))
            Thread_LoadMaterialList.IsBackground = True
            Thread_LoadMaterialList.Start()
            Do While Thread_LoadMaterialList.IsAlive
                Application.DoEvents()
            Loop
            'Dim Thread_LoadCustomerList As Thread = New Thread(Sub() clsLoadLists.CustomerList(True))
            'Thread_LoadCustomerList.IsBackground = True
            'Thread_LoadCustomerList.Start()
            'Do While Thread_LoadCustomerList.IsAlive
            '    Application.DoEvents()
            'Loop
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "")
            LblI_InfoText.Text = "Fülle Customer List"
            Adm_customerList = clsLoadLists.CustomerList(True)
            LblI_InfoText.Text = "Übertrage Materialliste"
            Adm_Material = clsLoadLists.MaterialList

            LblI_InfoText.Text = "Starte Füllen des Gitters"

            LblI_InfoText.Text = "FillMasterGrid"
            '? Fülle das Grid
            Dim Thread_FillMasterGrid As Thread = New Thread(Sub() FillMasterGrid())
            Thread_FillMasterGrid.IsBackground = True
            Thread_FillMasterGrid.Start()
            Do While Thread_FillMasterGrid.IsAlive
                Application.DoEvents()
            Loop

            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_Material)
            Helper_Invoke.Invoke_SuperGridControl_EndDataUpdate(Sgc_Material)
            Helper.wait(500)
            Helper_Invoke.Invoke_SuperGridControl_SetGroup(Sgc_Material, "GCol_parentgroup")
            Helper.wait(500)
            Helper_Invoke.Invoke_SuperGridControl_BeginDataUpdate(Sgc_Material)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_Material)
            '? Gruppiere die Zeilen
            Dim Thread_DoGrouping As Thread = New Thread(Sub() DoGrouping())
            Thread_DoGrouping.IsBackground = True
            Thread_DoGrouping.Start()
            Do While Thread_DoGrouping.IsAlive
                Application.DoEvents()
            Loop

            LblI_InfoText.Text = "Schliesse den Ladevorgang ab..."
            Dim gg As GridGroup = CType(Sgc_Material.PrimaryGrid.Rows(0), GridGroup)
            Dim row1 As GridRow = CType(gg.Rows(0), GridRow)
            'Dim row1 As GridRow = CType(Sgc_Material.PrimaryGrid.Rows(0), GridRow)
            row1.ScrollToTop()
            row1.IsSelected = True
            Sgc_Material.PrimaryGrid.SetSelectedRows(0, 1, True)
            Sgc_Material.PrimaryGrid.SetActiveRow(row1)
            Sgc_Material.Focus()

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        'LblI_InfoText.Text = "End Grid Update"
        Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_Material)
        Helper_Invoke.Invoke_SuperGridControl_EndDataUpdate(Sgc_Material)
        LblI_InfoText.Text = "Aktiviere die Steuerelemente"
        Call EnDisAbleControls(True)
        LblI_InfoText.Text = ""

    End Sub
    Private Sub FillMasterGrid()
        Dim c As Integer = 0
        Dim NewRow As New GridRow
        Dim BackColor1 As New Color
        Dim BackColor2 As New Color
        Dim total As Integer = 0

        Try
            DistinctMaterialList = Adm_Material.GroupBy(Function(x) x.sku_extern).Select(Function(x) x.First).ToList
            total = DistinctMaterialList.Count
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_Material)
            Helper_Invoke.Invoke_ProgressBarItem_Minimum(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem1, total)
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")

            For Each Material As clsLoadLists.MaterialListDef In DistinctMaterialList
                'Application.DoEvents()
                NewRow = New GridRow
                BackColor1 = New Color
                BackColor2 = New Color
                BackColor2 = Material.MaterialGroup_color
                BackColor1 = Color.White
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.gruppe, True, clsLoadLists.Groups, BackColor1, BackColor2, 90, True, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.sku_intern, "", False, Color.Black, BackColor1, BackColor2,,,,, True, False,, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.sku_extern, "", False, Color.Black, BackColor1, BackColor2,,,,, True, False,, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.parentgroup, "", False, Color.Black, BackColor1, BackColor2,,,, True, True, False, False, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.bezeichnung, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.beschreibung1, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.beschreibung2, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.comment, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.einheit, True, clsLoadLists.Units, BackColor1, BackColor2, 90, False, Style.Alignment.MiddleCenter)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.preis.ToString, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleRight, Helper_SgcAddCell.GVInputType.DoubleInput)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.availability, True, False, True)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.AllowEmployee, True, False, True)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.sort.ToString, "", False, Color.Black,,,,,,, True,, False, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.grsort.ToString, "", False, Color.Black,,,,,,, True,, False, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.fixed.ToString, "", False, Color.Black,,,,,,, True,, False, Style.Alignment.MiddleLeft)
                NewRow = Helper_SgcAddCell.addCell(NewRow, Material.id.ToString, "", False, Color.Black, BackColor1, BackColor2,,,,, True,, False, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.StringInput)
                NewRow.Expanded = False
                NewRow.Tag = Material
                Helper_Invoke.Invoke_SuperGridControl_Rows_Add(Sgc_Material, NewRow)
                c += 1
                Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, c)
                Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "Lade Material " & c.ToString & "/" & total.ToString & " Datensätze.")
            Next
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "Füge der Liste die Gruppen hinzu...")
            'Helper_Invoke.Invoke_SuperGridControl_SetGroup(Sgc_Material, "GCol_parentgroup")
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, total)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then
                Stop
            End If
        End Try

    End Sub
    Private Sub DoGrouping()
        Dim MatCount As Integer = 0

        Try
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                MatCount += rowGroup.Rows.Count
            Next

            LblI_InfoText.Text = "Fill Grid with groups"
            Helper_Invoke.Invoke_ProgressBarItem_Minimum(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem1, MatCount)
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")

            Dim c As Integer = -1
            For Each rowGroup As GridContainer In Sgc_Material.PrimaryGrid.Rows
                For Each row As GridRow In rowGroup.Rows
                    c += 1
                    LblI_InfoText.Text = row.Cells(3).Value.ToString & " Einlesen: " & row.Cells(4).Value.ToString
                    Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, c)
                    Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "Gruppiere Block " & c.ToString & "/" & MatCount.ToString)
                    Call FillSubGrid(row)
                    row.CollapseAll()
                Next
                rowGroup.CollapseAll()
            Next
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem1, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem1, "")
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "")
            LblI_InfoText.Text = ""

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub FillSubGrid(ByVal newrow As GridRow)
        Dim panel As New GridPanel()
        Dim col As New GridColumn()
        Dim sku_extern As String = CStr(newrow.Cells(2).Value)
        Dim sku_externList As New List(Of clsLoadLists.MaterialListDef)
        Dim Result As New clsLoadLists.MaterialListDef
        Dim AddRow As New GridRow
        Dim total As Integer = 0
        Dim count As Integer = 0

        Try
            sku_externList = Adm_Material.FindAll(Function(p1)
                                                      Return p1.sku_extern.ToUpper = sku_extern.ToUpper
                                                  End Function)
            newrow.Expanded = False
            panel.CheckBoxes = False
            panel.ShowCheckBox = False
            panel.ShowRowGridIndex = False
            panel.ShowTreeButtons = True
            panel.ShowTreeLines = True
            panel.KeyboardEditMode = KeyboardEditMode.EditOnEntry
            panel.MouseEditMode = MouseEditMode.SingleClick
            panel.MultiSelect = False
            panel.SortCycle = SortCycle.AscDescNone
            panel.RowHeaderWidth = 20
            panel.DefaultRowHeight = 0
            panel.ColumnHeader.RowHeight = 20
            panel.DefaultVisualStyles.CellStyles.Default.Alignment = Alignment.MiddleCenter
            panel.DefaultVisualStyles.ColumnHeaderStyles.Default.Alignment = Alignment.MiddleCenter

            total = NewColList.Count
            Helper_Invoke.Invoke_ProgressBarItem_Minimum(ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Maximum(ProgressBarItem2, total)
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "")

            For Each NewCol As GridCellDef In NewColList
                ' Application.DoEvents()
                col = New GridColumn()
                col.Name = NewCol.Name
                col.AutoSizeMode = NewCol.AutoSizeMode
                col.HeaderText = NewCol.HeaderText
                If NewCol.EditorType = "GridCheckBoxXEditControl" Then
                    col.EditorType = GetType(DevComponents.DotNetBar.SuperGrid.GridCheckBoxXEditControl)
                End If
                panel.Columns.Add(col)
                count += 1
                Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, count)
                Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "zur Gruppe hinzugefügt: " & count.ToString & "/" & total.ToString)

                'panel.CollapseAll()
            Next

            count = 0
            total = Adm_customerList.Count
            For Each customer As TimeShare_SearchOrders.SearchOrders.CustomerData In Adm_customerList
                Result = New clsLoadLists.MaterialListDef
                Result = sku_externList.Find(Function(p1)
                                                 Return p1.customer_id = customer.customer_id
                                             End Function)

                AddRow = New GridRow
                AddRow = Helper_SgcAddCell.addCell(AddRow, customer.display_name, customer.customer_id.ToString, True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                AddRow = Helper_SgcAddCell.addCell(AddRow, Result.preis.ToString, "", False, Color.Black,,,,,, True, True, False, True, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.DoubleInput)
                AddRow = Helper_SgcAddCell.addCell(AddRow, Result.faktor01.ToString, "", False, Color.Black,,,,,,, True, True, False, Style.Alignment.MiddleLeft, Helper_SgcAddCell.GVInputType.DoubleInput)
                AddRow = Helper_SgcAddCell.addCell(AddRow, Result.availability, True, False, True)
                AddRow.Tag = customer
                'AddRow.Expanded = False
                panel.Rows.Add(AddRow)
                count += 1
                Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, count)
                Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "Kunden hinzugefügt: " & count.ToString & "/" & total.ToString)
            Next
            newrow.Rows.Add(panel)
            newrow.Expanded = False
            Helper_Invoke.Invoke_ProgressBarItem_Value(ProgressBarItem2, 0)
            Helper_Invoke.Invoke_ProgressBarItem_Text(ProgressBarItem2, "")

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Private Sub Btn_DeleteMaterial_Click(sender As Object, e As EventArgs) Handles Btn_DeleteMaterial.Click
        Try
            Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "Ausgewähltes Material wird gelöscht")
            Call EnDisAbleControls(False)
            For Each row As GridRow In Sgc_Material.PrimaryGrid.SelectedRows
                Dim Material As New clsLoadLists.MaterialListDef
                Material = CType(row.Tag, clsLoadLists.MaterialListDef)
                Dim SkuExtern As String = Material.sku_extern
                Dim SkuIntern As String = Material.sku_intern
                Dim query_fambdmc1p As String = ""

                Select Case MessageBoxEx.Show(Me, "Der Datensatz" & Environment.NewLine & Environment.NewLine & "ext. Nummer: " & SkuExtern & Environment.NewLine & " int. Nummer: " & SkuIntern & Environment.NewLine & "Bezeichnung: " & Material.bezeichnung & Environment.NewLine & Environment.NewLine & "soll gelöscht werden." & Environment.NewLine & Environment.NewLine & "Dieser Vorgang kann nicht rückgängig gemacht werden!" & Environment.NewLine & Environment.NewLine & "Fortfahren?", "Material löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                    Case DialogResult.Yes
                        Using fambdmc1p As New clsDBconnect
                            If fambdmc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                                query_fambdmc1p = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_material & "` WHERE "
                                query_fambdmc1p = query_fambdmc1p & "`sku_extern` LIKE ?sku_extern? AND "
                                query_fambdmc1p = query_fambdmc1p & "`sku_intern` LIKE ?sku_intern? "
                                query_fambdmc1p = query_fambdmc1p & ";"
                                query_fambdmc1p = query_fambdmc1p & "DELETE FROM `" & clsDBconnectLocal.db_table_prost_material_def & "` WHERE "
                                query_fambdmc1p = query_fambdmc1p & "`sku_extern` LIKE ?sku_extern? AND "
                                query_fambdmc1p = query_fambdmc1p & "`sku_intern` LIKE ?sku_intern? "
                                query_fambdmc1p = query_fambdmc1p & ";"
                                fambdmc1p.cmd.CommandText = query_fambdmc1p
                                fambdmc1p.cmd.Parameters.Clear()
                                fambdmc1p.cmd.Parameters.AddWithValue("?sku_extern?", Material.sku_extern)
                                fambdmc1p.cmd.Parameters.AddWithValue("?sku_intern?", Material.sku_intern)
                                'Debug.Print(clsHelperDB.ParameterQuery(fambdmc1p))
                                fambdmc1p.cmd.ExecuteNonQuery
                            End If
                        End Using

                    Case DialogResult.No

                End Select

            Next
            Call Btn_Refresh_Click(Nothing, Nothing)
            Call EnDisAbleControls(True)

        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Helper_Invoke.Invoke_LabelItem_Text(LblI_InfoText, "")
    End Sub
End Class