Public Class Form1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NIM.Text = "2021210069"
        NAMA.Text = "FERNANDO SAPUTRA"
        NIM.Focus()
    End Sub
    Private Sub LOGIN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bLOGIN.Click
        If NIM.Text = "" And NAMA.Text = "" Then
            MsgBox("NIM & NAMA TIDAK BOLEH KOSONG", MsgBoxStyle.Exclamation, "Login Kembali Untuk Masuk")
            NIM.Focus()
        ElseIf NIM.Text = "2021210069" And NAMA.Text = "FERNANDO SAPUTRA" Then
            MsgBox("HELLO SIR, WELCOME  -Mr.Nando", MsgBoxStyle.Information, "LOGIN BERHASIL")
            ISI.Show()
            Me.Hide()
        Else
            MsgBox("NIM & NAMA SALAH", MsgBoxStyle.Critical, "LOGIN KEMBALI")
            Call HAPUS()
            NIM.Focus()
        End If
    End Sub
    Private Sub NIM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NIM.KeyPress
        If e.KeyChar = Chr(13) Then NAMA.Focus()
    End Sub
    Private Sub NAMA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NAMA.KeyPress
        If e.KeyChar = Chr(13) Then bLOGIN.Focus()
    End Sub
    Sub HAPUS()
        NIM.Text = ""
        NAMA.Text = ""
    End Sub
    Private Sub bKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "Konfirmasi")
        If PESAN = vbYes Then
            End
        End If
    End Sub
End Class
