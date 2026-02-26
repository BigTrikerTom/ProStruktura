Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.Editors
Imports LiveSwitch.TextControl

Friend Class Helper_InvokeLocal
#Region "RadioListBox"
    ' ---------- Invoke_RadioListBox_BeginUpdate --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_BeginUpdate(ByVal Target As RadioListBox)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.BeginUpdate()
                          End Sub)
        Else
            Target.BeginUpdate()
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_EndUpdate --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_EndUpdate(ByVal Target As RadioListBox)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.EndUpdate()
                          End Sub)
        Else
            Target.EndUpdate()
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_SuspendLayout --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_SuspendLayout(ByVal Target As RadioListBox)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.SuspendLayout()
                          End Sub)
        Else
            Target.ResumeLayout(True)
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_ResumeLayout --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_ResumeLayout(ByVal Target As RadioListBox)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.ResumeLayout(True)
                          End Sub)
        Else
            Target.ResumeLayout(True)
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_ItemsClear --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_ItemsClear(ByVal Target As RadioListBox)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.Items.Clear()
                          End Sub)
        Else
            Target.Items.Clear()
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_Items_Add --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_Items_Add(ByVal Target As RadioListBox, ByVal lbi As ListBoxItem)
        If Target.InvokeRequired Then
            Target.BeginInvoke(Sub()
                                   Target.Items.Add(lbi)
                               End Sub)
        Else
            Target.Items.Add(lbi)
        End If
    End Sub
    ' ---------- Invoke_RadioListBox_SelectedItem --------------------------------------------------
    Public Shared Sub Invoke_RadioListBox_SelectedItem(ByVal Target As RadioListBox, ByVal SelectedItem As Object)
        If Target.InvokeRequired Then
            Target.BeginInvoke(Sub()
                                   Target.SelectedItem = SelectedItem
                               End Sub)
        Else
            Target.SelectedItem = SelectedItem
        End If
    End Sub
#End Region
#Region "WebEditor"
    ' ---------- Invoke_WebEditor_TextHtml --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_TextHtml(ByVal Target As Editor, ByVal TextHtml As String, Optional ByVal Tag As Object = Nothing)
        If Target.InvokeRequired Then
            Target.BeginInvoke(Sub()
                                   Target.BodyHtml = TextHtml
                                   If Not IsNothing(Tag) Then
                                       Target.Tag = Tag
                                   End If
                               End Sub)
        Else
            Target.BodyHtml = TextHtml
            If Not IsNothing(Tag) Then
                Target.Tag = Tag
            End If
        End If
    End Sub
    ' ---------- Invoke_WebEditor_TextText --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_TextText(ByVal Target As Editor, ByVal TextText As String, Optional ByVal Tag As Object = Nothing)
        If Target.InvokeRequired Then
            Target.BeginInvoke(Sub()
                                   Target.BodyText = TextText
                                   If Not IsNothing(Tag) Then
                                       Target.Tag = Tag
                                   End If
                               End Sub)
        Else
            Target.BodyText = TextText
            If Not IsNothing(Tag) Then
                Target.Tag = Tag
            End If
        End If
    End Sub
    ' ---------- Invoke_WebEditor_Tag --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_Tag(ByVal Target As Editor, ByVal Tag As Object)
        If Target.InvokeRequired Then
            Target.BeginInvoke(Sub()
                                   Target.Tag = Tag
                               End Sub)
        Else
            Target.Tag = Tag
        End If
    End Sub

#End Region
#Region "UserControl"
    ' ---------- Invoke_Uctl_SearchOrder --------------------------------------------------
'##     Public Shared Sub Invoke_Uctl_SearchOrder(ByVal Target As Uctl_SearchOrder_old,
'##                                               ByVal Headline As String,
'##                                               ByVal ButtonText As String,
'##                                               ByVal CustomerList As List(Of TimeShare_SearchOrders.SearchOrders1.CustomerData),
'##                                               ByVal OrderList As List(Of TimeShare_SearchOrders.SearchOrders1.OrderData),
'##                                               ByVal InitialSelected As clsstructures.CheckBoxUctlSearchOrder)
'##         If Target.InvokeRequired Then
'##             Target.BeginInvoke(Sub()
'##                                    Target.Headline = Headline
'##                                    Target.ButtonText = ButtonText
'##                                    'Target.CustomerList = clsLoadLists.CustomerList
'##                                    Target.InitialSelected = InitialSelected
'##                                End Sub)
'##         Else
'##             Target.Headline = Headline
'##             Target.ButtonText = ButtonText
'##             'Target.CustomerList = clsLoadLists.CustomerList
'##             Target.InitialSelected = InitialSelected
'##         End If
'##     End Sub
'##     Public Shared Sub Invoke_Uctl_SearchOrder_LimitOrderCount(ByVal Target As Uctl_SearchOrder_old,
'##                                               ByVal LimitOrderCount As Integer)
'##         If Target.InvokeRequired Then
'##             Target.BeginInvoke(Sub()
'##                                    Target.Ii_LimitOrderCount.Value = LimitOrderCount
'##                                End Sub)
'##         Else
'##             Target.Ii_LimitOrderCount.Value = LimitOrderCount
'##         End If
'##     End Sub
'##     Public Shared Sub Invoke_Uctl_SearchOrder_PreSelect(ByVal Target As Uctl_SearchOrder_old,
'##                                               ByVal PreSelect As String)
'##         If Target.InvokeRequired Then
'##             Target.BeginInvoke(Sub()
'##                                    Target.PreSelect = PreSelect
'##                                End Sub)
'##         Else
'##             Target.PreSelect = PreSelect
'##         End If
'##     End Sub
'##     Public Shared Sub Invoke_Uctl_SearchOrder_Tb_SearchFor_Focus(ByVal Target As Uctl_SearchOrder_old)
'##         If Target.InvokeRequired Then
'##             Target.BeginInvoke(Sub()
'##                 Target.Tb_SearchFor.Focus()
'##             End Sub)
'##         Else
'##             Target.Tb_SearchFor.Focus()
'##         End If
'##     End Sub
    'Public Shared Sub Invoke_PdfiumViewer_PdfDocument_Load(ByVal Target As PdfiumViewer,byval PdfDocumentPath As string)
    '    Dim PdfDocument As PdfiumViewer.PdfDocument = PdfiumViewer.PdfDocument.Load(PdfDocumentPath)

    '    If Target.InvokeRequired Then
    '        Target.BeginInvoke(Sub()
    '            Target.Tb_SearchFor.Focus()
    '        End Sub)
    '    Else
    '        Target.Tb_SearchFor.Focus()
    '    End If
    'End Sub

#End Region

End Class
