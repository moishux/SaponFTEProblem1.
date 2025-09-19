<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.cboBeverageSelection = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.nudQuantity = New System.Windows.Forms.NumericUpDown()
        Me.Quantity = New System.Windows.Forms.Label()
        Me.lblFinalTotal = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.chkDiscount = New System.Windows.Forms.CheckBox()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(308, 83)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(104, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Place order"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(12, 54)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(165, 22)
        Me.txtCustomerName.TabIndex = 1
        '
        'cboBeverageSelection
        '
        Me.cboBeverageSelection.FormattingEnabled = True
        Me.cboBeverageSelection.Items.AddRange(New Object() {"Espresso: 150 PHP", "Latte: 120 PHP", "Cappuccino: 160 PHP", "Americano: 130 PHP", "Mocha: 170 PHP "})
        Me.cboBeverageSelection.Location = New System.Drawing.Point(12, 109)
        Me.cboBeverageSelection.Name = "cboBeverageSelection"
        Me.cboBeverageSelection.Size = New System.Drawing.Size(165, 24)
        Me.cboBeverageSelection.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(21, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Enter Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 90)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Select Beverage:"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Location = New System.Drawing.Point(12, 176)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(59, 16)
        Me.lblDiscount.TabIndex = 5
        Me.lblDiscount.Text = "Discount"
        '
        'nudQuantity
        '
        Me.nudQuantity.Location = New System.Drawing.Point(308, 55)
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(120, 22)
        Me.nudQuantity.TabIndex = 6
        '
        'Quantity
        '
        Me.Quantity.AutoSize = True
        Me.Quantity.Location = New System.Drawing.Point(305, 35)
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Size = New System.Drawing.Size(55, 16)
        Me.Quantity.TabIndex = 7
        Me.Quantity.Text = "Quantity"
        '
        'lblFinalTotal
        '
        Me.lblFinalTotal.AutoSize = True
        Me.lblFinalTotal.Location = New System.Drawing.Point(305, 109)
        Me.lblFinalTotal.Name = "lblFinalTotal"
        Me.lblFinalTotal.Size = New System.Drawing.Size(70, 16)
        Me.lblFinalTotal.TabIndex = 8
        Me.lblFinalTotal.Text = "Final Total"
        '
        'lblSubtotal
        '
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.Location = New System.Drawing.Point(305, 125)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(56, 16)
        Me.lblSubtotal.TabIndex = 9
        Me.lblSubtotal.Text = "Subtotal"
        '
        'chkDiscount
        '
        Me.chkDiscount.AutoSize = True
        Me.chkDiscount.Location = New System.Drawing.Point(12, 153)
        Me.chkDiscount.Name = "chkDiscount"
        Me.chkDiscount.Size = New System.Drawing.Size(119, 20)
        Me.chkDiscount.TabIndex = 10
        Me.chkDiscount.Text = "Apply Discount"
        Me.chkDiscount.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.chkDiscount)
        Me.Controls.Add(Me.lblSubtotal)
        Me.Controls.Add(Me.lblFinalTotal)
        Me.Controls.Add(Me.Quantity)
        Me.Controls.Add(Me.nudQuantity)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboBeverageSelection)
        Me.Controls.Add(Me.txtCustomerName)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents cboBeverageSelection As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents Quantity As Label
    Friend WithEvents lblFinalTotal As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents chkDiscount As CheckBox
End Class
