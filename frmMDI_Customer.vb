Imports System.Drawing
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.SuperGrid
Imports DevComponents.DotNetBar.Validator
Imports DevComponents.Editors
Imports log4net.Core
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmMDI_Customer
    Private CreatingNewCustomer As Boolean = False

    Structure ComboBoxListToFillDef
        Friend ComboBoxListe As List(Of ComboBoxEx)
        Friend TargetForm As Form
    End Structure

#Region "Properties"

#End Region

#Region "Form"
    Private Sub frmMDI_Customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using FormMain As New frmMain
            Me.Opacity = 0
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.WaitCursor)
            FormMain.RibbonPanel1.Enabled = False
            Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Me.WindowState = FormWindowState.Maximized
            ' ---------- Hintergund aller Labels setzen --------------------------------------------------
            Call Helper.SetCtrlBackground(Me, GetType(LabelX))
            Call Helper.SetCtrlBackground(Me, GetType(CheckBoxX))
            Me.Show()

        End Using


    End Sub
    Private Sub frmMDI_Customer_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Using FormMain As New frmMain
            Application.DoEvents()
            Call InitForm()
            FormMain.RibbonPanel1.Enabled = True
            Helper_Invoke.Invoke_Me_Cursor(formMain, Cursors.Default)
            If Cbb_SelectCustomer.Text = "" Then
                Call EnableCustomerFields(False)
                Stc_Customer.Enabled = False
            Else
                Call EnableCustomerFields(True)
                Stc_Customer.Enabled = True
            End If
            LabelX10.Text = "Kundenverwaltung"
            Btn_MainSaveCustomer.Enabled = False
            Btn_OrderSaveCustomer.Enabled = False
            Btn_OrderConfirmSaveCustomer.Enabled = False
            Btn_DldExportSaveCustomer.Enabled = False

            Me.Opacity = 1

            HelperLocal.CloseWaitForm = True
        End Using



    End Sub
    Private Sub InitForm()
        Using FormMain As New frmMain
            CircularProgress3.IsRunning = True
            CircularProgress3.Visible = True
            Call frmMain.WriteInfo(formMain.Lbl_Info, "Listen werden aufgebaut.")
            Call ClearCustomerFields(False, True)
            Call frmMain.WriteInfo(formMain.Lbl_Info, "")

            Call ClearCustomerFields(False, False)
            Btn_MaintainMaterialDB.Enabled = False
            Btn_DeleteCustomer.Enabled = False
            Btn_MainSaveCustomer.Enabled = False
            CircularProgress3.IsRunning = False
            CircularProgress3.Visible = False
        End Using
    End Sub
    Private Sub frmMDI_Customer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Using FormMain As New frmMain
            Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, False, True, True)
            Helper_Invoke.Invoke_ButtonItem_Enabled(formMain.BtnI_ManageCustomer, True)
        End Using



    End Sub

