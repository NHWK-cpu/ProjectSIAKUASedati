Imports System.Data.SQLite

Module ActivityLogger
    Public Sub LogActivity(dokumenId As Integer, userId As Integer, action As String, description As String)
        Dim connectionString As String = "Data Source=siakua.db;Version=3;"
        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO activity_logs (dokumen_id, user_id, action, description, created_at) " &
                                      "VALUES (@dokumen_id, @user_id, @action, @description, @created_at)"

                Using cmd As New SQLiteCommand(query, conn)
                    ' Langsung masukkan dokumenId (berupa angka)
                    cmd.Parameters.AddWithValue("@dokumen_id", dokumenId)
                    cmd.Parameters.AddWithValue("@user_id", userId)
                    cmd.Parameters.AddWithValue("@action", action)
                    cmd.Parameters.AddWithValue("@description", description)
                    cmd.Parameters.AddWithValue("@created_at", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))

                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Console.WriteLine("Gagal menyimpan log aktivitas: " & ex.Message)
        End Try
    End Sub
End Module