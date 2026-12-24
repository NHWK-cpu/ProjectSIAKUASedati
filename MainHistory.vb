Imports System.Data.SQLite

Public Class MainHistory
    Private connectionString As String = "Data Source=siakua.db;Version=3;"

    ' Ukuran desain acuan (basis 1920×1080)
    Private Const BASE_ITEM_W As Integer = 967    ' Lebar PanelHistory di ItemHistory
    Private Const BASE_ITEM_H As Integer = 53     ' Tinggi PanelHistory di ItemHistory
    Private Const BASE_LBL_FONT As Single = 12.0F ' Font label teks history

    Private Sub MainHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Bersihkan FlowLayoutPanel sebelum diisi agar tidak menumpuk
        FlowLayoutPanel1.Controls.Clear()

        ' Gunakan nama User Control yang baru saja kamu buat
        Dim dt As New DataTable()

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT u.username, al.action, al.description, al.created_at FROM activity_logs AS al JOIN users AS u ON u.id = al.user_id ORDER BY al.created_at DESC LIMIT 25;"

                Using command As New SQLiteCommand(query, conn)
                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception

        End Try

        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()
        Dim newItemW As Integer = CInt(Math.Max(400, BASE_ITEM_W * scale))
        Dim newItemH As Integer = CInt(Math.Max(40, BASE_ITEM_H * scale))
        Dim newLblFont As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL_FONT, scale)

        For Each row As DataRow In dt.Rows
            Dim newPanel As New ItemHistory()
            Dim waktuAksi As DateTime = row("created_at")
            newPanel.TextHistory = row("username") & " melakukan " & row("action") & ": " & row("description") & vbCrLf & "Pada tanggal " & waktuAksi.ToString("dd MMMM yyyy") & " jam " & waktuAksi.ToString("HH:mm") & " WIB"

            ' Terapkan scaling ke item history
            ScaleItemHistory(newPanel, newItemW, newItemH, newLblFont)

            FlowLayoutPanel1.Controls.Add(newPanel)
        Next

        ' Sesuaikan lebar FlowLayoutPanel agar item tidak terpotong
        ApplyFlowPanelScaling(scale, newItemW)
    End Sub

    ''' <summary>
    ''' Menyesuaikan ukuran dan font setiap item history secara proporsional.
    ''' </summary>
    Private Sub ScaleItemHistory(item As ItemHistory, newW As Integer, newH As Integer, newFontSize As Single)
        item.Width = newW + 20  ' tambah margin
        item.PanelHistory.Width = newW
        item.PanelHistory.Height = newH
        item.Label2.Font = New Font(item.Label2.Font.FontFamily, newFontSize, item.Label2.Font.Style, item.Label2.Font.Unit)
    End Sub

    ''' <summary>
    ''' Menyesuaikan lebar PanelHistory (header panel) dan FlowLayoutPanel
    ''' agar proporsional terhadap lebar layar.
    ''' </summary>
    Private Sub ApplyFlowPanelScaling(scale As Single, newItemW As Integer)
        ' PanelHistory dan Panel1 di dalam MainHistory (placeholder contoh di Designer)
        PanelHistory.Width = newItemW
        Panel1.Width = newItemW
        Label2.Font = New Font(Label2.Font.FontFamily,
            ScreenScalingHelper.ScaledFontSize(BASE_LBL_FONT, scale),
            Label2.Font.Style, Label2.Font.Unit)
        Label1.Font = New Font(Label1.Font.FontFamily,
            ScreenScalingHelper.ScaledFontSize(BASE_LBL_FONT, scale),
            Label1.Font.Style, Label1.Font.Unit)
    End Sub

    Private Sub MainHistory_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ' Tidak re-load data, hanya resize panel dan item yang sudah ada
        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()
        Dim newItemW As Integer = CInt(Math.Max(400, BASE_ITEM_W * scale))
        Dim newItemH As Integer = CInt(Math.Max(40, BASE_ITEM_H * scale))
        Dim newLblFont As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL_FONT, scale)

        For Each ctrl As Control In FlowLayoutPanel1.Controls
            If TypeOf ctrl Is ItemHistory Then
                Dim item As ItemHistory = DirectCast(ctrl, ItemHistory)
                ScaleItemHistory(item, newItemW, newItemH, newLblFont)
            End If
        Next
        ApplyFlowPanelScaling(scale, newItemW)
    End Sub


    Private Sub FlowLayoutPanel1_Paint(sender As Object, e As PaintEventArgs) Handles FlowLayoutPanel1.Paint

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles PanelHistory.Paint

    End Sub
End Class