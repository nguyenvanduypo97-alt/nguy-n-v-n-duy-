<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formbangluong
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
        Me.lable1 = New System.Windows.Forms.Label()
        Me.lable4 = New System.Windows.Forms.Label()
        Me.lable5 = New System.Windows.Forms.Label()
        Me.lable2 = New System.Windows.Forms.Label()
        Me.lable6 = New System.Windows.Forms.Label()
        Me.lable3 = New System.Windows.Forms.Label()
        Me.lable7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtMaNV = New System.Windows.Forms.TextBox()
        Me.txtTenNV = New System.Windows.Forms.TextBox()
        Me.txtLuongCoBan = New System.Windows.Forms.TextBox()
        Me.txtPhuCap = New System.Windows.Forms.TextBox()
        Me.txtThuong = New System.Windows.Forms.TextBox()
        Me.txtTienPhat = New System.Windows.Forms.TextBox()
        Me.txtLuongThucNhan = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.dgvLuong = New System.Windows.Forms.DataGridView()
        CType(Me.dgvLuong, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lable1
        '
        Me.lable1.AutoSize = True
        Me.lable1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable1.Location = New System.Drawing.Point(40, 41)
        Me.lable1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable1.Name = "lable1"
        Me.lable1.Size = New System.Drawing.Size(60, 19)
        Me.lable1.TabIndex = 0
        Me.lable1.Text = "MaNV:"
        '
        'lable4
        '
        Me.lable4.AutoSize = True
        Me.lable4.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable4.Location = New System.Drawing.Point(40, 203)
        Me.lable4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable4.Name = "lable4"
        Me.lable4.Size = New System.Drawing.Size(125, 19)
        Me.lable4.TabIndex = 0
        Me.lable4.Text = "LuongThucNhan:"
        '
        'lable5
        '
        Me.lable5.AutoSize = True
        Me.lable5.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable5.Location = New System.Drawing.Point(477, 35)
        Me.lable5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable5.Name = "lable5"
        Me.lable5.Size = New System.Drawing.Size(61, 19)
        Me.lable5.TabIndex = 0
        Me.lable5.Text = "TenNV:"
        '
        'lable2
        '
        Me.lable2.AutoSize = True
        Me.lable2.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable2.Location = New System.Drawing.Point(40, 85)
        Me.lable2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable2.Name = "lable2"
        Me.lable2.Size = New System.Drawing.Size(102, 19)
        Me.lable2.TabIndex = 0
        Me.lable2.Text = "LuongCoBan:"
        '
        'lable6
        '
        Me.lable6.AutoSize = True
        Me.lable6.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable6.Location = New System.Drawing.Point(477, 88)
        Me.lable6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable6.Name = "lable6"
        Me.lable6.Size = New System.Drawing.Size(66, 19)
        Me.lable6.TabIndex = 0
        Me.lable6.Text = "PhuCap:"
        '
        'lable3
        '
        Me.lable3.AutoSize = True
        Me.lable3.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable3.Location = New System.Drawing.Point(40, 145)
        Me.lable3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable3.Name = "lable3"
        Me.lable3.Size = New System.Drawing.Size(64, 19)
        Me.lable3.TabIndex = 0
        Me.lable3.Text = "Thuong:"
        '
        'lable7
        '
        Me.lable7.AutoSize = True
        Me.lable7.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lable7.Location = New System.Drawing.Point(480, 158)
        Me.lable7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lable7.Name = "lable7"
        Me.lable7.Size = New System.Drawing.Size(74, 19)
        Me.lable7.TabIndex = 0
        Me.lable7.Text = "TienPhat:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Blue
        Me.Label8.Location = New System.Drawing.Point(432, 0)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(154, 24)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "BẢNG LƯƠNG"
        '
        'txtMaNV
        '
        Me.txtMaNV.Location = New System.Drawing.Point(152, 34)
        Me.txtMaNV.Margin = New System.Windows.Forms.Padding(4)
        Me.txtMaNV.Name = "txtMaNV"
        Me.txtMaNV.Size = New System.Drawing.Size(162, 26)
        Me.txtMaNV.TabIndex = 1
        '
        'txtTenNV
        '
        Me.txtTenNV.Location = New System.Drawing.Point(562, 28)
        Me.txtTenNV.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTenNV.Name = "txtTenNV"
        Me.txtTenNV.Size = New System.Drawing.Size(148, 26)
        Me.txtTenNV.TabIndex = 1
        '
        'txtLuongCoBan
        '
        Me.txtLuongCoBan.Location = New System.Drawing.Point(152, 82)
        Me.txtLuongCoBan.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLuongCoBan.Name = "txtLuongCoBan"
        Me.txtLuongCoBan.Size = New System.Drawing.Size(167, 26)
        Me.txtLuongCoBan.TabIndex = 1
        '
        'txtPhuCap
        '
        Me.txtPhuCap.Location = New System.Drawing.Point(562, 85)
        Me.txtPhuCap.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPhuCap.Name = "txtPhuCap"
        Me.txtPhuCap.Size = New System.Drawing.Size(148, 26)
        Me.txtPhuCap.TabIndex = 1
        '
        'txtThuong
        '
        Me.txtThuong.Location = New System.Drawing.Point(152, 142)
        Me.txtThuong.Margin = New System.Windows.Forms.Padding(4)
        Me.txtThuong.Name = "txtThuong"
        Me.txtThuong.Size = New System.Drawing.Size(148, 26)
        Me.txtThuong.TabIndex = 1
        '
        'txtTienPhat
        '
        Me.txtTienPhat.Location = New System.Drawing.Point(562, 155)
        Me.txtTienPhat.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTienPhat.Name = "txtTienPhat"
        Me.txtTienPhat.Size = New System.Drawing.Size(148, 26)
        Me.txtTienPhat.TabIndex = 1
        '
        'txtLuongThucNhan
        '
        Me.txtLuongThucNhan.Location = New System.Drawing.Point(194, 200)
        Me.txtLuongThucNhan.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLuongThucNhan.Name = "txtLuongThucNhan"
        Me.txtLuongThucNhan.ReadOnly = True
        Me.txtLuongThucNhan.Size = New System.Drawing.Size(148, 26)
        Me.txtLuongThucNhan.TabIndex = 1
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.Olive
        Me.btnThem.ForeColor = System.Drawing.Color.White
        Me.btnThem.Location = New System.Drawing.Point(13, 253)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(4)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(116, 39)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.Green
        Me.btnSua.ForeColor = System.Drawing.Color.White
        Me.btnSua.Location = New System.Drawing.Point(228, 256)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(102, 36)
        Me.btnSua.TabIndex = 2
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'btnLuu
        '
        Me.btnLuu.BackColor = System.Drawing.Color.Teal
        Me.btnLuu.ForeColor = System.Drawing.Color.White
        Me.btnLuu.Location = New System.Drawing.Point(434, 253)
        Me.btnLuu.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(104, 39)
        Me.btnLuu.TabIndex = 2
        Me.btnLuu.Text = "Lưu"
        Me.btnLuu.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.SeaGreen
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(814, 250)
        Me.Button4.Margin = New System.Windows.Forms.Padding(4)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(110, 44)
        Me.Button4.TabIndex = 2
        Me.Button4.Text = "Tính Lương"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.PaleVioletRed
        Me.Button5.ForeColor = System.Drawing.Color.White
        Me.Button5.Location = New System.Drawing.Point(626, 256)
        Me.Button5.Margin = New System.Windows.Forms.Padding(4)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(103, 37)
        Me.Button5.TabIndex = 2
        Me.Button5.Text = "Xóa"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'dgvLuong
        '
        Me.dgvLuong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLuong.Location = New System.Drawing.Point(0, 300)
        Me.dgvLuong.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvLuong.Name = "dgvLuong"
        Me.dgvLuong.Size = New System.Drawing.Size(944, 221)
        Me.dgvLuong.TabIndex = 3
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(946, 534)
        Me.Controls.Add(Me.dgvLuong)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.btnLuu)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtLuongThucNhan)
        Me.Controls.Add(Me.txtTienPhat)
        Me.Controls.Add(Me.txtThuong)
        Me.Controls.Add(Me.txtPhuCap)
        Me.Controls.Add(Me.txtLuongCoBan)
        Me.Controls.Add(Me.txtTenNV)
        Me.Controls.Add(Me.txtMaNV)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.lable7)
        Me.Controls.Add(Me.lable3)
        Me.Controls.Add(Me.lable6)
        Me.Controls.Add(Me.lable2)
        Me.Controls.Add(Me.lable5)
        Me.Controls.Add(Me.lable4)
        Me.Controls.Add(Me.lable1)
        Me.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvLuong, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lable1 As Label
    Friend WithEvents lable4 As Label
    Friend WithEvents lable5 As Label
    Friend WithEvents lable2 As Label
    Friend WithEvents lable6 As Label
    Friend WithEvents lable3 As Label
    Friend WithEvents lable7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtMaNV As TextBox
    Friend WithEvents txtTenNV As TextBox
    Friend WithEvents txtLuongCoBan As TextBox
    Friend WithEvents txtPhuCap As TextBox
    Friend WithEvents txtThuong As TextBox
    Friend WithEvents txtTienPhat As TextBox
    Friend WithEvents txtLuongThucNhan As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents dgvLuong As DataGridView
End Class
