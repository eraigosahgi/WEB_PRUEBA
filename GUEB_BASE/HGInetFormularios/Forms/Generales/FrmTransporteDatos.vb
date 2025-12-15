Imports FworkHgi
Imports System.Array
Imports System.IO
Imports vb = Microsoft.VisualBasic

Public Class FrmTransporteDatos
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Datos As String
    Dim Remoto As String
    Public Permisos As CL_Permisos = New CL_Permisos()


    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Strsql As String

        Datos = "[" & Cl_VariablesGlobales.ServidorSQL & "].[" & Cl_VariablesGlobales.BaseDatosSql & "].Dbo."
        Remoto = "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "].[" & Cl_FuncionesBD.GetEmpresaCampoString("StrBdRemota") & "].Dbo."

        Strsql = "sp_addlinkedserver " & "[" & Cl_VariablesGlobales.ServidorSQL & "]"
        Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)
        Strsql = "sp_addlinkedserver " & "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "]"
        Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)
        Intervalo.OptIntervalo.EditValue = "Rango"

        Intervalo.FechaI.EditValue = Now.Date
        Intervalo.FechaF.EditValue = Now.Date

        'se valida si el aplicativo es el administrativo
        If Cl_VariablesGlobales.IdAplicativo = 1 Then
            'se valida si activa el boton de enviar esta activo para el usuario
            Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "106331")
            If CBool(Permisos.Consultar.Tag) = True Then
                CmdEnviar.Enabled = True
            Else
                CmdEnviar.Enabled = False
            End If

            'se valida si activa el boton de recibir esta activo para el usuario
            Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "106332")
            If CBool(Permisos.Consultar.Tag) = True Then
                CmdRecibir.Enabled = True
            Else
                CmdRecibir.Enabled = False
            End If

        End If


        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Private Sub EnviarTabla(ByVal PTabla As String, ByVal PClave As String)
        Dim StrSql As String
        Cl_VariablesGlobales.BarraProgresoMensaje2 = "Enviando " & PTabla
        StrSql = " Insert into " & Remoto & PTabla & vbCrLf
        StrSql += "SELECT *" & vbCrLf
        StrSql += "From " & Datos & PTabla & " as Datos" & vbCrLf
        StrSql += "Where Datos." & PClave & " not in(Select " & PClave & " From " & Remoto & PTabla & ")"
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub


    ''' <summary>
    ''' Información de la base de datos
    ''' </summary>
    ''' <param name="PElimina">Eliminar</param>
    ''' <param name="PActualiza">Actualizar</param>
    ''' <param name="POpcion">Opción de información 1=Enviar; 2=Recibir</param>
    ''' <remarks></remarks>
    Private Sub EnviarDatos(ByVal PElimina As Boolean, ByVal PActualiza As Boolean, POpcion As Integer)
        Dim StrCondicion As String = ""
        Dim StrCondicionDet As String = ""
        Try

            If ChkTransacciones.Checked Then


                EnviaMaestro("TblTransacciones", "", PElimina, PActualiza, POpcion)

            End If
            If ChkTerceros.Checked Then
                'Maestros
                EnviaMaestro("TblBarrios", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblCCosto", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblZonas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblCiudades", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblSectores", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblSubCCosto", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerParametro1", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerParametro2", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerParametro3", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerParametro4", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerParametro5", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTiposTercero", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblVendedores", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblVendedores", "Where StrIdVendedor in (Select StrSupervisor From TblVendedores)", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblCategoriaPuntos", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblActividadEco", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTerceros", "", PElimina, PActualiza, POpcion)
                'Dependencias de los Maestros
                EnviaMaestro("TblVinculados", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProductosTercero", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblContactos", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTelefonos", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblContactosCargo", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblContactosReferencia", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblImagenes", "where StrTabla ='TblTerceros' AND MONTH(DatFechaAct) = (select month (GETDATE () )) ", PElimina, PActualiza, POpcion)

            End If
            If ChkProductos.Checked Then
                'Maestros
                EnviaMaestro("TblClases", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblColores", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblGrupos", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblIvas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblLineas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblRetencionFte", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTallas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTipos", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblMonedas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblUnidades", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro1", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro2", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro3", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro4", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro5", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdParametro6", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblImpuesto1", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProductos", "", PElimina, PActualiza, POpcion)
                'Dependencias de los Maestros
                EnviaMaestro("TblBodegas", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblImagenes", "WHERE (StrTabla = 'Tblproductos') AND MONTH(DatFechaAct) = (select month (GETDATE () )) ", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblLotes", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblPresentacion", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProductosEquivalentes", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblPromocion", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProdActividad", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblProductosTercero", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblEnsamble", "", PElimina, PActualiza, POpcion)


            End If
            If ChkDocumentos.Checked Then
                StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccionEnv, "TblDocumentos.IntTransaccion") & vbCrLf
                If Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Else
                    StrCondicion += "And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
                End If


                'Condicion += "And TblDocumentos.IntDocumento >= " & SpnDocI.EditValue & vbCrLf
                'Condicion += "And TblDocumentos.IntDocumento <= " & SpnDocF.EditValue & vbCrLf

                EnviaMaestro("TblDocumentos", StrCondicion, PElimina, PActualiza, POpcion)

                Dim StrCast As String
                StrCast = "Cast (IntEmpresa as varchar) + '-' + cast(IntTransaccion as Varchar) + '-' + cast(IntDocumento as Varchar)"

                StrCondicionDet = "where " & StrCast & vbCrLf
                StrCondicionDet += "in (Select " & StrCast & vbCrLf
                StrCondicionDet += "From TblDocumentos" & vbCrLf
                StrCondicionDet += StrCondicion
                StrCondicionDet += ")" & vbCrLf

                EnviaMaestro("TblDetalleDocumentos", StrCondicionDet, PElimina, PActualiza, POpcion)
                EnviaMaestro("TblDetalleDocumentosGastos", StrCondicionDet, PElimina, PActualiza, POpcion)
                EnviaMaestro("TblDocumentosPago", StrCondicionDet, PElimina, PActualiza, POpcion)
                EnviaMaestro("TblDocumentosCuotas", StrCondicionDet, PElimina, PActualiza, POpcion)
				EnviaMaestro("TblFacturaE", StrCondicionDet, PElimina, PActualiza, POpcion)
				EnviaMaestro("TblFormasdePago", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblTiposEvento", "", PElimina, PActualiza, POpcion)

            End If

            If ChkPagos.Checked Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Inconsistencias"


                StrCondicion = "Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccionEnv, "TblDocPagos.IntTipoRecibo") & vbCrLf

                If Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Else
                    StrCondicion += "And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
                End If


                'EnviaMaestro("TblDocPagos", Condicion, Clave, PElimina, PActualiza)
                EnviaMaestro("TblDocPagos", StrCondicion, PElimina, PActualiza, POpcion)

                Dim StrCast As String

                StrCast = "Cast(IntEmpresa as varchar) + '-' + Cast(IntTipoRecibo as varchar) + '-' + Cast(IntRecibo as varchar)" & vbCrLf
                StrCondicionDet = "where " & StrCast & vbCrLf
                StrCondicionDet += "in (Select " & StrCast & vbCrLf
                StrCondicionDet += "From TblDocPagos" & vbCrLf
                StrCondicionDet += StrCondicion
                StrCondicionDet += ")" & vbCrLf

                EnviaMaestro("TblForPagos", StrCondicionDet, PElimina, PActualiza, POpcion)
                EnviaMaestro("TblDetallePagos", StrCondicionDet, PElimina, PActualiza, POpcion)
            End If

			If ChkMovCaja.Checked Then

				If Cl_FuncionesForms.MensajeOkCancelar("Este proceso no es reversible en la base de datos destino, esta seguro de continuar con el proceso?") <> DialogResult.OK Then
                    Exit Sub
                End If

				Cl_VariablesGlobales.BarraProgresoMensaje1 = "Configurando información"

				Try

					If TblCajasEnv.TxtClave.Text <> "*"
						StrCondicion = "Where" & vbCrLf 
						StrCondicion += "StrIdcaja = '" & TblCajasEnv.TxtClave.Text & "'"
					End If
					
					EnviaMaestro("TblCajas", StrCondicion, PElimina, True, POpcion)
					EnviaMaestro("TblFormasdePago", "", PElimina, PActualiza, POpcion)
					EnviaMaestro("TblDenominaciones", "", PElimina, PActualiza, POpcion)
					EnviaMaestro("Tblusuarios", "", PElimina, PActualiza, POpcion)
					EnviaMaestro("TblTurnos", "", PElimina, PActualiza, POpcion)

				Catch ex As Exception

				End Try

				If Intervalo.OptIntervalo.EditValue = "Periodo" Then
					StrCondicion = "Where" & vbCrLf
					StrCondicion += "cast(left(TblMovimientosCaja.DatFechaA,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                Else
					StrCondicion = "Where" & vbCrLf
                    StrCondicion += "cast(left(TblMovimientosCaja.DatFechaA,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
                End If

				If TblCajasEnv.TxtClave.Text <> "*"
					StrCondicion += "And StrIdcaja = '" & TblCajasEnv.TxtClave.Text & "'"
				End If

				EnviaMaestro("TblMovimientosCaja", StrCondicion, PElimina, PActualiza, POpcion)

				
				
			End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmdEnviar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEnviar.Click
        EnviarDatos(ChkEliminarExistentes.Checked, ChkActualizaExistentes.Checked, 1)
        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
        Me.Focus()
    End Sub
    Private Sub CmdRecibir_Click(sender As Object, e As EventArgs) Handles CmdRecibir.Click
        EnviarDatos(ChkEliminarExistentes.Checked, ChkActualizaExistentes.Checked, 2)
        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
        Me.Focus()
    End Sub
    ''' <summary>
    ''' Actualiza la información de la base de datos local a la base de datos destino
    ''' </summary>
    ''' <param name="PTabla">tabla</param>
    ''' <param name="Pcondicion">condicion</param>
    ''' <param name="PElimina">elimina</param>
    ''' <param name="PActualiza">actualiza</param>
    ''' <param name="POpcion">Opción de información 1=Enviar; 2=Recibir</param>
    ''' <remarks></remarks>
    Private Sub EnviaMaestro(ByVal PTabla As String, ByVal Pcondicion As String, ByVal PElimina As Boolean, ByVal PActualiza As Boolean, ByVal POpcion As Integer)
        Dim StrSql As String
        Dim PClave(0) As String
        PClave(0) = ""
        Dim CmdLocal As New Cl_EjecutarSQL(1)
        Dim LectorLocal As New DataTable
        Dim Claves As Integer
        Dim j As Integer
        Dim CmdW As New Cl_EjecutarSQL(3)
        Dim LectorW As New DataTable
        Dim FILA As DataRow
        Dim drRemoto As DataRow
        Dim Col As Integer

		'Buscar el consecutivo
		Dim idReg As Integer  = 0
		Dim idReglocal As Integer = 0
		Dim StrSqlBdDest As String
		Dim CmdMC As New Cl_EjecutarSQL(3)

		Dim x As Integer = 0
		Dim idReg2 As Integer
		Dim PtablaDet As String = "TblDetalleMovCaja"
		Dim CmdLocalDet As New Cl_EjecutarSQL(1)
		Dim LectorLocalDet As New DataTable
		Dim ClavesDet As Integer
		Dim jDet As Integer
		Dim CmdWDet As New Cl_EjecutarSQL(3)
		Dim LectorWDet As New DataTable
		Dim drRemotoDet As DataRow

		Dim PtablaDet1 As String = PtablaDet + "1"
		Dim CmdLocalDet1 As New Cl_EjecutarSQL(1)
		Dim LectorLocalDet1 As New DataTable
		Dim ClavesDet1 As Integer
		Dim jDet1 As Integer
		Dim CmdWDet1 As New Cl_EjecutarSQL(3)
		Dim LectorWDet1 As New DataTable
		Dim drRemotoDet1 As DataRow


        Try

            Cl_Funciones.IniciarBarrarProgreso("Enviando " & PTabla, True, False)
            Cl_Funciones.TablaCampo(PTabla, PClave, "", "", 0)

            If PElimina Then
                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Eliminando Datos Remotos"
                StrSql = "Delete from " & PTabla & vbCrLf
                StrSql += Pcondicion & vbCrLf
                Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
                Cl_VariablesGlobales.BarraProgresoMensaje2 = ""
            End If
            'se seleccionan los campos de la tabla para que esten siempre en el mismo orden que la base de datos de destino
            StrSql = "(select STUFF((SELECT CAST(',' AS varchar(MAX)) + SC.NAME
                                        From sys.objects SO INNER Join sys.columns SC
                                        On SO.OBJECT_ID = SC.OBJECT_ID
                                        WHERE SO.NAME = '" & PTabla & "'
                                        FOR XML PATH('')
                                        ), 1, 1, '')  as a )"

            Dim campos As String = Cl_VariablesGlobales.RetornaSql(StrSql)


            StrSql = "Select " + campos + " from " & PTabla & vbCrLf
            StrSql += Pcondicion
            'si se da la opcion de enviar valida la fecha de modificación
            If POpcion = 2 Then

                If PTabla = "TblImagenes" Then
                    StrSql = "Select * from " & PTabla & vbCrLf
                    If ChkProductos.Checked Then
                        StrSql += "WHERE StrTabla = 'TblProductos'" & vbCrLf
                    End If
                    If ChkTerceros.Checked Then
                        StrSql += "WHERE StrTabla = 'TblTerceros'" & vbCrLf
                    End If

                End If
            End If

            'Obtiene la información de la base de datos local
            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            If PTabla = "TblCajas" Then
                PClave(0) = PClave(0).Replace("TblCajas.StrIdCaja", "StrIdCaja")
            End If

            Claves = UBound(PClave)
            Dim Clave1(Claves) As DataColumn

            For j = 0 To Claves
                Clave1(j) = LectorLocal.Columns(PClave(j))
            Next
			Try
				LectorLocal.PrimaryKey = Clave1
			Catch ex As Exception

			End Try
            

            'Obtiene la información de la base de datos destino si la opcion es dos seria origen
            If POpcion = 1 Then

                'se seleccionan los campos de la tabla para que esten siempre en el mismo orden que la base de datos de destino
                StrSql = "(select STUFF((SELECT CAST(',' AS varchar(MAX)) + SC.NAME
                                        From sys.objects SO INNER Join sys.columns SC
                                        On SO.OBJECT_ID = SC.OBJECT_ID
                                        WHERE SO.NAME = '" & PTabla & "'
                                        FOR XML PATH('')
                                        ), 1, 1, '')  as a )"

                campos = Cl_VariablesGlobales.RetornaSql(StrSql)

                StrSql = "Select " + campos + " from " & PTabla & vbCrLf
                'se valid si la tabla es imagenes para que en el destino seleccione todos los registros
                If PTabla = "TblImagenes" Then
                    StrSql = "Select * from " & PTabla & vbCrLf
					StrSql += "WHERE "
                    If ChkProductos.Checked Then
                        StrSql += "StrTabla = 'TblProductos'" & vbCrLf
						If ChkTerceros.Checked Then
							StrSql += "OR StrTabla = 'TblTerceros'" & vbCrLf
						End If
					Else
						If ChkTerceros.Checked Then
							StrSql += "StrTabla = 'TblTerceros'" & vbCrLf
						End If
                    End If
                Else
                    StrSql += Pcondicion
                End If

            Else
                If PTabla = "TblImagenes" Then
                    StrSql = "Select " + campos + " from " & PTabla & vbCrLf
                    StrSql += Pcondicion
                End If
            End If

            LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Claves = UBound(PClave)
            Dim Clave2(Claves) As DataColumn

            For j = 0 To Claves
                Clave2(j) = LectorW.Columns(PClave(j))
            Next
			Try
				LectorW.PrimaryKey = Clave2
			Catch ex As Exception

			End Try
            

            j = 0
            Cl_VariablesGlobales.BarraProgresoMensaje2 = "Recorriendo Datos "
            'Opción de Enviar información
            If POpcion = 1 Then
			

				If PTabla = "TblMovimientosCaja"
					
					'se seleccionan los campos de la tabla para que esten siempre en el mismo orden que la base de datos de destino
					StrSqlBdDest = "(select STUFF((SELECT CAST(',' AS varchar(MAX)) + SC.NAME
											From sys.objects SO INNER Join sys.columns SC
											On SO.OBJECT_ID = SC.OBJECT_ID
											WHERE SO.NAME = '" & PTabla & "'
											FOR XML PATH('')
											), 1, 1, '')  as a )"

					Cl_VariablesGlobales.RetornaSql(StrSqlBdDest)

					Dim dt As DataTable

					'StrSql = "Select " + campos + " from " & PTabla & vbCrLf
					StrSql = "Select max(IntIdRegistroCaja) as idreg" & vbCrLf
					StrSql += "From TblMovimientosCaja" & vbCrLf

					dt = CmdMC.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")'cmd.SelectSql(sql)
					If dt.Rows.Count > 0 Then
						If IsNumeric(dt.Rows(0)(0)) Then
							idReg = CInt((dt.Rows(0)(0))) + 1
						Else
							idReg = 1
						End If
					Else
						idReg = 1
					End If
						
				End If	

                For j = 0 To LectorLocal.Rows.Count - 1
                    Try
                        Dim i As Integer
                        Dim POS As Integer
                        Dim Campo As String
                        Dim Sw As Boolean
                        Dim ValClave(Claves) As Object
                        Cl_VariablesGlobales.BarraProgresoMensaje2 = "Recorriendo Datos " & j & " de " & LectorLocal.Rows.Count
                        For i = 0 To Claves
                            ValClave(i) = LectorLocal.DataSet.Tables(0).Rows(j).Item(i)

                        Next

                        FILA = LectorW.Rows.Find(ValClave)

                        If FILA Is Nothing And PTabla <> "TblMovimientosCaja" Then
                            drRemoto = LectorLocal.Rows(j)
                            LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)

						elseIf PTabla = "TblMovimientosCaja"

							'Crear un nuevo movimiento en la bd destino tabla TblMovimientosCaja
							idReglocal = LectorLocal.Rows(j)("IntIdRegistroCaja")
							drRemoto = LectorLocal.Rows(j)
							drRemoto.Item(0) = idReg 
                            LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)

							'se seleccionan los campos de la tabla para que esten siempre en el mismo orden que la base de datos de destino
							StrSqlBdDest = "(select STUFF((SELECT CAST(',' AS varchar(MAX)) + SC.NAME
													From sys.objects SO INNER Join sys.columns SC
													On SO.OBJECT_ID = SC.OBJECT_ID
													WHERE SO.NAME = '" & PtablaDet & "'
													FOR XML PATH('')
													), 1, 1, '')  as a )"

							campos = Cl_VariablesGlobales.RetornaSql(StrSqlBdDest)

							StrSql = "Select " + campos + " from " & PtablaDet & vbCrLf
							StrSql += "WHERE IntIdRegCaja = " & idReglocal &  vbCrLf

							'Obtiene la información de la base de datos local
							LectorLocalDet = CmdLocalDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

							ClavesDet = UBound(PClave)
							Dim Clave1Det(ClavesDet) As DataColumn

							For jDet = 0 To ClavesDet
								Clave1Det(jDet) = LectorLocalDet.Columns(PClave(jDet))
							Next
							Try
								LectorLocalDet.PrimaryKey = Clave1Det
							Catch ex As Exception

							End Try

							StrSql = "Select " + campos + " from " & PtablaDet & vbCrLf

							LectorWDet = CmdWDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

							ClavesDet = UBound(PClave)
							Dim Clave2Det(ClavesDet) As DataColumn

							For jdet = 0 To ClavesDet
								Clave2Det(jdet) = LectorWDet.Columns(PClave(jdet))
							Next
							Try
								LectorWDet.PrimaryKey = Clave2Det
							Catch ex As Exception

							End Try

							'Consecutivo Detalle Movimiento Caja
							Dim dt2 As DataTable

							Dim CmdDetMC As New Cl_EjecutarSQL(3)

							'Consecutivo movimiento caja
							StrSql = "Select max(IdDetReg) as idreg" & vbCrLf
							StrSql += "From TblDetalleMovCaja" & vbCrLf
							dt2 = CmdDetMC.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")'
							If dt2.Rows.Count > 0 Then
								If IsNumeric(dt2.Rows(0)(0)) Then
									idReg2 = CInt((dt2.Rows(0)(0))) + 1
								Else
									idReg2 = 1
								End If
							Else
								idReg2 = 1
							End If
							Dim idReglocalDet As Integer = 0

							'Se recorre el detalle del movimiento de caja
							For x = 0 To LectorLocalDet.Rows.Count - 1

								'Crear un nuevo movimiento en la bd destino tabla TblDetalleMovCaja
								idReglocalDet = LectorLocalDet.Rows(x)("IdDetReg")
								drRemotoDet = LectorLocalDet.Rows(x)
								drRemotoDet.Item(0) = idReg2 
								LectorWDet.DataSet.Tables(0).Rows.Add(drRemotoDet.ItemArray)

									

								'se seleccionan los campos de la tabla para que esten siempre en el mismo orden que la base de datos de destino
								StrSqlBdDest = "(select STUFF((SELECT CAST(',' AS varchar(MAX)) + SC.NAME
														From sys.objects SO INNER Join sys.columns SC
														On SO.OBJECT_ID = SC.OBJECT_ID
														WHERE SO.NAME = '" & PtablaDet1 & "'
														FOR XML PATH('')
														), 1, 1, '')  as a )"

								campos = Cl_VariablesGlobales.RetornaSql(StrSqlBdDest)

								campos = campos.Replace("IdDetReg1,", "")

								StrSql = "Select " + campos + " from " & PtablaDet1 & vbCrLf
								StrSql += "WHERE IdDetReg = " & idReglocalDet &  vbCrLf

								'Obtiene la información de la base de datos local
								LectorLocalDet1 = CmdLocalDet1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

								ClavesDet1 = UBound(PClave)
								Dim Clave1Det1(ClavesDet1) As DataColumn

								For jDet1 = 0 To ClavesDet1
									Clave1Det1(jDet1) = LectorLocalDet1.Columns(PClave(jDet1))
								Next
								Try
									LectorLocalDet1.PrimaryKey = Clave1Det1
								Catch ex As Exception

								End Try

								StrSql = "Select " + campos + " from " & PtablaDet1 & vbCrLf

								LectorWDet1 = CmdWDet1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

								ClavesDet1 = UBound(PClave)
								Dim Clave2Det1(ClavesDet1) As DataColumn

								For jdet1 = 0 To ClavesDet1
									Clave2Det1(jdet1) = LectorWDet1.Columns(PClave(jdet1))
								Next
								Try
									LectorWDet1.PrimaryKey = Clave2Det
								Catch ex As Exception

								End Try

								Dim y As Integer = 0
								For y = 0 To LectorLocalDet1.Rows.Count - 1	

									'Crear un nuevo movimiento en la bd destino tabla TblDetalleMovCaja1
									drRemotoDet1 = LectorLocalDet1.Rows(y)
									LectorWDet1.DataSet.Tables(0).Rows.Add(drRemotoDet1.ItemArray)
								Next

								idReg2 += 1
										

							Next

							idReg += 1

						Else
							If PActualiza Then
                                POS = LectorW.Rows.IndexOf(FILA)
                                Sw = True
                                If PTabla = "TblTerceros" Then
                                    'Valida que el campo de fecha de Actualización no se encuentre NULL
                                    If LectorLocal.Rows(j)("DatFechaAct") IsNot DBNull.Value And LectorW.Rows(POS)("DatFechaAct") IsNot DBNull.Value Then
                                        'Valida la fecha de ultima actualización del registro de la tabla de terceros
                                        If LectorLocal.Rows(j)("DatFechaAct") < LectorW.Rows(POS)("DatFechaAct") Then
                                            Sw = False
                                        End If
                                    End If
                                End If
                                If Sw = True Then
                                    For Col = 1 To LectorLocal.Columns.Count - 1
                                        Campo = LectorW.Columns(Col).ColumnName
                                        Select Case Campo
                                            Case "Imagen"
                                                Dim img1 As Byte() = LectorW.Rows(POS)(Campo)
                                                Dim img2 As Byte() = LectorLocal.Rows(j)(Campo)

                                                If img1.Length <> img2.Length Then
                                                    LectorW.Rows(POS)(Campo) = LectorLocal.Rows(j)(Campo)
                                                End If
                                            Case "IdSeguridad"

                                            Case Else
                                                If LectorW.Rows(POS)(Campo).ToString <> LectorLocal.Rows(j)(Campo).ToString Then
                                                    LectorW.Rows(POS)(Campo) = LectorLocal.Rows(j)(Campo)
                                                End If
                                        End Select

                                    Next
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        'Cl_Funciones.DesplegarError(ex)
                    End Try

                Next j
            Else
                'Opción de Recibir información
                For j = 0 To LectorW.Rows.Count - 1
                    Try
                        Dim i As Integer
                        Dim POS As Integer
                        Dim Campo As String
                        Dim Sw As Boolean
                        Dim ValClave(Claves) As Object
                        Cl_VariablesGlobales.BarraProgresoMensaje2 = "Recorriendo Datos " & j & " de " & LectorLocal.Rows.Count

                        For i = 0 To Claves
                            ValClave(i) = LectorW.DataSet.Tables(0).Rows(j).Item(i)

                        Next

                        FILA = LectorLocal.Rows.Find(ValClave)

                        If FILA Is Nothing Then
                            drRemoto = LectorW.Rows(j)
                            LectorLocal.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
                        Else
                            If PActualiza Then
                                POS = LectorLocal.Rows.IndexOf(FILA)
                                Sw = True
                                If PTabla = "TblTerceros" Then
                                    'Valida la fecha de ultima actualización del registro de la tabla de terceros
                                    If LectorW.Rows(j)("DatFechaAct") < LectorLocal.Rows(POS)("DatFechaAct") Then
                                        Sw = False
                                    End If
                                End If
                                If Sw = True Then
                                    For Col = 1 To LectorW.Columns.Count - 1
                                        Campo = LectorLocal.Columns(Col).ColumnName
                                        If Campo = "Imagen" Then
                                            Dim img1 As Byte() = LectorLocal.Rows(POS)(Campo)
                                            Dim img2 As Byte() = LectorW.Rows(j)(Col)

                                            If img1.Length <> img2.Length Then
                                                LectorLocal.Rows(POS)(Campo) = LectorW.Rows(j)(Col)
                                            End If
                                        ElseIf LectorLocal.Rows(POS)(Campo).ToString <> LectorW.Rows(j)(Col).ToString Then
                                            LectorLocal.Rows(POS)(Campo) = LectorW.Rows(j)(Col)
                                        End If
                                    Next
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        'Cl_Funciones.DesplegarError(ex)
                    End Try

                Next j
            End If


            Dim Msg As String
            Dim Actual As DataTable
            Try
                If POpcion = 1 Then
                    Actual = LectorW
                Else
                    Actual = LectorLocal
                End If

                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Actualizando " & Actual.Rows.Count & " Registros"
            Catch ex As Exception
                Actual = Nothing
            End Try

            If POpcion = 1 Then
                Msg = CmdW.ActualizarDatosDataSet2("TB1")
				If PTabla = "TblMovimientosCaja" And Msg = "OK"
					 Msg = CmdWDet.ActualizarDatosDataSet2("TB1")
					 If Msg = "OK"
						Msg = CmdWDet1.ActualizarDatosDataSet2("TB1")
					 End If
				End If
            Else
                Msg = CmdLocal.ActualizarDatosDataSet2("TB1")
            End If



            Cl_Funciones.PararBarraProgreso()

            If Msg <> "OK" Then
                Try

                    Dim FrmMensaje As New FrmMensajeErrorGrid
                    Dim changesDataSet As DataSet
                    FrmMensaje.LblMensaje.Text = Msg
                    FrmMensaje.LblMensaje.Text = "Tabla: " & PTabla
                    FrmMensaje.Text = "Hgi Inconsistencia de Datos"

                    If POpcion = 1 Then
                        changesDataSet = CmdW.ds.GetChanges()
                    Else
                        changesDataSet = CmdLocal.ds.GetChanges()
                    End If

                    FrmMensaje.dt = changesDataSet.Tables("TB1")
                    FrmMensaje.ShowDialog()

                Catch ex As Exception

                End Try

                'Cl_FuncionesForms.MensajeCritico( msg)
            End If

            If Msg = "OK" Then
                If Actual Is Nothing Then
                Else

                    Select Case PTabla
                        Case "TblDocumentos1"
                            Dim Clave(9) As String
                            Dim Condicion As String

                            j = 0
                            For j = 0 To Actual.Rows.Count - 1
                                Try

                                    Condicion = "Where TblDetalleDocumentos.IntEmpresa = " & Actual.Rows(j)("IntEmpresa") & vbCrLf
                                    Condicion += "And TblDetalleDocumentos.IntTransaccion = '" & Actual.Rows(j)("IntTransaccion") & "'" & vbCrLf
                                    Condicion += "And TblDetalleDocumentos.IntDocumento = " & Actual.Rows(j)("IntDocumento") & vbCrLf

                                    Clave(0) = "IntEmpresa"
                                    Clave(1) = "IntTransaccion"
                                    Clave(2) = "IntDocumento"
                                    Clave(3) = "StrProducto"
                                    Clave(4) = "StrLote"
                                    Clave(5) = "StrTalla"
                                    Clave(6) = "StrColor"
                                    Clave(7) = "IntBodega"
                                    Clave(8) = "StrSerie"
                                    Clave(9) = "StrSerie1"


                                    Cl_Funciones.PararBarraProgreso()
                                    EnviaMaestroDet("TblDetalleDocumentos", Condicion, Clave, PElimina, PActualiza, POpcion)
                                Catch ex As Exception

                                End Try

                            Next j
                    End Select
                End If
            End If
            Cl_Funciones.PararBarraProgreso()

        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub
    ''' <summary>
    ''' Actualiza la información de la base de datos local a la base de datos destino
    ''' </summary>
    ''' <param name="PTabla">Tabla</param>
    ''' <param name="Pcondicion">Condición</param>
    ''' <param name="PClave">Campo de la tabla</param>
    ''' <param name="PElimina">Elinimar</param>
    ''' <param name="PActualiza">Actualizar</param>
    ''' <param name="POpcion">Opción de información 1=Enviar; 2=Recibir</param>
    ''' <remarks></remarks>
    Private Sub EnviaMaestroDet(ByVal PTabla As String, ByVal Pcondicion As String, ByVal PClave As String(), ByVal PElimina As Boolean, ByVal PActualiza As Boolean, ByVal POpcion As Integer)
        Dim StrSql As String
        Dim CmdLocal As New Cl_EjecutarSQL(1)
        Dim LectorLocal As New DataTable
        Dim j As Integer
        Dim CmdW As New Cl_EjecutarSQL(3)
        Dim LectorW As New DataTable
        Dim FILA As DataRow
        Dim drRemoto As DataRow
        Dim Col As Integer

        Try

            Cl_Funciones.IniciarBarrarProgreso("Enviando " & PTabla, True, False)
            If PElimina Then
                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Eliminando Datos Remotos"
                StrSql = "Delete from " & PTabla & vbCrLf
                StrSql += Pcondicion & vbCrLf
                Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
                Cl_VariablesGlobales.BarraProgresoMensaje2 = ""

            End If
            StrSql = "Select * from " & PTabla & vbCrLf
            StrSql += Pcondicion

            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Claves As Integer
            Claves = UBound(PClave)
            Dim Clave1(Claves) As DataColumn

            For j = 0 To Claves
                Clave1(j) = LectorLocal.Columns(PClave(j))
            Next
            LectorLocal.PrimaryKey = Clave1


            LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            Claves = UBound(PClave)
            Dim Clave2(Claves) As DataColumn

            For j = 0 To Claves
                Clave2(j) = LectorW.Columns(PClave(j))
            Next
            LectorW.PrimaryKey = Clave2


            j = 0
            Cl_VariablesGlobales.BarraProgresoMensaje2 = "Recorriendo Datos "
            If POpcion = 1 Then
                For j = 0 To LectorLocal.Rows.Count - 1
                    Try
                        Dim i As Integer
                        Dim POS As Integer
                        Dim Campo As String
                        Dim ValClave(Claves) As Object


                        For i = 0 To Claves
                            ValClave(i) = LectorLocal.DataSet.Tables(0).Rows(j).Item(i)

                        Next


                        FILA = LectorW.Rows.Find(ValClave)

                        If FILA Is Nothing Then
                            drRemoto = LectorLocal.Rows(j)
                            LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
                        Else
                            If PActualiza Then
                                POS = LectorW.Rows.IndexOf(FILA)
                                For Col = 1 To LectorLocal.Columns.Count - 1
                                    Campo = LectorW.Columns(Col).ColumnName
                                    If LectorW.Rows(POS)(Campo).ToString <> LectorLocal.Rows(j)(Col).ToString Then
                                        LectorW.Rows(POS)(Campo) = LectorLocal.Rows(j)(Col)
                                    End If
                                Next

                            End If
                        End If
                    Catch ex As Exception

                    End Try

                Next j
            Else
                For j = 0 To LectorW.Rows.Count - 1
                    Try
                        Dim i As Integer
                        Dim POS As Integer
                        Dim Campo As String
                        Dim ValClave(Claves) As Object


                        For i = 0 To Claves
                            ValClave(i) = LectorW.DataSet.Tables(0).Rows(j).Item(i)

                        Next


                        FILA = LectorLocal.Rows.Find(ValClave)

                        If FILA Is Nothing Then
                            drRemoto = LectorW.Rows(j)
                            LectorLocal.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
                        Else
                            If PActualiza Then
                                POS = LectorLocal.Rows.IndexOf(FILA)
                                For Col = 1 To LectorW.Columns.Count - 1
                                    Campo = LectorLocal.Columns(Col).ColumnName
                                    If LectorLocal.Rows(POS)(Campo).ToString <> LectorW.Rows(j)(Col).ToString Then
                                        LectorLocal.Rows(POS)(Campo) = LectorW.Rows(j)(Col)
                                    End If
                                Next

                            End If
                        End If
                    Catch ex As Exception

                    End Try

                Next j
            End If


            Dim Msg As String
            Dim Actual As DataTable
            Try
                If POpcion = 1 Then
                    Actual = LectorW.GetChanges
                Else
                    Actual = LectorLocal.GetChanges
                End If

                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Actualizando " & Actual.Rows.Count & " Registros"
            Catch ex As Exception
                Actual = Nothing
            End Try

            If POpcion = 1 Then
                Msg = CmdW.ActualizarDatosDataSet2("TB1")
            Else
                Msg = CmdLocal.ActualizarDatosDataSet2("TB1")
            End If

            Cl_Funciones.PararBarraProgreso()

            If Msg <> "OK" Then
                Cl_FuncionesForms.MensajeCritico(Msg)
            End If

            If Msg = "OK" Then
                If Actual Is Nothing Then
                Else
                    Select Case PTabla
                    End Select
                End If
            End If


        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub

	Private Sub ChkMovCaja_CheckedChanged(sender As Object, e As EventArgs) Handles ChkMovCaja.CheckedChanged
		If ChkMovCaja.Checked = True
			TblCajasEnv.Enabled = True
			TblTransaccionEnv.Enabled = False
			ChkEliminarExistentes.Enabled = False
			ChkActualizaExistentes.Enabled = False
			ChkDocumentos.Enabled = False
			ChkPagos.Enabled = False
			CmdRecibir.Enabled = False
		Else
			TblCajasEnv.Enabled = false
			TblTransaccionEnv.Enabled = True
			ChkEliminarExistentes.Enabled = True
			ChkActualizaExistentes.Enabled = True
			ChkDocumentos.Enabled = True
			ChkPagos.Enabled = True
			CmdRecibir.Enabled = True
		End If
		
	End Sub
End Class