<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ItemHistory
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.PanelHistory = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PanelHistory.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelHistory
        '
        Me.PanelHistory.AutoSize = True
        Me.PanelHistory.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.PanelHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelHistory.Controls.Add(Me.Label2)
        Me.PanelHistory.Location = New System.Drawing.Point(10, 10)
        Me.PanelHistory.Margin = New System.Windows.Forms.Padding(10, 10, 10, 3)
        Me.PanelHistory.Name = "PanelHistory"
        Me.PanelHistory.Padding = New System.Windows.Forms.Padding(0, 0, 5, 10)
        Me.PanelHistory.Size = New System.Drawing.Size(967, 53)
        Me.PanelHistory.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(10, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(549, 28)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Admin telah mengupload surat keluar ke Polrestabes Sidoarjo"
        '
        'ItemHistory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.Controls.Add(Me.PanelHistory)
        Me.Name = "ItemHistory"
        Me.Size = New System.Drawing.Size(989, 77)
        Me.PanelHistory.ResumeLayout(False)
        Me.PanelHistory.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PanelHistory As Panel
    Friend WithEvents Label2 As Label
End Class
