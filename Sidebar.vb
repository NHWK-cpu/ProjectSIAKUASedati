Public Class Sidebar
    ' Tambahkan 4 baris ini sebelum Form2_Load
    Private _dashboard As MainDashboard
    Private _search As MainSearch
    Private _upload As MainUpload
    Private _history As MainHistory

    ' Ukuran desain acuan Sidebar (basis 1920×1080)
    Private Const BASE_SIDEBAR_WIDTH As Integer = 347
    Private Const BASE_FORM_HEIGHT As Integer = 594
    Private Const BASE_BTN_HEIGHT As Integer = 50
    Private Const BASE_BTN1_Y As Integer = 158
    Private Const BASE_BTN2_Y As Integer = 214   ' Upload di desainer
    Private Const BASE_BTN3_Y As Integer = 270   ' Search di desainer
    Private Const BASE_BTN4_Y As Integer = 326   ' History di desainer
    Private Const BASE_PIC_X As Integer = 132
    Private Const BASE_PIC_Y As Integer = 33
    Private Const BASE_PIC_W As Integer = 96
    Private Const BASE_PIC_H As Integer = 86
    Private Const BASE_LBL2_Y As Integer = 495   ' Label jam
    Private Const BASE_LBL1_SIZE As Integer = 18  ' Font Label1 SIAKUA SEDATI
    Private Const BASE_LBL2_SIZE As Integer = 18  ' Font Label2 jam
    Private Const BASE_BTN_FONT As Single = 12.0F

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowForm(New MainDashboard())
        Timer1.Interval = 1000
        Timer1.Enabled = True
        Timer1.Start()
        UpdateJamLokal()
        ApplyScaling()
    End Sub

    ''' <summary>
    ''' Menyesuaikan ukuran dan posisi komponen Sidebar secara proporsional
    ''' berdasarkan resolusi layar yang aktif (720p / 1080p / berbagai aspek rasio).
    ''' </summary>
    Private Sub ApplyScaling()
        Dim scale As Single = ScreenScalingHelper.GetScaleFactor()

        ' --- Hitung dimensi baru ---
        Dim newSidebarW As Integer = CInt(BASE_SIDEBAR_WIDTH * scale)
        Dim newBtnH As Integer = CInt(Math.Max(38, BASE_BTN_HEIGHT * scale))
        Dim newBtnFont As Single = ScreenScalingHelper.ScaledFontSize(BASE_BTN_FONT, scale)
        Dim newLbl1Font As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL1_SIZE, scale)
        Dim newLbl2Font As Single = ScreenScalingHelper.ScaledFontSize(BASE_LBL2_SIZE, scale)

        Dim newPicW As Integer = CInt(BASE_PIC_W * scale)
        Dim newPicH As Integer = CInt(BASE_PIC_H * scale)
        Dim newPicX As Integer = CInt((newSidebarW - newPicW) / 2)
        Dim newPicY As Integer = CInt(BASE_PIC_Y * scale)

        Dim newBtn1Y As Integer = CInt(BASE_BTN1_Y * scale)
        Dim newBtn2Y As Integer = newBtn1Y + newBtnH + CInt(6 * scale)
        Dim newBtn3Y As Integer = newBtn2Y + newBtnH + CInt(6 * scale)
        Dim newBtn4Y As Integer = newBtn3Y + newBtnH + CInt(6 * scale)

        Dim newLbl1H As Integer = CInt(84 * scale)
        Dim newLbl2Y As Integer = Me.Panel1.Height - newLbl1H - CInt(35 * scale)

        ' --- Terapkan ke Panel1 (Sidebar) ---
        Panel1.Width = newSidebarW

        ' --- PictureBox (Logo) ---
        PictureBox1.Location = New Point(newPicX, newPicY)
        PictureBox1.Size = New Size(newPicW, newPicH)

        ' --- Tombol navigasi ---
        For Each btn As Button In {Button1, Button3, Button2, Button4}
            btn.Width = newSidebarW
            btn.Font = New Font(btn.Font.FontFamily, newBtnFont, btn.Font.Style, btn.Font.Unit)
        Next
        Button1.Location = New Point(0, newBtn1Y)
        Button1.Height = newBtnH
        Button3.Location = New Point(0, newBtn2Y)  ' Upload
        Button3.Height = newBtnH
        Button2.Location = New Point(0, newBtn3Y)  ' Search
        Button2.Height = newBtnH
        Button4.Location = New Point(0, newBtn4Y)  ' History
        Button4.Height = newBtnH

        ' --- Label jam ---
        Label2.Font = New Font(Label2.Font.FontFamily, newLbl2Font, Label2.Font.Style, Label2.Font.Unit)
        ' Atur posisi Label2 (jam) secara dinamis agar di atas Label1
        Label2.Location = New Point(CInt((newSidebarW - Label2.PreferredWidth) / 2), newLbl2Y)

        ' --- Label1 (SIAKUA SEDATI) di bawah ---
        Label1.Font = New Font(Label1.Font.FontFamily, newLbl1Font, Label1.Font.Style, Label1.Font.Unit)
        Label1.Width = newSidebarW
    End Sub

    Private Sub Sidebar_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyScaling()
    End Sub

    Private Sub ShowForm(ByVal form As Form)
        ' Dispose form lama yang sedang tampil
        For Each ctrl As Control In Panel2.Controls
            If TypeOf ctrl Is Form Then
                DirectCast(ctrl, Form).Dispose()
            End If
        Next
        Panel2.Controls.Clear()
        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        Panel2.Controls.Add(form)
        form.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Dashboard

        ShowForm(New MainDashboard())
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Search
        ShowForm(New MainSearch())
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Upload
        ShowForm(New MainUpload())
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' History
        ShowForm(New MainHistory())
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        UpdateJamLokal()
    End Sub

    Private Sub UpdateJamLokal()
        Label2.Text = DateTime.Now.ToString("HH:mm") & " WIB"
    End Sub
End Class