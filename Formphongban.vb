Imports System.Data.SqlClient

Public Class FormPhongBan
    Dim connectionString As String = "Data Source=DESKTOP-QGA91JL\SQLEXPRESS03;Initial Catalog=PhongBan;Integrated Security=True"
    Dim conn As New SqlConnection(connectionString)
    Dim dt As New DataTable()
    Dim da As SqlDataAdapter
    Dim cmd As SqlCommand

    Private Sub LoadData()
        dt.Clear()
        conn.Open()
        da = New SqlDataAdapter("SELECT * FROM PHONG_BAN", conn)
        da.Fill(dt)
        dgvPhongBan.DataSource = dt
        conn.Close()
    End Sub


    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO PHONG_BAN (MA_PHONG, TEN_PHONG, GHI_CHU) VALUES (@MaPB, @TenPB, @GhiChu)"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", txtMaPB.Text)
            cmd.Parameters.AddWithValue("@TenPB", txtTenPB.Text)
            cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text)
            cmd.ExecuteNonQuery()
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
            Dim sql As String = "UPDATE PHONG_BAN SET TEN_PHONG=@TenPB, GHI_CHU=@GhiChu WHERE MA_PHONG=@MaPB"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", txtMaPB.Text)
            cmd.Parameters.AddWithValue("@TenPB", txtTenPB.Text)
            cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("Đã sửa thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi sửa: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM PHONG_BAN WHERE MA_PHONG=@MaPB"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", txtMaPB.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("Đã xóa thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa: " & ex.Message)
            conn.Close()
        End Try
    End Sub
    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        LoadData()
        MessageBox.Show("Dữ liệu đã được cập nhật!")
    End Sub
    Private Sub dgvPhongBan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPhongBan.CellClick
        Dim i As Integer = dgvPhongBan.CurrentRow.Index
        txtMaPB.Text = dgvPhongBan.Item(0, i).Value.ToString()
        txtTenPB.Text = dgvPhongBan.Item(1, i).Value.ToString()
        txtGhiChu.Text = dgvPhongBan.Item(2, i).Value.ToString()
    End Sub

    Private Sub FormPhongBan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

