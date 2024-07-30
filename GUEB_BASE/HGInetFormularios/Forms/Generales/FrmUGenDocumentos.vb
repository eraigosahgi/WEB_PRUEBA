
Option Explicit On
Option Strict Off
Imports FworkHgi
Imports System.Threading
Imports HGInetControladores
Public Class FrmUGenDocumentos
    Public FuncionesBD As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Contabilizacion As New Cl_Contabilizacion(Me)
    Dim CtlForma As New CtrlUGenDocumentos(Me)
    Dim GintFormatoDocumento As Integer
    Public FPorLocal As Byte
    Public PInteresPago As Boolean = False
    Public ruta As String = ""
    'Dim GintRegistrosFormato1 As Integer
    Dim CarteraOtroPeriodo As Byte
    Public TransaccionFacturaE As Boolean
    Public CmdDescuentoFin As Cl_EjecutarSQL
    Sub New()
        InitializeComponent()
    End Sub
    Sub New(ByVal tercero As String, ByVal pago As Boolean, ByVal tipo As String, ByVal items As Boolean)
        InitializeComponent()
        TblTercero.TxtClave.Text = tercero
        PInteresPago = pago
        TxtTipo.Text = tipo
        ChkItems.EditValue = items

    End Sub



    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        TblVendedor.Primero()
        TblBodega.Primero()
        TblClase.Primero()
        DatFecha.EditValue = Date.Now.Date
        DatVence.EditValue = Date.Now.Date


        If PInteresPago = False Then
            Me.TxtTipo.Text = "1"
        End If
        CmdGenerarPH.Visible = False
        CmdInsentivos.Visible = False
        TblIncentivoProducto.Visible = False
        LblDestino.Visible = False
        CboDestino.Visible = False
        ChkItems.Visible = False
        LblOrden.Visible = True
        CboOrden.Visible = True
        HgiGroup17.Visible = False

        If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
            CmdGenerarPH.Visible = True
            ChkItems.Visible = True
            CmdInsentivos.Visible = True
            TblIncentivoProducto.Visible = True
            LblDestino.Visible = True
            CboDestino.Visible = True
            HgiGroup17.Visible = True
            LblFechaPH.Visible = True
            DatFechaPh.Visible = True
        End If
        With CboOrden
            '.DataBindings.Add("EditValue", LECTOR, "TipoId")
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("OrdenFPH")
            .Inicializa1()
            '.EditValue = 2
        End With
        With CboOrigen
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("OrigenProcesoFacturacion")
            .Inicializa1()

        End With
        With CboListaPrecios
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("ListaPrecios")
            .Inicializa1()
        End With
        With CboObservaciones
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("ObservacionesPh")
            .Inicializa1()
        End With
        With CboDestino
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("DestinoIncentivos")
            .Inicializa1()
        End With

        FPorLocal = Cl_FuncionesBD.GetEmpresaCampoByte("PhFacturaxInmueble")
        TxtAnoCartera.Text = Cl_VariablesGlobales.AgnoActual
        TxtPeriodoCartera.Text = Cl_VariablesGlobales.PeriodoActual

    End Sub
    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub
    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub Imprimir(ByVal Pstrsql As String, ByVal Pfuente As String, ByVal PTamano As Double)
        Dim PstrCaracteristicas As String = ""
        Dim Informe As New Cl_Informes(Me)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla As Boolean = True


        Informe.CrearInforme(Pstrsql, "Facturacion")
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArrCampo("CODIGO", 0, PintArr, 100, PintAlto, 0, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("DESCRIPCION", 100, PintArr, 300, PintAlto, 0, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("DEVENGADOS", 400, PintArr, 125, PintAlto, 0, 0, 1, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("DEDUCCIONES", 525, PintArr, 125, PintAlto, 0, 0, 1, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("NETO", 650, PintArr, 100, PintAlto, 0, 0, 1, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.CrearEnc("Encabezado", 100, PstrCaracteristicas, True, Informe.ACampos)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0

        Informe.LlenarArrCampo("StrIdProducto", 0, PintArr, 100, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("StrDescripcion", 100, PintArr, 300, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("Mes", 400, PintArr, 125, PintAlto, 1, 1, 1, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("Vencido", 525, PintArr, 125, PintAlto, 1, 1, 1, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearDetalle("Detalle", "StrIdProducto", 1, 5, True, False, False, 1)





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArrCampo("IntDocumento", 0, PintArr, 100, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("Strlocal", 100, PintArr, 100, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("StrTercero", 200, PintArr, 300, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("IntCoef1", 100, 30, 300, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr("Barra", 200, 30, 600, 100, 6, 0, 0, 0, True)
        Informe.LlenarArrCampo("StrNombre", 300, PintArr, 300, PintAlto, 1, 0, 0, 0, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearGrupoAnt("Grupo1", "IntDocumento", "IntDocumento", 3, 100, True, True, False, Informe.ACampos)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0

        Informe.LlenarArrCampo("Mes", 400, PintArr, 125, PintAlto, 1, 1, 1, 1, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArrCampo("Vencido", 525, PintArr, 125, PintAlto, 1, 1, 1, 1, Pfuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotalGrupo1("TotalGrupo1", 0, 5, True, Informe.ACampos)


        Informe.MostrarInformeSimple()
    End Sub

    Private Sub Transaccion_CambiaCodigo(ByVal Sender As Object) Handles Transaccion.CambiaCodigo
        DgrDescuento.Enabled = False
        HgiArchivo.Enabled = False

    End Sub

    Private Sub XmTransaccion_TeclaEnter(ByVal Sender As Object) Handles Transaccion.TeclaEnter
        'se optienen los parametros de la transaccion
        CtlForma.LoadTransaccion(CtlForma.TransaccionG, Transaccion.TxtClave.Text)
        TxtDocumentoI.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion.TxtClave.Text) + 1
        GintFormatoDocumento = CtlForma.TransaccionG.IntFormatoFactura

        'se valida si se activa el grid de descuento financiero
        DgrDescuento.Enabled = CtlForma.TransaccionG.IntDescuentoFin
        DgrDescuento.Visible = CtlForma.TransaccionG.IntDescuentoFin

        'se activa la seleccion de archivos si la transaccion maneja
        HgiArchivo.Enabled = CtlForma.TransaccionG.IntManejaAnexos
        'obtiene la información de la transaccion para validar si genera FacturaE
        If (CtlForma.TransaccionG.IntTipoDocumentoElectronico = 1) And CtlForma.TransaccionG.IntPuntoVenta = 0 Then
            If CtlForma.TransaccionG.IntEstadoFacturaE <> 0 Then
                TransaccionFacturaE = True
            End If
        ElseIf TransaccionFacturaE = True Then
            TransaccionFacturaE = False
        End If

        CarteraOtroPeriodo = CtlForma.TransaccionG.IntCarteraOtroPeriodo

        LblPeriodoCartera.Visible = CarteraOtroPeriodo
        TxtPeriodoCartera.Visible = CarteraOtroPeriodo
        LblAnoCartera.Visible = CarteraOtroPeriodo
        TxtAnoCartera.Visible = CarteraOtroPeriodo

        CtlForma.LeerDescuento("0", 0)

    End Sub



    Private Sub CmdGenerarNov_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerarNov.Click
        If CarteraOtroPeriodo = False Then
            TxtAnoCartera.Text = Cl_VariablesGlobales.AgnoActual
            TxtPeriodoCartera.Text = Cl_VariablesGlobales.PeriodoActual
        End If
        CtlForma.GeneraFacturacionNovedades(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, TransaccionFacturaE, CmdDescuentoFin.dt)
        Dim procesoInv As New CL_FuncionesInv()
        If Cl_VariablesGlobales.IntKardexAutomatico <> 0 Then
            Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)
        End If


    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        CtlForma.Eliminar()
    End Sub

    Private Sub BtnIntereses_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnIntereses.Click
        Dim SeperarIntereses As Integer = 0

        If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntSepararIntereses") = True Then
            SeperarIntereses = 1
        End If

        Call CtlForma.CalculaInteresesCartera(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, DatFecha.Text, TxtDiasGracia.EditValue, SeperarIntereses)

        If Cl_FuncionesBD.GetEmpresaCampoByte("IntInteresesPagos") = 1 Then
            Call CtlForma.CalculaInteresesCarteraPagos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, DatFecha.Text, TxtDiasGracia.EditValue, SeperarIntereses)
        End If
        
        Call CtlForma.FinalizaLiquidacionIntereses(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, SeperarIntereses)

        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Terminado")


    End Sub

    Private Sub CmdManejo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdManejo.Click
        Call CtlForma.GeneraFacturaManejo(Transaccion.TxtClave.Text, Val(TxtTipo.Text))
    End Sub

    Private Sub CmdGenerarPH_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerarPH.Click
        'Segun caso 439412
        If CarteraOtroPeriodo = False Then
            TxtAnoCartera.Text = Cl_VariablesGlobales.AgnoActual
            TxtPeriodoCartera.Text = Cl_VariablesGlobales.PeriodoActual
        End If

        CtlForma.GeneraFacturacionPH(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, ChkItems.Checked, CboOrigen.EditValue, TransaccionFacturaE, CmdDescuentoFin.ds.Tables("TB1"))
    End Sub

    Private Sub CboOrigen_EditValueChanged(sender As Object, e As EventArgs) Handles CboOrigen.EditValueChanged
        If CboOrigen.EditValue = 2 Then
            CboObservaciones.Visible = True
        Else
            CboObservaciones.Visible = False
        End If
    End Sub

    Private Sub CmdInsentivos_Click(sender As Object, e As EventArgs) Handles CmdInsentivos.Click
        If CboDestino.Text <> "Ninguno" Then
            If TxtDocumentoI.Text <> "" And TxtDocumentoF.Text <> "" Then
                CtlForma.ReasignarInsentivo()
                Cl_FuncionesForms.MensajeInforma("Proceso Finalizado")
            Else
                Cl_FuncionesForms.MensajeInforma("revisar el rango de documentos")
            End If


        Else
                Cl_FuncionesForms.MensajeInforma("No se ha seleccionado ninguno de los valores de destino.")
        End If

    End Sub

    Private Sub DgrDescuento_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDescuento.CambiaColumna
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrDescuento_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDescuento.CambiaFila
        Try
            CmdDescuentoFin.GrabarGrid()
        Catch ex As Exception

        End Try

    End Sub
End Class
