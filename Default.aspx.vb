Public Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnConvert_Click(sender As Object, e As EventArgs)
        Dim amount As Decimal

        If Decimal.TryParse(txtAmount.Text, amount) Then
            lblResult.Text = ConvertAmountToWords(amount)
        Else
            lblResult.Text = "Please enter a valid number."
        End If
    End Sub

    Private Function ConvertAmountToWords(amount As Decimal) As String
        Dim dollars As Long = Math.Floor(amount)
        Dim cents As Integer = CInt(Math.Round((amount - dollars) * 100))

        Dim dollarWords As String = ConvertNumberToWords(dollars)

        Return $"{dollarWords} and {cents:D2}/100 dollars"
    End Function

    Private Function ConvertNumberToWords(number As Long) As String
        Dim units() As String = {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                             "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"}
        Dim tens() As String = {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"}
        Dim scales() As String = {"", "Thousand", "Million", "Billion"}

        If number = 0 Then Return "Zero"

        If number < 20 Then
            Return units(number)
        End If

        If number < 100 Then
            Return tens(number \ 10) & If(number Mod 10 > 0, "-" & units(number Mod 10), "")
        End If

        If number < 1000 Then
            Return units(number \ 100) & " hundred" & If(number Mod 100 > 0, " " & ConvertNumberToWords(number Mod 100), "")
        End If

        For i As Integer = 1 To scales.Length - 1
            Dim unitValue As Long = CLng(Math.Pow(1000, i))
            If number < unitValue * 1000 Then
                Dim left As Long = number \ unitValue
                Dim remainder As Long = number Mod unitValue
                Dim words As String = ConvertNumberToWords(left) & " " & scales(i)
                If remainder > 0 Then words &= " " & ConvertNumberToWords(remainder)
                Return words.Trim()
            End If
        Next

        Return ""
    End Function

    'exe3
    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs)
        Dim n As Integer
        If Integer.TryParse(txtNumber.Text, n) Then
            lblSpiral.Text = GenerateSpiral(n)
        Else
            lblSpiral.Text = "Please enter a valid integer."
        End If
    End Sub

    Private Function GenerateSpiral(maxNumber As Integer) As String
        Dim size As Integer = Math.Ceiling(Math.Sqrt(maxNumber + 1))
        If size Mod 2 = 0 Then size += 1

        Dim spiral(size - 1, size - 1) As Integer
        Dim filled(size - 1, size - 1) As Boolean

        Dim x As Integer = size \ 2
        Dim y As Integer = size \ 2

        spiral(y, x) = 0
        filled(y, x) = True

        Dim dx() As Integer = {1, 0, -1, 0}
        Dim dy() As Integer = {0, -1, 0, 1}
        Dim stepSize As Integer = 1
        Dim num As Integer = 1

        While num <= maxNumber
            For direction As Integer = 0 To 3
                Dim steps As Integer = If(direction Mod 2 = 0, stepSize, stepSize)
                For s As Integer = 1 To steps
                    x += dx(direction)
                    y += dy(direction)
                    If x >= 0 And x < size And y >= 0 And y < size And num <= maxNumber Then
                        spiral(y, x) = num
                        filled(y, x) = True
                        num += 1
                    End If
                Next
                If direction = 1 Or direction = 3 Then stepSize += 1
            Next
        End While

        Dim sb As New System.Text.StringBuilder()
        For i As Integer = 0 To size - 1
            For j As Integer = 0 To size - 1
                If filled(i, j) Then
                    sb.Append(spiral(i, j).ToString().PadLeft(3))
                Else
                    sb.Append("   ")
                End If
                sb.Append(" ")
            Next
            sb.AppendLine()
        Next

        Return "<pre>" & sb.ToString() & "</pre>"
    End Function


End Class