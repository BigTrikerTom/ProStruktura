<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmShowHistory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmShowHistory))
        Me.Lbl_Headline = New DevComponents.DotNetBar.LabelX()
        Me.Lvw_ListOrderHistory = New DevComponents.DotNetBar.Controls.ListViewEx()
        Me.Col_Date = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_host = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_user = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_action = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Col_infos = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.LblI_Info = New DevComponents.DotNetBar.LabelItem()
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem()
        Me.BtnI_SortASC = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_SortDESC = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_Refresh = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnI_Close = New DevComponents.DotNetBar.ButtonItem()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Lbl_Headline
        '
        Me.Lbl_Headline.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.Lbl_Headline.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Headline.Dock = System.Windows.Forms.DockStyle.Top
        Me.Lbl_Headline.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Headline.Location = New System.Drawing.Point(0, 0)
        Me.Lbl_Headline.Name = "Lbl_Headline"
        Me.Lbl_Headline.Size = New System.Drawing.Size(847, 30)
        Me.Lbl_Headline.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Lbl_Headline.TabIndex = 5
        Me.Lbl_Headline.Text = "History zu Auftrag "
        Me.Lbl_Headline.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Lvw_ListOrderHistory
        '
        '
        '
        '
        Me.Lvw_ListOrderHistory.Border.Class = "ListViewBorder"
        Me.Lvw_ListOrderHistory.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lvw_ListOrderHistory.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Col_Date, Me.Col_host, Me.Col_user, Me.Col_action, Me.Col_infos})
        Me.Lvw_ListOrderHistory.DisabledBackColor = System.Drawing.Color.Empty
        Me.Lvw_ListOrderHistory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lvw_ListOrderHistory.Location = New System.Drawing.Point(0, 30)
        Me.Lvw_ListOrderHistory.Name = "Lvw_ListOrderHistory"
        Me.Lvw_ListOrderHistory.Size = New System.Drawing.Size(847, 207)
        Me.Lvw_ListOrderHistory.TabIndex = 6
        Me.Lvw_ListOrderHistory.UseCompatibleStateImageBehavior = False
        Me.Lvw_ListOrderHistory.View = System.Windows.Forms.View.Details
        '
        'Col_Date
        '
        Me.Col_Date.Text = "Datum"
        Me.Col_Date.Width = 120
        '
        'Col_host
        '
        Me.Col_host.Text = "Rechner"
        Me.Col_host.Width = 100
        '
        'Col_user
        '
        Me.Col_user.Text = "Benutzer"
        Me.Col_user.Width = 100
        '
        'Col_action
        '
        Me.Col_action.Text = "Aktion"
        Me.Col_action.Width = 371
        '
        'Col_infos
        '
        Me.Col_infos.Text = "zus. Infos"
        Me.Col_infos.Width = 300
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.IsMaximized = False
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LblI_Info, Me.BtnI_SortASC, Me.BtnI_SortDESC, Me.BtnI_Refresh, Me.LabelItem1, Me.BtnI_Close})
        Me.Bar1.Location = New System.Drawing.Point(0, 237)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(847, 25)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 7
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'LblI_Info
        '
        Me.LblI_Info.Name = "LblI_Info"
        Me.LblI_Info.Stretch = True
        Me.LblI_Info.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Width = 10
        '
        'BtnI_SortASC
        '
        Me.BtnI_SortASC.AutoCheckOnClick=True
        Me.BtnI_SortASC.BeginGroup=True
        Me.BtnI_SortASC.Checked=True
        Me.BtnI_SortASC.Image = Global.ProStruktura.My.Resources.Resources.MSO2010_SortDialogClassic
        Me.BtnI_SortASC.Name = "BtnI_SortASC"
        Me.BtnI_SortASC.OptionGroup = "sort"
        Me.BtnI_SortASC.Text = "Aufsteigend sortieren"
        Me.BtnI_SortASC.Tooltip = "Aufsteigend sortieren"
        '
        'BtnI_SortDESC
        '
        Me.BtnI_SortDESC.AutoCheckOnClick=True
        Me.BtnI_SortDESC.Image = Global.ProStruktura.My.Resources.Resources.MSO2010_SortDown
        Me.BtnI_SortDESC.Name = "BtnI_SortDESC"
        Me.BtnI_SortDESC.OptionGroup = "sort"
        Me.BtnI_SortDESC.Text = "Absteigend sortieren"
        Me.BtnI_SortDESC.Tooltip = "Absteigend sortieren"
        '
        'BtnI_Refresh
        '
        Me.BtnI_Refresh.BeginGroup=True
        Me.BtnI_Refresh.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_Refresh.Image = Global.ProStruktura.My.Resources.Resources.refresh_blue_16
        Me.BtnI_Refresh.Name = "BtnI_Refresh"
        Me.BtnI_Refresh.Text = "neu laden"
        '
        'BtnI_Close
        '
        Me.BtnI_Close.BeginGroup=True
        Me.BtnI_Close.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnI_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.BtnI_Close.Name = "BtnI_Close"
        Me.BtnI_Close.Text = "schliessen"
        '
        'frmShowHistory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(847, 262)
        Me.Controls.Add(Me.Lvw_ListOrderHistory)
        Me.Controls.Add(Me.Lbl_Headline)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(500, 300)
        Me.Name = "frmShowHistory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Auftrags-History"
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Lbl_Headline As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lvw_ListOrderHistory As DevComponents.DotNetBar.Controls.ListViewEx
    Friend WithEvents Col_Date As ColumnHeader
    Friend WithEvents Col_host As ColumnHeader
    Friend WithEvents Col_user As ColumnHeader
    Friend WithEvents Col_action As ColumnHeader
    Friend WithEvents Col_infos As ColumnHeader
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents LblI_Info As DevComponents.DotNetBar.LabelItem
    Friend WithEvents BtnI_Refresh As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents BtnI_Close As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents BtnI_SortASC As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents BtnI_SortDESC As DevComponents.DotNetBar.ButtonItem
End Class
