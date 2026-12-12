<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TitleLabel = New Label()
        MenuStrip1 = New MenuStrip()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        ResetToolStripMenuItem = New ToolStripMenuItem()
        KeluarToolStripMenuItem = New ToolStripMenuItem()
        TentangAplikasiToolStripMenuItem = New ToolStripMenuItem()
        Label1 = New Label()
        IpClassGroupBox = New GroupBox()
        ClassCRadioButton = New RadioButton()
        ClassBRadioButton = New RadioButton()
        ClassARadioButton = New RadioButton()
        AnyClassRadioButton = New RadioButton()
        IpAddressLabel = New Label()
        IpAddressTextBox = New TextBox()
        Label2 = New Label()
        IpPrefixComboBox = New ComboBox()
        ColorDialog1 = New ColorDialog()
        CalculateSubnetButton = New Button()
        CopyResultsButton = New Button()
        ResultsPanel = New Panel()
        ResultsHeadingLabel = New Label()
        IpTypeBadgeLabel = New Label()
        ResultsGrid = New TableLayoutPanel()
        IpCidrPanel = New Panel()
        IpCidrCaptionLabel = New Label()
        IpCidrValueLabel = New Label()
        SubnetMaskPanel = New Panel()
        SubnetMaskCaptionLabel = New Label()
        SubnetMaskValueLabel = New Label()
        NetworkAddressPanel = New Panel()
        NetworkAddressCaptionLabel = New Label()
        NetworkAddressValueLabel = New Label()
        BroadcastAddressPanel = New Panel()
        BroadcastAddressCaptionLabel = New Label()
        BroadcastAddressValueLabel = New Label()
        FirstHostPanel = New Panel()
        FirstHostCaptionLabel = New Label()
        FirstHostValueLabel = New Label()
        LastHostPanel = New Panel()
        LastHostCaptionLabel = New Label()
        LastHostValueLabel = New Label()
        TotalIpPanel = New Panel()
        TotalIpCaptionLabel = New Label()
        TotalIpValueLabel = New Label()
        ValidHostsPanel = New Panel()
        ValidHostsCaptionLabel = New Label()
        ValidHostsValueLabel = New Label()
        IpTypePanel = New Panel()
        IpTypeCaptionLabel = New Label()
        IpTypeValueLabel = New Label()
        IpClassPanel = New Panel()
        IpClassCaptionLabel = New Label()
        IpClassValueLabel = New Label()
        ResultsPanel.SuspendLayout()
        ResultsGrid.SuspendLayout()
        IpCidrPanel.SuspendLayout()
        SubnetMaskPanel.SuspendLayout()
        NetworkAddressPanel.SuspendLayout()
        BroadcastAddressPanel.SuspendLayout()
        FirstHostPanel.SuspendLayout()
        LastHostPanel.SuspendLayout()
        TotalIpPanel.SuspendLayout()
        ValidHostsPanel.SuspendLayout()
        IpTypePanel.SuspendLayout()
        IpClassPanel.SuspendLayout()
        MenuStrip1.SuspendLayout()
        IpClassGroupBox.SuspendLayout()
        SuspendLayout()
        ' 
        ' TitleLabel
        ' 
        TitleLabel.Dock = DockStyle.Top
        TitleLabel.Font = New Font("Fira Code", 18.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TitleLabel.Location = New Point(0, 28)
        TitleLabel.Name = "TitleLabel"
        TitleLabel.Size = New Size(800, 60)
        TitleLabel.TabIndex = 0
        TitleLabel.Text = "Kalkulator Subnet IPv4"
        TitleLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ToolStripMenuItem1, TentangAplikasiToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 28)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {ResetToolStripMenuItem, KeluarToolStripMenuItem})
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(97, 24)
        ToolStripMenuItem1.Text = "Pengaturan"
        ' 
        ' ResetToolStripMenuItem
        ' 
        ResetToolStripMenuItem.Name = "ResetToolStripMenuItem"
        ResetToolStripMenuItem.Size = New Size(134, 26)
        ResetToolStripMenuItem.Text = "Reset"
        ' 
        ' KeluarToolStripMenuItem
        ' 
        KeluarToolStripMenuItem.Name = "KeluarToolStripMenuItem"
        KeluarToolStripMenuItem.Size = New Size(134, 26)
        KeluarToolStripMenuItem.Text = "Keluar"
        ' 
        ' TentangAplikasiToolStripMenuItem
        ' 
        TentangAplikasiToolStripMenuItem.Name = "TentangAplikasiToolStripMenuItem"
        TentangAplikasiToolStripMenuItem.Size = New Size(132, 24)
        TentangAplikasiToolStripMenuItem.Text = "Tentang Aplikasi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 109)
        Label1.Name = "Label1"
        Label1.Size = New Size(102, 20)
        Label1.TabIndex = 3
        Label1.Text = "Network Class"
        ' 
        ' IpClassGroupBox
        ' 
        IpClassGroupBox.Controls.Add(ClassCRadioButton)
        IpClassGroupBox.Controls.Add(ClassBRadioButton)
        IpClassGroupBox.Controls.Add(ClassARadioButton)
        IpClassGroupBox.Controls.Add(AnyClassRadioButton)
        IpClassGroupBox.Location = New Point(120, 91)
        IpClassGroupBox.Name = "IpClassGroupBox"
        IpClassGroupBox.Size = New Size(250, 48)
        IpClassGroupBox.TabIndex = 4
        IpClassGroupBox.TabStop = False
        ' 
        ' ClassCRadioButton
        ' 
        ClassCRadioButton.AutoSize = True
        ClassCRadioButton.Location = New Point(178, 18)
        ClassCRadioButton.Name = "ClassCRadioButton"
        ClassCRadioButton.Size = New Size(39, 24)
        ClassCRadioButton.TabIndex = 3
        ClassCRadioButton.TabStop = True
        ClassCRadioButton.Text = "C"
        ClassCRadioButton.UseVisualStyleBackColor = True
        ' 
        ' ClassBRadioButton
        ' 
        ClassBRadioButton.AutoSize = True
        ClassBRadioButton.Location = New Point(133, 18)
        ClassBRadioButton.Name = "ClassBRadioButton"
        ClassBRadioButton.Size = New Size(39, 24)
        ClassBRadioButton.TabIndex = 2
        ClassBRadioButton.TabStop = True
        ClassBRadioButton.Text = "B"
        ClassBRadioButton.UseVisualStyleBackColor = True
        ' 
        ' ClassARadioButton
        ' 
        ClassARadioButton.AutoSize = True
        ClassARadioButton.Location = New Point(87, 18)
        ClassARadioButton.Name = "ClassARadioButton"
        ClassARadioButton.Size = New Size(40, 24)
        ClassARadioButton.TabIndex = 1
        ClassARadioButton.TabStop = True
        ClassARadioButton.Text = "A"
        ClassARadioButton.UseVisualStyleBackColor = True
        ' 
        ' AnyClassRadioButton
        ' 
        AnyClassRadioButton.AutoSize = True
        AnyClassRadioButton.Location = New Point(6, 18)
        AnyClassRadioButton.Name = "AnyClassRadioButton"
        AnyClassRadioButton.Size = New Size(75, 24)
        AnyClassRadioButton.TabIndex = 0
        AnyClassRadioButton.TabStop = True
        AnyClassRadioButton.Text = "Semua"
        AnyClassRadioButton.UseVisualStyleBackColor = True
        ' 
        ' IpAddressLabel
        ' 
        IpAddressLabel.AutoSize = True
        IpAddressLabel.Location = New Point(12, 148)
        IpAddressLabel.Name = "IpAddressLabel"
        IpAddressLabel.Size = New Size(79, 20)
        IpAddressLabel.TabIndex = 5
        IpAddressLabel.Text = "Ip Address"
        ' 
        ' IpAddressTextBox
        ' 
        IpAddressTextBox.Location = New Point(120, 145)
        IpAddressTextBox.Name = "IpAddressTextBox"
        IpAddressTextBox.Size = New Size(250, 27)
        IpAddressTextBox.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 192)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 20)
        Label2.TabIndex = 7
        Label2.Text = "Prefix"
        ' 
        ' IpPrefixComboBox
        ' 
        IpPrefixComboBox.FormattingEnabled = True
        IpPrefixComboBox.Location = New Point(120, 192)
        IpPrefixComboBox.Name = "IpPrefixComboBox"
        IpPrefixComboBox.Size = New Size(250, 28)
        IpPrefixComboBox.TabIndex = 8
        ' 
        ' CalculateSubnetButton
        ' 
        CalculateSubnetButton.Location = New Point(120, 248)
        CalculateSubnetButton.Name = "CalculateSubnetButton"
        CalculateSubnetButton.Size = New Size(250, 29)
        CalculateSubnetButton.TabIndex = 9
        CalculateSubnetButton.Text = "Hitung Subnet"
        CalculateSubnetButton.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        ' ResultsPanel
        ResultsPanel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ResultsPanel.Location = New Point(400, 100)
        ResultsPanel.Name = "ResultsPanel"
        ResultsPanel.Size = New Size(644, 490)
        ResultsPanel.TabIndex = 10
        ResultsPanel.Controls.Add(ResultsHeadingLabel)
        ResultsPanel.Controls.Add(IpTypeBadgeLabel)
        ResultsPanel.Controls.Add(ResultsGrid)
        ResultsHeadingLabel.AutoSize = True
        ResultsHeadingLabel.Location = New Point(0, 4)
        ResultsHeadingLabel.Name = "ResultsHeadingLabel"
        ResultsHeadingLabel.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        ResultsHeadingLabel.Text = "Hasil Perhitungan"
        IpTypeBadgeLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        IpTypeBadgeLabel.Location = New Point(514, 0)
        IpTypeBadgeLabel.Size = New Size(130, 28)
        IpTypeBadgeLabel.Name = "IpTypeBadgeLabel"
        IpTypeBadgeLabel.BorderStyle = BorderStyle.FixedSingle
        IpTypeBadgeLabel.BackColor = Color.FromArgb(220, 252, 231)
        IpTypeBadgeLabel.ForeColor = Color.FromArgb(4, 120, 87)
        IpTypeBadgeLabel.TextAlign = ContentAlignment.MiddleCenter
        IpTypeBadgeLabel.Text = "-"
        ResultsGrid.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ResultsGrid.Location = New Point(0, 40)
        ResultsGrid.Name = "ResultsGrid"
        ResultsGrid.Size = New Size(644, 440)
        ResultsGrid.ColumnCount = 2
        ResultsGrid.RowCount = 5
        ResultsGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        ResultsGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        ResultsGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ResultsGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ResultsGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ResultsGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ResultsGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ' IpCidrPanel
        ResultsGrid.Controls.Add(IpCidrPanel, 0, 0)
        IpCidrPanel.Name = "IpCidrPanel"
        IpCidrPanel.Dock = DockStyle.Fill
        IpCidrPanel.Margin = New Padding(0, 0, 6, 12)
        IpCidrPanel.BorderStyle = BorderStyle.FixedSingle
        IpCidrPanel.BackColor = Color.FromArgb(247, 249, 251)
        IpCidrPanel.Controls.Add(IpCidrCaptionLabel)
        IpCidrPanel.Controls.Add(IpCidrValueLabel)
        IpCidrCaptionLabel.Name = "IpCidrCaptionLabel"
        IpCidrCaptionLabel.Location = New Point(12, 10)
        IpCidrCaptionLabel.Size = New Size(280, 20)
        IpCidrCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpCidrCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        IpCidrCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        IpCidrCaptionLabel.Text = "IP / CIDR"
        IpCidrValueLabel.Name = "IpCidrValueLabel"
        IpCidrValueLabel.Location = New Point(12, 34)
        IpCidrValueLabel.Size = New Size(280, 26)
        IpCidrValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpCidrValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        IpCidrValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        IpCidrValueLabel.Text = "-"
        ' SubnetMaskPanel
        ResultsGrid.Controls.Add(SubnetMaskPanel, 1, 0)
        SubnetMaskPanel.Name = "SubnetMaskPanel"
        SubnetMaskPanel.Dock = DockStyle.Fill
        SubnetMaskPanel.Margin = New Padding(6, 0, 0, 12)
        SubnetMaskPanel.BorderStyle = BorderStyle.FixedSingle
        SubnetMaskPanel.BackColor = Color.FromArgb(247, 249, 251)
        SubnetMaskPanel.Controls.Add(SubnetMaskCaptionLabel)
        SubnetMaskPanel.Controls.Add(SubnetMaskValueLabel)
        SubnetMaskCaptionLabel.Name = "SubnetMaskCaptionLabel"
        SubnetMaskCaptionLabel.Location = New Point(12, 10)
        SubnetMaskCaptionLabel.Size = New Size(280, 20)
        SubnetMaskCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SubnetMaskCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        SubnetMaskCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        SubnetMaskCaptionLabel.Text = "SUBNET MASK"
        SubnetMaskValueLabel.Name = "SubnetMaskValueLabel"
        SubnetMaskValueLabel.Location = New Point(12, 34)
        SubnetMaskValueLabel.Size = New Size(280, 26)
        SubnetMaskValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SubnetMaskValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        SubnetMaskValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        SubnetMaskValueLabel.Text = "-"
        ' NetworkAddressPanel
        ResultsGrid.Controls.Add(NetworkAddressPanel, 0, 1)
        NetworkAddressPanel.Name = "NetworkAddressPanel"
        NetworkAddressPanel.Dock = DockStyle.Fill
        NetworkAddressPanel.Margin = New Padding(0, 0, 6, 12)
        NetworkAddressPanel.BorderStyle = BorderStyle.FixedSingle
        NetworkAddressPanel.BackColor = Color.FromArgb(247, 249, 251)
        NetworkAddressPanel.Controls.Add(NetworkAddressCaptionLabel)
        NetworkAddressPanel.Controls.Add(NetworkAddressValueLabel)
        NetworkAddressCaptionLabel.Name = "NetworkAddressCaptionLabel"
        NetworkAddressCaptionLabel.Location = New Point(12, 10)
        NetworkAddressCaptionLabel.Size = New Size(280, 20)
        NetworkAddressCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        NetworkAddressCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        NetworkAddressCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        NetworkAddressCaptionLabel.Text = "NETWORK ADDRESS"
        NetworkAddressValueLabel.Name = "NetworkAddressValueLabel"
        NetworkAddressValueLabel.Location = New Point(12, 34)
        NetworkAddressValueLabel.Size = New Size(280, 26)
        NetworkAddressValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        NetworkAddressValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        NetworkAddressValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        NetworkAddressValueLabel.Text = "-"
        ' BroadcastAddressPanel
        ResultsGrid.Controls.Add(BroadcastAddressPanel, 1, 1)
        BroadcastAddressPanel.Name = "BroadcastAddressPanel"
        BroadcastAddressPanel.Dock = DockStyle.Fill
        BroadcastAddressPanel.Margin = New Padding(6, 0, 0, 12)
        BroadcastAddressPanel.BorderStyle = BorderStyle.FixedSingle
        BroadcastAddressPanel.BackColor = Color.FromArgb(247, 249, 251)
        BroadcastAddressPanel.Controls.Add(BroadcastAddressCaptionLabel)
        BroadcastAddressPanel.Controls.Add(BroadcastAddressValueLabel)
        BroadcastAddressCaptionLabel.Name = "BroadcastAddressCaptionLabel"
        BroadcastAddressCaptionLabel.Location = New Point(12, 10)
        BroadcastAddressCaptionLabel.Size = New Size(280, 20)
        BroadcastAddressCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BroadcastAddressCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        BroadcastAddressCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        BroadcastAddressCaptionLabel.Text = "BROADCAST ADDRESS"
        BroadcastAddressValueLabel.Name = "BroadcastAddressValueLabel"
        BroadcastAddressValueLabel.Location = New Point(12, 34)
        BroadcastAddressValueLabel.Size = New Size(280, 26)
        BroadcastAddressValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BroadcastAddressValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        BroadcastAddressValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        BroadcastAddressValueLabel.Text = "-"
        ' FirstHostPanel
        ResultsGrid.Controls.Add(FirstHostPanel, 0, 2)
        FirstHostPanel.Name = "FirstHostPanel"
        FirstHostPanel.Dock = DockStyle.Fill
        FirstHostPanel.Margin = New Padding(0, 0, 6, 12)
        FirstHostPanel.BorderStyle = BorderStyle.FixedSingle
        FirstHostPanel.BackColor = Color.FromArgb(247, 249, 251)
        FirstHostPanel.Controls.Add(FirstHostCaptionLabel)
        FirstHostPanel.Controls.Add(FirstHostValueLabel)
        FirstHostCaptionLabel.Name = "FirstHostCaptionLabel"
        FirstHostCaptionLabel.Location = New Point(12, 10)
        FirstHostCaptionLabel.Size = New Size(280, 20)
        FirstHostCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        FirstHostCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        FirstHostCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        FirstHostCaptionLabel.Text = "HOST PERTAMA"
        FirstHostValueLabel.Name = "FirstHostValueLabel"
        FirstHostValueLabel.Location = New Point(12, 34)
        FirstHostValueLabel.Size = New Size(280, 26)
        FirstHostValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        FirstHostValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        FirstHostValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        FirstHostValueLabel.Text = "-"
        ' LastHostPanel
        ResultsGrid.Controls.Add(LastHostPanel, 1, 2)
        LastHostPanel.Name = "LastHostPanel"
        LastHostPanel.Dock = DockStyle.Fill
        LastHostPanel.Margin = New Padding(6, 0, 0, 12)
        LastHostPanel.BorderStyle = BorderStyle.FixedSingle
        LastHostPanel.BackColor = Color.FromArgb(247, 249, 251)
        LastHostPanel.Controls.Add(LastHostCaptionLabel)
        LastHostPanel.Controls.Add(LastHostValueLabel)
        LastHostCaptionLabel.Name = "LastHostCaptionLabel"
        LastHostCaptionLabel.Location = New Point(12, 10)
        LastHostCaptionLabel.Size = New Size(280, 20)
        LastHostCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        LastHostCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        LastHostCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        LastHostCaptionLabel.Text = "HOST TERAKHIR"
        LastHostValueLabel.Name = "LastHostValueLabel"
        LastHostValueLabel.Location = New Point(12, 34)
        LastHostValueLabel.Size = New Size(280, 26)
        LastHostValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        LastHostValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        LastHostValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        LastHostValueLabel.Text = "-"
        ' TotalIpPanel
        ResultsGrid.Controls.Add(TotalIpPanel, 0, 3)
        TotalIpPanel.Name = "TotalIpPanel"
        TotalIpPanel.Dock = DockStyle.Fill
        TotalIpPanel.Margin = New Padding(0, 0, 6, 12)
        TotalIpPanel.BorderStyle = BorderStyle.FixedSingle
        TotalIpPanel.BackColor = Color.FromArgb(247, 249, 251)
        TotalIpPanel.Controls.Add(TotalIpCaptionLabel)
        TotalIpPanel.Controls.Add(TotalIpValueLabel)
        TotalIpCaptionLabel.Name = "TotalIpCaptionLabel"
        TotalIpCaptionLabel.Location = New Point(12, 10)
        TotalIpCaptionLabel.Size = New Size(280, 20)
        TotalIpCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TotalIpCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        TotalIpCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        TotalIpCaptionLabel.Text = "TOTAL IP"
        TotalIpValueLabel.Name = "TotalIpValueLabel"
        TotalIpValueLabel.Location = New Point(12, 34)
        TotalIpValueLabel.Size = New Size(280, 26)
        TotalIpValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TotalIpValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        TotalIpValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        TotalIpValueLabel.Text = "-"
        ' ValidHostsPanel
        ResultsGrid.Controls.Add(ValidHostsPanel, 1, 3)
        ValidHostsPanel.Name = "ValidHostsPanel"
        ValidHostsPanel.Dock = DockStyle.Fill
        ValidHostsPanel.Margin = New Padding(6, 0, 0, 12)
        ValidHostsPanel.BorderStyle = BorderStyle.FixedSingle
        ValidHostsPanel.BackColor = Color.FromArgb(247, 249, 251)
        ValidHostsPanel.Controls.Add(ValidHostsCaptionLabel)
        ValidHostsPanel.Controls.Add(ValidHostsValueLabel)
        ValidHostsCaptionLabel.Name = "ValidHostsCaptionLabel"
        ValidHostsCaptionLabel.Location = New Point(12, 10)
        ValidHostsCaptionLabel.Size = New Size(280, 20)
        ValidHostsCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ValidHostsCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        ValidHostsCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        ValidHostsCaptionLabel.Text = "HOST VALID"
        ValidHostsValueLabel.Name = "ValidHostsValueLabel"
        ValidHostsValueLabel.Location = New Point(12, 34)
        ValidHostsValueLabel.Size = New Size(280, 26)
        ValidHostsValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ValidHostsValueLabel.Font = New Font("Consolas", 11.0F, FontStyle.Regular)
        ValidHostsValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        ValidHostsValueLabel.Text = "-"
        ' IpTypePanel
        ResultsGrid.Controls.Add(IpTypePanel, 0, 4)
        IpTypePanel.Name = "IpTypePanel"
        IpTypePanel.Dock = DockStyle.Fill
        IpTypePanel.Margin = New Padding(0, 0, 6, 12)
        IpTypePanel.BorderStyle = BorderStyle.FixedSingle
        IpTypePanel.BackColor = Color.FromArgb(247, 249, 251)
        IpTypePanel.Controls.Add(IpTypeCaptionLabel)
        IpTypePanel.Controls.Add(IpTypeValueLabel)
        IpTypeCaptionLabel.Name = "IpTypeCaptionLabel"
        IpTypeCaptionLabel.Location = New Point(12, 10)
        IpTypeCaptionLabel.Size = New Size(280, 20)
        IpTypeCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpTypeCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        IpTypeCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        IpTypeCaptionLabel.Text = "JENIS IP"
        IpTypeValueLabel.Name = "IpTypeValueLabel"
        IpTypeValueLabel.Location = New Point(12, 34)
        IpTypeValueLabel.Size = New Size(280, 26)
        IpTypeValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpTypeValueLabel.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        IpTypeValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        IpTypeValueLabel.Text = "-"
        ' IpClassPanel
        ResultsGrid.Controls.Add(IpClassPanel, 1, 4)
        IpClassPanel.Name = "IpClassPanel"
        IpClassPanel.Dock = DockStyle.Fill
        IpClassPanel.Margin = New Padding(6, 0, 0, 12)
        IpClassPanel.BorderStyle = BorderStyle.FixedSingle
        IpClassPanel.BackColor = Color.FromArgb(247, 249, 251)
        IpClassPanel.Controls.Add(IpClassCaptionLabel)
        IpClassPanel.Controls.Add(IpClassValueLabel)
        IpClassCaptionLabel.Name = "IpClassCaptionLabel"
        IpClassCaptionLabel.Location = New Point(12, 10)
        IpClassCaptionLabel.Size = New Size(280, 20)
        IpClassCaptionLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpClassCaptionLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        IpClassCaptionLabel.ForeColor = Color.FromArgb(100, 116, 139)
        IpClassCaptionLabel.Text = "IP CLASS"
        IpClassValueLabel.Name = "IpClassValueLabel"
        IpClassValueLabel.Location = New Point(12, 34)
        IpClassValueLabel.Size = New Size(280, 26)
        IpClassValueLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        IpClassValueLabel.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        IpClassValueLabel.ForeColor = Color.FromArgb(15, 23, 42)
        IpClassValueLabel.Text = "-"
        ' CopyResultsButton
        CopyResultsButton.Enabled = False
        CopyResultsButton.Location = New Point(120, 289)
        CopyResultsButton.Name = "CopyResultsButton"
        CopyResultsButton.Size = New Size(250, 29)
        CopyResultsButton.TabIndex = 11
        CopyResultsButton.Text = "Salin Hasil"
        CopyResultsButton.UseVisualStyleBackColor = True
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1060, 610)
        MinimumSize = New Size(1076, 649)
        Controls.Add(ResultsPanel)
        Controls.Add(CopyResultsButton)
        Controls.Add(CalculateSubnetButton)
        Controls.Add(IpPrefixComboBox)
        Controls.Add(Label2)
        Controls.Add(IpAddressTextBox)
        Controls.Add(IpAddressLabel)
        Controls.Add(IpClassGroupBox)
        Controls.Add(Label1)
        Controls.Add(TitleLabel)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "Kalkulator Subnet IPv4"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        IpClassGroupBox.ResumeLayout(False)
        IpClassGroupBox.PerformLayout()
        IpCidrPanel.ResumeLayout(False)
        SubnetMaskPanel.ResumeLayout(False)
        NetworkAddressPanel.ResumeLayout(False)
        BroadcastAddressPanel.ResumeLayout(False)
        FirstHostPanel.ResumeLayout(False)
        LastHostPanel.ResumeLayout(False)
        TotalIpPanel.ResumeLayout(False)
        ValidHostsPanel.ResumeLayout(False)
        IpTypePanel.ResumeLayout(False)
        IpClassPanel.ResumeLayout(False)
        ResultsGrid.ResumeLayout(False)
        ResultsPanel.ResumeLayout(False)
        ResultsPanel.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TitleLabel As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ResetToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TentangAplikasiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents IpClassGroupBox As GroupBox
    Friend WithEvents AnyClassRadioButton As RadioButton
    Friend WithEvents ClassARadioButton As RadioButton
    Friend WithEvents ClassBRadioButton As RadioButton
    Friend WithEvents ClassCRadioButton As RadioButton
    Friend WithEvents IpAddressLabel As Label
    Friend WithEvents IpAddressTextBox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents IpPrefixComboBox As ComboBox
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents CalculateSubnetButton As Button
    Friend WithEvents CopyResultsButton As Button

    Friend WithEvents ResultsPanel As Panel
    Friend WithEvents ResultsHeadingLabel As Label
    Friend WithEvents IpTypeBadgeLabel As Label
    Friend WithEvents ResultsGrid As TableLayoutPanel
    Friend WithEvents IpCidrPanel As Panel
    Friend WithEvents IpCidrCaptionLabel As Label
    Friend WithEvents IpCidrValueLabel As Label
    Friend WithEvents SubnetMaskPanel As Panel
    Friend WithEvents SubnetMaskCaptionLabel As Label
    Friend WithEvents SubnetMaskValueLabel As Label
    Friend WithEvents NetworkAddressPanel As Panel
    Friend WithEvents NetworkAddressCaptionLabel As Label
    Friend WithEvents NetworkAddressValueLabel As Label
    Friend WithEvents BroadcastAddressPanel As Panel
    Friend WithEvents BroadcastAddressCaptionLabel As Label
    Friend WithEvents BroadcastAddressValueLabel As Label
    Friend WithEvents FirstHostPanel As Panel
    Friend WithEvents FirstHostCaptionLabel As Label
    Friend WithEvents FirstHostValueLabel As Label
    Friend WithEvents LastHostPanel As Panel
    Friend WithEvents LastHostCaptionLabel As Label
    Friend WithEvents LastHostValueLabel As Label
    Friend WithEvents TotalIpPanel As Panel
    Friend WithEvents TotalIpCaptionLabel As Label
    Friend WithEvents TotalIpValueLabel As Label
    Friend WithEvents ValidHostsPanel As Panel
    Friend WithEvents ValidHostsCaptionLabel As Label
    Friend WithEvents ValidHostsValueLabel As Label
    Friend WithEvents IpTypePanel As Panel
    Friend WithEvents IpTypeCaptionLabel As Label
    Friend WithEvents IpTypeValueLabel As Label
    Friend WithEvents IpClassPanel As Panel
    Friend WithEvents IpClassCaptionLabel As Label
    Friend WithEvents IpClassValueLabel As Label

End Class
