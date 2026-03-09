Imports Npgsql
Imports System.IO
Imports System.Text
Imports System.Net
Module Module1
    Friend CadenaConexion As String = ""
    Friend CRTLServidor As Integer = 0
    Public Function DevolverRuta(ByVal CRTTipo As Integer, Optional ByVal CRTValor As String = "") As String

        DevolverRuta = ""

        Dim Consulta As String = ""
        Consulta = "Select nombre from db_comun.tablaauxiliar where idtipotabla=999 and idactuacion=10000 and codigotablaauxiliar=" & CRTTipo & ";"

        Dim pgconnectionDDV As New NpgsqlConnection()
        pgconnectionDDV = New NpgsqlConnection(CadenaConexion)

        Try
            pgconnectionDDV.Open()
            Dim estado = pgconnectionDDV.State.ToString

        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try

        '*********************************************************************************
        Try

            Dim NpgsqlCommand = New NpgsqlCommand(Consulta, pgconnectionDDV)

            Dim rowsCont = NpgsqlCommand.ExecuteNonQuery
            Dim reader = NpgsqlCommand.ExecuteReader()
            Dim id As Integer = reader.Read

            If Not IsDBNull(reader.Item("nombre")) Then DevolverRuta = reader.Item("nombre").ToString

            pgconnectionDDV.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            pgconnectionDDV.Close()
            DevolverRuta = "0"
            'MsgBox("Error: " & vbCrLf & ex.ToString)
        End Try

        Dim estadoConex = pgconnectionDDV.State.ToString
        If estadoConex = "Open" Then
            pgconnectionDDV.Close()
        End If

    End Function
    Public Function EjecutarAplicacion(ByVal Sruta As String) As Boolean
        Try
            Form1.Cursor = Cursors.WaitCursor
            If My.Computer.FileSystem.FileExists(Sruta) Then
                EjecutarAplicacion = True
                System.Diagnostics.Process.Start(Sruta)
            Else
                EjecutarAplicacion = False
            End If

            Form1.Cursor = Cursors.Default

        Catch ex As Exception
            EjecutarAplicacion = False
        End Try

    End Function
End Module
