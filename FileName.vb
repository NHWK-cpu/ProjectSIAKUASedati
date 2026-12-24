'Aku punya query ke database seperti ini yang pada awalnya menampilkan data ke tabel (datagridview) secara langsung semuanya. Untuk mekanisme ini, pastinya akan berat jika data terus menerus meningkat semakin banyak. Aku berpikir untuk agar pengguna bisa melihat preview yang optimal saja di datagridview. Kemudian bisa mencari dengan fitur search untuk data detailnya.  Bisakah kamu bantu aku mengoptimalkan querynya agar tidak jebol saat data meningkat eksponensial?

'punya query ke database seperti ini yang pada awalnya menampilkan data ke tabel (datagridview) secara langsung semuanya. Untuk mekanisme ini, pastinya akan berat jika data terus menerus meningkat semakin banyak. Aku berpikir untuk agar pengguna bisa melihat preview yang optimal saja di datagridview. Kemudian bisa mencari dengan fitur search untuk data detailnya.  Bisakah kamu bantu aku mengoptimalkan querynya agar tidak jebol saat data meningkat eksponensial?

'ini code ku

'Imports System.Data.SQLite
'Imports System.Globalization
'Imports System.Threading
'Public Class MainSearcha
'    Private connectionString As String = "Data Source=siakua.db;Version=3;"
'    Private fromDateChanged As Boolean = False
'    Private toDateChanged As Boolean = False

'    Private Sub MainSearch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        DateTimePicker1.Format = DateTimePickerFormat.Custom
'        DateTimePicker1.CustomFormat = "dd MMMM yyyy"

'        DateTimePicker2.Format = DateTimePickerFormat.Custom
'        DateTimePicker2.CustomFormat = "dd MMMM yyyy"
'        DataGridView1.Rows.Clear()
'        Dim dt As New DataTable()

'        Try
'            Using conn As New SQLiteConnection(connectionString)
'                conn.Open()

'                Dim query As String = "SELECT d.nomor_berkas, d.perihal, (SELECT instansi.nama FROM instansi WHERE d.instansi_id_asal = instansi.id) AS instansi_asal, (SELECT instansi.nama FROM instansi WHERE d.instansi_id_tujuan = instansi.id) AS instansi_tujuan, d.tanggal, d.status_scan FROM dokumen AS d JOIN instansi AS i ON d.instansi_id_asal = i.id WHERE d.is_active = 1;"

'                Using command As New SQLiteCommand(query, conn)
'                    Using adapter As New SQLiteDataAdapter(command)
'                        adapter.Fill(dt)
'                    End Using
'                End Using
'            End Using

'            ' isi data grid view dengan data dari database per baris dengan kolom secara manual
'            For Each row As DataRow In dt.Rows
'                Dim index As Integer = DataGridView1.Rows.Add()
'                DataGridView1.Rows(index).Cells("NoBerkas").Value = row("nomor_berkas")
'                DataGridView1.Rows(index).Cells("Perihal").Value = row("perihal")
'                DataGridView1.Rows(index).Cells("InstansiAsal").Value = row("instansi_asal")
'                DataGridView1.Rows(index).Cells("AlamatInstansi").Value = row("instansi_tujuan")
'                DataGridView1.Rows(index).Cells("Tanggal").Value = row("tanggal")
'                DataGridView1.Rows(index).Cells("ScanDokumen").Value = row("status_scan")
'            Next

'        Catch ex As Exception
'            MessageBox.Show("error database! tidak bisa mengambil seluruh data tabel")
'        End Try
'    End Sub

'    Private Async Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
'        Dim warnaAwal As Color = PictureBox1.BackColor

'        PictureBox1.BackColor = SystemColors.ActiveCaption

'        Await Task.Delay(300)

'        PictureBox1.BackColor = warnaAwal

'        Search()
'    End Sub

'    Private Sub Search()
'        ' 1. Susun Query menggunakan LEFT JOIN (lebih cepat dari Subquery)
'        Dim query As String = "
'        SELECT 
'            d.nomor_berkas, 
'            d.perihal, 
'            i_asal.nama AS instansi_asal, 
'            i_tujuan.nama AS instansi_tujuan, 
'            d.tanggal, 
'            d.status_scan 
'        FROM dokumen AS d 
'        LEFT JOIN instansi AS i_asal ON d.instansi_id_asal = i_asal.id 
'        LEFT JOIN instansi AS i_tujuan ON d.instansi_id_tujuan = i_tujuan.id
'        WHERE d.is_active = 1 "

