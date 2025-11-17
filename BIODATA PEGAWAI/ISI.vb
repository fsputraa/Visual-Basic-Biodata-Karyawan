Public Class ISI
    Private Sub ISI_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        txtID.Text = "2021210069"
        txtNAMA.Text = "FERNANDO SAPUTRA"
        CB.Items.Add("LAKI - LAKI")
        CB.Items.Add("PEREMPUAN")
        LV.Columns.Add("ID", 80, HorizontalAlignment.Center)
        LV.Columns.Add("NAMA", 130, HorizontalAlignment.Center)
        LV.Columns.Add("JABATAN", 80, HorizontalAlignment.Center)
        LV.Columns.Add("JENIS KELAMIN", 95, HorizontalAlignment.Center)
        LV.Columns.Add("TANGGAL LAHIR", 100, HorizontalAlignment.Center)
        LV.Columns.Add("TELP / NO HP", 90, HorizontalAlignment.Center)
        LV.Columns.Add("EMAIL", 150, HorizontalAlignment.Center)
        LV.Columns.Add("ALAMAT", 300, HorizontalAlignment.Center)
        LV.View = View.Details
        LV.GridLines = True
        LV.FullRowSelect = True
    End Sub
    Private Sub btnKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "TERIMA KASIH YA >_<")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Private Sub btnTAMPIL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTAMPIL.Click
        If txtID.Text <> "" And txtNAMA.Text <> "" And txtJABATAN.Text <> "" And CB.Text <> "" And txtTTL.Text <> "" And txtNOHP.Text <> "" And txtEMAIL.Text <> "" And txtALAMAT.Text <> "" Then
            Dim TAMPILKAN As New ListViewItem
            TAMPILKAN.Text = txtID.Text
            TAMPILKAN.SubItems.Add(txtNAMA.Text)
            TAMPILKAN.SubItems.Add(txtJABATAN.Text)
            TAMPILKAN.SubItems.Add(CB.Text)
            TAMPILKAN.SubItems.Add(txtTTL.Text)
            TAMPILKAN.SubItems.Add(txtNOHP.Text)
            TAMPILKAN.SubItems.Add(txtEMAIL.Text)
            TAMPILKAN.SubItems.Add(txtALAMAT.Text)
            LV.Items.Add(TAMPILKAN)
            Call DELETE()
        Else
            MsgBox("Masih Ada Data Yang Kosong", MsgBoxStyle.Exclamation, "Info")
        End If
    End Sub
    Private Sub btnPILIH_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPILIH.Click
        LV.Items.Remove(LV.SelectedItems(0))
    End Sub
    Private Sub btnFORM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFORM.Click
        LV.Items.Clear()
    End Sub
    Private Sub txtID_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtID.KeyPress
        If e.KeyChar = Chr(13) Then txtNAMA.Focus()
    End Sub
    Private Sub txtNAMA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNAMA.KeyPress
        If e.KeyChar = Chr(13) Then txtJABATAN.Focus()
    End Sub
    Private Sub txtJABATAN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtJABATAN.KeyPress
        If e.KeyChar = Chr(13) Then CB.Focus()
    End Sub
    Private Sub CB_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles CB.KeyPress
        If e.KeyChar = Chr(13) Then txtTTL.Focus()
    End Sub
    Private Sub txtTTL_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTTL.KeyPress
        If e.KeyChar = Chr(13) Then txtNOHP.Focus()
    End Sub
    Private Sub txtNOHP_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNOHP.KeyPress
        If e.KeyChar = Chr(13) Then txtEMAIL.Focus()
    End Sub
    Private Sub txtEMAIL_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEMAIL.KeyPress
        If e.KeyChar = Chr(13) Then txtALAMAT.Focus()
    End Sub
    Private Sub txtALAMAT_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtALAMAT.KeyPress
        If e.KeyChar = Chr(13) Then btnTAMPIL.Focus()
    End Sub
    Sub DELETE()
        txtID.Text = ""
        txtNAMA.Text = ""
        txtJABATAN.Text = ""
        txtALAMAT.Text = ""
        txtTTL.Text = ""
        txtNOHP.Text = ""
        txtEMAIL.Text = ""
        CB.Text = ""
        txtID.Focus()
    End Sub
End Class