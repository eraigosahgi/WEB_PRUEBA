Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmMovCajas
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesPos As New CL_FuncionesPOS(Me)
   Public CMDCajas As Cl_EjecutarSQL
   Public CMDMovCajas As New Cl_EjecutarSQL
   Public StrSql As String
    Public dtcajas As DataTable
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi

   ''' <summary>
   ''' Load del formulario
   ''' </summary>
   ''' <param name="sender"></param>
   ''' <param name="e"></param>
   ''' <remarks></remarks>
   Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

       IdentificarTipoUsuario()
        HgiCTCaja.Focus()
        'PanelEstadoCaja.Visible = False
        ControlesActivar(0).pcontrol = Me.PanelEstadoCaja
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Gestion

        ControlesActivar(1).pcontrol = Me.DgrMovCaja1
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Gestion
        
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 4
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40212")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40212")

        End Select
        PanelEstadoCaja.Visible = PanelEstadoCaja.Enabled
        DgrMovCaja1.Visible = DgrMovCaja1.Enabled



    End Sub

          ''' <summary>
    ''' Con este metodo se verificara que tipo de usuario es para activar o desactivar las diferentes opciones
    ''' </summary>
    ''' <remarks></remarks>
   Private Sub IdentificarTipoUsuario()
        'Si el usuario es administrador
        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
            HgiCTCaja.Tabla = "TblCajas"
            HgiCTUsuario.TxtClave.Text = Cl_VariablesGlobales.Usuario.Usuario
            HgiCTUsuario.Enabled = True
        Else
            HgiCTCaja.Tabla = "TblCajasU"
            HgiCTUsuario.TxtClave.Text = Cl_VariablesGlobales.Usuario.Usuario
            HgiCTUsuario.Enabled = False
        End If
        HgiFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        HgiFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        HgiBtnAbrirCaja.Enabled = False
        HgiBtnCerrarCaja.Enabled = False
        HgiBtnRetiroParcial.Enabled = False
   End Sub

   ''' <summary>
   ''' Estado y datos de la caja actual
   ''' </summary>
   ''' <remarks></remarks>
	Private Sub GetEstadoCaja()

		CMDCajas = New Cl_EjecutarSQL(1)
		Try
			If HgiCTCaja.TxtClave.Text <> "" Then
				'Actualizar el estado de la caja
				'FuncionesPOS.SetEstadoCaja(HgiCTCaja.TxtClave.Text)
				dtcajas = Nothing
				dtcajas = FuncionesPos.GetEstadoCaja(HgiCTCaja.TxtClave.Text)
				If dtcajas.Rows.Count > 0 Then
					With dtcajas
						HgiChkEstado.Checked = CBool(.Rows(0)("Estado"))
						HgiTextBase.Text = .Rows(0)("Base").ToString
						TxtVentas.Text = .Rows(0)("Ventas").ToString
						HgiTextCreditos.Text = FuncionesPos.Credito.ToString
						TxtRecaudos.Text = .Rows(0)("Recaudos").ToString
						HgiTextRetiros.Text = .Rows(0)("Retiros").ToString
						TxtSaldo.Text = .Rows(0)("Saldo").ToString
						HgiFechaApertura.EditValue = .Rows(0)("FechaA")
						HoraA.EditValue = .Rows(0)("FechaA")
						HgiTextUsuarioA.Text = .Rows(0)("UsuarioA").ToString
						HgiFechaCierre.EditValue = .Rows(0)("FechaC")
						HoraC.EditValue = .Rows(0)("FechaC")
						HgiTextUsuarioC.Text = .Rows(0)("UsuarioC").ToString
					End With
					'Validar las operaciones 
					'Si esta cerrada
					If HgiChkEstado.Checked Then
						'Actualizar el estado de la caja
						FuncionesPos.SetEstadoCaja(HgiCTCaja.TxtClave.Text, 1)
						HgiBtnAbrirCaja.Enabled = False
						HgiBtnCerrarCaja.Enabled = True
						HgiBtnRetiroParcial.Enabled = True
					Else

						HgiBtnAbrirCaja.Enabled = True
						HgiBtnCerrarCaja.Enabled = False
						HgiBtnRetiroParcial.Enabled = False
					End If
				End If
			Else
				HgiBtnAbrirCaja.Enabled = False
				HgiBtnCerrarCaja.Enabled = False
				HgiBtnRetiroParcial.Enabled = False
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub

    ''' <summary>
    ''' Movimientos de la caja actual
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetMovimientosCaja()

        Try
            If HgiFechaI.Text <> "" And HgiFechaF.Text <> "" Then
                StrSql = "SELECT" & vbCrLf
                StrSql += "IntIdRegistroCaja as RegCaja" & vbCrLf
                StrSql += ",StrIdCaja as Caja" & vbCrLf
                StrSql += ",DatFechaA as FechaApertura" & vbCrLf
                StrSql += ",StrIdUsuarioA as UsuarioApertura" & vbCrLf
                StrSql += ",DatFechaC as FechaCierre" & vbCrLf
                StrSql += ",StrIdUsuarioC as UsuarioCierre" & vbCrLf
                StrSql += ",IntBase as Base" & vbCrLf
				StrSql += ",IntVentas as Ventas" & vbCrLf
				StrSql += ",IntRecaudos as Recaudos" & vbCrLf
				StrSql += "," & FuncionesPos.Credito.ToString & " as VentasCredito" & vbCrLf
                StrSql += ",IntRetiros as Retiros" & vbCrLf
                StrSql += ",IntSaldo as Saldo" & vbCrLf
                StrSql += ",IntEstado as Estado" & vbCrLf
                StrSql += "From TblMovimientosCaja" & vbCrLf
                StrSql += "WHERE DatFechaA BETWEEN '" & HgiFechaI.Text & " 00:00:00" & "' AND '" & HgiFechaF.Text & " 23:59:00'" & vbCrLf

                If HgiCTCaja.TxtClave.Text <> "" Then
                    StrSql += "And StrIdCaja ='" & HgiCTCaja.TxtClave.Text & "'" & vbCrLf
                End If

                If HgiCTUsuario.TxtClave.Text <> "" Then
                    StrSql += "and (StrIdUsuarioA='" & HgiCTUsuario.TxtClave.Text & "'" & vbCrLf
                    StrSql += "OR StrIdUsuarioC='" & HgiCTUsuario.TxtClave.Text & "')" & vbCrLf
                End If

                With DgrMovCaja1
                    .DataSource = Nothing
                    CMDMovCajas.ds = New DataSet
                    CMDMovCajas.AgregarTablaDataSet(StrSql, "MovCaja")

                    If CMDMovCajas.ds.Tables(0).Rows.Count > 0 Then
                        StrSql = "SELECT" & vbCrLf
                        StrSql += "IdDetReg as RegDetCaja" & vbCrLf
                        StrSql += ",IntIdRegCaja" & vbCrLf
                        StrSql += ",StrIdUsuario as Usuario" & vbCrLf
                        StrSql += ",DatFecha as Fecha" & vbCrLf
                        StrSql += ",IntDocumento as Doc" & vbCrLf
                        StrSql += ",IntTipo as TipoO" & vbCrLf
                        StrSql += ",IntValor as Valor" & vbCrLf
                        StrSql += ",StrObs as Obs" & vbCrLf
                        StrSql += "From TblDetalleMovCaja" & vbCrLf
                        CMDMovCajas.AgregarTablaDataSet(StrSql, "DetMovCaja")
                        Try
                            CMDMovCajas.ds.Relations.Add("Detalle", CMDMovCajas.ds.Tables("MovCaja").Columns("RegCaja"), CMDMovCajas.ds.Tables("DetMovCaja").Columns("IntIdRegCaja"))
                            .LevelTree.Nodes(0).RelationName = "Detalle"
                            Me.GridView1.ChildGridLevelName = "Detalle"
                            .ShowOnlyPredefinedDetails = True
                        Catch ex As Exception
                        End Try

                        .DataSource = CMDMovCajas.ds.Tables(0)
                        Me.GridView1.Columns("RegCaja").Visible = False
                        Me.GridView1.Columns("UsuarioApertura").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
                        Me.GridView1.Columns("UsuarioCierre").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
                        Me.GridView1.Columns("Base").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                        Me.GridView1.Columns("Base").DisplayFormat.FormatString = "n"
                        Me.GridView1.Columns("Ventas").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
						Me.GridView1.Columns("Ventas").DisplayFormat.FormatString = "n"
						Me.GridView1.Columns("Recaudos").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
						Me.GridView1.Columns("Recaudos").DisplayFormat.FormatString = "n"
                        Me.GridView1.Columns("Retiros").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
						Me.GridView1.Columns("Retiros").DisplayFormat.FormatString = "n"
						Me.GridView1.Columns("VentasCredito").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
						Me.GridView1.Columns("VentasCredito").DisplayFormat.FormatString = "n"
                        Me.GridView1.Columns("Saldo").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                        Me.GridView1.Columns("Saldo").DisplayFormat.FormatString = "n"
                        Me.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
                        Me.GridView1.BestFitColumns()
                        Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
                        Me.GridView1.OptionsBehavior.Editable = False
                        Me.GridView1.Columns("Estado").ColumnEdit = Me.RepositoryItemCheckEdit1
                        'Me.GridViewLevel1.Columns("TipoO").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadosCaja")

                    End If
                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

   Private Sub HgiCTCaja_Cambia(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiCTCaja.Cambia

    End Sub

   Private Sub HgiFechaI_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiFechaI.EditValueChanged
        GetMovimientosCaja()
    End Sub

   Private Sub HgiFechaF_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiFechaF.EditValueChanged
        GetMovimientosCaja()
    End Sub

   Private Sub HgiCTUsuario_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiCTUsuario.Cambia
        GetMovimientosCaja()
    End Sub

   Private Sub GridView1_MasterRowCollapsed(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventArgs) Handles GridView1.MasterRowCollapsed
FormatoDetalleGrid()
    End Sub

   Private Sub GridView1_MasterRowCollapsing(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.MasterRowCanExpandEventArgs) Handles GridView1.MasterRowCollapsing
            FormatoDetalleGrid()
    End Sub

   Private Sub GridView1_MasterRowExpanded(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventArgs) Handles GridView1.MasterRowExpanded
FormatoDetalleGrid()
    End Sub

   Private Sub GridViewLevel1_CustomDrawRowIndicator(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs) Handles GridView1.CustomDrawRowIndicator
Try
    Dim rowIndex As Integer = e.RowHandle
    If rowIndex >= 0 Then
       rowIndex += 1
       e.Info.DisplayText = rowIndex.ToString()
    End If
Catch ex As Exception

End Try

End Sub

   Private Sub HgiBtnAbrirCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnAbrirCaja.Click
GenerarOperacion(0)
End Sub

    Private Sub GenerarOperacion(ByVal operacion As Integer)
        Try

        
            If operacion = 1 Then
                'If CInt(HgiTextSaldo.Text) = 0 Then
                If CDbl(TxtSaldo.EditValue) = 0 Then
                    Cl_FuncionesForms.MensajeAdvertencia("No hay saldo para realizar retiros")
                    Exit Sub
                End If
            End If

            Dim FrmAbrirCajas As New FrmAbrirCaja(1)
            FrmAbrirCajas.IdCaja = HgiCTCaja.TxtClave.Text
            FrmAbrirCajas.Operacion = operacion
            FrmAbrirCajas.ShowDialog()
            GetEstadoCaja()
            GetMovimientosCaja()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

   Private Sub HgiBtnRetiroParcial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnRetiroParcial.Click
       GenerarOperacion(1)
End Sub

   Private Sub HgiBtnCerrarCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnCerrarCaja.Click
     GenerarOperacion(2)
End Sub

   Private Sub GridView1_MasterRowExpanding(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.MasterRowCanExpandEventArgs) Handles GridView1.MasterRowExpanding
FormatoDetalleGrid()
    End Sub

   Private Sub FormatoDetalleGrid()
        'Grid del 1er nivel
        Try
           Me.GridViewLevel1.Columns("IntIdRegCaja").Visible = False
           Me.GridViewLevel1.Columns("RegDetCaja").Visible = False
            Me.GridViewLevel1.Columns("Usuario").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
           Me.GridViewLevel1.Columns("Valor").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
           Me.GridViewLevel1.Columns("Valor").DisplayFormat.FormatString = "n"
            Me.GridViewLevel1.Columns("TipoO").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadosCaja", 2)
           Me.GridViewLevel1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
           Me.GridViewLevel1.BestFitColumns()
           Me.GridViewLevel1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
           Me.GridViewLevel1.OptionsBehavior.Editable = False
      Catch ex As Exception
      End Try


End Sub

   Private Sub GridView1_MasterRowGetChildList(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.MasterRowGetChildListEventArgs) Handles GridView1.MasterRowGetChildList
       ' FormatoDetalleGrid()
    End Sub

   Private Sub GridView1_RowClick(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles GridView1.RowClick
FormatoDetalleGrid()
    End Sub

   Private Sub GridViewLevel1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridViewLevel1.GotFocus
        FormatoDetalleGrid()
    End Sub

    Private Sub HgiCTCaja_TeclaEnter(Sender As Object) Handles HgiCTCaja.TeclaEnter
        Dim Cajasusuario As DataTable
        Dim j As Integer
        Dim PermisoCaja As Boolean = False
        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
            PermisoCaja = True
            FuncionesPos.SetEstadoCaja(HgiCTCaja.TxtClave.Text, 1)
            GetEstadoCaja()
            GetMovimientosCaja()

        Else
            Cajasusuario = FuncionesPos.CajasUsuario
            For j = 0 To Cajasusuario.Rows.Count - 1
                If Convert.ToString(Cajasusuario.Rows(j)("Caja")) = HgiCTCaja.TxtClave.Text Then
                    FuncionesPos.SetEstadoCaja(HgiCTCaja.TxtClave.Text, 1)
                    GetEstadoCaja()
                    GetMovimientosCaja()
                    PermisoCaja = True
                    Exit Sub
                End If
            Next
        End If
        If PermisoCaja = False Then
            Cl_FuncionesForms.MensajeAdvertencia("El Usuario no tiene permisos sobre la caja seleccionada.")
        End If
    End Sub
End Class