'        ' 2. Siapkan penampung filter
'        Dim conditions As New List(Of String)()
'        Dim parameterText As String = TextBox1.Text.Trim()

'        ' 3. Tambahkan filter sesuai kondisi (tanpa If bertingkat yang panjang)
'        If Not String.IsNullOrWhiteSpace(parameterText) Then
'            ' Menggunakan LIKE agar pencarian lebih fleksibel (partial match)
'            conditions.Add("(d.nomor_berkas LIKE @text OR d.perihal LIKE @text OR i_asal.nama LIKE @text OR i_tujuan.nama LIKE @text)")
'        End If

'        If fromDateChanged Then
'            conditions.Add("d.tanggal >= @tanggal_awal")
'        End If

'        If toDateChanged Then
'            conditions.Add("d.tanggal <= @tanggal_akhir")
'        End If

'        ' Gabungkan query dengan kondisi WHERE jika ada
'        If conditions.Count > 0 Then
'            query &= " AND " & String.Join(" AND ", conditions)
'        End If

'        Dim dt As New DataTable()

'        Try
'            Using conn As New SQLiteConnection(connectionString)
'                conn.Open()
'                Using command As New SQLiteCommand(query, conn)
'                    ' 4. Masukkan parameter hanya jika filter tersebut aktif
'                    If Not String.IsNullOrWhiteSpace(parameterText) Then
'                        command.Parameters.AddWithValue("@text", "%" & parameterText & "%")
'                    End If
'                    If fromDateChanged Then
'                        command.Parameters.AddWithValue("@tanggal_awal", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
'                    End If
'                    If toDateChanged Then
'                        command.Parameters.AddWithValue("@tanggal_akhir", DateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59"))
'                    End If

'                    Using adapter As New SQLiteDataAdapter(command)
'                        adapter.Fill(dt)
'                    End Using
'                End Using
'            End Using

'            ' Kosongkan baris sebelum diisi
'            DataGridView1.Rows.Clear()

'            ' Cara Manual (sesuai kode asli Anda):
'            For Each row As DataRow In dt.Rows
'                Dim index As Integer = DataGridView1.Rows.Add()
'                DataGridView1.Rows(index).Cells("NoBerkas").Value = row("nomor_berkas")
'                DataGridView1.Rows(index).Cells("Perihal").Value = row("perihal")
'                DataGridView1.Rows(index).Cells("InstansiAsal").Value = row("instansi_asal")
'                DataGridView1.Rows(index).Cells("AlamatInstansi").Value = row("instansi_tujuan") ' Sesuai penamaan awal
'                DataGridView1.Rows(index).Cells("Tanggal").Value = row("tanggal")
'                DataGridView1.Rows(index).Cells("ScanDokumen").Value = row("status_scan")
'            Next

'        Catch ex As Exception
'            MessageBox.Show("Error! " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub

'    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
'        'searchbox

'    End Sub

'    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
'        'tanggal awal
'        fromDateChanged = True
'        Search()
'    End Sub

'    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
'        'tanggal akhir
'        toDateChanged = True
'        Search()
'    End Sub

'    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
'        'button centang semua
'        DataGridView1.EndEdit()
'        Dim adaYangBelumCentang As Boolean = False
'        For Each row As DataGridViewRow In DataGridView1.Rows
'            If Not row.IsNewRow Then
'                Dim isChecked As Boolean = Convert.ToBoolean(row.Cells(0).Value)
'                If Not isChecked Then
'                    adaYangBelumCentang = True
'                    Exit For
'                End If
'            End If
'        Next

'        Dim targetValue As Boolean = adaYangBelumCentang
'        For Each row As DataGridViewRow In DataGridView1.Rows
'            If Not row.IsNewRow Then
'                row.Cells(0).Value = targetValue
'            End If
'        Next
'    End Sub

'    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
'        ' Button export Excel (100% Offline - Native Excel .xlsx dengan Format Tabel)
'        DataGridView1.EndEdit()

