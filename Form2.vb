Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        '***** PRE *******
        'CadenaConexion = "Server=pgpre.gobiernodecanarias.net;Port=7001;Database=icv_stevi;User Id=stevi-ldap;Password=Limon2024!;ApplicationName='LanzadorAppICV-" & UCase(Environment.UserName) & "'"
        '****** EXP *******
        'CadenaConexion = "Server=pgprogis.gobiernodecanarias.net;Port=7013;Database=icv_stevi;User Id=stevi-ldap;Password=gPfk6_KPGNXfkywm_q4nYn;ApplicationName='LanzadorAppICV-" & UCase(Environment.UserName) & "'"
        CadenaConexion = "Server=10.141.41.70;Port=5432;Database=icv_repo;User Id=stevi-ldap;Password=stv_ldp_2025;ApplicationName='AplicacionesICV'"
        Width = 708
        Height = 451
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
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(13)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F10 Then
            If Me.Height = 625 Then
                Me.Height = 451
                Me.GroupBox1.Enabled = False
                Me.TextBox2.Text = ""
                Me.Focus()
            Else
                Me.Height = 625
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

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(11)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button6_Click_1(sender As Object, e As EventArgs) Handles Button6.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(12)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Dim Ruta As String = "" 'ADQUISICION DE VIVIENDA 2023
        Ruta = DevolverRuta(14)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Dim Ruta As String = "" 'TOBY
        Ruta = DevolverRuta(15)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Dim Ruta As String = "" 'stevi seflogic iban
        Ruta = DevolverRuta(16)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Dim Ruta As String = "" 'generador de listados
        Ruta = DevolverRuta(17)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        Dim Ruta As String = ""
        Ruta = DevolverRuta(18)
        If Ruta <> "0" Then
            If EjecutarAplicacion(Ruta) = True Then
                'End
            End If
        End If
    End Sub
End Class
