Imports System.Data.SqlClient

Public Class AdminInventort
    Private ReadOnly connString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"
    Private ReadOnly shopDashManagement As ShopDashManagement

    Public Sub New()
        InitializeComponent()
        shopDashManagement = New ShopDashManagement(connString)
    End Sub

    Private Sub AdminInventort_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            DataGridView1.DataSource = shopDashManagement.ViewProduct()
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Optional: handle cell clicks if needed
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
        ' Optional: handle cell clicks if needed
    End Sub
End Class