''' <summary>
''' Modul pembantu untuk menyesuaikan tampilan secara otomatis berdasarkan resolusi layar.
''' Mendukung resolusi 720p (1280×720), 1080p (1920×1080), dan berbagai aspek rasio
''' (16:9, 4:3, 16:10) tanpa mengubah posisi/tata letak komponen yang ada.
''' </summary>
Public Module ScreenScalingHelper

    ' Resolusi desain acuan (1920×1080 sebagai basis 100%)
    Private Const BASE_WIDTH As Single = 1920.0F
    Private Const BASE_HEIGHT As Single = 1080.0F

    ''' <summary>
    ''' Mendapatkan faktor skala berdasarkan lebar layar saat ini dibanding desain acuan.
    ''' Faktor ini diclamp antara 0.65 (720p) sampai 1.0 (1080p ke atas).
    ''' </summary>
    Public Function GetScaleFactor() As Single
        Dim screenWidth As Integer = Screen.PrimaryScreen.WorkingArea.Width
        Dim screenHeight As Integer = Screen.PrimaryScreen.WorkingArea.Height

        ' Gunakan faktor yang lebih kecil antara skala lebar dan tinggi
        ' agar konten tidak terpotong di semua aspek rasio
        Dim scaleX As Single = CSng(screenWidth) / BASE_WIDTH
        Dim scaleY As Single = CSng(screenHeight) / BASE_HEIGHT
        Dim scale As Single = Math.Min(scaleX, scaleY)

        ' Clamp: minimum 0.60 agar teks tetap terbaca, maksimum 1.0
        Return Math.Max(0.6F, Math.Min(1.0F, scale))
    End Function

    ''' <summary>
    ''' Menghitung ukuran font yang disesuaikan secara proporsional.
    ''' Menggunakan faktor font yang lebih lembut (minimal 0.85) dan batas minimum 10.0pt
    ''' agar teks selalu jelas, nyaman, dan mudah dibaca di semua resolusi (720p dan 1080p).
    ''' </summary>
    Public Function ScaledFontSize(baseSizePt As Single, scaleFactor As Single) As Single
        ' Gunakan faktor yang lebih lembut untuk font agar tidak menyusut secara drastis
        ' Diturunkan dari 0.85 ke 0.80 agar font bisa menyusut lebih proporsional
        ' di resolusi di bawah 1920×1080 (misal 1536×864) sehingga tidak terpotong
        Dim fontScale As Single = Math.Max(0.80F, scaleFactor)
        Dim newSize As Single = Math.Round(baseSizePt * fontScale, 1)
        ' Batas minimum font diturunkan dari 10pt ke 9pt agar elemen kecil
        ' (tombol, label filter) tidak dipaksa membesar di layar yang sempit
        ' sambil tetap menjaga keterbacaan
        Return Math.Max(9.0F, newSize)
    End Function

    ''' <summary>
    ''' Menerapkan scaling font secara rekursif ke semua kontrol dalam container.
    ''' Hanya font yang berukuran >= baseSizePt yang akan di-scale agar font
    ''' kecil (ikon, status bar) tidak ikut berubah secara tidak tepat.
    ''' </summary>
    Public Sub ApplyFontScaling(container As Control, scaleFactor As Single)
        For Each ctrl As Control In container.Controls
            If ctrl.Font IsNot Nothing Then
                Dim originalSize As Single = ctrl.Font.Size
                ' Hanya scale font yang berukuran >= 9pt (teks konten)
                If originalSize >= 9.0F Then
                    Dim newSize As Single = ScaledFontSize(originalSize, scaleFactor)
                    If Math.Abs(newSize - ctrl.Font.Size) > 0.5F Then
                        ctrl.Font = New Font(ctrl.Font.FontFamily, newSize, ctrl.Font.Style, ctrl.Font.Unit)
                    End If
                End If
            End If
            ' Rekursif ke child controls (kecuali DataGridView karena punya cell style sendiri)
            If ctrl.Controls.Count > 0 AndAlso Not TypeOf ctrl Is DataGridView Then
                ApplyFontScaling(ctrl, scaleFactor)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Mengonfigurasi tampilan DataGridView secara konsisten, elegan, dan sangat mudah dibaca
    ''' untuk MainSearch dan MainDashboard. Menjamin teks header dan sel tidak terpotong.
    ''' </summary>
    Public Sub FormatConsistentDataGridView(dgv As DataGridView, scaleFactor As Single)
        If dgv Is Nothing Then Return

        ' 1. Aktifkan styling kustom header
        dgv.EnableHeadersVisualStyles = False
        dgv.BorderStyle = BorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(226, 232, 228)
        dgv.BackgroundColor = Color.White
        dgv.ScrollBars = ScrollBars.Both

        ' 2. Ukuran font yang konsisten dan nyaman dibaca (minimal 11pt)
        Dim cellFontSize As Single = ScaledFontSize(11.0F, scaleFactor)
        Dim headerFontSize As Single = ScaledFontSize(11.0F, scaleFactor)

        ' 3. Header styling (Tinggi lega 48px, teks bold, tidak terpotong)
        Dim headerH As Integer = CInt(Math.Max(44, 48 * scaleFactor))
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersHeight = headerH

        Dim headerFont As New Font("Segoe UI", headerFontSize, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Font = headerFont
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 102, 65) ' Hijau elegan khas aplikasi
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

        ' 4. Cell styling baris data (Tinggi baris lega 42px)
        Dim rowH As Integer = CInt(Math.Max(38, 42 * scaleFactor))
        dgv.RowTemplate.Height = rowH

        Dim cellFont As New Font("Segoe UI", cellFontSize, FontStyle.Regular)
        dgv.DefaultCellStyle.Font = cellFont
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 238, 222) ' Soft green highlight
        dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 45, 25)
        dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgv.DefaultCellStyle.Padding = New Padding(8, 2, 8, 2)
        dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False

        ' 5. Alternating rows untuk kenyamanan membaca data tabel secara horizontal
        dgv.AlternatingRowsDefaultCellStyle.Font = cellFont
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 249)
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30)
        dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 238, 222)
        dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 45, 25)
        dgv.AlternatingRowsDefaultCellStyle.Padding = New Padding(8, 2, 8, 2)

        ' 6. Konfigurasi proporsi dan alignment kolom agar tidak ada teks yang terpotong
        ConfigureColumns(dgv)
    End Sub

    ''' <summary>
    ''' Mengatur konfigurasi kolom (lebar minimum, fill weight, alignment)
    ''' sehingga teks header panjang maupun isi sel tidak terpotong.
    ''' </summary>
    Private Sub ConfigureColumns(dgv As DataGridView)
        For Each col As DataGridViewColumn In dgv.Columns
            Select Case col.Name.ToLower()
                Case "checkbox"
                    col.Width = 40
                    col.Resizable = DataGridViewTriState.False
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                Case "noberkas"
                    col.HeaderText = "Nomor Berkas"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 115
                    col.MinimumWidth = 140
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                Case "jenissurat"
                    col.HeaderText = "Jenis Surat"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 85
                    col.MinimumWidth = 105
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                Case "perihal"
                    col.HeaderText = "Perihal"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 150
                    col.MinimumWidth = 165
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                Case "instansiasal"
                    col.HeaderText = "Instansi Asal"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 115
                    col.MinimumWidth = 135
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                Case "alamatinstansi"
                    col.HeaderText = "Alamat / Instansi Tujuan"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 140
                    col.MinimumWidth = 165
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                Case "tanggal"
                    col.HeaderText = "Tanggal"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 75
                    col.MinimumWidth = 95
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                Case "scandokumen"
                    col.HeaderText = "Scan Dokumen"
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    col.FillWeight = 80
                    col.MinimumWidth = 100
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                Case "lihat"
                    col.HeaderText = "Lihat"
                    col.Width = 65
                    col.Resizable = DataGridViewTriState.False
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                Case "edit"
                    col.HeaderText = "Edit"
                    col.Width = 60
                    col.Resizable = DataGridViewTriState.False
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            End Select
        Next
    End Sub

    ''' <summary>
    ''' Kompatibilitas mundur untuk ApplyDataGridViewScaling
    ''' </summary>
    Public Sub ApplyDataGridViewScaling(dgv As DataGridView, baseRowHeight As Integer, baseFontSize As Single, baseHeaderFontSize As Single, scaleFactor As Single)
        FormatConsistentDataGridView(dgv, scaleFactor)
    End Sub

End Module
