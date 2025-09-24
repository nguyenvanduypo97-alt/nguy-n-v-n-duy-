Imports System.Data.SqlClient

Public Class formbangluong
    ' Chuỗi kết nối đến cơ sở dữ liệu
    Dim connectionString As String = "Data Source=DESKTOP-QGA91JL\SQLEXPRESS03;Initial Catalog=BangLuong;Integrated Security=True"
    Dim conn As New SqlConnection(connectionString)
    Dim dt As New DataTable()
    Dim da As SqlDataAdapter

    ' Hàm để tải dữ liệu lên DataGridView
    Private Sub LoadData()
        dt.Clear()
        conn.Open()
        da = New SqlDataAdapter("SELECT * FROM BangLuong", conn)
        da.Fill(dt)
        dgvLuong.DataSource = dt
        conn.Close()
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO BangLuong (MaNV, TenNV, LuongCoBan, PhuCap, Thuong, TienPhat, LuongThucNhan) VALUES (@MaNV, @TenNV, @LuongCoBan, @PhuCap, @Thuong, @TienPhat, @LuongThucNhan)"
            Dim cmd As New SqlCommand(sql, conn)

            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@LuongCoBan", CDec(txtLuongCoBan.Text))
            cmd.Parameters.AddWithValue("@PhuCap", CDec(txtPhuCap.Text))
            cmd.Parameters.AddWithValue("@Thuong", CDec(txtThuong.Text))
            cmd.Parameters.AddWithValue("@TienPhat", CDec(txtTienPhat.Text))
            cmd.Parameters.AddWithValue("@LuongThucNhan", CDec(txtLuongThucNhan.Text))

            cmd.ExecuteNonQuery()
            MessageBox.Show("Thêm mới thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi thêm: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            conn.Open()
            Dim sql As String = "UPDATE BangLuong SET TenNV=@TenNV, LuongCoBan=@LuongCoBan, PhuCap=@PhuCap, Thuong=@Thuong, TienPhat=@TienPhat, LuongThucNhan=@LuongThucNhan WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)

            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@LuongCoBan", CDec(txtLuongCoBan.Text))
            cmd.Parameters.AddWithValue("@PhuCap", CDec(txtPhuCap.Text))
            cmd.Parameters.AddWithValue("@Thuong", CDec(txtThuong.Text))
            cmd.Parameters.AddWithValue("@TienPhat", CDec(txtTienPhat.Text))
            cmd.Parameters.AddWithValue("@LuongThucNhan", CDec(txtLuongThucNhan.Text))

            cmd.ExecuteNonQuery()
            MessageBox.Show("Sửa thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi sửa: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        LoadData()
        MessageBox.Show("Dữ liệu đã được cập nhật!")
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM BangLuong WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Xóa thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            ' Chuyển đổi các giá trị từ TextBox sang kiểu số để tính toán
            Dim luongCoBan As Decimal = CDec(txtLuongCoBan.Text)
            Dim phuCap As Decimal = CDec(txtPhuCap.Text)
            Dim thuong As Decimal = CDec(txtThuong.Text)
            Dim tienPhat As Decimal = CDec(txtTienPhat.Text)

            ' Công thức tính lương
            Dim luongThucNhan As Decimal = luongCoBan + phuCap + thuong - tienPhat

            ' Gán giá trị vào TextBox của Lương thực nhận
            txtLuongThucNhan.Text = luongThucNhan.ToString()

        Catch ex As Exception
            MessageBox.Show("Vui lòng nhập số hợp lệ vào các trường lương!")
        End Try
    End Sub

    ' Sự kiện click vào một hàng trong DataGridView
    Private Sub dgvLuong_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLuong.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLuong.Rows(e.RowIndex)

            ' Gán giá trị từ hàng được chọn vào các TextBox tương ứng
            txtMaNV.Text = row.Cells("MaNV").Value.ToString()
            txtTenNV.Text = row.Cells("TenNV").Value.ToString()
            txtLuongCoBan.Text = row.Cells("LuongCoBan").Value.ToString()
            txtPhuCap.Text = row.Cells("PhuCap").Value.ToString()
            txtThuong.Text = row.Cells("Thuong").Value.ToString()
            txtTienPhat.Text = row.Cells("TienPhat").Value.ToString()
            txtLuongThucNhan.Text = row.Cells("LuongThucNhan").Value.ToString()
        End If
    End Sub
End Class
