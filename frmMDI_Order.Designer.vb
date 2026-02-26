<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMDI_Order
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMDI_Order))
        Me.GroupPanel1 = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_CreateNewOrder = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_NewOrderCustomer = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Cbb_NewOrderOffice = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.LabelX23 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Close = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.SplitContainer_Order = New System.Windows.Forms.SplitContainer()
        Me.GroupPanel1.SuspendLayout
        CType(Me.SplitContainer_Order,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer_Order.Panel1.SuspendLayout
        Me.SplitContainer_Order.Panel2.SuspendLayout
        Me.SplitContainer_Order.SuspendLayout
        Me.SuspendLayout
        '
        'GroupPanel1
        '
        Me.GroupPanel1.BackColor = System.Drawing.Color.Transparent
        Me.GroupPanel1.CanvasColor = System.Drawing.SystemColors.Control
        Me.GroupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.GroupPanel1.Controls.Add(Me.Btn_CreateNewOrder)
        Me.GroupPanel1.Controls.Add(Me.LabelX3)
        Me.GroupPanel1.Controls.Add(Me.Cbb_NewOrderCustomer)
        Me.GroupPanel1.Controls.Add(Me.LabelX13)
        Me.GroupPanel1.Controls.Add(Me.LabelX1)
        Me.GroupPanel1.Controls.Add(Me.Cbb_NewOrderOffice)
        Me.GroupPanel1.Controls.Add(Me.LabelX23)
        Me.GroupPanel1.DisabledBackColor = System.Drawing.Color.Empty
        Me.GroupPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupPanel1.Location = New System.Drawing.Point(3, 3)
        Me.GroupPanel1.Name = "GroupPanel1"
        Me.GroupPanel1.Padding = New System.Windows.Forms.Padding(5)
        Me.GroupPanel1.Size = New System.Drawing.Size(249, 275)
        '
        '
        '
        Me.GroupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GroupPanel1.Style.BackColorGradientAngle = 90
        Me.GroupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GroupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderBottomWidth = 1
        Me.GroupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GroupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderLeftWidth = 1
        Me.GroupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderRightWidth = 1
        Me.GroupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderTopWidth = 1
        Me.GroupPanel1.Style.CornerDiameter = 4
        Me.GroupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GroupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GroupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GroupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GroupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GroupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GroupPanel1.TabIndex = 2
        Me.GroupPanel1.Text = "neuen Auftrag erstellen:"
        '
        'Btn_CreateNewOrder
        '
        Me.Btn_CreateNewOrder.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_CreateNewOrder.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_CreateNewOrder.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_CreateNewOrder.Image = Global.ProStruktura.My.Resources.Resources.label_blue_new_16
        Me.Btn_CreateNewOrder.Location = New System.Drawing.Point(5, 107)
        Me.Btn_CreateNewOrder.Name = "Btn_CreateNewOrder"
        Me.Btn_CreateNewOrder.Size = New System.Drawing.Size(233, 23)
        Me.Btn_CreateNewOrder.TabIndex = 4
        Me.Btn_CreateNewOrder.Text = "erstellen."
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX3.Location = New System.Drawing.Point(5, 97)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(233, 10)
        Me.LabelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX3.TabIndex = 6
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Cbb_NewOrderCustomer
        '
        Me.Cbb_NewOrderCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_NewOrderCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_NewOrderCustomer.DisplayMember = "Text"
        Me.Cbb_NewOrderCustomer.Dock = System.Windows.Forms.DockStyle.Top
        Me.Cbb_NewOrderCustomer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_NewOrderCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_NewOrderCustomer.FormattingEnabled = true
        Me.Cbb_NewOrderCustomer.ItemHeight = 15
        Me.Cbb_NewOrderCustomer.Location = New System.Drawing.Point(5, 76)
        Me.Cbb_NewOrderCustomer.Name = "Cbb_NewOrderCustomer"
        Me.Cbb_NewOrderCustomer.Size = New System.Drawing.Size(233, 21)
        Me.Cbb_NewOrderCustomer.Sorted = true
        Me.Cbb_NewOrderCustomer.TabIndex = 3
        Me.Cbb_NewOrderCustomer.WatermarkText = "Kunde auswählen"
        '
        'LabelX13
        '
        Me.LabelX13.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX13.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX13.Location = New System.Drawing.Point(5, 56)
        Me.LabelX13.Name = "LabelX13"
        Me.LabelX13.Size = New System.Drawing.Size(233, 20)
        Me.LabelX13.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX13.TabIndex = 2
        Me.LabelX13.Text = "für Kunde:"
        Me.LabelX13.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX1.Location = New System.Drawing.Point(5, 46)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(233, 10)
        Me.LabelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX1.TabIndex = 5
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Cbb_NewOrderOffice
        '
        Me.Cbb_NewOrderOffice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Cbb_NewOrderOffice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Cbb_NewOrderOffice.DisplayMember = "Text"
        Me.Cbb_NewOrderOffice.Dock = System.Windows.Forms.DockStyle.Top
        Me.Cbb_NewOrderOffice.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Cbb_NewOrderOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbb_NewOrderOffice.FormattingEnabled = true
        Me.Cbb_NewOrderOffice.ItemHeight = 15
        Me.Cbb_NewOrderOffice.Location = New System.Drawing.Point(5, 25)
        Me.Cbb_NewOrderOffice.Name = "Cbb_NewOrderOffice"
        Me.Cbb_NewOrderOffice.Size = New System.Drawing.Size(233, 21)
        Me.Cbb_NewOrderOffice.Sorted = true
        Me.Cbb_NewOrderOffice.TabIndex = 1
        Me.Cbb_NewOrderOffice.WatermarkText = "Niederlassung auswählen"
        '
        'LabelX23
        '
        Me.LabelX23.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX23.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX23.Location = New System.Drawing.Point(5, 5)
        Me.LabelX23.Name = "LabelX23"
        Me.LabelX23.Size = New System.Drawing.Size(233, 20)
        Me.LabelX23.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX23.TabIndex = 0
        Me.LabelX23.Text = "Niederlassung:"
        Me.LabelX23.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Btn_Close
        '
        Me.Btn_Close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Close.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Btn_Close.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Close.Image = Global.ProStruktura.My.Resources.Resources.exit_16
        Me.Btn_Close.Location = New System.Drawing.Point(713, 3)
        Me.Btn_Close.Name = "Btn_Close"
        Me.Btn_Close.Size = New System.Drawing.Size(91, 23)
        Me.Btn_Close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Close.TabIndex = 15
        Me.Btn_Close.Text = "schliessen"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LabelX2.Location = New System.Drawing.Point(0, 0)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(807, 30)
        Me.LabelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.LabelX2.TabIndex = 4
        Me.LabelX2.Text = "Auftrag"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'SplitContainer_Order
        '
        Me.SplitContainer_Order.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer_Order.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer_Order.Location = New System.Drawing.Point(0, 30)
        Me.SplitContainer_Order.Name = "SplitContainer_Order"
        '
        'SplitContainer_Order.Panel1
        '
        Me.SplitContainer_Order.Panel1.Controls.Add(Me.GroupPanel1)
        Me.SplitContainer_Order.Panel1.Padding = New System.Windows.Forms.Padding(3)
        Me.SplitContainer_Order.Panel1MinSize = 200
        '
        'SplitContainer_Order.Panel2
        '
        Me.SplitContainer_Order.Panel2.Padding = New System.Windows.Forms.Padding(3)
        Me.SplitContainer_Order.Panel2MinSize = 350
        Me.SplitContainer_Order.Size = New System.Drawing.Size(807, 283)
        Me.SplitContainer_Order.SplitterDistance = 257
        Me.SplitContainer_Order.SplitterWidth = 6
        Me.SplitContainer_Order.TabIndex = 16
        '
        'frmMDI_Order
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96!, 96!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(807, 313)
        Me.ControlBox = false
        Me.Controls.Add(Me.SplitContainer_Order)
        Me.Controls.Add(Me.Btn_Close)
        Me.Controls.Add(Me.LabelX2)
        Me.DoubleBuffered = true
        Me.EnableGlass = false
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "frmMDI_Order"
        Me.ShowInTaskbar = false
        Me.Text = "Auftrag"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupPanel1.ResumeLayout(false)
        Me.SplitContainer_Order.Panel1.ResumeLayout(false)
        Me.SplitContainer_Order.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer_Order,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer_Order.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents GroupPanel1 As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents LabelX23 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Cbb_NewOrderOffice As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Cbb_NewOrderCustomer As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Btn_CreateNewOrder As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Close As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SplitContainer_Order As SplitContainer
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
End Class