'        ' 1. Kumpulkan data baris yang kolom pertamanya (checkbox) bernilai True
'        Dim selectedRows As New List(Of DataGridViewRow)()
'        For Each row As DataGridViewRow In DataGridView1.Rows
'            If Not row.IsNewRow Then
'                Dim isChecked As Boolean = False
'                If row.Cells(0).Value IsNot Nothing AndAlso Boolean.TryParse(row.Cells(0).Value.ToString(), isChecked) Then
'                    If isChecked Then
'                        selectedRows.Add(row)
'                    End If
'                End If
'            End If
'        Next

'        ' 2. Validasi jika tidak ada data yang dicentang
'        If selectedRows.Count = 0 Then
'            MessageBox.Show("Tidak ada data yang dicentang untuk diekspor!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Return
'        End If

'        ' 3. Tampilkan dialog untuk memilih lokasi simpan
'        Using saveFileDialog As New SaveFileDialog()
'            saveFileDialog.Filter = "Excel Workbook|*.xlsx"
'            saveFileDialog.Title = "Simpan Data Ekspor Excel"
'            saveFileDialog.FileName = "Data_Dokumen_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".xlsx"

'            If saveFileDialog.ShowDialog() = DialogResult.OK Then
'                ' Ubah kursor jadi loading
'                Me.Cursor = Cursors.WaitCursor

'                Try
'                    ' 4. Memanggil aplikasi Excel bawaan
'                    Dim xlApp As Object = CreateObject("Excel.Application")
'                    Dim xlWorkBook As Object = xlApp.Workbooks.Add()
'                    Dim xlWorkSheet As Object = xlWorkBook.Worksheets(1)

'                    xlApp.Visible = False
'                    xlApp.DisplayAlerts = False

'                    Dim totalExportCols As Integer = DataGridView1.Columns.Count - 1

'                    ' Tulis Header (Lewati index 0 / Checkbox)
'                    Dim colIndex As Integer = 1
'                    For i As Integer = 1 To DataGridView1.Columns.Count - 1
'                        xlWorkSheet.Cells(1, colIndex) = DataGridView1.Columns(i).HeaderText
'                        colIndex += 1
'                    Next

