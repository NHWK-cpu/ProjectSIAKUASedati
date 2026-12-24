Imports System.Data.SQLite
Imports System.Globalization
Imports System.Threading

Public Class MainSearch
    Private connectionString As String = "Data Source=siakua.db;Version=3;"
    Private fromDateChanged As Boolean = False
    Private toDateChanged As Boolean = False
    Private selectedDocumentIds As New HashSet(Of Integer)() ' Menyimpan ID dokumen yang dicentang secara global lintas halaman
    Private isUpdatingCheckbox As Boolean = False

    ' --- State Filter Jenis / Kategori Surat (menggantikan ComboBox1) ---
    Private currentFilterKategori As String = ""
    Private isByNamaKategori As Boolean = False

    ' --- Variable Pendukung Keyset Pagination ---
    Private pageSize As Integer = 50
    Private currentLastId As Integer = 0
    Private currentLastTanggal As String = ""

    ' Stack untuk menyimpan history cursor halaman sebelumnya
    Private Class PageCursor
        Public Property LastId As Integer
        Public Property LastTanggal As String
    End Class
    Private pageHistory As New Stack(Of PageCursor)()

    Private Sub MainSearch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "dd MMMM yyyy"

        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.CustomFormat = "dd MMMM yyyy"

        ' Reset pagination & muat 50 data pertama
        ResetAndSearch()
        ApplyScaling()
    End Sub

    ''' <summary>
    ''' Memastikan semua kontrol filter berada di dalam GroupBox1 agar sistem koordinatnya seragam
    ''' dan tidak tertutup di belakang GroupBox1.
    ''' </summary>
    Private Sub PastikanParentGroupBox(ParamArray controls As Control())
        For Each ctrl As Control In controls
            If ctrl IsNot Nothing AndAlso ctrl.Parent IsNot GroupBox1 Then
                GroupBox1.Controls.Add(ctrl)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Menyesuaikan font, posisi, dan tinggi komponen MainSearch secara responsif.
    ''' Memastikan DateTimePicker1, DateTimePicker2, dan ToolStrip1 selalu muncul rapi berdampingan.
    ''' </summary>
    Private Sub ApplyScaling()
        If Me.ClientSize.Width <= 100 OrElse Me.ClientSize.Height <= 100 Then Exit Sub

        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()
        Dim marginOuter As Integer = 16
        Dim padInner As Integer = 14

        ' Pastikan semua kontrol header & filter benar-benar berada di dalam GroupBox1
        PastikanParentGroupBox(
            Label1, Button1, Button2, Button3,
            TextBox1, PictureBox1,
            Label2, DateTimePicker1,
            Label4, DateTimePicker2,
            Label5, ToolStrip1
        )

        ' Pastikan GroupBox1 membentang rapi selebar form
        GroupBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox1.Location = New Point(marginOuter, 10)
        GroupBox1.Width = Math.Max(420, Me.ClientSize.Width - (marginOuter * 2))

        Dim gbW As Integer = GroupBox1.Width
        Dim contentW As Integer = gbW - (padInner * 2)

        ' Sembunyikan label kosong yang tidak terpakai
        Label3.Visible = False

        ' Reset Anchor semua kontrol di dalam GroupBox1 ke Top-Left
        Dim filterControls As Control() = {
            Label1, Button1, Button2, Button3,
            TextBox1, PictureBox1,
            Label2, DateTimePicker1,
            Label4, DateTimePicker2,
            Label5, ToolStrip1
        }
        For Each ctrl As Control In filterControls
            If ctrl IsNot Nothing Then
                ctrl.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                ctrl.Visible = True
            End If
        Next

        ' =========================================================================
        ' BARIS 1 (ATAS): Judul "Cari Dokumen" & Tombol Aksi (Excel, Centang, Hapus)
        ' =========================================================================
        Dim titleFontSize As Single = ScreenScalingHelper.ScaledFontSize(17.5F, scale)
        Label1.Font = New Font("Book Antiqua", titleFontSize, FontStyle.Bold)
        Label1.AutoSize = True
        Label1.Location = New Point(padInner, 14)

        Dim btnFont As New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(9.0F, scale), FontStyle.Bold)
        Button1.Font = btnFont
        Button2.Font = btnFont
        Button3.Font = btnFont

        Dim btnH As Integer = CInt(Math.Max(34, 38 * scale))
        Dim btnGap As Integer = 8
        Dim totalBtnAreaW As Integer = contentW - Label1.Width - 20

        Dim isCompactHeader As Boolean = (totalBtnAreaW < 420)
        Dim btnY As Integer
        Dim btnW As Integer

        If isCompactHeader Then
            btnY = Label1.Bottom + 8
            btnW = Math.Max(90, CInt((contentW - (btnGap * 2)) / 3))

            Button2.Size = New Size(btnW, btnH)
            Button2.Location = New Point(padInner, btnY)

            Button1.Size = New Size(btnW, btnH)
            Button1.Location = New Point(Button2.Right + btnGap, btnY)

            Button3.Size = New Size(btnW, btnH)
            Button3.Location = New Point(Button1.Right + btnGap, btnY)
        Else
            btnY = 12
            btnW = CInt(Math.Min(175 * scale, Math.Max(130, (totalBtnAreaW - (btnGap * 2)) / 3)))

            Button3.Size = New Size(btnW, btnH)
            Button3.Location = New Point(gbW - padInner - btnW, btnY)

            Button1.Size = New Size(btnW, btnH)
            Button1.Location = New Point(Button3.Left - btnGap - btnW, btnY)

            Button2.Size = New Size(btnW, btnH)
            Button2.Location = New Point(Button1.Left - btnGap - btnW, btnY)
        End If

        ' =========================================================================
        ' BARIS 2 & 3: Bidang Pencarian & Filter Tanggal / Kategori
        ' =========================================================================
        Dim topAfterHeader As Integer = Math.Max(Label1.Bottom, btnY + btnH) + CInt(12 * scale)
        Dim inputH As Integer = CInt(Math.Max(32, 35 * scale))
        Dim lblGap As Integer = CInt(19 * scale)
        Dim itemGap As Integer = 10

        Dim lblFilterFont As New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(9.5F, scale), FontStyle.Bold)
        Label2.Font = lblFilterFont
        Label4.Font = lblFilterFont
        Label5.Font = lblFilterFont
        Label2.AutoSize = True
        Label4.AutoSize = True
        Label5.AutoSize = True

        Dim inputFont As New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(9.5F, scale), FontStyle.Regular)
        TextBox1.Font = New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(10.5F, scale), FontStyle.Italic)
        DateTimePicker1.Font = inputFont
        DateTimePicker2.Font = inputFont

        ' Konfigurasi ToolStrip1 agar tampil tegas seperti kotak input di samping DateTimePicker2
        ToolStrip1.Dock = DockStyle.None
        ToolStrip1.AutoSize = False
        ToolStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow
        ToolStrip1.GripStyle = ToolStripGripStyle.Hidden
        ToolStrip1.CanOverflow = False
        ToolStrip1.Padding = New Padding(2, 1, 2, 1)
        ToolStrip1.BackColor = SystemColors.Window
        ToolStrip1.Visible = True

        Dim picSize As Integer = inputH
        Dim bottomGroupBoxY As Integer
        Dim toolStripWidth As Integer

        ' Jika lebar konten < 980px (layar kecil/720p), pisahkan Search Box di atas dan 3 Filter sejajar di bawahnya
        If contentW < 980 Then
            ' --- Sub-baris A: Search Box full width ---
            Dim tbW As Integer = Math.Max(150, contentW - picSize - 4)
            TextBox1.Location = New Point(padInner, topAfterHeader)
            TextBox1.Size = New Size(tbW, inputH)

            PictureBox1.Location = New Point(TextBox1.Right + 4, topAfterHeader)
            PictureBox1.Size = New Size(picSize, picSize)

            ' --- Sub-baris B: Dari Tanggal | Hingga Tanggal | Jenis Surat (3 kolom sejajar) ---
            Dim yFilterLbl As Integer = TextBox1.Bottom + 10
            Dim yFilterInp As Integer = yFilterLbl + lblGap
            Dim colW As Integer = Math.Max(110, CInt((contentW - (itemGap * 2)) / 3))

            Label2.Location = New Point(padInner, yFilterLbl)
            DateTimePicker1.Location = New Point(Label2.Left, yFilterInp)
            DateTimePicker1.Size = New Size(colW, inputH)

            Label4.Location = New Point(DateTimePicker1.Right + itemGap, yFilterLbl)
            DateTimePicker2.Location = New Point(Label4.Left, yFilterInp)
            DateTimePicker2.Size = New Size(colW, inputH)

            Label5.Location = New Point(DateTimePicker2.Right + itemGap, yFilterLbl)
            ToolStrip1.Location = New Point(Label5.Left, yFilterInp)
            toolStripWidth = colW
            ToolStrip1.Size = New Size(toolStripWidth, inputH)

            bottomGroupBoxY = ToolStrip1.Bottom + 12
        Else
            ' --- Layar Lebar: Search Box + 3 Filter sejajar dalam 1 baris ---
            Dim yLabel As Integer = topAfterHeader
            Dim yInput As Integer = yLabel + lblGap

            Dim tbW As Integer = Math.Max(180, CInt(contentW * 0.26))
            TextBox1.Location = New Point(padInner, yInput)
            TextBox1.Size = New Size(tbW, inputH)

            PictureBox1.Location = New Point(TextBox1.Right + 4, yInput)
            PictureBox1.Size = New Size(picSize, picSize)

            Dim startFiltersX As Integer = PictureBox1.Right + 14
            Dim remFilterW As Integer = Math.Max(380, (padInner + contentW) - startFiltersX)
            Dim dateW As Integer = Math.Max(125, CInt(remFilterW * 0.31))
            Dim comboW As Integer = Math.Max(130, remFilterW - (dateW * 2) - (itemGap * 2))

            Label2.Location = New Point(startFiltersX, yLabel)
            DateTimePicker1.Location = New Point(Label2.Left, yInput)
            DateTimePicker1.Size = New Size(dateW, inputH)

            Label4.Location = New Point(DateTimePicker1.Right + itemGap, yLabel)
            DateTimePicker2.Location = New Point(Label4.Left, yInput)
            DateTimePicker2.Size = New Size(dateW, inputH)

            Label5.Location = New Point(DateTimePicker2.Right + itemGap, yLabel)
            ToolStrip1.Location = New Point(Label5.Left, yInput)
            toolStripWidth = comboW
            ToolStrip1.Size = New Size(toolStripWidth, inputH)

            bottomGroupBoxY = ToolStrip1.Bottom + 12
        End If

        ' Paksa semua item di dalam ToolStrip1 (termasuk ToolStripDropDownButton1 / ToolStripDropDownButton2) muncul penuh
        Dim itemCount As Integer = Math.Max(1, ToolStrip1.Items.Count)
        Dim perItemW As Integer = Math.Max(90, CInt((toolStripWidth - 6) / itemCount))

        For Each tsItem As ToolStripItem In ToolStrip1.Items
            tsItem.Visible = True
            tsItem.Overflow = ToolStripItemOverflow.Never
            tsItem.AutoSize = False
            tsItem.Font = inputFont
            tsItem.Size = New Size(perItemW, Math.Max(24, inputH - 4))
            tsItem.TextAlign = ContentAlignment.MiddleLeft
        Next

        ' Pastikan kontrol filter berada di lapisan paling depan di dalam GroupBox1
        Label2.BringToFront()
        DateTimePicker1.BringToFront()
        Label4.BringToFront()
        DateTimePicker2.BringToFront()
        Label5.BringToFront()
        ToolStrip1.BringToFront()

        GroupBox1.Height = bottomGroupBoxY

        ' =========================================================================
        ' NAVIGASI (BAWAH) & TABEL DATA (DATA GRID VIEW)
        ' =========================================================================
        Dim navFont As New Font("Segoe UI", ScreenScalingHelper.ScaledFontSize(9.5F, scale), FontStyle.Bold)
        btnNext.Font = navFont
        btnPrev.Font = navFont

        Dim navH As Integer = CInt(Math.Max(34, 38 * scale))
        Dim navW As Integer = CInt(Math.Max(110, 125 * scale))
        Dim navY As Integer = Me.ClientSize.Height - navH - 12

        btnNext.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnNext.Size = New Size(navW, navH)
        btnNext.Location = New Point(GroupBox1.Right - navW, navY)

        btnPrev.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnPrev.Size = New Size(navW, navH)
        btnPrev.Location = New Point(btnNext.Left - 10 - navW, navY)

        ' Posisikan DataGridView1 tepat di antara bagian bawah GroupBox1 dan bagian atas tombol navigasi
        Dim dgvTop As Integer = GroupBox1.Bottom + 10
        Dim dgvHeight As Integer = Math.Max(120, navY - dgvTop - 10)

        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DataGridView1.Location = New Point(marginOuter, dgvTop)
        DataGridView1.Size = New Size(GroupBox1.Width, dgvHeight)

        ScreenScalingHelper.FormatConsistentDataGridView(DataGridView1, scale)
    End Sub

    Private Sub MainSearch_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyScaling()
    End Sub

    ' Panggil fungsi ini jika pengguna mengubah filter (TextBox / DatePicker / Tombol Cari)
    Private Sub ResetAndSearch()
        pageHistory.Clear()
        selectedDocumentIds.Clear() ' Reset ID terseleksi saat pencarian/filter di-reset
        currentLastId = 0
        currentLastTanggal = ""
        btnPrev.Enabled = False
        Search(isNext:=True)
    End Sub

    Private Sub Search(Optional isNext As Boolean = True)
        Dim query As String = "
        SELECT 
            d.id,
            d.nomor_berkas, 
            d.perihal, 
            d.nama_pemohon,
            i_asal.nama AS instansi_asal, 
            i_tujuan.nama AS instansi_tujuan, 
            d.tanggal, 
            d.status_scan, 
            k.jenis_surat
        FROM dokumen AS d 
        LEFT JOIN instansi AS i_asal ON d.instansi_id_asal = i_asal.id 
        LEFT JOIN instansi AS i_tujuan ON d.instansi_id_tujuan = i_tujuan.id
        INNER JOIN kategori_surat AS k ON d.kategori_id = k.id
        WHERE d.is_active = 1 "

        Dim conditions As New List(Of String)()
        Dim parameterText As String = TextBox1.Text.Trim()

        If Not String.IsNullOrWhiteSpace(parameterText) Then
            conditions.Add("(d.nomor_berkas LIKE @text OR d.perihal LIKE @text OR d.nama_pemohon LIKE @text OR i_asal.nama LIKE @text OR i_tujuan.nama LIKE @text)")
        End If

        If fromDateChanged Then
            conditions.Add("d.tanggal >= @tanggal_awal")
        End If

        If Not String.IsNullOrEmpty(currentFilterKategori) Then
            If isByNamaKategori Then
                conditions.Add("LOWER(k.nama) = @filter_kategori")
            Else
                conditions.Add("LOWER(k.jenis_surat) = @filter_kategori")
            End If
        End If

        If toDateChanged Then
            conditions.Add("d.tanggal <= @tanggal_akhir")
        End If

        ' --- KEYSET CURSOR CONDITION ---
        If currentLastId > 0 AndAlso Not String.IsNullOrEmpty(currentLastTanggal) Then
            conditions.Add("(d.tanggal < @last_tanggal OR (d.tanggal = @last_tanggal AND d.id < @last_id))")
        End If

        If conditions.Count > 0 Then
            query &= " AND " & String.Join(" AND ", conditions)
        End If

        query &= " ORDER BY d.tanggal DESC, d.id DESC LIMIT @limit;"

        Dim dt As New DataTable()

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using command As New SQLiteCommand(query, conn)

                    command.Parameters.AddWithValue("@limit", pageSize)

                    If currentLastId > 0 AndAlso Not String.IsNullOrEmpty(currentLastTanggal) Then
                        command.Parameters.AddWithValue("@last_tanggal", currentLastTanggal)
                        command.Parameters.AddWithValue("@last_id", currentLastId)
                    End If

                    If Not String.IsNullOrWhiteSpace(parameterText) Then
                        command.Parameters.AddWithValue("@text", "%" & parameterText & "%")
                    End If

                    If fromDateChanged Then
                        command.Parameters.AddWithValue("@tanggal_awal", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                    End If

                    If toDateChanged Then
                        command.Parameters.AddWithValue("@tanggal_akhir", DateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59"))
                    End If

                    If Not String.IsNullOrEmpty(currentFilterKategori) Then
                        command.Parameters.AddWithValue("@filter_kategori", currentFilterKategori)
                    End If

                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            isUpdatingCheckbox = True
            DataGridView1.Rows.Clear()

            For Each row As DataRow In dt.Rows
                Dim docId As Integer = Convert.ToInt32(row("id"))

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
                Dim isChecked As Boolean = selectedDocumentIds.Contains(docId)

                Dim index As Integer = DataGridView1.Rows.Add(isChecked, noBerkas, jenisSurat, perihal, namaPemohon, iAsal, iTujuan, tgl, scan)
                DataGridView1.Rows(index).Tag = docId
            Next

            btnNext.Enabled = (dt.Rows.Count = pageSize)
            btnPrev.Enabled = (pageHistory.Count > 0)

            If dt.Rows.Count > 0 Then
                Dim lastRow As DataRow = dt.Rows(dt.Rows.Count - 1)
                currentLastId = Convert.ToInt32(lastRow("id"))

                Dim tglObj As Object = lastRow("tanggal")
                If TypeOf tglObj Is DateTime Then
                    currentLastTanggal = DirectCast(tglObj, DateTime).ToString("yyyy-MM-dd HH:mm:ss")
                Else
                    Dim dtParsed As DateTime
                    If DateTime.TryParse(tglObj.ToString(), dtParsed) Then
                        currentLastTanggal = dtParsed.ToString("yyyy-MM-dd HH:mm:ss")
                    Else
                        currentLastTanggal = tglObj.ToString()
                    End If
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error database! " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isUpdatingCheckbox = False
        End Try
    End Sub

    ' --- Event Tombol Navigasi Halaman ---

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        pageHistory.Push(New PageCursor With {
            .LastId = currentLastId,
            .LastTanggal = currentLastTanggal
        })

        Search(isNext:=True)
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If pageHistory.Count > 0 Then
            pageHistory.Pop()

            If pageHistory.Count > 0 Then
                Dim prevCursor As PageCursor = pageHistory.Peek()
                currentLastId = prevCursor.LastId
                currentLastTanggal = prevCursor.LastTanggal
            Else
                currentLastId = 0
                currentLastTanggal = ""
            End If

            Search(isNext:=False)
        End If
    End Sub

    ' --- Event Filter (Mengatur Ulang Ke Halaman 1) ---

    Private Async Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim warnaAwal As Color = PictureBox1.BackColor
        PictureBox1.BackColor = SystemColors.ActiveCaption
        Await Task.Delay(300)
        PictureBox1.BackColor = warnaAwal

        ResetAndSearch()
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ResetAndSearch()
        End If
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        fromDateChanged = True
        ResetAndSearch()
    End Sub

    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
        toDateChanged = True
        ResetAndSearch()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DataGridView1.EndEdit()

        Dim adaYangBelumCentang As Boolean = False
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim isChecked As Boolean = Convert.ToBoolean(row.Cells(0).Value)
                If Not isChecked Then
                    adaYangBelumCentang = True
                    Exit For
                End If
            End If
        Next

        Dim targetValue As Boolean = adaYangBelumCentang
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                row.Cells(0).Value = targetValue
            End If
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DataGridView1.EndEdit()

        Dim exportAllFromDb As Boolean = False

        If selectedDocumentIds.Count = 0 Then
            Dim confirmResult As DialogResult = MessageBox.Show(
            "Tidak ada data yang dicentang." & vbCrLf &
            "Apakah Anda ingin mengekspor SELURUH data hasil pencarian dari database?",
            "Konfirmasi Ekspor", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirmResult = DialogResult.Yes Then
                exportAllFromDb = True
            Else
                Return
            End If
        Else
            Dim choice As DialogResult = MessageBox.Show(
            "Terdeteksi " & selectedDocumentIds.Count & " data dicentang lintas halaman." & vbCrLf & vbCrLf &
            "• Pilih [Yes] untuk mengekspor " & selectedDocumentIds.Count & " data terpilih saja." & vbCrLf &
            "• Pilih [No] untuk mengekspor SELURUH data hasil pencarian dari database.",
            "Opsi Ekspor Data", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

            If choice = DialogResult.Yes Then
                exportAllFromDb = False
            ElseIf choice = DialogResult.No Then
                exportAllFromDb = True
            Else
                Return
            End If
        End If

        Using saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Excel Workbook|*.xlsx"
            saveFileDialog.Title = "Simpan Data Ekspor Excel"
            saveFileDialog.FileName = "Data_Dokumen_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".xlsx"

            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                Me.Cursor = Cursors.WaitCursor

                Try
                    Dim xlApp As Object = CreateObject("Excel.Application")
                    Dim xlWorkBook As Object = xlApp.Workbooks.Add()
                    Dim xlWorkSheet As Object = xlWorkBook.Worksheets(1)

                    xlApp.Visible = False
                    xlApp.DisplayAlerts = False

                    Dim totalExportCols As Integer = DataGridView1.Columns.Count - 3
                    Dim exportedCount As Integer = 0

                    Dim colIndex As Integer = 1
                    For i As Integer = 1 To DataGridView1.Columns.Count - 3
                        xlWorkSheet.Cells(1, colIndex) = DataGridView1.Columns(i).HeaderText
                        colIndex += 1
                    Next

                    Dim dtExport As DataTable = If(exportAllFromDb, GetAllFilteredData(), GetSelectedDataByIds())
                    exportedCount = dtExport.Rows.Count

                    Dim rowIndex As Integer = 2
                    For Each dbRow As DataRow In dtExport.Rows
                        colIndex = 1
                        For j As Integer = 0 To dtExport.Columns.Count - 1
                            Dim cellValue As String = If(dbRow(j) IsNot DBNull.Value, dbRow(j).ToString(), "")
                            xlWorkSheet.Cells(rowIndex, colIndex) = "'" & cellValue
                            colIndex += 1
                        Next
                        rowIndex += 1
                    Next

                    Dim headerRange As Object = xlWorkSheet.Range(xlWorkSheet.Cells(1, 1), xlWorkSheet.Cells(1, totalExportCols))
                    headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.LightBlue)
                    headerRange.Font.Bold = True

                    Dim tableRange As Object = xlWorkSheet.Range(xlWorkSheet.Cells(1, 1), xlWorkSheet.Cells(rowIndex - 1, totalExportCols))
                    tableRange.Borders.LineStyle = 1
                    xlWorkSheet.Columns.AutoFit()

                    xlWorkBook.SaveAs(saveFileDialog.FileName, 51)
                    xlWorkBook.Close()
                    xlApp.Quit()

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkSheet)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkBook)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApp)

                    ActivityLogger.LogActivity(0, 1, "EXPORT", "Mengekspor " & exportedCount & " data dokumen ke file Excel")
                    MessageBox.Show("Berhasil mengekspor " & exportedCount & " data ke file Excel (.xlsx)!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    MessageBox.Show("Gagal mengekspor file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    Me.Cursor = Cursors.Default
                End Try
            End If
        End Using
    End Sub

    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        If isUpdatingCheckbox Then Return

        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            If row.Tag IsNot Nothing AndAlso IsNumeric(row.Tag) Then
                Dim docId As Integer = Convert.ToInt32(row.Tag)
                Dim isChecked As Boolean = Convert.ToBoolean(row.Cells(0).Value)

                If isChecked Then
                    selectedDocumentIds.Add(docId)
                Else
                    selectedDocumentIds.Remove(docId)
                End If
            End If
        End If
    End Sub

    Private Sub DataGridView1_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles DataGridView1.CurrentCellDirtyStateChanged
        If DataGridView1.IsCurrentCellDirty AndAlso DataGridView1.CurrentCell.ColumnIndex = 0 Then
            DataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim idData As String = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

            If e.ColumnIndex = 9 Then
                Dim previewFrom As New MainUpload(idData, FormMode.Preview)
                previewFrom.ShowDialog()
            ElseIf e.ColumnIndex = 10 Then
                Dim editForm As New MainUpload(idData, FormMode.Edit)
                editForm.ShowDialog()

                If Not String.IsNullOrWhiteSpace(TextBox1.Text) OrElse fromDateChanged OrElse toDateChanged OrElse Not String.IsNullOrEmpty(currentFilterKategori) Then
                    Search()
                Else
                    ResetAndSearch()
                End If
            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        DataGridView1.EndEdit()

        Dim selectedRows As New List(Of DataGridViewRow)()
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim isChecked As Boolean = False
                If row.Cells(0).Value IsNot Nothing AndAlso Boolean.TryParse(row.Cells(0).Value.ToString(), isChecked) Then
                    If isChecked Then
                        selectedRows.Add(row)
                    End If
                End If
            End If
        Next

        If selectedRows.Count = 0 Then
            MessageBox.Show("Tidak ada data yang dicentang untuk dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Semua data yang terseleksi akan dihapus!" & vbCrLf & "Apakah anda yakin ingin menghapus data ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Using conn As New SQLiteConnection(connectionString)
                    conn.Open()

                    Using transaction = conn.BeginTransaction()
                        Dim paramNames As New List(Of String)()
                        For i As Integer = 0 To selectedDocumentIds.Count - 1
                            paramNames.Add("@id" & i)
                        Next

                        Dim queryDelete As String = "UPDATE dokumen SET is_active = 0 WHERE id IN (" & String.Join(", ", paramNames) & ");"

                        Using command As New SQLiteCommand(queryDelete, conn, transaction)
                            Dim idArray = selectedDocumentIds.ToArray()
                            For i As Integer = 0 To idArray.Length - 1
                                command.Parameters.AddWithValue("@id" & i, idArray(i))
                            Next
                            command.ExecuteNonQuery()
                        End Using

                        transaction.Commit()
                    End Using
                End Using

                Try
                    ActivityLogger.LogActivity(0, 1, "DELETE", "Menghapus " & selectedRows.Count & " data dokumen")
                Catch exLog As Exception
                End Try

                MessageBox.Show(selectedRows.Count & " data berhasil dihapus!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                If Not String.IsNullOrWhiteSpace(TextBox1.Text) OrElse fromDateChanged OrElse toDateChanged OrElse Not String.IsNullOrEmpty(currentFilterKategori) Then
                    Search()
                Else
                    ResetAndSearch()
                End If

            Catch ex As Exception
                MessageBox.Show("Terjadi kesalahan saat menghapus data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function GetAllFilteredData() As DataTable
        Dim dt As New DataTable()

        Dim query As String = "
        SELECT 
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
        INNER JOIN kategori_surat AS k ON d.kategori_id = k.id
        WHERE d.is_active = 1 "

        Dim conditions As New List(Of String)()
        Dim parameterText As String = TextBox1.Text.Trim()

        If Not String.IsNullOrWhiteSpace(parameterText) Then
            conditions.Add("(d.nomor_berkas LIKE @text OR d.perihal LIKE @text OR d.nama_pemohon LIKE @text OR i_asal.nama LIKE @text OR i_tujuan.nama LIKE @text)")
        End If

        If fromDateChanged Then
            conditions.Add("d.tanggal >= @tanggal_awal")
        End If

        If toDateChanged Then
            conditions.Add("d.tanggal <= @tanggal_akhir")
        End If

        If Not String.IsNullOrEmpty(currentFilterKategori) Then
            If isByNamaKategori Then
                conditions.Add("LOWER(k.nama) = @filter_kategori")
            Else
                conditions.Add("LOWER(k.jenis_surat) = @filter_kategori")
            End If
        End If

        If conditions.Count > 0 Then
            query &= " AND " & String.Join(" AND ", conditions)
        End If

        query &= " ORDER BY d.tanggal DESC, d.id DESC;"

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using command As New SQLiteCommand(query, conn)

                    If Not String.IsNullOrWhiteSpace(parameterText) Then
                        command.Parameters.AddWithValue("@text", "%" & parameterText & "%")
                    End If

                    If fromDateChanged Then
                        command.Parameters.AddWithValue("@tanggal_awal", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                    End If

                    If toDateChanged Then
                        command.Parameters.AddWithValue("@tanggal_akhir", DateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59"))
                    End If

                    If Not String.IsNullOrEmpty(currentFilterKategori) Then
                        command.Parameters.AddWithValue("@filter_kategori", currentFilterKategori)
                    End If

                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil seluruh data untuk ekspor: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return dt
    End Function

    Private Function GetSelectedDataByIds() As DataTable
        Dim dt As New DataTable()

        If selectedDocumentIds.Count = 0 Then Return dt

        Dim paramNames As New List(Of String)()
        For i As Integer = 0 To selectedDocumentIds.Count - 1
            paramNames.Add("@id" & i)
        Next

        Dim query As String = "
        SELECT 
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
        INNER JOIN kategori_surat AS k ON d.kategori_id = k.id
        WHERE d.is_active = 1 AND d.id IN (" & String.Join(", ", paramNames) & ")
        ORDER BY d.tanggal DESC, d.id DESC;"

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using command As New SQLiteCommand(query, conn)
                    Dim idArray = selectedDocumentIds.ToArray()
                    For i As Integer = 0 To idArray.Length - 1
                        command.Parameters.AddWithValue("@id" & i, idArray(i))
                    Next

                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data terpilih untuk ekspor: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return dt
    End Function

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

        ' Update teks di semua tombol dropdown yang ada di ToolStrip1
        For Each tsItem As ToolStripItem In ToolStrip1.Items
            If TypeOf tsItem Is ToolStripDropDownButton Then
                tsItem.Text = selectedText
            End If
        Next

        Dim isUnderSuratKeluar As Boolean = (menuItem.OwnerItem IsNot Nothing AndAlso
                                             menuItem.OwnerItem.Text.Trim().Equals("Surat Keluar", StringComparison.OrdinalIgnoreCase))

        If isUnderSuratKeluar Then
            If selectedText.Equals("Tampilkan Semua", StringComparison.OrdinalIgnoreCase) Then
                currentFilterKategori = "surat keluar"
                isByNamaKategori = False
            Else
                currentFilterKategori = selectedText.ToLower()
                isByNamaKategori = True
            End If
        Else
            Dim isAll As Boolean = (selectedText.Equals("Tampilkan Semua Surat", StringComparison.OrdinalIgnoreCase) OrElse
                                    selectedText.Equals("Pilih Jenis Surat", StringComparison.OrdinalIgnoreCase))

            currentFilterKategori = If(isAll, "", selectedText.ToLower())
            isByNamaKategori = False
        End If

        ResetAndSearch()
    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

    End Sub
End Class