Imports System.Threading
Imports DevComponents.DotNetBar
Imports MySql.Data.MySqlClient
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class frmShowHistory
#Region "Properties"
    Private _order_id As Integer
    Public Property order_id() As Integer
        Get
            Return _order_id
        End Get
        Set(ByVal value As Integer)
            _order_id = value
        End Set
    End Property

#End Region
    Private Sub frmShowHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Lbl_Headline.Text = "History zu Auftrag " & _order_id.ToString
        Call Helper.ReadWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True, 500, 300, True)
        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call Helper.SetCtrlBackground(Me, GetType(LabelX))
        Helper_Invoke.Invoke_ButtonItem_Checked(BtnI_SortASC, True)
        Call LoadHistory(_order_id, "asc")
    End Sub
    Private Sub frmShowHistory_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Call Helper.WriteWindowPosition(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, Me, True, True, True)

    End Sub
    Private Sub LoadHistory(ByVal order_id As Integer, ByVal sort As String)
        Dim query_fshlh1p As String = ""
        Dim ParamQuery As String = ""
        Dim DateLast As New Date
        Dim DateLastTemp As New Date

        Try
            Lvw_ListOrderHistory.BeginUpdate()
            Lvw_ListOrderHistory.Items.Clear()
            Using fshlh1p As New clsDBconnect
                If fshlh1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_fshlh1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_history & "` WHERE "
                    query_fshlh1p = query_fshlh1p & "`order_id` = ?order_id? "
                    If sort.ToLower = "desc" Then
                        query_fshlh1p = query_fshlh1p & "ORDER BY `datum` DESC"
                    Else
                        query_fshlh1p = query_fshlh1p & "ORDER BY `datum` ASC"
                    End If
                    query_fshlh1p = query_fshlh1p & ";"
                    fshlh1p.cmd.CommandText = query_fshlh1p
                    fshlh1p.cmd.Parameters.Clear()
                    fshlh1p.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    'Debug.Print(clsHelperDB.ParameterQuery(fshlh1p))
                    ParamQuery = clsHelperDB.ParameterQuery(fshlh1p)
                    Using reader_fshlh1p As MySqlDataReader = fshlh1p.cmd.ExecuteReader
                        While reader_fshlh1p.Read()
                            Application.DoEvents()
                            Dim strdatum As Date = Helper_Convert.ConvertToDate(reader_fshlh1p("datum"), Nothing) 
                            Dim straktion As String = Helper_Convert.ConvertToString(reader_fshlh1p("aktion"), False, "") 
                            Dim strhost As String = Helper_Convert.ConvertToString(reader_fshlh1p("host"), False, "") 
                            Dim struser As String = Helper_Convert.ConvertToString(reader_fshlh1p("user"), False, "") 
                            Dim strinfo1 As String = Helper_Convert.ConvertToString(reader_fshlh1p("info1"), False, "") 
                            Dim strinfo2 As String = Helper_Convert.ConvertToString(reader_fshlh1p("info2"), False, "") 
                            Dim strinfo3 As String = Helper_Convert.ConvertToString(reader_fshlh1p("info3"), False, "") 
                            Dim strinfo4 As String = Helper_Convert.ConvertToString(reader_fshlh1p("info4"), False, "") 

                            If Not DateLast.Date = DateLastTemp.Date AndAlso DateLast.Date <> strdatum.Date Then
                                Dim lvi_spacer As New ListViewItem
                                lvi_spacer.Text = "................................."
                                Lvw_ListOrderHistory.Items.Add(lvi_spacer)
                            End If

                            Dim lvi As New ListViewItem
                            Dim lviS1 As New ListViewItem.ListViewSubItem
                            Dim lviS2 As New ListViewItem.ListViewSubItem
                            Dim lviS3 As New ListViewItem.ListViewSubItem
                            Dim lviS4 As New ListViewItem.ListViewSubItem

                            lvi.Text = strdatum.ToString("dd.MM.yyyy HH:mm:ss")
                            lviS1.Text = strhost
                            lviS2.Text = struser
                            lviS3.Text = straktion
                            lviS4.Text = strinfo1
                            If strinfo2 <> "" Then
                                lviS4.Text = lviS4.Text & " - " & strinfo2
                            End If
                            If strinfo3 <> "" Then
                                lviS4.Text = lviS4.Text & " - " & strinfo3
                            End If
                            If strinfo4 <> "" Then
                                lviS4.Text = lviS4.Text & " - " & strinfo4
                            End If
                            If lviS4.Text = "" Then
                                lviS4.Text = "                 "
                            End If

                            lvi.SubItems.Add(lviS1)
                            lvi.SubItems.Add(lviS2)
                            lvi.SubItems.Add(lviS3)
                            lvi.SubItems.Add(lviS4)
                            Lvw_ListOrderHistory.Items.Add(lvi)
                            DateLast = strdatum
                        End While
                    End Using
                End If
            End Using
            Lvw_ListOrderHistory.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
            Lvw_ListOrderHistory.EndUpdate()


        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Private Sub BtnI_SortASC_Click(sender As Object, e As EventArgs) Handles BtnI_SortASC.Click
        Call LoadHistory(_order_id, "asc")
    End Sub
    Private Sub BtnI_SortDESC_Click(sender As Object, e As EventArgs) Handles BtnI_SortDESC.Click
        Call LoadHistory(_order_id, "desc")
    End Sub
    Private Sub BtnI_Close_Click(sender As Object, e As EventArgs) Handles BtnI_Close.Click
        Me.Close()
    End Sub
    Private Sub BtnI_Refresh_Click(sender As Object, e As EventArgs) Handles BtnI_Refresh.Click
        If BtnI_SortDESC.Checked Then
            Call LoadHistory(_order_id, "desc")
        Else
            Call LoadHistory(_order_id, "asc")
        End If
    End Sub

End Class