'                    ' Tulis Data yang dicentang
'                    Dim rowIndex As Integer = 2
'                    For Each row As DataGridViewRow In selectedRows
'                        colIndex = 1
'                        For i As Integer = 1 To DataGridView1.Columns.Count - 1
'                            Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
'                            ' Tambahkan tanda petik (') agar format data aman
'                            xlWorkSheet.Cells(rowIndex, colIndex) = "'" & cellValue
'                            colIndex += 1
'                        Next
'                        rowIndex += 1
'                    Next

'                    ' ==========================================
'                    ' 5. FORMATTING TAMPILAN TABEL EXCEL
'                    ' ==========================================

'                    ' A. Highlight Warna Header (Baris 1) & Teks Tebal
'                    ' Menggunakan warna LightBlue (Biru Muda), bisa diganti warna lain misal Color.Yellow
'                    Dim headerRange As Object = xlWorkSheet.Range(xlWorkSheet.Cells(1, 1), xlWorkSheet.Cells(1, totalExportCols))
'                    headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.LightBlue)
'                    headerRange.Font.Bold = True

'                    ' B. Memberikan Garis Tabel (Borders) ke seluruh data
'                    ' (Mulai dari baris 1 sampai baris terakhir data)
'                    Dim tableRange As Object = xlWorkSheet.Range(xlWorkSheet.Cells(1, 1), xlWorkSheet.Cells(rowIndex - 1, totalExportCols))
'                    tableRange.Borders.LineStyle = 1 ' 1 artinya garis lurus solid (xlContinuous)

'                    ' C. Rapikan lebar kolom otomatis
'                    xlWorkSheet.Columns.AutoFit()

'                    ' ==========================================

'                    ' 6. Simpan sebagai .xlsx murni (51 = xlOpenXMLWorkbook)
'                    xlWorkBook.SaveAs(saveFileDialog.FileName, 51)

'                    ' 7. Tutup Excel dan bersihkan memori RAM
'                    xlWorkBook.Close()
'                    xlApp.Quit()

'                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkSheet)
'                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkBook)
'                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApp)

'                    ActivityLogger.LogActivity(0, 1, "EXPORT", "Mengekspor " & selectedRows.Count & " data dokumen ke file Excel")

'                    MessageBox.Show("Data berhasil diekspor ke file Excel (.xlsx) murni!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

'                Catch ex As Exception
'                    MessageBox.Show("Gagal mengekspor file. Pastikan Microsoft Excel terinstal di komputer. Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                Finally
'                    ' Kembalikan kursor ke normal
'                    Me.Cursor = Cursors.Default
'                End Try
'            End If
'        End Using
'    End Sub

'    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
'        ' Memastikan yang diklik adalah baris data (bukan header kolom yang memiliki index -1)
'        If e.RowIndex >= 0 Then

'            ' Mendapatkan ID atau data acuan dari baris yang diklik (contoh mengambil data dari kolom pertama/index 0)
'            Dim idData As String = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

'            ' Jika yang dipencet adalah kolom ke 8 (Index 7)
'            If e.ColumnIndex = 7 Then
'                Dim previewFrom As New MainUpload(idData, FormMode.Preview)

'                previewFrom.ShowDialog()
'            ElseIf e.ColumnIndex = 8 Then
'                Dim editForm As New MainUpload(idData, FormMode.Edit)

'                editForm.ShowDialog()
'                Search() ' Setelah menutup form edit, refresh data grid view agar data terbaru muncul
'            End If
'        End If
'    End Sub

'    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
'        ' button hapus

'        DataGridView1.EndEdit()

'        ' 1. Kumpulkan data baris yang kolom pertamanya (checkbox) bernilai True
'        Dim selectedRows As New List(Of DataGridViewRow)()
'        For Each row As DataGridViewRow In DataGridView1.Rows
'            If Not row.IsNewRow Then
'                Dim isChecked As Boolean = False
'                If row.Cells(0).Value IsNot Nothing AndAlso Boolean.TryParse(row.Cells(0).Value.ToString(), isChecked) Then
'                    If isChecked Then
'                        selectedRows.Add(row)
'                    End If
'                End If
'            End If
'        Next

'        ' 2. Validasi jika tidak ada data yang dicentang
'        If selectedRows.Count = 0 Then
'            ' Teks peringatan disesuaikan menjadi 'dihapus'
'            MessageBox.Show("Tidak ada data yang dicentang untuk dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Return
'        End If

'        ' 3. Tampilkan konfirmasi sebelum menghapus
'        Dim result As DialogResult = MessageBox.Show("Semua data yang terseleksi akan dihapus!" & vbCrLf & "Apakah anda yakin ingin menghapus data ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

'        If result = DialogResult.Yes Then
'            Try
'                ' 4. Koneksi dan Eksekusi Database
'                Using conn As New SQLiteConnection(connectionString)
'                    conn.Open()

'                    ' Menggunakan Transaction agar proses update multiple-row sangat cepat
'                    Using transaction = conn.BeginTransaction()

'                        ' Catatan: Karena kolom "id" tidak diload ke DataGridView, kita gunakan "nomor_berkas" sebagai acuan
'                        Dim queryDelete As String = "UPDATE dokumen SET is_active = 0 WHERE nomor_berkas = @nomor_berkas;"

'                        Using command As New SQLiteCommand(queryDelete, conn, transaction)
'                            ' Definisikan parameter sekali saja di luar loop
'                            command.Parameters.Add("@nomor_berkas", DbType.String)

'                            ' Hapus data dengan mengubah is_active lalu mengiterasikannya ke setiap data yang terseleksi
'                            For Each row As DataGridViewRow In selectedRows
'                                ' Ambil value nomor_berkas dari kolom "NoBerkas"
'                                Dim nomorBerkas As String = row.Cells("NoBerkas").Value.ToString()

'                                ' Isi parameter dan eksekusi
'                                command.Parameters("@nomor_berkas").Value = nomorBerkas
'                                command.ExecuteNonQuery()
'                            Next
'                        End Using

'                        ' Jika semua perulangan berhasil, simpan perubahan secara permanen (commit)
'                        transaction.Commit()
'                    End Using
'                End Using

'                Try
'                    ActivityLogger.LogActivity(0, 1, "DELETE", "Menghapus " & selectedRows.Count & " data dokumen")
'                Catch exLog As Exception
'                    ' Abaikan jika class log tidak merespon
'                End Try

'                ' Tampilkan pesan berhasil
'                MessageBox.Show(selectedRows.Count & " data berhasil dihapus!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

'                ' 5. Refresh DataGridView agar data yang baru dihapus (is_active = 0) hilang dari tabel
'                Search()

'            Catch ex As Exception
'                MessageBox.Show("Terjadi kesalahan saat menghapus data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            End Try
'        End If
'    End Sub

'    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

'    End Sub
'End Class