<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainSearch
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainSearch))
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Checkbox = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.NoBerkas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JenisSurat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Perihal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNamaPemohon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InstansiAsal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AlamatInstansi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScanDokumen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Lihat = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Edit = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripDropDownButton1 = New System.Windows.Forms.ToolStripDropDownButton()
        Me.SuratMasukToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SuratKeluarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TampilkanSemuaSuratKeluarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RekomendasiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PengantarKepolisianToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PengantarHisbatNikahToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PengantarPengadilanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PenolakanN7ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KeteranganToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TugasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SuratLainnyaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TampilkanSemuaSuratToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.btnPrev = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(0, 85)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(386, 36)
        Me.TextBox1.TabIndex = 0
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AllowUserToResizeColumns = False
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.ColumnHeadersHeight = 42
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Checkbox, Me.NoBerkas, Me.JenisSurat, Me.Perihal, Me.colNamaPemohon, Me.InstansiAsal, Me.AlamatInstansi, Me.Tanggal, Me.ScanDokumen, Me.Lihat, Me.Edit})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Location = New System.Drawing.Point(15, 112)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 36
        Me.DataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridView1.Size = New System.Drawing.Size(1178, 390)
        Me.DataGridView1.StandardTab = True
        Me.DataGridView1.TabIndex = 1
        '
        'Checkbox
        '
        Me.Checkbox.HeaderText = ""
        Me.Checkbox.MinimumWidth = 6
        Me.Checkbox.Name = "Checkbox"
        Me.Checkbox.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Checkbox.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Checkbox.Width = 40
        '
        'NoBerkas
        '
        Me.NoBerkas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.NoBerkas.HeaderText = "Nomor Berkas"
        Me.NoBerkas.MinimumWidth = 6
        Me.NoBerkas.Name = "NoBerkas"
        Me.NoBerkas.ReadOnly = True
        Me.NoBerkas.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'JenisSurat
        '
        Me.JenisSurat.HeaderText = "Jenis Surat"
        Me.JenisSurat.MinimumWidth = 6
        Me.JenisSurat.Name = "JenisSurat"
        Me.JenisSurat.ReadOnly = True
        Me.JenisSurat.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.JenisSurat.Width = 175
        '
        'Perihal
        '
        Me.Perihal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Perihal.HeaderText = "Perihal"
        Me.Perihal.MinimumWidth = 6
        Me.Perihal.Name = "Perihal"
        Me.Perihal.ReadOnly = True
        Me.Perihal.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'colNamaPemohon
        '
        Me.colNamaPemohon.HeaderText = "Nama Pemohon"
        Me.colNamaPemohon.MinimumWidth = 6
        Me.colNamaPemohon.Name = "colNamaPemohon"
        Me.colNamaPemohon.ReadOnly = True
        Me.colNamaPemohon.Width = 125
        '
        'InstansiAsal
        '
        Me.InstansiAsal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.InstansiAsal.HeaderText = "Instansi Asal"
        Me.InstansiAsal.MinimumWidth = 6
        Me.InstansiAsal.Name = "InstansiAsal"
        Me.InstansiAsal.ReadOnly = True
        Me.InstansiAsal.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'AlamatInstansi
        '
        Me.AlamatInstansi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.AlamatInstansi.HeaderText = "Alamat / Instansi Tujuan"
        Me.AlamatInstansi.MinimumWidth = 200
        Me.AlamatInstansi.Name = "AlamatInstansi"
        Me.AlamatInstansi.ReadOnly = True
        Me.AlamatInstansi.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'Tanggal
        '
        Me.Tanggal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Tanggal.HeaderText = "Tanggal"
        Me.Tanggal.MinimumWidth = 175
        Me.Tanggal.Name = "Tanggal"
        Me.Tanggal.ReadOnly = True
        Me.Tanggal.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'ScanDokumen
        '
        Me.ScanDokumen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ScanDokumen.HeaderText = "Scan Dokumen"
        Me.ScanDokumen.MinimumWidth = 6
        Me.ScanDokumen.Name = "ScanDokumen"
        Me.ScanDokumen.ReadOnly = True
        Me.ScanDokumen.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'Lihat
        '
        Me.Lihat.HeaderText = "Lihat"
        Me.Lihat.Image = CType(resources.GetObject("Lihat.Image"), System.Drawing.Image)
        Me.Lihat.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.Lihat.MinimumWidth = 6
        Me.Lihat.Name = "Lihat"
        Me.Lihat.ReadOnly = True
        Me.Lihat.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Lihat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Lihat.Width = 50
        '
        'Edit
        '
        Me.Edit.HeaderText = "Edit"
        Me.Edit.Image = CType(resources.GetObject("Edit.Image"), System.Drawing.Image)
        Me.Edit.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.Edit.MinimumWidth = 6
        Me.Edit.Name = "Edit"
        Me.Edit.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Edit.Width = 50
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button1.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Button1.Location = New System.Drawing.Point(1106, 81)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(116, 35)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Centang Semua"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.SeaGreen
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Button2.Location = New System.Drawing.Point(974, 81)
        Me.Button2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(116, 35)
        Me.Button2.TabIndex = 3
        Me.Button2.Text = "Ekspor Ke Excel"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Book Antiqua", 28.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label1.Location = New System.Drawing.Point(2, 28)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(270, 45)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Cari Dokumen"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CalendarFont = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DateTimePicker1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(442, 81)
        Me.DateTimePicker1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(166, 23)
        Me.DateTimePicker1.TabIndex = 5
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.CalendarFont = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DateTimePicker2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker2.Location = New System.Drawing.Point(622, 81)
        Me.DateTimePicker2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(164, 23)
        Me.DateTimePicker2.TabIndex = 6
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label2.Location = New System.Drawing.Point(439, 57)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 19)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Dari tanggal"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(389, 85)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(37, 36)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 9
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Panel1)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker2)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.GroupBox1.Location = New System.Drawing.Point(15, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(1178, 112)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ToolStrip1)
        Me.Panel1.Location = New System.Drawing.Point(800, 75)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(146, 28)
        Me.Panel1.TabIndex = 14
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripDropDownButton1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(146, 28)
        Me.ToolStrip1.TabIndex = 5
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripDropDownButton1
        '
        Me.ToolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripDropDownButton1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SuratMasukToolStripMenuItem, Me.SuratKeluarToolStripMenuItem, Me.SuratLainnyaToolStripMenuItem, Me.TampilkanSemuaSuratToolStripMenuItem})
        Me.ToolStripDropDownButton1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripDropDownButton1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ToolStripDropDownButton1.Image = CType(resources.GetObject("ToolStripDropDownButton1.Image"), System.Drawing.Image)
        Me.ToolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripDropDownButton1.Name = "ToolStripDropDownButton1"
        Me.ToolStripDropDownButton1.Size = New System.Drawing.Size(132, 25)
        Me.ToolStripDropDownButton1.Text = "Pilih Jenis Surat"
        '
        'SuratMasukToolStripMenuItem
        '
        Me.SuratMasukToolStripMenuItem.Name = "SuratMasukToolStripMenuItem"
        Me.SuratMasukToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.SuratMasukToolStripMenuItem.Text = "Surat Masuk"
        '
        'SuratKeluarToolStripMenuItem
        '
        Me.SuratKeluarToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TampilkanSemuaSuratKeluarToolStripMenuItem, Me.RekomendasiToolStripMenuItem, Me.PengantarKepolisianToolStripMenuItem, Me.PengantarHisbatNikahToolStripMenuItem, Me.PengantarPengadilanToolStripMenuItem, Me.PenolakanN7ToolStripMenuItem, Me.KeteranganToolStripMenuItem, Me.TugasToolStripMenuItem})
        Me.SuratKeluarToolStripMenuItem.Name = "SuratKeluarToolStripMenuItem"
        Me.SuratKeluarToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.SuratKeluarToolStripMenuItem.Text = "Surat Keluar"
        '
        'TampilkanSemuaSuratKeluarToolStripMenuItem
        '
        Me.TampilkanSemuaSuratKeluarToolStripMenuItem.Name = "TampilkanSemuaSuratKeluarToolStripMenuItem"
        Me.TampilkanSemuaSuratKeluarToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.TampilkanSemuaSuratKeluarToolStripMenuItem.Text = "Tampilkan Semua"
        '
        'RekomendasiToolStripMenuItem
        '
        Me.RekomendasiToolStripMenuItem.Name = "RekomendasiToolStripMenuItem"
        Me.RekomendasiToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.RekomendasiToolStripMenuItem.Text = "Rekomendasi"
        '
        'PengantarKepolisianToolStripMenuItem
        '
        Me.PengantarKepolisianToolStripMenuItem.Name = "PengantarKepolisianToolStripMenuItem"
        Me.PengantarKepolisianToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.PengantarKepolisianToolStripMenuItem.Text = "Pengantar Kepolisian"
        '
        'PengantarHisbatNikahToolStripMenuItem
        '
        Me.PengantarHisbatNikahToolStripMenuItem.Name = "PengantarHisbatNikahToolStripMenuItem"
        Me.PengantarHisbatNikahToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.PengantarHisbatNikahToolStripMenuItem.Text = "Pengantar Hisbat Nikah"
        '
        'PengantarPengadilanToolStripMenuItem
        '
        Me.PengantarPengadilanToolStripMenuItem.Name = "PengantarPengadilanToolStripMenuItem"
        Me.PengantarPengadilanToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.PengantarPengadilanToolStripMenuItem.Text = "Pengantar Pengadilan"
        '
        'PenolakanN7ToolStripMenuItem
        '
        Me.PenolakanN7ToolStripMenuItem.Name = "PenolakanN7ToolStripMenuItem"
        Me.PenolakanN7ToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.PenolakanN7ToolStripMenuItem.Text = "Penolakan (N7)"
        '
        'KeteranganToolStripMenuItem
        '
        Me.KeteranganToolStripMenuItem.Name = "KeteranganToolStripMenuItem"
        Me.KeteranganToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.KeteranganToolStripMenuItem.Text = "Keterangan"
        '
        'TugasToolStripMenuItem
        '
        Me.TugasToolStripMenuItem.Name = "TugasToolStripMenuItem"
        Me.TugasToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.TugasToolStripMenuItem.Text = "Tugas"
        '
        'SuratLainnyaToolStripMenuItem
        '
        Me.SuratLainnyaToolStripMenuItem.Name = "SuratLainnyaToolStripMenuItem"
        Me.SuratLainnyaToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.SuratLainnyaToolStripMenuItem.Text = "Surat lainnya"
        '
        'TampilkanSemuaSuratToolStripMenuItem
        '
        Me.TampilkanSemuaSuratToolStripMenuItem.Name = "TampilkanSemuaSuratToolStripMenuItem"
        Me.TampilkanSemuaSuratToolStripMenuItem.Size = New System.Drawing.Size(243, 26)
        Me.TampilkanSemuaSuratToolStripMenuItem.Text = "Tampilkan Semua Surat"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label5.Location = New System.Drawing.Point(797, 57)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(98, 19)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Pilih jenis surat"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label4.Location = New System.Drawing.Point(619, 57)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 19)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Hingga tanggal"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Red
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button3.Font = New System.Drawing.Font("Trebuchet MS", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Button3.Location = New System.Drawing.Point(1238, 81)
        Me.Button3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(116, 35)
        Me.Button3.TabIndex = 10
        Me.Button3.Text = "Hapus"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 5
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 38.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnNext, 3, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnPrev, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(15, 502)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1178, 30)
        Me.TableLayoutPanel1.TabIndex = 11
        '
        'btnNext
        '
        Me.btnNext.BackColor = System.Drawing.Color.DarkGreen
        Me.btnNext.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNext.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnNext.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNext.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnNext.Location = New System.Drawing.Point(610, 2)
        Me.btnNext.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(146, 26)
        Me.btnNext.TabIndex = 0
        Me.btnNext.Text = "Next"
        Me.btnNext.UseVisualStyleBackColor = False
        '
        'btnPrev
        '
        Me.btnPrev.BackColor = System.Drawing.Color.DarkGreen
        Me.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrev.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnPrev.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrev.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnPrev.Location = New System.Drawing.Point(422, 2)
        Me.btnPrev.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.Size = New System.Drawing.Size(146, 26)
        Me.btnPrev.TabIndex = 1
        Me.btnPrev.Text = "Previous"
        Me.btnPrev.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label3.Location = New System.Drawing.Point(619, 75)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(13, 19)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = " "
        '
        'MainSearch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1203, 544)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "MainSearch"
        Me.Padding = New System.Windows.Forms.Padding(15, 0, 10, 12)
        Me.Text = "Search"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Button3 As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrev As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Checkbox As DataGridViewCheckBoxColumn
    Friend WithEvents NoBerkas As DataGridViewTextBoxColumn
    Friend WithEvents JenisSurat As DataGridViewTextBoxColumn
    Friend WithEvents Perihal As DataGridViewTextBoxColumn
    Friend WithEvents colNamaPemohon As DataGridViewTextBoxColumn
    Friend WithEvents InstansiAsal As DataGridViewTextBoxColumn
    Friend WithEvents AlamatInstansi As DataGridViewTextBoxColumn
    Friend WithEvents Tanggal As DataGridViewTextBoxColumn
    Friend WithEvents ScanDokumen As DataGridViewTextBoxColumn
    Friend WithEvents Lihat As DataGridViewImageColumn
    Friend WithEvents Edit As DataGridViewImageColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripDropDownButton1 As ToolStripDropDownButton
    Friend WithEvents SuratMasukToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SuratKeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TampilkanSemuaSuratKeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RekomendasiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarKepolisianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarHisbatNikahToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarPengadilanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PenolakanN7ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KeteranganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TugasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SuratLainnyaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TampilkanSemuaSuratToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label3 As Label
End Class
