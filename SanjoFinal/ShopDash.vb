Imports System.Data.SqlClient

Public Class ShopDash
    Private ReadOnly connString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"
    Private ReadOnly shopDashManagement As ShopDashManagement

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()
        shopDashManagement = New ShopDashManagement(connString)
    End Sub

    Private Sub ShopDash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            DataGridView1.DataSource = shopDashManagement.ViewProduct()
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        shopDashManagement.AddProduct(TextBox1.Text, Convert.ToDecimal(TextBox3.Text), Convert.ToInt32(TextBox2.Text))
        DataGridView1.DataSource = shopDashManagement.ViewProduct()

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub PanelProduct2_Paint(sender As Object, e As PaintEventArgs) Handles PanelProduct2.Paint

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub
End Class

Public Class ShopDashManagement
    Private ReadOnly connString As String
    Public Sub New(connString As String)
        Me.connString = connString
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
    Public Function AddProduct(productName As String, price As Decimal, productSize As Integer) As Boolean
        Using con As New SqlConnection(connString)
            Try
                Dim insertQuery As String = "INSERT INTO ProductTable (ProductName, ProductSize, Price) VALUES (@ProductName, @ProductSize, @Price)"
                Using cmd As New SqlCommand(insertQuery, con)
                    cmd.Parameters.AddWithValue("@ProductName", productName)
                    cmd.Parameters.AddWithValue("@Price", price)
                    cmd.Parameters.AddWithValue("@ProductSize", productSize)
                    con.Open()
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Successfully Added!")
                End Using

                Return True
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine(ex.Message)
                Return False
            End Try
        End Using
    End Function

End Class

