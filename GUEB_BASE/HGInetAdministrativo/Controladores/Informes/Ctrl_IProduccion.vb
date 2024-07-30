Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IProduccion
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean

    End Structure
    Private Forma As FrmIProduccion
    Dim PintAlto As Integer
    Dim PintArr As Integer


    Dim RelTransaccion As Relaciones
    Dim RelTercero As Relaciones
    Dim RelReferencia As Relaciones
    Dim RelDependencia As Relaciones
    Dim RelVendedor As Relaciones
    Dim RelLinea As Relaciones
    Dim RelGrupo As Relaciones
    Dim RelProducto As Relaciones
    Dim RelProductoSec As Relaciones
    Dim RelBodega As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelTipoEvento As Relaciones


    Sub New(ByVal _forma As FrmIProduccion)
        Forma = _forma
    End Sub



    ''' <summary>
    ''' Generar el respectivo informe
    ''' </summary>
    ''' <remarks></remarks>
    ''' 

    Public Sub GenerarInforme()
        Dim sql As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Forma.GrupoReporte.GetParametros()



        Try
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

            Select Case Forma.Informe.CboInforme.Text
                Case "Explosion de Materiales"
                    ImprimirExpMateriales(Forma.GrupoReporte, Fuente, Tamano)
                Case "Produccion vs Ensamble"
                    ImprimirProduccionvsEnsamble(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo()



            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub





    Public Sub CargarComboLista(ByVal Pinforme As String)

        Select Case Pinforme
            Case "Explosion de Materiales"
                ReDim Forma.GrupoReporte.ALista(14)
                'Forma.GrupoReporte.ALista(0) = "Bodega"
                'Forma.GrupoReporte.ALista(1) = "Ciudad"
                'Forma.GrupoReporte.ALista(2) = "Dependencia"
                'Forma.GrupoReporte.ALista(3) = "Grupo"
                'Forma.GrupoReporte.ALista(4) = "Linea"
                'Forma.GrupoReporte.ALista(5) = "Lote"
                Forma.GrupoReporte.ALista(6) = "Pedido"
                Forma.GrupoReporte.ALista(7) = "Producto"
                'Forma.GrupoReporte.ALista(8) = "Referencia"
                'Forma.GrupoReporte.ALista(9) = "Serie"
                Forma.GrupoReporte.ALista(10) = "Transaccion"
                Forma.GrupoReporte.ALista(11) = "Tercero"
                'Forma.GrupoReporte.ALista(12) = "Vendedor"
                'Forma.GrupoReporte.ALista(13) = "Gestion"
                Forma.GrupoReporte.ALista(14) = "ProductoSec"


                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Pedido"
                Forma.GrupoReporte.ALista(1) = "Producto"
                Forma.GrupoReporte.ALista(2) = "Transaccion"
                Forma.GrupoReporte.ALista(3) = "Tercero"
                Forma.GrupoReporte.ALista(4) = "ProductoSec"

            Case "Produccion vs Ensamble"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "ProductoP"
                Forma.GrupoReporte.ALista(1) = "Transaccion"
                Forma.GrupoReporte.ALista(2) = "Documento"
                Forma.GrupoReporte.ALista(3) = "ProductoSec"


            Case Else
                Cl_FuncionesForms.NoCampo()







        End Select
    End Sub



    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        IntExpresado = 1
        Select Case Forma.ExpresadoEn.Text
            Case "Miles"
                IntExpresado = 1000
            Case "Millones"
                IntExpresado = 1000000
        End Select
        EvaluarlosCampos(PGrupoNivel)


    End Sub

    Private Sub EvaluarlosCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        'PGrupoReporte.VaciarCampos()
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)


                    Select Case Forma.Informe.CboInforme.Text


                        Case "Explosion de Materiales"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Bodega"
                                    .StrCampoC = " TblBodegas.IntIdBodega "
                                    .StrCampoD = " TblBodegas.StrBodega "
                                    RelBodega.BolRelacion = True
                                Case "Ciudad"
                                    .StrCampoC = " TblCiudades.StrIdCiudad "
                                    .StrCampoD = " TblCiudades.StrDescripcion"
                                    RelCiudad.BolRelacion = True
                                    RelTercero.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True


                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    RelTransaccion.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = " TblVendedores.StrIdVendedor "
                                    .StrCampoD = " TblVendedores.StrNombre "
                                    RelVendedor.BolRelacion = True
                                Case "Linea"
                                    .StrCampoC = " TblLineas.StrIdLinea "
                                    .StrCampoD = " TblLineas.StrDescripcion "
                                    RelLinea.BolRelacion = True
                                    RelProducto.BolRelacion = True
                                Case "Lote"
                                    .StrCampoC = "TblSaldoPedidos.StrLote"
                                    .StrCampoD = "TblSaldoPedidos.StrLote"
                                    '.StrCampoC = ""
                                Case "Grupo"
                                    .StrCampoC = " TblGrupos.StrIdGrupo "
                                    .StrCampoD = " TblGrupos.StrDescripcion "
                                    RelGrupo.BolRelacion = True
                                    RelProducto.BolRelacion = True
                                Case "Producto"
                                    .StrCampoC = "TblProductos.StrIdProducto"
                                    .StrCampoD = "TblProductos.StrDescripcion"
                                    .StrCampoO = "TblProductos.StrOrden"
                                    RelProducto.BolRelacion = True
                                Case "ProductoSec"
                                    .StrCampoC = "TblProductosSec.StrIdProducto"
                                    .StrCampoD = "TblProductosSec.StrDescripcion"
                                    .StrCampoO = "TblProductosSec.StrOrden"
                                    RelProductoSec.BolRelacion = True
                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia "
                                    .StrCampoD = "TblReferencias.StrDescripcion "
                                    RelReferencia.BolRelacion = True

                                Case "TipoEvento"
                                    .StrCampoC = "TblTiposEvento.StrIdTipo "
                                    .StrCampoD = "TblTiposEvento.StrDescripcion "
                                    RelTipoEvento.BolRelacion = True
                                Case "Pedido"

                                    .StrCampoC = " TblSaldoPedidos.IntTransaccion "
                                    .StrCampoD = " TblSaldoPedidos.IntDocumento "
                                    .StrCampo1 = "TblDocumentos.IntDocRef"
                                    .StrCampo2 = " TblSaldoPedidos.DatFecha "
                                    .StrCampo3 = " TblSaldoPedidos.DatVence"
                                    '.StrCampo2 = " TblDocumentos.IntDocRef"
                                Case "Serie"

                                    .StrCampoC = " TblSaldoPedidos.StrSerie "
                                    .StrCampoD = " TblSaldoPedidos.StrSerie "
                                    '.StrCampoD = " TblDocumentos.IntDocumento "
                                Case "Dependencia"
                                    .StrCampoC = " TblVinculados.IntIdVinculado "
                                    .StrCampoD = " TblVinculados.StrNombre "
                                    RelDependencia.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = "TblDocumentos.IntTransaccion"
                                    .StrCampoD = "TblDocumentos.IntDocumento"

                                    'RelDependencia.BolRelacion = True
                                Case "Gestion"
                                    .StrCampoC = "TblDocumentos.IntGestion"
                                    .StrCampoD = ""
                                Case ""
                                    'Case "Despacho"

                                    '   .StrCampoC = " TblDespachado.IntTransaccion "
                                    '  .StrCampoD = " TblDespachado.IntDocumento "
                                    '.StrCampo1 = " TblDespachado.DatFecha "
                                    '.StrCampo2 = " TblDespachado.DatVence"
                                Case Else
                                    Cl_FuncionesForms.NoCampo()

                            End Select

                        Case "Produccion vs Ensamble"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    RelTransaccion.BolRelacion = True
                                Case "ProductoP"
                                    .StrCampoC = "TblProductos.StrIdProducto"
                                    .StrCampoD = "TblProductos.StrDescripcion"
                                    .StrCampoO = "TblProductos.StrOrden"
                                    RelProducto.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = "TblDocumentos.IntTransaccion"
                                    .StrCampoD = "TblDocumentos.IntDocumento"
                                    RelDependencia.BolRelacion = True
                                Case "ProductoSec"
                                    .StrCampoC = "TblProductosSec.StrIdProducto"
                                    .StrCampoD = "TblProductosSec.StrDescripcion"
                                    .StrCampoO = "TblProductosSec.StrOrden"
                                    RelProductoSec.BolRelacion = True
                                Case Else
                                    Cl_FuncionesForms.NoCampo()



                            End Select
                    End Select

                End With

                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If

        Next

    End Sub

    Private Sub QuitaRelaciones()
        RelTransaccion.BolRelacion = False
        RelTercero.BolRelacion = False
        RelDependencia.BolRelacion = False
        RelVendedor.BolRelacion = False
        RelReferencia.BolRelacion = False
        RelProducto.BolRelacion = False
        RelProductoSec.BolRelacion = False
        RelGrupo.BolRelacion = False
        RelLinea.BolRelacion = False
        RelBodega.BolRelacion = False
        RelCiudad.BolRelacion = False
        RelTipoEvento.BolRelacion = False



    End Sub
    Private Sub SetRelaciones()



        Select Case Forma.Informe.CboInforme.Text
            Case "Explosion de Materiales"
                RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblSaldoPedidos.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelReferencia.StrRelacion = "INNER JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblSaldoPedidos.IntEmpresa = TblTransacciones.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                'RelDependencia.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelDependencia.StrRelacion = " Left JOIN TblVinculados ON TblSaldoPedidos.StrVinculado = TblVinculados.IntIdVinculado and TblSaldoPedidos.StrTercero = TblVinculados.StrTercero" & vbCrLf

                RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                RelProductoSec.StrRelacion = "INNER JOIN TblProductos as TblProductosSec ON TblSaldoPedidos.StrProductoSecundario = TblProductosSec.StrIdProducto" & vbCrLf
                RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelLinea.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
                RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblSaldoPedidos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
                RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf

                RelTipoEvento.StrRelacion = "LEFT JOIN TblTiposEvento ON TblDocumentos.StrTipoEvento = tbltiposevento.StrIdTipo" & vbCrLf
                'Case "Produccion vs Ensamble"
                '    RelProductoSec.StrRelacion = "INNER JOIN TblProductos as TblProductosSec ON TblDetalleDocumentos.StrProducto = TblProductosSec.StrIdProducto" & vbCrLf
            Case Else
                Cl_FuncionesForms.NoCampo()


        End Select

    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelTransaccion.BolRelacion Then
            Strsql = Strsql & RelTransaccion.StrRelacion
        End If
        If RelVendedor.BolRelacion Then
            Strsql = Strsql & RelVendedor.StrRelacion
        End If
        If RelReferencia.BolRelacion Then
            Strsql = Strsql & RelReferencia.StrRelacion
        End If
        If RelTercero.BolRelacion Then
            Strsql = Strsql & RelTercero.StrRelacion
        End If
        If RelDependencia.BolRelacion Then
            Strsql = Strsql & RelDependencia.StrRelacion
        End If
        If RelProducto.BolRelacion Then
            Strsql = Strsql & RelProducto.StrRelacion
        End If
        If RelProductoSec.BolRelacion Then
            Strsql = Strsql & RelProductoSec.StrRelacion
        End If

        If RelLinea.BolRelacion Then
            Strsql = Strsql & RelLinea.StrRelacion
        End If
        If RelGrupo.BolRelacion Then
            Strsql = Strsql & RelGrupo.StrRelacion
        End If
        If RelBodega.BolRelacion Then
            Strsql = Strsql & RelBodega.StrRelacion
        End If

        If RelCiudad.BolRelacion Then
            Strsql = Strsql & RelCiudad.StrRelacion
        End If

        If RelTipoEvento.BolRelacion Then
            Strsql = Strsql & RelTipoEvento.StrRelacion
        End If


        Return Strsql

    End Function



    

    Private Sub ImprimirExpMateriales(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(16) As Cl_VariablesGlobales.CamposInf
        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 310)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)

        Informe.SetAnchoCampo(VCampos, 11, 30)
        Informe.SetAnchoCampo(VCampos, 12, 50)
        Informe.SetAnchoCampo(VCampos, 13, 50)
        Informe.SetAnchoCampo(VCampos, 14, 50)
        Informe.SetAnchoCampo(VCampos, 15, 50)
        Informe.SetAnchoCampo(VCampos, 9, 250)


        StrSql = SqlExpMateriales(Forma.GrupoReporte)





        '        PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Vencimientos entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82



        'If PGrupoReporte.Nivel4.ChkMuestra.Checked = True And (PGrupoReporte.Nivel4.CboNivel.Text = "Documento" Or PGrupoReporte.Nivel4.CboNivel.Text = "Tipo" Or PGrupoReporte.Nivel4.CboNivel.Text = "Cuota") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "REQUERIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "FALTANTE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(8), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGRequerido As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGSaldo As Double = 0" & vbCrLf
        'Informe.StrScript += "Private VGPedido As Double = 0" & vbCrLf

        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoExpMateriales(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        'Informe.LlenarArr(VCampos(4), "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        'Informe.LlenarArr(VCampos(5), "Despachado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        'Informe.LlenarArr(VCampos(6), "Cancelado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        'Informe.LlenarArr(VCampos(7), "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(8), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub

    Public Function SqlExpMateriales(ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String
        Dim StrCondicion As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        StrCondicion = "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        'StrCondicion = StrCondicion & " And TblSaldoPedidos.IntValorSaldo <> 0"
        'StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.FceFechaCorte.EditValue & "'"

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 1
                StrCondicion += "And TblSaldoPedidos.DatVence >= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaF.EditValue & "'" & vbCrLf
            Case 2
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
        End Select


        StrCondicion += Forma.GrupoReporte.GetCondicion()
        'If Len(Forma.HgiCombo1.Text) > 0 Then
        '    StrCondicion = StrCondicion & " And TblCartera.IntCuota = " & Forma.HgiCombo1.Text
        'End If
        'StrCondicion += "And TblSaldoPedidos.StrProductoSecundario <> '0'" & vbCrLf
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += " And TblSaldoPedidos.IntPedido <> 0" & vbCrLf
        End If

        Strsql = "SELECT  TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntPedido) as Pedido" & vbCrLf
        Strsql += ",Max(TblSaldoPedidos.IntCantidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntRequerido) as Requerido" & vbCrLf
        Strsql += ",Max(Tblsaldosinv.IntCantidadFinal) as Saldo" & vbCrLf
        


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM QryExplosionMat as TblSaldoPedidos " & vbCrLf
        Strsql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
        Strsql += "left JOIN QrySaldosInvCantGeneral as TblSaldosInv ON TblSaldoPedidos.IntEmpresa = TblSaldosInv.IntEmpresa" & vbCrLf
        Strsql += "And TblSaldoPedidos.Intano = TblSaldosInv.intano" & vbCrLf
        Strsql += "And TblSaldoPedidos.Intperiodo = TblSaldosInv.intperiodo" & vbCrLf
        Strsql += "And TblSaldoPedidos.StrProductoSecundario = TblSaldosInv.StrProducto" & vbCrLf
        'Strsql += "And TblSaldoPedidos.IntBodega = TblSaldosInv.IntBodega" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoExpMateriales(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim Campo(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If

        StrCampo = Pnivel.CboNivel.Text

        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case "Pedido"
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select

        Select Case StrCampo
            Case "ProductoSec"
                Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                


                Informe.LlenarArr(VCampos(7), "Faltante", "Faltante" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "FaltanteImp" & PintNivel)
                Informe.StrScript += "Private Sub FaltanteImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    Valor = 0" & vbCrLf
                Informe.StrScript += "    If VGSaldo < VGRequerido" & vbCrLf
                Informe.StrScript += "       Valor = (VGRequerido - VGSaldo) " & vbCrLf
                Informe.StrScript += "    End If" & vbCrLf
                Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf


                Informe.LlenarArr(VCampos(5), "Requerido", "Requerido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "RequeridoImp" & PintNivel)
                Informe.StrScript += "Private Sub RequeridoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  VGRequerido = 0" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGRequerido =  Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

                Informe.LlenarArr(VCampos(6), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SaldoImp" & PintNivel)
                Informe.StrScript += "Private Sub SaldoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  VGSaldo = 0" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGSaldo =  Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf



            Case "Producto"
                
                Informe.LlenarArr(VCampos(3), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "PedidoImp" & PintNivel)
                


                







                


            Case Else
                Informe.LlenarArr(VCampos(3), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "PedidoImp" & PintNivel)

        End Select

        

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


    End Sub

    Private Sub ImprimirProduccionvsEnsamble(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 200)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 300)


        StrSql = SqlCant(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(False)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        'If PGrupoReporte.MuestraDetalle("Documento") Then

        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        'End If

        Informe.LlenarArr(VCampos(3), "TEORICO", "TEORICO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "REAL", "REAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "DIFERENCIA", "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim I As Integer
        Dim J As Integer
        For J = 1 To PGrupoReporte.VUltimo
            I = PGrupoReporte.VUltimo - J + 1
            LlenarCamposGrupoDifFisicoFecha(Informe, PGrupoReporte, I, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next J

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "TEORICO", "TSAldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(4), "REAL", "tFisico", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(5), "Diferencia", "TDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        ' Informe.LlenarArr(VCampos(6), "Valor", "TVlrUni", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        ' Informe.LlenarArr(VCampos(7), "Costo", "TCosto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub

    Private Sub LlenarCamposGrupoDifFisicoFecha(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim Campo(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)


        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If


        StrCampo = Pnivel.CboNivel.Text
        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case "Documento"
                Informe.LlenarArr(VCampos(1), "Codigo", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "TEORICO", "TEORICO" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(4), "REAL", "REAL" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(5), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(6), "VALOR", "VALOR" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(7), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "TEORICO", "TEORICO" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(4), "REAL", "REAL" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(5), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
                Informe.LlenarArr(VCampos(6), "VALOR", "VALOR" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(7), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                'If Forma.ChkFiltro3.Checked And StrCampo = "Producto" Then
                '    Informe.LlenarArr(VCampos(9), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                'End If
        End Select
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Public Function SqlCant(ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String
        Dim StrCondicion As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1
                StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo.FechaF.EditValue & "'" & vbCrLf
            Case 2
                StrCondicion += "And TblDocumentos.DatFecha = '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

        Strsql = "SELECT TblDocumentos.IntEmpresa" & vbCrLf
        Strsql += ",'DOCUMENTO' as Codigo" & vbCrLf
        Strsql += ", sum(TblDocumentos.IntCantidadP * TblEnsamble.IntCantidad) As TEORICO" & vbCrLf
        Strsql += ",SUM(COALESCE(TblDetalleDocumentos.IntCantidadDoc, 0)) AS REAL" & vbCrLf
        Strsql += ",SUM((TblDocumentos.IntCantidadP * TblEnsamble.IntCantidad) - COALESCE(TblDetalleDocumentos.IntCantidadDoc, 0)) AS DIFERENCIA" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM TblEnsamble " & vbCrLf
        Strsql += "LEFT JOIN TblDocumentos ON TblDocumentos.StrProductoP = TblEnsamble.StrProductoPPal " & vbCrLf
        Strsql += "LEFT JOIN TblDetalleDocumentos ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento and TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblEnsamble.StrProductoSecundario = TblDetalleDocumentos.StrProducto" & vbCrLf
        Strsql += "LEFT JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        Strsql += "LEFT JOIN TblProductos ON TblDocumentos.StrProductoP = TblProductos.StrIdProducto" & vbCrLf
        Strsql += "LEFT JOIN TblProductos AS TblProductosSec ON TblEnsamble.StrProductoSecundario = TblProductosSec.StrIdProducto" & vbCrLf

        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "Group BY TblDocumentos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql

    End Function







    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="Pmostrar"></param>
    ''' <param name="PTipo">0: Saldos , 1: Maximos y Minimos, 2: Prod sin Movimiento, , 3: Saldos Vs Pedidos, 4: Diferencias en Fisico, 5: Kardex</param>
    ''' <remarks></remarks>
    Public Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With Forma.ChkFiltro1
            .SuperTip = Cl_Versiones.GetHgiSuperToolTip("")
            Select Case PTipo
                Case 0
                    .Text = "Fisico"
                    .SuperTip = Cl_Versiones.GetHgiSuperToolTip("Genera informe únicamente con los productos registrados en la toma física")

            End Select
            .Visible = Pmostrar
        End With





    End Sub

    Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo

            Case 0
                With Forma.CboColumna1
                    .Properties.Items.Clear()
                    .Properties.Items.Add("")
                    .Properties.Items.Add("Ean")
                    .Properties.Items.Add("Grupo")
                    .Properties.Items.Add("Unidad")
                    .Properties.Items.Add("Lote")
                    .Properties.Items.Add("Ubicacion")
                    .Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
                    .Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"))
                    .Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"))
                    .Text = ""
                End With





        End Select
        Forma.LblColumna1.Visible = Pmostrar
        Forma.CboColumna1.Visible = Pmostrar

    End Sub


End Class
