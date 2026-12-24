Public Class PopUpScan
    Private Sub btnYes_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.DialogResult = DialogResult.YES
        Me.Close()
    End Sub

    Private Sub btnNo_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.DialogResult = DialogResult.NO
        Me.Close()
    End Sub
End Class