Imports System
Imports System.Security
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.Threading
Imports TimeShare_Helper
Imports TimeShare_Error

Friend Class clsCheckUserFileAccessRights
    Private ReadOnly _path As String
    Private ReadOnly _principal As WindowsIdentity
    Private ReadOnly _denyAppendData As Boolean = False
    Private ReadOnly _denyChangePermissions As Boolean = False
    Private ReadOnly _denyCreateDirectories As Boolean = False
    Private ReadOnly _denyCreateFiles As Boolean = False
    Private ReadOnly _denyDelete As Boolean = False
    Private ReadOnly _denyDeleteSubdirectoriesAndFiles As Boolean = False
    Private ReadOnly _denyExecuteFile As Boolean = False
    Private ReadOnly _denyFullControl As Boolean = False
    Private ReadOnly _denyListDirectory As Boolean = False
    Private ReadOnly _denyModify As Boolean = False
    Private ReadOnly _denyRead As Boolean = False
    Private ReadOnly _denyReadAndExecute As Boolean = False
    Private ReadOnly _denyReadAttributes As Boolean = False
    Private ReadOnly _denyReadData As Boolean = False
    Private ReadOnly _denyReadExtendedAttributes As Boolean = False
    Private ReadOnly _denyReadPermissions As Boolean = False
    Private ReadOnly _denySynchronize As Boolean = False
    Private ReadOnly _denyTakeOwnership As Boolean = False
    Private ReadOnly _denyTraverse As Boolean = False
    Private ReadOnly _denyWrite As Boolean = False
    Private ReadOnly _denyWriteAttributes As Boolean = False
    Private ReadOnly _denyWriteData As Boolean = False
    Private ReadOnly _denyWriteExtendedAttributes As Boolean = False
    Private ReadOnly _allowAppendData As Boolean = False
    Private ReadOnly _allowChangePermissions As Boolean = False
    Private ReadOnly _allowCreateDirectories As Boolean = False
    Private ReadOnly _allowCreateFiles As Boolean = False
    Private ReadOnly _allowDelete As Boolean = False
    Private ReadOnly _allowDeleteSubdirectoriesAndFiles As Boolean = False
    Private ReadOnly _allowExecuteFile As Boolean = False
    Private ReadOnly _allowFullControl As Boolean = False
    Private ReadOnly _allowListDirectory As Boolean = False
    Private ReadOnly _allowModify As Boolean = False
    Private ReadOnly _allowRead As Boolean = False
    Private ReadOnly _allowReadAndExecute As Boolean = False
    Private ReadOnly _allowReadAttributes As Boolean = False
    Private ReadOnly _allowReadData As Boolean = False
    Private ReadOnly _allowReadExtendedAttributes As Boolean = False
    Private ReadOnly _allowReadPermissions As Boolean = False
    Private ReadOnly _allowSynchronize As Boolean = False
    Private ReadOnly _allowTakeOwnership As Boolean = False
    Private ReadOnly _allowTraverse As Boolean = False
    Private ReadOnly _allowWrite As Boolean = False
    Private ReadOnly _allowWriteAttributes As Boolean = False
    Private ReadOnly _allowWriteData As Boolean = False
    Private ReadOnly _allowWriteExtendedAttributes As Boolean = False

    Friend Function canAppendData() As Boolean
        Return Not _denyAppendData AndAlso _allowAppendData
    End Function

    Friend Function canChangePermissions() As Boolean
        Return Not _denyChangePermissions AndAlso _allowChangePermissions
    End Function

    Friend Function canCreateDirectories() As Boolean
        Return Not _denyCreateDirectories AndAlso _allowCreateDirectories
    End Function

    Friend Function canCreateFiles() As Boolean
        Return Not _denyCreateFiles AndAlso _allowCreateFiles
    End Function

    Friend Function canDelete() As Boolean
        Return Not _denyDelete AndAlso _allowDelete
    End Function

    Friend Function canDeleteSubdirectoriesAndFiles() As Boolean
        Return Not _denyDeleteSubdirectoriesAndFiles AndAlso _allowDeleteSubdirectoriesAndFiles
    End Function

    Friend Function canExecuteFile() As Boolean
        Return Not _denyExecuteFile AndAlso _allowExecuteFile
    End Function

    Friend Function canFullControl() As Boolean
        Return Not _denyFullControl AndAlso _allowFullControl
    End Function

    Friend Function canListDirectory() As Boolean
        Return Not _denyListDirectory AndAlso _allowListDirectory
    End Function

    Friend Function canModify() As Boolean
        Return Not _denyModify AndAlso _allowModify
    End Function

    Friend Function canRead() As Boolean
        Return Not _denyRead AndAlso _allowRead
    End Function

    Friend Function canReadAndExecute() As Boolean
        Return Not _denyReadAndExecute AndAlso _allowReadAndExecute
    End Function

    Friend Function canReadAttributes() As Boolean
        Return Not _denyReadAttributes AndAlso _allowReadAttributes
    End Function

    Friend Function canReadData() As Boolean
        Return Not _denyReadData AndAlso _allowReadData
    End Function

    Friend Function canReadExtendedAttributes() As Boolean
        Return Not _denyReadExtendedAttributes AndAlso _allowReadExtendedAttributes
    End Function

    Friend Function canReadPermissions() As Boolean
        Return Not _denyReadPermissions AndAlso _allowReadPermissions
    End Function

    Friend Function canSynchronize() As Boolean
        Return Not _denySynchronize AndAlso _allowSynchronize
    End Function

    Friend Function canTakeOwnership() As Boolean
        Return Not _denyTakeOwnership AndAlso _allowTakeOwnership
    End Function

    Friend Function canTraverse() As Boolean
        Return Not _denyTraverse AndAlso _allowTraverse
    End Function

    Friend Function canWrite() As Boolean
        Return Not _denyWrite AndAlso _allowWrite
    End Function

    Friend Function canWriteAttributes() As Boolean
        Return Not _denyWriteAttributes AndAlso _allowWriteAttributes
    End Function

    Friend Function canWriteData() As Boolean
        Return Not _denyWriteData AndAlso _allowWriteData
    End Function

    Friend Function canWriteExtendedAttributes() As Boolean
        Return Not _denyWriteExtendedAttributes AndAlso _allowWriteExtendedAttributes
    End Function

    Friend Function getWindowsIdentity() As System.Security.Principal.WindowsIdentity
        Return _principal
    End Function

    Friend Function getPath() As String
        Return _path
    End Function

    Friend Sub New(ByVal path As String)
        Me.New(path, System.Security.Principal.WindowsIdentity.GetCurrent())
    End Sub

    Friend Sub New(ByVal path As String, ByVal principal As System.Security.Principal.WindowsIdentity)
        Me._path = path
        Me._principal = principal

        Try
            Dim fi As System.IO.FileInfo = New System.IO.FileInfo(_path)
            Dim acl As AuthorizationRuleCollection = fi.GetAccessControl().GetAccessRules(True, True, GetType(SecurityIdentifier))

            For i As Integer = 0 To acl.Count - 1
                Dim rule As System.Security.AccessControl.FileSystemAccessRule = CType(acl(i), System.Security.AccessControl.FileSystemAccessRule)

                If _principal.User.Equals(rule.IdentityReference) Then

                    If System.Security.AccessControl.AccessControlType.Deny.Equals(rule.AccessControlType) Then
                        If contains(FileSystemRights.AppendData, rule) Then _denyAppendData = True
                        If contains(FileSystemRights.ChangePermissions, rule) Then _denyChangePermissions = True
                        If contains(FileSystemRights.CreateDirectories, rule) Then _denyCreateDirectories = True
                        If contains(FileSystemRights.CreateFiles, rule) Then _denyCreateFiles = True
                        If contains(FileSystemRights.Delete, rule) Then _denyDelete = True
                        If contains(FileSystemRights.DeleteSubdirectoriesAndFiles, rule) Then _denyDeleteSubdirectoriesAndFiles = True
                        If contains(FileSystemRights.ExecuteFile, rule) Then _denyExecuteFile = True
                        If contains(FileSystemRights.FullControl, rule) Then _denyFullControl = True
                        If contains(FileSystemRights.ListDirectory, rule) Then _denyListDirectory = True
                        If contains(FileSystemRights.Modify, rule) Then _denyModify = True
                        If contains(FileSystemRights.Read, rule) Then _denyRead = True
                        If contains(FileSystemRights.ReadAndExecute, rule) Then _denyReadAndExecute = True
                        If contains(FileSystemRights.ReadAttributes, rule) Then _denyReadAttributes = True
                        If contains(FileSystemRights.ReadData, rule) Then _denyReadData = True
                        If contains(FileSystemRights.ReadExtendedAttributes, rule) Then _denyReadExtendedAttributes = True
                        If contains(FileSystemRights.ReadPermissions, rule) Then _denyReadPermissions = True
                        If contains(FileSystemRights.Synchronize, rule) Then _denySynchronize = True
                        If contains(FileSystemRights.TakeOwnership, rule) Then _denyTakeOwnership = True
                        If contains(FileSystemRights.Traverse, rule) Then _denyTraverse = True
                        If contains(FileSystemRights.Write, rule) Then _denyWrite = True
                        If contains(FileSystemRights.WriteAttributes, rule) Then _denyWriteAttributes = True
                        If contains(FileSystemRights.WriteData, rule) Then _denyWriteData = True
                        If contains(FileSystemRights.WriteExtendedAttributes, rule) Then _denyWriteExtendedAttributes = True
                    ElseIf System.Security.AccessControl.AccessControlType.Allow.Equals(rule.AccessControlType) Then
                        If contains(FileSystemRights.AppendData, rule) Then _allowAppendData = True
                        If contains(FileSystemRights.ChangePermissions, rule) Then _allowChangePermissions = True
                        If contains(FileSystemRights.CreateDirectories, rule) Then _allowCreateDirectories = True
                        If contains(FileSystemRights.CreateFiles, rule) Then _allowCreateFiles = True
                        If contains(FileSystemRights.Delete, rule) Then _allowDelete = True
                        If contains(FileSystemRights.DeleteSubdirectoriesAndFiles, rule) Then _allowDeleteSubdirectoriesAndFiles = True
                        If contains(FileSystemRights.ExecuteFile, rule) Then _allowExecuteFile = True
                        If contains(FileSystemRights.FullControl, rule) Then _allowFullControl = True
                        If contains(FileSystemRights.ListDirectory, rule) Then _allowListDirectory = True
                        If contains(FileSystemRights.Modify, rule) Then _allowModify = True
                        If contains(FileSystemRights.Read, rule) Then _allowRead = True
                        If contains(FileSystemRights.ReadAndExecute, rule) Then _allowReadAndExecute = True
                        If contains(FileSystemRights.ReadAttributes, rule) Then _allowReadAttributes = True
                        If contains(FileSystemRights.ReadData, rule) Then _allowReadData = True
                        If contains(FileSystemRights.ReadExtendedAttributes, rule) Then _allowReadExtendedAttributes = True
                        If contains(FileSystemRights.ReadPermissions, rule) Then _allowReadPermissions = True
                        If contains(FileSystemRights.Synchronize, rule) Then _allowSynchronize = True
                        If contains(FileSystemRights.TakeOwnership, rule) Then _allowTakeOwnership = True
                        If contains(FileSystemRights.Traverse, rule) Then _allowTraverse = True
                        If contains(FileSystemRights.Write, rule) Then _allowWrite = True
                        If contains(FileSystemRights.WriteAttributes, rule) Then _allowWriteAttributes = True
                        If contains(FileSystemRights.WriteData, rule) Then _allowWriteData = True
                        If contains(FileSystemRights.WriteExtendedAttributes, rule) Then _allowWriteExtendedAttributes = True
                    End If
                End If
            Next

            Dim groups As IdentityReferenceCollection = _principal.Groups

            For j As Integer = 0 To groups.Count - 1

                For i As Integer = 0 To acl.Count - 1
                    Dim rule As System.Security.AccessControl.FileSystemAccessRule = CType(acl(i), System.Security.AccessControl.FileSystemAccessRule)

                    If groups(j).Equals(rule.IdentityReference) Then

                        If System.Security.AccessControl.AccessControlType.Deny.Equals(rule.AccessControlType) Then
                            If contains(FileSystemRights.AppendData, rule) Then _denyAppendData = True
                            If contains(FileSystemRights.ChangePermissions, rule) Then _denyChangePermissions = True
                            If contains(FileSystemRights.CreateDirectories, rule) Then _denyCreateDirectories = True
                            If contains(FileSystemRights.CreateFiles, rule) Then _denyCreateFiles = True
                            If contains(FileSystemRights.Delete, rule) Then _denyDelete = True
                            If contains(FileSystemRights.DeleteSubdirectoriesAndFiles, rule) Then _denyDeleteSubdirectoriesAndFiles = True
                            If contains(FileSystemRights.ExecuteFile, rule) Then _denyExecuteFile = True
                            If contains(FileSystemRights.FullControl, rule) Then _denyFullControl = True
                            If contains(FileSystemRights.ListDirectory, rule) Then _denyListDirectory = True
                            If contains(FileSystemRights.Modify, rule) Then _denyModify = True
                            If contains(FileSystemRights.Read, rule) Then _denyRead = True
                            If contains(FileSystemRights.ReadAndExecute, rule) Then _denyReadAndExecute = True
                            If contains(FileSystemRights.ReadAttributes, rule) Then _denyReadAttributes = True
                            If contains(FileSystemRights.ReadData, rule) Then _denyReadData = True
                            If contains(FileSystemRights.ReadExtendedAttributes, rule) Then _denyReadExtendedAttributes = True
                            If contains(FileSystemRights.ReadPermissions, rule) Then _denyReadPermissions = True
                            If contains(FileSystemRights.Synchronize, rule) Then _denySynchronize = True
                            If contains(FileSystemRights.TakeOwnership, rule) Then _denyTakeOwnership = True
                            If contains(FileSystemRights.Traverse, rule) Then _denyTraverse = True
                            If contains(FileSystemRights.Write, rule) Then _denyWrite = True
                            If contains(FileSystemRights.WriteAttributes, rule) Then _denyWriteAttributes = True
                            If contains(FileSystemRights.WriteData, rule) Then _denyWriteData = True
                            If contains(FileSystemRights.WriteExtendedAttributes, rule) Then _denyWriteExtendedAttributes = True
                        ElseIf System.Security.AccessControl.AccessControlType.Allow.Equals(rule.AccessControlType) Then
                            If contains(FileSystemRights.AppendData, rule) Then _allowAppendData = True
                            If contains(FileSystemRights.ChangePermissions, rule) Then _allowChangePermissions = True
                            If contains(FileSystemRights.CreateDirectories, rule) Then _allowCreateDirectories = True
                            If contains(FileSystemRights.CreateFiles, rule) Then _allowCreateFiles = True
                            If contains(FileSystemRights.Delete, rule) Then _allowDelete = True
                            If contains(FileSystemRights.DeleteSubdirectoriesAndFiles, rule) Then _allowDeleteSubdirectoriesAndFiles = True
                            If contains(FileSystemRights.ExecuteFile, rule) Then _allowExecuteFile = True
                            If contains(FileSystemRights.FullControl, rule) Then _allowFullControl = True
                            If contains(FileSystemRights.ListDirectory, rule) Then _allowListDirectory = True
                            If contains(FileSystemRights.Modify, rule) Then _allowModify = True
                            If contains(FileSystemRights.Read, rule) Then _allowRead = True
                            If contains(FileSystemRights.ReadAndExecute, rule) Then _allowReadAndExecute = True
                            If contains(FileSystemRights.ReadAttributes, rule) Then _allowReadAttributes = True
                            If contains(FileSystemRights.ReadData, rule) Then _allowReadData = True
                            If contains(FileSystemRights.ReadExtendedAttributes, rule) Then _allowReadExtendedAttributes = True
                            If contains(FileSystemRights.ReadPermissions, rule) Then _allowReadPermissions = True
                            If contains(FileSystemRights.Synchronize, rule) Then _allowSynchronize = True
                            If contains(FileSystemRights.TakeOwnership, rule) Then _allowTakeOwnership = True
                            If contains(FileSystemRights.Traverse, rule) Then _allowTraverse = True
                            If contains(FileSystemRights.Write, rule) Then _allowWrite = True
                            If contains(FileSystemRights.WriteAttributes, rule) Then _allowWriteAttributes = True
                            If contains(FileSystemRights.WriteData, rule) Then _allowWriteData = True
                            If contains(FileSystemRights.WriteExtendedAttributes, rule) Then _allowWriteExtendedAttributes = True
                        End If
                    End If
                Next
            Next
        Catch ex As Exception
            call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Public Overrides Function ToString() As String
        Dim str As String = ""

        If canAppendData() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "AppendData"
        End If

        If canChangePermissions() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ChangePermissions"
        End If

        If canCreateDirectories() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "CreateDirectories"
        End If

        If canCreateFiles() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "CreateFiles"
        End If

        If canDelete() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Delete"
        End If

        If canDeleteSubdirectoriesAndFiles() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "DeleteSubdirectoriesAndFiles"
        End If

        If canExecuteFile() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ExecuteFile"
        End If

        If canFullControl() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "FullControl"
        End If

        If canListDirectory() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ListDirectory"
        End If

        If canModify() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Modify"
        End If

        If canRead() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Read"
        End If

        If canReadAndExecute() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ReadAndExecute"
        End If

        If canReadAttributes() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ReadAttributes"
        End If

        If canReadData() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ReadData"
        End If

        If canReadExtendedAttributes() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ReadExtendedAttributes"
        End If

        If canReadPermissions() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "ReadPermissions"
        End If

        If canSynchronize() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Synchronize"
        End If

        If canTakeOwnership() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "TakeOwnership"
        End If

        If canTraverse() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Traverse"
        End If

        If canWrite() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "Write"
        End If

        If canWriteAttributes() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "WriteAttributes"
        End If

        If canWriteData() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "WriteData"
        End If

        If canWriteExtendedAttributes() Then
            If Not String.IsNullOrEmpty(str) Then str += ","
            str += "WriteExtendedAttributes"
        End If

        If String.IsNullOrEmpty(str) Then str = "None"
        Return str
    End Function

    Friend Function contains(ByVal right As System.Security.AccessControl.FileSystemRights, ByVal rule As System.Security.AccessControl.FileSystemAccessRule) As Boolean
        Return ((CInt(right) And CInt(rule.FileSystemRights)) = CInt(right))
    End Function
End Class
