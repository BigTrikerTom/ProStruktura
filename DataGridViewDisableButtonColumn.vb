Friend Class DataGridViewDisableButtonColumn
    Inherits DataGridViewButtonColumn
    Friend Sub New()
        Me.CellTemplate = New DataGridViewDisableButtonCell()
    End Sub
End Class
