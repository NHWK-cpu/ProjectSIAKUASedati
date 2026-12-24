<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PopUpJenisSuratBaru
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
        Me.LabelPesan = New System.Windows.Forms.Label()
        Me.btnSuratKeluar = New System.Windows.Forms.Button()
        Me.btnSuratMasuk = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'LabelPesan
        '
        Me.LabelPesan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelPesan.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelPesan.Location = New System.Drawing.Point(0, 0)
        Me.LabelPesan.Name = "LabelPesan"
        Me.LabelPesan.Padding = New System.Windows.Forms.Padding(25, 25, 25, 0)
        Me.LabelPesan.Size = New System.Drawing.Size(786, 276)
        Me.LabelPesan.TabIndex = 0
        Me.LabelPesan.Text = "Label Pesan"
        Me.LabelPesan.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnSuratKeluar
        '
        Me.btnSuratKeluar.BackColor = System.Drawing.Color.SkyBlue
        Me.btnSuratKeluar.Font = New System.Drawing.Font("Segoe UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSuratKeluar.Location = New System.Drawing.Point(3, 3)
        Me.btnSuratKeluar.Name = "btnSuratKeluar"
        Me.btnSuratKeluar.Size = New System.Drawing.Size(255, 68)
        Me.btnSuratKeluar.TabIndex = 1
        Me.btnSuratKeluar.Text = "Surat Keluar"
        Me.btnSuratKeluar.UseVisualStyleBackColor = False
        '
        'btnSuratMasuk
        '
        Me.btnSuratMasuk.BackColor = System.Drawing.Color.LimeGreen
        Me.btnSuratMasuk.Font = New System.Drawing.Font("Segoe UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSuratMasuk.Location = New System.Drawing.Point(264, 3)
        Me.btnSuratMasuk.Name = "btnSuratMasuk"
        Me.btnSuratMasuk.Size = New System.Drawing.Size(255, 68)
        Me.btnSuratMasuk.TabIndex = 2
        Me.btnSuratMasuk.Text = "Surat Masuk"
        Me.btnSuratMasuk.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.BackColor = System.Drawing.Color.Red
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBatal.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnBatal.Location = New System.Drawing.Point(525, 3)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(255, 68)
        Me.btnBatal.TabIndex = 3
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.btnSuratKeluar)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnSuratMasuk)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnBatal)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 198)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(786, 78)
        Me.FlowLayoutPanel1.TabIndex = 4
        '
        'PopUpJenisSuratBaru
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(786, 276)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.LabelPesan)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "PopUpJenisSuratBaru"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Jenis Surat Baru Terdeteksi"
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents LabelPesan As Label
    Friend WithEvents btnSuratKeluar As Button
    Friend WithEvents btnSuratMasuk As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
End Class
