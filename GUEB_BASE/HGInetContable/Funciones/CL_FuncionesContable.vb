Option Explicit On
'Imports FastReport
'Imports FastReport.Utils
Imports FworkHgi
Imports Microsoft.VisualBasic

''' <summary>
''' Funciones de Fast-Report
''' </summary>
''' <remarks></remarks>
Public Class CL_FuncionesContable
    Dim Vinconsistencias As Integer
    Dim VLogProceso As String = "C:\Log.txt"
    




    
    Public Sub Consolidar(Forma As Form, ByVal PintAno As Integer, ByVal PintPeriodo As Integer)
        Dim Strsql As String
        Dim PStrComprobante As String
        Dim PStrDescripcion As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        If Cl_FuncionesBD.GetEmpresaValidar(99) = False Then
            Cl_FuncionesForms.MensajeCritico("Debe Existir La empresa 99 Para Consolidar")
            Exit Sub
        End If

        If Cl_FuncionesBD.GetEstadoAplicacion(False, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo, 99) = 1 Then
            Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
            Exit Sub
        End If


        Cl_Funciones.IniciarBarrarProgreso(" ... Consolidando Empresas ...", True, False)



        Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
        Strsql += ",StrIdComprobante as Comprobante" & vbCrLf
        Strsql += ",StrDescripcion as Descripcion" & vbCrLf
        Strsql += "from TblComprobantes" & vbCrLf
        Strsql += "Where StrIdComprobante <> '0'" & vbCrLf
        Strsql += "And IntEmpresa <> 99" & vbCrLf


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            PStrComprobante = Lector.Rows(J)("Empresa") & Lector.Rows(J)("Comprobante")
            PStrDescripcion = Lector.Rows(J)("Descripcion")
            Strsql = " INSERT INTO TblComprobantes ( StrIdComprobante, StrDescripcion, IntEmpresa )" & vbCrLf
            Strsql += "Select '" & PStrComprobante & "' AS Expr1, '" & PStrDescripcion & "' AS Expr2, 99 AS Expr3" & vbCrLf

            Call Cl_Funciones.EjecutaInstruccion(Strsql, 0)


        Next J




        Strsql = "Delete  from tblcondocumentos " & vbCrLf
        Strsql += "WHERE TblConDocumentos.IntAno = " & PintAno & vbCrLf
        Strsql += "AND TblConDocumentos.IntPeriodo= " & PintPeriodo & vbCrLf
        Strsql += "AND TblConDocumentos.IntEmpresa= 99 " & vbCrLf
        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "select IntEmpresa as Empresa" & vbCrLf
        Strsql += ",StrComprobante as Comprobante" & vbCrLf
        Strsql += ",IntDocumento as Documento" & vbCrLf
        Strsql += ",Intano as Año" & vbCrLf
        Strsql += ",IntPeriodo as Periodo" & vbCrLf
        Strsql += "From TblConDocumentos" & vbCrLf
        Strsql += "Where cast(TblConDocumentos.INTeMPRESA as NvarChar) + '-' +   cast(TblConDocumentos.sTRcOMPROBANTE as nvarchar) + '-' +  cast(TblConDocumentos.IntDocumento as varchar)" & vbCrLf
        Strsql += "in ("
        Strsql += "Select cast(99 as varchar) + '-' + cast(TblConDocumentos.INTeMPRESA as NvarChar) +   cast(TblConDocumentos.sTRcOMPROBANTE as nvarchar) + '-' +  cast(TblConDocumentos.IntDocumento as varchar)" & vbCrLf
        Strsql += "From TblConDocumentos" & vbCrLf
        Strsql += "WHERE TblConDocumentos.IntEmpresa <> 99 " & vbCrLf
        Strsql += "And TblConDocumentos.IntAno = " & PintAno & vbCrLf
        Strsql += "AND TblConDocumentos.IntPeriodo= " & PintPeriodo & vbCrLf
        Strsql += "AND TblConDocumentos.StrComprobante <> '0')" & vbCrLf

        Dim Msg As String

        Msg = "Los Siguientes Registros no Pueden ingresase a la contabilidad" & vbCrLf
        Msg += "La Fecha esta por fuera del Periodo Actual" & vbCrLf
        Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
            Exit Sub
        End If



        Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )" & vbCrLf
        Strsql += "SELECT 99 AS Expr1, cast(TblConDocumentos.INTeMPRESA as NvarChar(3)) +   cast(TblConDocumentos.sTRcOMPROBANTE as nvarchar(6)) AS Expr2, TblConDocumentos.IntDocumento, TblConDocumentos.IntAno, TblConDocumentos.IntPeriodo, TblConDocumentos.DatFecha, TblConDocumentos.IntTipo" & vbCrLf

        Strsql += "From TblConDocumentos" & vbCrLf
        Strsql += "WHERE TblConDocumentos.IntEmpresa <> 99 " & vbCrLf
        Strsql += "And TblConDocumentos.IntAno = " & PintAno & vbCrLf
        Strsql += "AND TblConDocumentos.IntPeriodo= " & PintPeriodo & vbCrLf
        Strsql += "AND TblConDocumentos.StrComprobante <> '0'" & vbCrLf

        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA,StrCuentaNIIF, StrReferencia, StrTercero, StrSucursal, StrCCosto, StrSubCCosto, IntBase, StrDetalle, IntSaldoAnt, IntDebito, IntCredito,   StrActivo )" & vbCrLf
        Strsql += "SELECT 99 AS Expr1"
        Strsql += ",Cast(TblConDocumentos.INTeMPRESA as NvarChar(3)) +   cast(TblConDocumentos.sTRcOMPROBANTE as nvarchar(6)) AS Expr2"
        Strsql += ",TblConDocumentos.IntDocumento"
        Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA"
        Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF"
        Strsql += ",TblConDetalleDocumentos.StrReferencia"
        Strsql += ",TblConDetalleDocumentos.StrTercero"
        Strsql += ",TblConDetalleDocumentos.StrSucursal"
        Strsql += ",TblConDetalleDocumentos.StrCCosto"
        Strsql += ",TblConDetalleDocumentos.StrSubCCosto"
        Strsql += ",TblConDetalleDocumentos.IntBase"
        Strsql += ",TblConDetalleDocumentos.StrDetalle"
        Strsql += ",TblConDetalleDocumentos.IntSaldoAnt"
        Strsql += ",TblConDetalleDocumentos.IntDebito"
        Strsql += ",TblConDetalleDocumentos.IntCredito"
        'Strsql += ", TblConDetalleDocumentos.IntSaldo"
        'Strsql += ", TblConDetalleDocumentos.IntTipo"
        'Strsql += ",TblConDetalleDocumentos.StrActivo" & vbCrLf
        Strsql += ",'0'" & vbCrLf

        Strsql += "FROM TblConDocumentos "
        Strsql += "INNER JOIN TblConDetalleDocumentos ON TblConDocumentos.IntDocumento = TblConDetalleDocumentos.IntDocumento AND TblConDocumentos.StrComprobante = TblConDetalleDocumentos.StrComprobante AND TblConDocumentos.IntEmpresa = TblConDetalleDocumentos.IntEmpresa" & vbCrLf
        Strsql += "WHERE TblConDocumentos.IntEmpresa <> 99 " & vbCrLf
        Strsql += "And TblConDocumentos.StrComprobante <> '0' " & vbCrLf
        Strsql += "AND TblConDocumentos.IntAno=" & PintAno
        Strsql += "AND TblConDocumentos.IntPeriodo= " & PintPeriodo
        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Cl_Funciones.PararBarraProgreso()

    End Sub
    



    





End Class
