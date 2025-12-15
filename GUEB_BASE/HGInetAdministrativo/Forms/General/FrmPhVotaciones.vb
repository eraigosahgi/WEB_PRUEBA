Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraReports.UI
Imports System.Threading
Imports System.IO

Public Class FrmPhVotaciones
    'Public FuncionesForms As New Cl_FuncionesForms(Me)
    'Dim cmd As New Cl_EjecutarSQL
    'Dim cmdAsistentes As New Cl_EjecutarSQL
    'Dim Pid As Integer
    'Dim PTipo As Byte
    Public CmdVotaciones As New Cl_EjecutarSQL
    'Public CmdSugerida As New Cl_EjecutarSQL


    'Public Reporte As XtraReport

    'Public SeparaDoc As Boolean
    'Public IntFormato As Integer
    'Public FormatoCargado As Boolean = False
    'Public trd As Thread
    'Public IntTipoFormato As Integer
    Dim BolSoloLectura As Boolean = False







    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)

        Me.DatFecha.EditValue = Now.Date






    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

















    Public Sub LeerAsamblea()
        Dim VActivar As Boolean = True
        Try
            'Cl_VariablesGlobales.TerceroActual = DatFecha.EditValue
            TblVotacion.CampoClave1 = DatFecha.EditValue
            If ValidaAsamblea(DatFecha.EditValue) Then
                MostrarDatos(DatFecha.EditValue)




            Else

                Cl_FuncionesForms.MensajeCritico("Asamblea no generada")

                'MostrarPago(PTransaccion, PDocumento, PFoco)
                'LimpiarDatos()


            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub LeerVotaciones()


        'MostrarAsistentes()
        'MostrarAusentes()



        DgrVotaciones.SoloLectura = BolSoloLectura
        Dim StrSql As String
        Dim StrCondicion As String = ""
        Try

            StrSql = "SELECT DatFecha as Fecha" & vbCrLf
            StrSql += ",IntIdVotacion as Votacion" & vbCrLf
            StrSql += ",StrInmueble as Inmueble" & vbCrLf
            StrSql += ",StrRespuesta as Respuesta" & vbCrLf
            StrSql += "From TblVotacionesDetalle" & vbCrLf
            StrSql += "Where DatFecha = '" & DatFecha.EditValue & "'" & vbCrLf
            StrSql += "And IntIdVotacion = " & TblVotacion.TxtClave.Text & vbCrLf
            'StrSql += "Order By IntIdVotacion" & vbCrLf


            DgrVotaciones.DataSource = CmdVotaciones.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            CmdVotaciones.ds.Tables("TB1").Columns("Fecha").DefaultValue = DatFecha.EditValue
            CmdVotaciones.ds.Tables("TB1").Columns("Votacion").DefaultValue = TblVotacion.TxtClave.Text



            With DgrVotaciones.GridView1
                '.BestFitColumns()
                '.OptionsView.ShowFooter = True
                .Columns("Fecha").Visible = False
                .Columns("Votacion").Visible = False
                .Columns("Inmueble").Tag = "TblLocales"

                DgrVotaciones.Formatogrid(False)
                .BestFitColumns()
                DgrVotaciones.AltoAnchoGrid(580, 580, 15)

                .MoveLast()

                'DgrVotaciones.PonerTotalGrid("Votos", 1)
            End With

        Catch ex As Exception

        End Try

    End Sub

    Private Sub MostrarDatos(ByVal PFecha As Date)
        TxtAsamblea.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "StrDescripcion")
        If Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatCierre") > Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatApertura") Then
        Else

        End If












        'TxtVotaciones.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntVotaciones")
        'pQueryReq = Val(LarrRegistro(3))
        'LblTiempo.Visible = True
    End Sub


    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
        LeerAsamblea()
        TblVotacion.TxtClave.Text = String.Empty
        Cl_VariablesGlobales.GStrCampoClave1 = DatFecha.EditValue
    End Sub
  
    Public Shared Function ValidaAsamblea(ByVal PFecha As Date) As Boolean
        Dim Strsql As String
        Dim Registros As Integer

        Strsql = "select Count(*)" & vbCrLf
        Strsql += "from TblAsambleas" & vbCrLf
        Strsql += "where DatIdFecha = '" & PFecha & "'" & vbCrLf


        Try
            Registros = Cl_VariablesGlobales.RetornaSql(Strsql)
            If Registros > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function










    
    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrVotaciones.Guardar
        CmdVotaciones.GrabarGrid()

    End Sub


    Private Sub TblVotacion_TeclaEnter(Sender As Object) Handles TblVotacion.TeclaEnter

        LeerVotaciones()

    End Sub

    
    Private Sub TblVotacion_Load(sender As Object, e As EventArgs) Handles TblVotacion.Load

    End Sub

    Private Sub DgrVotaciones_ValidatingEditor(sender As Object, e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrVotaciones.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            Respuesta = 0
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            With DgrVotaciones


                PintColumna = .GridView1.FocusedColumn.AbsoluteIndex
                Campo = LCase(.GridView1.Columns(PintColumna).FieldName)
                ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
                If Respuesta = 1 Then
                    With .GridView1
                        .SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                    End With
                End If
                If Respuesta = 2 Then
                    e.ErrorText = Mensaje
                    e.Valid = False
                End If
                .ActualizoColumna = True
            End With
        Catch ex As Exception

            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
        Dim Inmueble As String = ""
        Dim Valida As Boolean





        Valida = False
        'PValid = True
        Try

            With DgrVotaciones



                Try
                    Inmueble = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "Inmueble")
                Catch ex As Exception

                End Try

                Select Case LCase(PstrCampo)
                    Case "inmueble"
                        If PValid Then
                            Respuesta = 0
                            If PValor.Length > 0 Then
                                Inmueble = PValor
                            Else
                                PValor = Inmueble
                            End If
                            If PValor.Length = 0 Then
                                PValor = PValor
                            End If

                            If Cl_FuncionesBD.ValidaAsambleaAsistencia(DatFecha.EditValue, Inmueble) = False Then
                                Respuesta = 2
                                PMensaje = "Inmueble no Registrado en asamblea"

                            End If

                            If PValid Then


                            End If
                        End If









                End Select

                If Len(Inmueble) = 0 Then
                    .GridView1.FocusedColumn = .GridView1.Columns("inmueble")
                    Valida = False
                    Return Valida
                    Exit Function

                End If

                If PactivarError Then
                    Select Case Respuesta
                        Case 1
                            .GridView1.SetColumnError(.GridView1.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                        Case 2
                            .GridView1.SetColumnError(.GridView1.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                    End Select


                End If
                If PValid = False Then

                    Valida = False

                End If
            End With

            Return Valida
        Catch ex As Exception
            Return False
        End Try

    End Function
    
End Class