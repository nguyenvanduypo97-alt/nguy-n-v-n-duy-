<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Formnhanvien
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Formnhanvien))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtpngaysinh = New System.Windows.Forms.DateTimePicker()
        Me.btnluu = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.radnu = New System.Windows.Forms.RadioButton()
        Me.radnam = New System.Windows.Forms.RadioButton()
        Me.txtdiachi = New System.Windows.Forms.TextBox()
        Me.txttennv = New System.Windows.Forms.TextBox()
        Me.txtmanv = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvnhanvien = New System.Windows.Forms.DataGridView()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvnhanvien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpngaysinh)
        Me.GroupBox1.Controls.Add(Me.btnluu)
        Me.GroupBox1.Controls.Add(Me.btnxoa)
        Me.GroupBox1.Controls.Add(Me.btnsua)
        Me.GroupBox1.Controls.Add(Me.btnthem)
        Me.GroupBox1.Controls.Add(Me.radnu)
        Me.GroupBox1.Controls.Add(Me.radnam)
        Me.GroupBox1.Controls.Add(Me.txtdiachi)
        Me.GroupBox1.Controls.Add(Me.txttennv)
        Me.GroupBox1.Controls.Add(Me.txtmanv)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(-6, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(906, 214)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "ĐIỀN THÔNG TIN"
        '
        'dtpngaysinh
        '
        Me.dtpngaysinh.Location = New System.Drawing.Point(409, 39)
        Me.dtpngaysinh.Name = "dtpngaysinh"
        Me.dtpngaysinh.Size = New System.Drawing.Size(193, 21)
        Me.dtpngaysinh.TabIndex = 1
        '
        'btnluu
        '
        Me.btnluu.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnluu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnluu.ForeColor = System.Drawing.Color.White
        Me.btnluu.Location = New System.Drawing.Point(642, 140)
        Me.btnluu.Name = "btnluu"
        Me.btnluu.Size = New System.Drawing.Size(103, 31)
        Me.btnluu.TabIndex = 3
        Me.btnluu.Text = "LƯU"
        Me.btnluu.UseVisualStyleBackColor = False
        '
        'btnxoa
        '
        Me.btnxoa.BackColor = System.Drawing.Color.Olive
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.ForeColor = System.Drawing.Color.White
        Me.btnxoa.Location = New System.Drawing.Point(642, 103)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(103, 31)
        Me.btnxoa.TabIndex = 3
        Me.btnxoa.Text = "XÓA"
        Me.btnxoa.UseVisualStyleBackColor = False
        '
        'btnsua
        '
        Me.btnsua.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.ForeColor = System.Drawing.Color.White
        Me.btnsua.Location = New System.Drawing.Point(642, 66)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(103, 31)
        Me.btnsua.TabIndex = 3
        Me.btnsua.Text = "SỬA"
        Me.btnsua.UseVisualStyleBackColor = False
        '
        'btnthem
        '
        Me.btnthem.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.ForeColor = System.Drawing.Color.White
        Me.btnthem.Location = New System.Drawing.Point(642, 29)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(103, 31)
        Me.btnthem.TabIndex = 3
        Me.btnthem.Text = "THÊM"
        Me.btnthem.UseVisualStyleBackColor = False
        '
        'radnu
        '
        Me.radnu.AutoSize = True
        Me.radnu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radnu.Location = New System.Drawing.Point(220, 122)
        Me.radnu.Name = "radnu"
        Me.radnu.Size = New System.Drawing.Size(41, 19)
        Me.radnu.TabIndex = 2
        Me.radnu.TabStop = True
        Me.radnu.Text = "nữ"
        Me.radnu.UseVisualStyleBackColor = True
        '
        'radnam
        '
        Me.radnam.AutoSize = True
        Me.radnam.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radnam.Location = New System.Drawing.Point(156, 122)
        Me.radnam.Name = "radnam"
        Me.radnam.Size = New System.Drawing.Size(53, 19)
        Me.radnam.TabIndex = 2
        Me.radnam.TabStop = True
        Me.radnam.Text = "nam"
        Me.radnam.UseVisualStyleBackColor = True
        '
        'txtdiachi
        '
        Me.txtdiachi.Location = New System.Drawing.Point(409, 81)
        Me.txtdiachi.Name = "txtdiachi"
        Me.txtdiachi.Size = New System.Drawing.Size(163, 21)
        Me.txtdiachi.TabIndex = 1
        '
        'txttennv
        '
        Me.txttennv.Location = New System.Drawing.Point(130, 77)
        Me.txttennv.Name = "txttennv"
        Me.txttennv.Size = New System.Drawing.Size(134, 21)
        Me.txttennv.TabIndex = 1
        '
        'txtmanv
        '
        Me.txtmanv.Location = New System.Drawing.Point(130, 39)
        Me.txtmanv.Name = "txtmanv"
        Me.txtmanv.Size = New System.Drawing.Size(134, 21)
        Me.txtmanv.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(303, 81)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(67, 18)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "DIACHI:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(303, 41)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 18)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "NGAYSINH:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(52, 122)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 18)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "GIOITINH:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 81)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 18)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "TENNV:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(52, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MANV:"
        '
        'dgvnhanvien
        '
        Me.dgvnhanvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvnhanvien.Location = New System.Drawing.Point(-6, 244)
        Me.dgvnhanvien.Name = "dgvnhanvien"
        Me.dgvnhanvien.RowHeadersWidth = 51
        Me.dgvnhanvien.RowTemplate.Height = 24
        Me.dgvnhanvien.Size = New System.Drawing.Size(906, 263)
        Me.dgvnhanvien.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(325, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(234, 25)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Thông Tin Nhân Viên"
        '
        'Formnhanvien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(899, 508)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dgvnhanvien)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "Formnhanvien"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvnhanvien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtdiachi As TextBox
    Friend WithEvents txttennv As TextBox
    Friend WithEvents txtmanv As TextBox
    Friend WithEvents radnu As RadioButton
    Friend WithEvents radnam As RadioButton
    Friend WithEvents btnluu As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnthem As Button
    Friend WithEvents dtpngaysinh As DateTimePicker
    Friend WithEvents dgvnhanvien As DataGridView
    Friend WithEvents Label6 As Label
End Class
