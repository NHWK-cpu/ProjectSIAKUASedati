Imports System.Security.Cryptography
Imports System.Data.SQLite

Public Class Form1
    Private connectionString As String = "Data Source=siakua.db;Version=3;"
    Private isShowPassword As Boolean = False

    Public Function HashPassword(password As String) As String
        Dim salt(15) As Byte

        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(salt)
        End Using

        Using pbkdf2 As New Rfc2898DeriveBytes(
        password,
        salt,
        100000,
        HashAlgorithmName.SHA256)

            Dim hash As Byte() = pbkdf2.GetBytes(32)

            Return Convert.ToBase64String(salt) & ":" &
           Convert.ToBase64String(hash)
        End Using
    End Function

    Public Function VerifyPassword(password As String, storedPassword As String) As Boolean

        Dim parts() As String = storedPassword.Split(":"c)

        If parts.Length <> 2 Then
            Return False
        End If

        Try
            Dim salt As Byte() = Convert.FromBase64String(parts(0))
            Dim storedHash As Byte() = Convert.FromBase64String(parts(1))

            Using pbkdf2 As New Rfc2898DeriveBytes(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256)

                Dim hash As Byte() = pbkdf2.GetBytes(32)

                ' Gunakan array comparison manual karena CryptographicOperations tidak tersedia di .NET Framework
                Return SlowEquals(hash, storedHash)
            End Using
        Catch ex As FormatException
            Return False
        End Try

    End Function

    Private Function SlowEquals(a As Byte(), b As Byte()) As Boolean
        Dim diff As Integer = a.Length Xor b.Length

        For i As Integer = 0 To Math.Min(a.Length, b.Length) - 1
            diff = diff Or (a(i) Xor b(i))
        Next

        Return diff = 0
    End Function

    Public Function GetUserFromDatabase(username As String) As DataTable
        Dim dt As New DataTable()

        Try
            Using connection As New SQLiteConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT username, password_hash FROM users WHERE username = @username"

                Using command As New SQLiteCommand(query, connection)
                    command.Parameters.AddWithValue("@username", username)

                    Using adapter As New SQLiteDataAdapter(command)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return dt
    End Function

    Private Sub ButtonLogin_Click(sender As Object, e As EventArgs) Handles ButtonLogin.Click
        Dim username As String = TextBoxUsername.Text.Trim()
        Dim password As String = TextBoxPassword.Text

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Username dan password tidak boleh kosong")
            Return
        End If

        Dim userTable As DataTable = GetUserFromDatabase(username)

        If userTable.Rows.Count > 0 Then
            Dim storedPassword As String = userTable.Rows(0)("password_hash").ToString()

            If VerifyPassword(password, storedPassword) Then
                Dim mainForm As New Sidebar()

                AddHandler mainForm.FormClosed, Sub(s, args) Me.Close()
                mainForm.Show()
                Me.Hide()
            Else
                MessageBox.Show("Password salah")
            End If
        Else
            MessageBox.Show("Username tidak ditemukan")
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Visible = False
        TextBox1.Enabled = False
    End Sub



    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        TextBoxPassword.Text = TextBox1.Text
    End Sub

    Private Sub TextBoxPassword_TextChanged(sender As Object, e As EventArgs) Handles TextBoxPassword.TextChanged
        TextBox1.Text = TextBoxPassword.Text
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If isShowPassword Then
            TextBox1.Visible = True
            TextBoxPassword.Visible = False
            TextBox1.Enabled = True
            TextBoxPassword.Enabled = False
            isShowPassword = False
            Button1.Image = My.Resources.eye
        Else
            TextBox1.Enabled = False
            TextBox1.Visible = False
            TextBoxPassword.Visible = True
            TextBoxPassword.Enabled = True
            isShowPassword = True
            Button1.Image = My.Resources.invisible
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
