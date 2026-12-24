Public Class FormPDF
    Public Property FilePath As String = ""

    Private Sub FormPDF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilkanPdf(FilePath)

    End Sub

    Private Async Sub TampilkanPdf(filePath As String)
        Try
            ' Pastikan WebView2 sudah siap
            Await WebView21.EnsureCoreWebView2Async()
            ' Tampilkan WebView2
            WebView21.Visible = True
            ' Buka file PDF
            WebView21.Source = New Uri(filePath)
        Catch ex As Exception
            MessageBox.Show($"Gagal menampilkan PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub
End Class