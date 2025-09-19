Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'the button 
        Dim subtotal As Double = 0
        Dim discountAmount As Decimal = 0
        Dim finalTotal As Decimal = 0

        'input validation for beverage selection
        If cboBeverageSelection.SelectedIndex = -1 Then
            MessageBox.Show("Please select a beverage. ", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error)
            Return
        End If
        If nudQuantity.Value <= 0 Then
            MessageBox.Show("Input is not valid, Please try again,", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        'seleciton of beverage calculation
        Dim price As Decimal
        Select Case cboBeverageSelection.SelectedItem.ToString()
            Case "Espresso: 150 PHP"
                price = 150
            Case "Latte: 120 PHP"
                price = 120
            Case "Cappuccino: 160 PHP"
                price = 160
            Case "Americano: 130 PHP"
                price = 130
            Case "Mocha: 170 PHP"
                price = 170
        End Select

        subtotal = price * nudQuantity.Value
        If chkDiscount.Checked Then
            discountAmount = subtotal * 0.1
            finalTotal = subtotal - discountAmount
        Else
            finalTotal = subtotal

        End If
        'displaying result
        lblSubtotal.Text = String.Format(subtotal)
        lblDiscount.Text = String.Format(discountAmount)
        lblFinalTotal.Text = String.Format(finalTotal)

        Dim costumerName As String = If(String.IsNullOrWhiteSpace(txtCustomerName.Text), "Customer", txtCustomerName.Text)
        Dim confirmMessage As String = $"Order for {txtCustomerName} submitted. Total: P{lblFinalTotal:N2}"
        MessageBox.Show(confirmMessage, "Order Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


End Class
