' ######################################################################
' ## Copyright (c) 2021 TimeShareIt GdbR
' ## by Thomas Steger
' ## File creation Date: 2021-1-29 04:37
' ## File update Date: 2021-3-19 18:53
' ## Filename: clsRunningThreadsList.vb (F:\ConDrop\ConDrop_Server\clsRunningThreadsList.vb)
' ## Project: ConDrop_Server
' ## Last User: stegert
' ######################################################################
'
'

Imports System.Threading
Imports DevComponents.DotNetBar.Controls
Imports TimeShare_Helper
Imports TimeShare_Error


Friend Class clsRunningThreadsList
#Region "RunningThreads"
    Public Enum ThreadAddRemove
        Add
        Remove
    End Enum
    Public  Structure ThreadInfo
        Public Name As String
        Public ManagedThreadId As Integer
        Public Priority As ThreadPriority
        Public ThreadState As Threading.ThreadState
        Public IsBackground As Boolean
        Public IsThreadPoolThread As Boolean

    End Structure
#End Region

#Region "RunningThreads"
    Private Shared ReadOnly SyncLockAddRemove As New Object
    Private Shared ReadOnly SyncLockThreadsList As New Object
    Private Shared _runningThreadsList As New List(Of ThreadInfo)
    Friend Shared Property RunningThreadsList() As List(Of ThreadInfo)
        Get
            Return _runningThreadsList
        End Get
        Set(ByVal value As List(Of ThreadInfo))
            SyncLock SyncLockThreadsList
                _runningThreadsList = value
            End SyncLock
        End Set
    End Property
    Friend Shared Sub AddRemoveThreadList(ByVal VarThread As Thread, ByVal AddRemove As ThreadAddRemove)
        Try
            SyncLock SyncLockAddRemove
                Dim LocrunningThreadsList As New List(Of ThreadInfo)
                LocrunningThreadsList = _runningThreadsList
                Dim VarThreadInfo As New ThreadInfo
                VarThreadInfo.Name = VarThread.Name
                VarThreadInfo.ManagedThreadId = VarThread.ManagedThreadId
                'VarThreadInfo.Priority = VarThread.Priority
                VarThreadInfo.ThreadState = VarThread.ThreadState
                'VarThreadInfo.IsBackground = VarThread.IsBackground
                VarThreadInfo.IsThreadPoolThread = VarThread.IsThreadPoolThread

                If AddRemove = ThreadAddRemove.Add Then
                    If VarThread.IsAlive Then
                        LocrunningThreadsList.Add(VarThreadInfo)
                    End If
                Else
                    If LocrunningThreadsList.Contains(VarThreadInfo) Then
                        LocrunningThreadsList.Remove(VarThreadInfo)
                    End If
                End If
                _runningThreadsList = LocrunningThreadsList
            End SyncLock

        Catch ex As Exception
            ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
