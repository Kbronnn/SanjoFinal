Imports System.Data.SqlClient
Public Class AdminDash
    Private ReadOnly connString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"


    Private Sub Products_Click(sender As Object, e As EventArgs) Handles Products.Click
        PanelProduct.Controls.Clear()
        'PanelShop.Visible = Not PanelShop.Visible
        Dim shop As New ShopDash With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None
        }
        PanelProduct.Controls.Add(shop)
        shop.Dock = DockStyle.Fill
        shop.Show()
    End Sub


    Private Sub ShowAdminInventort()
        PanelProduct.Controls.Clear()
        Dim inv As New AdminInventort With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None
        }
        PanelProduct.Controls.Add(inv)
        inv.Dock = DockStyle.Fill
        inv.Show()
    End Sub

    Private Sub PanelProduct_DoubleClick(sender As Object, e As EventArgs) Handles PanelProduct.DoubleClick
        ShowAdminInventort()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Hide()

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs)


    End Sub

    Private Sub AdminDash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class


