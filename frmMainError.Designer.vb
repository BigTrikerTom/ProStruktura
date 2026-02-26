<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainError
    Inherits DevComponents.DotNetBar.OfficeForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Lbl_Info = New DevComponents.DotNetBar.LabelItem()
        Me.Lbl_Date = New DevComponents.DotNetBar.LabelItem()
        Me.LabelItem2 = New DevComponents.DotNetBar.LabelItem()
        Me.Lbl_Time = New DevComponents.DotNetBar.LabelItem()
        Me.StyleManager1 = New DevComponents.DotNetBar.StyleManager(Me.components)
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = true
        Me.Bar1.BarType = DevComponents.DotNetBar.eBarType.StatusBar
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Bar1.IsMaximized = false
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Lbl_Info, Me.Lbl_Date, Me.Lbl_Time})
        Me.Bar1.Location = New System.Drawing.Point(0, 437)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(893, 20)
        Me.Bar1.Stretch = true
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 4
        Me.Bar1.TabStop = false
        Me.Bar1.Text = "Bar1"
        '
        'Lbl_Info
        '
        Me.Lbl_Info.ForeColor = System.Drawing.Color.White
        Me.Lbl_Info.Name = "Lbl_Info"
        Me.Lbl_Info.Stretch = true
        Me.Lbl_Info.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Lbl_Date
        '
        Me.Lbl_Date.ForeColor = System.Drawing.Color.White
        Me.Lbl_Date.Name = "Lbl_Date"
        Me.Lbl_Date.PaddingLeft = 5
        Me.Lbl_Date.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LabelItem2})
        Me.Lbl_Date.Text = "0000-00-00"
        '
        'LabelItem2
        '
        Me.LabelItem2.ForeColor = System.Drawing.Color.White
        Me.LabelItem2.Name = "LabelItem2"
        Me.LabelItem2.Text = "LabelItem1"
        '
        'Lbl_Time
        '
        Me.Lbl_Time.ForeColor = System.Drawing.Color.White
        Me.Lbl_Time.Name = "Lbl_Time"
        Me.Lbl_Time.PaddingLeft = 5
        Me.Lbl_Time.Text = "00:00:00"
        '
        'StyleManager1
        '
        Me.StyleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2007VistaGlass
        Me.StyleManager1.MetroColorParameters = New DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.FromArgb(CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer), CType(CType(255,Byte),Integer)), System.Drawing.Color.FromArgb(CType(CType(1,Byte),Integer), CType(CType(115,Byte),Integer), CType(CType(199,Byte),Integer)))
        '
        'frmMainError
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(893, 457)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = true
        Me.IsMdiContainer = true
        Me.Name = "frmMainError"
        Me.Text = "ProStruktura"
        CType(Me.Bar1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Lbl_Info As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Lbl_Date As DevComponents.DotNetBar.LabelItem
    Friend WithEvents LabelItem2 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents Lbl_Time As DevComponents.DotNetBar.LabelItem
    Friend WithEvents StyleManager1 As DevComponents.DotNetBar.StyleManager
End Class
