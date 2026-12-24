Imports System.Data.SQLite

Public Class MainDashboard
    Private connectionString As String = "Data Source=siakua.db;Version=3;"
    Private limitDashboard As Integer = 100 ' Batasi data terbaru yang tampil di dashboard

    ' Ukuran desain acuan komponen Panel statistik (basis 1920×1080)
    Private Const BASE_STAT_PANEL_W As Integer = 393
    Private Const BASE_STAT_PANEL_H As Integer = 131
    Private Const BASE_STAT_PANEL1_X As Integer = 3
    Private Const BASE_STAT_PANEL2_X As Integer = 429
    Private Const BASE_STAT_PANEL3_X As Integer = 852
    Private Const BASE_STAT_PANEL_Y As Integer = 94
    Private Const BASE_PANEL4_H As Integer = 257
    Private Const BASE_LBL_NUM_FONT As Single = 36.0F   ' Font angka statistik
    Private Const BASE_LBL_DESC_FONT As Single = 13.8F  ' Font deskripsi statistik
    Private Const BASE_DGV_ROW_H As Integer = 36
    Private Const BASE_TOOLSTRIP_FONT As Single = 12.0F

    Private Sub MainDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FilterData("") ' Memuat seluruh data secara default saat form dibuka
        ApplyScaling()
    End Sub

    ''' <summary>
    ''' Menyesuaikan ukuran Panel statistik, font, dan DataGridView
    ''' secara proporsional berdasarkan resolusi layar aktif.
    ''' Posisi relatif antar komponen dipertahankan.
    ''' </summary>
    Private Sub ApplyScaling()
        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()

        ' --- Hitung dimensi panel statistik ---
        Dim newPanelW As Integer = CInt(BASE_STAT_PANEL_W * scale)
        Dim newPanelH As Integer = CInt(Math.Max(90, BASE_STAT_PANEL_H * scale))
        Dim newPanelY As Integer = CInt(BASE_STAT_PANEL_Y * scale)
        Dim newPanel4H As Integer = CInt(Math.Max(180, BASE_PANEL4_H * scale))

        Dim newLblNumFont As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL_NUM_FONT, scale)
        Dim newLblDescFont As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL_DESC_FONT, scale)

        ' Gap antar panel = total lebar dibagi 3, disesuaikan
        Dim gapX As Integer = CInt(426 * scale)

        ' --- Panel1 (Hari Ini) ---
        Panel1.Location = New Point(CInt(BASE_STAT_PANEL1_X * scale), newPanelY)
        Panel1.Size = New Size(newPanelW, newPanelH)
        Label4.Font = New Font(Label4.Font.FontFamily, newLblNumFont, Label4.Font.Style, Label4.Font.Unit)
        Label1.Font = New Font(Label1.Font.FontFamily, newLblDescFont, Label1.Font.Style, Label1.Font.Unit)

        ' --- Panel2 (Bulan Ini) ---
        Panel2.Location = New Point(CInt(BASE_STAT_PANEL1_X * scale) + newPanelW + gapX - newPanelW, newPanelY)
        Panel2.Size = New Size(newPanelW, newPanelH)
        Label5.Font = New Font(Label5.Font.FontFamily, newLblNumFont, Label5.Font.Style, Label5.Font.Unit)
        Label2.Font = New Font(Label2.Font.FontFamily, newLblDescFont, Label2.Font.Style, Label2.Font.Unit)

        ' --- Panel3 (Semester Ini) ---
        Panel3.Location = New Point(CInt(BASE_STAT_PANEL1_X * scale) + (newPanelW + gapX - newPanelW) * 2, newPanelY)
        Panel3.Size = New Size(newPanelW, newPanelH)
        Label6.Font = New Font(Label6.Font.FontFamily, newLblNumFont, Label6.Font.Style, Label6.Font.Unit)
        Label3.Font = New Font(Label3.Font.FontFamily, newLblDescFont, Label3.Font.Style, Label3.Font.Unit)

        ' --- Panel4 (container header) tinggi ---
        Panel4.Height = newPanel4H

        ' --- ToolStrip font ---
        ToolStripDropDownButton1.Font = New Font(ToolStripDropDownButton1.Font.FontFamily,
            ScreenScalingHelper.ScaledFontSize(BASE_TOOLSTRIP_FONT, scale),
            ToolStripDropDownButton1.Font.Style,
            ToolStripDropDownButton1.Font.Unit)

        ' --- DataGridView (Konsisten dengan MainSearch) ---
        ScreenScalingHelper.FormatConsistentDataGridView(DataGridView1, scale)
    End Sub

    Private Sub MainDashboard_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyScaling()
    End Sub


    ''' <summary>
    ''' Menghitung statistik Hari Ini, Bulan Ini, dan Semester Ini dalam 1 query tunggal
    ''' </summary>
    Private Sub HitungStatistik(Optional filterValue As String = "", Optional isByNamaKategori As Boolean = False)
        Try
            Dim now As DateTime = DateTime.Now
            Dim tglHariIni As String = now.ToString("yyyy-MM-dd")
            Dim awalBulan As String = New DateTime(now.Year, now.Month, 1).ToString("yyyy-MM-dd")

            Dim awalSemester As String
            Dim akhirSemester As String
            If now.Month <= 6 Then
                awalSemester = now.Year.ToString() & "-01-01"
                akhirSemester = now.Year.ToString() & "-06-30 23:59:59"
            Else
                awalSemester = now.Year.ToString() & "-07-01"
                akhirSemester = now.Year.ToString() & "-12-31 23:59:59"
            End If

            Dim query As String = "
            SELECT 
                SUM(CASE WHEN d.tanggal >= @tglHariIni THEN 1 ELSE 0 END) AS count_hari_ini,
                SUM(CASE WHEN d.tanggal >= @awalBulan THEN 1 ELSE 0 END) AS count_bulan_ini,
                SUM(CASE WHEN d.tanggal BETWEEN @awalSemester AND @akhirSemester THEN 1 ELSE 0 END) AS count_semester_ini
            FROM dokumen AS d
            LEFT JOIN kategori_surat AS k ON d.kategori_id = k.id
            WHERE d.is_active = 1 "

            ' PERUBAHAN LOGIKA QUERY KATEGORI:
            If Not String.IsNullOrEmpty(filterValue) Then
                If isByNamaKategori Then
                    query &= " AND LOWER(k.nama) = @filterValue"
                Else
                    query &= " AND LOWER(k.jenis_surat) = @filterValue"
                End If
            End If

            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@tglHariIni", tglHariIni)
                    cmd.Parameters.AddWithValue("@awalBulan", awalBulan)
                    cmd.Parameters.AddWithValue("@awalSemester", awalSemester)
                    cmd.Parameters.AddWithValue("@akhirSemester", akhirSemester)

                    If Not String.IsNullOrEmpty(filterValue) Then
                        cmd.Parameters.AddWithValue("@filterValue", filterValue)
                    End If

                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Label4.Text = If(IsDBNull(reader("count_hari_ini")), "0", reader("count_hari_ini").ToString())
                            Label5.Text = If(IsDBNull(reader("count_bulan_ini")), "0", reader("count_bulan_ini").ToString())
                            Label6.Text = If(IsDBNull(reader("count_semester_ini")), "0", reader("count_semester_ini").ToString())
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat statistik: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FilterMenu_Click(sender As Object, e As EventArgs) _
Handles TampilkanSemuaSuratToolStripMenuItem.Click,
        SuratMasukToolStripMenuItem.Click,
        SuratLainnyaToolStripMenuItem.Click,
        TampilkanSemuaSuratKeluarToolStripMenuItem.Click,
        RekomendasiToolStripMenuItem.Click,
        PengantarKepolisianToolStripMenuItem.Click,
        PengantarHisbatNikahToolStripMenuItem.Click,
        PengantarPengadilanToolStripMenuItem.Click,
        PenolakanN7ToolStripMenuItem.Click,
        KeteranganToolStripMenuItem.Click,
        TugasToolStripMenuItem.Click

        Dim menuItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)
        Dim selectedText As String = menuItem.Text.Trim()

        ' Mengubah label teks tombol utama
        ToolStripDropDownButton1.Text = selectedText

        ' Cek apakah item ini berada di dalam submenu "Surat Keluar"
        Dim isUnderSuratKeluar As Boolean = (menuItem.OwnerItem IsNot Nothing AndAlso
                                         menuItem.OwnerItem.Text.Trim().Equals("Surat Keluar", StringComparison.OrdinalIgnoreCase))

        Dim filterValue As String = ""
        Dim isByNamaKategori As Boolean = False

        If isUnderSuratKeluar Then
            If selectedText.Equals("Tampilkan Semua", StringComparison.OrdinalIgnoreCase) Then
                ' Jika memilih "Tampilkan Semua" milik Surat Keluar:
                ' Filter berdasarkan k.jenis_surat = "surat keluar"
                filterValue = "surat keluar"
                isByNamaKategori = False
            Else
                ' Jika memilih spesifik sub-kategori (Rekomendasi, Tugas, dll):
                ' Filter berdasarkan k.nama
                filterValue = selectedText.ToLower()
                isByNamaKategori = True
            End If
        Else
            ' Untuk menu utama (Tampilkan Semua Surat, Surat Masuk, Surat Lainnya)
            Dim isAll As Boolean = (selectedText.Equals("Tampilkan Semua Surat", StringComparison.OrdinalIgnoreCase) OrElse
                                selectedText.Equals("Pilih Jenis Surat", StringComparison.OrdinalIgnoreCase))

            filterValue = If(isAll, "", selectedText.ToLower())
            isByNamaKategori = False
        End If

        ' Jalankan pemuatan data dan statistik
        FilterData(filterValue, isByNamaKategori)
    End Sub

    ''' <summary>
    ''' Helper method untuk memanggil pembaruan data dan statistik sekaligus
    ''' </summary>
    Private Sub FilterData(filterValue As String, Optional isByNamaKategori As Boolean = False)
        LoadDataGrid(filterValue, isByNamaKategori)
        HitungStatistik(filterValue, isByNamaKategori)
    End Sub

    Private Sub LoadDataGrid(filterValue As String, Optional isByNamaKategori As Boolean = False)
        DataGridView1.Rows.Clear()

        Dim query As String = "
        SELECT 
            d.id,
            d.nomor_berkas, 
            k.jenis_surat,
            d.perihal, 
            d.nama_pemohon,
            i_asal.nama AS instansi_asal, 
            i_tujuan.nama AS instansi_tujuan, 
            d.tanggal, 
            d.status_scan
        FROM dokumen AS d
        LEFT JOIN instansi AS i_asal ON d.instansi_id_asal = i_asal.id
        LEFT JOIN instansi AS i_tujuan ON d.instansi_id_tujuan = i_tujuan.id
        LEFT JOIN kategori_surat AS k ON d.kategori_id = k.id
        WHERE d.is_active = 1 "

        ' Filter Kategori
        If Not String.IsNullOrEmpty(filterValue) Then
            If isByNamaKategori Then
                query &= " AND LOWER(k.nama) = @filterValue "
            Else
                query &= " AND LOWER(k.jenis_surat) = @filterValue "
            End If
        End If

        query &= " ORDER BY d.tanggal DESC, d.id DESC LIMIT @limit;"

        Dim dt As New DataTable()

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@limit", limitDashboard)
                    If Not String.IsNullOrEmpty(filterValue) Then
                        cmd.Parameters.AddWithValue("@filterValue", filterValue)
                    End If

                    Using adapter As New SQLiteDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            For Each row As DataRow In dt.Rows
                Dim docId As Integer = Convert.ToInt32(row("id"))

                ' Ambil nilai kolom dengan pengecekan DBNull (konsisten dengan MainSearch)
                Dim noBerkas As String = If(row("nomor_berkas") IsNot DBNull.Value, row("nomor_berkas").ToString(), "")
                Dim jenisSurat As String = If(row("jenis_surat") IsNot DBNull.Value, row("jenis_surat").ToString(), "")
                Dim perihal As String = If(row("perihal") IsNot DBNull.Value, row("perihal").ToString(), "")
                Dim namaPemohon As String = If(row("nama_pemohon") IsNot DBNull.Value, row("nama_pemohon").ToString(), "")
                Dim iAsal As String = If(row("instansi_asal") IsNot DBNull.Value, row("instansi_asal").ToString(), "")
                Dim iTujuan As String = If(row("instansi_tujuan") IsNot DBNull.Value, row("instansi_tujuan").ToString(), "")

                Dim tgl As String = ""
                If row("tanggal") IsNot DBNull.Value Then
                    Dim dtVal As DateTime
                    If DateTime.TryParse(row("tanggal").ToString(), dtVal) Then
                        tgl = dtVal.ToString("dd/MM/yyyy")
                    Else
                        tgl = row("tanggal").ToString()
                    End If
                End If

                Dim scan As String = If(row("status_scan") IsNot DBNull.Value, row("status_scan").ToString(), "")

                Dim index As Integer = DataGridView1.Rows.Add()
                DataGridView1.Rows(index).Tag = docId
                DataGridView1.Rows(index).Cells("NoBerkas").Value = noBerkas
                DataGridView1.Rows(index).Cells("JenisSurat").Value = jenisSurat
                DataGridView1.Rows(index).Cells("Perihal").Value = perihal
                DataGridView1.Rows(index).Cells("NamaPemohon").Value = namaPemohon
                DataGridView1.Rows(index).Cells("InstansiAsal").Value = iAsal
                DataGridView1.Rows(index).Cells("AlamatInstansi").Value = iTujuan
                DataGridView1.Rows(index).Cells("Tanggal").Value = tgl
                DataGridView1.Rows(index).Cells("ScanDokumen").Value = scan
            Next

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Indeks kolom tombol Preview bergeser dari 7 ke 8 karena penambahan kolom NamaPemohon
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 8 Then
            Dim idData As String = DataGridView1.Rows(e.RowIndex).Cells(0).Value.ToString()

            If Not String.IsNullOrEmpty(idData) Then
                Using previewForm As New MainUpload(idData, FormMode.Preview)
                    previewForm.ShowDialog()
                End Using
            End If
        End If
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class