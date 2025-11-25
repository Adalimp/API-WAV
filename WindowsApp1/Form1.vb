Option Explicit On
Imports System.Runtime.CompilerServices

Public Class Form1



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnReproducir_Click(sender As Object, e As EventArgs) Handles btnReproducir.Click
        Try
            Dim ret
            Dim repetir As Integer
            If CheckBox1.Checked = True Then
                repetir = 1
            Else
                repetir = 0
            End If
            ret = sndPlaySound("c:\eb.wav", 1 Or (repetir * SND_LOOP))
            If ret = 0 Then
                MsgBox("No se puede reproducir el archivo")
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDetener_Click(sender As Object, e As EventArgs) Handles btnDetener.Click
        sndStopSound(0, 0)
    End Sub
End Class
