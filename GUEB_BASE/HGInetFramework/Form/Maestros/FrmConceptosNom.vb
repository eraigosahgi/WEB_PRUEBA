Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmConceptosNom
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDLiquidablesEmp As Cl_EjecutarSQL
    Public CMDNoLiquidables As Cl_EjecutarSQL
    Public CMD3 As Cl_EjecutarSQL
    Public CMD4 As Cl_EjecutarSQL
    Public CMD5 As Cl_EjecutarSQL
    Public Rdestino1 As DataRow
    Public Rdestino2 As DataRow
    Public Rorigen As DataRowView
    Public Rorigen2 As DataRow
    Public SQL As String
    Public LECTOR As BindingSource
    Dim LokEmpleado As HgiLoockup


#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LokEmpleado = Cl_Funciones.GetHgiLookup("TblEmpleados", 2)
        'se oculta el cbo del combo tabla de los conceptos dian caso 609874
        TblConceptoNomDian.CboDatos.Visible = False
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Conceptos"
        'HgiText1.P_Tabla = "TblConceptosNom"
        SQL += "SELECT" & vbCrLf
        SQL += "StrIdConcepto as Codigo" & vbCrLf
        SQL += ",StrDescripcion as Descripcion" & vbCrLf
        SQL += ",IntTipoConcepto as Tipo" & vbCrLf
        SQL += ",IntFormaLiquida as TipoLiq" & vbCrLf
        SQL += ",IntValorBase as ValorBase" & vbCrLf
        SQL += ",IntRecargo as Porcentaje" & vbCrLf
        SQL += ",IntValor as Valor" & vbCrLf
        SQL += ",IntBase as Base" & vbCrLf
        SQL += ",IntCtaCte as CtaCte" & vbCrLf
        SQL += ",IntControlSaldo as ControlSaldo" & vbCrLf
        SQL += ",IntRestaHorasBase as RestaHorasBase" & vbCrLf
        'SQL += ",IntGenDeduccion as GenDeduccion" & vbCrLf
        SQL += ",IntLiquidaPorEmpleado as PorEmpleado" & vbCrLf
        SQL += ",StrUnidad as Unidad" & vbCrLf
        SQL += ",StrGrupoUGPP as GrupoUGPP" & vbCrLf
        SQL += ",StrConceptoDed as ConceptoAux" & vbCrLf
        SQL += ",StrProducto as Producto" & vbCrLf
        SQL += ",IntPeriodicidad as Periodo" & vbCrLf
        SQL += ",IntPrioridad as Prioridad" & vbCrLf
        SQL += ",IntGrupo as Grupo" & vbCrLf
        SQL += ",StrPeriodicidad as Periodicidad" & vbCrLf
        SQL += ",IntTipoAusentismo as TipoAusentismo" & vbCrLf
        SQL += ",IntOperacionHoras as OperacionHoras" & vbCrLf
        SQL += ",IntOperacion as Operacion" & vbCrLf
        SQL += ",IntHaceBase1 as Cesantias" & vbCrLf
        SQL += ",IntHaceBase2 as Primas" & vbCrLf
        SQL += ",IntHaceBase3 as Vacaciones" & vbCrLf
        SQL += ",IntHaceBase4 as Salud" & vbCrLf
        SQL += ",IntHaceBase5 as BaseRf" & vbCrLf
        SQL += ",IntHaceBase6 as VacacionesLiq" & vbCrLf
        SQL += ",IntHaceBase7 as Pension" & vbCrLf
        SQL += ",IntHaceBase8 as Riesgos" & vbCrLf
        SQL += ",IntHaceBase9 as CCF" & vbCrLf
        SQL += ",IntHaceBase10 as Parafiscales" & vbCrLf
        SQL += ",IntHaceBase11 as NoIBC" & vbCrLf

		SQL += ",IntHaceBaseFestivos as HaceBaseFestivos" & vbCrLf
		SQL += ",IntHaceBaseOtrosIBC as OtrosIBC" & vbCrLf

        SQL += ",IntHaceBaseH1 as HEG" & vbCrLf
        SQL += ",IntHaceBaseH2 as HLM" & vbCrLf
        SQL += ",IntHaceBaseH3 as HAT" & vbCrLf
        SQL += ",IntHaceBaseH5 as HLNR" & vbCrLf
        SQL += ",IntHaceBaseH6 as HAUS" & vbCrLf
        SQL += ",IntHaceBaseH4 as HSalud" & vbCrLf
        SQL += ",IntHaceBaseH7 as HPension" & vbCrLf
        SQL += ",IntHaceBaseH8 as HRiesgos" & vbCrLf
        SQL += ",IntHaceBaseH9 as HCCF" & vbCrLf
		SQL += ",IntHaceBaseH10 as HParafiscales" & vbCrLf
        SQL += ",IntHaceBaseH11 as HLR" & vbCrLf
        SQL += ",IntPorcentajeBase as PorcentajeBase" & vbCrLf
        SQL += ",IntPorBaseParaFiscales As PorBaseParaFiscales" & vbCrLf
		'Descripcion No IBC
		SQL += ",StrDescripcionPago as DescripcionPago" & vbCrLf
		SQL += ",StrBeneficiarioPago as BeneficiarioPago" & vbCrLf

        SQL += ",IntEstado as Estado" & vbCrLf
        SQL += ", StrCodigoDian As CodigoDIAN " & vbCrLf
        SQL += "From TblConceptosNom"

		CMD = New Cl_EjecutarSQL(1)
		CMDLiquidablesEmp = New Cl_EjecutarSQL(1)
		CMDNoLiquidables = New Cl_EjecutarSQL(1)
		CMD3 = New Cl_EjecutarSQL(1)
		CMD4 = New Cl_EjecutarSQL(1)
		CMD5 = New Cl_EjecutarSQL(1)

		CMD4.da.DeleteCommand = CMD4.SqlDelete
		CMD4.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@StrConceptoPPal", SqlDbType.NVarChar, 50, "Concepto"))
		CMD4.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@StrConceptoLiq", SqlDbType.NVarChar, 50, "ConceptoLiq"))
		CMD4.SqlDelete.CommandText = "Delete From TblLiqConceptos " & _
			 " Where StrConceptoPPal=@StrConceptoPPal and StrConceptoLiq=@StrConceptoLiq"

		CMD4.da.InsertCommand = CMD4.SqlInsert
		CMD4.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@StrConceptoPPal", SqlDbType.NVarChar, 50, "Concepto"))
		CMD4.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@StrConceptoLiq", SqlDbType.NVarChar, 50, "ConceptoLiq"))
        CMD4.SqlInsert.CommandText = "Insert Into TblLiqConceptos (StrConceptoPPal, StrConceptoLiq) Values(@StrConceptoPPal,@StrConceptoLiq)"

        CMD4.da.DeleteCommand = CMD4.SqlDelete
		CMD4.da.InsertCommand = CMD4.SqlInsert



		LECTOR = New BindingSource

		Try

			LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()
            'Enlace de datos
            '-------------------------
            'Pestaña General
            '--------------------------
            CMD.ds.Tables(0).Columns("Estado").DefaultValue = 1
            CMD.ds.Tables(0).Columns("Tipo").DefaultValue = 1
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
			HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
            TblConceptoNomDian.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CodigoDIAN", True))

            With CboTipo1
				.DataBindings.Add("EditValue", LECTOR, "Tipo", True)
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoConcepto")
                .Inicializa1()

			End With

			With CboValorBase
				.DataBindings.Add("EditValue", LECTOR, "ValorBase", True)
			End With


            With CboMTipoLiquida
                
                .DataBindings.Add("EditValue", LECTOR, "TipoLiq", True)
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoLiquidacion")
                .Inicializa1()
               
                .Properties.Columns(2).Caption = "Orden"
                '.Properties.Columns(0).AllowSort = DevExpress.Utils.DefaultBoolean.True
                '.Properties.Columns(0).SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
                .Properties.SortColumnIndex = .Properties.Columns.IndexOf(.Properties.Columns(1))

                
            End With

            TxtPorcentaje1.DataBindings.Add(New Binding("EditValue", LECTOR, "Porcentaje", True))
            TxtPorcentajeBase.DataBindings.Add(New Binding("EditValue", LECTOR, "PorcentajeBase", True))
            HgiTextValor.DataBindings.Add(New Binding("Text", LECTOR, "Valor", True))
            HgiTextBase.DataBindings.Add(New Binding("Text", LECTOR, "Base", True))
            TblGrupoUGPP.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "GrupoUGPP", True))
            TblUnidad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Unidad", True))
            TblConceptoAux.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "ConceptoAux", True))
            TblProductos.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Producto", True))
            'TblCuenta.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Cuenta", True))
            HgiTextPeriodo.DataBindings.Add(New Binding("Text", LECTOR, "Periodo", True))
            SpinPrioridad.DataBindings.Add(New Binding("Value", LECTOR, "Prioridad", True))
            With CboPeriodicidad
                .DataBindings.Add("EditValue", LECTOR, "Periodicidad", True)
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Descripcion"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("Periodicidad")

                .Inicializa1()
                





                


            End With
            With CboGrupo
                .DataBindings.Add("EditValue", LECTOR, "Grupo", True)
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("GrupoLiquidacion")
                .Inicializa1()


            End With
            With CboTipoAusentismo
                .DataBindings.Add("EditValue", LECTOR, "TipoAusentismo", True)
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoAusentismo")
                .Inicializa1()

            End With
            RgOperacionHoras.DataBindings.Add(New Binding("EditValue", LECTOR, "OperacionHoras", True))
            RgOperacion.DataBindings.Add(New Binding("EditValue", LECTOR, "Operacion", True))


            ChkCtaCorriente1.DataBindings.Add(New Binding("Checked", LECTOR, "CtaCte", True))
            ChkControlSaldo.DataBindings.Add(New Binding("Checked", LECTOR, "ControlSaldo", True))
            ChkRestaHorasBase.DataBindings.Add(New Binding("Checked", LECTOR, "RestaHorasBase", True))
            'ChkGeneraDed.DataBindings.Add(New Binding("Checked", LECTOR, "GenDeduccion", True))
            ChkPorEmpleado.DataBindings.Add(New Binding("Checked", LECTOR, "PorEmpleado", True))
            ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
            '--------------------------
            'Pestaña Bases
            '--------------------------

            ChkPension.DataBindings.Add(New Binding("Checked", LECTOR, "Pension", True))
            ChkSalud.DataBindings.Add(New Binding("Checked", LECTOR, "Salud", True))
            ChkRiesgos.DataBindings.Add(New Binding("Checked", LECTOR, "Riesgos", True))
            ChkParaFiscales.DataBindings.Add(New Binding("Checked", LECTOR, "Parafiscales", True))
            ChkCCF.DataBindings.Add(New Binding("Checked", LECTOR, "CCF", True))

            ChkCesantias.DataBindings.Add(New Binding("Checked", LECTOR, "Cesantias", True))
            ChkPrimas.DataBindings.Add(New Binding("Checked", LECTOR, "Primas", True))
            ChkVacaciones.DataBindings.Add(New Binding("Checked", LECTOR, "Vacaciones", True))
            ChkVacLiq.DataBindings.Add(New Binding("Checked", LECTOR, "VacacionesLiq", True))
            ChkBaseRF.DataBindings.Add(New Binding("Checked", LECTOR, "BaseRf", True))
			ChkBaseFestivos.DataBindings.Add(New Binding("Checked", LECTOR, "HaceBaseFestivos", True))
            ChkOtrosIbc.DataBindings.Add(New Binding("Checked", LECTOR, "OtrosIBC", True))
            ChkNoIbc.DataBindings.Add(New Binding("Checked", LECTOR, "NoIBC", True))

            ChkHPension.DataBindings.Add(New Binding("Checked", LECTOR, "HPension", True))
            ChkHSalud.DataBindings.Add(New Binding("Checked", LECTOR, "HSalud", True))
            ChkHRiesgos.DataBindings.Add(New Binding("Checked", LECTOR, "HRiesgos", True))
            ChkHParaFiscales.DataBindings.Add(New Binding("Checked", LECTOR, "HParafiscales", True))
            ChkHCCF.DataBindings.Add(New Binding("Checked", LECTOR, "HCCF", True))

            ChkHEG.DataBindings.Add(New Binding("Checked", LECTOR, "HEG", True))
            ChkHLM.DataBindings.Add(New Binding("Checked", LECTOR, "HLM", True))
            ChkHAT.DataBindings.Add(New Binding("Checked", LECTOR, "HAT", True))
            ChkHLNR.DataBindings.Add(New Binding("Checked", LECTOR, "HLNR", True))
            ChkHAUS.DataBindings.Add(New Binding("Checked", LECTOR, "HAUS", True))
            ChkHLR.DataBindings.Add(New Binding("Checked", LECTOR, "HLR", True))
            TxtPorBaseParaFiscales.DataBindings.Add(New Binding("EditValue", LECTOR, "PorBaseParaFiscales", True))
            'Descripcion No IBC
            TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "DescripcionPago", True))
            TxtBeneficiario.DataBindings.Add(New Binding("Text", LECTOR, "BeneficiarioPago", True))



            'Filtro por Defecto del Buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

            'Enlazar grid de datalle
            HgiGrid1.DataSource = LECTOR


            Me.RepositoryItemLookUpEdit1.DisplayMember = "Descripcion"
            Me.RepositoryItemLookUpEdit1.ValueMember = "Codigo"
            Me.RepositoryItemLookUpEdit1.DataSource = Cl_Funciones.GetDatosFijos("TipoLiquidacion")
            Me.RepositoryItemLookUpEdit1.PopulateColumns()
            Me.RepositoryItemLookUpEdit1.Columns(0).Visible = False
            Me.RepositoryItemLookUpEdit1.Columns(2).Visible = False
            HgiGrid1.GridView1.Columns("TipoLiq").ColumnEdit = Me.RepositoryItemLookUpEdit1


            Me.RepositoryItemLookUpEdit2.DisplayMember = "Descripcion"
            Me.RepositoryItemLookUpEdit2.ValueMember = "Codigo"
            Me.RepositoryItemLookUpEdit2.DataSource = Cl_Funciones.GetDatosFijos("GrupoLiquidacion")
            Me.RepositoryItemLookUpEdit2.PopulateColumns()
            Me.RepositoryItemLookUpEdit2.Columns(0).Visible = False
            Me.RepositoryItemLookUpEdit2.Columns(2).Visible = False
            HgiGrid1.GridView1.Columns("Grupo").ColumnEdit = Me.RepositoryItemLookUpEdit2

            Me.RepositoryItemLookUpEdit2.DisplayMember = "Descripcion"
            Me.RepositoryItemLookUpEdit2.ValueMember = "Codigo"
            Me.RepositoryItemLookUpEdit2.DataSource = Cl_Funciones.GetDatosFijos("TipoConcepto")
            Me.RepositoryItemLookUpEdit2.PopulateColumns()
            Me.RepositoryItemLookUpEdit2.Columns(0).Visible = False
            Me.RepositoryItemLookUpEdit2.Columns(2).Visible = False
            HgiGrid1.GridView1.Columns("Tipo").ColumnEdit = Me.RepositoryItemLookUpEdit2


            GetEmpleados()
            GetNoLiquidables()


            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()


            FormatoGrid()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub

    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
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
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub


    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub


    Public Sub Guardar()
        Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)
        If Cl_VariablesGlobales.ValidaCampos Then
            HgiNavegar1.Guardar()
            CMDLiquidablesEmp.GrabarGrid()
            CMDNoLiquidables.GrabarGrid()
            GuardarConceptos()
        Else
            Cl_FuncionesForms.MensajeCritico( "Hay Campos que no cumplen los criterios")
        End If
    End Sub
    Public Sub Editar()
        HgiNavegar1.Editar()
    End Sub
    Public Sub Nuevo()
        'HgiGridEmpleados.DataSource = Nothing
        HgiNavegar1.Nuevo()
        MuestaOpciones()
    End Sub

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        GetEmpleados()
        GetNoLiquidables()
        GetConceptosOrigen()
        GetConceptosLiquida()
        Try
            TblConceptoNomDian.CampoClave1 = CboTipo1.EditValue.ToString
        Catch ex As Exception
            TblConceptoNomDian.CampoClave1 = "1"
        End Try

    End Sub

    Private Sub BtnAgregarCon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAgregarCon.Click
        AgregarUnConceptos()
    End Sub

    Private Sub BtnAgregarTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAgregarTodos.Click
        AgregarTodosConceptos()
    End Sub

    Private Sub BtnQuitarCon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuitarCon.Click
        QuitarUnConceptos()
    End Sub

    Private Sub BtnQuitarTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuitarTodos.Click
        QuitarTodosConceptos()
    End Sub

    Private Sub ListBoxOrigen_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles LstBoxOrigen.MouseDoubleClick
        AgregarUnConceptos()
    End Sub
    Private Sub ListBoxDestino_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles LstBoxDestino.MouseDoubleClick
        QuitarUnConceptos()
    End Sub

    Private Sub HgiCMTipoLiquida_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboMTipoLiquida.EditValueChanged
        MuestaOpciones()
    End Sub

    Private Sub GetEmpleados()
        Try
            With DgrLiquidablesEmp

                If HgiText1.Text <> "" Then
                    SQL = "SELECT" & vbCrLf
                    SQL += "StrConcepto as Concepto" & vbCrLf
                    SQL += ",StrEmpleado as Empleado" & vbCrLf

                    SQL += "From TblConceptoEmpleado" & vbCrLf
                    SQL += "WHERE StrConcepto ='" & HgiText1.Text & "'"
                    .DataSource = Nothing
                    .DataSource = CMDLiquidablesEmp.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

                    CMDLiquidablesEmp.ds.Tables("TB1").Columns("Concepto").DefaultValue = HgiText1.Text
                    '.GridView1.Columns("Concepto").Visible = False
                    .GridView1.Columns("Concepto").Width = 10
                    '.GridView1.Columns("Empleado").ColumnEdit = LokEmpleado
                    .GridView1.Columns("Empleado").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEmpleados", 2)
                    .GridView1.Columns("Empleado").Width = 200
                    .GridView1.Columns("Empleado").Tag = "TblEmpleados"


                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub GetNoLiquidables()
        Try
			With DgrNoLiquidables

				If HgiText1.Text <> "" Then
					SQL = "SELECT" & vbCrLf
					SQL += "StrConcepto as Concepto" & vbCrLf
					SQL += ",StrRegimen as Regimen" & vbCrLf
					SQL += ",StrCargo as Cargo" & vbCrLf
					SQL += ",StrSucursal as Sucursal" & vbCrLf
					SQL += ",StrCCosto as CCosto" & vbCrLf
					SQL += ",StrSubCCosto as SubCCosto" & vbCrLf
					SQL += ",StrEmpleado as Empleado" & vbCrLf
					SQL += "From TblNoLiquidables" & vbCrLf
					SQL += "WHERE StrConcepto ='" & HgiText1.Text & "'"
					.DataSource = Nothing
					.DataSource = CMDNoLiquidables.SelectSqlDataSet(SQL, "TB1").Tables("TB1")

					CMDNoLiquidables.ds.Tables("TB1").Columns("Concepto").DefaultValue = HgiText1.Text
					.GridView1.Columns("Concepto").Visible = False
					.GridView1.Columns("Regimen").Tag = "TblRegimenLab"
					.GridView1.Columns("Empleado").Tag = "TblEmpleados"
					.GridView1.Columns("Cargo").Tag = "TblCargos"
					.GridView1.Columns("Sucursal").Tag = "TblSucursales"
					.GridView1.Columns("CCosto").Tag = "TblCCosto"
					.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
				End If
			End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Carga los conceptos de liq
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetConceptosOrigen()
        Try
            If HgiText1.Text <> "" Then
                SQL = "SELECT" & vbCrLf
                SQL += "StrIdConcepto as Concepto,"
                SQL += "StrIdConcepto + '  ' + StrDescripcion as Descripcion" & vbCrLf
                SQL += "From TblConceptosNom" & vbCrLf
                SQL += "Where StrIdConcepto not in(" & vbCrLf
                SQL += "Select StrConceptoLiq From TblLiqConceptos" & vbCrLf
                SQL += "Where StrConceptoPPal ='" & HgiText1.Text & "')" & vbCrLf
                SQL += "Order By StrIdConcepto " & vbCrLf
                LstBoxOrigen.DataSource = Nothing
                LstBoxOrigen.DataSource = CMD3.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
                LstBoxOrigen.DisplayMember = "Descripcion"
                LstBoxOrigen.ValueMember = "Concepto"
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub

    ''' <summary>
    ''' Carga los Conceptos de liquidación
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetConceptosLiquida()
        Try
            If HgiText1.Text <> "" Then
                SQL = "Select" & vbCrLf
                SQL += "StrConceptoPPal as Concepto," & vbCrLf
                SQL += "StrConceptoLiq as ConceptoLiq," & vbCrLf
                SQL += "StrConceptoLiq + ' ' + StrDescripcion as Descripcion" & vbCrLf
                SQL += "From TblLiqConceptos" & vbCrLf
                SQL += "Inner Join TblConceptosNom" & vbCrLf
                SQL += "on TblConceptosNom.StrIdConcepto = TblLiqConceptos.StrConceptoLiq" & vbCrLf
                SQL += "WHERE StrConceptoPPal ='" & HgiText1.Text & "'" & vbCrLf
                SQL += "Order by  strConceptoLiq" & vbCrLf
                LstBoxDestino.DataSource = Nothing
                LstBoxDestino.DataSource = CMD4.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
                LstBoxDestino.DisplayMember = "Descripcion"
                LstBoxDestino.ValueMember = "ConceptoLiq"
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try

    End Sub

    ''' <summary>
    ''' Guarda los conceptos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GuardarConceptos()
        Try
            If CMD4.ds.HasChanges Then
                CMD4.AbrirConexionSQL(True)
                CMD4.da.DeleteCommand = CMD4.SqlDelete
                CMD4.da.InsertCommand = CMD4.SqlInsert
                CMD4.SqlInsert.Connection = CMD4.objconexionSQL
                CMD4.SqlDelete.Connection = CMD4.objconexionSQL
                CMD4.da.Update(CMD4.ds, "Tb1")
                CMD4.CerrarConexionSQL()
            End If
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' Agregar un concepto
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub AgregarUnConceptos()
        Try
            Rorigen = CType(LstBoxOrigen.SelectedItem, DataRowView)
            Rdestino1 = CMD4.ds.Tables("TB1").NewRow
            Rdestino1("Concepto") = HgiText1.Text.ToString
            Rdestino1("ConceptoLiq") = Rorigen("Concepto")
            Rdestino1("Descripcion") = Rorigen("Descripcion")
            CMD4.ds.Tables("TB1").Rows.Add(Rdestino1)
            CMD3.ds.Tables("TB1").Rows.RemoveAt(LstBoxOrigen.SelectedIndex)
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' Agragar todos los conceptos.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub AgregarTodosConceptos()
        Try
            Dim i As Integer = 0
            For i = 0 To CMD3.ds.Tables("TB1").Rows.Count - 1
                Rorigen2 = CMD3.ds.Tables("TB1").Rows(i)
                Rdestino1 = CMD4.ds.Tables("TB1").NewRow
                Rdestino1("Concepto") = HgiText1.Text.ToString
                Rdestino1("ConceptoLiq") = Rorigen2("Concepto")
                Rdestino1("Descripcion") = Rorigen2("Descripcion")
                CMD4.ds.Tables("tb1").Rows.Add(Rdestino1)
                CMD3.ds.Tables("TB1").Rows(i).Delete()
            Next
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Quitar un concepto
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub QuitarUnConceptos()
        Try
            Dim ractiva As DataRowState
            Rorigen = CType(LstBoxDestino.SelectedItem, DataRowView)
            ractiva = Rorigen.Row().RowState
            Rdestino2 = CMD3.ds.Tables("TB1").NewRow
            Rdestino2("Concepto") = Rorigen("Concepto")
            Rdestino2("Descripcion") = Rorigen("Descripcion")
            CMD3.ds.Tables("TB1").Rows.Add(Rdestino2)
            CMD4.ds.Tables("TB1").Rows(LstBoxDestino.SelectedIndex).Delete()
            Me.GuardarConceptos()
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Quitar todos los conceptos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub QuitarTodosConceptos()
        Try
            Dim i As Integer = 0
            For i = 0 To CMD4.ds.Tables("TB1").Rows.Count - 1
                Rorigen2 = CMD4.ds.Tables("TB1").Rows(i)
                Rdestino1 = CMD3.ds.Tables("TB1").NewRow
                Rdestino1("Concepto") = Rorigen2("Concepto")
                Rdestino1("Descripcion") = Rorigen2("Descripcion")
                CMD3.ds.Tables("TB1").Rows.Add(Rdestino1)
                CMD4.ds.Tables("TB1").Rows(i).Delete()
            Next
            Me.GuardarConceptos()
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Muestra opciones
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MuestaOpciones()
        Dim IntTipoLiquidacion1 As Integer
        LblBase.Visible = False
        HgiTextBase.Visible = False
        LblPorcentaje.Visible = False
        TxtPorcentaje1.Visible = False
        CboValorBase.Visible = False
        LblValorBase.Visible = False
        LblValor.Visible = False
        HgiTextValor.Visible = False
        BtnAgregarCon.Visible = False
        BtnAgregarTodos.Visible = False
        BtnQuitarCon.Visible = False
        BtnQuitarTodos.Visible = False

        Try
            IntTipoLiquidacion1 = CInt(CboMTipoLiquida.EditValue)
        Catch ex As Exception
            IntTipoLiquidacion1 = 0
        End Try


        Select Case IntTipoLiquidacion1
            Case 1
			Case 2, 14, 23
				LblValor.Visible = True
				HgiTextValor.Visible = True
				LblBase.Visible = True
				HgiTextBase.Visible = True
            Case 3, 21, 24
                Lblporcentaje.Visible = True
                TxtPorcentaje1.Visible = True
            Case 4
                Lblporcentaje.Visible = True
                TxtPorcentaje1.Visible = True
            Case 5
            Case 6, 13
                Lblporcentaje.Visible = True
                TxtPorcentaje1.Visible = True
                LblBase.Visible = True
                HgiTextBase.Visible = True
			Case 7, 12, 16, 20
				Lblporcentaje.Visible = True
				TxtPorcentaje1.Visible = True
            Case 8
                LblValor.Visible = True
                HgiTextValor.Visible = True
                Lblporcentaje.Visible = True
                TxtPorcentaje1.Visible = True
            Case 10, 17
                LblValor.Visible = True
                HgiTextValor.Visible = True
                LblBase.Visible = True
                HgiTextBase.Visible = True
			Case 22
				LblBase.Visible = True
				HgiTextBase.Visible = True
				Lblporcentaje.Visible = True
				TxtPorcentaje1.Visible = True

		End Select

        Select Case IntTipoLiquidacion1
            Case 2, 3, 6, 9, 10, 17, 21, 22, 23, 24
                LstBoxDestino.Visible = True
                LstBoxOrigen.Visible = True
                LblporcentajeBase.Visible = True
                TxtPorcentajeBase.Visible = True
                BtnAgregarCon.Visible = True
                BtnAgregarTodos.Visible = True
                BtnQuitarCon.Visible = True
                BtnQuitarTodos.Visible = True
            Case Else
                LstBoxDestino.Visible = False
                LstBoxOrigen.Visible = False
                LblporcentajeBase.Visible = False
                TxtPorcentajeBase.Visible = False
                BtnAgregarCon.Visible = False
                BtnAgregarTodos.Visible = False
                BtnQuitarCon.Visible = False
                BtnQuitarTodos.Visible = False

        End Select
        Select Case IntTipoLiquidacion1
            Case 7, 16
                With CboValorBase
                    .Properties.DataSource = Cl_Funciones.GetDatosFijos("ValorBaseConceptoNom")
                End With
            Case 18
                'With CboValorBase
                '.Properties.DataSource = Cl_Funciones.GetDatosFijos("ValorBaseConceptoNomRF")
                'End With

        End Select
        Select Case IntTipoLiquidacion1
            Case 7, 16

                With CboValorBase
                    .Properties.DisplayMember = "Descripcion"
                    .Properties.ValueMember = "Codigo"

                    .Inicializa1()

                End With
                CboValorBase.Visible = True
                LblValorBase.Visible = True


            Case Else


        End Select

    End Sub
