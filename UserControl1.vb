Public Class ItemHistory
    Public Property TextHistory As String
        Get
            Return Label2.Text
        End Get
        Set(ByVal value As String)
            Label2.Text = value
        End Set
    End Property
End Class
