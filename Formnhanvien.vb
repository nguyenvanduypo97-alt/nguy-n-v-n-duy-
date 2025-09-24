Imports System.Data.SqlClient
Public Class Formnhanvien
    Dim connectionString As String = "Data Source=DESKTOP-QGA91JL\SQLEXPRESS03;Initial Catalog=NhanVien;Integrated Security=True"
    Dim conn As New SqlConnection(connectionString)
    Dim dt As New DataTable()
    Dim da As SqlDataAdapter
    Dim cmd As SqlCommand

    Private Sub LoadData()
        dt.Clear()
        conn.Open()
        da = New SqlDataAdapter("SELECT * FROM NHAN_VIEN", conn)
        da.Fill(dt)
        dgvnhanvien.DataSource = dt
        conn.Close()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Try
            conn.Open()
            Dim gioitinh As String = If(radnam.Checked, "Nam", "Nữ")
            Dim sql As String = "INSERT INTO NHAN_VIEN VALUES (@MaNV, @TenNV, @GioiTinh, @NgaySinh, @DiaChi)"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtmanv.Text)
            cmd.Parameters.AddWithValue("@TenNV", txttennv.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", gioitinh)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpngaysinh.Value)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Thêm thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Try
            conn.Open()
            Dim gioitinh As String = If(radnam.Checked, "Nam", "Nữ")
            Dim sql As String = "UPDATE NHAN_VIEN SET TenNV=@TenNV, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh, DiaChi=@DiaChi WHERE MaNV=@MaNV"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtmanv.Text)
            cmd.Parameters.AddWithValue("@TenNV", txttennv.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", gioitinh)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpngaysinh.Value)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Sửa thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM NHAN_VIEN WHERE MaNV=@MaNV"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtmanv.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Xóa thành công!")
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnluu.Click
        txtmanv.Clear()
        txttennv.Clear()
        txtdiachi.Clear()
        radnam.Checked = False
        radnu.Checked = False
        dtpngaysinh.Value = DateTime.Today
    End Sub
    Private Sub dgvNhanVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvnhanvien.CellClick
        Dim i As Integer = dgvnhanvien.CurrentRow.Index
        txtmanv.Text = dgvnhanvien.Item(0, i).Value
        txttennv.Text = dgvnhanvien.Item(1, i).Value
        If dgvnhanvien.Item(2, i).Value = "Nam" Then
            radnam.Checked = True
        Else
            radnu.Checked = True
        End If
        dtpngaysinh.Value = dgvnhanvien.Item(3, i).Value
        txtdiachi.Text = dgvnhanvien.Item(4, i).Value
    End Sub

    Private Sub Formnhanvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class

