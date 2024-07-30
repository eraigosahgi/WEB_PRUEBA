Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmActivos
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource
    Public CmdImgEncabezado As Cl_EjecutarSQL
    Public dtImagen As DataTable = New DataTable()

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Try
			TblParametro1.titulo = Cl_VariablesGlobales.DesActParametro1
			Cl_FuncionesBD.CreaActivo("0", "General")
			ActivaDesmantelamiento()
			EnlazarDatos()

			'Activar opciones de barra
			Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Try
			Me.Text = "Maestro de Activos Fijos"
			SQL = "SELECT IntEmpresa as Empresa"
			SQL += ",StrIdActivo as Codigo " & vbCrLf
            SQL += ",StrDescripcion as Descripcion " & vbCrLf
            'Adquicicion 
			SQL += ",StrTercero as Tercero " & vbCrLf
			SQL += ",DatFecha as Fecha" & vbCrLf
			SQL += ",IntVrAdquisicion as VrAdquisicion " & vbCrLf
			SQL += ",StrActivoPpal as ActivoPPal" & vbCrLf
            SQL += ",StrObservaciones as Observaciones " & vbCrLf
            SQL += ",IntEstado as Estado " & vbCrLf
            SQL += ",DatFechaRetiro as FechaRetiro" & vbCrLf
            'Ubicacion
            SQL += ",StrSucursal as Sucursal " & vbCrLf
            SQL += ",StrCCosto as CCosto " & vbCrLf
            SQL += ",StrSubCCosto as SubCCosto " & vbCrLf
            SQL += ",StrResponsable as Responsable " & vbCrLf
            SQL += ",StrSerie as Serie " & vbCrLf
            SQL += ",StrGrupo as Grupo " & vbCrLf
            SQL += ",StrParametro1 as Parametro1" & vbCrLf
            SQL += ",StrUbicacion as Ubicacion" & vbCrLf
            SQL += ",StrGarantia as Garantia " & vbCrLf
            SQL += ",StrPignoracion as Pignoracion " & vbCrLf
            'PCGA
			SQL += ",IntTiempo as Tiempo " & vbCrLf
			SQL += ",StrCuentaActivo as CuentaActivo " & vbCrLf
			SQL += ",StrCuentaDep as CuentaDep " & vbCrLf
			SQL += ",StrCuentaGasto as CuentaGasto " & vbCrLf
			SQL += ",IntValor as VrActivo " & vbCrLf
			SQL += ",IntVrDepreciacion as VrDepreciacion " & vbCrLf
			SQL += ",IntVrDepPeriodo as VrDepreciacionPeriodo " & vbCrLf
			SQL += ",IntVrPorDepreciar as VrPorDepreciar " & vbCrLf
            'NIF
			SQL += ",IntMetodoNiif as MetodoNIIF" & vbCrLf
			SQL += ",IntVariableNiif as VariableNiif" & vbCrLf
			SQL += ",IntVidaUtilNiif as UnidadesNiif" & vbCrLf
			SQL += ",StrCuentaActivoNIIF as CuentaActivoNIIF" & vbCrLf
			SQL += ",StrCuentaDepNIIF as CuentaDepNIIF" & vbCrLf
			SQL += ",StrCuentaGastoNIIF as CuentaGastoNIIF" & vbCrLf
			SQL += ",StrCuentaDesmantelamientoNIIF as CuentaDesmantelamientoNIIF" & vbCrLf
			SQL += ",StrCuentaDesmantelamientoGastoNIIF as CuentaDesmantelamientoGastoNIIF" & vbCrLf
            SQL += ",IntValorNIIF as VrActivoNIIF" & vbCrLf
			SQL += ",IntVrDepreciacionNIIF as VrDepreciacionNIIF" & vbCrLf
			SQL += ",IntVrDepPeriodoNIIF as VrDepreciacionPeriodoNIIF" & vbCrLf
			SQL += ",IntVrPorDepreciarNIIF as VrPorDepreciarNIIF" & vbCrLf
			SQL += ",IntVrResidualNIIF as VrResidualNIIF" & vbCrLf
			SQL += ",IntVrDesmantelamientoNIIF as VrDesmantelamientoNIIF" & vbCrLf
            SQL += ",IntDesmantelamientoNiif as DesmantelamientoNiif" & vbCrLf
            SQL += ",IntVrResidual as VrResidual" & vbCrLf

            SQL += "FROM TblConActivos" & vbCrLf
			SQL += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			SQL += "And StrIdActivo <> '0' " & vbCrLf


			CMD = New Cl_EjecutarSQL(1)
			LECTOR = New BindingSource
			LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CMD.ds.Tables("TB1").Columns("ActivoPPal").DefaultValue = "0"

			'CMD.ds.Tables("TB1").Columns("Linea").DefaultValue = Cl_FuncionesBD.GetDefectoTabla(HgiCTLinea.Tabla)

			'Enlace de datos
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
			TxtEmpresa.DataBindings.Add(New Binding("Text", LECTOR, "Empresa", True))
			HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
			CboTercero.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Tercero", True))
			DatFechaAd.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha", True))
			TxtSerial.DataBindings.Add(New Binding("Text", LECTOR, "Serie", True))
			'TxtVrAdquisicion.DataBindings.Add(New Binding("Text", LECTOR, "VrAdquisicion", True))
            TblEstado.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Estado", True))
            DatFechaRet.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaRetiro", True))

			TblGrupo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Grupo", True))
			TblParametro1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro1", True))
			TblUbicacion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Ubicacion", True))
			TblActivo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ActivoPpal", True))
			CboSucursal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Sucursal", True))
			CboCCosto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CCosto", True))
			CboSubCCosto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "SubCCosto", True))
			TxtGarantia.DataBindings.Add(New Binding("Text", LECTOR, "Garantia", True))
			TxtPignoracion.DataBindings.Add(New Binding("Text", LECTOR, "Pignoracion", True))
			TxtObservaciones.DataBindings.Add(New Binding("Text", LECTOR, "Observaciones", True))
			TxtResponsable.DataBindings.Add(New Binding("Text", LECTOR, "Responsable", True))




            TxtTiempo.DataBindings.Add(New Binding("Text", LECTOR, "Tiempo", True))
            TxtVrResidual.DataBindings.Add(New Binding("Text", LECTOR, "VrResidual", True))
            TblCuentaActivo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaActivo", True))
			TblCuentaDepreciacion.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaDep", True))
			TblCuentaGasto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaGasto", True))
			TxtVrActivo.DataBindings.Add(New Binding("Text", LECTOR, "VrActivo", True))
			TxtVrDepreciacion.DataBindings.Add(New Binding("Text", LECTOR, "VrDepreciacion", True))

			'RgrMetodo.DataBindings.Add(New Binding("EditValue", LECTOR, "FormaCarteraCxC", True))

			RgrMetodo.DataBindings.Add(New Binding("EditValue", LECTOR, "MetodoNIIF", True))
			TxtUnidades.DataBindings.Add(New Binding("Text", LECTOR, "UnidadesNIIF", True))
			TblIndicador.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "VariableNIIF", True))
			TblCuentaActivoNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaActivoNIIF", True))
			TblCuentaDepreciacionNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaDepNIIF", True))
			TblCuentaGastoNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaGastoNIIF", True))
			TblCuentaDesmantelamientoGastoNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaDesmantelamientoGastoNIIF", True))
			TblCuentaDesmantelamientoNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaDesmantelamientoNIIF", True))
			TxtVrActivoNiif.DataBindings.Add(New Binding("Text", LECTOR, "VrActivoNIIF", True))
			TxtVrDepreciacionNiif.DataBindings.Add(New Binding("Text", LECTOR, "VrDepreciacionNIIF", True))
			TxtVrResidualNiif.DataBindings.Add(New Binding("Text", LECTOR, "VrResidualNIIF", True))
			TxtVrDesmantelamientoNiif.DataBindings.Add(New Binding("Text", LECTOR, "VrDesmantelamientoNIIF", True))
            ChkDesmantelamiento.DataBindings.Add(New Binding("Checked", LECTOR, "DesmantelamientoNIIF", True))


            'Filtro por defecto del buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

			'Enlazar grid
			HgiGrid1.DataSource = LECTOR

			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)
            GetImagenesEncabezado()
            '
            FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
        HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
    End Sub

    ''' <summary>
    ''' Ordenar
    ''' </summary>
    ''' <param name="Campo"></param>
    ''' <param name="Asc"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
        Dim PAsc As String
        If Asc = 1 Then
            PAsc = " Asc"
        Else
            PAsc = " Desc"
        End If
        LECTOR.Sort = Campo & PAsc
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 2, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region


    
    Private Sub RgrMetodo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgrMetodo.SelectedIndexChanged
        Select Case RgrMetodo.SelectedIndex
            Case 0
                TblIndicador.TxtClave.Text = "0"
                TblIndicador.Enabled = False
                'LblUnidades.Text = "Meses"
            Case 1
                TblIndicador.Enabled = True
                'LblUnidades.Text = "Unidades"
            Case 2
                TblIndicador.TxtClave.Text = "0"
                TblIndicador.Enabled = False
                'LblUnidades.Text = "Porcentaje"
            Case Else


        End Select
    End Sub
    

    Private Sub ChkDesmantelamiento_CheckedChanged(sender As Object, e As EventArgs) Handles ChkDesmantelamiento.CheckedChanged

        ActivaDesmantelamiento()
    End Sub
    Private Sub ActivaDesmantelamiento()
        GrDesmantelamiento.Enabled = ChkDesmantelamiento.Checked
    End Sub
    Private Sub TxtVrActivo_EditValueChanged(sender As Object, e As EventArgs) Handles TxtVrActivo.EditValueChanged
        TxtVrLibro.Text = CStr(CInt(TxtVrActivo.Text) - CInt(TxtVrDepreciacion.Text))
    End Sub
    ''' <summary>
    ''' Graba la imagenes de los Activos.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CreaImagen()

        If dtImagen.Rows.Count = 0 Then
            Dim drG As DataRow = dtImagen.NewRow
            ' Le Asignamos un valor a la columna
            drG.Item("Empresa") = Cl_VariablesGlobales.EmpresaActual
            drG.Item("Tabla") = "TblConActivos"
            drG.Item("CodigoProducto") = HgiText1.Text
            drG.Item("Descripcion") = "Encabezado"
            drG.Item("Orden") = 0
            drG.Item("Archivo") = ""
            drG.Item("Imagen") = Cl_FuncionesBD.Imagen_Bytes(HgiImagen.PicFoto.Image)
            drG.Item("FechaAct") = Date.Now
            ' Añadimos la fila al objeto DataTable
            dtImagen.Rows.Add(drG)
        Else
            dtImagen.Rows(0)("Imagen") = Cl_FuncionesBD.Imagen_Bytes(HgiImagen.PicFoto.Image)
            dtImagen.Rows(0)("FechaAct") = Date.Now
        End If
        'se valda si se presiona el boton eliminar para grabar sin tener en cuenta la validación de la imagen nula.
        If HgiImagen.PicFoto.Image IsNot Nothing Or HgiImagen.EliminarImagen = True Then
            CmdImgEncabezado.GrabarGrid()
            HgiImagen.EliminarImagen = False
        End If
        ''CmdImgEncabezado.GrabarGrid()

    End Sub
    ''' <summary>
    ''' Carga la imagen principal asociadas al producto
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub GetImagenesEncabezado()
        Dim Sql As String = ""
        CmdImgEncabezado = New Cl_EjecutarSQL()
        Try

            If HgiText1.Text <> "" Then
                Sql = Cl_FuncionesBD.GetSqlTblImagenes(HgiText1.Text, 0, "TblConActivos")

                dtImagen = CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
                If dtImagen.Rows.Count > 0 Then
                    If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
                        HgiImagen.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
                    Else
                        HgiImagen.PicFoto.Image = Nothing
                    End If
                Else
                    HgiImagen.PicFoto.Image = Nothing
                End If


            End If
        Catch ex As Exception
            Me.Close()
        End Try
    End Sub
    Public Sub Guardar()
        'guarda el activo pero no recarga el formulario
        HgiNavegar1.Guardar(False)
        ' Guardar la imagen del activo
        CreaImagen()
        'Guardar el activo y recarga el formulario
        HgiNavegar1.Guardar(True)
    End Sub

    Public Sub Posicionar()
        GetImagenesEncabezado()
    End Sub

End Class