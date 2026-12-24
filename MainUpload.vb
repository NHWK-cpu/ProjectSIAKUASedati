Imports System.Data.SQLite
Imports System.Drawing.Imaging
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Runtime.InteropServices
Imports Docnet.Core
Imports Docnet.Core.Models
Imports Docnet.Core.Readers
Imports Tesseract
Imports System.Diagnostics
Imports System.Text.RegularExpressions


Public Enum FormMode
    Normal
    Preview
    Edit
End Enum

Public Class MainUpload
    Private connectionString As String = "Data Source=siakua.db;Version=3;"
    Private nomorBerkas As String
    Private modeForm As FormMode
    Private filePDFDipilih As String = ""
    Private tabelInstansi As New DataTable()
    Private isPDFUpdated As Boolean = False
    Private fileUploadedID As Integer = 0
    Private fileTujuan As String = ""
    Private filePathRelative As String = ""
    Private overlayPanel As Panel
    Private overlayLabel As Label
    Private kategoriSuratChanged As Boolean = False
    Private ocrEngine As TesseractEngine

    Public Sub New()

        InitializeComponent()

    End Sub
    Public Sub New(nomorBerkas As String, mode As FormMode)

        InitializeComponent()

        Me.nomorBerkas = nomorBerkas
        Me.modeForm = mode


    End Sub

    Private Sub MainUpload_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ocrEngine = New TesseractEngine(Path.Combine(Application.StartupPath, "tessdata"), "ind", EngineMode.Default)
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "dd MMMM yyyy"
        With DateTimePicker1
            ' 1. Typography modern
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Regular)

            ' 2. Format tanggal yang rapi dan standar
            .Format = DateTimePickerFormat.Custom
            .CustomFormat = "dd MMMM yyyy"

            ' 3. Palet warna pop-up kalender
            .CalendarTitleBackColor = Color.FromArgb(34, 112, 70)       ' Hijau elegan / forest green
            .CalendarTitleForeColor = Color.White
            .CalendarMonthBackground = Color.White
            .CalendarForeColor = Color.FromArgb(45, 45, 45)             ' Teks abu-abu gelap
            .CalendarTrailingForeColor = Color.FromArgb(170, 170, 170) ' Tanggal bulan lain abu-abu soft
        End With

        If modeForm = FormMode.Normal Then
            Button1.Visible = False
        End If

        ' Isi data Instansi

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT * FROM instansi"

                Using command As New SQLiteCommand(query, conn)
                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(tabelInstansi)
                    End Using
                End Using
            End Using

            ' Iterasi DataTable
            For Each row As DataRow In tabelInstansi.Rows
                ComboBox2.Items.Add(row("nama").ToString())
                ComboBox3.Items.Add(row("nama").ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        ' Muat data jika dalam mode preview (nomorBerkasPreview tidak kosong)
        If Not String.IsNullOrWhiteSpace(nomorBerkas) Then
            Select Case modeForm
                Case FormMode.Preview
                    LoadPreviewData(nomorBerkas)
                Case FormMode.Edit
                    LoadEditData(nomorBerkas)
            End Select
        End If

        ApplyScaling()
    End Sub

    ''' <summary>
    ''' Menyesuaikan font dan ukuran komponen form Upload/Preview/Edit
    ''' secara proporsional berdasarkan resolusi layar aktif agar tampilan
    ''' sangat jelas, nyaman dibaca, dan tidak ada elemen yang terpotong di 720p/1080p.
    ''' </summary>
    Private Sub ApplyScaling()
        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()
        Dim formW As Integer = Me.ClientSize.Width
        Dim formH As Integer = Me.ClientSize.Height

        If formW <= 0 OrElse formH <= 0 Then Return

        ' Padding dan margin yang nyaman
        Dim paddingX As Integer = CInt(Math.Max(12, 22 * scale))
        Dim paddingY As Integer = CInt(Math.Max(10, 16 * scale))

        ' --- Label judul (Label8: "Upload Dokumen" / "Preview Dokumen" / "Edit Dokumen") ---
        Dim titleFontSize As Single = ScreenScalingHelper.ScaledFontSize(24.0F, scale)
        Label8.Font = New Font("Book Antiqua", titleFontSize, FontStyle.Bold)
        Label8.Location = New Point(paddingX, paddingY)

        Dim contentTop As Integer = Label8.Bottom + CInt(10 * scale)
        Dim availableH As Integer = formH - contentTop - paddingY
        If availableH < 320 Then availableH = 320

        ' Lebar area konten utama
        Dim availableW As Integer = formW - (paddingX * 2)

        ' Pembagian lebar: Panel1 (formulir) ~56%, PDF Viewer ~44%
        Dim gap As Integer = CInt(Math.Max(12, 16 * scale))
        Dim panel1W As Integer = CInt((availableW - gap) * 0.56)
        If panel1W < 400 Then panel1W = 400
        If panel1W > 780 Then panel1W = 780

        Dim pdfW As Integer = availableW - panel1W - gap
        If pdfW < 240 Then pdfW = 240

        ' --- Atur Posisi & Ukuran Panel1 ---
        Panel1.Location = New Point(paddingX, contentTop)
        Panel1.Size = New Size(panel1W, availableH)

        ' Tata letak kontrol di dalam Panel1
        LayoutPanel1Controls(panel1W, availableH, scale)

        ' --- Atur Posisi & Ukuran Area PDF ---
        Dim pdfX As Integer = Panel1.Right + gap
        Dim pdfY As Integer = contentTop

        ' Tombol Aksi PDF (Button2: Ubah, Button4: Download, Button1: Lihat)
        Dim btnH As Integer = CInt(Math.Max(32, 38 * scale))
        Dim btnFont As Single = ScreenScalingHelper.ScaledFontSize(10.5F, scale)

        Button2.Font = New Font("Segoe UI", btnFont, FontStyle.Bold)
        Button4.Font = New Font("Segoe UI", btnFont, FontStyle.Bold)
        Button1.Font = New Font("Segoe UI", btnFont, FontStyle.Bold)

        Dim visibleBtnCount As Integer = If(Button1.Visible, 3, 2)
        Dim btnGap As Integer = CInt(6 * scale)
        Dim btnW As Integer = CInt((pdfW - ((visibleBtnCount - 1) * btnGap)) / visibleBtnCount)
        If btnW < 70 Then btnW = 70

        Button2.Location = New Point(pdfX, pdfY)
        Button2.Size = New Size(btnW, btnH)

        Button4.Location = New Point(Button2.Right + btnGap, pdfY)
        Button4.Size = New Size(btnW, btnH)

        If Button1.Visible Then
            Button1.Location = New Point(Button4.Right + btnGap, pdfY)
            Button1.Size = New Size(btnW, btnH)
        End If

        Dim pdfViewerY As Integer = pdfY + btnH + CInt(8 * scale)
        Dim pdfViewerH As Integer = availableH - (btnH + CInt(8 * scale))
        If pdfViewerH < 180 Then pdfViewerH = 180

        WebView21.Location = New Point(pdfX, pdfViewerY)
        WebView21.Size = New Size(pdfW, pdfViewerH)

        PanelPdfPlaceholder.Location = New Point(pdfX, pdfViewerY)
        PanelPdfPlaceholder.Size = New Size(pdfW, pdfViewerH)
        lblPdfPlaceholder.Font = New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(12.0F, scale), FontStyle.Regular)
    End Sub

    ''' <summary>
    ''' Menata ulang kontrol di dalam Panel1 (Formulir Upload/Edit) agar ukuran teks besar dan nyaman dibaca.
    ''' </summary>
    Private Sub LayoutPanel1Controls(panel1W As Integer, panel1H As Integer, scale As Single)
        Dim padding As Integer = CInt(14 * scale)
        Dim col1X As Integer = padding
        Dim col2X As Integer = CInt((panel1W / 2) + (6 * scale))
        Dim colW As Integer = CInt((panel1W / 2) - padding - (6 * scale))
        If colW < 160 Then colW = 160

        Dim labelFontSize As Single = ScreenScalingHelper.ScaledFontSize(13.0F, scale)
        Dim inputFontSize As Single = ScreenScalingHelper.ScaledFontSize(12.0F, scale)

        Dim labelFont As New Font("Book Antiqua", labelFontSize, FontStyle.Regular)
        Dim inputFont As New Font("Segoe UI", inputFontSize, FontStyle.Regular)

        Dim lblH As Integer = CInt(Math.Max(22, 26 * scale))
        Dim inputH As Integer = CInt(Math.Max(32, 38 * scale))
        Dim btn3H As Integer = CInt(Math.Max(38, 46 * scale))

        ' Atur font semua label
        For Each lbl As Label In {Label1, Label2, Label3, Label4, Label5, Label6, Label7}
            lbl.Font = labelFont
            lbl.AutoSize = True
        Next

        Dim y As Integer = CInt(12 * scale)

        ' Baris 1: Nomor Berkas & Jenis Surat
        Label1.Location = New Point(col1X, y)
        Label2.Location = New Point(col2X, y)
        y += lblH + CInt(2 * scale)

        TextBox1.Font = inputFont
        TextBox1.Location = New Point(col1X, y)
        TextBox1.Size = New Size(colW, inputH)

        Button5.Font = inputFont
        Button5.Location = New Point(col2X, y)
        Button5.Size = New Size(colW, inputH)

        y += inputH + CInt(10 * scale)

        ' Baris 2: Alamat/Instansi Asal & Alamat/Instansi Tujuan
        Label7.Location = New Point(col1X, y)
        Label3.Location = New Point(col2X, y)
        y += lblH + CInt(2 * scale)

        ComboBox2.Font = inputFont
        ComboBox2.Location = New Point(col1X, y)
        ComboBox2.Size = New Size(colW, inputH)

        ComboBox3.Font = inputFont
        ComboBox3.Location = New Point(col2X, y)
        ComboBox3.Size = New Size(colW, inputH)

        y += inputH + CInt(10 * scale)

        ' Baris 3: Tanggal Surat & Nama Pemohon
        Label4.Location = New Point(col1X, y)
        Label5.Location = New Point(col2X, y)
        y += lblH + CInt(2 * scale)

        DateTimePicker1.Font = inputFont
        DateTimePicker1.Location = New Point(col1X, y)
        DateTimePicker1.Size = New Size(colW, inputH)

        Panel2.Location = New Point(col1X - 2, y - 2)
        Panel2.Size = New Size(colW + 4, inputH + 4)

        TextBox3.Font = inputFont
        TextBox3.Location = New Point(col2X, y)
        TextBox3.Size = New Size(colW, inputH)

        y += inputH + CInt(10 * scale)

        ' Baris 4: Perihal (Perlebar penuh)
        Label6.Location = New Point(col1X, y)
        y += lblH + CInt(2 * scale)

        Dim fullW As Integer = (col2X + colW) - col1X
        Dim perihalH As Integer = panel1H - y - btn3H - CInt(22 * scale)
        If perihalH < 50 Then perihalH = 50
        If perihalH > 100 Then perihalH = 100

        TextBox4.Font = inputFont
        TextBox4.Location = New Point(col1X, y)
        TextBox4.Size = New Size(fullW, perihalH)

        ' Baris 5: Button3 (SIMPAN) - Selalu di bagian bawah Panel1
        Button3.Font = New Font("Book Antiqua", ScreenScalingHelper.ScaledFontSize(13.0F, scale), FontStyle.Bold)
        Button3.Location = New Point(col1X, panel1H - btn3H - CInt(12 * scale))
        Button3.Size = New Size(fullW, btn3H)
    End Sub

    Private Sub MainUpload_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyScaling()
    End Sub


    Private Sub LoadPreviewData(nomorBerkas As String)

        Label8.Text = "Preview Dokumen"
        ' Ambil data dari database menggunakan nomorBerkas yang ada di DataGridView
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT 
                                            d.nomor_berkas, 
                                            d.perihal, 
                                            d.nama_pemohon,
                                            i_asal.nama AS instansi_asal, 
                                            i_tujuan.nama AS instansi_tujuan, 
                                            d.tanggal, 
                                            d.status_scan,
                                            k.nama AS kategori_surat,
                                            sf.file_path
                                            FROM dokumen AS d 
                                            LEFT JOIN instansi AS i_asal ON d.instansi_id_asal = i_asal.id 
                                            LEFT JOIN instansi AS i_tujuan ON d.instansi_id_tujuan = i_tujuan.id 
                                            LEFT JOIN kategori_surat AS k ON d.kategori_id = k.id
                                            INNER JOIN scan_files AS sf ON d.scan_id = sf.id
                                            WHERE d.nomor_berkas = @nomor_berkas"
            Using command As New SQLiteCommand(query, conn)
                command.Parameters.AddWithValue("@nomor_berkas", nomorBerkas)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        ' Ambil data dari database dan tampilkan di form preview
                        TextBox1.Text = reader("nomor_berkas").ToString()
                        TextBox1.Enabled = False ' Nonaktifkan TextBox1 agar tidak bisa diedit
                        TextBox4.Text = reader("perihal").ToString()
                        TextBox4.Enabled = False ' Nonaktifkan TextBox4 agar tidak bisa diedit
                        ComboBox2.Text = reader("instansi_asal").ToString()
                        ComboBox2.Enabled = False ' Nonaktifkan ComboBox2
                        ComboBox3.Text = reader("instansi_tujuan").ToString()
                        ComboBox3.Enabled = False ' Nonaktifkan ComboBox3
                        DateTimePicker1.Value = Convert.ToDateTime(reader("tanggal"))
                        DateTimePicker1.Enabled = False ' Nonaktifkan DateTimePicker1
                        Button5.Text = reader("kategori_surat").ToString()
                        Button5.Enabled = False ' Nonaktifkan Button5
                        TextBox3.Text = reader("nama_pemohon").ToString()
                        TextBox3.Enabled = False ' Nonaktifkan TextBox3 agar tidak bisa diedit
                        Button3.Enabled = False ' Nonaktifkan tombol simpan
                        Button3.Visible = False ' Sembunyikan tombol simpan
                        Button2.Enabled = False
                        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
                        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
                        Dim relativePath As String = reader("file_path").ToString()
                        filePathRelative = relativePath
                        Dim absolutePath As String = GetAbsolutePDFPath(relativePath)
                        If File.Exists(absolutePath) Then
                            TampilkanPDF(absolutePath)
                        Else
                            MessageBox.Show("File PDF tidak ditemukan:" & Environment.NewLine & absolutePath,
                                "File Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End Using
            End Using
        End Using

    End Sub

    Private Sub LoadEditData(nomorBerkas As String)

        Label8.Text = "Edit Dokumen"
        ' Ambil data dari database menggunakan nomorBerkas yang ada di DataGridView
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT 
                                            d.nomor_berkas, 
                                            d.perihal, 
                                            d.nama_pemohon,
                                            i_asal.nama AS instansi_asal, 
                                            i_tujuan.nama AS instansi_tujuan, 
                                            d.tanggal, 
                                            d.status_scan,
                                            k.nama AS kategori_surat,
                                            sf.file_path
                                            FROM dokumen AS d 
                                            LEFT JOIN instansi AS i_asal ON d.instansi_id_asal = i_asal.id 
                                            LEFT JOIN instansi AS i_tujuan ON d.instansi_id_tujuan = i_tujuan.id 
                                            LEFT JOIN kategori_surat AS k ON d.kategori_id = k.id
                                            INNER JOIN scan_files AS sf ON d.scan_id = sf.id
                                            WHERE d.nomor_berkas = @nomor_berkas"
            Using command As New SQLiteCommand(query, conn)
                command.Parameters.AddWithValue("@nomor_berkas", nomorBerkas)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        ' Ambil data dari database dan tampilkan di form preview
                        TextBox1.Text = reader("nomor_berkas").ToString()
                        TextBox1.Enabled = False ' Nonaktifkan TextBox1 agar tidak bisa diedit
                        TextBox4.Text = reader("perihal").ToString()
                        ComboBox2.Text = reader("instansi_asal").ToString()
                        ComboBox3.Text = reader("instansi_tujuan").ToString()
                        DateTimePicker1.Value = Convert.ToDateTime(reader("tanggal"))
                        Button5.Text = reader("kategori_surat").ToString()
                        TextBox3.Text = reader("nama_pemohon").ToString()
                        Dim relativePath As String = reader("file_path").ToString()
                        filePathRelative = relativePath
                        Dim absolutePath As String = GetAbsolutePDFPath(relativePath)
                        If File.Exists(absolutePath) Then
                            TampilkanPDF(absolutePath)
                        Else
                            MessageBox.Show("File PDF tidak ditemukan:" & Environment.NewLine & absolutePath,
                                "File Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End Using
            End Using
        End Using

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        'nomor berkas
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        'tanggal surat
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        'nama pemohon
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged
        'perihal
    End Sub

    ' Fungsi untuk Cross Check Instansi
    Private Function GetOrInsertInstansi(namaInstansi As String, conn As SQLiteConnection) As Integer
        Dim instansiId As Integer = 0

        ' Cek apakah instansi sudah ada
        Dim checkQuery As String = "SELECT id FROM instansi WHERE nama = @nama LIMIT 1"
        Using cmdCheck As New SQLiteCommand(checkQuery, conn)
            cmdCheck.Parameters.AddWithValue("@nama", namaInstansi)
            Dim result = cmdCheck.ExecuteScalar()

            If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                ' Jika ada, ambil ID-nya
                instansiId = Convert.ToInt32(result)
            Else
                ' Jika tidak ada, insert baru
                Dim insertQuery As String = "INSERT INTO instansi (nama, is_active) VALUES (@nama, 1); SELECT last_insert_rowid();"
                Using cmdInsert As New SQLiteCommand(insertQuery, conn)
                    cmdInsert.Parameters.AddWithValue("@nama", namaInstansi)
                    instansiId = Convert.ToInt32(cmdInsert.ExecuteScalar())
                End Using
            End If
        End Using

        Return instansiId
    End Function

    ' Fungsi untuk cross check Kategori Surat
    Private Function GetOrInsertKategori(namaKategori As String, conn As SQLiteConnection) As Integer
        Dim kategoriId As Integer = 0

        ' Cek apakah kategori sudah ada
        Dim checkQuery As String = "SELECT id FROM kategori_surat WHERE nama = @nama LIMIT 1"
        Using cmdCheck As New SQLiteCommand(checkQuery, conn)
            cmdCheck.Parameters.AddWithValue("@nama", namaKategori)
            Dim result = cmdCheck.ExecuteScalar()

            If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                ' Jika ada, ambil ID-nya
                kategoriId = Convert.ToInt32(result)
            Else
                ' Panggil Form Pop-Up
                Dim formPopUp As New PopUpJenisSuratBaru()
                formPopUp.SetPesan(namaKategori)

                ' Tampilkan form dan tunggu sampai user memilih
                Dim hasilDialog = formPopUp.ShowDialog()

                ' Cek apakah user memilih OK (mengklik masuk/keluar) dan pilihannya tidak kosong
                If hasilDialog = DialogResult.OK AndAlso formPopUp.PilihanJenisSurat <> "" Then
                    Dim jenisSuratBaru As String = formPopUp.PilihanJenisSurat

                    ' Insert data baru dengan jenis surat yang dipilih
                    Dim insertQuery As String = "INSERT INTO kategori_surat (jenis_surat, nama, is_active) VALUES (@jenis_surat, @nama, 1); SELECT last_insert_rowid();"
                    Using cmdInsert As New SQLiteCommand(insertQuery, conn)
                        cmdInsert.Parameters.AddWithValue("@jenis_surat", jenisSuratBaru)
                        cmdInsert.Parameters.AddWithValue("@nama", namaKategori)
                        kategoriId = Convert.ToInt32(cmdInsert.ExecuteScalar())
                    End Using
                Else
                    ' Jika user klik Batal atau close popup
                    Return 0
                End If
            End If
        End Using

        Return kategoriId
    End Function

    ' Fungsi untuk mengosongkan semua isian form
    Private Sub ClearForm()
        ' Kembalikan ComboBox ke posisi kosong
        kategoriSuratChanged = False
        Button5.Text = "Pilih Jenis Surat"

        ComboBox2.SelectedIndex = -1
        ComboBox2.Text = ""

        ComboBox3.SelectedIndex = -1
        ComboBox3.Text = ""

        ' Bersihkan semua TextBox
        TextBox1.Clear() ' Nomor berkas
        TextBox3.Clear() ' Nama pemohon
        TextBox4.Clear() ' Perihal

        ' Reset tanggal ke hari ini
        DateTimePicker1.Value = DateTime.Now

        If WebView21.CoreWebView2 IsNot Nothing Then
            WebView21.CoreWebView2.Navigate("about:blank")
        End If

        ' Opsional: Pindahkan kursor (fokus) kembali ke isian pertama
        TextBox1.Focus()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        ' Validasi apakah edit data atau insert data baru
        If modeForm = FormMode.Edit Then

            Try
                Using connection As New SQLiteConnection(connectionString)
                    connection.Open()

                    ' ============================================
                    ' 1. Cek apakah user mengganti PDF
                    ' ============================================

                    Dim lokasiPDFBaru As String = ""

                    If Not String.IsNullOrWhiteSpace(filePDFDipilih) Then

                        lokasiPDFBaru = SimpanPDF()

                        If String.IsNullOrWhiteSpace(lokasiPDFBaru) Then
                            Return
                        End If

                    End If


                    ' ============================================
                    ' 2. Ambil ID dokumen
                    ' ============================================

                    Dim dokumenId As Integer = 0

                    Dim getIdQuery As String =
                "SELECT id FROM dokumen " &
                "WHERE nomor_berkas = @nomor_berkas " &
                "LIMIT 1"

                    Using commandGetId As New SQLiteCommand(getIdQuery, connection)

                        commandGetId.Parameters.AddWithValue(
                    "@nomor_berkas",
                    TextBox1.Text.Trim()
                )

                        Dim result = commandGetId.ExecuteScalar()

                        If result Is Nothing OrElse
                   DBNull.Value.Equals(result) Then

                            MessageBox.Show(
                        "Dokumen tidak ditemukan.",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                            Return

                        End If

                        dokumenId = Convert.ToInt32(result)

                    End Using


                    ' ============================================
                    ' 3. Ambil scan_id dari dokumen
                    ' ============================================

                    Dim scanId As Integer = 0

                    Dim getScanIdQuery As String =
                "SELECT scan_id FROM dokumen " &
                "WHERE id = @id"

                    Using commandGetScanId As New SQLiteCommand(
                getScanIdQuery,
                connection
            )

                        commandGetScanId.Parameters.AddWithValue(
                    "@id",
                    dokumenId
                )

                        Dim resultScan =
                    commandGetScanId.ExecuteScalar()

                        If resultScan IsNot Nothing AndAlso
                   Not DBNull.Value.Equals(resultScan) Then

                            scanId = Convert.ToInt32(resultScan)

                        End If

                    End Using


                    ' ============================================
                    ' 4. Dapatkan ID kategori
                    ' ============================================

                    Dim idKategori As Integer =
                GetOrInsertKategori(
                    Button5.Text.Trim(),
                    connection
                )

                    If idKategori = 0 Then
                        Return
                    End If


                    ' ============================================
                    ' 5. Dapatkan ID instansi asal
                    ' ============================================

                    Dim idInstansiAsal As Integer =
                GetOrInsertInstansi(
                    ComboBox2.Text.Trim(),
                    connection
                )


                    ' ============================================
                    ' 6. Dapatkan ID instansi tujuan
                    ' ============================================

                    Dim idInstansiTujuan As Integer =
                GetOrInsertInstansi(
                    ComboBox3.Text.Trim(),
                    connection
                )


                    ' ============================================
                    ' 7. UPDATE data dokumen
                    ' ============================================

                    Dim query As String =
                "UPDATE dokumen SET " &
                "kategori_id = @kategori_id, " &
                "perihal = @perihal, " &
                "instansi_id_asal = @instansi_id_asal, " &
                "instansi_id_tujuan = @instansi_id_tujuan, " &
                "nama_pemohon = @nama_pemohon, " &
                "tanggal = @tanggal " &
                "WHERE nomor_berkas = @nomor_berkas"


                    Using command As New SQLiteCommand(query, connection)

                        command.Parameters.AddWithValue(
                    "@kategori_id",
                    idKategori
                )

                        command.Parameters.AddWithValue(
                    "@instansi_id_asal",
                    idInstansiAsal
                )

                        command.Parameters.AddWithValue(
                    "@instansi_id_tujuan",
                    idInstansiTujuan
                )

                        command.Parameters.AddWithValue(
                    "@nomor_berkas",
                    TextBox1.Text.Trim()
                )

                        command.Parameters.AddWithValue(
                    "@perihal",
                    TextBox4.Text.Trim()
                )

                        command.Parameters.AddWithValue(
                    "@nama_pemohon",
                    TextBox3.Text.Trim()
                )

                        command.Parameters.AddWithValue(
                    "@tanggal",
                    DateTimePicker1.Value
                )

                        Dim jumlahBarisDiubah As Integer =
                    command.ExecuteNonQuery()

                        If jumlahBarisDiubah <= 0 Then

                            MessageBox.Show(
                        "Data tidak ditemukan atau tidak ada perubahan.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                            Return

                        End If

                    End Using


                    ' ============================================
                    ' 8. UPDATE file_path jika PDF diganti
                    ' ============================================

                    If isPDFUpdated AndAlso scanId > 0 Then

                        Dim updateFileQuery As String =
                    "UPDATE scan_files SET " &
                    "file_path = @file_path " &
                    "WHERE id = @scan_id"

                        Using commandUpdateFile As New SQLiteCommand(
                    updateFileQuery,
                    connection
                )

                            commandUpdateFile.Parameters.AddWithValue(
                        "@file_path",
                        filePathRelative
                    )

                            commandUpdateFile.Parameters.AddWithValue(
                        "@scan_id",
                        scanId
                    )

                            commandUpdateFile.ExecuteNonQuery()

                        End Using

                    End If


                    ' ============================================
                    ' 9. Catat aktivitas
                    ' ============================================

                    ActivityLogger.LogActivity(
                dokumenId,
                1,
                "UPDATE",
                "Mengupdate dokumen dengan nomor berkas: " &
                TextBox1.Text
            )

                End Using


                MessageBox.Show(
            "Data berhasil diperbarui.",
            "Berhasil",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

                Me.Close()

                Return

            Catch ex As Exception

                MessageBox.Show(
            "Gagal mengupdate data: " & ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
                Return

            End Try

        End If

        ' Validasi input kosong
        If String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse String.IsNullOrWhiteSpace(ComboBox3.Text) OrElse kategoriSuratChanged = False Then
            MessageBox.Show("Identitas surat tidak boleh kosong!")
            Return
        End If

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()

                Dim cekNomorQuery As String = "SELECT COUNT(*) FROM dokumen WHERE nomor_berkas = @nomor_berkas"
                Using cmdCek As New SQLiteCommand(cekNomorQuery, conn)
                    cmdCek.Parameters.AddWithValue("@nomor_berkas", TextBox1.Text.Trim())
                    Dim jumlah As Integer = Convert.ToInt32(cmdCek.ExecuteScalar())

                    If jumlah > 0 Then
                        ' Tampilkan pop-up peringatan dan batalkan proses simpan
                        MessageBox.Show("Nomor berkas sudah ada, mohon periksa kembali", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' 1. Dapatkan ID Kategori (Cari atau buat baru otomatis)
                ' 1. Dapatkan ID Kategori terlebih dahulu
                Dim idKategori As Integer = GetOrInsertKategori(Button5.Text.Trim(), conn)
                If idKategori = 0 Then
                    Return
                End If

                ' 2. Baru panggil SimpanPDF setelah kategori terdaftar di DB
                If Not String.IsNullOrWhiteSpace(filePDFDipilih) Then
                    Dim lokasiPDF As String = SimpanPDF()

                    If String.IsNullOrWhiteSpace(lokasiPDF) Then
                        Return
                    End If
                End If

                ' 2. Dapatkan ID Instansi Asal
                Dim idInstansiAsal As Integer = GetOrInsertInstansi(ComboBox2.Text.Trim(), conn)

                ' 3. Dapatkan ID Instansi Tujuan
                Dim idInstansiTujuan As Integer = GetOrInsertInstansi(ComboBox3.Text.Trim(), conn)

                ' 4. Insert ke tabel dokumen menggunakan ID yang sudah valid

                ' Insert ke tabel scan_files apabila ada file yang terupdate
                If isPDFUpdated = True Then
                    Dim queryUploadFile As String = "INSERT INTO scan_files " &
                        "(uploaded_by, file_path, tipe_file, created_at) " &
                        "VALUES (1, @file_path, @type, (SELECT datetime('now', 'localtime'))); " &
                        "SELECT last_insert_rowid();"

                    Using command As New SQLiteCommand(queryUploadFile, conn)
                        command.Parameters.AddWithValue("@file_path", filePathRelative)
                        command.Parameters.AddWithValue("@type", "PDF")
                        fileUploadedID = Convert.ToInt32(command.ExecuteScalar())
                    End Using
                End If

                ' Saya menambahkan kategori_id ke dalam query agar sesuai dengan diagram database
                Dim query As String = "INSERT INTO dokumen " &
                                      "(kategori_id, scan_id, created_by, nomor_berkas, perihal, instansi_id_asal, instansi_id_tujuan, nama_pemohon, tanggal, status_scan) " &
                                      "VALUES (@kategori_id, @scan_id, 1, @nomor_berkas, @perihal, @instansi_id_asal, @instansi_id_tujuan, @nama_pemohon, @tanggal, @status_scan); " &
                                      "SELECT last_insert_rowid();"

                Dim dokumenIdBaru As Integer = 0

                Using command As New SQLiteCommand(query, conn)
                    ' parameter ID (bentuknya angka/integer)
                    command.Parameters.AddWithValue("@kategori_id", idKategori)
                    command.Parameters.AddWithValue("@instansi_id_asal", idInstansiAsal)
                    command.Parameters.AddWithValue("@instansi_id_tujuan", idInstansiTujuan)
                    If fileUploadedID <> 0 Then
                        command.Parameters.AddWithValue("@scan_id", fileUploadedID)
                    ElseIf fileUploadedID = 0 Then
                        command.Parameters.AddWithValue("@scan_id", DBNull.Value)
                    End If

                    ' Masukkan teks biasa
                    command.Parameters.AddWithValue("@nomor_berkas", TextBox1.Text)
                    command.Parameters.AddWithValue("@perihal", TextBox4.Text)
                    command.Parameters.AddWithValue("@nama_pemohon", TextBox3.Text)
                    command.Parameters.AddWithValue("@tanggal", DateTimePicker1.Value)
                    If fileUploadedID <> 0 Then
                        command.Parameters.AddWithValue("@status_scan", "tersedia")
                    ElseIf fileUploadedID = 0 Then
                        command.Parameters.AddWithValue("@status_scan", "tidak tersedia")
                    End If

                    ' Gunakan ExecuteScalar alih-alih ExecuteNonQuery untuk mendapatkan ID-nya
                    dokumenIdBaru = Convert.ToInt32(command.ExecuteScalar())
                End Using

                ActivityLogger.LogActivity(dokumenIdBaru, 1, "INPUT", "Menambahkan dokumen baru dengan nomor berkas: " & TextBox1.Text)

            End Using

            MessageBox.Show("Data berhasil disimpan.")

            ClearForm()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message)
        End Try
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        'alamat awal
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        'alamat tujuan
    End Sub
    Private Sub WebView21_Click(sender As Object, e As EventArgs) Handles WebView21.Click
        ' Jika ditekan dan webview tidak mengandung konten apapun, maka memunculkan dialog file picker agar user bisa memasukkan file
    End Sub

    Private Sub PilihFilePDF()

        Using ofd As New OpenFileDialog()

            ofd.Title = "Pilih Dokumen"
            ofd.Filter = "Dokumen (*.pdf;*.jpg;*.jpeg;*.png)|*.pdf;*.jpg;*.jpeg;*.png"
            ofd.Multiselect = False

            If ofd.ShowDialog() = DialogResult.OK Then
                filePDFDipilih = ofd.FileName

                TampilkanPDF(filePDFDipilih)

                TampilkanNotifikasiScan(filePDFDipilih)
            End If

        End Using

    End Sub

    Private Async Sub TampilkanNotifikasiScan(filepath As String)
        Dim PopUpWindow = New PopUpScan()
        If PopUpWindow.ShowDialog() = DialogResult.Yes Then

            ShowOverlay()
            overlayLabel.Text = "Loading... 0%"

            ' Handler progress untuk mengupdate teks persentase pada Label
            ' Handler progress untuk mengupdate teks persentase pada Label
            Dim progressHandler As IProgress(Of Integer) = New Progress(Of Integer)(
                Sub(persen)
                    overlayLabel.Text = $"Loading ... {persen}%"
                End Sub
            )

            Try
                Dim ekstensi As String = Path.GetExtension(filepath).ToLower()
                Dim hasilOCR As String = ""

                ' 1. Cek tipe file yang diunggah
                If ekstensi = ".pdf" Then
                    ' Jika PDF, jalankan fungsi pemecah PDF ke gambar
                    hasilOCR = Await OCRPDFAsync(filepath, progressHandler)

                ElseIf ekstensi = ".jpg" OrElse ekstensi = ".jpeg" OrElse ekstensi = ".png" Then
                    ' Jika Gambar, langsung kirim ke Tesseract (tanpa Docnet)
                    ' Jalankan di Task.Run agar UI tidak freeze
                    hasilOCR = Await Task.Run(Function() JalankanOCRDariFile(filepath))
                    ' Langsung set ke 100% karena hanya memproses 1 halaman gambar
                    progressHandler.Report(100)

                Else
                    ' Handle file lain (seperti .docx yang tidak disupport Tesseract secara langsung)
                    MessageBox.Show(
                        "Format file " & ekstensi & " tidak didukung untuk proses OCR otomatis.",
                        "Format Tidak Didukung",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
                    HideOverlay()
                    Return
                End If

                ' Tampilkan status 100% dan beri jeda singkat agar terlihat oleh pengguna
                overlayLabel.Text = "Memproses OCR... 100%"
                Await Task.Delay(300)

                HideOverlay()

                If String.IsNullOrWhiteSpace(hasilOCR) Then
                    MessageBox.Show(
                        "Proses pengambilan teks pada file gagal atau teks tidak ditemukan.",
                        "OCR",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
                    Return
                End If

                ' Jika OCR BERHASIL MAKA FETCH KE FIELD YANG ADA
                ' ============================================================
                ' HASIL EXTRACTION DAN DEBUGGING KE MESSAGEBOX
                ' ============================================================

                Dim noSurat As String = ExtraksiNomorSurat(hasilOCR)
                Dim perihalSurat As String = ExtraksiPerihal(hasilOCR)
                Dim jenisSurat As String = perihalSurat ' Bisa disesuaikan dengan jenis kategori
                Dim alamatAsal As String = ExtraksiAlamatAsal(hasilOCR)
                Dim alamatTujuan As String = ExtraksiAlamatTujuan(hasilOCR)
                Dim namaPemohon As String = ExtraksiNamaPemohon(hasilOCR)

                ' Deteksi Jenis Surat otomatis berdasarkan OCR & Perihal
                Dim jenisSuratDeteksi As String = DeterminisasiJenisSurat(perihalSurat, hasilOCR)

                TextBox1.Text = noSurat
                ComboBox2.Text = alamatAsal
                ComboBox3.Text = alamatTujuan
                TextBox3.Text = namaPemohon
                TextBox4.Text = perihalSurat
                Button5.Text = jenisSuratDeteksi
                kategoriSuratChanged = True

                If MessageBox.Show(
                    "Teks berhasil discan. Tolong sesuaikan secara manual tanggal dari surat",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
    ) = DialogResult.OK Then

                    FlashHighlight()

                End If

            Catch ex As Exception
                HideOverlay()
                MessageBox.Show(
                    "Gagal mengambil teks pada dokumen." & Environment.NewLine & ex.Message,
                    "OCR Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
            Finally
                HideOverlay()
            End Try

        Else
            MessageBox.Show("File tidak akan discan, Anda harus menginputkan data secara manual.")
        End If
    End Sub

    Private Function DeterminisasiJenisSurat(perihal As String, teksLengkap As String) As String
        Dim p As String = perihal.ToLower()
        Dim t As String = teksLengkap.ToLower()

        ' 1. Cek Surat Masuk
        ' Jika perihal mengandung "undangan" atau tidak diterbitkan oleh KUA setempat
        If p.Contains("undangan") OrElse t.Contains("direktorat jenderal") OrElse t.Contains("bimas islam") Then
            Return "Surat Masuk"
        End If

        ' 2. Cek Kategori Surat Keluar Sesuai Menu Pop-up
        If p.Contains("rekomendasi") OrElse t.Contains("rekomendasi") Then
            Return "Rekomendasi"
        ElseIf p.Contains("kepolisian") OrElse p.Contains("skck") OrElse t.Contains("kepolisian") Then
            Return "Pengantar Kepolisian"
        ElseIf p.Contains("isbat") OrElse t.Contains("isbat nikah") Then
            Return "Pengantar Isbat Nikah"
        ElseIf p.Contains("pengadilan") OrElse p.Contains("pembatalan") OrElse t.Contains("pengadilan agama") Then
            Return "Pengantar Pengadilan"
        ElseIf p.Contains("penolakan") OrElse p.Contains("n7") OrElse t.Contains("model n10") OrElse t.Contains("penolakan") Then
            Return "Penolakan (N7)"
        ElseIf p.Contains("keterangan") OrElse t.Contains("surat keterangan") Then
            Return "Keterangan"
        ElseIf p.Contains("tugas") OrElse t.Contains("surat tugas") Then
            Return "Tugas"
        End If

        ' 3. Default jika merupakan Surat Keluar tetapi tidak masuk kategori spesifik
        Return "Surat Keluar Lainnya"
    End Function

    Private Function SimpanPDF() As String
        If String.IsNullOrWhiteSpace(filePDFDipilih) Then
            Return ""
        End If

        If Not File.Exists(filePDFDipilih) Then
            MessageBox.Show("File yang dipilih tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return ""
        End If

        Try
            ' ============================================================
            ' 1. Ambil Jenis Surat & Kategori Surat
            ' ============================================================
            Dim kategoriNama As String = Button5.Text.Trim()
            Dim jenisSuratNama As String = "Surat Lainnya"

            If Not String.IsNullOrWhiteSpace(kategoriNama) Then
                Using conn As New SQLiteConnection(connectionString)
                    conn.Open()
                    jenisSuratNama = GetJenisSurat(kategoriNama, conn)
                End Using
            End If

            ' Sanitasi nama folder dari karakter yang tidak valid untuk Windows Path
            For Each c As Char In Path.GetInvalidFileNameChars()
                jenisSuratNama = jenisSuratNama.Replace(c, "_"c)
                kategoriNama = kategoriNama.Replace(c, "_"c)
            Next

            ' ============================================================
            ' 2. Buat Path Folder Sesuai Struktur Baru
            ' ============================================================
            Dim folderPDF As String

            ' Hanya "Surat Keluar" yang memiliki subfolder kategori di dalamnya
            If jenisSuratNama.Equals("Surat Keluar", StringComparison.OrdinalIgnoreCase) Then
                folderPDF = Path.Combine(Application.StartupPath, "PDF", "Surat Keluar", kategoriNama)
            ElseIf jenisSuratNama.Equals("Surat Masuk", StringComparison.OrdinalIgnoreCase) Then
                folderPDF = Path.Combine(Application.StartupPath, "PDF", "Surat Masuk")
            Else
                folderPDF = Path.Combine(Application.StartupPath, "PDF", "Surat Lainnya")
            End If

            If Not Directory.Exists(folderPDF) Then
                Directory.CreateDirectory(folderPDF)
            End If

            Dim ekstensi As String = Path.GetExtension(filePDFDipilih).ToLower()
            Dim namaFileUnik As String = Path.GetFileNameWithoutExtension(filePDFDipilih) & "_" & DateTime.Now.ToString("yyyyMMddHHmmss") & ekstensi

            fileTujuan = Path.Combine(folderPDF, namaFileUnik)

            If ekstensi = ".jpg" OrElse ekstensi = ".jpeg" OrElse ekstensi = ".png" Then
                fileTujuan = Path.ChangeExtension(fileTujuan, ".jpg")
                namaFileUnik = Path.GetFileName(fileTujuan)

                ' Kompresi gambar tetap menggunakan metode native Bitmap
                KompresGambar(filePDFDipilih, fileTujuan, 65L)
            ElseIf ekstensi = ".pdf" Then
                Button3.Enabled = False

                ' Buat file temporary untuk menampung hasil kompresi Ghostscript
                Dim tempCompFile As String = Path.Combine(folderPDF, "temp_" & namaFileUnik)

                ' Jalankan kompresi Ghostscript
                JalankanGhostscriptCompress(filePDFDipilih, tempCompFile, 100)

                ' Pengecekan: Bandingkan ukuran hasil kompresi vs file asli
                Dim infoAsli As New FileInfo(filePDFDipilih)
                Dim infoHasil As New FileInfo(tempCompFile)

                If infoHasil.Exists AndAlso infoHasil.Length < infoAsli.Length Then
                    ' Jika hasil kompresi lebih kecil, gunakan hasil kompresi
                    If File.Exists(fileTujuan) Then File.Delete(fileTujuan)
                    File.Move(tempCompFile, fileTujuan)
                Else
                    ' Jika hasil kompresi justru lebih besar / gagal, salin file asli langsung
                    If File.Exists(tempCompFile) Then File.Delete(tempCompFile)
                    File.Copy(filePDFDipilih, fileTujuan, True)
                End If
                Button3.Enabled = True
            End If

            ' Simpan relative path ke database menyesuaikan folder yang dibentuk
            If jenisSuratNama.Equals("Surat Keluar", StringComparison.OrdinalIgnoreCase) Then
                filePathRelative = Path.Combine("PDF", "Surat Keluar", kategoriNama, Path.GetFileName(fileTujuan))
            ElseIf jenisSuratNama.Equals("Surat Masuk", StringComparison.OrdinalIgnoreCase) Then
                filePathRelative = Path.Combine("PDF", "Surat Masuk", Path.GetFileName(fileTujuan))
            Else
                filePathRelative = Path.Combine("PDF", "Surat Lainnya", Path.GetFileName(fileTujuan))
            End If

            isPDFUpdated = True

            Return filePathRelative

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan file." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            isPDFUpdated = False
            Return ""
        End Try
    End Function

    Private Async Sub TampilkanPDF(filePath As String)

        Try

            ' Pastikan WebView2 sudah siap
            Await WebView21.EnsureCoreWebView2Async()

            ' Tampilkan WebView2
            WebView21.Visible = True

            ' Sembunyikan placeholder
            PanelPdfPlaceholder.Visible = False

            ' Buka file PDF
            WebView21.Source = New Uri(filePath)

        Catch ex As Exception

            MessageBox.Show(
                "Gagal membuka file PDF." & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    Private Sub lblPdfPlaceholder_Click(sender As Object, e As EventArgs) Handles lblPdfPlaceholder.Click
        If modeForm <> FormMode.Preview Then
            ' Jika mode bukan preview, maka tampilkan WebView2
            PilihFilePDF()
        End If
    End Sub

    ' ============================================================
    ' HELPER EXTRACTION REGEX FOR OCR
    ' ============================================================

    Private Function ExtraksiNomorSurat(teks As String) As String
        ' Mengambil nomor surat saja dan membuang tanggal di sebelah kanan
        ' Contoh input OCR: "Nomor : 547/Kua.13.10.18/Pw.01/09/2026 21 September 2026"
        Dim match As Match = Regex.Match(teks, "Nomor\s*[:\=-]?\s*([A-Za-z0-9/\.\-_]+)", RegexOptions.IgnoreCase)
        If match.Success Then
            Return match.Groups(1).Value.Trim()
        End If
        Return "-"
    End Function

    Private Function ExtraksiPerihal(teks As String) As String
        ' Mencocokkan: Perihal : REKOMENDASI atau Perihal : Undangan...
        Dim match As Match = Regex.Match(teks, "Perihal\s*[:\=-]?\s*([^\r\n]+)", RegexOptions.IgnoreCase)
        If match.Success Then
            Return match.Groups(1).Value.Trim()
        End If
        Return "-"
    End Function

    Private Function ExtraksiAlamatAsal(teks As String) As String
        ' Alamat Asal umumnya berada di Kop Surat (sebelum teks "Nomor")
        ' Strategi: Ambil baris-baris awal yang mengandung instansi (Kementerian/Kantor/Direktorat/KUA)
        Dim match As Match = Regex.Match(teks, "(KEMENTERIAN[^\r\n]+|KANTOR[^\r\n]+|DIREKTORAT[^\r\n]+)", RegexOptions.IgnoreCase)
        If match.Success Then
            Return match.Groups(1).Value.Trim()
        End If

        ' Alternatif: Ambil baris non-kosong pertama dari teks OCR
        Dim lines() As String = teks.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
        If lines.Length > 0 Then
            Return lines(0).Trim()
        End If

        Return "-"
    End Function

    Private Function ExtraksiAlamatTujuan(teks As String) As String
        ' 1. Normalisasi teks OCR agar baris baru seragam (\n)
        Dim teksClean As String = teks.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)

        ' 2. Pattern fleksibel:
        ' - (?:Kepada\s+)? : Mengakomodasi kata "Kepada " (opsional)
        ' - (?:Yth|Vth|Yh|Yih|Vih)\.? : Toleransi typo Tesseract (Yth, Yh, Vth, Yih, dll)
        ' - [\s\:\=-]*[\r\n]+ : Melewati titik dua/spasi dan pindah baris
        ' - ([\s\S]+?) : Mengambil baris alamat di bawahnya
        ' - Lookahead (?=\r?\n\s*(?:Assalamu|Berdasarkan|Dalam|Dengan|Hari|Tempat|Waktu|\r?\n\r?\n|$)) : Berhenti saat masuk salam/isi
        Dim pattern As String = "(?:Kepada\s+)?(?:Yth|Vth|Yh|Yih|Vih)\.?[\s\:\=-]*[\r\n]+([\s\S]+?)(?=\r?\n\s*(?:Assalamu|Berdasarkan|Dalam|Dengan|Hari|Tempat|Waktu|\r?\n\r?\n|$))"
        Dim match As Match = Regex.Match(teksClean, pattern, RegexOptions.IgnoreCase)

        If match.Success Then
            Dim rawBlock As String = match.Groups(1).Value
            Dim lines() As String = rawBlock.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
            Dim listHasil As New List(Of String)()

            For Each line As String In lines
                Dim trimLine As String = line.Trim()

                ' Stop jika menyentuh kalimat pembuka atau isi surat
                If trimLine.StartsWith("Assalamu", StringComparison.OrdinalIgnoreCase) OrElse
               trimLine.StartsWith("Berdasarkan", StringComparison.OrdinalIgnoreCase) OrElse
               trimLine.StartsWith("Dalam", StringComparison.OrdinalIgnoreCase) OrElse
               trimLine.StartsWith("Dengan", StringComparison.OrdinalIgnoreCase) Then
                    Exit For
                End If

                ' Abaikan jika baris terlalu pendek (sampah OCR)
                If trimLine.Length > 2 Then
                    listHasil.Add(trimLine)
                End If
            Next

            If listHasil.Count > 0 Then
                ' Ambil maksimal 2 baris alamat/tujuan (misal: "Peserrta Undangan ( daftar terlampir)")
                Dim validLines = listHasil.Take(2)
                Return Regex.Replace(String.Join(" ", validLines), "\s+", " ").Trim()
            End If
        End If

        ' 3. Fallback Universal: Jika kata Yth/Yh tidak terdeteksi sama sekali,
        ' cari teks di antara kata "Perihal" dan "Assalamu / Berdasarkan"
        Dim patternFallback As Match = Regex.Match(teksClean, "Perihal[^\n]+\n+[\s\S]*?(?:Kepada|Yth|Yh)?[\s\.\:]*\n+([^\n]+(?:\n+[^\n]+)?)", RegexOptions.IgnoreCase)
        If patternFallback.Success Then
            Dim lines() As String = patternFallback.Groups(1).Value.Split(New Char() {ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
            Dim listFallback As New List(Of String)()

            For Each line As String In lines
                Dim trimLine As String = line.Trim()
                If Not trimLine.StartsWith("Assalamu", StringComparison.OrdinalIgnoreCase) AndAlso
               Not trimLine.StartsWith("Berdasarkan", StringComparison.OrdinalIgnoreCase) AndAlso
               trimLine.Length > 2 Then
                    listFallback.Add(trimLine)
                End If
            Next

            If listFallback.Count > 0 Then
                Return Regex.Replace(String.Join(" ", listFallback.Take(2)), "\s+", " ").Trim()
            End If
        End If

        Return "-"
    End Function

    Private Function ExtraksiNamaPemohon(teks As String) As String
        ' Mengambil nama pemohon tanpa terbaca "Bin" di bawahnya
        ' Contoh OCR: "Nama : SAYYIDAH INTAN LATIFAH"
        Dim match As Match = Regex.Match(teks, "Nama\s*[:\=-]\s*([A-Za-z\s\.',]+)", RegexOptions.IgnoreCase)
        If match.Success Then
            Dim nama As String = match.Groups(1).Value.Trim()

            ' Hapus "Bin" atau "Binti" jika terbaca di akhir baris nama
            nama = Regex.Replace(nama, "\s+(?:Bin|Binti)$", "", RegexOptions.IgnoreCase)

            If Not nama.ToLower().Contains("pendaftaran") AndAlso nama.Length > 2 Then
                Return nama.Trim()
            End If
        End If
        Return "-"
    End Function

    Private Sub PanelPdfPlaceholder_Click(sender As Object, e As EventArgs) Handles PanelPdfPlaceholder.Click
        If modeForm <> FormMode.Preview Then
            ' Jika mode bukan preview, maka tampilkan WebView2
            PilihFilePDF()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Button lihat PDF

        Dim formPDF As New FormPDF()
        formPDF.WindowState = FormWindowState.Maximized
        formPDF.FilePath = GetAbsolutePDFPath(filePathRelative)
        formPDF.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Button ubah pdf
        PilihFilePDF()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Button Download

        ' Button hanya bisa digunakan pada mode Preview/Edit
        If modeForm <> FormMode.Edit AndAlso modeForm <> FormMode.Preview Then
            Return
        End If

        Try
            Dim relativePath As String = ""

            ' ============================================
            ' 1. Ambil file_path dari database
            ' ============================================

            Using conn As New SQLiteConnection(connectionString)
                conn.Open()

                Dim query As String =
                "SELECT sf.file_path " &
                "FROM dokumen AS d " &
                "INNER JOIN scan_files AS sf ON d.scan_id = sf.id " &
                "WHERE d.nomor_berkas = @nomor_berkas " &
                "LIMIT 1"

                Using command As New SQLiteCommand(query, conn)

                    command.Parameters.AddWithValue(
                    "@nomor_berkas",
                    TextBox1.Text.Trim()
                )

                    Dim result = command.ExecuteScalar()

                    If result Is Nothing OrElse DBNull.Value.Equals(result) Then

                        MessageBox.Show(
                        "Dokumen ini tidak memiliki file PDF.",
                        "File Tidak Ditemukan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                        Return

                    End If

                    relativePath = result.ToString()

                End Using
            End Using


            ' ============================================
            ' 2. Ubah relative path menjadi absolute path
            ' ============================================

            Dim absolutePath As String =
            GetAbsolutePDFPath(relativePath)


            ' ============================================
            ' 3. Cek apakah file benar-benar ada
            ' ============================================

            If String.IsNullOrWhiteSpace(absolutePath) OrElse
           Not File.Exists(absolutePath) Then

                MessageBox.Show(
                "File PDF tidak ditemukan di folder penyimpanan." &
                Environment.NewLine &
                absolutePath,
                "File Tidak Ditemukan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

                Return

            End If


            ' ============================================
            ' 4. Tampilkan SaveFileDialog
            ' ============================================

            Using sfd As New SaveFileDialog()

                sfd.Title = "Simpan Dokumen"
                'sfd.Filter = "PDF Files (*.pdf)|*.pdf"
                'sfd.DefaultExt = "pdf"
                sfd.AddExtension = True

                ' Gunakan nama file yang tersimpan
                sfd.FileName = Path.GetFileName(absolutePath)


                ' ============================================
                ' 5. User memilih lokasi penyimpanan
                ' ============================================

                If sfd.ShowDialog() <> DialogResult.OK Then
                    Return
                End If


                ' ============================================
                ' 6. Salin file
                ' ============================================

                File.Copy(
                absolutePath,
                sfd.FileName,
                True
            )


                ' ============================================
                ' 7. Berikan informasi
                ' ============================================

                MessageBox.Show(
                "Dokumen berhasil disimpan ke:" &
                Environment.NewLine &
                sfd.FileName,
                "Download Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            End Using


        Catch ex As Exception

            MessageBox.Show(
            "Gagal menyimpan dokumen PDF." &
            Environment.NewLine &
            ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

        End Try

    End Sub

    Private Function GetAbsolutePDFPath(relativePath As String) As String

        If String.IsNullOrWhiteSpace(relativePath) Then
            Return ""
        End If

        Return Path.Combine(
            Application.StartupPath,
            relativePath
        )

    End Function

    Private Async Function OCRPDFAsync(pdfPath As String, progress As IProgress(Of Integer)) As Task(Of String)
        Return Await Task.Run(Function()
                                  Dim hasilOCR As New Text.StringBuilder()
                                  Dim tempFolder As String = Path.Combine(Application.StartupPath, "temp_ocr")

                                  Try
                                      If Not Directory.Exists(tempFolder) Then
                                          Directory.CreateDirectory(tempFolder)
                                      End If

                                      Using docReader As IDocLib = DocLib.Instance
                                          Using doc As IDocReader = docReader.GetDocReader(pdfPath, New PageDimensions(2000, 2000))
                                              Dim totalPages As Integer = doc.GetPageCount()

                                              For i As Integer = 0 To totalPages - 1
                                                  Using page As IPageReader = doc.GetPageReader(i)
                                                      Dim width As Integer = page.GetPageWidth()
                                                      Dim height As Integer = page.GetPageHeight()
                                                      Dim rawBytes As Byte() = page.GetImage()

                                                      Dim tempImagePath As String = Path.Combine(tempFolder, $"page_{i}.png")

                                                      Using bmp As New Bitmap(width, height, PixelFormat.Format32bppArgb)
                                                          Dim bmpData As BitmapData = bmp.LockBits(
                                    New Rectangle(0, 0, width, height),
                                    ImageLockMode.WriteOnly,
                                    PixelFormat.Format32bppArgb
                                )

                                                          Marshal.Copy(rawBytes, 0, bmpData.Scan0, rawBytes.Length)
                                                          bmp.UnlockBits(bmpData)

                                                          bmp.Save(tempImagePath, System.Drawing.Imaging.ImageFormat.Png)
                                                      End Using

                                                      ' Jalankan OCR
                                                      Dim teks As String = JalankanOCRDariFile(tempImagePath)
                                                      hasilOCR.AppendLine(teks)

                                                      If File.Exists(tempImagePath) Then File.Delete(tempImagePath)
                                                  End Using

                                                  ' Hitung persen kemajuan dan laporkan ke UI thread
                                                  If progress IsNot Nothing Then
                                                      Dim persen As Integer = CInt(((i + 1) / totalPages) * 100)
                                                      progress.Report(persen)
                                                  End If
                                              Next
                                          End Using
                                      End Using

                                      Return hasilOCR.ToString()

                                  Catch ex As Exception
                                      ' Salurkan exception agar bisa ditangani di UI thread jika perlu
                                      Throw
                                  Finally
                                      If Directory.Exists(tempFolder) Then
                                          Try : Directory.Delete(tempFolder, True) : Catch : End Try
                                      End If
                                      ' Paksa memori terbuang setelah pemrosesan intensif OCR
                                      GC.Collect()
                                      GC.WaitForPendingFinalizers()
                                  End Try
                              End Function)
    End Function

    Private Function JalankanOCRDariFile(imagePath As String) As String
        Try
            ' Gunakan engine yang sudah di-load, hindari Re-instantiate
            Using img As Pix = Pix.LoadFromFile(imagePath)
                Using page As Page = ocrEngine.Process(img)
                    Return page.GetText()
                End Using
            End Using
        Catch ex As Exception
            ' DEBUG SEMENTARA - hapus setelah error diketahui
            'MessageBox.Show(
            '"OCR Error Detail:" & Environment.NewLine &
            '"Type: " & ex.GetType().Name & Environment.NewLine &
            '"Message: " & ex.Message & Environment.NewLine &
            '"InnerException: " & If(ex.InnerException IsNot Nothing, ex.InnerException.Message, "-") & Environment.NewLine &
            '"StartupPath: " & Application.StartupPath & Environment.NewLine &
            '"tessdata exists: " & Directory.Exists(Path.Combine(Application.StartupPath, "tessdata")) & Environment.NewLine &
            '"imagePath exists: " & File.Exists(imagePath),
            '"DEBUG OCR",
            'MessageBoxButtons.OK,
            'MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Private Sub InitOverlayPanel()
        If overlayPanel IsNot Nothing Then Return

        ' 1. Buat Panel Overlay
        overlayPanel = New Panel()
        overlayPanel.Dock = DockStyle.Fill
        overlayPanel.BackColor = Color.FromArgb(25, 0, 0, 0) ' Transparansi ~55% agar latar terlihat abu-abu
        overlayPanel.Visible = False

        ' 2. Konfigurasi Status Label (Buat dulu agar urutan susunan Z-Order aman)
        overlayLabel = New Label()
        overlayLabel.Parent = overlayPanel
        overlayLabel.AutoSize = False
        overlayLabel.Width = 400
        overlayLabel.Height = 30
        overlayLabel.TextAlign = ContentAlignment.MiddleCenter
        overlayLabel.ForeColor = Color.Black
        overlayLabel.BackColor = Color.Transparent
        overlayLabel.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        overlayLabel.Text = "Loading... 0%"

        ' 3. Konfigurasi ProgressBar
        ProgressBar1.Parent = overlayPanel
        ProgressBar1.Anchor = AnchorStyles.None
        ProgressBar1.Width = 500
        ProgressBar1.Height = 25

        ' Tambahkan event handler jika ukuran Form berubah, posisi tetap di tengah
        AddHandler Me.Resize, AddressOf OnFormResize

        ' Tambahkan overlayPanel ke Form
        Me.Controls.Add(overlayPanel)
        overlayPanel.BringToFront()

        ' Posisikan ulang setelah panel masuk ke Form
        RepositionOverlayControls()
    End Sub

    Private Sub RepositionOverlayControls()
        If overlayPanel Is Nothing OrElse overlayLabel Is Nothing OrElse ProgressBar1 Is Nothing Then Return

        ' Gunakan ClientSize Form agar ukuran referensi pasti akurat
        Dim formWidth As Integer = Me.ClientSize.Width
        Dim formHeight As Integer = Me.ClientSize.Height

        If formWidth <= 0 OrElse formHeight <= 0 Then Return

        Dim centerX As Integer = formWidth \ 2
        Dim centerY As Integer = formHeight \ 2

        ' Posisikan ProgressBar tepat di tengah-tengah Form
        ProgressBar1.Location = New Point(centerX - (ProgressBar1.Width \ 2), centerY - (ProgressBar1.Height \ 2))

        ' Posisikan Label tepat di bawah ProgressBar
        overlayLabel.Location = New Point(centerX - (overlayLabel.Width \ 2), ProgressBar1.Bottom + 10)
    End Sub

    Private Sub OnFormResize(sender As Object, e As EventArgs)
        If overlayPanel IsNot Nothing AndAlso overlayPanel.Visible Then
            RepositionOverlayControls()
        End If
    End Sub

    Private Sub ShowOverlay()
        InitOverlayPanel()

        ' Atur animasi Marquee
        ProgressBar1.Style = ProgressBarStyle.Marquee
        ProgressBar1.MarqueeAnimationSpeed = 15

        overlayPanel.Visible = True
        overlayPanel.BringToFront()
        ProgressBar1.Visible = True
        overlayLabel.Visible = True

        ' Reposisi ulang tepat setelah panel di-render
        RepositionOverlayControls()
    End Sub

    Private Sub HideOverlay()
        If overlayPanel IsNot Nothing Then
            overlayPanel.Visible = False
        End If
    End Sub

    ' ==========================================
    ' HELPER: KOMPRESI GAMBAR
    ' ==========================================
    Private Sub KompresGambar(sourcePath As String, destPath As String, quality As Long)
        Using img As Image = Image.FromFile(sourcePath)
            ' Batasi resolusi maksimal agar hemat storage (FHD 1920x1080)
            Dim maxWidth As Integer = 1920
            Dim maxHeight As Integer = 1080
            Dim newWidth As Integer = img.Width
            Dim newHeight As Integer = img.Height

            ' Hitung rasio baru jika gambar melebihi batas
            If img.Width > maxWidth OrElse img.Height > maxHeight Then
                Dim ratioX As Double = maxWidth / img.Width
                Dim ratioY As Double = maxHeight / img.Height
                Dim ratio As Double = Math.Min(ratioX, ratioY)

                newWidth = CInt(img.Width * ratio)
                newHeight = CInt(img.Height * ratio)
            End If

            Using newImg As New Bitmap(newWidth, newHeight)
                ' Render ulang gambar dengan kualitas grafis tinggi agar OCR tetap bisa membaca
                Using g As Graphics = Graphics.FromImage(newImg)
                    g.CompositingQuality = CompositingQuality.HighQuality
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.SmoothingMode = SmoothingMode.HighQuality
                    g.DrawImage(img, 0, 0, newWidth, newHeight)
                End Using

                ' Atur tingkat kualitas JPEG (1-100)
                Dim jpgEncoder As ImageCodecInfo = GetEncoder(Imaging.ImageFormat.Jpeg)
                Dim encoderParams As New EncoderParameters(1)
                encoderParams.Param(0) = New EncoderParameter(Encoder.Quality, quality)

                ' Simpan gambar ke direktori tujuan
                newImg.Save(destPath, jpgEncoder, encoderParams)
            End Using
        End Using
    End Sub

    Private Function GetEncoder(format As Imaging.ImageFormat) As ImageCodecInfo
        Dim codecs As ImageCodecInfo() = ImageCodecInfo.GetImageEncoders()
        For Each codec As ImageCodecInfo In codecs
            If codec.FormatID = format.Guid Then
                Return codec
            End If
        Next
        Return Nothing
    End Function


    Private Async Function JalankanGhostscriptCompress(inputFile As String, outputFile As String, Optional targetDPI As Integer = 100) As Task
        Await Task.Run(Sub()
                           Dim gsExecutable As String = Path.Combine(Application.StartupPath, "gs", "gswin64c.exe")
                           If Not File.Exists(gsExecutable) Then Throw New FileNotFoundException("GS tidak ditemukan.")

                           Dim arguments As String = $"-sDEVICE=pdfwrite -dCompatibilityLevel=1.4 -dCompressPages=true " &
                                                 $"-dUseFlateCompression=true -dDownsampleColorImages=true -dColorImageResolution={targetDPI} " &
                                                 $"-dDownsampleGrayImages=true -dGrayImageResolution={targetDPI} " &
                                                 $"-dDownsampleMonoImages=true -dMonoImageResolution={targetDPI} " &
                                                 $"-dNOPAUSE -dQUIET -dBATCH -sOutputFile=""{outputFile}"" ""{inputFile}"""

                           Dim startInfo As New ProcessStartInfo With {
                           .FileName = gsExecutable,
                           .Arguments = arguments,
                           .UseShellExecute = False,
                           .CreateNoWindow = True,
                           .WindowStyle = ProcessWindowStyle.Hidden
                       }

                           Using proc As Process = Process.Start(startInfo)
                               proc.WaitForExit()
                           End Using
                       End Sub)
    End Function

    Private Function GetJenisSurat(namaKategori As String, conn As SQLiteConnection) As String
        Dim jenisSurat As String = "Surat Lainnya"

        Dim query As String = "SELECT jenis_surat FROM kategori_surat WHERE nama = @nama LIMIT 1"
        Using cmd As New SQLiteCommand(query, conn)
            cmd.Parameters.AddWithValue("@nama", namaKategori)
            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                jenisSurat = result.ToString().Trim()
            End If
        End Using

        Return jenisSurat
    End Function

    Private Sub FilterMenu_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ContextMenuStrip1_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ' Button Pilih Kategori
        ContextMenuKategori.Show(Button5, 0, Button5.Height)
    End Sub

    Private Sub KategoriSurat_Click(sender As Object, e As EventArgs) _
    Handles SuratMasuk.Click,
            Rekomendasi.Click,
            PengantarKepolisian.Click,
            PengantarIsbatNikah.Click,
            PengantarPengadilan.Click,
            Penolakan.Click,
            Keterangan.Click,
            Tugas.Click,
            SuratKeluarLainnya.Click

        Dim menu As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)

        kategoriSuratChanged = True
        Button5.Text = menu.Text

    End Sub

    Private Async Sub FlashHighlight()
        ' Simpan warna asli
        Dim originalColor As Color = Panel2.BackColor

        ' Ubah ke warna highlight (misal: warna aksen oranye atau kuning soft)
        Panel2.BackColor = Color.FromArgb(240, 242, 78)

        ' Tunggu 1 detik (1000 milidetik) tanpa nge-freeze UI
        Await Task.Delay(1000)

        ' Balikin lagi ke warna semula
        Panel2.BackColor = Color.SeaGreen
    End Sub

    ' Tutup engine saat form di-close
    Private Sub MainUpload_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If ocrEngine IsNot Nothing Then
            ocrEngine.Dispose()
            ocrEngine = Nothing
        End If
    End Sub

End Class