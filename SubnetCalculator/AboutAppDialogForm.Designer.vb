<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AboutAppDialogForm
    Inherits System.Windows.Forms.Form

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
        AboutAppTItleLabel = New Label()
        AppTitleLabel = New Label()
        Label1 = New Label()
        NimLabel = New Label()
        ClickableGithubLink = New Label()
        OkButton = New Button()
        SuspendLayout()
        ' 
        ' AboutAppTItleLabel
        ' 
        AboutAppTItleLabel.Dock = DockStyle.Top
        AboutAppTItleLabel.Font = New Font("Fira Code", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        AboutAppTItleLabel.Location = New Point(0, 0)
        AboutAppTItleLabel.Name = "AboutAppTItleLabel"
        AboutAppTItleLabel.Size = New Size(800, 78)
        AboutAppTItleLabel.TabIndex = 0
        AboutAppTItleLabel.Text = "Tentang Aplikasi"
        AboutAppTItleLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' AppTitleLabel
        ' 
        AppTitleLabel.Font = New Font("Fira Code", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        AppTitleLabel.Location = New Point(0, 78)
        AppTitleLabel.Name = "AppTitleLabel"
        AppTitleLabel.Size = New Size(788, 25)
        AppTitleLabel.TabIndex = 1
        AppTitleLabel.Text = "Kalkulator Subnetting"
        AppTitleLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Fira Code", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 119)
        Label1.Name = "Label1"
        Label1.Size = New Size(788, 70)
        Label1.TabIndex = 2
        Label1.Text = "Nama: Nabiel Izzullah Pansuri"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        Label1.UseCompatibleTextRendering = True
        ' 
        ' NimLabel
        ' 
        NimLabel.Font = New Font("Fira Code", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        NimLabel.Location = New Point(0, 189)
        NimLabel.Name = "NimLabel"
        NimLabel.Size = New Size(788, 87)
        NimLabel.TabIndex = 3
        NimLabel.Text = "NIM: 250401020113"
        NimLabel.TextAlign = ContentAlignment.MiddleCenter
        NimLabel.UseCompatibleTextRendering = True
        ' 
        ' ClickableGithubLink
        ' 
        ClickableGithubLink.Font = New Font("Fira Code", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ClickableGithubLink.Location = New Point(0, 322)
        ClickableGithubLink.Name = "ClickableGithubLink"
        ClickableGithubLink.Size = New Size(800, 119)
        ClickableGithubLink.TabIndex = 4
        ClickableGithubLink.Text = "Klik Disini Untuk Mengunjungi Profil Github"
        ClickableGithubLink.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' AboutApp
        ' 
        ' OkButton
        OkButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        OkButton.DialogResult = DialogResult.OK
        OkButton.Location = New Point(688, 452)
        OkButton.Name = "OkButton"
        OkButton.Size = New Size(100, 32)
        OkButton.TabIndex = 5
        OkButton.Text = "OK"
        OkButton.UseVisualStyleBackColor = True
        ' Dialog settings
        AcceptButton = OkButton
        CancelButton = OkButton
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 500)
        Controls.Add(OkButton)
        Controls.Add(ClickableGithubLink)
        Controls.Add(NimLabel)
        Controls.Add(Label1)
        Controls.Add(AppTitleLabel)
        Controls.Add(AboutAppTItleLabel)
        Name = "AboutApp"
        Text = "Tentang Aplikasi"
        ResumeLayout(False)
    End Sub

    Friend WithEvents OkButton As Button
    Friend WithEvents AboutAppTItleLabel As Label
    Friend WithEvents AppTitleLabel As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents NimLabel As Label
    Friend WithEvents ClickableGithubLink As Label
End Class
