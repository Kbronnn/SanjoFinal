Imports System.Data.SqlClient

Public Class UserShop
    Dim connString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"
    Private Sub UserShop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.DataSource = ViewProduct()
    End Sub

    Public Function ViewProduct() As DataTable
        Dim dt As New DataTable()
        Using con As New SqlConnection(connString)
            Try
                Dim viewQuery As String = "SELECT * FROM ProductTable"
                Using cmd As New SqlCommand(viewQuery, con)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine(ex.Message)
            End Try
        End Using
        Return dt
    End Function
End Class