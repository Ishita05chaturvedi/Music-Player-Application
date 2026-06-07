<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ALogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TB1 = New System.Windows.Forms.TextBox()
        Me.TB2 = New System.Windows.Forms.TextBox()
        Me.B1 = New System.Windows.Forms.Button()
        Me.B2 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Lucida Calligraphy", 24.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Navy
        Me.Label1.Location = New System.Drawing.Point(305, 96)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(146, 52)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Login"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.PeachPuff
        Me.Label2.Font = New System.Drawing.Font("Modern No. 20", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(215, 215)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(155, 34)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Admin Id"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.PeachPuff
        Me.Label3.Font = New System.Drawing.Font("Modern No. 20", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(215, 327)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(149, 34)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Password"
        '
        'TB1
        '
        Me.TB1.BackColor = System.Drawing.Color.Thistle
        Me.TB1.Font = New System.Drawing.Font("Palatino Linotype", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB1.Location = New System.Drawing.Point(476, 210)
        Me.TB1.Name = "TB1"
        Me.TB1.Size = New System.Drawing.Size(158, 34)
        Me.TB1.TabIndex = 3
        '
        'TB2
        '
        Me.TB2.BackColor = System.Drawing.Color.Thistle
        Me.TB2.Font = New System.Drawing.Font("Palatino Linotype", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB2.Location = New System.Drawing.Point(476, 324)
        Me.TB2.Name = "TB2"
        Me.TB2.Size = New System.Drawing.Size(158, 34)
        Me.TB2.TabIndex = 4
        '
        'B1
        '
        Me.B1.BackColor = System.Drawing.Color.Pink
        Me.B1.Font = New System.Drawing.Font("Times New Roman", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.B1.ForeColor = System.Drawing.Color.DarkCyan
        Me.B1.Location = New System.Drawing.Point(357, 426)
        Me.B1.Name = "B1"
        Me.B1.Size = New System.Drawing.Size(127, 49)
        Me.B1.TabIndex = 5
        Me.B1.Text = "LOGIN"
        Me.B1.UseVisualStyleBackColor = False
        '
        'B2
        '
        Me.B2.BackColor = System.Drawing.Color.LightPink
        Me.B2.Font = New System.Drawing.Font("Lucida Fax", 10.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.B2.ForeColor = System.Drawing.Color.DarkViolet
        Me.B2.Location = New System.Drawing.Point(685, 524)
        Me.B2.Name = "B2"
        Me.B2.Size = New System.Drawing.Size(95, 40)
        Me.B2.TabIndex = 6
        Me.B2.Text = "Back"
        Me.B2.UseVisualStyleBackColor = False
        '
        'ALogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.MusicProjectt.My.Resources.Resources.OIG3__2_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(834, 576)
        Me.Controls.Add(Me.B2)
        Me.Controls.Add(Me.B1)
        Me.Controls.Add(Me.TB2)
        Me.Controls.Add(Me.TB1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "ALogin"
        Me.Text = "ALogin"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TB1 As TextBox
    Friend WithEvents TB2 As TextBox
    Friend WithEvents B1 As Button
    Friend WithEvents B2 As Button
End Class