#End Region

    Private Sub ClearCustomerFields(Optional OnlyClearTags As Boolean = False, Optional ByVal IncludeComboBox As Boolean = True)
        'Helper_Invoke.Invoke_CircularProgress_IsRunning(CircularProgress3, True)
        'Helper_Invoke.Invoke_Control_Visible(CircularProgress3, True)
        If Not OnlyClearTags Then
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_CompanyName, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_Street, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_PostalCode, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_City, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_Phone, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_Mail, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_VendorId, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_CustomerId, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_DisplayName, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactName, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactPhone, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactMobilePhone, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactMail, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactOfficeHours, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Cust_ContactSubstitution, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientAddress, "")
            Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientAddress, "")
            Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientAddress, "")
            Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientName, "")
            Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientName, "")
            Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientName, "")
            Helper_Invoke.Invoke_Control_Text(TextBoxX27, "")
            Helper_Invoke.Invoke_Control_Text(TextBoxX29, "")
            Helper_Invoke.Invoke_IntegerInput_Value(IntIn_Cust_OrderPosNr, 0)

            Helper_Invoke.Invoke_Control_Text(Editor_Order, "")
            Helper_Invoke.Invoke_Control_Text(Editor_OrderConfirm, "")
            Helper_Invoke.Invoke_Control_Text(Editor_DldExport, "")
        End If

        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_CompanyName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_Street, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_PostalCode, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_City, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_Phone, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_Mail, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_VendorId, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_CustomerId, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_DisplayName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactPhone, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactMobilePhone, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactMail, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactOfficeHours, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Cust_ContactSubstitution, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Order_RecipientAddress, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_OrderConfirm_RecipientAddress, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_DldExport_RecipientAddress, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_Order_RecipientName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_OrderConfirm_RecipientName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Tb_DldExport_RecipientName, Nothing)
        Helper_Invoke.Invoke_Control_Tag(TextBoxX27, Nothing)
        Helper_Invoke.Invoke_Control_Tag(TextBoxX29, Nothing)
        Helper_Invoke.Invoke_Control_Tag(IntIn_Cust_OrderPosNr, Nothing)

        Helper_Invoke.Invoke_Control_Tag(Editor_Order, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Editor_OrderConfirm, Nothing)
        Helper_Invoke.Invoke_Control_Tag(Editor_DldExport, Nothing)

        If IncludeComboBox Then
            Dim ComboBoxListToFill As New ComboBoxListToFillDef
            Dim CbbL As New List(Of ComboBoxEx)
            CbbL.Add(Cbb_SelectCustomer)
            ComboBoxListToFill.TargetForm = Me
            ComboBoxListToFill.ComboBoxListe = CbbL

            Dim cbil_customer As New List(Of ComboItem)
            For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In clsLoadLists.CustomerList(True)
                Dim cbi As New ComboItem
                cbi.Text = Customer.display_name
                cbi.Tag = Customer
                cbil_customer.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectCustomer)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectCustomer, cbil_customer)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectCustomer)

            Dim cbil_Office As New List(Of ComboItem)
            For Each office As TimeShare_SearchOrders.SearchOrders.OfficeData In clsLoadLists.OfficeList
                Dim cbi As New ComboItem
                cbi.Text = office.name
                cbi.Tag = office
                cbil_Office.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_Cust_ResponsibleOffice)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Cust_ResponsibleOffice)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Cust_ResponsibleOffice, cbil_Office, True)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_Cust_ResponsibleOffice)

            Dim cbil_country As New List(Of ComboItem)
            For Each country As clsLoadLists.CountryListDef In clsLoadLists.CountryList
                Dim cbi As New ComboItem
                cbi.Text = country.name_de
                cbi.Tag = country
                cbil_country.Add(cbi)
            Next
            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_Cust_Country)
            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_Cust_Country)
            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_Cust_Country, cbil_country)
            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_Cust_Country)

        End If

        Helper_Invoke.Invoke_Highlighter_SetHighlightColor(Me, Highlighter1, Tb_Cust_CustomerId, eHighlightColor.None)
        Helper_Invoke.Invoke_Highlighter_SetHighlightColor(Me, Highlighter1, Tb_Cust_DisplayName, eHighlightColor.None)
        Helper_Invoke.Invoke_Highlighter_SetHighlightColor(Me, Highlighter1, Cbb_Cust_ResponsibleOffice, eHighlightColor.None)
        Helper_Invoke.Invoke_Highlighter_SetHighlightColor(Me, Highlighter1, Tb_Cust_CompanyName, eHighlightColor.None)

        'Helper_Invoke.Invoke_Control_Visible(CircularProgress3, False)
        'Helper_Invoke.Invoke_CircularProgress_IsRunning(CircularProgress3, False)
    End Sub

    Private Sub LoadCustomerData()
        Dim query_fmlcd1p As String = ""
        Dim Customer As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Dim CustomerSelect As New TimeShare_SearchOrders.SearchOrders.CustomerData
        Dim query_fmcbe6sic1p As String = ""
        Dim cbi As New ComboItem
        Dim ParamQuery As String = ""
        Dim total_ref As Integer = 0
        Dim total_akt As Integer = 0

        Try
            Stc_Customer.SelectedTab = CType(Stc_Customer.Tabs("Sti_CustomerData"), SuperTabItem)
            If Cbb_SelectCustomer.Text = "" Then
                Call EnableCustomerFields(False)
            Else
                CreatingNewCustomer = False
                Call ClearCustomerFields(False, False)
                cbi = CType(Cbb_SelectCustomer.SelectedItem, ComboItem)
                CustomerSelect = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.CustomerData)

                Using fmlcd1p As New clsDBconnect
                    If fmlcd1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmlcd1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                        query_fmlcd1p = query_fmlcd1p & "`customer_id` = ?customer_id? "
                        query_fmlcd1p = query_fmlcd1p & ";"
                        fmlcd1p.cmd.CommandText = query_fmlcd1p
                        fmlcd1p.cmd.Parameters.Clear()
                        fmlcd1p.cmd.Parameters.AddWithValue("?customer_id?", CustomerSelect.customer_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlcd1p))
                        Using reader_fmlcd1p As MySqlDataReader = fmlcd1p.cmd.ExecuteReader
                            While reader_fmlcd1p.Read()
                                Application.DoEvents()
                                Customer.id = Helper_Convert.ConvertToInteger(reader_fmlcd1p("id"), 0)
                                Customer.office_id = Helper_Convert.ConvertToInteger(reader_fmlcd1p("office_id"), 0)
                                Customer.customer_id = Helper_Convert.ConvertToInteger(reader_fmlcd1p("customer_id"), 0)
                                Customer.vendor_id = Helper_Convert.ConvertToString(reader_fmlcd1p("vendor_id"), False, "")
                                Customer.order_pos_nr = Helper_Convert.ConvertToInteger(reader_fmlcd1p("order_pos_nr"), 0)
                                Customer.display_name = Helper_Convert.ConvertToString(reader_fmlcd1p("display_name"), False, "")
                                Customer.firmenname = Helper_Convert.ConvertToString(reader_fmlcd1p("firmenname"), False, "")
                                Customer.strasse = Helper_Convert.ConvertToString(reader_fmlcd1p("strasse"), False, "")
                                Customer.plz = Helper_Convert.ConvertToString(reader_fmlcd1p("plz"), False, "")
                                Customer.ort = Helper_Convert.ConvertToString(reader_fmlcd1p("ort"), False, "")
                                Customer.land = Helper_Convert.ConvertToString(reader_fmlcd1p("Land"), False, "")
                                Customer.email = Helper_Convert.ConvertToString(reader_fmlcd1p("email"), False, "")
                                Customer.telefon = Helper_Convert.ConvertToString(reader_fmlcd1p("telefon"), False, "")
                                Customer.anspr_name = Helper_Convert.ConvertToString(reader_fmlcd1p("anspr_name"), False, "")
                                Customer.anspr_telefon = Helper_Convert.ConvertToString(reader_fmlcd1p("anspr_telefon"), False, "")
                                Customer.anspr_mobil = Helper_Convert.ConvertToString(reader_fmlcd1p("anspr_mobil"), False, "")
                                Customer.anspr_email = Helper_Convert.ConvertToString(reader_fmlcd1p("anspr_email"), False, "")
                                Customer.mail_orderaddress = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderaddress"), False, "")
                                Customer.mail_orderconfirmaddress = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderconfirmaddress"), False, "")
                                Customer.mail_dldaddress = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_dldaddress"), False, "")
                                Customer.mail_ordername = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_ordername"), False, "")
                                Customer.mail_orderconfirmname = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderconfirmname"), False, "")
                                Customer.mail_dldname = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_dldname"), False, "")
                                Customer.mail_freigabe = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_freigabe"), False, "")
                                Customer.mail_aufmass = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_aufmass"), False, "")
                                Customer.OpeningHours = Helper_Convert.ConvertToString(reader_fmlcd1p("OpeningHours"), False, "")
                                Customer.deputy = Helper_Convert.ConvertToString(reader_fmlcd1p("deputy"), False, "")
                                Customer.mail_order_subject = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_order_subject"), False, "")
                                Customer.mail_order_body_text = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_order_body_text"), False, "")
                                Customer.mail_order_body_html = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_order_body_html"), False, "")
                                Customer.mail_orderconfirm_subject = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderconfirm_subject"), False, "")
                                Customer.mail_orderconfirm_body_text = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderconfirm_body_text"), False, "")
                                Customer.mail_orderconfirm_body_html = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_orderconfirm_body_html"), False, "")
                                Customer.mail_dldexport_subject = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_dldexport_subject"), False, "")
                                Customer.mail_dldexport_body_text = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_dldexport_body_text"), False, "")
                                Customer.mail_dldexport_body_html = Helper_Convert.ConvertToString(reader_fmlcd1p("mail_dldexport_body_html"), False, "")

                            End While
                        End Using

                        Dim RefCustomer As Integer = CInt(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CustomerCopyFrom", Helper.VarTypeEnu.Type_Integer))
                        query_fmlcd1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_material & "` WHERE "
                        query_fmlcd1p = query_fmlcd1p & "`customer_id` like ?customer_id? "
                        query_fmlcd1p = query_fmlcd1p & ";"
                        fmlcd1p.cmd.CommandText = query_fmlcd1p
                        fmlcd1p.cmd.Parameters.Clear()
                        fmlcd1p.cmd.Parameters.AddWithValue("?customer_id?", RefCustomer)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlcd1p))
                        ParamQuery = clsHelperDB.ParameterQuery(fmlcd1p)
                        total_ref = Helper_Convert.ConvertToInteger(fmlcd1p.cmd.ExecuteScalar, 0)

                        query_fmlcd1p = "SELECT count(*) as total FROM `" & clsDBconnectLocal.db_table_prost_material & "` WHERE "
                        query_fmlcd1p = query_fmlcd1p & "`customer_id` like ?customer_id? "
                        query_fmlcd1p = query_fmlcd1p & ";"
                        fmlcd1p.cmd.CommandText = query_fmlcd1p
                        fmlcd1p.cmd.Parameters.Clear()
                        fmlcd1p.cmd.Parameters.AddWithValue("?customer_id?", Customer.customer_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmlcd1p))
                        ParamQuery = clsHelperDB.ParameterQuery(fmlcd1p)
                        total_akt = Helper_Convert.ConvertToInteger(fmlcd1p.cmd.ExecuteScalar, 0)

                        If total_ref > 0 AndAlso total_akt < total_ref Then
                            Call CreateNewCustomerMaterial(Customer.customer_id.ToString, Customer.display_name)
                        End If
                    End If
                End Using

                Tb_Cust_CompanyName.Text = Customer.firmenname
                LabelX36.Tag = Customer.id
                Tb_Cust_Street.Text = Customer.strasse
                Tb_Cust_PostalCode.Text = Customer.plz
                Tb_Cust_City.Text = Customer.ort
                Cbb_Cust_Country.Text = Customer.land
                Tb_Cust_Phone.Text = Customer.telefon
                Tb_Cust_Mail.Text = Customer.email
                Dim Result As New TimeShare_SearchOrders.SearchOrders.OfficeData
                Result = clsLoadLists.OfficeList.Find(Function(p1)
                                                          Return p1.office_id = Customer.office_id
                                                      End Function)

                Cbb_Cust_ResponsibleOffice.Text = Result.name
                Cbb_Cust_ResponsibleOffice.Tag = Customer
                Tb_Cust_VendorId.Text = Customer.vendor_id
                Tb_Cust_CustomerId.Text = Customer.customer_id.ToString
                Tb_Cust_DisplayName.Text = Customer.display_name
                Tb_Cust_ContactName.Text = Customer.anspr_name
                Tb_Cust_ContactPhone.Text = Customer.anspr_telefon
                Tb_Cust_ContactMobilePhone.Text = Customer.anspr_mobil
                Tb_Cust_ContactMail.Text = Customer.anspr_email
                Tb_Cust_ContactOfficeHours.Text = Customer.OpeningHours
                Tb_Cust_ContactSubstitution.Text = Customer.deputy
                Tb_Order_RecipientAddress.Text = Customer.mail_orderaddress
                Tb_OrderConfirm_RecipientAddress.Text = Customer.mail_orderconfirmaddress
                Tb_DldExport_RecipientAddress.Text = Customer.mail_dldaddress

                Tb_Order_RecipientName.Text = Customer.mail_ordername
                Tb_OrderConfirm_RecipientName.Text = Customer.mail_orderconfirmname
                Tb_DldExport_RecipientName.Text = Customer.mail_dldname

                TextBoxX27.Text = Customer.mail_freigabe
                TextBoxX29.Text = Customer.mail_aufmass
                IntIn_Cust_OrderPosNr.Value = Customer.order_pos_nr

                Tb_OrderSubject.Text = Customer.mail_order_subject
                Call HelperLocal.HtmlEditorText(Editor_Order,
                                               Customer.mail_order_body_html,
                                               Customer.mail_order_body_text)

                Tb_OrderConfirmSubject.Text = Customer.mail_orderconfirm_subject
                Call HelperLocal.HtmlEditorText(Editor_OrderConfirm,
                                               Customer.mail_orderconfirm_body_html,
                                               Customer.mail_orderconfirm_body_text)

                Tb_DldExportSubject.Text = Customer.mail_dldexport_subject
                Call HelperLocal.HtmlEditorText(Editor_DldExport,
                                               Customer.mail_dldexport_body_html,
                                               Customer.mail_dldexport_body_text)

                Call EnableCustomerFields(True)
                Tb_Cust_CustomerId.ReadOnly = True

            End If

            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_BeginUpdate(Sgc_DldExportMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_Rows_Clear(Sgc_DldExportMailPlaceholder)
            For Each mp As clsLoadLists.MailPlaceholder In clsLoadLists.MailPlaceholderList
                Dim NewRowOrder As New GridRow
                NewRowOrder = Helper_SgcAddCell.addCell(NewRowOrder, mp.name, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowOrder = Helper_SgcAddCell.addCell(NewRowOrder, mp.placeholder, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowOrder.Tag = mp
                Dim NewRowOrderConfirm As New GridRow
                NewRowOrderConfirm = Helper_SgcAddCell.addCell(NewRowOrderConfirm, mp.name, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowOrderConfirm = Helper_SgcAddCell.addCell(NewRowOrderConfirm, mp.placeholder, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowOrderConfirm.Tag = mp
                Dim NewRowDldExport As New GridRow
                NewRowDldExport = Helper_SgcAddCell.addCell(NewRowDldExport, mp.name, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowDldExport = Helper_SgcAddCell.addCell(NewRowDldExport, mp.placeholder, "", True, Color.Black,,,,,,,,,, Style.Alignment.MiddleLeft)
                NewRowDldExport.Tag = mp

                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_OrderMailPlaceholder, NewRowOrder)
                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_OrderConfirmMailPlaceholder, NewRowOrderConfirm)
                Helper_Invoke.Invoke_SuperGridControl_PrimaryGrid_Rows_Add(Sgc_DldExportMailPlaceholder, NewRowDldExport)
            Next
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_OrderMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_OrderConfirmMailPlaceholder)
            Helper_Invoke.Invoke_SuperGridControl_EndUpdate(Sgc_DldExportMailPlaceholder)

            Btn_MaintainMaterialDB.Enabled = True
            Btn_DeleteCustomer.Enabled = True
            Btn_MainSaveCustomer.Enabled = False
            Call Helper_Logger.writelog(Level.Info, "Die Daten des Kunden " & Customer.display_name & " wurden zum Bearbeiten geladen.")
            Stc_Customer.Enabled = True

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub SaveCustomerData()
        Dim query_fmbx16c1p As String = ""
        Dim ParamQuery As String = ""
        Dim QueryResultInteger As Integer = 0

        Try
            SuperValidator1.Enabled = True
            Using fmbx16c1p As New clsDBconnect
                If fmbx16c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fmbx16c1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_customers & "` ("
                    query_fmbx16c1p = query_fmbx16c1p & "`id`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`office_id`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`customer_id`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`vendor_id`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`order_pos_nr`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`display_name`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`firmenname`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`strasse`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`plz`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`ort`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`land`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`email`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`telefon`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_name`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_telefon`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_mobil`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_email`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderaddress`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirmaddress`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldaddress`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_ordername`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirmname`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldname`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_freigabe`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_aufmass`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`OpeningHours`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`deputy`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_subject`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_body_text`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_body_html`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_subject`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_body_text`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_body_html`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_subject`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_body_text`, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_body_html` "
                    query_fmbx16c1p = query_fmbx16c1p & ") VALUES ( "
                    query_fmbx16c1p = query_fmbx16c1p & "null, "
                    query_fmbx16c1p = query_fmbx16c1p & "?office_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?customer_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?vendor_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?order_pos_nr?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?display_name?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?firmenname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?strasse?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?plz?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?ort?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?land?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?email?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?telefon?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?anspr_name?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?anspr_telefon?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?anspr_mobil?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?anspr_email?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderconfirmaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_dldaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_ordername?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderconfirmname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_dldname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_freigabe?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_aufmass?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?OpeningHours?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?deputy?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_order_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_order_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_order_body_html?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderconfirm_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderconfirm_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_orderconfirm_body_html?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_dldexport_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_dldexport_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "?mail_dldexport_body_html? "
                    query_fmbx16c1p = query_fmbx16c1p & ") ON DUPLICATE KEY UPDATE "
                    query_fmbx16c1p = query_fmbx16c1p & "`office_id` = ?office_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`customer_id` = ?customer_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`vendor_id` = ?vendor_id?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`order_pos_nr` = ?order_pos_nr?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`display_name` = ?display_name?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`firmenname` = ?firmenname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`strasse` = ?strasse?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`plz` = ?plz?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`ort` = ?ort?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`land` = ?land?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`email` = ?email?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`telefon` = ?telefon?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_name` = ?anspr_name?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_telefon` = ?anspr_telefon?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_mobil` = ?anspr_mobil?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`anspr_email` = ?anspr_email?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderaddress` = ?mail_orderaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirmaddress` = ?mail_orderconfirmaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldaddress` = ?mail_dldaddress?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_ordername` = ?mail_ordername?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirmname` = ?mail_orderconfirmname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldname` = ?mail_dldname?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_freigabe` = ?mail_freigabe?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_aufmass` = ?mail_aufmass?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`OpeningHours` = ?OpeningHours?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`deputy` = ?deputy?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_subject` = ?mail_order_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_body_text` = ?mail_order_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_order_body_html` = ?mail_order_body_html?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_subject` = ?mail_orderconfirm_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_body_text` = ?mail_orderconfirm_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_orderconfirm_body_html` = ?mail_orderconfirm_body_html?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_subject` = ?mail_dldexport_subject?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_body_text` = ?mail_dldexport_body_text?, "
                    query_fmbx16c1p = query_fmbx16c1p & "`mail_dldexport_body_html` = ?mail_dldexport_body_html? "
                    query_fmbx16c1p = query_fmbx16c1p & ";"


                  
                    fmbx16c1p.cmd.CommandText = query_fmbx16c1p
                    fmbx16c1p.cmd.Parameters.Clear()
                    Dim cbi As ComboItem = CType(Cbb_Cust_ResponsibleOffice.SelectedItem, ComboItem)
                    Dim Tag As TimeShare_SearchOrders.SearchOrders.OfficeData = CType(cbi.Tag, TimeShare_SearchOrders.SearchOrders.OfficeData)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?id?", CInt(LabelX36.Tag))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?office_id?", Tag.office_id)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?customer_id?", Tb_Cust_CustomerId.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?vendor_id?", Tb_Cust_VendorId.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?order_pos_nr?", IntIn_Cust_OrderPosNr.Value)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?display_name?", Tb_Cust_DisplayName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?firmenname?", Tb_Cust_CompanyName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?strasse?", Tb_Cust_Street.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?plz?", Tb_Cust_PostalCode.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?ort?", Tb_Cust_City.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?land?", Cbb_Cust_Country.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?telefon?", Tb_Cust_Phone.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?email?", Tb_Cust_Mail.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?anspr_name?", Tb_Cust_ContactName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?anspr_telefon?", Tb_Cust_ContactPhone.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?anspr_mobil?", Tb_Cust_ContactMobilePhone.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?anspr_email?", Tb_Cust_ContactMail.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderaddress?", Tb_Order_RecipientAddress.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderconfirmaddress?", Tb_OrderConfirm_RecipientAddress.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_dldaddress?", Tb_DldExport_RecipientAddress.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_ordername?", Tb_Order_RecipientName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderconfirmname?", Tb_OrderConfirm_RecipientName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_dldname?", Tb_DldExport_RecipientName.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_freigabe?", TextBoxX27.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_aufmass?", TextBoxX29.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?OpeningHours?", Tb_Cust_ContactOfficeHours.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?deputy?", Tb_Cust_ContactSubstitution.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_order_subject?", Tb_OrderSubject.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_order_body_text?", Helper_Convert.ConvertToString(Editor_Order.BodyText, False, ""))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_order_body_html?", Helper_Convert.ConvertToString(Editor_Order.BodyHtml, False, ""))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_subject?", Tb_OrderConfirmSubject.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_text?", Helper_Convert.ConvertToString(Editor_OrderConfirm.BodyText, False, ""))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_html?", Helper_Convert.ConvertToString(Editor_OrderConfirm.BodyHtml, False, ""))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_dldexport_subject?", Tb_DldExportSubject.Text)
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_text?", Helper_Convert.ConvertToString(Editor_DldExport.BodyText, False, ""))
                    fmbx16c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_html?", Helper_Convert.ConvertToString(Editor_DldExport.BodyHtml, False, ""))
                    'Debug.Print(clsHelperDB.ParameterQuery(fmbx16c1p))
                    ParamQuery = clsHelperDB.ParameterQuery(fmbx16c1p)
                    QueryResultInteger = fmbx16c1p.cmd.ExecuteNonQuery
                    If QueryResultInteger = 1 Then  '? Inserted
                        ' Neuen Kunden in Dropdown einfügen.
                        Dim CustomerName As String = Tb_Cust_CompanyName.Text
                        Call ClearCustomerFields(False, True)
                        Call EnableCustomerFields(False)
                        Dim cbil As New List(Of ComboItem)
                        For Each Customer As TimeShare_SearchOrders.SearchOrders.CustomerData In clsLoadLists.CustomerList(True)
                            Dim cbi1 As New ComboItem
                            cbi1.Text = Customer.display_name
                            cbi1.Tag = Customer
                            cbil.Add(cbi1)
                        Next
                        Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectCustomer)
                        Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectCustomer)
                        Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectCustomer, cbil)
                        Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectCustomer)

                        Call Helper_Logger.writelog(Level.Info, "Es wurde der neue Kunde " & Tb_Cust_DisplayName.Text & " angelegt.")

                        ' Materialeinträge erstellen
                        Dim NewCustomerFillMaterial As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMaterial", Helper.VarTypeEnu.Type_Boolean))
                        If NewCustomerFillMaterial Then
                            Call CreateNewCustomerMaterial(Tb_Cust_CustomerId.Text, Tb_Cust_DisplayName.Text)
                        End If

                    ElseIf QueryResultInteger = 2 Then  '? Updated
                        Call Helper_Logger.writelog(Level.Info, "Es wurde der Kunde " & Tb_Cust_DisplayName.Text & " aktualisiert.")
                        Dim NewCustomerFillMaterial As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMaterial", Helper.VarTypeEnu.Type_Boolean))
                        If NewCustomerFillMaterial Then
                            Call CreateNewCustomerMaterial(Tb_Cust_CustomerId.Text, Tb_Cust_DisplayName.Text)
                        End If
                    Else
                        Call Helper_Logger.writelog(Level.Error, "Das Anlegen / Aktualisieren des Kunden " & Tb_Cust_DisplayName.Text & " schlug fehl." & Environment.NewLine & "Query: " & ParamQuery)
                    End If
                End If
            End Using

            LabelX10.Text = "Kundenverwaltung"
            Btn_MainSaveCustomer.Enabled = False
            Btn_OrderSaveCustomer.Enabled = False
            Btn_OrderConfirmSaveCustomer.Enabled = False
            Btn_DldExportSaveCustomer.Enabled = False

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "Query: " & ParamQuery)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CreateNewCustomerMaterial(ByVal customer_id As String, ByVal customerName As String)
        If customer_id = "" Then Exit Sub
        Dim query_fmcncm1p As String = ""
        Dim NewMaterialList As New List(Of clsLoadLists.MaterialListDef)
        Dim SearchforCustomer As Integer = CInt(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "CustomerCopyFrom", Helper.VarTypeEnu.Type_Integer))
        Dim ParamQuery1 As String = ""
        Dim ParamQuery2 As String = ""
        Dim ParamQuery3 As String = ""
        Dim ParamQuery4 As String = ""
        Dim ParamQuery5 As String = ""
        Dim ParamQuery6 As String = ""
        Dim ri1 As Integer = -1
        Dim ri2 As Integer = -1
        Dim ri3 As Integer = -1
        Dim ri4 As Integer = -1
        Dim ri5 As Integer = -1
        Dim ri6 As Integer = -1

        Try
            If Not IsNothing(SearchforCustomer) AndAlso SearchforCustomer > 0 Then
                Using fmcncm1p As New clsDBconnect
                    If fmcncm1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmcncm1p = "DROP TABLE IF EXISTS `" & clsDBconnectLocal.db_table_prost_material & "_temp`;"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery1 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri1 = fmcncm1p.cmd.ExecuteNonQuery

                        query_fmcncm1p = "CREATE TEMPORARY TABLE `" & clsDBconnectLocal.db_table_prost_material & "_temp` "
                        query_fmcncm1p = query_fmcncm1p & "SELECT * FROM " & clsDBconnectLocal.db_table_prost_material & " WHERE "
                        query_fmcncm1p = query_fmcncm1p & "`customer_id` LIKE ?customer_idFrom?"
                        query_fmcncm1p = query_fmcncm1p & ";"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        fmcncm1p.cmd.Parameters.Clear()
                        fmcncm1p.cmd.Parameters.AddWithValue("?customer_idFrom?", SearchforCustomer)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery2 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri2 = fmcncm1p.cmd.ExecuteNonQuery

                        query_fmcncm1p = "ALTER TABLE `" & clsDBconnectLocal.db_table_prost_material & "_temp` "
                        query_fmcncm1p = query_fmcncm1p & "CHANGE `id` `id` INT(11) NULL"
                        query_fmcncm1p = query_fmcncm1p & ";"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery3 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri3 = fmcncm1p.cmd.ExecuteNonQuery

                        query_fmcncm1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_material & "_temp` SET "
                        query_fmcncm1p = query_fmcncm1p & "`id` = NULL, "
                        query_fmcncm1p = query_fmcncm1p & "`customer_id` = ?customer_idTo?, "
                        query_fmcncm1p = query_fmcncm1p & "`uniqueval` = CONCAT(`customer_id`,`sku_intern`,`sku_extern`)"
                        query_fmcncm1p = query_fmcncm1p & ";"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        fmcncm1p.cmd.Parameters.Clear()
                        fmcncm1p.cmd.Parameters.AddWithValue("?customer_idTo?", customer_id)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery4 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri4 = fmcncm1p.cmd.ExecuteNonQuery

                        query_fmcncm1p = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_material & "` "
                        query_fmcncm1p = query_fmcncm1p & "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_material & "_temp` as `tmp` "
                        query_fmcncm1p = query_fmcncm1p & "WHERE NOT EXISTS "
                        query_fmcncm1p = query_fmcncm1p & "(SELECT `uniqueval` FROM `" & clsDBconnectLocal.db_table_prost_material & "` WHERE `tmp`.`uniqueval` = `uniqueval`) "
                        query_fmcncm1p = query_fmcncm1p & ";"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery5 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri5 = fmcncm1p.cmd.ExecuteNonQuery

                        query_fmcncm1p = query_fmcncm1p & "DROP TABLE `prost_material_temp`;"
                        fmcncm1p.cmd.CommandText = query_fmcncm1p
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcncm1p))
                        ParamQuery6 = clsHelperDB.ParameterQuery(fmcncm1p)
                        ri6 = fmcncm1p.cmd.ExecuteNonQuery

                        If ri5 > 0 Then    '? Inserted
                            Call Helper_Logger.writelog(Level.Info, "Es wurden " & ri5.ToString & " Materialeinträge für den Kunden " & customerName & " angelegt.")
                        Else
                            Call Helper_Logger.writelog(Level.Info, "Es mussten keine Materialeinträge für den Kunden " & customerName & " angelegt werden.")
                        End If
                    End If
                End Using
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "Query 1: " & ParamQuery1 & Environment.NewLine & "Query 2: " & ParamQuery2 & Environment.NewLine & "Query 3: " & ParamQuery3 & Environment.NewLine & "Query 4: " & ParamQuery4 & Environment.NewLine & "Query 5: " & ParamQuery5 & Environment.NewLine & "Query 6: " & ParamQuery6)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CustomerChanged(ByVal Control As Control)
        Try
            Control.Tag = "changed"
            Btn_Close.Tag = "changed"
            LabelX10.Text = "Kundenverwaltung *"
            Btn_MainSaveCustomer.Enabled = True
            Btn_OrderSaveCustomer.Enabled = True
            Btn_OrderConfirmSaveCustomer.Enabled = True
            Btn_DldExportSaveCustomer.Enabled = True

            Call CustomerCheckRequired(Control)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub CustomerCheckRequired(ByVal Control As Control)
        Dim errors As Integer = 0
        Dim CtrlList As New List(Of Control)
        Try
            If CreatingNewCustomer Then
                CtrlList = Helper.FindControlRecursive(CtrlList, GroupPanel11)
                For Each ctrl As Control In CtrlList
                    If ctrl.Name = "Tb_Cust_CustomerId" OrElse
                       ctrl.Name = "Tb_Cust_DisplayName" OrElse
                       ctrl.Name = "Cbb_Cust_ResponsibleOffice" OrElse
                       ctrl.Name = "Tb_Cust_CompanyName" Then
                        If Not IsNothing(TryCast(ctrl, TextBoxX)) Then
                            If ctrl.Text = "" Then
                                Highlighter1.SetHighlightColor(ctrl, eHighlightColor.Red)
                                errors += 1
                            Else
                                Highlighter1.SetHighlightColor(ctrl, eHighlightColor.None)
                            End If
                        ElseIf Not IsNothing(TryCast(ctrl, ComboBoxEx)) Then
                            If ctrl.Text = "" Then
                                Highlighter1.SetHighlightColor(ctrl, eHighlightColor.Red)
                                errors += 1
                            Else
                                Highlighter1.SetHighlightColor(ctrl, eHighlightColor.None)
                            End If

                        End If
                    End If
                Next
                If errors = 0 Then
                    Btn_MainSaveCustomer.Enabled = True
                Else
                    Btn_MainSaveCustomer.Enabled = False
                End If
            Else
                Highlighter1.SetHighlightColor(Tb_Cust_CustomerId, eHighlightColor.None)
                Highlighter1.SetHighlightColor(Tb_Cust_DisplayName, eHighlightColor.None)
                Highlighter1.SetHighlightColor(Cbb_Cust_ResponsibleOffice, eHighlightColor.None)
                Highlighter1.SetHighlightColor(Tb_Cust_CompanyName, eHighlightColor.None)
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub EnableCustomerFields(ByVal Enabled As Boolean)
        Tb_Cust_CustomerId.Enabled = Enabled
        Tb_Cust_DisplayName.Enabled = Enabled
        Tb_Cust_CompanyName.Enabled = Enabled
        Tb_Cust_Street.Enabled = Enabled
        Tb_Cust_PostalCode.Enabled = Enabled
        Tb_Cust_City.Enabled = Enabled
        Tb_Cust_Phone.Enabled = Enabled
        Tb_Cust_ContactName.Enabled = Enabled
        Tb_Cust_ContactPhone.Enabled = Enabled
        Tb_Cust_ContactMobilePhone.Enabled = Enabled
        Tb_Cust_ContactMail.Enabled = Enabled
        Tb_Cust_ContactOfficeHours.Enabled = Enabled
        Tb_Order_RecipientAddress.Enabled = Enabled
        Tb_OrderConfirm_RecipientAddress.Enabled = Enabled
        Tb_DldExport_RecipientAddress.Enabled = Enabled
        TextBoxX27.Enabled = Enabled
        TextBoxX29.Enabled = Enabled
        IntIn_Cust_OrderPosNr.Enabled = Enabled
        Editor_Order.Enabled = Enabled
        Editor_OrderConfirm.Enabled = Enabled
        Editor_DldExport.Enabled = Enabled
        Cbb_Cust_ResponsibleOffice.Enabled = Enabled
        Cbb_Cust_Country.Enabled = Enabled


    End Sub

    Private Sub Cbb_SelectCustomer_TextChanged(sender As Object, e As EventArgs) Handles Cbb_SelectCustomer.TextChanged
        If Cbb_SelectCustomer.Text = "" Then
            Btn_MaintainMaterialDB.Enabled = False
            Btn_DeleteCustomer.Enabled = False
            Btn_MainSaveCustomer.Enabled = False
        Else
            Btn_MaintainMaterialDB.Enabled = True
            Btn_DeleteCustomer.Enabled = True
            Btn_MainSaveCustomer.Enabled = True
        End If
    End Sub
    Private Sub Cbb_SelectCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_SelectCustomer.SelectedIndexChanged
        Try
            Call LoadCustomerData()
            LabelX10.Text = "Kundenverwaltung"
            Btn_MainSaveCustomer.Enabled = False
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_NewCustomer_Click(sender As Object, e As EventArgs) Handles Btn_NewCustomer.Click
        Try
            CreatingNewCustomer = True
            Call ClearCustomerFields(False, True)

            '? Defaults laden
            Dim NewCustomerFillMailText As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerFillMailText", Helper.VarTypeEnu.Type_Boolean))
            Dim NewCustomerCreateCustomerId As Boolean = CBool(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "NewCustomerCreateCustomerId", Helper.VarTypeEnu.Type_Boolean))

            If NewCustomerFillMailText Then
                Helper_Invoke.Invoke_Control_Text(Tb_OrderSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursSubject"), False, ""))
                Call HelperLocal.HtmlEditorText(Editor_Order,
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyHtml", Helper.VarTypeEnu.Type_String)),
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursBodyText", Helper.VarTypeEnu.Type_String)))
                Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientAddress, CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientAddress", Helper.VarTypeEnu.Type_String)))
                Helper_Invoke.Invoke_Control_Text(Tb_Order_RecipientName, CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDirectedHoursRecipientName", Helper.VarTypeEnu.Type_String)))

                Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirmSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfSubject"), False, ""))
                Call HelperLocal.HtmlEditorText(Editor_OrderConfirm,
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyHtml", Helper.VarTypeEnu.Type_String)),
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfBodyText", Helper.VarTypeEnu.Type_String)))
                Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientAddress"), False, ""))
                Helper_Invoke.Invoke_Control_Text(Tb_OrderConfirm_RecipientName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailOrderPdfRecipientName"), False, ""))

                Helper_Invoke.Invoke_Control_Text(Tb_DldExportSubject, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldSubject"), False, ""))
                Call HelperLocal.HtmlEditorText(Editor_DldExport,
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyHtml", Helper.VarTypeEnu.Type_String)),
                                                   CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldBodyText", Helper.VarTypeEnu.Type_String)))
                Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientAddress, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientAddress"), False, ""))
                Helper_Invoke.Invoke_Control_Text(Tb_DldExport_RecipientName, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailDldRecipientName"), False, ""))
            End If

            If NewCustomerCreateCustomerId Then
                Dim MaxCustomerId As String = ""
                Dim NewCustomerId As Integer = 0
                Dim query_fmbnc1p As String = ""
                Using fmbnc1p As New clsDBconnect
                    If fmbnc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbnc1p = "SELECT MAX(`customer_id`) FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                        query_fmbnc1p = query_fmbnc1p & "`customer_id` REGEXP ?REGEXP? "
                        query_fmbnc1p = query_fmbnc1p & ";"
                        fmbnc1p.cmd.CommandText = query_fmbnc1p
                        fmbnc1p.cmd.Parameters.Clear()
                        fmbnc1p.cmd.Parameters.AddWithValue("?REGEXP?", "^[0-9]+$")
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbnc1p))
                        MaxCustomerId = Helper_Convert.ConvertToString(fmbnc1p.cmd.ExecuteScalar, False, "")
                    End If
                End Using
                If MaxCustomerId <> "" Then
                    If Not Integer.TryParse(MaxCustomerId, NewCustomerId) Then
                        NewCustomerId = 0
                    End If
                    If NewCustomerId > 0 Then
                        NewCustomerId += 1
                        Tb_Cust_CustomerId.Text = NewCustomerId.ToString
                    End If
                End If
            End If

            Call EnableCustomerFields(True)
            Stc_Customer.Enabled = True
            Tb_Cust_CustomerId.ReadOnly = False

            IntIn_Cust_OrderPosNr.Value = 10

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_SaveCustomer_Click(sender As Object, e As EventArgs) Handles Btn_MainSaveCustomer.Click, Btn_OrderSaveCustomer.Click, Btn_OrderConfirmSaveCustomer.Click, Btn_DldExportSaveCustomer.Click
        Try
            Call SaveCustomerData()
            Btn_Close.Tag = ""

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Btn_OrderCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_OrderCopyMailToAll.Click
        Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Dim query_fmbcmta1c1p As String = ""
                Using fmbcmta1c1p As New clsDBconnect
                    If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_subject` = ?mail_order_subject?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_body_text` = ?mail_order_body_text?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_order_body_html` = ?mail_order_body_html? "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                        fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                        fmbcmta1c1p.cmd.Parameters.Clear()
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_subject?", Tb_OrderSubject.Text)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_body_text?", Editor_Order.BodyText)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_order_body_html?", Editor_Order.BodyHtml)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                        fmbcmta1c1p.cmd.ExecuteNonQuery
                    End If
                End Using

        End Select
        Btn_OrderCopyMailToAll.Enabled = False
    End Sub
    Private Sub Btn_OrderConfirmCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_OrderConfirmCopyMailToAll.Click
        Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Dim query_fmbcmta1c1p As String = ""
                Using fmbcmta1c1p As New clsDBconnect
                    If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_subject` = ?mail_orderconfirm_subject?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_body_text` = ?mail_orderconfirm_body_text?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_orderconfirm_body_html` = ?mail_orderconfirm_body_html? "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                        fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                        fmbcmta1c1p.cmd.Parameters.Clear()
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_subject?", Tb_OrderConfirmSubject.Text)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_text?", Editor_OrderConfirm.BodyText)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_orderconfirm_body_html?", Editor_OrderConfirm.BodyHtml)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                        fmbcmta1c1p.cmd.ExecuteNonQuery
                    End If
                End Using

        End Select
        Btn_OrderConfirmCopyMailToAll.Enabled = False
    End Sub
    Private Sub Btn_DldExportCopyMailToAll_Click(sender As Object, e As EventArgs) Handles Btn_DldExportCopyMailToAll.Click
        Select Case MessageBoxEx.Show(Me, "Nach Klick auf OK werden sowohl der Betreff wie auch der Emailtext bei allen angelegten Kunden durch die aktuellen Werte ersetzt." & Environment.NewLine & "" & Environment.NewLine & "Dieser Vorgang wird sofort durchgeführt, ist endgültig und kann nicht rückgängig gemacht werden." & Environment.NewLine & "" & Environment.NewLine & "Durchführen?", "Emailtexte kopieren", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Yes
                Dim query_fmbcmta1c1p As String = ""
                Using fmbcmta1c1p As New clsDBconnect
                    If fmbcmta1c1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmbcmta1c1p = "UPDATE `" & clsDBconnectLocal.db_table_prost_customers & "` SET "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_subject` = ?mail_dldexport_subject?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_body_text` = ?mail_dldexport_body_text?, "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & "`mail_dldexport_body_html` = ?mail_dldexport_body_html? "
                        query_fmbcmta1c1p = query_fmbcmta1c1p & ";"
                        fmbcmta1c1p.cmd.CommandText = query_fmbcmta1c1p
                        fmbcmta1c1p.cmd.Parameters.Clear()
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_subject?", Tb_DldExportSubject.Text)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_text?", Editor_DldExport.BodyText)
                        fmbcmta1c1p.cmd.Parameters.AddWithValue("?mail_dldexport_body_html?", Editor_DldExport.BodyHtml)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmbcmta1c1p))
                        fmbcmta1c1p.cmd.ExecuteNonQuery
                    End If
                End Using

        End Select
        Btn_DldExportCopyMailToAll.Enabled = False
    End Sub
    Private Sub Tb_OrderSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderSubject.TextChanged
        Btn_OrderCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, TextBoxX))
    End Sub
    Private Sub Tb_OrderConfirmSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_OrderConfirmSubject.TextChanged
        Btn_OrderConfirmCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, TextBoxX))
    End Sub
    Private Sub Tb_DldExportSubject_TextChanged(sender As Object, e As EventArgs) Handles Tb_DldExportSubject.TextChanged
        Btn_DldExportCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, TextBoxX))
    End Sub
    Private Sub Editor_Order_ContentsChanged(sender As Object, e As EventArgs) Handles Editor_Order.ContentsChanged
        Btn_OrderCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, LiveSwitch.TextControl.Editor))
    End Sub
    Private Sub Editor_OrderConfirm_ContentsChanged(sender As Object, e As EventArgs) Handles Editor_OrderConfirm.ContentsChanged
        Btn_OrderConfirmCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, LiveSwitch.TextControl.Editor))
    End Sub
    Private Sub Editor_DldExport_ContentsChanged(sender As Object, e As EventArgs) Handles Editor_DldExport.ContentsChanged
        Btn_DldExportCopyMailToAll.Enabled = True
        Call CustomerChanged(CType(sender, LiveSwitch.TextControl.Editor))
    End Sub
    Private Sub Sgc_OrderMailPlaceholder_SelectionChanged(sender As Object, e As GridEventArgs) Handles Sgc_OrderMailPlaceholder.SelectionChanged
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_OrderAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_OrderConfirmMailPlaceholder_SelectionChanged(sender As Object, e As GridEventArgs) Handles Sgc_OrderConfirmMailPlaceholder.SelectionChanged
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_OrderConfirmAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_DldExportMailPlaceholder_SelectionChanged(sender As Object, e As GridEventArgs) Handles Sgc_DldExportMailPlaceholder.SelectionChanged
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_DLDExportAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_CustomerMailPlaceholder_CellClick(sender As Object, e As GridCellClickEventArgs) Handles Sgc_OrderMailPlaceholder.CellClick
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_OrderAddPlaceholder2Body.Enabled = True
        Btn_OrderAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_OrderConfirmMailPlaceholder_CellClick(sender As Object, e As GridCellClickEventArgs) Handles Sgc_OrderConfirmMailPlaceholder.CellClick
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_OrderConfirmAddPlaceholder2Body.Enabled = True
        Btn_OrderConfirmAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_DldExportMailPlaceholder_CellClick(sender As Object, e As GridCellClickEventArgs) Handles Sgc_DldExportMailPlaceholder.CellClick
        Dim ActiveRow As GridRow = CType(e.GridPanel.ActiveRow, GridRow)
        Btn_DLDExportAddPlaceholder2Body.Enabled = True
        Btn_DLDExportAddPlaceholder2Body.Tag = ActiveRow.Cells(1).Value
    End Sub
    Private Sub Sgc_CustomerMailPlaceholder_CellDoubleClick(sender As Object, e As GridCellDoubleClickEventArgs) Handles Sgc_OrderMailPlaceholder.CellDoubleClick
        If IsNothing(Btn_OrderAddPlaceholder2Body.Tag) Then
            Btn_OrderAddPlaceholder2Body.Enabled = False
        Else
            Editor_Order.InsertText(Btn_OrderAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Sgc_OrderConfirmMailPlaceholder_CellDoubleClick(sender As Object, e As GridCellDoubleClickEventArgs) Handles Sgc_OrderConfirmMailPlaceholder.CellDoubleClick
        If IsNothing(Btn_OrderConfirmAddPlaceholder2Body.Tag) Then
            Btn_OrderConfirmAddPlaceholder2Body.Enabled = False
        Else
            Editor_OrderConfirm.InsertText(Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Sgc_DldExportMailPlaceholder_CellDoubleClick(sender As Object, e As GridCellDoubleClickEventArgs) Handles Sgc_DldExportMailPlaceholder.CellDoubleClick
        If IsNothing(Btn_DLDExportAddPlaceholder2Body.Tag) Then
            Btn_DLDExportAddPlaceholder2Body.Enabled = False
        Else
            Editor_DldExport.InsertText(Btn_DLDExportAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Btn_OrderAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddPlaceholder2Subject.Click
        Dim CacheText As String = Tb_OrderSubject.Text
        If IsNothing(Btn_OrderAddPlaceholder2Body.Tag) Then
            Btn_OrderAddPlaceholder2Body.Enabled = False
        Else
            Dim Cpos As Integer = Tb_OrderSubject.SelectionStart
            Dim Clen As Integer = Tb_OrderSubject.SelectionLength
            Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
            Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
            If Clen > 0 Then
                Tb_OrderSubject.Text = d1 & " " & Btn_OrderAddPlaceholder2Body.Tag.ToString & " " & d2
            Else
                Tb_OrderSubject.Text = d1 & " " & Btn_OrderAddPlaceholder2Body.Tag.ToString & " " & d2
            End If
        End If
    End Sub
    Private Sub Btn_OrderAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_OrderAddPlaceholder2Body.Click
        If IsNothing(Btn_OrderAddPlaceholder2Body.Tag) Then
            Btn_OrderAddPlaceholder2Body.Enabled = False
        Else
            Editor_Order.InsertText(Btn_OrderAddPlaceholder2Body.Tag.ToString)
        End If
    End Sub
    Private Sub Btn_OrderConfirmAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_OrderConfirmAddPlaceholder2Subject.Click
        Dim CacheText As String = Tb_OrderConfirmSubject.Text
        If IsNothing(Btn_OrderConfirmAddPlaceholder2Body.Tag) Then
            Btn_OrderConfirmAddPlaceholder2Body.Enabled = False
        Else
            Dim Cpos As Integer = Tb_OrderConfirmSubject.SelectionStart
            Dim Clen As Integer = Tb_OrderConfirmSubject.SelectionLength
            Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
            Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
            If Clen > 0 Then
                Tb_OrderConfirmSubject.Text = d1 & " " & Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString & " " & d2
            Else
                Tb_OrderConfirmSubject.Text = d1 & " " & Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString & " " & d2
            End If
        End If

    End Sub
    Private Sub Btn_OrderConfirmAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_OrderConfirmAddPlaceholder2Body.Click
        If IsNothing(Btn_OrderConfirmAddPlaceholder2Body.Tag) Then
            Btn_OrderConfirmAddPlaceholder2Body.Enabled = False
        Else
            Editor_OrderConfirm.InsertText(Btn_OrderConfirmAddPlaceholder2Body.Tag.ToString)
        End If

    End Sub
    Private Sub Btn_DLDAddPlaceholder2Subject_Click(sender As Object, e As EventArgs) Handles Btn_DLDExportAddPlaceholder2Subject.Click
        Dim CacheText As String = Tb_DldExportSubject.Text
        If IsNothing(Btn_DLDExportAddPlaceholder2Body.Tag) Then
            Btn_DLDExportAddPlaceholder2Body.Enabled = False
        Else
            Dim Cpos As Integer = Tb_DldExportSubject.SelectionStart
            Dim Clen As Integer = Tb_DldExportSubject.SelectionLength
            Dim d1 As String = Trim(Mid(CacheText, 1, Cpos))
            Dim d2 As String = Trim(Mid(CacheText, Cpos + 1 + Clen))
            If Clen > 0 Then
                Tb_DldExportSubject.Text = d1 & " " & Btn_DLDExportAddPlaceholder2Body.Tag.ToString & " " & d2
            Else
                Tb_DldExportSubject.Text = d1 & " " & Btn_DLDExportAddPlaceholder2Body.Tag.ToString & " " & d2
            End If
        End If

    End Sub
    Private Sub Btn_DLDAddPlaceholder2Body_Click(sender As Object, e As EventArgs) Handles Btn_DLDExportAddPlaceholder2Body.Click
        If IsNothing(Btn_DLDExportAddPlaceholder2Body.Tag) Then
            Btn_DLDExportAddPlaceholder2Body.Enabled = False
        Else
            Editor_DldExport.InsertText(Btn_DLDExportAddPlaceholder2Body.Tag.ToString)
        End If

    End Sub
    Private Sub TextBoxX_TextChanged(sender As Object, e As EventArgs) Handles Tb_Cust_VendorId.TextChanged,
                                                                               Tb_Cust_Street.TextChanged,
                                                                               Tb_Cust_PostalCode.TextChanged,
                                                                               Tb_Cust_City.TextChanged,
                                                                               Tb_Cust_Phone.TextChanged,
                                                                               Tb_Cust_Mail.TextChanged,
                                                                               Tb_Cust_ContactName.TextChanged,
                                                                               Tb_Cust_ContactPhone.TextChanged,
                                                                               Tb_Cust_ContactMobilePhone.TextChanged,
                                                                               Tb_Cust_ContactMail.TextChanged,
                                                                               Tb_Cust_ContactOfficeHours.TextChanged,
                                                                               Tb_Cust_ContactSubstitution.TextChanged,
                                                                               Tb_Order_RecipientName.TextChanged,
                                                                               Tb_Order_RecipientAddress.TextChanged,
                                                                               Tb_OrderConfirm_RecipientName.TextChanged,
                                                                               Tb_OrderConfirm_RecipientAddress.TextChanged,
                                                                               Tb_DldExport_RecipientName.TextChanged,
                                                                               Tb_DldExport_RecipientAddress.TextChanged,
                                                                               Tb_Cust_CustomerId.TextChanged,
                                                                               Tb_Cust_DisplayName.TextChanged,
                                                                               Tb_Cust_CompanyName.TextChanged

        Call CustomerChanged(CType(sender, TextBoxX))
    End Sub
    Private Sub Tb_Cust_Mail_TextChanged(sender As Object, e As EventArgs) Handles Tb_Cust_Mail.TextChanged

    End Sub
    Private Sub Tb_Cust_Mail_LostFocus(sender As Object, e As EventArgs) Handles Tb_Cust_Mail.LostFocus

    End Sub
    Private Sub Cbb_CustomerCountry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Cust_Country.SelectedIndexChanged
        Call CustomerChanged(Cbb_Cust_Country)
    End Sub
    Private Sub Cbb_Cust_ResponsibleOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbb_Cust_ResponsibleOffice.SelectedIndexChanged
        Call CustomerChanged(Cbb_Cust_ResponsibleOffice)
        Call CustomerCheckRequired(CType(sender, ComboBoxEx))
    End Sub
    Private Sub IntIn_Cust_OrderPosNr_ValueChanged(sender As Object, e As EventArgs) Handles IntIn_Cust_OrderPosNr.ValueChanged
        Call CustomerChanged(IntIn_Cust_OrderPosNr)
    End Sub
    Private Sub Btn_DeleteCustomer_Click(sender As Object, e As EventArgs) Handles Btn_DeleteCustomer.Click
        Dim customer As String = Cbb_SelectCustomer.Text
        Dim query As String = ""
        Dim total As Integer = 0
        Dim DoDelete As Boolean = False
        Dim QueryResultInteger As Integer = 0

        Try
            Using fmbdcc1p As New clsDBconnect
                If fmbdcc1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    Select Case MessageBoxEx.Show(Me, "Bitte bestätigen Sie mit OK, dass der aktuelle Kunde gelöscht werden soll." & Environment.NewLine & "" & Environment.NewLine & "Die Löschung ist nicht rückgängig zu machen.", "Kunden löschen", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, True)
                        Case DialogResult.OK
                            query = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                            query = query & "`display_name` LIKE ?display_name? "
                            query = query & ";"
                            fmbdcc1p.cmd.CommandText = query
                            fmbdcc1p.cmd.Parameters.Clear()
                            fmbdcc1p.cmd.Parameters.AddWithValue("?display_name?", customer)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbdcc1p))
                            QueryResultInteger=fmbdcc1p.cmd.ExecuteNonQuery()
                            If QueryResultInteger > 0 Then
                                Call Helper_Logger.writelog(Level.Info, "Der Kunde " & customer & " wurde gelöscht.")
                            End If

                            query = "DELETE FROM `" & clsDBconnectLocal.db_table_prost_material & "` WHERE "
                            query = query & "`customer_id` LIKE ?customer_id? "
                            query = query & ";"
                            fmbdcc1p.cmd.CommandText = query
                            fmbdcc1p.cmd.Parameters.Clear()
                            fmbdcc1p.cmd.Parameters.AddWithValue("?customer_id?", Tb_Cust_CustomerId.Text)
                            'Debug.Print(clsHelperDB.ParameterQuery(fmbdcc1p))
                            fmbdcc1p.cmd.ExecuteNonQuery()
                            If QueryResultInteger > 0 Then
                                Call Helper_Logger.writelog(Level.Info, "Die Materialeinträge für den Kunden " & customer & " wurden gelöscht.")
                            End If

                            Call ClearCustomerFields(False, True)
                            Call EnableCustomerFields(False)
                            Dim cbil As New List(Of ComboItem)
                            For Each Customer1 As TimeShare_SearchOrders.SearchOrders.CustomerData In clsLoadLists.CustomerList(True)
                                Dim cbi As New ComboItem
                                cbi.Text = Customer1.display_name
                                cbi.Tag = Customer1
                                cbil.Add(cbi)
                            Next
                            Helper_Invoke.Invoke_ComboBoxEx_BeginUpdate(Cbb_SelectCustomer)
                            Helper_Invoke.Invoke_ComboBoxEx_ItemsClear(Cbb_SelectCustomer)
                            Helper_Invoke.Invoke_ComboBoxEx_Items_AddRange(Cbb_SelectCustomer, cbil)
                            Helper_Invoke.Invoke_ComboBoxEx_EndUpdate(Cbb_SelectCustomer)

                        Case DialogResult.Cancel

                    End Select

                End If
            End Using
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub Tb_Cust_CompanyName_LostFocus(sender As Object, e As EventArgs) Handles Tb_Cust_CompanyName.LostFocus
        If Tb_Cust_DisplayName.Text = "" AndAlso Tb_Cust_CompanyName.Text <> "" Then
            Tb_Cust_DisplayName.Text = Tb_Cust_CompanyName.Text
        End If
    End Sub
    Private Sub Btn_MaintainMaterialDB_Click(sender As Object, e As EventArgs) Handles Btn_MaintainMaterialDB.Click
        Btn_MaintainMaterialDB.Enabled = False
        'Call CreateNewCustomerMaterial(Tb_Cust_CustomerId.Text, Tb_Cust_DisplayName.Text)
        Dim Thread_CreateNewCustomerMaterial As Thread = New Thread(Sub() CreateNewCustomerMaterial(Tb_Cust_CustomerId.Text, Tb_Cust_DisplayName.Text))
        Thread_CreateNewCustomerMaterial.IsBackground = True
        Thread_CreateNewCustomerMaterial.Start()
        Do While Thread_CreateNewCustomerMaterial.IsAlive
            Application.DoEvents()
        Loop
        Btn_MaintainMaterialDB.Enabled = True
        Btn_MainSaveCustomer.Enabled = True

    End Sub
    Private Sub Btn_Close_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
        If Not IsNothing(Btn_Close.Tag) AndAlso Btn_Close.Tag.ToString = "changed" Then
            Select Case MessageBox.Show("Es liegen noch ungespeicherte Daten vor." & Environment.NewLine & "" & Environment.NewLine & "Diese Daten jetzt speichern?", "Ungespeicherte Daten", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                Case DialogResult.Yes
                    Call Btn_SaveCustomer_Click(Nothing, Nothing)
                Case DialogResult.No
                    Call Helper_Logger.writelog(Level.Debug, "Customer: Frage nach Speichern ungespeicherter Daten wurde verneint.")
            End Select
        End If
        HelperLocal.CloseForms(Me)
    End Sub


End Class