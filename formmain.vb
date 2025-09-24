Public Class formmain

    Private Sub QUẢNLÝNHÂNVIÊNToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QUẢNLÝNHÂNVIÊNToolStripMenuItem.Click
        Dim frm As New Formnhanvien()
        frm.Show()
    End Sub

    Private Sub QUẢNLÝPHÒNGBANToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QUẢNLÝPHÒNGBANToolStripMenuItem.Click
        Dim frm As New FormPhongBan()
        frm.Show()
    End Sub
    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub BảngLươngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BảngLươngToolStripMenuItem.Click
        Dim frm As New Form1()
        frm.Show()
    End Sub
End Class