#End Region


    Private Sub DgrNoLiquidables_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrNoLiquidables.Click
        CMDNoLiquidables.GrabarGrid()



    End Sub

    

    Private Sub DgrEmpleados_Guardar(ByVal sender As Object) Handles DgrLiquidablesEmp.Guardar
        CMDLiquidablesEmp.GrabarGrid()
    End Sub

    Private Sub PanelGeneral_Paint(sender As Object, e As PaintEventArgs) Handles PanelGeneral.Paint

    End Sub

    Private Sub CboTipo1_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipo1.EditValueChanged
        Try
            TblConceptoNomDian.CampoClave1 = CboTipo1.EditValue.ToString
        Catch ex As Exception
            TblConceptoNomDian.CampoClave1 = "1"
        End Try
    End Sub

    Private Sub TblConceptoNomDian_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblConceptoNomDian.Validating
        Try
            TblConceptoNomDian.CampoClave1 = CboTipo1.EditValue.ToString
        Catch ex As Exception
            TblConceptoNomDian.CampoClave1 = "1"
        End Try
    End Sub

    Private Sub TblConceptoNomDian_TabIndexChanged(sender As Object, e As EventArgs) Handles TblConceptoNomDian.TabIndexChanged
        Try
            TblConceptoNomDian.CampoClave1 = CboTipo1.EditValue.ToString
        Catch ex As Exception
            TblConceptoNomDian.CampoClave1 = "1"
        End Try
    End Sub
End Class