#End Region
#Region "List RunningThreads"
    Private Shared ReadOnly SyncLockObject As New Object
    Friend Shared ListingRunningThreads As Boolean = False
    Friend Shared Sub ListRunningThreads(ByVal LocalRunningThreadsList() As ThreadInfo, ByVal ListViewControl As ListViewEx)
        SyncLock SyncLockObject
            Dim i As Integer = 0
            Dim Tmp_RunningThreadsList As List(Of ThreadInfo) = LocalRunningThreadsList.ToList
            Dim TagNew As String = Now.ToString("yyyy-MM-dd HH:mm:ss")
            Try

                Dim nlvi As ListView.ListViewItemCollection = New ListView.ListViewItemCollection(ListViewControl)

                For Each VarThreadInfo As ThreadInfo In Tmp_RunningThreadsList

                    Dim varThreadName As String = "???"
                    Dim varThreadId As String = "???"
                    Dim varThreadPriority As String = "???"
                    Dim varThreadState As String = "???"
                    Dim varThreadIsBackground As String = "???"
                    Dim varThreadIsThreadPoolThread As String = "???"
                    If Not IsNothing(VarThreadInfo.Name) Then
                        varThreadName = VarThreadInfo.Name.ToString
                    End If
                    varThreadId = VarThreadInfo.ManagedThreadId.ToString
                    varThreadPriority = VarThreadInfo.Priority.ToString
                    If VarThreadInfo.Priority = ThreadPriority.AboveNormal Then
                        varThreadPriority = "AboveNormal"
                    ElseIf VarThreadInfo.Priority = ThreadPriority.BelowNormal Then
                        varThreadPriority = "BelowNormal"
                    ElseIf VarThreadInfo.Priority = ThreadPriority.Highest Then
                        varThreadPriority = "Highest"
                    ElseIf VarThreadInfo.Priority = ThreadPriority.Lowest Then
                        varThreadPriority = "Lowest"
                    ElseIf VarThreadInfo.Priority = ThreadPriority.Normal Then
                        varThreadPriority = "Normal"
                    End If
                    varThreadState = VarThreadInfo.ThreadState.ToString
                    If VarThreadInfo.IsBackground Then
                        varThreadIsBackground = "ja"
                    Else
                        varThreadIsBackground = "nein"
                    End If
                    If VarThreadInfo.IsThreadPoolThread Then
                        varThreadIsThreadPoolThread = "ja"
                    Else
                        varThreadIsThreadPoolThread = "nein"
                    End If

                    Dim item As New ListViewItem
                    item.Text = varThreadId
                    item.Name = varThreadId
                    item.Tag = TagNew
                    item.SubItems.Add(varThreadName)
                    item.SubItems.Add(varThreadState)
                    item.SubItems.Add(varThreadIsBackground)
                    item.SubItems.Add(varThreadIsThreadPoolThread)

                    Dim slvi As ListViewItem() = Helper_Invoke.Invoke_ListViewEx_Items_Find(ListViewControl, varThreadId, True)
                    If slvi.Count = 0 Then
                        Helper_Invoke.Invoke_ListViewEx_Items_Add(ListViewControl, item)
                    End If
                Next
                Dim llvi() As ListViewItem = Helper_Invoke.Invoke_ListViewEx_Items_List(ListViewControl)
                Dim sllist As New List(Of ListViewItem)
                sllist = llvi.ToList

                For Each flvi As ListViewItem In sllist
                    '! Find Listview entry in running threads
                    Dim Result As New List(Of ThreadInfo)
                    Result = Tmp_RunningThreadsList.FindAll(Function(p1)
                                                                Return p1.ManagedThreadId.ToString = flvi.Text
                                                            End Function)
                    '! walk throu result
                    If Result.Count = 0 Then
                        '! search and delete item
                        Helper_Invoke.Invoke_ListView_Items_Remove(ListViewControl, flvi)
                        'Next
                    End If

                Next
                Helper_Invoke.Invoke_ListViewEx_Columns_Autowidth(ListViewControl)

            Catch ex As Exception
                'For i = 0 To Tmp_RunningThreadsList.Count - 1
                'Dim VarThreadInfo As ThreadInfo = Tmp_RunningThreadsList.Item(i)
                'Stop
            End Try

        End SyncLock
    End Sub
    Friend Shared Function ThreadExists(ByVal Thread2Search As Thread) As Boolean
        Try
            Dim VarThread2SearchInfo As New ThreadInfo
            VarThread2SearchInfo.Name = Thread2Search.Name
            VarThread2SearchInfo.ManagedThreadId = Thread2Search.ManagedThreadId
            VarThread2SearchInfo.Priority = Thread2Search.Priority
            VarThread2SearchInfo.ThreadState = Thread2Search.ThreadState
            VarThread2SearchInfo.IsBackground = Thread2Search.IsBackground
            VarThread2SearchInfo.IsThreadPoolThread = Thread2Search.IsThreadPoolThread
            If RunningThreadsList.Contains(VarThread2SearchInfo) Then
                Return True
            End If
            'For Each VarThreadInfo As ThreadInfo In RunningThreadsList
            '    If VarThreadInfo.Name = VarThread2SearchInfo.Name Then
            '        Return True
            '    End If
            'Next

        Catch ex As Exception
            ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return False
    End Function
#End Region

End Class
