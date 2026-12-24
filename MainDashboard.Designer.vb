<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainDashboard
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainDashboard))
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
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
        Me.NoBerkas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JenisSurat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Perihal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NamaPemohon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InstansiAsal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AlamatInstansi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScanDokumen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Lihat = New System.Windows.Forms.DataGridViewImageColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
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
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeight = 42
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NoBerkas, Me.JenisSurat, Me.Perihal, Me.NamaPemohon, Me.InstansiAsal, Me.AlamatInstansi, Me.Tanggal, Me.ScanDokumen, Me.Lihat})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Location = New System.Drawing.Point(15, 209)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(2)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 36
        Me.DataGridView1.Size = New System.Drawing.Size(963, 278)
        Me.DataGridView1.StandardTab = True
        Me.DataGridView1.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(2, 76)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(296, 107)
        Me.Panel1.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Cambria", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label4.Location = New System.Drawing.Point(5, 41)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 57)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "17"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label1.Location = New System.Drawing.Point(11, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Hari ini"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.SteelBlue
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(322, 76)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(296, 107)
        Me.Panel2.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Cambria", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label5.Location = New System.Drawing.Point(8, 41)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 57)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "17"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label2.Location = New System.Drawing.Point(13, 11)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 22)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Bulan ini"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Crimson
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Location = New System.Drawing.Point(639, 76)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(296, 107)
        Me.Panel3.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Cambria", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label6.Location = New System.Drawing.Point(11, 41)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 57)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "17"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label3.Location = New System.Drawing.Point(16, 11)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 22)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Semester ini"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.ToolStrip1)
        Me.Panel4.Controls.Add(Me.Panel3)
        Me.Panel4.Controls.Add(Me.Panel1)
        Me.Panel4.Controls.Add(Me.Panel2)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(15, 0)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(963, 209)
        Me.Panel4.TabIndex = 4
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripDropDownButton1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(963, 28)
        Me.ToolStrip1.TabIndex = 4
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripDropDownButton1
        '
        Me.ToolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripDropDownButton1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SuratMasukToolStripMenuItem, Me.SuratKeluarToolStripMenuItem, Me.SuratLainnyaToolStripMenuItem, Me.TampilkanSemuaSuratToolStripMenuItem})
        Me.ToolStripDropDownButton1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        'NoBerkas
        '
        Me.NoBerkas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.NoBerkas.HeaderText = "Nomor Berkas"
        Me.NoBerkas.MinimumWidth = 6
        Me.NoBerkas.Name = "NoBerkas"
        Me.NoBerkas.ReadOnly = True
        '
        'JenisSurat
        '
        Me.JenisSurat.HeaderText = "Jenis Surat"
        Me.JenisSurat.MinimumWidth = 6
        Me.JenisSurat.Name = "JenisSurat"
        Me.JenisSurat.ReadOnly = True
        Me.JenisSurat.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.JenisSurat.Width = 150
        '
        'Perihal
        '
        Me.Perihal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Perihal.HeaderText = "Perihal"
        Me.Perihal.MinimumWidth = 6
        Me.Perihal.Name = "Perihal"
        Me.Perihal.ReadOnly = True
        '
        'NamaPemohon
        '
        Me.NamaPemohon.HeaderText = "Nama Pemohon"
        Me.NamaPemohon.Name = "NamaPemohon"
        Me.NamaPemohon.ReadOnly = True
        '
        'InstansiAsal
        '
        Me.InstansiAsal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.InstansiAsal.HeaderText = "Instansi Asal"
        Me.InstansiAsal.MinimumWidth = 6
        Me.InstansiAsal.Name = "InstansiAsal"
        Me.InstansiAsal.ReadOnly = True
        '
        'AlamatInstansi
        '
        Me.AlamatInstansi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.AlamatInstansi.HeaderText = "Alamat / Instansi Tujuan"
        Me.AlamatInstansi.MinimumWidth = 6
        Me.AlamatInstansi.Name = "AlamatInstansi"
        Me.AlamatInstansi.ReadOnly = True
        '
        'Tanggal
        '
        Me.Tanggal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Tanggal.HeaderText = "Tanggal"
        Me.Tanggal.MinimumWidth = 6
        Me.Tanggal.Name = "Tanggal"
        Me.Tanggal.ReadOnly = True
        '
        'ScanDokumen
        '
        Me.ScanDokumen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ScanDokumen.HeaderText = "Scan Dokumen"
        Me.ScanDokumen.MinimumWidth = 6
        Me.ScanDokumen.Name = "ScanDokumen"
        Me.ScanDokumen.ReadOnly = True
        '
        'Lihat
        '
        Me.Lihat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells
        Me.Lihat.HeaderText = "Lihat"
        Me.Lihat.Image = CType(resources.GetObject("Lihat.Image"), System.Drawing.Image)
        Me.Lihat.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.Lihat.MinimumWidth = 6
        Me.Lihat.Name = "Lihat"
        Me.Lihat.ReadOnly = True
        Me.Lihat.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Lihat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Lihat.Width = 57
        '
        'MainDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(988, 507)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Panel4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "MainDashboard"
        Me.Padding = New System.Windows.Forms.Padding(15, 0, 10, 20)
        Me.Text = "Dashboard"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripDropDownButton1 As ToolStripDropDownButton
    Friend WithEvents SuratMasukToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SuratKeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RekomendasiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarKepolisianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarHisbatNikahToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengantarPengadilanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PenolakanN7ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KeteranganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TugasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SuratLainnyaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TampilkanSemuaSuratToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TampilkanSemuaSuratKeluarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NoBerkas As DataGridViewTextBoxColumn
    Friend WithEvents JenisSurat As DataGridViewTextBoxColumn
    Friend WithEvents Perihal As DataGridViewTextBoxColumn
    Friend WithEvents NamaPemohon As DataGridViewTextBoxColumn
    Friend WithEvents InstansiAsal As DataGridViewTextBoxColumn
    Friend WithEvents AlamatInstansi As DataGridViewTextBoxColumn
    Friend WithEvents Tanggal As DataGridViewTextBoxColumn
    Friend WithEvents ScanDokumen As DataGridViewTextBoxColumn
    Friend WithEvents Lihat As DataGridViewImageColumn
End Class
