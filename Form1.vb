Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        CadenaConexion = "Server=pgpre.gobiernodecanarias.net;Port=7001;Database=icv_stevi;User Id=stevi-ldap;Password=KTrn9dewp;ApplicationName='LanzadorAppICV-" & UCase(Environment.UserName) & "'"

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        End
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(1)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(2)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(3)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(4)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(5)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(6)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(7)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(8)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(9)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(10)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F10 Then
            If Me.Height = 368 Then
                Me.Height = 227
                Me.Focus()
            Else
                Me.Height = 368
                Me.Focus()
            End If
        End If
    End Sub

    Private Sub TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox2.KeyPress
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        Select Case KeyAscii
            Case 13
                If Me.TextBox2.Text = "icv@2023" Then
                    Me.GroupBox1.Enabled = True
                Else
                    Me.GroupBox1.Enabled = False
                End If
        End Select
    End Sub
End Class
