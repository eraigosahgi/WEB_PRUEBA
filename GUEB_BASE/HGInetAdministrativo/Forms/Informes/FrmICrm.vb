Imports FworkHgi
Imports System.Threading
Public Class FrmICrm
    Private CtrlForma As Ctrl_ICrm
    Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ICrm(Me)
        Cl_Versiones.PermisosInforme("10431", Informe)
        GrupoReporte.frm = Me



    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Informe.frm = Me
        Informe.CboInforme.Focus()

    End Sub




    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        MostrarColumna1(False, 0)
        MostrarFiltro1(False, 0)
        MostrarTexto1(False, 0)
        MostrarColumna2(False, 0)
        MostrarColumna3(False, 0)
        MostrarColumna4(False, 0)
        MostrarTblFiltro1(False, 0)
        MostrarTblFiltro2(False, 0)
        ' Valida los permisos del informe seleccionado.
        ValidaPermisos()

        'GrupoReporte.VItems1 = 7
        Select Case Informe.CboInforme.Text
            Case "Agenda"

                MostrarFiltro1(True, 1)
            Case "Casos"
                MostrarColumna1(True, 2)
                '          GrupoReporte.VItems1 = 6
            Case "Casos validacion"
                MostrarColumna1(True, 3)
                MostrarColumna2(True, 0)
            Case "Cumplimiento Fechas"
                MostrarColumna1(True, 4)
                MostrarColumna2(True, 1)
                MostrarColumna3(True, 0)
                MostrarColumna4(True, 0)

            Case "Tiempos"
                MostrarColumna1(True, 5)


            Case "Oportunidades"
                MostrarColumna1(True, 1)

            Case "Contratos"
                MostrarColumna1(True, 0)
                MostrarFiltro1(True, 0)
            Case "Gestion Op"
                'MostrarColumna1(True, 1)
            Case Else
                Cl_FuncionesForms.NoInforme()
        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Try


            Informe.Titulo.Text = Pinforme
            Select Case Pinforme
                Case "Agenda"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Usuario"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Cita"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                    End If
                Case "Casos"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Fecha"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Caso"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = "Inicio"
                    End If
                Case "Casos validacion"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Fecha"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Caso"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = "Inicio"
                        CboColumna2.Text = "Todos"

                    End If

                Case "Cumplimiento Fechas"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Fecha"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Caso"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = Cl_VariablesGlobales.CrmDesFecha1
                        CboColumna2.Text = "Referencia1"
                        CboColumna3.Text = "Inicio"
                        CboColumna4.Text = "Todos"
                    End If
                Case "Gestion Op"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Usuario"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Oportunidad"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = "Inicio"
                    End If
                Case "Oportunidades"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Usuario"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Oportunidad"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = "Inicio"
                    End If

                Case "Contratos"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Referencia"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        Grupo.AGrupoRep(2).Campo = "Tercero"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        Grupo.AGrupoRep(2).OrdenC = "Codigo"
                        CboColumna1.Text = "Vigentes"
                    End If

                Case "Tiempos"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Caso"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(1).OrdenC = "Codigo"
                        CboColumna1.Text = "Estado"


                    End If
                Case Else
                    Cl_FuncionesForms.NoInforme()

            End Select
        Catch ex As Exception

        End Try

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")
        Select Case Me.Informe.CboInforme.Text
            Case "Agenda"
                Select Case Pnivel.CboNivel.Text
                    Case "Area"
                        Pnivel.Combo.Tabla = "TblAreas"
                        Pnivel.Combo.LblNombre.Text = "TblAreas.StrIdArea"
                    Case "Actividad"
                        Pnivel.Combo.Tabla = "TblActividades"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.StrActividad"
                    Case "Clasificacion"
                        Pnivel.Combo.Tabla = "TblAgendaEstados"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.IntClasificacion"
                        Pnivel.Combo.CampoClave1 = 1
                    Case "Cita"
                        Pnivel.Combo.Tabla = "TblCitas"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.IdCita"
                    Case "Dependencia"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        Pnivel.Combo.LblNombre.Text = "Tblcitas.StrVinculado"

                    Case "Estado"
                        Pnivel.Combo.Tabla = "TblAgendaEstados"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.IntEstado"
                        Pnivel.Combo.CampoClave1 = 2
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblCitas.DatInicio"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.StrTercero"

                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.StrUsuario"

                    Case "Oportunidad"
                        Pnivel.Combo.Tabla = "TblOportunidades"
                        Pnivel.Combo.LblNombre.Text = "TblCitas.Oportunidad"

                        'Pnivel.Combo.CboDatos.Visible = False
                    Case Cl_VariablesGlobales.CRMParametro3
                        Pnivel.Combo.Tabla = "TblCrmParametro3"
                        Pnivel.Combo.LblNombre.Text = "TblCrmParametro3.StrIdParametro"

                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Casos", "Casos validacion", "Cumplimiento Fechas", "Tiempos"
                Pnivel.CboOrdenC.Properties.Items.Add("Fecha")
                Pnivel.CboOrdenC.Properties.Items.Add("Respuesta")
                Pnivel.CboOrdenC.Properties.Items.Add("Cierre")
                Pnivel.CboOrdenC.Properties.Items.Add("TRespuesta")
                Pnivel.CboOrdenC.Properties.Items.Add("TRC")
                Pnivel.CboOrdenC.Properties.Items.Add("TCierre")
                Select Case Pnivel.CboNivel.Text
                    Case "Area"
                        Pnivel.Combo.Tabla = "TblAreas"
                        Pnivel.Combo.LblNombre.Text = "TblAreas.StrIdArea"
                    Case "Actividad"
                        Pnivel.Combo.Tabla = "TblActividades"
                        Pnivel.Combo.LblNombre.Text = "TblActividades.StrIdActividad"
                    Case "Caso", "CasoDet"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEventos.IntIdEvento"
                        Pnivel.Combo.CboDatos.Visible = False


                    Case "Causa"
                        Pnivel.Combo.Tabla = "TblCausas"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrCausa"
                    Case "Diagnostico"
                        Pnivel.Combo.Tabla = "TblDiagnosticos"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrDiagnostico"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEventos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Estado"
                        Pnivel.Combo.Tabla = "TblEstado"
                        Pnivel.Combo.LblNombre.Text = "TblEstado.IntIdEstado"
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEventos.DatFecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Mes"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Month(TblEventos.DatFecha)"
                    Case "Nivel"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEventos.IntNivel"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "NivelD"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDetalleEventos.IntNivel"
                        Pnivel.Combo.CboDatos.Visible = False


                    Case Cl_VariablesGlobales.CRMParametro4
                        Pnivel.Combo.Tabla = "TblCrmParametro4"
                        Pnivel.Combo.LblNombre.Text = "TblCrmParametro4.StrIdParametro"

                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrTercero"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTiposEvento"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrTipoEvento"

                    Case "Tipo Inicial"
                        Pnivel.Combo.Tabla = "TblTiposEvento"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrTipoEventoI"

                    Case "TipoD"
                        Pnivel.Combo.Tabla = "TblTiposEvento"
                        Pnivel.Combo.LblNombre.Text = "TblDetalleEventos.StrTipoEvento"
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.IntTransaccion"

                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrAtendio"
                    Case "UsuarioAsignado"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrUsuarioAsignado"
                    Case "UsuarioEmail"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblDetalleEventos.StrUsuarioEmail"
                    Case "Version"
                        Pnivel.Combo.Tabla = "TblVersiones"
                        Pnivel.Combo.LblNombre.Text = "TblEventos.StrVersion"



                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()

                End Select
            Case "Oportunidades"
                Select Case Pnivel.CboNivel.Text
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Usuario"
                    Case "Estado"
                        Pnivel.Combo.Tabla = "TblEstado"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Estado"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Vendedor"
                    Case "Proveedor"
                        Pnivel.Combo.Tabla = "TblCompetidores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.PrActual"
                    Case "Competidor"
                        Pnivel.Combo.Tabla = "TblCompetidores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.PrCompetidor"
                    Case "Fuente"
                        Pnivel.Combo.Tabla = "TblFuentes"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Fuente"
                    Case "Resultado"
                        Pnivel.Combo.Tabla = "TblResultados"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Resultado"
                    Case "Causa"
                        Pnivel.Combo.Tabla = "TblCausas"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Causa"
                    Case "Oportunidad"
                        Pnivel.Combo.Tabla = "TblOportunidades"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.IdOportunidad"
                    Case "Cargo"
                        Pnivel.Combo.Tabla = "TblCargos"
                        Pnivel.Combo.LblNombre.Text = "TblCargos.StridCargo"
                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro2
                        Pnivel.Combo.Tabla = "TblTerParametro2"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = ""
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Contratos"
                Pnivel.CboOrdenC.Properties.Items.Add("FechaF")
                Pnivel.CboOrdenC.Properties.Items.Add("FechaF")
                Select Case Pnivel.CboNivel.Text
                    Case "FechaI"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.DatFechaI"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
                    Case "Renovacion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblReferenciasTercero.IntRenovacion"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "TipoTercero"

                        Pnivel.Combo.Tabla = "TblTiposTercero"
                        Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Gestion Op"
                Select Case Pnivel.CboNivel.Text
                    Case "Fecha Inicio"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Fecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Usuario"
                    Case "Estado"
                        Pnivel.Combo.Tabla = "TblEstado"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Estado"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Vendedor"
                    Case "Proveedor"
                        Pnivel.Combo.Tabla = "TblCompetidores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.PrActual"
                    Case "Competidor"
                        Pnivel.Combo.Tabla = "TblCompetidores"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.PrCompetidor"
                    Case "Fuente"
                        Pnivel.Combo.Tabla = "TblFuentes"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Fuente"
                    Case "Resultado"
                        Pnivel.Combo.Tabla = "TblResultados"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Resultado"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
                    Case "Causa"
                        Pnivel.Combo.Tabla = "TblCausas"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.Causa"
                    Case "Oportunidad"
                        Pnivel.Combo.Tabla = "TblOportunidades"
                        Pnivel.Combo.LblNombre.Text = "TblOportunidades.IdOportunidad"
                    Case "Cargo"
                        Pnivel.Combo.Tabla = "TblCargos"
                        Pnivel.Combo.LblNombre.Text = "TblCargos.StridCargo"
                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro2
                        Pnivel.Combo.Tabla = "TblTerParametro2"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"
                    Case Cl_VariablesGlobales.CRMParametro1
                        Pnivel.Combo.Tabla = "TblCrmParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblCrmParametro1.StrIdParametro"
                    Case Cl_VariablesGlobales.CRMParametro2
                        Pnivel.Combo.Tabla = "TblCrmParametro2"
                        Pnivel.Combo.LblNombre.Text = "TblCrmParametro2.StrIdParametro"
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = ""
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case Else

                Cl_FuncionesForms.NoInforme()

        End Select
    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            .Visible = False
            Select Case PTipo
                Case 0
                    .Text = "Valida Casos"
                Case 1
                    .Text = "Cartera Vencida"
            End Select
            .Visible = Pmostrar
        End With
    End Sub

    Private Sub MostrarColumna1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With CboColumna1
            .Visible = False
            .Properties.Items.Clear()
            Select Case PTipo
                Case 0
                    .Properties.Items.Add("Vigentes")
                    .Properties.Items.Add("Inician")
                    .Properties.Items.Add("Vencen")
                Case 1
                    .Properties.Items.Add("Inicio")
                    .Properties.Items.Add("Control")
                    .Properties.Items.Add("Cierre")
                Case 2
                    .Properties.Items.Add("Inicio")
                    .Properties.Items.Add("Cierre Proyectado")
                    .Properties.Items.Add("Fecha2")
                    .Properties.Items.Add("Cierre")
                    .Properties.Items.Add("Ninguna")
                Case 3
                    .Properties.Items.Add("Inicio")
                    .Properties.Items.Add("Cierre Proyectado")
                    .Properties.Items.Add("Fecha2")

                Case 4
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha1)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha2)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha3)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha4)
                Case 5
                    .Properties.Items.Add("Estado")
                    .Properties.Items.Add("Actividad")

            End Select
            .Visible = Pmostrar
            LblColumna1.Visible = Pmostrar
        End With
    End Sub
    Private Sub MostrarColumna2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With CboColumna2
            .Visible = False
            .Properties.Items.Clear()
            Select Case PTipo
                Case 0
                    .Properties.Items.Add("Cumplio")
                    .Properties.Items.Add("No Cumplio")
                    .Properties.Items.Add("Todos")
                    LblColumna2.Text = "Cumplio"
                Case 1
                    .Properties.Items.Add("Referencia1")
                    .Properties.Items.Add("Referencia2")
                    .Properties.Items.Add("Ninguna")
                    LblColumna2.Text = "Dias"
                Case Else
            End Select
            .Visible = Pmostrar
            LblColumna2.Visible = Pmostrar
        End With
    End Sub

    Private Sub MostrarColumna3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With CboColumna3
            .Visible = False
            .Properties.Items.Clear()
            Select Case PTipo
                Case 0
                    .Properties.Items.Add("Inicio")
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha1)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha2)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha3)
                    .Properties.Items.Add(Cl_VariablesGlobales.CrmDesFecha4)

                Case Else
            End Select
            .Visible = Pmostrar
            LblColumna3.Visible = Pmostrar
        End With
    End Sub

    Private Sub MostrarColumna4(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With CboColumna4
            .Visible = False
            .Properties.Items.Clear()
            Select Case PTipo
                Case 0
                    .Properties.Items.Add("Cumplio")
                    .Properties.Items.Add("No Cumplio")
                    .Properties.Items.Add("Todos")
                    LblColumna4.Text = "Cumplio"

                Case Else
            End Select
            .Visible = Pmostrar
            LblColumna4.Visible = Pmostrar
        End With
    End Sub
    Private Sub MostrarTexto1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo
            Case 0
                LblTexto1.Text = "Dias"
                MostrarTblFiltro1(Pmostrar, PTipo)
            Case Else
        End Select
        LblTexto1.Visible = Pmostrar
        TxtTexto1.Visible = Pmostrar

    End Sub

    Private Sub MostrarTblFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo
            Case 0
                TblFiltro1.Tabla = "TblTiposEvento"
                TblFiltro1.titulo = "Tipo"
            Case 1
                TblFiltro1.Tabla = "TblEstado"
                TblFiltro1.titulo = "Estado"
            Case 2
                TblFiltro1.Tabla = "TblActividades"
                TblFiltro1.titulo = "Actividades"
        End Select
        TblFiltro1.Visible = Pmostrar
        TblFiltro1.TxtClave.Text = "*"
    End Sub

    Private Sub MostrarTblFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo
            Case 0
            Case 1
                TblFiltro2.Tabla = "TblEstado"
                TblFiltro2.titulo = "Estado"
            Case 2
                TblFiltro2.Tabla = "TblActividades"
                TblFiltro2.titulo = "Actividades"
        End Select
        TblFiltro2.Visible = Pmostrar
        TblFiltro2.TxtClave.Text = "*"
    End Sub

    Private Sub ChkFiltro1_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFiltro1.CheckedChanged
        MostrarTexto1(False, 0)
        Select Case Informe.CboInforme.Text
            Case "Agenda"

            Case "Casos", "Casos validacion"
            Case "Oportunidades"

            Case "Contratos"
                MostrarTexto1(ChkFiltro1.Checked, 0)

            Case Else

                Cl_FuncionesForms.NoCampo()
        End Select
    End Sub
    ''' <summary>
    ''' Valida los permisos del informe seleccionado.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Agenda"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104311")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104311")
                    HabilitaCampos()
                End If
            Case "Casos"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104312")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104312")
                    HabilitaCampos()
                End If
            Case "Oportunidades"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104313")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104313")
                    HabilitaCampos()
                End If
            Case "Contratos"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104314")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104314")
                    HabilitaCampos()
                End If
            Case "Gestion Op"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104315")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104315")
                    HabilitaCampos()
                End If
            Case "Casos validacion"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104316")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104316")
                    HabilitaCampos()
                End If
            Case "Cumplimiento Fechas"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104317")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104317")
                    HabilitaCampos()
                End If
            Case "Tiempos"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104318")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104318")
                    HabilitaCampos()
                End If
            Case Else

        End Select

    End Sub
    ''' <summary>
    ''' Habilita los campos del formulario segun los permisos.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub HabilitaCampos()

        If CBool(Permisos.Editar.Tag) = False Then
            GrupoReporte.Enabled = False
            GroupBox1.Enabled = False
        Else
            GrupoReporte.Enabled = True
            GroupBox1.Enabled = True
        End If
        If CBool(Permisos.Consultar.Tag) = False Then
            Intervalo.Enabled = False
        Else
            Intervalo.Enabled = True
        End If
    End Sub

    Private Sub CboColumna1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboColumna1.SelectedIndexChanged
        Select Case Informe.CboInforme.Text
            Case "Tiempos"
                Select Case CboColumna1.SelectedIndex
                    Case 0
                        MostrarTblFiltro1(True, 1)
                        MostrarTblFiltro2(True, 1)
                    Case 1
                        MostrarTblFiltro1(True, 2)
                        MostrarTblFiltro2(True, 2)
                End Select


        End Select
    End Sub
End Class