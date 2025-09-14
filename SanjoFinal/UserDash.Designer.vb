<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UserDash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserDash))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ShopBtn = New System.Windows.Forms.Button()
        Me.DashBtn = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PanelShop = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.SlateGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(8, 7)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1256, 52)
        Me.Panel1.TabIndex = 3
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(1148, 9)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(53, 23)
        Me.Button2.TabIndex = 4
        Me.Button2.Text = "Log out"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackgroundImage = CType(resources.GetObject("Panel3.BackgroundImage"), System.Drawing.Image)
        Me.Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel3.Location = New System.Drawing.Point(15, 6)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(34, 35)
        Me.Panel3.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Rockwell", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(74, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(218, 21)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Sanjo Hardware System"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1207, 9)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(32, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Exit"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.SlateGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.ShopBtn)
        Me.Panel2.Controls.Add(Me.DashBtn)
        Me.Panel2.Location = New System.Drawing.Point(12, 67)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(69, 605)
        Me.Panel2.TabIndex = 4
        '
        'ShopBtn
        '
        Me.ShopBtn.BackColor = System.Drawing.Color.SlateGray
        Me.ShopBtn.FlatAppearance.BorderSize = 0
        Me.ShopBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ShopBtn.Image = CType(resources.GetObject("ShopBtn.Image"), System.Drawing.Image)
        Me.ShopBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.ShopBtn.Location = New System.Drawing.Point(9, 95)
        Me.ShopBtn.Name = "ShopBtn"
        Me.ShopBtn.Size = New System.Drawing.Size(48, 55)
        Me.ShopBtn.TabIndex = 1
        Me.ShopBtn.Text = "Shop"
        Me.ShopBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ShopBtn.UseVisualStyleBackColor = False
        '
        'DashBtn
        '
        Me.DashBtn.BackColor = System.Drawing.Color.SlateGray
        Me.DashBtn.FlatAppearance.BorderSize = 0
        Me.DashBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DashBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 5.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DashBtn.Image = CType(resources.GetObject("DashBtn.Image"), System.Drawing.Image)
        Me.DashBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.DashBtn.Location = New System.Drawing.Point(9, 17)
        Me.DashBtn.Name = "DashBtn"
        Me.DashBtn.Size = New System.Drawing.Size(48, 52)
        Me.DashBtn.TabIndex = 0
        Me.DashBtn.Text = "Dashboard"
        Me.DashBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.DashBtn.UseVisualStyleBackColor = False
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.SystemColors.GrayText
        Me.Panel4.Controls.Add(Me.PanelShop)
        Me.Panel4.Controls.Add(Me.GroupBox1)
        Me.Panel4.Location = New System.Drawing.Point(88, 67)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1176, 605)
        Me.Panel4.TabIndex = 5
        '
        'PanelShop
        '
        Me.PanelShop.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.PanelShop.Location = New System.Drawing.Point(14, 19)
        Me.PanelShop.Name = "PanelShop"
        Me.PanelShop.Size = New System.Drawing.Size(1131, 571)
        Me.PanelShop.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.GroupBox1.Location = New System.Drawing.Point(14, 19)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(829, 571)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'UserDash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1274, 681)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "UserDash"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "UserDash"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PanelShop As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DashBtn As Button
    Friend WithEvents ShopBtn As Button
End Class
