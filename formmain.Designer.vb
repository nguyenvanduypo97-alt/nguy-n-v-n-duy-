<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formmain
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formmain))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MENUSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HỆTHỐNGToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.THOÁTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QUẢNLÝToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QUẢNLÝNHÂNVIÊNToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QUẢNLÝPHÒNGBANToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BảngLươngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MENUSToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(633, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MENUSToolStripMenuItem
        '
        Me.MENUSToolStripMenuItem.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.MENUSToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HỆTHỐNGToolStripMenuItem, Me.QUẢNLÝToolStripMenuItem})
        Me.MENUSToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MENUSToolStripMenuItem.Name = "MENUSToolStripMenuItem"
        Me.MENUSToolStripMenuItem.Size = New System.Drawing.Size(129, 29)
        Me.MENUSToolStripMenuItem.Text = "MENUSTRIP:"
        '
        'HỆTHỐNGToolStripMenuItem
        '
        Me.HỆTHỐNGToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.THOÁTToolStripMenuItem})
        Me.HỆTHỐNGToolStripMenuItem.Name = "HỆTHỐNGToolStripMenuItem"
        Me.HỆTHỐNGToolStripMenuItem.Size = New System.Drawing.Size(180, 30)
        Me.HỆTHỐNGToolStripMenuItem.Text = "HỆ THỐNG"
        '
        'THOÁTToolStripMenuItem
        '
        Me.THOÁTToolStripMenuItem.Name = "THOÁTToolStripMenuItem"
        Me.THOÁTToolStripMenuItem.Size = New System.Drawing.Size(142, 30)
        Me.THOÁTToolStripMenuItem.Text = "THOÁT"
        '
        'QUẢNLÝToolStripMenuItem
        '
        Me.QUẢNLÝToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.QUẢNLÝNHÂNVIÊNToolStripMenuItem, Me.QUẢNLÝPHÒNGBANToolStripMenuItem, Me.BảngLươngToolStripMenuItem})
        Me.QUẢNLÝToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QUẢNLÝToolStripMenuItem.Name = "QUẢNLÝToolStripMenuItem"
        Me.QUẢNLÝToolStripMenuItem.Size = New System.Drawing.Size(180, 30)
        Me.QUẢNLÝToolStripMenuItem.Text = "QUẢN LÝ"
        '
        'QUẢNLÝNHÂNVIÊNToolStripMenuItem
        '
        Me.QUẢNLÝNHÂNVIÊNToolStripMenuItem.Name = "QUẢNLÝNHÂNVIÊNToolStripMenuItem"
        Me.QUẢNLÝNHÂNVIÊNToolStripMenuItem.Size = New System.Drawing.Size(191, 30)
        Me.QUẢNLÝNHÂNVIÊNToolStripMenuItem.Text = "NHÂN VIÊN"
        '
        'QUẢNLÝPHÒNGBANToolStripMenuItem
        '
        Me.QUẢNLÝPHÒNGBANToolStripMenuItem.Name = "QUẢNLÝPHÒNGBANToolStripMenuItem"
        Me.QUẢNLÝPHÒNGBANToolStripMenuItem.Size = New System.Drawing.Size(191, 30)
        Me.QUẢNLÝPHÒNGBANToolStripMenuItem.Text = "PHÒNG BAN"
        '
        'BảngLươngToolStripMenuItem
        '
        Me.BảngLươngToolStripMenuItem.Name = "BảngLươngToolStripMenuItem"
        Me.BảngLươngToolStripMenuItem.Size = New System.Drawing.Size(191, 30)
        Me.BảngLươngToolStripMenuItem.Text = "Bảng Lương"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(69, 41)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(527, 31)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "CHƯƠNG TRÌNH QUẢN LÝ NHÂN VIÊN"
        '
        'formmain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(633, 375)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "formmain"
        Me.Text = "Form1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MENUSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HỆTHỐNGToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents THOÁTToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QUẢNLÝToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QUẢNLÝNHÂNVIÊNToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QUẢNLÝPHÒNGBANToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents Label1 As Label
    Friend WithEvents BảngLươngToolStripMenuItem As ToolStripMenuItem
End Class
