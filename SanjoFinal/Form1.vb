Imports System.Data.SqlClient
Imports System.Windows.Forms.AxHost

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim connectionString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"
        Dim read As SqlDataReader
        Using con As New SqlConnection(connectionString)
            Try

                con.Open()

                Dim query As String = "SELECT role FROM Loginform WHERE username=@user AND password=@pass"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@user", txtUser.Text)
                cmd.Parameters.AddWithValue("@pass", txtPass.Text)
                'Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                read = cmd.ExecuteReader()

                If read.HasRows Then
                    read.Read()
                    Dim role As String = read("role").ToString()

                    If role = "ADMIN" Then
                        MessageBox.Show("Welcome Admin!")
                        AdminDash.Show()
                        Me.Hide()

                    ElseIf role = "USER" Then
                        MessageBox.Show("Welcome User!")
                        UserDash.Show()
                        Me.Hide()

                    Else
                        MessageBox.Show("Unknown Role")
                    End If

                Else
                    MessageBox.Show("Invalid Username or Password.")
                End If

            Catch ex As Exception
                MessageBox.Show("Error" & ex.Message)
            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        txtUser.Clear()
        txtPass.Clear()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        txtPass.UseSystemPasswordChar = Not CheckBox1.Checked
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
