Public Class PopUpJenisSuratBaru
    ' Variabel untuk menyimpan hasil pilihan pengguna
    Public Property PilihanJenisSurat As String = ""

    ' Fungsi untuk mengatur teks pesan sesuai nama kategori yang diketik
    Public Sub SetPesan(namaKategori As String)
        LabelPesan.Text = "Jenis surat baru terdeteksi!" & vbCrLf & $"'{namaKategori}' belum ada di sistem." & vbCrLf &
                          "Silakan pilih salah satu jenis surat untuk kategori ini:"
    End Sub

    Private Sub btnSuratKeluar_Click(sender As Object, e As EventArgs) Handles btnSuratKeluar.Click
        PilihanJenisSurat = "surat keluar"
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnSuratMasuk_Click(sender As Object, e As EventArgs) Handles btnSuratMasuk.Click
        PilihanJenisSurat = "surat masuk"
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        PilihanJenisSurat = ""
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class