Imports System.Data.SqlClient

Public Class UserDash
    Dim connString As String = "Data Source=LBNXX\SQLEXPRESS;Initial Catalog=VisualBasic;Integrated Security=True;TrustServerCertificate=True"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result = MessageBox.Show("Are you sure you would like to exit?", "Closing Exams", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If (result = DialogResult.Yes) Then
            Application.Exit()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub DashBtn_Click(sender As Object, e As EventArgs) Handles DashBtn.Click
        PanelShop.Controls.Clear()
        'PanelShop.Visible = Not PanelShop.Visible
        Dim dashboard As New Dashboard With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None
        }
        PanelShop.Controls.Add(dashboard)
        dashboard.Dock = DockStyle.Fill
        dashboard.Show()
    End Sub

    Private Sub ShopBtn_Click(sender As Object, e As EventArgs) Handles ShopBtn.Click
        PanelShop.Controls.Clear()
        Dim userShop As New UserShop With {
            .TopLevel = False,
            .FormBorderStyle = FormBorderStyle.None
        }
        PanelShop.Controls.Add(userShop)
        userShop.Dock = DockStyle.Fill
        userShop.Show()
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
    Private Sub PanelShop_Paint(sender As Object, e As PaintEventArgs) Handles PanelShop.Paint

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub UserDash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class