Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.ChangeUICues
        Dim a, b, c, d, per As Double
        a = Val(TextBox1.Text)
        b = Val(TextBox2.Text)
        c = Val(TextBox3.Text)
        d = Val(TextBox4.Text)
        per = (a + b + c + d) / 400 * 10
        MessageBox.Show("percentage " & per)
        If per <= 100 And per >= 80 Then
            TextBox5.Text = "grade A"
        ElseIf per < 80 And per >= 60 Then
            TextBox5.Text = "grade B"
        ElseIf per < 60 And per >= 40 Then
            TextBox5.Text = "grade C"
        Else
            TextBox5.Text = "ONLY PASS"
        End If
    End Sub
End Class
