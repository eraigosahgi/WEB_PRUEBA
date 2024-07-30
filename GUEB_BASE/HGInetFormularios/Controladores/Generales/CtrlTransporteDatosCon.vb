Imports FworkHgi

Public Class CtrlTransporteDatosCon
	Private Forma As FrmTransporteDatosCon
	Sub New(ByVal _forma As FrmTransporteDatosCon)
		Forma = _forma
	End Sub
	Public Sub LeerBaseDatos()
		Dim Strsql As String
		Dim Datos As String
		Dim Remoto As String

		Datos = "[" & Cl_VariablesGlobales.ServidorSQL & "].[" & Cl_VariablesGlobales.BaseDatosSql & "].Dbo."
		Remoto = "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "].[" & Cl_FuncionesBD.GetEmpresaCampoString("StrBdRemota") & "].Dbo."

		Strsql = "sp_addlinkedserver " & "[" & Cl_VariablesGlobales.ServidorSQL & "]"
		Cl_Funciones.EjecutaInstruccion(Strsql, 0)
		Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)
		Strsql = "sp_addlinkedserver " & "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "]"
		Cl_Funciones.EjecutaInstruccion(Strsql, 0)
		Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)

	End Sub


	''' <summary>
	''' Información de la base de datos
	''' </summary>
	''' <param name="PElimina">Eliminar</param>
	''' <param name="PActualiza">Actualizar</param>
	''' <param name="POpcion">Opción de información 1=Enviar; 2=Recibir</param>
	''' <remarks></remarks>
	Public Sub EnviarDatos(ByVal PElimina As Boolean, ByVal PActualiza As Boolean, POpcion As Integer)
		Dim StrCondicion As String = ""
		Dim StrCondicionDet As String = ""
		Try

			If Forma.ChkPlanContable.Checked Then

				If Cl_VariablesGlobales.ModoActual = 1 Then
					EnviaMaestro("TblPlanContableNIIF", "", PElimina, PActualiza, POpcion)
				Else
					EnviaMaestro("TblPlanContablePCGA", "", PElimina, PActualiza, POpcion)
				End If

			End If
			If Forma.ChkActivos.Checked Then
				'Maestros
				EnviaMaestro("TblSucursales", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblCCosto", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblSubCCosto", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblActParametro1", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblGrupoActivos", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblUbicaciones", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblConActivos", "", PElimina, PActualiza, POpcion)

			End If
			If Forma.ChkTerceros.Checked Then
				'Maestros

				EnviaMaestro("TblBarrios", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblZonas", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblCiudades", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblSectores", "", PElimina, PActualiza, POpcion)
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
				EnviaMaestro("TblProfesiones", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblTerceros", "", PElimina, PActualiza, POpcion)
				'Dependencias de los Maestros
				EnviaMaestro("TblVinculados", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblProductosTercero", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblContactos", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblTelefonos", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblCargos", "", PElimina, PActualiza, POpcion)
				EnviaMaestro("TblContactosCargo", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblContactosReferencia", "", PElimina, PActualiza, POpcion)
                EnviaMaestro("TblImagenes", "where StrTabla ='TblTerceros'  ", PElimina, PActualiza, POpcion)

			End If

			If Forma.ChkComprobantes.Checked Then
				StrCondicion = "Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.Comprobante, "TblConDocumentos.StrComprobante") & vbCrLf
				If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
					StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Else
					StrCondicion += "And cast(left(TblConDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If


				EnviaMaestro("TblConDocumentos", StrCondicion, PElimina, PActualiza, POpcion)

				Dim StrCast As String
				StrCast = "Cast (IntEmpresa as varchar) + '-' + cast(StrComprobante as Varchar) + '-' + cast(IntDocumento as Varchar)"

				StrCondicionDet = "where " & StrCast & vbCrLf
				StrCondicionDet += "in (Select " & StrCast & vbCrLf
				StrCondicionDet += "From TblConDocumentos" & vbCrLf
				StrCondicionDet += StrCondicion
				StrCondicionDet += ")" & vbCrLf

				EnviaMaestro("TblConDetalleDocumentos", StrCondicionDet, PElimina, PActualiza, POpcion)


			End If


		Catch ex As Exception

		End Try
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

			StrSql = "Select * from " & PTabla & vbCrLf
			StrSql += Pcondicion
			'Obtiene la información de la base de datos local
			LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

			Claves = UBound(PClave)
			Dim Clave1(Claves) As DataColumn

			For j = 0 To Claves
				Clave1(j) = LectorLocal.Columns(PClave(j))
			Next
			LectorLocal.PrimaryKey = Clave1

			'Obtiene la información de la base de datos destino
			LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

			Claves = UBound(PClave)
			Dim Clave2(Claves) As DataColumn

			For j = 0 To Claves
				Clave2(j) = LectorW.Columns(PClave(j))
			Next
			LectorW.PrimaryKey = Clave2

			j = 0
			Cl_VariablesGlobales.BarraProgresoMensaje2 = "Recorriendo Datos "
			'Opción de Enviar información
			If POpcion = 1 Then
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

						If FILA Is Nothing Then
							drRemoto = LectorLocal.Rows(j)
							LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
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
										If Campo = "Imagen" Then
											Dim img1 As Byte() = LectorW.Rows(POS)(Campo)
											Dim img2 As Byte() = LectorLocal.Rows(j)(Col)

											If img1.Length <> img2.Length Then
												LectorW.Rows(POS)(Campo) = LectorLocal.Rows(j)(Col)
											End If
										ElseIf LectorW.Rows(POS)(Campo).ToString <> LectorLocal.Rows(j)(Col).ToString Then
											LectorW.Rows(POS)(Campo) = LectorLocal.Rows(j)(Col)
										End If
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

			End If
			Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub
End Class
