<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdminDash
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Products = New System.Windows.Forms.Button()
        Me.PanelProduct = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Products)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(118, 519)
        Me.Panel1.TabIndex = 0
        '
        'Products
        '
        Me.Products.Location = New System.Drawing.Point(-2, -2)
        Me.Products.Name = "Products"
        Me.Products.Size = New System.Drawing.Size(118, 88)
        Me.Products.TabIndex = 1
        Me.Products.Text = "Products"
        Me.Products.UseVisualStyleBackColor = True
        '
        'PanelProduct
        '
        Me.PanelProduct.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.PanelProduct.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PanelProduct.Location = New System.Drawing.Point(151, 34)
        Me.PanelProduct.Name = "PanelProduct"
        Me.PanelProduct.Size = New System.Drawing.Size(802, 497)
        Me.PanelProduct.TabIndex = 1
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(956, 5)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(34, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Exit"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'AdminDash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GrayText
        Me.ClientSize = New System.Drawing.Size(992, 543)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.PanelProduct)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "AdminDash"
        Me.Text = "AdminDash"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Products As Button
    Friend WithEvents PanelProduct As Panel
    Friend WithEvents Button1 As Button
End Class
