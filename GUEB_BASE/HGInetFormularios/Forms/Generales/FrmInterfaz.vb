Imports FworkHgi
Public Class FrmInterfaz

    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        TblTabla.Properties.Items.Clear()

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                CargaTerceros()
                CargaProductos()
                CargaTransacciones()
                CargaComprobantes()
                CargaPlanContable()
                If Cl_VariablesGlobales.IdEdicion = 3 Then
                    CargaPH()
                    CargaCrm()
                End If

            Case 2
                CargaTerceros()
                CargaComprobantes()
                CargaPlanContable()
                CargaActivosFijos()
            Case 3
                CargaEmpleados()
                CargaConceptosNom()
                CargaComprobantes()
                CargaPlanContable()
            Case 4
                CargaTerceros()
                CargaProductos()
                CargaTransacciones()
                CargaPlanContable()

            Case Else
                Me.Close()

        End Select
    End Sub
    Private Sub CargaTerceros()
        With TblTabla.Properties.Items
            .Add("Terceros")
            .Add("Ciudades")
            If Cl_VariablesGlobales.IdEdicion >= 1 Then
                .Add("TerParametro1")
                .Add("TerParametro2")
                .Add("Vendedores")
                .Add("Entidades")
                .Add("TiposTercero")
                .Add("Zonas")
                .Add("ActividadEco")
                .Add("Barrios")
                .Add("Sectores")
                .Add("Clases")
                .Add("Contactos")
            End If

        End With

    End Sub
    Private Sub CargaEmpleados()
        With TblTabla.Properties.Items
            .Add("Empleados")
            .Add("EmpleadosContratos")
            .Add("Entidades")
            .Add("Ciudades")
            .Add("Zonas")
        End With

    End Sub
    
    Private Sub CargaProductos()
        With TblTabla.Properties.Items
            .Add("Productos")
            .Add("MaximoMinimo")
            .Add("Presentacion")
            .Add("ProdParametro1")
            .Add("ProductosTercero")
			.Add("Lotes")
		End With
	End Sub
    Private Sub CargaConceptosNom()
        With TblTabla.Properties.Items
            .Add("ConceptosNom")
            .Add("ParametrizacionNom")
        End With
    End Sub
    Private Sub CargaTransacciones()
        With TblTabla.Properties.Items
            .Add("Transacciones")
            If Cl_VariablesGlobales.IdEdicion >= 1 Then
                .Add("ParametrizacionContable")
                .Add("ConceptosPago")
            End If

        End With
    End Sub
    Private Sub CargaPH()
        With TblTabla.Properties.Items
            .Add("Locales")
            .Add("FacturaSerie")
        End With
    End Sub
    Private Sub CargaPlanContable()
        With TblTabla.Properties.Items
            .Add("PlanContable")
        End With
    End Sub
    Private Sub CargaComprobantes()
        With TblTabla.Properties.Items
            .Add("Comprobantes")
        End With
    End Sub
    Private Sub CargaActivosFijos()
        With TblTabla.Properties.Items
            .Add("ConActivos")
        End With
	End Sub
    Private Sub CargaCrm()
        With TblTabla.Properties.Items
            .Add("ReferenciasCasos")
            .Add("Oportunidades")
        End With
    End Sub

    Private Sub TblTabla_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblTabla.SelectedIndexChanged

        Select Case TblTabla.EditValue
            Case "DetalleDoc"
                ItfMaestro.tabla = "TblDetalleDocumentos"
            Case "ParametrizacionContable"
                ItfMaestro.tabla = "TblParametrosContabilidadAdm"
            Case "ParametrizacionNom"
                ItfMaestro.tabla = "TblParametrosContabilidadNom"
            Case "PlanContable"
				ItfMaestro.tabla = Cl_VariablesGlobales.PlanContable
			Case "ReferenciasCasos"
				ItfMaestro.tabla = "TblReferencias"
            Case Else
                ItfMaestro.tabla = "Tbl" & TblTabla.EditValue



        End Select
        ItfMaestro.titulo = TblTabla.EditValue


    End Sub

End Class
