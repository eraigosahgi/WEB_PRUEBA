Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IMaestros
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim j As Integer
    Dim TDato As Integer
    Dim TAlin As Integer
    Dim TFormato As Integer
    Dim FormatoI As String
    Dim TObjeto As Integer
    Private Forma As FrmIMaestros
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim RelProducto As Relaciones
    Dim RelLinea As Relaciones
    Dim RelGrupo As Relaciones
    Dim RelTarifaIva As Relaciones
    Dim RelEquivalente1 As Relaciones
    Dim RelTercero As Relaciones
    Dim RelTipoTercero1 As Relaciones
    Dim RelTerceroParametro1 As Relaciones
    Dim RelTerceroParametro2 As Relaciones
    Dim RelTerceroParametro3 As Relaciones
    Dim RelTerceroParametro4 As Relaciones
    Dim RelTerceroParametro5 As Relaciones
    Dim PProductoParametro1 As Relaciones
    Dim RelVendedor As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelCiudadTer As Relaciones
    Dim RelSector As Relaciones
    Dim RelEstado As Relaciones
    Dim RelBarrio As Relaciones
    Dim PCargo As Relaciones
    Dim PEntidad As Relaciones
    Dim PFondoCC As Relaciones
    Dim RelFondoCes As Relaciones
    Dim RelFondoPension As Relaciones
    Dim RelFondoSalud As Relaciones
    Dim RelTarifaArp As Relaciones
    Dim RelSucursal As Relaciones
    Dim RelCCosto As Relaciones
    Dim RelTipoContrato As Relaciones
    Dim PSubCCosto As Relaciones
    Dim RelPropietario As Relaciones
    Dim RelReferencia As Relaciones
    Dim RelProfesion As Relaciones
    Dim RelUbicacion As Relaciones
    Dim PAula As Relaciones
    Dim RelProveedor As Relaciones
    Dim RelBanco As Relaciones
    Dim RelEscolaridad As Relaciones
    Dim RelTransaccion As Relaciones

    Sub New(ByVal _forma As FrmIMaestros)
        Forma = _forma
    End Sub



    ''' <summary>
    ''' Generar el respectivo informe
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub GenerarInforme()
        Dim sql As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        'Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        'Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Dim Fuente As String = Forma.TxtFuenteNom.Text
        Dim Tamano As Double = Forma.TxtFuenteTam.EditValue
        Forma.GrupoReporte.GetParametros()



        Try
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            Dim Strsql As String
            Select Case Forma.Informe.CboInforme.Text
                Case "Activos Fijos"
                    Strsql = SqlActivosFijos(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Conceptos"
                    Strsql = SqlConceptos(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Dependencias"
                    Strsql = SqlDependencias(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Dotación"
                    Strsql = SqlDotacion(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Empleados"
                    'ImprimirEmpleados(Forma.GrupoReporte, Fuente, Tamano)
                    Strsql = SqlEmpleados(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Inmuebles"
                    Strsql = SqlLocales(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Plan Contable"
                    Strsql = SqlPlanContable(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Precios Tercero"
                    ImprimirPreciosTercero(Forma.GrupoReporte, Fuente, Tamano)
                Case "Productos"
                    Strsql = SqlProductos(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Referencias"
                    Strsql = SqlReferencias(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Terceros"
                    Strsql = SqlTerceros(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Contacto Tercero"
                    Strsql = SqlContactosTerceros(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Precio Unidades"
                    Strsql = SqlPreciosUnidad(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case "Terceros Sin Movimiento"
                    Strsql = SqlTercerosSinMovimiento(Forma.GrupoReporte)
                    ImprimirMaestro(Forma.GrupoReporte, Strsql, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)

            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub TipoDato(ByVal PCampo As String, ByRef PTipo As Integer, ByRef PAlin As Integer, ByRef PFormato As Integer)

        PTipo = 0
        PFormato = 0
        If Left(PCampo, 22) = "TblProductos.IntPrecio" Then
            PTipo = 1
            PFormato = 3
        End If
        Select Case PCampo
            Case "TblTerceros.IntCupo", "TblTerceros.IntPlazo", "TblEmpleadosContratos.IntSalarioActual", "TmpProductos.IntValorFinal", "TblAcumulado.IntValor4", "QryPuntos.IntPuntos"
                PTipo = 1
                PFormato = 1
            Case "TblTerceros.IntDato1", "TblTerceros.IntDato2"
                PTipo = 1
                PFormato = 8
            Case "TblTerceros.IntDescuento"
                PTipo = 1
                PFormato = 5
            Case "Tblpresentacion.IntPrecio1", "Tblpresentacion.IntPrecio2", "Tblpresentacion.IntPrecio3", "Tblpresentacion.IntPrecio4", "Tblpresentacion.IntPrecio5", "Tblpresentacion.IntPrecio6", "Tblpresentacion.IntPrecio7", "Tblpresentacion.IntPrecio8"
                PTipo = 1
                PFormato = 3
            Case "TblEmpleadosContratos.DatFecIngreso", "TblEmpleados.DatFecNac", "TblEmpleadosContratos.DatFecRetiro", "TblConActivos.DatFecha"
                PTipo = 2
                PFormato = 6

            Case Else
                PCampo = PCampo
        End Select
        Select Case PTipo
            Case 0
                PAlin = 0
            Case 1
                PAlin = 1
            Case 2
                PAlin = 0
        End Select
    End Sub
    ''' <summary>
    ''' este es para el informe plancontable los campos que maneja cada cuenta la muestre en un check retorna 9 si es al mostrar el informe lo muestra
    ''' en el cuadro de selección.
    ''' </summary>
    ''' <param name="PCampo"></param>
    ''' <returns></returns>
    Private Function TipoObjeto(ByVal PCampo As String) As Integer
        Select Case PCampo
            Case "TblPlanContable.IntTercero", "TblPlanContable.IntReferencia", "TblPlanContable.IntSucursal", "TblPlanContable.IntCCosto", "TblPlanContable.IntSubCCosto"
                Return 9
            Case Else
                Return 1
        End Select
    End Function



    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        EvaluarCampos(PGrupoNivel)
        EvaluarColumna(Forma.CboColumna1)
        EvaluarColumna(Forma.CboColumna2)
        EvaluarColumna(Forma.CboColumna3)
        EvaluarColumna(Forma.CboColumna4)
        EvaluarColumna(Forma.CboColumna5)
        EvaluarColumna(Forma.CboColumna6)
        EvaluarColumna(Forma.CboColumna7)
        EvaluarColumna(Forma.CboColumna8)

    End Sub
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Try


            Select Case Pinforme
                Case "Activos Fijos"
                    ReDim Forma.GrupoReporte.ALista(7)
                    Forma.GrupoReporte.ALista(0) = "Activos"
                    Forma.GrupoReporte.ALista(1) = "CCosto"
                    Forma.GrupoReporte.ALista(2) = "FechaAdqui"
                    Forma.GrupoReporte.ALista(3) = "Grupo"
                    Forma.GrupoReporte.ALista(4) = "Sucursal"
                    Forma.GrupoReporte.ALista(5) = "SubCCosto"
                    Forma.GrupoReporte.ALista(6) = "Tercero"
                    Forma.GrupoReporte.ALista(7) = "Ubicacion"
                    Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.DesActParametro1
                Case "Conceptos"
                    ReDim Forma.GrupoReporte.ALista(2)
                    Forma.GrupoReporte.ALista(0) = "Codigo"
                    Forma.GrupoReporte.ALista(1) = "Grupo"
                    Forma.GrupoReporte.ALista(2) = "Tipo"

                Case "Dependencias"
                    ReDim Forma.GrupoReporte.ALista(7)
                    Forma.GrupoReporte.ALista(0) = "Ciudad"
                    Forma.GrupoReporte.ALista(1) = "CiudadTer"
                    Forma.GrupoReporte.ALista(2) = "Dependencia"
                    Forma.GrupoReporte.ALista(3) = "Sector"
                    Forma.GrupoReporte.ALista(4) = "Tercero"
                    Forma.GrupoReporte.ALista(5) = "TipoTercero"
                    Forma.GrupoReporte.ALista(6) = "Vendedor"
                    Forma.GrupoReporte.ALista(7) = "Barrio"

                Case "Dotación"
                    ReDim Forma.GrupoReporte.ALista(1)
                    Forma.GrupoReporte.ALista(0) = "Dotación"
                    Forma.GrupoReporte.ALista(1) = "Empleado"

                Case "Empleados"
                    ReDim Forma.GrupoReporte.ALista(14)
                    Forma.GrupoReporte.ALista(0) = "Caja de Compensacion"
                    Forma.GrupoReporte.ALista(1) = "Cargo"
                    Forma.GrupoReporte.ALista(2) = "CCosto"
                    Forma.GrupoReporte.ALista(3) = "Empleado"
                    Forma.GrupoReporte.ALista(4) = "Eps"
                    Forma.GrupoReporte.ALista(5) = "Entidad"
                    Forma.GrupoReporte.ALista(6) = "Estado"
                    Forma.GrupoReporte.ALista(7) = "Fondo Pension"
                    Forma.GrupoReporte.ALista(8) = "Fondo Cesantias"
                    Forma.GrupoReporte.ALista(9) = "Mes Nac"
                    Forma.GrupoReporte.ALista(10) = "Mes Ing"
                    Forma.GrupoReporte.ALista(11) = "SubCCosto"
                    Forma.GrupoReporte.ALista(12) = "Sucursal"
                    Forma.GrupoReporte.ALista(13) = "Tipo Contrato"
                    Forma.GrupoReporte.ALista(14) = "Marcado"

                Case "Inmuebles"
                    ReDim Forma.GrupoReporte.ALista(1)
                    Forma.GrupoReporte.ALista(0) = "Inmueble"
                    Forma.GrupoReporte.ALista(1) = "Propietario"

                Case "Plan Contable"
                    ReDim Forma.GrupoReporte.ALista(0)
                    Forma.GrupoReporte.ALista(0) = "Cuenta"

                Case "Precios Tercero"
                    ReDim Forma.GrupoReporte.ALista(5)
                    Forma.GrupoReporte.ALista(0) = "Tercero"
                    Forma.GrupoReporte.ALista(1) = "Producto"
                    Forma.GrupoReporte.ALista(2) = "Linea"
                    Forma.GrupoReporte.ALista(3) = "Grupo"
                    Forma.GrupoReporte.ALista(4) = "Vendedor"
                    Forma.GrupoReporte.ALista(5) = "Sector"

                Case "Productos"
                    ReDim Forma.GrupoReporte.ALista(8)
                    Forma.GrupoReporte.ALista(0) = "Equivalente"
                    Forma.GrupoReporte.ALista(1) = "Grupo"
                    Forma.GrupoReporte.ALista(2) = "Linea"
                    Forma.GrupoReporte.ALista(3) = "Producto"
                    Forma.GrupoReporte.ALista(4) = "Tarifa Iva"
                    Forma.GrupoReporte.ALista(5) = "Vigente"
                    Forma.GrupoReporte.ALista(6) = "Ubicacion"
                    Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.ProdParametro1
                    Forma.GrupoReporte.ALista(8) = "Proveedor"

                Case "Referencias"
                    ReDim Forma.GrupoReporte.ALista(1)
                    Forma.GrupoReporte.ALista(0) = "Referencia"
                    Forma.GrupoReporte.ALista(1) = "Tercero"

                Case "Terceros"
                    ReDim Forma.GrupoReporte.ALista(14)
                    Forma.GrupoReporte.ALista(0) = "Tipo"
                    Forma.GrupoReporte.ALista(1) = "Tercero"
                    Forma.GrupoReporte.ALista(2) = "Vendedor"
                    Forma.GrupoReporte.ALista(3) = "Ciudad"
                    Forma.GrupoReporte.ALista(4) = "Estado"
                    Forma.GrupoReporte.ALista(5) = "FechaIng"
                    Forma.GrupoReporte.ALista(6) = "Marcado"
                    Forma.GrupoReporte.ALista(7) = "Sector"
                    Forma.GrupoReporte.ALista(8) = "Barrio"
                    Forma.GrupoReporte.ALista(9) = "Puntos"
                    Forma.GrupoReporte.ALista(10) = Cl_VariablesGlobales.TerParametro1
                    Forma.GrupoReporte.ALista(11) = Cl_VariablesGlobales.TerParametro2
                    Forma.GrupoReporte.ALista(12) = Cl_VariablesGlobales.TerParametro3
                    Forma.GrupoReporte.ALista(13) = Cl_VariablesGlobales.TerParametro4
                    Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.TerParametro5

                Case "Contacto Tercero"
                    ReDim Forma.GrupoReporte.ALista(5)
                    Forma.GrupoReporte.ALista(0) = "Tercero"
                    Forma.GrupoReporte.ALista(1) = "Contacto"
                    Forma.GrupoReporte.ALista(2) = "Mes Nac"
                    Forma.GrupoReporte.ALista(3) = "Profesion"
                    Forma.GrupoReporte.ALista(4) = "Cargo"
                    Forma.GrupoReporte.ALista(5) = "Referencia"


                Case "Precio Unidades"
                    ReDim Forma.GrupoReporte.ALista(2)
                    Forma.GrupoReporte.ALista(0) = "Producto"
                    Forma.GrupoReporte.ALista(1) = "Unidad"

                Case "Terceros Sin Movimiento"
                    ReDim Forma.GrupoReporte.ALista(9)
                    Forma.GrupoReporte.ALista(0) = "Tipo"
                    Forma.GrupoReporte.ALista(1) = "Tercero"
                    Forma.GrupoReporte.ALista(2) = "Vendedor"
                    Forma.GrupoReporte.ALista(3) = "Ciudad"
                    Forma.GrupoReporte.ALista(4) = "Estado"
                    Forma.GrupoReporte.ALista(5) = "FechaIng"
                    Forma.GrupoReporte.ALista(6) = "Marcado"
                    Forma.GrupoReporte.ALista(7) = "Sector"
                    Forma.GrupoReporte.ALista(8) = "Barrio"
                    Forma.GrupoReporte.ALista(9) = "Transacción"
                Case Else

                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)

            End Select
        Catch ex As Exception

        End Try
    End Sub
    Private Sub QuitaRelaciones()
        RelProducto.BolRelacion = False
        RelLinea.BolRelacion = False
        RelGrupo.BolRelacion = False
        RelEquivalente1.BolRelacion = False
        RelTarifaIva.BolRelacion = False
        RelTercero.BolRelacion = False
        RelTipoTercero1.BolRelacion = False
        RelTerceroParametro1.BolRelacion = False
        RelTerceroParametro2.BolRelacion = False
        RelTerceroParametro3.BolRelacion = False
        RelTerceroParametro4.BolRelacion = False
        RelTerceroParametro5.BolRelacion = False
        PProductoParametro1.BolRelacion = False
        RelVendedor.BolRelacion = False
        RelCiudad.BolRelacion = False
        RelCiudadTer.BolRelacion = False
        RelSector.BolRelacion = False
        RelEstado.BolRelacion = False
        RelBarrio.BolRelacion = False

        PCargo.BolRelacion = False
        PEntidad.BolRelacion = False
        RelFondoCes.BolRelacion = False
        RelFondoPension.BolRelacion = False
        RelFondoSalud.BolRelacion = False
        RelTarifaArp.BolRelacion = False
        RelSucursal.BolRelacion = False
        RelCCosto.BolRelacion = False
        RelTipoContrato.BolRelacion = False
        PSubCCosto.BolRelacion = False
        RelPropietario.BolRelacion = False
        RelProfesion.BolRelacion = False
        RelReferencia.BolRelacion = False
        RelUbicacion.BolRelacion = False
        PAula.BolRelacion = False
        RelProveedor.BolRelacion = False
        RelBanco.BolRelacion = False
        RelEscolaridad.BolRelacion = False

    End Sub
    Private Sub SetRelaciones()
        RelCCosto.StrRelacion = ""
        Select Case Forma.Informe.CboInforme.Text
            Case "Activos Fijos"
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblConActivos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelSucursal.StrRelacion = "LEFT JOIN TblSucursales ON  TblConActivos.IntEmpresa = TblSucursales.IntEmpresa and TblConActivos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                RelCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblConActivos.Intempresa = TblCCosto.INtEmpresa and TblConActivos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
                PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblConActivosIntempresa = TblSubCCosto.IntEmpresa and TblConActivos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
                RelGrupo.StrRelacion = "LEFT JOIN TblGrupoActivos ON TblConActivos.IntEmpresa = TblGrupoActivos.IntEmpresa and TblConActivos.StrGrupo = TblGrupoActivos.StrIdGrupoActivo" & vbCrLf
                RelUbicacion.StrRelacion = "LEFT JOIN TblUbicaciones ON TblConActivos.StrUbicacion = TblUbicaciones.StrIdUbicacion"
                PAula.StrRelacion = "LEFT JOIN TblActParametro1 ON TblConActivos.StrAula = TblActParametro1.StrIdParametro1"
            Case "Conceptos"
                RelGrupo.StrRelacion = "INNER JOIN TblGruposConcepto ON TblConceptosNom.IntGrupo = TblGruposConcepto.IntIdGrupo" & vbCrLf

            Case "Dependencias"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblVinculados.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelTipoTercero1.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
                RelSector.StrRelacion = "INNER JOIN TblSectores ON TblVinculados.StrSector = TblSectores.StrIdSector" & vbCrLf
                RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblVinculados.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblVinculados.StrZona = TblCiudades.StrIdCiudad" & vbCrLf
                RelCiudadTer.StrRelacion = "INNER JOIN TblCiudades as TblCiudadesTer ON TblTerceros.StrCiudad = TblCiudadesTer.StrIdCiudad" & vbCrLf
                RelBarrio.StrRelacion = "INNER JOIN TblBarrios ON TblVinculados.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf

            Case "Empleados"
                PCargo.StrRelacion = "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
                PEntidad.StrRelacion = "INNER JOIN TblEntidades ON TblEmpleados.StrEntidadF = TblEntidades.StrIdEntidad" & vbCrLf
                PFondoCC.StrRelacion = "INNER JOIN TblFondos as TblFondosCC ON TblEmpleados.StrAsf = TblFondosCC.StrIdFondo" & vbCrLf
                RelFondoCes.StrRelacion = "INNER JOIN TblFondos as TblFondosCes ON TblEmpleados.StrFondoCesantias = TblFondosCes.StrIdFondo" & vbCrLf
                RelFondoPension.StrRelacion = "INNER JOIN TblFondos as TblFondosPension ON TblEmpleados.StrFondoPensiones = TblFondosPension.StrIdFondo" & vbCrLf
                RelFondoSalud.StrRelacion = "INNER JOIN TblFondos as TblFondosSalud ON TblEmpleados.StrFondoSalud = TblFondosSalud.StrIdFondo" & vbCrLf
                RelTarifaArp.StrRelacion = "INNER JOIN TblTarifasArp ON TblEmpleados.StrTarifaArp = TblTarifasArp.StrIdCodigo" & vbCrLf
                RelSucursal.StrRelacion = "INNER JOIN TblSucursales  ON TblEmpleados.IntEmpresaE = TblSucursales.IntEmpresa and TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                RelCCosto.StrRelacion = "INNER JOIN TblCCosto  ON TblEmpleados.IntEmpresaE = TblCCosto.IntEmpresa and TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
                PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto  ON TblEmpleados.INtEmpresaE = TblSubCCosto.INtEmpresa and TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
                RelTipoContrato.StrRelacion = "INNER JOIN QryTipoContrato  ON TblEmpleadosContratos.IntTipoContrato = QryTipoContrato.Codigo" & vbCrLf
                RelCiudad.StrRelacion = "INNER JOIN TblCiudades  ON TblEmpleados.StrCiudadLab = TblCiudades.StrIdCiudad" & vbCrLf
                RelEscolaridad.StrRelacion = "INNER JOIN TblEscolaridad ON TblEmpleados.StrEscolaridad = TblEscolaridad.StrIdEscolaridad" & vbCrLf
                ''RelBanco.StrRelacion = "INNER JOIN TblEntidades ON TblEmpleados.StrEntidadF = TblEntidades.StrIdEntidad"
            Case "Plan Contable", "Dotación"

            Case "Precios Tercero"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblProductosTercero.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelProducto.StrRelacion = "lEFT JOIN TblProductos ON TblProductosTercero.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                RelLinea.StrRelacion = "LEFT JOIN TblLineas ON TblProductosTercero.StrLinea = TblLineas.StrIdLinea" & vbCrLf
                RelGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblProductosTercero.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblTerceros.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelSector.StrRelacion = "INNER JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf

            Case "Contacto Tercero"
                RelProfesion.StrRelacion = "INNER JOIN TblProfesiones ON TblProfesiones.IntIdProfesion = TblContactos.StrProfesion" & vbCrLf
                RelTercero.StrRelacion = "INNER JOIN TblTerceros on TblTerceros.StrIdTercero = TblContactos.StrTercero "
                PCargo.StrRelacion = "INNER JOIN TblContactosCargo on TblContactosCargo.StrContacto=TblContactos.StrIdContacto and TblContactosCargo.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                PCargo.StrRelacion += "INNER JOIN TblCargos ON TblContactosCargo.StrCargo = TblCargos.StrIdCargo" & vbCrLf
                RelReferencia.StrRelacion = "INNER JOIN TblContactosReferencia ON TblContactosReferencia.StrTercero= TblContactos.StrTercero AND TblContactosReferencia.StrContacto=TblContactos.StrIdContacto" & vbCrLf
                RelReferencia.StrRelacion += "INNER JOIN TblReferencias ON TblReferencias.StrIdReferencia=TblContactosReferencia.StrReferencia" & vbCrLf

            Case "Inmuebles"
                RelPropietario.StrRelacion = "INNER JOIN TblTerceros  ON TblLocales.StrPropietario = TblTerceros.StrIdTercero" & vbCrLf
                RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf

            Case "Productos"
                RelEquivalente1.StrRelacion = "lEFT JOIN TblProductosEquivalentes ON TblProductos.StrIdProducto = TblProductosEquivalentes.StrProducto" & vbCrLf
                RelGrupo.StrRelacion = "lEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelLinea.StrRelacion = "lEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
                RelTarifaIva.StrRelacion = "lEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
                PProductoParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
                RelProveedor.StrRelacion = "LEFT JOIN TblTerceros ON TblProductos.StrProveedor = TblTerceros.StrIdTercero" & vbCrLf

            Case "Referencias"
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblReferencias.StrProveedor = TblTerceros.StrIdTercero" & vbCrLf
            Case "Terceros"
                RelEstado.StrRelacion = "LEFT JOIN TbleSTADOS ON TblTerceros.intTEstado = TblEstados.IntIdEstado" & vbCrLf
                RelTipoTercero1.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
                RelTerceroParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerceroParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelTerceroParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
                RelTerceroParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
                RelTerceroParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
                RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblTerceros.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
                RelSector.StrRelacion = "INNER JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
                RelBarrio.StrRelacion = "INNER JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
                RelTercero.StrRelacion = "" & vbCrLf

            Case "Precio Unidades"
                RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblProductos.stridproducto = Tblpresentacion.strproducto  " & vbCrLf
                RelProducto.StrRelacion += "INNER JOIN TblUnidades ON TblUnidades.StrIdUnidad = Tblpresentacion.StrUnidad  " & vbCrLf

            Case "Terceros Sin Movimiento"
                RelEstado.StrRelacion = "LEFT JOIN TbleSTADOS ON TblTerceros.intTEstado = TblEstados.IntIdEstado" & vbCrLf
                RelTipoTercero1.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
                RelTerceroParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerceroParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelTerceroParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
                RelTerceroParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
                RelTerceroParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
                RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblTerceros.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
                RelSector.StrRelacion = "INNER JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
                RelBarrio.StrRelacion = "INNER JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
                RelTransaccion.StrRelacion = "JOIN TblDocumentos ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelTransaccion.StrRelacion += "JOIN TblTransacciones ON TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                RelTercero.StrRelacion = "" & vbCrLf
            Case Else

                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
        End Select

    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""

        If RelProducto.BolRelacion Then
            Strsql += RelProducto.StrRelacion
        End If
        If RelLinea.BolRelacion Then
            Strsql += RelLinea.StrRelacion
        End If
        If RelGrupo.BolRelacion Then
            Strsql += RelGrupo.StrRelacion
        End If
        If RelEquivalente1.BolRelacion Then
            Strsql += RelEquivalente1.StrRelacion
        End If
        If RelTarifaIva.BolRelacion Then
            Strsql += RelTarifaIva.StrRelacion
        End If

        If RelTercero.BolRelacion Then
            Strsql += RelTercero.StrRelacion
        End If

        If RelTipoTercero1.BolRelacion Then
            Strsql += RelTipoTercero1.StrRelacion
        End If
        If RelPropietario.BolRelacion Then
            Strsql += RelPropietario.StrRelacion
        End If
        If RelTerceroParametro1.BolRelacion Then
            Strsql += RelTerceroParametro1.StrRelacion
        End If
        If RelTerceroParametro2.BolRelacion Then
            Strsql += RelTerceroParametro2.StrRelacion
        End If
        If RelTerceroParametro3.BolRelacion Then
            Strsql += RelTerceroParametro3.StrRelacion
        End If
        If RelTerceroParametro4.BolRelacion Then
            Strsql += RelTerceroParametro4.StrRelacion
        End If
        If RelTerceroParametro5.BolRelacion Then
            Strsql += RelTerceroParametro5.StrRelacion
        End If
        If PProductoParametro1.BolRelacion Then
            Strsql += PProductoParametro1.StrRelacion
        End If
        If RelVendedor.BolRelacion Then
            Strsql += RelVendedor.StrRelacion
        End If
        If RelCiudad.BolRelacion Then
            Strsql += RelCiudad.StrRelacion
        End If
        If RelCiudadTer.BolRelacion Then
            Strsql += RelCiudadTer.StrRelacion
        End If
        If RelSector.BolRelacion Then
            Strsql += RelSector.StrRelacion
        End If
        If RelEstado.BolRelacion Then
            Strsql += RelEstado.StrRelacion
        End If
        If RelBarrio.BolRelacion Then
            Strsql += RelBarrio.StrRelacion
        End If

        If PCargo.BolRelacion Then
            Strsql += PCargo.StrRelacion
        End If
        If PEntidad.BolRelacion Or RelBanco.BolRelacion Then
            Strsql += PEntidad.StrRelacion
        End If
        If PFondoCC.BolRelacion Then
            Strsql += PFondoCC.StrRelacion
        End If
        If RelFondoCes.BolRelacion Then
            Strsql += RelFondoCes.StrRelacion
        End If
        If RelFondoPension.BolRelacion Then
            Strsql += RelFondoPension.StrRelacion
        End If
        If RelFondoSalud.BolRelacion Then
            Strsql += RelFondoSalud.StrRelacion
        End If
        If RelTarifaArp.BolRelacion Then
            Strsql += RelTarifaArp.StrRelacion
        End If
        If RelSucursal.BolRelacion Then
            Strsql += RelSucursal.StrRelacion
        End If
        If RelCCosto.BolRelacion Then
            Strsql += RelCCosto.StrRelacion
        End If
        If PSubCCosto.BolRelacion Then
            Strsql += PSubCCosto.StrRelacion
        End If
        If RelTipoContrato.BolRelacion Then
            Strsql += RelTipoContrato.StrRelacion
        End If

        If RelReferencia.BolRelacion Then
            Strsql += RelReferencia.StrRelacion
        End If

        If RelProfesion.BolRelacion Then
            Strsql += RelProfesion.StrRelacion
        End If
        If RelUbicacion.BolRelacion Then
            Strsql += RelUbicacion.StrRelacion
        End If
        If PAula.BolRelacion Then
            Strsql += PAula.StrRelacion
        End If
        If RelProveedor.BolRelacion Then
            Strsql += RelProveedor.StrRelacion
        End If
        If RelEscolaridad.BolRelacion Then
            Strsql += RelEscolaridad.StrRelacion
        End If
        If RelTransaccion.BolRelacion Then
            Strsql += RelTransaccion.StrRelacion
        End If
        Return Strsql

    End Function


    Public Function SqlTerceros(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblTerceros.strIdTercero <> '0'"
        'StrCondicion += "And QryPuntos.IntPuntos > 0"
        'If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
        '    StrCondicion = StrCondicion & " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual
        '    StrCondicion = StrCondicion & " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual

        'Else
        '    StrCondicion = StrCondicion & " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        'End If
        RelTercero.BolRelacion = True

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And StrVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "select Left(TblTerceros.StrIdTercero,0) as Cod" & vbCrLf
        Strsql += ",Sum(TblTerceros.IntDato1) as DatoN1" & vbCrLf
        Strsql += ",Sum(TblTerceros.IntDato2) as DatoN2" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf & vbCrLf
        Strsql += "FROM TblTerceros " & vbCrLf
        Strsql += "LEFT JOIN QryTerceros" & Cl_VariablesGlobales.Usuario.Usuario & " as QryTerceros ON TblTerceros.StrIdTercero = QryTerceros.StrTercero" & vbCrLf
        Strsql += "LEFT JOIN QryPuntos ON TblTerceros.StrIdTercero = QryPuntos.StrTercero" & vbCrLf
        Strsql += "Inner join TblCiudades as TblCiudadesTer on TblTerceros.StrCiudad = TblCiudadesTer.StridCiudad " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblTerceros.StrIdTercero,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlContactosTerceros(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblTerceros.strIdTercero <> '0'" & vbCrLf

        RelTercero.BolRelacion = True

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblTerceros.StrVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "select Left(TblTerceros.StrIdTercero,0) as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblContactos " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblTerceros.StrIdTercero,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function

    Public Function SqlLocales(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblLocales.strIdLocal <> '0'"
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "select Left(TblLocales.strIdLocal,0) as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf & vbCrLf
        Strsql += "FROM TblLocales " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblLocales.strIdLocal,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlProductos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Bodega As New HgiComboTabla
        Bodega.TxtClave.Text = "*"
        Cl_FuncionesBD.QryTmpProductos(Bodega)

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblProductos.strIdProducto <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Left(TblProductos.StrIdProducto,0) as Cod" & vbCrLf
        'Strsql = "SELECT  1 as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblProductos " & vbCrLf
        Strsql += "Left Join TmpProductos On TblProductos.StrIdProducto = TmpProductos.StrProducto" & vbCrLf
        Strsql += "Inner Join TblIvas On TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
        Strsql += "lEFT JOIN TblMaximoMinimo ON TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto" & vbCrLf
        Strsql += "lEFT JOIN tblUbicaciones ON tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        'Strsql += "And TmpProductos.strUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "GROUP BY Left(TblProductos.StrIdProducto,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlReferencias(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Bodega As New HgiComboTabla
        Bodega.TxtClave.Text = "*"
        Cl_FuncionesBD.QryTmpProductos(Bodega)

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblReferencias.StrIdReferencia <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Left(TblReferencias.StrIdReferencia,0) as Cod" & vbCrLf
        'Strsql = "SELECT  1 as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblReferencias " & vbCrLf
        'Strsql += "Left Join TmpProductos On TblProductos.StrIdProducto = TmpProductos.StrProducto" & vbCrLf
        'Strsql += "Inner Join TblIvas On TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        'Strsql += "And TmpProductos.strUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "GROUP BY Left(TblReferencias.StrIdReferencia,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlPreciosTercero(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblProductosTercero.strProducto <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Left(TblProductos.StrIdProducto,0) as Cod" & vbCrLf

        Strsql = "SELECT  Avg(TblProductosTercero.IntPrecio) as Precio" & vbCrLf
        Strsql += ",min(TblProductosTercero.IntLista) as Lista" & vbCrLf
        Strsql += ",Avg(TblProductosTercero.IntDescuento) as Descuento" & vbCrLf


        'Strsql = "SELECT  1 as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblProductosTercero " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        'Strsql += "And TmpProductos.strUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "GROUP BY Left(TblProductosTercero.StrProducto,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlPlanContable(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblPlanContable.strIdCuenta <> '0'"
        StrCondicion += "and  TblPlanContable.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "SELECT  StrIdCuenta as Cod" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM " & Cl_VariablesGlobales.PlanContable & " As TblPlanContable" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY Left(TblPlanContable.StrIdCuenta,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Public Function SqlEmpleados(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        'StrCondicion = " Where TblEmpleados.strIdEmpleado <> '0'"
        StrCondicion = " Where 1 = 1"
        'StrCondicion += " And IntEstado = 1"

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "SELECT  1 as Cl" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblEmpleados" & vbCrLf
        Strsql += "INNER JOIN TblEmpleadosContratos on TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
        Strsql += "Left JOIN TblAcumulado ON TblEmpleados.StrIdEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblEmpleados.StrIdEmpleado,0)" & vbCrLf
        'Strsql = Strsql & " GROUP BY TblEmpleados.StrIdEmpleado"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Public Function SqlDependencias(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblVinculados.IntIdVinculado <> '0'"
        'StrCondicion += " And IntEstado = 1"

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        'Strsql = "SELECT  TblVinculados.IntIdVinculado as Vinculado"
        Strsql = "SELECT  Left(TblVinculados.IntIdVinculado,0) as Codx" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM TblVinculados" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Strsql += "GROUP BY Left(TblVinculados.IntIdVinculado,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Public Function SqlConceptos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConceptosNom.strIdConcepto <> '0'"
        'StrCondicion = StrCondicion & " And IntEstado = 1"

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "SELECT TblConceptosNom.strIdConcepto as Cod"

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql = Strsql & " FROM TblConceptosNom "
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion

        Strsql = Strsql & " GROUP BY Left(TblConceptosNom.strIdConcepto,0)"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Public Function SqlActivosFijos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConActivos.StrIdActivo <> '0'" & vbCrLf
        StrCondicion += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf

        Strsql = "SELECT Left(TblConActivos.StrIdActivo,0) as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += " FROM TblConActivos" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Strsql += " GROUP BY Left(TblConActivos.StrIdActivo,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Public Function SqlDotacion(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        'StrCondicion = " Where TblEmpleados.strIdEmpleado <> '0'"
        StrCondicion = " Where 1 = 1"
        'StrCondicion += " And IntEstado = 1"

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "SELECT  TblDotacionEmpleados.StrTalla as Cl" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDotacionEmpleados" & vbCrLf
        Strsql += "INNER JOIN TblEmpleados on TblEmpleados.StrIdEmpleado = TblDotacionEmpleados.StrEmpleado" & vbCrLf
        Strsql += "INNER JOIN TblDotaciones on TblDotaciones.StrIdDotacion = TblDotacionEmpleados.StrDotacion" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblEmpleados.StrIdEmpleado,0)" & vbCrLf
        Strsql += " , TblDotacionEmpleados.StrTalla" & vbCrLf
        'Strsql = Strsql & " GROUP BY TblEmpleados.StrIdEmpleado"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)

                    Select Case Forma.Informe.CboInforme.Text
                        Case "Activos Fijos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Activos"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case "Ubicacion"
                                    .StrCampoC = "TblUbicaciones.StrIdUbicacion"
                                    .StrCampoD = "TblUbicaciones.StrDescripcion"
                                    RelUbicacion.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    RelCCosto.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    RelSucursal.BolRelacion = True
                                Case "Grupo"
                                    .StrCampoC = " TblGrupoActivos.StrIdGrupoActivo "
                                    .StrCampoD = " TblGrupoActivos.StrDescripcion "
                                    RelGrupo.BolRelacion = True
                                Case Cl_VariablesGlobales.DesActParametro1
                                    .StrCampoC = " TblActParametro1.StrIdParametro1 "
                                    .StrCampoD = " TblActParametro1.StrDescripcion "
                                    PAula.BolRelacion = True
                                Case "FechaAdqui"
                                    .StrCampoC = " TblConActivos.DatFecha "
                                    .StrCampoD = " TblConActivos.DatFecha "
                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Conceptos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Codigo"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case "Grupo"
                                    .StrCampoC = "TblGruposConcepto.IntIdGrupo"
                                    .StrCampoD = "TblGruposConcepto.StrDescripcion"
                                    RelGrupo.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblConceptosNom.IntTipoConcepto "
                                    .StrCampoD = " TblConceptosNom.IntTipoConcepto "
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Empleados"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Caja de Compensacion"
                                    .StrCampoC = " TblFondosCC.StrIdFondo "
                                    .StrCampoD = " TblFondosCC.StrDescripcion "
                                    PFondoCC.BolRelacion = True
                                Case "Cargo"
                                    .StrCampoC = " TblCargos.StrIdCargo "
                                    .StrCampoD = " TblCargos.StrNombre "
                                    PCargo.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    RelCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case "Entidad"
                                    .StrCampoC = " TblEntidades.StrIdEntidad "
                                    .StrCampoD = " TblEntidades.StrDescripcion "
                                    PEntidad.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblEmpleados.IntEstado "
                                    .StrCampoD = " TblEmpleados.IntEstado "
                                    PEntidad.BolRelacion = True
                                Case "Fecha Nac"
                                    .StrCampoC = " TblEmpleados.DatFecNac "
                                    .StrCampoD = " TblEmpleados.DatFecNac "

                                Case "Fondo Cesantias"
                                    .StrCampoC = " TblFondosCes.StrIdFondo "
                                    .StrCampoD = " TblFondosCes.StrDescripcion "
                                    RelFondoCes.BolRelacion = True
                                Case "Fondo Pension"
                                    .StrCampoC = " TblFondospension.StrIdFondo "
                                    .StrCampoD = " TblFondosPension.StrDescripcion "
                                    RelFondoPension.BolRelacion = True
                                Case "Eps"
                                    .StrCampoC = " TblFondossalud.StrIdFondo "
                                    .StrCampoD = " TblFondosSalud.StrDescripcion "
                                    RelFondoSalud.BolRelacion = True
                                Case "TarifaArp"
                                    .StrCampoC = " TblTarifasArp.StrIdCodigo"
                                    .StrCampoD = " TblTarifasArp.StrDescripcion "
                                    RelTarifaArp.BolRelacion = True
                                Case "Marcado"
                                    .StrCampoC = " TblEmpleados.IntMarcado "
                                    .StrCampoD = " TblEmpleados.IntMarcado "

                                Case "Mes Nac"
                                    .StrCampoC = " month(TblEmpleados.DatFecNac) "
                                    .StrCampoD = " DATENAME(month, TblEmpleados.DatFecNac) "
                                Case "Mes Ing"
                                    .StrCampoC = " month(TblEmpleadosContratos.DatFecIngreso) "
                                    .StrCampoD = " DATENAME(month, TblEmpleadosContratos.DatFecIngreso) "


                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True

                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    RelSucursal.BolRelacion = True
                                Case "Tipo Contrato"
                                    .StrCampoC = " QryTipoContrato.Codigo "
                                    .StrCampoD = " QryTipoContrato.Descripcion "
                                    RelTipoContrato.BolRelacion = True






                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Dependencias"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Ciudad"
                                    .StrCampoC = "TblCiudades.StrIdCiudad"
                                    .StrCampoD = "TblCiudades.StrDescripcion"
                                    RelCiudad.BolRelacion = True
                                Case "CiudadTer"
                                    .StrCampoC = "TblCiudadesTer.StrIdCiudad"
                                    .StrCampoD = "TblCiudadesTer.StrDescripcion"
                                    RelCiudadTer.BolRelacion = True
                                Case "Dependencia"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case "Sector"
                                    .StrCampoC = "TblSectores.StrIdSector"
                                    .StrCampoD = "TblSectores.StrDescripcion"
                                    RelSector.BolRelacion = True

                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case "TipoTercero"
                                    .StrCampoC = "TblTiposTercero.IntIdTipoTercero"
                                    .StrCampoD = "TblTiposTercero.StrDescripcion"
                                    RelTipoTercero1.BolRelacion = True
                                    RelTercero.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor"
                                    .StrCampoD = "TblVendedores.StrNombre"
                                    RelVendedor.BolRelacion = True
                                Case "Barrio"
                                    .StrCampoC = " TblBarrios.StrIdBarrio"
                                    .StrCampoD = " TblBarrios.StrDescripcion "
                                    RelBarrio.BolRelacion = True
                                    'If RelTercero.BolRelacion = False Then
                                    RelTercero.BolRelacion = True
                                    'End If

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case "Dotación"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Dotación"
                                    .StrCampoC = " TblDotaciones.StrIdDotacion"
                                    .StrCampoD = " TblDotaciones.StrDescripcion "
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "

                            End Select

                        Case "Inmuebles"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Propietario"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                    RelPropietario.BolRelacion = True
                                    RelCiudad.BolRelacion = True
                                Case "Inmueble"
                                    .StrCampoC = " TblLocales.StrIdLocal "
                                    .StrCampoD = " TblLocales.StrDescripcion "

                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case "Plan Contable"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Cuenta"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Precios Tercero"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Grupo"
                                    '.StrCampoC = "TblGrupos.StrIdGrupo"
                                    .StrCampoC = " TblProductosTercero.StrGrupo"
                                    .StrCampoD = "TblGrupos.StrDescripcion"
                                    RelGrupo.BolRelacion = True
                                Case "Linea"
                                    '.StrCampoC = "TblLineas.StrIdLinea"
                                    .StrCampoC = "TblProductosTercero.StrLinea"
                                    .StrCampoD = "TblLineas.StrDescripcion"
                                    RelLinea.BolRelacion = True
                                Case "Producto"
                                    .StrCampoC = " TblProductosTercero.StrProducto "
                                    '.StrCampoC = "TblProductos.StrIdProducto"
                                    .StrCampoD = "TblProductos.StrDescripcion"
                                    RelProducto.BolRelacion = True
                                Case "Tercero"
                                    '.StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoC = " TblProductosTercero.StrTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor"
                                    .StrCampoD = "TblVendedores.StrNombre"
                                    RelVendedor.BolRelacion = True
                                    RelTercero.BolRelacion = True

                                Case "Sector"
                                    .StrCampoC = "TblSectores.StrIdSector"
                                    .StrCampoD = "TblSectores.StrDescripcion"
                                    RelTercero.BolRelacion = True
                                    RelSector.BolRelacion = True



                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Productos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Equivalente"
                                    .StrCampoC = " TblProductosEquivalentes.StrEquivalente "
                                    .StrCampoD = " TblProductosEquivalentes.StrEquivalente "

                                    RelEquivalente1.BolRelacion = True
                                Case "Grupo"
                                    .StrCampoC = " TblGrupos.StrIdGrupo "
                                    .StrCampoD = " TblGrupos.StrDescripcion "
                                    RelGrupo.BolRelacion = True
                                Case "Linea"
                                    .StrCampoC = " TblLineas.StrIdLinea "
                                    .StrCampoD = " TblLineas.StrDescripcion "
                                    RelLinea.BolRelacion = True

                                Case "Producto"
                                    .StrCampoO = " TblProductos.StrOrden"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag

                                Case "Tarifa Iva"
                                    .StrCampoC = "TblIvas.IntIdIva"
                                    .StrCampoD = "TblIvas.StrDescripcion"
                                    RelLinea.BolRelacion = True

                                Case "Vigente"
                                    .StrCampoC = " TblProductos.IntVigente "
                                    .StrCampoD = " TblProductos.IntVigente "
                                Case Cl_VariablesGlobales.ProdParametro1
                                    .StrCampoC = " TblProdParametro1.StrIdPParametro1 "
                                    .StrCampoD = " TblProdParametro1.StrDescripcion "
                                    PProductoParametro1.BolRelacion = True
                                Case "Ubicacion"
                                    .StrCampoC = " tblubicaciones.StrIdUbicacion "
                                    .StrCampoD = " tblubicaciones.StrDescripcion "
                                Case "Proveedor"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelProveedor.BolRelacion = True
                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case "Referencias"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Referencia"
                                    '.StrCampoC = " TblReferencias.StrIdReferencia "
                                    '.StrCampoD = " TblReferencias.StrDescripcion "

                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag

                                    'RelReferencia.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select
                        Case "Terceros", "Terceros Sin Movimiento"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Barrio"
                                    .StrCampoC = " TblBarrios.StrIdBarrio"
                                    .StrCampoD = " TblBarrios.StrDescripcion "
                                    RelBarrio.BolRelacion = True
                                Case "Ciudad"
                                    .StrCampoC = " TblCiudades.StrIdCiudad "
                                    .StrCampoD = " TblCiudades.StrDescripcion "
                                    RelCiudad.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblTiposTercero.IntIdTipoTercero "
                                    .StrCampoD = " TblTiposTercero.StrDescripcion "
                                    RelTipoTercero1.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = " TblVendedores.StrIdVendedor "
                                    .StrCampoD = " TblVendedores.StrNombre "
                                    RelVendedor.BolRelacion = True
                                Case "Sector"
                                    .StrCampoC = "TblSectores.StrIdSector"
                                    .StrCampoD = "TblSectores.StrDescripcion"
                                    RelSector.BolRelacion = True

                                Case "Tercero"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                    RelCiudad.BolRelacion = True
                                    RelBarrio.BolRelacion = True

                                Case "Estado"
                                    .StrCampoC = "TblEstados.IntIdEstado"
                                    .StrCampoD = "TblEstados.StrDescripcion"
                                    RelEstado.BolRelacion = True
                                Case "Marcado"
                                    .StrCampoC = "TblTerceros.IntMarcado"
                                    .StrCampoD = "TblTerceros.IntMarcado"
                                Case "FechaIng"
                                    .StrCampoC = " TblTerceros.DatFechaIngreso "
                                    .StrCampoD = " TblTerceros.DatFechaIngreso "
                                Case "Puntos"
                                    .StrCampoC = "QryPuntos.IntPuntos"
                                    .StrCampoD = ""
                                Case Cl_VariablesGlobales.TerParametro1
                                    .StrCampoC = " TblTerParametro1.StrIdParametro "
                                    .StrCampoD = " TblTerParametro1.StrDescripcion "
                                    RelTerceroParametro1.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro2
                                    .StrCampoC = " TblTerParametro2.StrIdParametro "
                                    .StrCampoD = " TblTerParametro2.StrDescripcion "
                                    RelTerceroParametro2.BolRelacion = True

                                Case Cl_VariablesGlobales.TerParametro3
                                    .StrCampoC = " TblTerParametro3.StrIdParametro "
                                    .StrCampoD = " TblTerParametro3.StrDescripcion "
                                    RelTerceroParametro3.BolRelacion = True

                                Case Cl_VariablesGlobales.TerParametro4
                                    .StrCampoC = " TblTerParametro4.StrIdParametro "
                                    .StrCampoD = " TblTerParametro4.StrDescripcion "
                                    RelTerceroParametro4.BolRelacion = True

                                Case Cl_VariablesGlobales.TerParametro5
                                    .StrCampoC = " TblTerParametro5.StrIdParametro "
                                    .StrCampoD = " TblTerParametro5.StrDescripcion "
                                    RelTerceroParametro5.BolRelacion = True
                                Case "Transacción"
                                    .StrCampoC = "TblTransacciones.IntIdTransaccion"
                                    .StrCampoD = "TblTransacciones.StrDescripcion"
                                    RelTransaccion.BolRelacion = True
                                Case ""


                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case "Contacto Tercero"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo

                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                Case "Contacto"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case "Mes Nac"
                                    .StrCampoC = " month(TblContactos.DatFechaNac) "
                                    .StrCampoD = " DATENAME(month, TblContactos.DatFechaNac) "
                                Case "Profesion"
                                    .StrCampoC = "TblProfesiones.IntIdProfesion"
                                    .StrCampoD = "TblProfesiones.Strnombre"
                                    RelProfesion.BolRelacion = True
                                Case "Cargo"
                                    .StrCampoC = " TblCargos.StrIdCargo "
                                    .StrCampoD = " TblCargos.StrNombre "
                                    PCargo.BolRelacion = True
                                Case "Referencia"
                                    .StrCampoC = " TblReferencias.StrIdReferencia "
                                    .StrCampoD = " TblReferencias.StrDescripcion "
                                    RelReferencia.BolRelacion = True

                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case "Precio Unidades"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Producto"
                                    .StrCampoC = Forma.CboColumna1.Tag
                                    .StrCampoD = Forma.CboColumna2.Tag

                                    RelProducto.BolRelacion = True
                                Case "Unidad"
                                    .StrCampoC = " TblUnidades.StrIdUnidad "
                                    .StrCampoD = " TblUnidades.StrDescripcion "
                                    .StrCampo1 = Forma.CboColumna3.Tag
                                    .StrCampo2 = Forma.CboColumna4.Tag
                                    .StrCampo3 = Forma.CboColumna5.Tag
                                    .StrCampo4 = Forma.CboColumna6.Tag
                                    .StrCampo5 = Forma.CboColumna7.Tag
                                    .StrCampo6 = Forma.CboColumna8.Tag
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                            End Select

                        Case Else
                            Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
                    End Select

                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If


        Next


    End Sub
    Private Sub EvaluarColumna(ByVal CboColumna As HgiCombo)
        Select Case Forma.Informe.CboInforme.Text

            Case "Activos Fijos", "Dotación"
            Case "Conceptos"
                Select Case CboColumna.Text
                    Case "CCosto"
                        RelCCosto.BolRelacion = True
                    Case ""

                    Case Else

                End Select
            Case "Empleados"
                Select Case CboColumna.Text
                    Case "Banco", "BancoDes"
                        PEntidad.BolRelacion = True
                    Case "Cargo", "CargoD"
                        PCargo.BolRelacion = True
                    Case "Sucursal", "SucursalD"
                        RelSucursal.BolRelacion = True
                    Case "CCosto", "CCostoD"
                        RelCCosto.BolRelacion = True
                    Case "SubCCosto", "SubCCostoD"
                        PSubCCosto.BolRelacion = True
                    Case "Escolaridad", "EscolaridadD"
                        RelEscolaridad.BolRelacion = True
                    Case "F.Salud", "F.SaludD"
                        RelFondoSalud.BolRelacion = True
                    Case "TarifaArp", "TarifaArpD"
                        RelTarifaArp.BolRelacion = True
                    Case "F.Pension", "F.PensionD"
                        RelFondoPension.BolRelacion = True
                    Case "F.Cesantias", "F.CesantiasD"
                        RelFondoCes.BolRelacion = True
                    Case "Tipo Contrato", "Tipo ContratoD"
                        RelTipoContrato.BolRelacion = True
                    Case "CiudadLab", "CiudadLabD"
                        RelCiudad.BolRelacion = True
                    Case "CCF", "CCFD"
                        PFondoCC.BolRelacion = True

                    Case Else
                End Select
            Case "Dependencias"
                Select Case CboColumna.Text

                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select

            Case "Inmuebles"
                Select Case CboColumna.Text

                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select

            Case "Plan Contable"
                Select Case CboColumna.Text

                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select
            Case "Productos"
                Select Case CboColumna.Text
                    Case "Descripcion", "Unidad"
                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select

            Case "Contacto Tercero"
                Select Case CboColumna.Text
                    Case "Descripcion", "Unidad"
                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select

            Case "Precios Tercero"
                Select Case CboColumna.Text
                    Case "CCosto"
                        RelCCosto.BolRelacion = True
                    Case ""

                    Case Else

                End Select
            Case "Referencias"
                Select Case CboColumna.Text
                    Case "CCosto"
                        RelCCosto.BolRelacion = True
                    Case ""
                    Case Else

                End Select
            Case "Terceros", "Terceros Sin Movimiento"
                Select Case CboColumna.Text

                    Case "CCosto"
                        RelCCosto.BolRelacion = True


                    Case ""

                    Case Else

                End Select
            Case Else
                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
        End Select


    End Sub

    Private Sub ImprimirMaestro(ByVal PGrupoReporte As GruposReporte, ByVal Pstrsql As String, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)

        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
        Try
            Informe.SetAnchoCampo(VCampos, 1, Forma.SpnAncho1.EditValue)
            Informe.SetAnchoCampo(VCampos, 2, Forma.SpnAncho2.EditValue)
            Informe.SetAnchoCampo(VCampos, 3, Forma.SpnAncho3.EditValue)
            Informe.SetAnchoCampo(VCampos, 4, Forma.SpnAncho4.EditValue)
            Informe.SetAnchoCampo(VCampos, 5, Forma.SpnAncho5.EditValue)
            Informe.SetAnchoCampo(VCampos, 6, Forma.SpnAncho6.EditValue)
            Informe.SetAnchoCampo(VCampos, 7, Forma.SpnAncho7.EditValue)
            Informe.SetAnchoCampo(VCampos, 8, Forma.SpnAncho8.EditValue)


        Catch ex As Exception
        End Try

        'VCampos(9).Ancho = 50
        'VCampos(9).Izquierda = VCampos(3).Izquierda











        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = ""

        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Pstrsql, PstrInforme)
        If (VCampos(6).Izquierda + VCampos(6).Ancho) > 800 Then
            Informe.Horizontal(True)
        End If






        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintAlto = Forma.GrupoReporte.Nivel1.TxtAlto.EditValue
        PintArr = 82


        Informe.LlenarArr(VCampos(1), UCase(Forma.CboColumna1.Text), "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), UCase(Forma.CboColumna2.Text), "Col2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        TipoDato(Forma.CboColumna3.Tag, TDato, TAlin, TFormato)
        Informe.LlenarArr(VCampos(3), UCase(Forma.CboColumna3.Text), "Col3", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        TipoDato(Forma.CboColumna4.Tag, TDato, TAlin, TFormato)

        Informe.LlenarArr(VCampos(4), UCase(Forma.CboColumna4.Text), "Col4", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        TipoDato(Forma.CboColumna5.Tag, TDato, TAlin, TFormato)


        'PonerFormato()
        'TObjeto = TipoObjeto(Forma.CboColumna5.Tag)
        'Informe.LlenarArr(VCampos(8), Campo(6), PintArr, PintAlto, TAlin,, TDato, TDato, 0, PFuente, PTamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        Informe.LlenarArr(VCampos(5), UCase(Forma.CboColumna5.Text), "Col5", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), UCase(Forma.CboColumna5.Text), "Col5", PintArr, PintAlto, TObjeto, TDato, TDato, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

        TipoDato(Forma.CboColumna6.Tag, TDato, TAlin, TFormato)
        Informe.LlenarArr(VCampos(6), UCase(Forma.CboColumna6.Text), "Col6", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        TipoDato(Forma.CboColumna7.Tag, TDato, TAlin, TFormato)
        Informe.LlenarArr(VCampos(7), UCase(Forma.CboColumna7.Text), "Col7", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        TipoDato(Forma.CboColumna8.Tag, TDato, TAlin, TFormato)
        Informe.LlenarArr(VCampos(8), UCase(Forma.CboColumna8.Text), "Col8", PintArr, PintAlto, 0, 0, TAlin, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoMaestro(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j




        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)


        'Informe.MostrarInformeScript(Forma.CmdPerImprimir.Enabled)
        Informe.MostrarInformeScript()


    End Sub
    Private Sub ImprimirPreciosTercero(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String = ""
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)

        StrSql = SqlPreciosTercero(Forma.GrupoReporte)







        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "Lista", "Lista", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Precio", "Precio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Descuento", "Descuento", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPreciosTercero(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(1), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Edad", "TEdad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoPreciosTercero(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

            Case "", "Tipo", "Documento"

            Case Else

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        If PintNivel = PGruposReporte.VUltimo Then
            Informe.LlenarArr(VCampos(3), "Lista", "Lista" & PintNivel, PintArr, PintAlto, 1, 1, 0, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "Precio", "Precio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
            Informe.LlenarArr(VCampos(5), "Descuento", "Descuento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPorcentaje, False)
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub
    Private Sub LlenarCamposGrupoMaestro(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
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

        If PintNivel = PGruposReporte.VUltimoAct Then
            Detalle = True
        Else
            Detalle = False
        End If
        StrCampo = Pnivel.CboNivel.Text
        StrCampo1 = StrCodigo
        StrCampo2 = StrDescripcion

        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Select Case Forma.Informe.CboInforme.Text
            Case "Inmuebles"
                Select Case StrCampo
                    Case "Propietario"
                        Detalle = True
                End Select

        End Select



        If Detalle Then

            TipoDato(Forma.CboColumna3.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna3.Tag)
            Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            TipoDato(Forma.CboColumna4.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna4.Tag)
            Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            TipoDato(Forma.CboColumna5.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna5.Tag)
            Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)


            TipoDato(Forma.CboColumna6.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna6.Tag)
            Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            TipoDato(Forma.CboColumna7.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna7.Tag)
            Informe.LlenarArr(VCampos(7), Campo(5), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            TipoDato(Forma.CboColumna8.Tag, TDato, TAlin, TFormato)
            PonerFormato()
            TObjeto = TipoObjeto(Forma.CboColumna8.Tag)
            Informe.LlenarArr(VCampos(8), Campo(6), PintArr, PintAlto, TObjeto, TDato, TAlin, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)




        Else
            Informe.LlenarArr(VCampos(3), "Cod", "Cod" & PintNivel, PintArr, PintAlto, 1, 1, 0, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Select Case Forma.CboColumna5.Tag
                Case "TblTerceros.IntDato1"

                    TipoDato(Forma.CboColumna5.Tag, TDato, TAlin, TFormato)
                    PonerFormato()
                    TObjeto = TipoObjeto(Forma.CboColumna5.Tag)
                    Informe.LlenarArr(VCampos(5), "DatoN1", "DatoN1" & PintNivel, PintArr, PintAlto, TObjeto, TDato, TAlin, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            End Select
            Select Case Forma.CboColumna6.Tag
                Case "TblTerceros.IntDato2"

                    TipoDato(Forma.CboColumna6.Tag, TDato, TAlin, TFormato)
                    PonerFormato()
                    TObjeto = TipoObjeto(Forma.CboColumna6.Tag)
                    Informe.LlenarArr(VCampos(6), "DatoN2", "DatoN2" & PintNivel, PintArr, PintAlto, TObjeto, TDato, TAlin, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

            End Select


        End If



        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub

    Private Sub PonerFormato()
        Select Case TFormato
            Case 0
            Case 1
                FormatoI = Cl_VariablesGlobales.FormatoIValor
            Case 2
                FormatoI = Cl_VariablesGlobales.FormatoICantidad
            Case 3
                FormatoI = Cl_VariablesGlobales.FormatoIPrecio
            Case 4
                FormatoI = Cl_VariablesGlobales.FormatoICantidadPH
            Case 5
                FormatoI = Cl_VariablesGlobales.FormatoIPorcentaje
            Case 6
                FormatoI = Cl_VariablesGlobales.FormatoFecha
            Case 8
                FormatoI = "#,###.00"
            Case Else
                FormatoI = ""
        End Select
    End Sub

    Public Function SqlPreciosUnidad(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String = ""

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = "Where TblProductos.stridProducto <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Tblpresentacion.strunidad as Unidad" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM Tblpresentacion " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY Tblpresentacion.strunidad" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql
    End Function
    Public Function SqlTercerosSinMovimiento(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "WHERE NOT EXISTS (" & vbCrLf
        StrCondicion += "SELECT 1" & vbCrLf
        StrCondicion += "FROM TblDocumentos" & vbCrLf
        StrCondicion += "LEFT JOIN TblTransacciones ON TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        StrCondicion += "WHERE(TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
        StrCondicion += "AND TblTransacciones.IntCausacion = 1" & vbCrLf
        StrCondicion += "And TblTransacciones.IntTipoDocumentoElectronico = 1)" & vbCrLf

        If Forma.ChkPV.Checked = True Then
            StrCondicion += "OR (TblTransacciones.IntPuntoVenta = 1" & vbCrLf
            StrCondicion += "AND TblTerceros.StrIdTercero = TblDocumentos.StrTercero)" & vbCrLf
        End If

        StrCondicion += "And (TblTransacciones.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1, 2
                StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf

        End Select
        StrCondicion += "))And TblTerceros.IntTEstado = 1" & vbCrLf
        RelTercero.BolRelacion = True

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And StrVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion



        Strsql = "select Left(TblTerceros.StrIdTercero,0) as Cod" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf & vbCrLf
        Strsql += "FROM TblTerceros " & vbCrLf
        Strsql += "LEFT JOIN QryTerceros" & Cl_VariablesGlobales.Usuario.Usuario & " as QryTerceros ON TblTerceros.StrIdTercero = QryTerceros.StrTercero" & vbCrLf
        Strsql += "LEFT JOIN QryPuntos ON TblTerceros.StrIdTercero = QryPuntos.StrTercero" & vbCrLf
        Strsql += "Inner join TblCiudades as TblCiudadesTer on TblTerceros.StrCiudad = TblCiudadesTer.StridCiudad " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY Left(TblTerceros.StrIdTercero,0)" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql
    End Function
End Class
