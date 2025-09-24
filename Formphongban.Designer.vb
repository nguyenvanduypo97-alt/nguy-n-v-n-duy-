<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPhongBan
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtMaPB = New System.Windows.Forms.TextBox()
        Me.txtTenPB = New System.Windows.Forms.TextBox()
        Me.txtGhiChu = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.dgvPhongBan = New System.Windows.Forms.DataGridView()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.dgvPhongBan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(38, 38)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MÃ PHÒNG"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(38, 72)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 20)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "TÊN PHÒNG"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(38, 109)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 20)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "GHI CHÚ"
        '
        'txtMaPB
        '
        Me.txtMaPB.Location = New System.Drawing.Point(154, 38)
        Me.txtMaPB.Margin = New System.Windows.Forms.Padding(2)
        Me.txtMaPB.Name = "txtMaPB"
        Me.txtMaPB.Size = New System.Drawing.Size(205, 20)
        Me.txtMaPB.TabIndex = 1
        '
        'txtTenPB
        '
        Me.txtTenPB.Location = New System.Drawing.Point(154, 72)
        Me.txtTenPB.Margin = New System.Windows.Forms.Padding(2)
        Me.txtTenPB.Name = "txtTenPB"
        Me.txtTenPB.Size = New System.Drawing.Size(205, 20)
        Me.txtTenPB.TabIndex = 1
        '
        'txtGhiChu
        '
        Me.txtGhiChu.Location = New System.Drawing.Point(154, 109)
        Me.txtGhiChu.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGhiChu.Name = "txtGhiChu"
        Me.txtGhiChu.Size = New System.Drawing.Size(205, 20)
        Me.txtGhiChu.TabIndex = 1
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.Teal
        Me.btnThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.ForeColor = System.Drawing.Color.White
        Me.btnThem.Location = New System.Drawing.Point(406, 38)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(2)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(76, 27)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "THÊM"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.ForeColor = System.Drawing.Color.White
        Me.btnXoa.Location = New System.Drawing.Point(406, 100)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(76, 27)
        Me.btnXoa.TabIndex = 2
        Me.btnXoa.Text = "XÓA"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.Gray
        Me.btnSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.ForeColor = System.Drawing.Color.White
        Me.btnSua.Location = New System.Drawing.Point(502, 38)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(76, 27)
        Me.btnSua.TabIndex = 2
        Me.btnSua.Text = "SỬA"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'btnLuu
        '
        Me.btnLuu.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnLuu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLuu.ForeColor = System.Drawing.Color.White
        Me.btnLuu.Location = New System.Drawing.Point(502, 100)
        Me.btnLuu.Margin = New System.Windows.Forms.Padding(2)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(76, 27)
        Me.btnLuu.TabIndex = 2
        Me.btnLuu.Text = "LƯU"
        Me.btnLuu.UseVisualStyleBackColor = False
        '
        'dgvPhongBan
        '
        Me.dgvPhongBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPhongBan.Location = New System.Drawing.Point(30, 162)
        Me.dgvPhongBan.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvPhongBan.Name = "dgvPhongBan"
        Me.dgvPhongBan.RowHeadersWidth = 51
        Me.dgvPhongBan.RowTemplate.Height = 24
        Me.dgvPhongBan.Size = New System.Drawing.Size(547, 178)
        Me.dgvPhongBan.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(167, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(240, 25)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Thông Tin Phòng Ban"
        '
        'FormPhongBan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.dgvPhongBan)
        Me.Controls.Add(Me.btnLuu)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtGhiChu)
        Me.Controls.Add(Me.txtTenPB)
        Me.Controls.Add(Me.txtMaPB)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FormPhongBan"
        Me.Text = "Form1"
        CType(Me.dgvPhongBan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtMaPB As TextBox
    Friend WithEvents txtTenPB As TextBox
    Friend WithEvents txtGhiChu As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents dgvPhongBan As DataGridView
    Friend WithEvents Label4 As Label
End Class
