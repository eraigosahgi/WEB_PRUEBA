Imports FworkHgi
Public Class Ctrl_CambioEmpleadoCia
    Public forma As FrmCambioEmpleadoCia

    Public Sub New(ByVal form As FrmCambioEmpleadoCia)
        forma = form
    End Sub

    Public Sub BuscarBasesDatos()
        Try
            If Cl_VariablesGlobales.ServidorSQL <> "" Then
                'Abrir conexion con el servidor y establecer parametros iniciales
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Bases de Datos"
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                Cl_Versiones.BasesDatosSQLServer(Cl_VariablesGlobales.ServidorSQL, forma.HgiRadioAut.EditValue, "", "", forma.CboBD)


                Cl_Funciones.PararBarraProgreso()
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' se valida si la periodicidad es la misma 
    ''' </summary>
    ''' <returns></returns>
    Public Function ValidaPeriodicidadBD() As Boolean
        Dim Strsql As String
        Dim PeriodicidadNomina, PeriodicidadNominaDes As Integer
        Try

            PeriodicidadNomina = Cl_FuncionesBD.GetEmpresaCampoInteger("IntIntervalo")

            Strsql = " Select IntIntervalo " & vbCrLf
            Strsql += " From " & forma.CboBD.Text & ". " & "DBO.TblEmpresas" & vbCrLf
            Strsql += " Where IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            PeriodicidadNominaDes = Cl_VariablesGlobales.RetornaSql(Strsql)

            If PeriodicidadNomina = PeriodicidadNominaDes Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Function

    Public Sub EnviarMaestros()
        EnviarTablaMaestro("TblCargos", "StrIdCargo")
        EnviarTablaMaestro("TblTurnos", "IntIdTurno")
        EnviarTablaMaestro("TblCCosto", "StrIdCCosto")
        EnviarTablaMaestro("TblZonas", "StrIdZona")
        EnviarTablaMaestro("TblCiudades", "StrIdCiudad")
        EnviarTablaMaestro("TblEntidades", "StrIdEntidad")
        EnviarTablaMaestro("TblFormasdePago", "IntIdFormaPago")
        EnviarTablaMaestro("TblPuesto", "StrIdPuesto")
        EnviarTablaMaestro("TblRegimenLab", "IntIdRegimen")
        EnviarTablaMaestro("TblSubCCosto", "StrIdSubCCosto")
        EnviarTablaMaestro("TblSucursales", "StrIdSucursal")
        EnviarTablaMaestro("TblTarifasArp", "StrIdCodigo")
        EnviarTablaMaestro("TblConceptosNom", "StrIdConcepto")
        EnviarTablaMaestro("TblEvaluacion", "IntIdEvaluacion")
        EnviarTablaMaestro("TblEntidades", "StrIdEntidad")
        EnviarTablaMaestro("TblBancos", "StrIdBanco")
        EnviarTablaMaestro("TblLiqConceptos", "StrConceptoPPal")

    End Sub

    Public Sub EnviarTablaMaestro(ByVal PstrTabla As String, ByVal PstrCampoClave As String)
        Dim Strsql As String
        Try
            Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "]" & vbCrLf
            Strsql += "Select  A.* From " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] A" & vbCrLf
            Strsql += "LEFT JOIN " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] B" & vbCrLf
            Strsql += " On A." & PstrCampoClave & " = B." & PstrCampoClave & vbCrLf
            If PstrTabla = "TblLiqConceptos" Then
                Strsql += "  And A.StrConceptoLiq= b.StrConceptoLiq " & vbCrLf
            End If
            Strsql += " where B." & PstrCampoClave & " Is null"

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Public Sub EnviarMovimientoEmpleado()
        BorrarMovimeintoEmpleado()
        InsertarMivimientoEmpleado()
    End Sub


    Public Sub BorrarMovimeintoEmpleado()

        Dim Strcondicion As String
        Dim Strcondicion2 As String
        Strcondicion2 = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "TblEmpleados.StrSucursal")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "TblEmpleados.StrCCosto")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

        'Proceso Tabla TblCesantiasAño
        Strcondicion = GetCondicionTabla("TblCesantiasAno")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblCesantiasAno", Strcondicion, Strcondicion2)


        'Proceso Tabla TblCesantiasAnt
        Strcondicion = GetCondicionTabla("TblCesantiasAnt")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblCesantiasAnt", Strcondicion, Strcondicion2)


        'Proceso Tabla Conceptosempleado
        Strcondicion = GetCondicionTabla("TblConceptoEmpleado")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblConceptoEmpleado", Strcondicion, Strcondicion2)

        'Proceso tabla deducciones
        Strcondicion = GetCondicionTabla("TblDeducciones")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblDeducciones", Strcondicion, Strcondicion2)


        'Proceso tabla Empleado Evaluacion
        Strcondicion = GetCondicionTabla("TblEmpleadoEvaluacion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblEmpleadoEvaluacion", Strcondicion, Strcondicion2)


        'Proceso tabla Empleado Profesion
        Strcondicion = GetCondicionTabla("TblEmpleadoProfesion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblEmpleadoProfesion", Strcondicion, Strcondicion2)

        'Proceso tabla Liquidacion
        Strcondicion = GetCondicionTabla("TblLiquidacion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblLiquidacion", Strcondicion, Strcondicion2)

        'Proceso tabla Netos
        Strcondicion = GetCondicionTabla("TblNetos")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblNetos", Strcondicion, Strcondicion2)


        'Proceso tabla NovedadesG
        Strcondicion = GetCondicionTabla("TblNovedadesG")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblNovedadesG", Strcondicion, Strcondicion2)

        'Proceso tabla NovedadesP
        Strcondicion = GetCondicionTabla("TblNovedadesP")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblNovedadesP", Strcondicion, Strcondicion2)


        'Proceso tabla PagosEmpleado
        Strcondicion = GetCondicionTabla("TblPagosEmpleado")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblPagosEmpleado", Strcondicion, Strcondicion2)

        'Proceso tabla Saldos nom(saldoprestamos)
        Strcondicion = GetCondicionTabla("TblSaldosNom")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        BorrarMovimeintoEmpleadoTabla("TblSaldosNom", Strcondicion, Strcondicion2)

        'proceso Tabla Prestamos
        Strcondicion = GetCondicionTabla("TblPrestamos")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblPrestamos", Strcondicion, Strcondicion2)


        'proceso Tabla prima
        Strcondicion = GetCondicionTabla("TblPrimaSem")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblPrimaSem", Strcondicion, Strcondicion2)


        'proceso Tabla Salarios
        Strcondicion = GetCondicionTabla("TblSalarios")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblSalarios", Strcondicion, Strcondicion2)


        'proceso Tabla TiempoLaborado
        Strcondicion = GetCondicionTabla("TblTiempoLaborado")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblTiempoLaborado", Strcondicion, Strcondicion2)

        'proceso Tabla Vacaciones
        Strcondicion = GetCondicionTabla("TblVacaciones")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblVacaciones", Strcondicion, Strcondicion2)


        'proceso Tabla VacacionesDet
        Strcondicion = GetCondicionTabla("TblVacacionesDet")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblVacacionesDet", Strcondicion, Strcondicion2)

        'proceso tabla contratos
        Strcondicion = GetCondicionTabla("TblEmpleadosContratos")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblEmpleadosContratos", Strcondicion, Strcondicion2)


        'proceso tabla TblLiqDef
        Strcondicion = GetCondicionTabla("TblLiqDef")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        BorrarMovimeintoEmpleadoTabla("TblLiqDef", Strcondicion, Strcondicion2)

    End Sub

    Public Sub InsertarMivimientoEmpleado()
        Dim Strcondicion As String
        Dim Strcondicion2 As String
        Strcondicion2 = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "TblEmpleados.StrSucursal")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "TblEmpleados.StrCCosto")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "TblEmpleados.StrSubCCosto")
        Strcondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "TblEmpleados.StrIdEmpleado")

        'Proceso Tabla Empleados
        Strcondicion = GetCondicionTabla("TblEmpleados")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        'insertar los empleados que no estan
        InsertarMovimeintoEmpleadoTabla("TblEmpleados", Strcondicion, Strcondicion2)

        'proceso tabla contratos
        Strcondicion = GetCondicionTabla("TblEmpleadosContratos")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblEmpleadosContratos", Strcondicion, Strcondicion2)

        'proceso tabla LiqDef
        Strcondicion = GetCondicionTabla("TblLiqDef")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblLiqDef", Strcondicion, Strcondicion2)

        'Proceso Tabla TblCesantiasAño
        Strcondicion = GetCondicionTabla("TblCesantiasAno")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblCesantiasAno", Strcondicion, Strcondicion2)

        'Tabla Cesantas anticipadas
        Strcondicion = GetCondicionTabla("TblCesantiasAnt")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblCesantiasAnt", Strcondicion, Strcondicion2)


        'Proceso Tabla Conceptosempleado
        Strcondicion = GetCondicionTabla("TblConceptoEmpleado")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblConceptoEmpleado", Strcondicion, Strcondicion2)

        'Proceso tabla deducciones
        Strcondicion = GetCondicionTabla("TblDeducciones")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblDeducciones", Strcondicion, Strcondicion2)


        'Proceso tabla Empleado Evaluacion
        Strcondicion = GetCondicionTabla("TblEmpleadoEvaluacion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblEmpleadoEvaluacion", Strcondicion, Strcondicion2)


        'Proceso tabla Empleado Profesion
        Strcondicion = GetCondicionTabla("TblEmpleadoProfesion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblEmpleadoProfesion", Strcondicion, Strcondicion2)

        'Proceso tabla Liquidacion
        Strcondicion = GetCondicionTabla("TblLiquidacion")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblLiquidacion", Strcondicion, Strcondicion2)

        'Proceso tabla Netos
        Strcondicion = GetCondicionTabla("TblNetos")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblNetos", Strcondicion, Strcondicion2)


        'Proceso tabla NovedadesG
        Strcondicion = GetCondicionTabla("TblNovedadesG")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblNovedadesG", Strcondicion, Strcondicion2)

        'Proceso tabla NovedadesP
        Strcondicion = GetCondicionTabla("TblNovedadesP")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblNovedadesP", Strcondicion, Strcondicion2)


        'Proceso tabla PagosEmpleado
        Strcondicion = GetCondicionTabla("TblPagosEmpleado")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblPagosEmpleado", Strcondicion, Strcondicion2)


        'proceso Tabla Prestamos
        Strcondicion = GetCondicionTabla("TblPrestamos")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblPrestamos", Strcondicion, Strcondicion2)


        'Proceso tabla Saldos nom(saldoprestamos)
        Strcondicion = GetCondicionTabla("TblSaldosNom")
        Strcondicion += Strcondicion2
        Strcondicion += " )"
        InsertarMovimeintoEmpleadoTabla("TblSaldosNom", Strcondicion, Strcondicion2)

        'proceso Tabla prima
        Strcondicion = GetCondicionTabla("TblPrimaSem")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblPrimaSem", Strcondicion, Strcondicion2)


        'proceso Tabla Salarios
        Strcondicion = GetCondicionTabla("TblSalarios")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblSalarios", Strcondicion, Strcondicion2)


        'proceso Tabla TiempoLaborado
        Strcondicion = GetCondicionTabla("TblTiempoLaborado")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblTiempoLaborado", Strcondicion, Strcondicion2)

        'proceso Tabla Vacaciones
        Strcondicion = GetCondicionTabla("TblVacaciones")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblVacaciones", Strcondicion, Strcondicion2)


        'proceso Tabla VacacionesDet
        Strcondicion = GetCondicionTabla("TblVacacionesDet")
        Strcondicion += Strcondicion2
        Strcondicion += " ) "
        InsertarMovimeintoEmpleadoTabla("TblVacacionesDet", Strcondicion, Strcondicion2)

    End Sub

    Public Sub BorrarMovimeintoEmpleadoTabla(ByVal PstrTabla As String, ByVal PStrcondicion As String, ByVal PStrcondicion2 As String)
        Dim Strsql As String


        Try
            Strsql = "DELETE " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] " & vbCrLf
            Select Case PstrTabla

                Case "TblConceptoEmpleado", "TblEmpleadoEvaluacion", "TblEmpleadoProfesion", "TblPrestamos", "TblSalarios", "TblVacaciones", "TblVacacionesDet", "TblEmpleadosContratos", "TblLiqDef"
                    Strsql += "From " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] " & vbCrLf
                    Strsql += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                    Strsql += " WHERE StrEmpleado = Strempleado " & vbCrLf
                    Strsql += PStrcondicion2
                Case "TblCesantiasAno", "TblCesantiasAnt", "TblConceptoEmpleado"
                    Strsql += "From " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] " & vbCrLf
                    Strsql += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                    Strsql += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += PStrcondicion2
                Case Else
                    Strsql += "From " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] " & vbCrLf
                    Strsql += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                    Strsql += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += PStrcondicion2
            End Select
            Strsql += PStrcondicion
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
    Public Sub InsertarMovimeintoEmpleadoTabla(ByVal PstrTabla As String, ByVal PStrcondicion As String, ByVal PStrcondicion2 As String)
        Dim Strsql As String
        Dim Respuesta As String = ""
        Try
            Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "]" & vbCrLf
            If PstrTabla = "TblTiempoLaborado" Then
                Strsql += "(IntEmpresa ,IntAno , IntPeriodo ,StrEmpleado ,DatHoraI  ,DatHoraF ,IdSeguridad) " & vbCrLf
                Strsql += "Select  IntEmpresa ,IntAno , IntPeriodo ,StrEmpleado ,DatHoraI  ,DatHoraF ,IdSeguridad From " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
            Else
                Strsql += "Select " & PstrTabla & ".* From " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
                Strsql += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            End If

            'se valida si la tabla es empleados
            Select Case PstrTabla
                Case "TblEmpleados"
                    Strsql = " INSERT " & forma.CboBD.Text & "." & "DBO.[" & PstrTabla & "] (StrIdEmpleado, StrNombre, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrTipoId, StrIdentificacion, StrCiudadDoc, IntDv, Foto, StrDireccion, StrCiudadDir, StrTelefono1, StrTelefono2, StrTelefono3, StrFax, 
                         StrMail, StrBeeper, StrCelular, DatFecNac, StrCiudadNac, StrEstadoCivil, IntContratoActual, StrCategoria, IntRegimen, IntSalarioIntegral, StrTipoSalario, IntEstado, StrTipoSangre, BolSexo, StrConyugue, StrEscolaridad, IntHijos, 
                         IntVivienda, IntVehiculo, StrCargo, IntEmpresaE, StrSucursal, StrCCosto, StrSubCCosto, IntSubTipoCotizante, StrFondoPensiones, StrFondoCesantias, StrFondoSalud, StrCiudadLab, StrPuesto, StrASF, StrTarifaArp, 
                         StrCodTarEspAFP, InTUpcAdicional, StrBeneficiarioPacto, InTFormaPago, StrEntidadF, IntTipoCuenta, StrCuentaBancaria, StrCiudadBanco, StrCodigoBanco, IntPagaTransporte, IntPignoracion, IntHorasDia, IntValorHora, 
                         IntVacaciones, IntMarcado, IntTurno, IntProcRf, IntPorcentajeRfP2, IntAportePension, IntApoVolPension, IntMedPrepEdu, IntAporteAFC, IntEduViv, IntPersonasCargo, IntAporteSalud, IntPromedioRf, IntAuditaRf, IntDeclaraRenta, 
                         StrAnotaciones, StrTipoIdAnt, StrIdentificacionAnt, IntRiesgoAFP, IntExtranjeroNoCotizaPension, IntColombianoExterior, StrCondicionEspecial )" & vbCrLf
                    Strsql += "Select StrIdEmpleado, StrNombre, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrTipoId, StrIdentificacion, StrCiudadDoc, IntDv, Foto, StrDireccion, StrCiudadDir, StrTelefono1, StrTelefono2, StrTelefono3, StrFax, 
                         StrMail, StrBeeper, StrCelular, DatFecNac, StrCiudadNac, StrEstadoCivil, IntContratoActual, StrCategoria, IntRegimen, IntSalarioIntegral, StrTipoSalario, IntEstado, StrTipoSangre, BolSexo, StrConyugue, StrEscolaridad, IntHijos, 
                         IntVivienda, IntVehiculo, StrCargo, IntEmpresaE, StrSucursal, StrCCosto, StrSubCCosto, IntSubTipoCotizante, StrFondoPensiones, StrFondoCesantias, StrFondoSalud, StrCiudadLab, StrPuesto, StrASF, StrTarifaArp, 
                         StrCodTarEspAFP, InTUpcAdicional, StrBeneficiarioPacto, InTFormaPago, StrEntidadF, IntTipoCuenta, StrCuentaBancaria, StrCiudadBanco, StrCodigoBanco, IntPagaTransporte, IntPignoracion, IntHorasDia, IntValorHora, 
                         IntVacaciones, IntMarcado, IntTurno, IntProcRf, IntPorcentajeRfP2, IntAportePension, IntApoVolPension, IntMedPrepEdu, IntAporteAFC, IntEduViv, IntPersonasCargo, IntAporteSalud, IntPromedioRf, IntAuditaRf, IntDeclaraRenta, 
                         StrAnotaciones, StrTipoIdAnt, StrIdentificacionAnt, IntRiesgoAFP, IntExtranjeroNoCotizaPension, IntColombianoExterior, StrCondicionEspecial From " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
                    Strsql += " WHERE StrIdEmpleado  = StrIdEmpleado " & vbCrLf
                    Strsql += PStrcondicion2
                Case "TblEmpleadosContratos", "TblLiqDef", "TblConceptoEmpleado", "TblEmpleadoEvaluacion", "TblEmpleadoProfesion", "TblPrestamos", "TblSalarios", "TblVacaciones", "TblVacacionesDet", "TblEmpleadosContratos"
                    Strsql += " WHERE StrEmpleado = Strempleado " & vbCrLf
                    Strsql += PStrcondicion2
                Case "TblTiempoLaborado"
                    Strsql += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Case Else
                    Strsql += " WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += PStrcondicion2
            End Select


            Strsql += PStrcondicion
            Respuesta = Cl_Funciones.EjecutaInstruccion(Strsql, 0)
            If Respuesta <> "OK" Then
                If Respuesta.Contains("TblCalendarioNom") Then
                    Cl_FuncionesForms.MensajeCritico("No estan creados los periodos en la base de datos destino.")
                Else
                    Cl_FuncionesForms.MensajeCritico(Respuesta)
                End If

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Public Function GetCondicionTabla(PstrTabla As String) As String
        Dim PCondicion As String = ""
        Select Case PstrTabla
            Case "TblEmpleados"
                PCondicion = " And StrIdEmpleado not in (select stridempleado from   " & forma.CboBD.Text & ".DBO.[TblEmpleados] " & vbCrLf
                PCondicion += " Where StridEmpleado = StridEmpleado " & vbCrLf

            Case "TblEmpleadosContratos", "TblConceptoEmpleado", "TblEmpleadoEvaluacion", "TblEmpleadoProfesion", "TblVacaciones", "TblVacacionesDet", "TblEmpleadosContratos", "TblPrestamos", "TblSalarios", "TblLiqDef"
                PCondicion = " And StrEmpleado in (select stridempleado from   " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
                PCondicion += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                PCondicion += "  where TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


            Case "TblCesantiasAno", "TblCesantiasAnt", "TblDeducciones", "TblGestionDocumentos", "TblNetos", "TblLiquidacion", "TblNovedadesG", "TblNovedadesP", "TblPagosEmpleado", "TblPrimaSem", "TblTiempoLaborado", "TblSaldosNom"
                PCondicion = " And StrEmpleado in (select stridempleado from   " & Cl_VariablesGlobales.BaseDatosSql & ".DBO.[" & PstrTabla & "] " & vbCrLf
                PCondicion += "Inner join TblEmpleados on " & PstrTabla & ".StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                PCondicion += "  where " & PstrTabla & ".IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf & vbCrLf

        End Select
        Return PCondicion
    End Function
End Class
