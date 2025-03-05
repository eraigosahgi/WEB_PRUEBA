Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array
Imports System.IO
Imports System.Threading
Imports HGIFe
Imports LibreriaGlobalHGInet

''' <summary>
''' Clase para pagos electrónicos
''' </summary>
''' <remarks></remarks>
Public Class Cl_PagosElectronicos
	Public Shared Forma1 As Form
	Dim FuncionesForms As Cl_FuncionesForms
	Public Shared Entidad As String = ""
	Public Shared Reporte As InformeDocumentosHgi
	Public Shared SubReporteAnexo As SubInformeCartera
	Public Shared SubReporteDetalleDoc As SubInformeDetalleDoc
	Public Shared GrupoDetalle As Boolean = False
	Public Shared Destino As Integer
	Public Shared SeparaDoc As Boolean
	Public Shared ImprimeAnexo As Boolean
	Public Shared IntTipoFormato As Integer
	Public Shared SolicitarImp As Boolean = False
	Public Shared trd As Thread
	Public Shared FormatoCargado As Boolean = False
	Public Shared IntFormato As Integer

	Public Structure DatosPlanoBancos
		Dim FechaElab As CampoPlano
		Dim HoraElab As CampoPlano
		Dim BancoOr As CampoPlano
		Dim TipoCuentaOr As CampoPlano
		Dim CuentaOr As CampoPlano

		Dim NombreEmpresa As CampoPlano
		Dim TipoIdEmpresa As CampoPlano
		Dim NitEmpresa As CampoPlano
		Dim DvEmpresa As CampoPlano
		Dim CodigoEmpresa As CampoPlano
		Dim Codigo1 As CampoPlano
		Dim Codigo2 As CampoPlano
		Dim Codigo3 As CampoPlano
		Dim Codigo4 As CampoPlano
		Dim ClaveEmpresa As CampoPlano
		Dim Transaccion As CampoPlano
		Dim TipoMvto As CampoPlano
		Dim Ciudad As CampoPlano
		Dim FechaApl As CampoPlano
		Dim HoraApl As CampoPlano
		Dim Fecha1 As CampoPlano
		Dim Fecha2 As CampoPlano
		Dim Fecha3 As CampoPlano
		Dim Hora1 As CampoPlano
		Dim Hora2 As CampoPlano
		Dim Hora3 As CampoPlano
		Dim Oficina As CampoPlano
		Dim Adquiriente As CampoPlano
		Dim IndMensajes As CampoPlano
		Dim Proposito As CampoPlano
		Dim Secuencia As CampoPlano
		Dim Registros As CampoPlano
		Dim Debitos As CampoPlano
		Dim Creditos As CampoPlano
		Dim TipoReg As CampoPlano
		Dim Tipo1 As CampoPlano
		Dim TipoIdBeneficiario As CampoPlano
		Dim NitBeneficiario As CampoPlano
		Dim NombreBeneficiario As CampoPlano
		Dim DireccionBeneficiario As CampoPlano
		Dim DireccionBeneficiario1 As CampoPlano
		Dim TipoCuentaBeneficiario As CampoPlano
		Dim CuentaBeneficiario As CampoPlano
		Dim CuentaBeneficiario1 As CampoPlano
		Dim BancoCuentaBeneficiario As CampoPlano
		Dim CiudadCuentaBeneficiario As CampoPlano
		Dim MailBeneficiario As CampoPlano
		Dim TelefonoBeneficiario As CampoPlano
		Dim FaxBeneficiario As CampoPlano
		Dim TopeDiario As CampoPlano
		Dim Valor As CampoPlano

		Dim Valor2 As CampoPlano
		Dim Valor3 As CampoPlano
		Dim Valor4 As CampoPlano
		Dim Valor5 As CampoPlano
		Dim Validacion As CampoPlano
		Dim FormaPago As CampoPlano
		Dim InicioInformacion As CampoPlano
		Dim Factura As CampoPlano
		Dim Concepto As CampoPlano
		Dim Observaciones As CampoPlano
		Dim Resultado As CampoPlano
		Dim Referencia As CampoPlano
		Dim Referencia2 As CampoPlano
		Dim IndicFaxCorreo As CampoPlano
		Dim Indicmensaje As CampoPlano
		Dim IndLugarPago As CampoPlano
		Dim Aplicacion As CampoPlano
		Dim Espacio1 As CampoPlano
		Dim Espacio2 As CampoPlano
		Dim Espacio3 As CampoPlano
		Dim Espacio4 As CampoPlano
		Dim Espacio5 As CampoPlano
		Dim Espacio6 As CampoPlano
		Dim Espacio7 As CampoPlano
		Dim Plazo As CampoPlano
		Dim ValidaId As CampoPlano
		Dim Documento As CampoPlano


		''' <summary>
		''' Constructor
		''' </summary>
		''' <param name="PBanco">Banco</param>
		''' <relation>Negocio</relation>
		''' <remarks></remarks>
		Public Sub New(ByVal PBanco As String)
			Select Case PBanco
				Case "AvVillas"
					TipoReg.Tamano = 2
					TipoMvto.Tamano = 6
					TipoCuentaOr.Tamano = 2
					CuentaOr.Tamano = 16
					CuentaOr.Relleno = "0"
					BancoCuentaBeneficiario.Tamano = 3
					BancoCuentaBeneficiario.Relleno = "0"
					TipoCuentaBeneficiario.Tamano = 2
					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Relleno = "0"
					Secuencia.Tamano = 9
					Secuencia.Relleno = "0"
					Secuencia.Alin = 1
					Valor.Tamano = 18
					Valor.Alin = 1


					Factura.Tamano = 16
					Factura.Relleno = "0"
					Referencia.Tamano = 16
					Referencia.Relleno = "0"
					Valor2.Tamano = 16
					Valor2.Alin = 1
					NombreBeneficiario.Tamano = 30
					NitBeneficiario.Tamano = 11
					NitBeneficiario.Relleno = "0"
					Espacio1.Tamano = 6
					Espacio1.Relleno = "0"
					Espacio2.Tamano = 2
					Espacio2.Relleno = "0"
					Espacio3.Tamano = 20
					Espacio3.Relleno = "0"
				Case "Bancafe"
					CuentaBeneficiario.Tamano = 3
					NitBeneficiario.Tamano = 15
					TipoIdBeneficiario.Tamano = 1
					TipoCuentaBeneficiario.Tamano = 17
					NombreBeneficiario.Tamano = 30
					Valor.Tamano = 15
					Valor.Alin = 1
					TipoMvto.Tamano = 3
					FechaApl.Tamano = 8
					Observaciones.Tamano = 50
					MailBeneficiario.Tamano = 40



				Case "BancolombiaSap"
					TipoReg.Tamano = 1
					NitBeneficiario.Tamano = 15
					NitBeneficiario.Alin = 1
					NombreBeneficiario.Tamano = 18
					BancoCuentaBeneficiario.Tamano = 9
					BancoCuentaBeneficiario.Alin = 1
					CuentaBeneficiario.Tamano = 17
					CuentaBeneficiario.Alin = 1
					IndLugarPago.Tamano = 1
					TipoCuentaBeneficiario.Tamano = 2
					Valor.Tamano = 10
					Valor.Alin = 1
					Concepto.Tamano = 9
					Referencia.Tamano = 12
					Espacio1.Tamano = 1
				Case "BancolombiaPab"
					TipoReg.Tamano = 1
					NitBeneficiario.Tamano = 15
					NitBeneficiario.Alin = 0
					NombreBeneficiario.Tamano = 30
					BancoCuentaBeneficiario.Tamano = 9
					BancoCuentaBeneficiario.Alin = 1
					CuentaBeneficiario.Tamano = 17
					CuentaBeneficiario.Alin = 0
					IndLugarPago.Tamano = 1
					TipoCuentaBeneficiario.Tamano = 2
					Valor.Tamano = 17
					Valor.Alin = 1
					Fecha1.Tamano = 8
					Referencia.Tamano = 21
					TipoIdBeneficiario.Tamano = 1
					Oficina.Tamano = 5
					FaxBeneficiario.Tamano = 15
					MailBeneficiario.Tamano = 80

					Espacio1.Tamano = 15
					Espacio2.Tamano = 27


				Case "BancolombiaMat"
					CuentaBeneficiario.Tamano = 17
					TipoCuentaBeneficiario.Tamano = 1
					NombreBeneficiario.Tamano = 50
					BancoCuentaBeneficiario.Tamano = 9
					NitBeneficiario.Tamano = 15
					TipoIdBeneficiario.Tamano = 1
					Espacio1.Tamano = 2
					Espacio2.Tamano = 1
					CiudadCuentaBeneficiario.Tamano = 30
					MailBeneficiario.Tamano = 80
					TelefonoBeneficiario.Tamano = 15
					FaxBeneficiario.Tamano = 15
					TopeDiario.Tamano = 17


				Case "BBVA"
					TipoIdBeneficiario.Tamano = 2
					TipoIdBeneficiario.Alin = 1
					NitBeneficiario.Tamano = 16
					NitBeneficiario.Alin = 1
					FormaPago.Tamano = 1
					FormaPago.Alin = 1
					BancoCuentaBeneficiario.Tamano = 4
					BancoCuentaBeneficiario.Alin = 1
					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Alin = 1
					TipoCuentaBeneficiario.Tamano = 2
					TipoCuentaBeneficiario.Alin = 1
					CuentaBeneficiario1.Tamano = 17
					CuentaBeneficiario1.Alin = 1

					Valor.Tamano = 15
					Valor.Alin = 1
					FechaApl.Tamano = 8
					Oficina.Tamano = 4
					Oficina.Alin = 1

					NombreBeneficiario.Tamano = 36
					DireccionBeneficiario.Tamano = 36
					DireccionBeneficiario1.Tamano = 36
					MailBeneficiario.Tamano = 48
					Concepto.Tamano = 40











				Case "Bogota"
					TipoReg.Tamano = 1
					TipoIdBeneficiario.Tamano = 1
					NitBeneficiario.Tamano = 11
					NitBeneficiario.Alin = 1
					NombreBeneficiario.Tamano = 40
					Espacio1.Tamano = 1
					Espacio1.Alin = 1
					TipoCuentaBeneficiario.Tamano = 1
					CuentaBeneficiario.Tamano = 17
					Valor.Tamano = 18 '  2 decimales incluidos
					Valor.Alin = 1
					FormaPago.Tamano = 1
					Espacio2.Tamano = 3
					Espacio2.Alin = 1
					BancoCuentaBeneficiario.Tamano = 3
					CiudadCuentaBeneficiario.Tamano = 4
					InicioInformacion.Tamano = 9
					Espacio3.Tamano = 1
					Concepto.Tamano = 70
					Espacio4.Tamano = 1
					Espacio4.Alin = 1
					Factura.Tamano = 10
					IndicFaxCorreo.Tamano = 1
					Espacio5.Tamano = 48
					Indicmensaje.Tamano = 1
					Espacio6.Tamano = 8


				Case "Colpatria"
					Secuencia.Tamano = 5
					Secuencia.Alin = 1
					TipoReg.Tamano = 2
					TipoReg.Alin = 1
					CuentaBeneficiario.Tamano = 12
					CuentaBeneficiario.Alin = 1
					NitBeneficiario.Tamano = 11
					NitBeneficiario.Alin = 1
					NombreBeneficiario.Tamano = 40
					Transaccion.Tamano = 3
					Transaccion.Alin = 1
					TipoMvto.Tamano = 2
					Valor.Tamano = 15
					Valor.Alin = 1
					Factura.Tamano = 10
					Referencia.Tamano = 6
					Referencia.Alin = 1
					Valor2.Tamano = 15
					Valor2.Alin = 1
					Valor3.Tamano = 15
					Valor3.Alin = 1

					Fecha1.Tamano = 8

					Referencia2.Tamano = 10
					Referencia2.Alin = 1


					Valor4.Tamano = 15
					Valor4.Alin = 1

					BancoCuentaBeneficiario.Tamano = 8
					BancoCuentaBeneficiario.Alin = 1
					CuentaBeneficiario1.Tamano = 17
					CuentaBeneficiario1.Alin = 1
					TipoCuentaBeneficiario.Tamano = 1
					TipoIdBeneficiario.Tamano = 1
					Espacio1.Tamano = 4
					Concepto.Tamano = 80





				Case "CajaSocial"
					TipoReg.Tamano = 1
					TipoCuentaBeneficiario.Tamano = 2
					Valor.Tamano = 12
					Valor.Alin = 1
					CuentaBeneficiario.Tamano = 17
					BancoCuentaBeneficiario.Tamano = 9
					NitBeneficiario.Tamano = 15
					NombreBeneficiario.Tamano = 22
					Validacion.Tamano = 2
					Espacio1.Tamano = 13
					Concepto.Tamano = 10
					Referencia.Tamano = 30
					Espacio2.Tamano = 27



				Case "Davivienda"
					TipoReg.Tamano = 2
					NitBeneficiario.Tamano = 16
					NitBeneficiario.Alin = 1
					Referencia.Tamano = 16
					Referencia.Alin = 1
					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Alin = 1
					TipoCuentaBeneficiario.Tamano = 2
					BancoCuentaBeneficiario.Tamano = 6
					BancoCuentaBeneficiario.Relleno = 0
					BancoCuentaBeneficiario.Alin = 1
					Valor.Tamano = 18
					Valor.Alin = 1
					TipoMvto.Tamano = 6
					TipoMvto.Alin = 1
					TipoIdBeneficiario.Tamano = 2
					Validacion.Tamano = 1
					Validacion.Alin = 1
					Resultado.Tamano = 4
					Resultado.Alin = 1
					Observaciones.Tamano = 40
					Observaciones.Alin = 1

					Valor2.Tamano = 18
					Valor2.Alin = 1
					FechaApl.Tamano = 8
					FechaApl.Alin = 1
					Oficina.Tamano = 4
					Oficina.Alin = 1
					Concepto.Tamano = 4
					Concepto.Alin = 1
					Espacio1.Tamano = 7
					Espacio1.Alin = 1
				Case "DaviviendaAnt"
					TipoReg.Tamano = 2
					NitBeneficiario.Tamano = 16
					NitBeneficiario.Alin = 1
					Referencia.Tamano = 16
					Referencia.Alin = 1
					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Alin = 1
					TipoCuentaBeneficiario.Tamano = 2
					BancoCuentaBeneficiario.Tamano = 6
					BancoCuentaBeneficiario.Relleno = 0
					Valor.Tamano = 18
					Valor.Alin = 1
					TipoMvto.Tamano = 6
					TipoMvto.Alin = 1
					TipoIdBeneficiario.Tamano = 2
					Validacion.Tamano = 1
					Validacion.Alin = 1
					Resultado.Tamano = 4
					Resultado.Alin = 1
					Observaciones.Tamano = 40

					Valor2.Tamano = 18
					Valor2.Alin = 1
					FechaApl.Tamano = 8
					FechaApl.Alin = 1
					Oficina.Tamano = 4
					Oficina.Alin = 1
					Concepto.Tamano = 4
					Concepto.Alin = 1
					Espacio1.Tamano = 7
				Case "Sudameris"
					Espacio1.Tamano = 6
					CuentaOr.Tamano = 16
					TipoCuentaOr.Tamano = 2
					BancoCuentaBeneficiario.Tamano = 6
					TipoCuentaBeneficiario.Tamano = 2
					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Alin = 2
					NitBeneficiario.Tamano = 12
					NombreBeneficiario.Tamano = 22
					Concepto.Tamano = 80
					Valor.Tamano = 15
					Valor.Alin = 1
					MailBeneficiario.Tamano = 60

				Case "Occidente"
					TipoReg.Tamano = 1
					Secuencia.Tamano = 4
					Secuencia.Alin = 1
					CuentaOr.Tamano = 16
					CuentaOr.Alin = 1
					NombreBeneficiario.Tamano = 30
					NitBeneficiario.Tamano = 11
					NitBeneficiario.Alin = 1
					BancoCuentaBeneficiario.Tamano = 4
					BancoCuentaBeneficiario.Alin = 1
					FechaApl.Tamano = 8
					FormaPago.Tamano = 1
					Valor.Tamano = 15
					Valor.Alin = 1

					CuentaBeneficiario.Tamano = 16
					CuentaBeneficiario.Alin = 0
					TipoCuentaBeneficiario.Tamano = 1
					Concepto.Tamano = 80

					'[750088] Cuando se genera desde el administrativo se asigna el espacio en el archivo plano para el documento que se esta pagando.
					If Origen = 1 Then
						Concepto.Tamano = 56
						Factura.Tamano = 24
						Documento.Tamano = 12
						Documento.Alin = 2
						Documento.Relleno = ""
					Else
						Factura.Tamano = 12
						Factura.Alin = 2
						Factura.Relleno = ""
					End If


				Case "Pichincha"
					Secuencia.Tamano = 5
					Secuencia.Alin = 1
					Espacio1.Tamano = 1
					TipoIdBeneficiario.Tamano = 3
					NitBeneficiario.Tamano = 10
					NombreBeneficiario.Tamano = 50
					MailBeneficiario.Tamano = 80
					BancoCuentaBeneficiario.Tamano = 2
					TipoCuentaBeneficiario.Tamano = 1
					CuentaBeneficiario.Tamano = 12
					Valor.Tamano = 16
					Concepto.Tamano = 80

				Case "EBogota"
					TipoReg.Tamano = 1
					FechaElab.Tamano = 8
					Espacio1.Tamano = 24
					Espacio1.Alin = 1
					TipoCuentaOr.Tamano = 1
					Espacio2.Tamano = 8
					Espacio2.Alin = 1
					CuentaOr.Tamano = 9
					NombreEmpresa.Tamano = 40
					NitEmpresa.Tamano = 10
					NitEmpresa.Alin = 1
					DvEmpresa.Tamano = 1
					TipoMvto.Tamano = 3
					Ciudad.Tamano = 4
					FechaApl.Tamano = 8
					Oficina.Tamano = 3
					TipoIdEmpresa.Tamano = 1
					Espacio3.Tamano = 48
					IndMensajes.Tamano = 1
					Espacio4.Tamano = 80
				Case "EOccidente"
					TipoReg.Tamano = 1
					TipoReg.Alin = 1
					Secuencia.Tamano = 4
					Secuencia.Alin = 1
					FechaApl.Tamano = 8
					Registros.Tamano = 4
					Registros.Alin = 1
					Valor.Tamano = 18
					Valor.Alin = 1
					CuentaOr.Tamano = 16
					CuentaOr.Alin = 1
					Espacio1.Tamano = 6
					Espacio1.Alin = 1
					Espacio2.Tamano = 142
					Espacio2.Alin = 1

				Case "EPichincha"
					Registros.Tamano = 4
					Registros.Alin = 1
					Espacio1.Tamano = 1
					Valor.Tamano = 18
					Valor.Alin = 1

				Case "EAvVillas"
					TipoReg.Tamano = 2
					FechaElab.Tamano = 8
					HoraElab.Tamano = 6
					Oficina.Tamano = 3
					Adquiriente.Tamano = 2
					Espacio1.Tamano = 50
					Espacio2.Tamano = 120
				Case "EDavivienda"
					TipoReg.Tamano = 2
					NitEmpresa.Tamano = 16
					NitEmpresa.Alin = 1
					Codigo1.Tamano = 4
					Codigo2.Tamano = 4
					CuentaOr.Tamano = 16
					CuentaOr.Alin = 1
					TipoCuentaOr.Tamano = 2
					BancoOr.Tamano = 6
					Valor.Tamano = 18
					Valor.Alin = 1
					Registros.Tamano = 6
					Registros.Alin = 1
					FechaElab.Tamano = 8
					FechaElab.Alin = 1
					HoraElab.Tamano = 6
					HoraElab.Alin = 1
					Codigo3.Tamano = 4
					Codigo3.Alin = 1
					Codigo4.Tamano = 4
					Codigo4.Alin = 1
					Fecha1.Tamano = 8
					Fecha1.Alin = 1
					Hora1.Tamano = 6
					Hora1.Alin = 1
					Tipo1.Tamano = 2
					Tipo1.Alin = 1
					TipoIdEmpresa.Tamano = 2
					CodigoEmpresa.Tamano = 12
					CodigoEmpresa.Alin = 1
					Oficina.Tamano = 4
					Oficina.Alin = 1
					Espacio1.Tamano = 40
					Espacio1.Alin = 1





				Case "EColpatria"
					Secuencia.Tamano = 5
					Secuencia.Alin = 1
					TipoReg.Tamano = 2
					FechaElab.Tamano = 8
					NitEmpresa.Tamano = 11
					NitEmpresa.Alin = 1
					ClaveEmpresa.Tamano = 10
					Registros.Tamano = 6
					Registros.Alin = 1
					Oficina.Tamano = 4
					Oficina.Alin = 1
					CuentaOr.Tamano = 12
					CuentaOr.Alin = 1
					Espacio1.Tamano = 142



				Case "EBancolombiaSap"
					TipoReg.Tamano = 1
					NitEmpresa.Tamano = 10
					NitEmpresa.Alin = 1
					NombreEmpresa.Tamano = 16
					TipoMvto.Tamano = 3
					Proposito.Tamano = 10
					FechaElab.Tamano = 6
					Secuencia.Tamano = 1
					FechaApl.Tamano = 6
					Registros.Tamano = 6
					Registros.Alin = 1
					Debitos.Tamano = 12
					Debitos.Alin = 1
					Creditos.Tamano = 12
					Creditos.Alin = 1
					CuentaOr.Tamano = 11
					TipoCuentaOr.Tamano = 1
				Case "EBancolombiaPab"
					TipoReg.Tamano = 1
					NitEmpresa.Tamano = 15
					NitEmpresa.Alin = 1
					Aplicacion.Tamano = 1
					Espacio1.Tamano = 15
					TipoMvto.Tamano = 3
					Proposito.Tamano = 10
					FechaElab.Tamano = 8
					Secuencia.Tamano = 2
					FechaApl.Tamano = 8
					Registros.Tamano = 6
					Registros.Alin = 1
					Debitos.Tamano = 17
					Debitos.Alin = 1
					Creditos.Tamano = 17
					Creditos.Alin = 1
					CuentaOr.Tamano = 11
					TipoCuentaOr.Tamano = 1
					Espacio2.Tamano = 149
				Case "Santander"
					NitBeneficiario.Tamano = 15
					NombreBeneficiario.Tamano = 22
					CuentaBeneficiario.Tamano = 17
					Valor.Tamano = 15
					Valor.Alin = 1
					Referencia.Tamano = 80
					TipoIdBeneficiario.Tamano = 2
					TipoCuentaBeneficiario.Tamano = 1
					BancoCuentaBeneficiario.Tamano = 4
					CiudadCuentaBeneficiario.Tamano = 4
					Espacio1.Tamano = 1

				Case "TAvVillas"
					TipoReg.Tamano = 2
					Registros.Tamano = 9
					Registros.Alin = 1
					Valor.Tamano = 20
					Valor.Alin = 1

				Case "TColpatria"
					Secuencia.Tamano = 5
					Secuencia.Alin = 1
					TipoReg.Tamano = 2

					Registros.Tamano = 6
					Registros.Alin = 1
					Espacio1.Tamano = 187
				Case "TOccidente"
					TipoReg.Tamano = 1
					Secuencia.Tamano = 4
					Secuencia.Alin = 1

					Registros.Tamano = 4
					Registros.Alin = 1
					Valor.Tamano = 18
					Valor.Alin = 1

					Espacio1.Tamano = 172
					Espacio1.Alin = 1
				Case "CorpBanca"
					NitBeneficiario.Tamano = 15
					NitBeneficiario.Alin = 1
					NitBeneficiario.Relleno = 0
					NombreBeneficiario.Tamano = 22
					NombreBeneficiario.Relleno = ""
					CuentaBeneficiario.Tamano = 17
					CuentaBeneficiario.Relleno = ""
					Valor.Tamano = 13
					Valor.Alin = 1
					Valor.Relleno = 0
					Valor2.Tamano = 2
					Valor2.Relleno = 0
					Observaciones.Tamano = 80
					Observaciones.Relleno = ""
					TipoIdBeneficiario.Tamano = 2
					TipoIdBeneficiario.Relleno = 0
					TipoCuentaBeneficiario.Tamano = 1
					BancoCuentaBeneficiario.Tamano = 4
					BancoCuentaBeneficiario.Alin = 1
					BancoCuentaBeneficiario.Relleno = 0
					Plazo.Tamano = 4
					Plazo.Alin = 1
					Plazo.Relleno = 0
					ValidaId.Tamano = 1



			End Select
		End Sub

	End Structure






	Dim comando As New Cl_EjecutarSQL
	Dim LECTOR As BindingSource
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL
	Dim DatFecha As Date
	Dim StrTexto As String
	Dim IntDocumento As String
	Dim IntValor As Double
	Dim StrDetalle As String
	Public Shared IntConsecutivo As Integer = 0
	Dim IntTipo As Integer = 0

	Dim PosFecha As Byte = 0
	Dim PosDocumento As Byte = 0
	Dim PosValor As Byte = 0
	Dim PosDetalle As Byte = 0
	Dim PosTipo As Byte = 0
	Dim PosCD As Byte = 0
	Dim Campo As String = ""
	Shared Origen As Byte

	''' <summary>
	''' !!! Genera archivo plano banco
	''' </summary>
	''' <param name="Forma">Forma</param>
	''' <param name="POrigen">Origen</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PbolMatricula">True o False</param>
	''' <param name="PEditar">True o False</param>
	''' <param name="PArchivo">Archivo</param>
	''' <param name="PFechaElab">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_FuncionesArchivos
	'''    Cl_FuncionesBD
	'''    EncabezadoOccidente
	'''    Cl_PagosElectronicos
	'''    EncabezadoColpatria
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Function GeneraPlano(ByVal Banco As String, ByVal POrigen As Byte, ByVal PBanco As String, ByVal PbolMatricula As Boolean, ByVal PEditar As Boolean, ByVal PArchivo As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
        Dim PBytFormato As Byte
        Dim VPlano As StreamWriter = Nothing

        Origen = POrigen
        Try
            GeneraPlano = False

            Entidad = Cl_FuncionesBD.GetBancoCampoString(Banco, "StrEntidad", obj_variables_globales)
            'Cl_Funciones.IniciarBarrarProgreso("Generando Archivo Plano", True, False)
            Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
            Cl_Versiones.EstablecerConfiguracionRegional()
            VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.UTF8)
            'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text)

            PBytFormato = Cl_FuncionesBD.GetBancoCampoByte(PBanco, "intConsElectronica", obj_variables_globales)
            IntConsecutivo = 0
            Select Case PBytFormato
                Case 0
                    'Occidente
                    EncabezadoOccidente(PBanco, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 1
                    If Not PbolMatricula Then
                        Call Cl_PagosElectronicos.EncabezadoBancolombiaPab(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                    End If
                Case 2
                    'Bogota
                    Call Cl_PagosElectronicos.EncabezadoBogota(PBanco, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 3
                    'Caja Social
                    Call Cl_PagosElectronicos.DetallePlano(False, PBanco, PFechaElab, PFechaApl, PBytFormato, PbolMatricula, VPlano, obj_variables_globales)
                Case 4
                    If Not PbolMatricula Then
                        Call Cl_PagosElectronicos.EncabezadoBancolombiaSap(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                    End If

                Case 5
                Case 6
                    'Davivienda
                    Call Cl_PagosElectronicos.EncabezadoDavivienda(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 7
                Case 8
                    'Av Villas
                    Call Cl_PagosElectronicos.EncabezadoAvVillas(PBanco, PFechaElab, PFechaApl, VPlano, obj_variables_globales)

                Case 9
                    'Colpatria
                    EncabezadoColpatria(PBanco, PFechaElab, PFechaApl, VPlano, POrigen, obj_variables_globales)
                Case 10

                Case 11
                Case 12
                    'Banco pichincha
                Case 13
                    EncabezadoPichincha(PBanco, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case Else
                    Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco", obj_variables_globales)
            End Select
            Call Cl_PagosElectronicos.DetallePlano(False, PBanco, PFechaElab, PFechaApl, PBytFormato, PbolMatricula, VPlano, obj_variables_globales)

            Select Case PBytFormato
                Case 0
                    Call Cl_PagosElectronicos.TotalesOccidente(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 1
                Case 2

                Case 3

                Case 4

                Case 5
                Case 6
                Case 7
                Case 8
                    Call Cl_PagosElectronicos.TotalesAvVillas(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 9
                    Call Cl_PagosElectronicos.TotalesColpatria(PBanco, POrigen, PFechaElab, PFechaApl, VPlano, obj_variables_globales)
                Case 10
                Case 11
                Case 12
                Case 13
                Case Else
                    Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
            End Select

            'Close #1

            'If ChkMail.Value = 1 Then
            'CerrarMail()
            'End If
            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
            If PEditar Then
                Shell("notepad " & PArchivo, vbMaximizedFocus)
            End If
            GeneraPlano = True
        Catch ex As Exception
            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
			Throw ex
		End Try
	End Function
	''' <summary>
	''' !!! Envía mails
	''' </summary>
	''' <param name="POrigen">Origen</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PbolMatricula">True o False</param>
	''' <param name="PEditar">True o False</param>
	''' <param name="PArchivo">Archivo</param>
	''' <param name="PFechaElab">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub EnvioMails(ByVal POrigen As Byte, ByVal PBanco As String, ByVal PbolMatricula As Boolean, ByVal PEditar As Boolean, ByVal PArchivo As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByRef Envio As Integer = 0)
		Dim PBytFormato As Byte
		Try
			Origen = POrigen
			Dim VPlano As StreamWriter = Nothing
			'Cl_Funciones.IniciarBarrarProgreso("Enviando Correos Electrónicos", True, False)


			Call Cl_PagosElectronicos.DetallePlano(True, PBanco, PFechaElab, PFechaApl, PBytFormato, PbolMatricula, VPlano, obj_variables_globales, Envio)

			'Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
			'Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			'Cl_Funciones.PararBarraProgreso()
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub

	''' <summary>
	''' !!! Detalle consignación
	''' </summary>
	''' <param name="POrigen">Origen</param>
	''' <param name="PstrBanco">Banco</param>
	''' <param name="PEntidad">Entidad</param>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PCCosto">Centro de costo</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PintForPago">Pago</param>
	''' <param name="PDatFechaI">Fecha inicial</param>
	''' <param name="PDatFechaF">Fecha final</param>
	''' <param name="PintDoci">Documento inicial</param>
	''' <param name="PintDocf">Documento final</param>
	''' <param name="PVacaciones">Vacaciones</param>
	''' <param name="PRetirados">Retirados</param>
	''' <param name="PParametro1">Parametro 1 de pagos</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	'''    Cl_VariablesGlobales
	'''    ActualizaConsignacion
	''' </see></remarks>
	Public Shared Sub DetalleConsignacion(ByVal POrigen As Byte, ByVal PstrBanco As String, ByVal PEntidad As HgiComboTabla, ByVal PTercero As HgiComboTabla, ByVal PSucursal As HgiComboTabla, ByVal PCCosto As HgiComboTabla, ByVal PSubCCosto As HgiComboTabla, ByVal PTransaccion As String, ByVal PintForPago As Byte, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal PintDoci As Long, ByVal PintDocf As Long, ByVal PGeneral As Byte, ByVal PVacaciones As Byte, ByVal PRetirados As Byte, ByVal PStrNomina As String, ByVal PParametro1 As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String = ""
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim LECTOR As New DataTable
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			Usuario = obj_variables_globales.Usuario.Usuario
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Try

			'Dim PStrTransaccion As String
			'Dim PintRecibo As Long
			Strsql = "DELETE  from TblConsignacion" & vbCrLf
			Strsql += "where IntEmpresa = " & EmpresaActual
			Strsql += " AND IntOrigen = " & POrigen & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			Select Case POrigen

				Case 1
					Strsql = "Insert into TblConsignacion(StrUsuario,StrTercero,StrNombre,StrEntidad,IntTipoCuenta,StrCuenta,IntValor,StrDocumento,StrObservaciones,StrTransaccion,IntDocumento, IntEmpresa, IntOrigen) " & vbCrLf
					Strsql += "Select '" & Usuario & "'" & vbCrLf
					'Strsql += ", Row_number() Over (partition by  TblDocPagos.IntEmpresa order by TblDocPagos.IntEmpresa) AS NroReg"
					Strsql += ", TblTerceros.StrIdTercero" & vbCrLf
					Strsql += ", Left(TblTerceros.StrNombre,50)" & vbCrLf
					Strsql += ", TblTerceros.StrEntidad as Entidad" & vbCrLf
					'Strsql += ", TblEntidades.StrDescripcion"
					Strsql += ", TblTerceros.IntTipoCuenta" & vbCrLf
					Strsql += ", TblTerceros.StrCuenta" & vbCrLf

					Strsql += ", TblForPagos.IntValor as Valor" & vbCrLf
					Strsql += ", '' as Documento" & vbCrLf
					'Strsql += ", TblForPagos.StrDocumento as Documento"
					Strsql += ", Case when TblDocPagos.StrObservaciones='' then 'Pago Proveedores' else TblDocPagos.StrObservaciones end as StrObservaciones" & vbCrLf
					Strsql += ",TblForPagos.IntTipoRecibo as TipoRecibo" & vbCrLf
					Strsql += ",TblForPagos.IntRecibo as Recibo" & vbCrLf
					Strsql += "," & EmpresaActual & vbCrLf
					Strsql += "," & POrigen & vbCrLf
					'Strsql += " FROM TblTransacciones INNER JOIN (TblTerceros INNER JOIN (TblDocPagos INNER JOIN TblForPagos ON (TblDocPagos.IntRecibo = TblForPagos.IntRecibo) AND (TblDocPagos.IntTipoRecibo = TblForPagos.IntTipoRecibo) AND (TblDocPagos.IntEmpresa = TblForPagos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero) ON (TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo) AND (TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa)"
					Strsql += " FROM TblDocPagos " & vbCrLf
					Strsql += " INNER JOIN TblForPagos ON TblDocPagos.IntEmpresa = TblForPagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblForPagos.IntTipoRecibo and TblDocPagos.IntRecibo = TblForPagos.IntRecibo " & vbCrLf
					Strsql += " INNER JOIN TblTerceros ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero" & vbCrLf
					Strsql += " INNER JOIN TblFormasdePago ON TblForPagos.IntForPago = TblFormasdePago.IntIdFormaPago " & vbCrLf
					') ON (TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo) AND (TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa)"
					'Strsql += " INNER JOIN TblEntidades  ON TblTerceros.StrEntidad = TblEntidades.StrIdEntidad"


					Strsql += " WHERE TblDocPagos.DatFecha >='" & PDatFechaI & "'" & vbCrLf
					Strsql += " And TblDocPagos.DatFecha <='" & PDatFechaF & "'" & vbCrLf

					If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntGestionPagos", obj_variables_globales) Then
						Strsql += " AND TblDocPagos.IntGestion = 1" & vbCrLf
					End If

					Strsql += " AND TblForPagos.IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql += " AND TblForPagos.IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
					Strsql += " AND TblForPagos.Intrecibo >= " & PintDoci & vbCrLf
					Strsql += " AND TblForPagos.Intrecibo <= " & PintDocf & vbCrLf
					Strsql += " AND TblForPagos.StrBanco = '" & PstrBanco & "'" & vbCrLf
					Strsql += " AND TblFormasdePago.IntFpGrupo=3 " & vbCrLf
					Strsql += Cl_FuncionesBD.GetCondCombo(PTercero, "TblDocPagos.StrTercero", obj_variables_globales) & vbCrLf
					Strsql += Cl_FuncionesBD.GetCondCombo(PEntidad, "TblTerceros.StrEntidad", obj_variables_globales) & vbCrLf
					Strsql += Cl_FuncionesBD.GetCondCombo(PParametro1, "TblDocPagos.StrParametroDoc", obj_variables_globales) & vbCrLf
					'Strsql += " ORDER BY TBLTERCEROS.STRIDTERCERO"
				Case 2
					'If PstrTipo <> "2" Then
					'StrCondicion = StrCondicion & " And TblEmpleados.IntVacaciones = '" & PstrTipo & "'"
					'End If





					Strsql = "Insert into TblConsignacion(StrUsuario,StrTercero,StrNombre,StrEntidad,IntTipoCuenta,StrCuenta,IntValor,StrDocumento,StrObservaciones, IntEmpresa, IntOrigen) " & vbCrLf
					Strsql += "Select '" & Usuario & "'" & vbCrLf
					'Strsql += ", Row_number() Over (partition by  TblNetos.IntAno order by TblNetos.IntAno) AS NroReg"
					'If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt") = 1 Then
					'Strsql += ",TblEmpleados.StrIdentificacion" & vbCrLf
					'Else
					'Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
					'End If

					Strsql += ",  TblEmpleados.StrIdEmpleado " & vbCrLf



					'Strsql += ",TblEmpleados.StrNombre" & vbCrLf
					Strsql += ", Left(TblEmpleados.StrNombre,50)" & vbCrLf

					Strsql += ",TblEmpleados.StrEntidadF " & vbCrLf
					'Strsql += ", TblEntidades.StrDescripcion"
					Strsql += ",TblEmpleados.IntTipoCuenta" & vbCrLf
					Strsql += ",TblEmpleados.StrCuentaBancaria" & vbCrLf
					Strsql += ",TblNetos.IntValorNetos as Valor" & vbCrLf
					Strsql += ",TblNetos.IntPeriodo as Documento" & vbCrLf
					Strsql += ",'Pago Nomina' AS Observaciones" & vbCrLf
					Strsql += "," & EmpresaActual & vbCrLf
					Strsql += "," & POrigen & vbCrLf
					Strsql += "FROM TblEmpleados " & vbCrLf
					Strsql += "INNER JOIN TblNetos ON TblEmpleados.StrIdEmpleado = TblNetos.StrEmpleado" & vbCrLf
					Strsql += "INNER Join TblFormasdePago ON TblNetos.IntFormaPago = TblFormasdePago.IntIdFormaPago " & vbCrLf

					'Strsql += " FROM TblEntidades INNER JOIN (TblEmpleados INNER JOIN TblNetos On TblEmpleados.StrIdEmpleado = TblNetos.StrEmpleado) On TblEntidades.StrIdEntidad = TblNetos.StrEntidadF"
					Strsql += "WHERE TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
					Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
					Strsql += "And TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
					Strsql += " AND TblFormasdePago.IntFpGrupo=3" & vbCrLf

					Strsql += "And (TblEmpleados.intEstado = 9" & vbCrLf
					If PGeneral Then
						Strsql += "Or (TblEmpleados.IntVacaciones = 0" & vbCrLf
						Strsql += "And TblEmpleados.intEstado = 1)" & vbCrLf
					End If
					If PVacaciones Then
						'StrCondicion += "Or TblEmpleados.IntVacaciones = 1" & vbCrLf
						Strsql += "Or (TblEmpleados.IntVacaciones = 1" & vbCrLf
						Strsql += "And TblEmpleados.intEstado = 1)" & vbCrLf
					End If


					If PRetirados Then
						Strsql += "Or TblEmpleados.intEstado = 0" & vbCrLf
					End If
					Strsql += ")"

					Select Case PStrNomina
						Case "Nomina"
							Strsql += " And TblNetos.Intnomina = 1" & vbCrLf
						Case "Vacaciones"
							Strsql += " And TblNetos.Intnomina = 0" & vbCrLf
					End Select

					'Strsql += "And (TblEmpleados.intEstado = 1" & vbCrLf
					'Strsql += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
					'If PVacaciones Then
					'    Strsql += "Or TblEmpleados.IntVacaciones = 1" & vbCrLf
					'End If


					'If PRetirados Then
					'    Strsql += "Or TblEmpleados.intEstado = 0" & vbCrLf
					'End If
					'Strsql += ")"

					Strsql = Strsql & Cl_FuncionesBD.GetCondCombo(PTercero, "TblNetos.StrEmpleado", obj_variables_globales) & vbCrLf
					Strsql = Strsql & Cl_FuncionesBD.GetCondCombo(PEntidad, "TblNetos.StrEntidadF", obj_variables_globales) & vbCrLf
					Strsql = Strsql & Cl_FuncionesBD.GetCondCombo(PSucursal, "TblEmpleados.StrSucursal", obj_variables_globales) & vbCrLf
					Strsql = Strsql & Cl_FuncionesBD.GetCondCombo(PCCosto, "TblEmpleados.StrCCosto", obj_variables_globales) & vbCrLf
					Strsql = Strsql & Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales) & vbCrLf
					'Strsql = Strsql & StrCondicion
					Strsql += " ORDER BY TblEmpleados.StrIdentificacion" & vbCrLf
			End Select

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			Select Case POrigen
				Case 1
					ActualizaConsignacion(POrigen, obj_variables_globales)
			End Select

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	''' <summary>
	''' !!! Referencias: DetalleConsignacion(que no es usado). Actualiza consignación
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Private Shared Sub ActualizaConsignacion(ByVal POrigen As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Transaccion As String
		Dim Documento As Long
		Dim Documentos As String
		Dim Strsql As String = ""
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		Dim LECTOR As New DataTable
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Try
			Strsql = "Select IntId As Id"
			Strsql += ", StrTransaccion As Transaccion"
			Strsql += ", IntDocumento As Documento"
			Strsql += ", StrDocumento As Documentos"
			Strsql += " FROM TblConsignacion "
			Strsql += "where IntEmpresa = " & EmpresaActual
			Strsql += " AND IntOrigen = " & POrigen & vbCrLf

			'cmd = New Cl_EjecutarSQL(1)
			If Not IsNothing(obj_variables_globales) Then
				cmd.CerrarConexionSQL()
				cmd = New Cl_EjecutarSQL(obj_variables_globales)
			End If
			LECTOR = New DataTable
			LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

			Dim J As Integer
			J = 0
			For J = 0 To LECTOR.Rows.Count - 1
				Transaccion = LECTOR.Rows(J)("Transaccion")
				Documento = LECTOR.Rows(J)("Documento")
				Documentos = Cl_FuncionesBD.GetDetallePagoDocumentosRef(Transaccion, Documento, obj_variables_globales)
				LECTOR.Rows(J)("Documentos") = Left(Documentos, 900)
				cmd.ActualizarDatosDataSet2("TB1", True)

			Next J
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!! Referencias: GeneraPlano(que no es usado) y EnvioMails(que no es usado). Detalle plano
	''' </summary>
	''' <param name="PGeneraMail">True o False</param>
	''' <param name="PstrBanco">Banco</param>
	''' <param name="PFechaElab">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PBytFormato">Formato</param>
	''' <param name="PbolMatricula">True o False</param>
	''' <param name="PPlano">plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    ValidarConsignacion
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	'''    Consignacion
	'''    mail
	''' </see></remarks>
	Public Shared Sub DetallePlano(ByVal PGeneraMail As Boolean, ByVal PstrBanco As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, ByVal PBytFormato As Byte, ByVal PbolMatricula As Boolean, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByRef Envio As Integer = 0)
		Dim Transaccion As String
		Dim Documento As Long
		Dim EntidadF As String
		Dim TipoCuenta As Byte
		Dim Cuenta As String
		Dim Tercero As String
		Dim TipoIdentificacion As String
		Dim Identificacion As String
		Dim Dv As String
		Dim Nombre As String
		Dim StrFax As String
		Dim StrMail As String
		Dim StrDireccion As String
		Dim Valor As Double
		Dim Referencia As String
		Dim Concepto As String
		Dim CamposMail As New Cl_VariablesGlobales.CamposMail
		Dim Strsql As String = ""
		Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
		Dim LECTOR As New DataTable
		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
		Dim EPSSL As Byte
		Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer
		Dim CiudadBanco As String = String.Empty
		Dim CodigoOficinaTercero As String = String.Empty
		Dim RutaExp As String = ""

		If ValidarConsignacion(obj_variables_globales) = False Then
			Try
				'Cierra el archivo si tiene empleados sin numero de cuenta.
				'PPlano.Close()
			Catch ex As Exception

			End Try
			Exit Sub
		End If

		If PGeneraMail Then
			Cl_FuncionesBD.ValidaEmailConsignacion(Origen, obj_variables_globales)
		End If

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If


		Try

			Strsql = "Select TblConsignacion.IntId As Id" & vbCrLf
			Strsql += ",TblConsignacion.StrTercero As Codigo" & vbCrLf
			Strsql += ", TblConsignacion.StrNombre As Nombre " & vbCrLf

			'Strsql += ", T.IntIdentificacion As Nit"

			Select Case Origen
				Case 1
					Strsql += ", T.StrTipoId As TipoNit" & vbCrLf
					Strsql += ",TblConsignacion.StrTercero As Nit" & vbCrLf
				Case 2
					If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt", obj_variables_globales) = 1 Then
						Strsql += ", T.StrTipoId As TipoNit" & vbCrLf
						Strsql += ",T.StrIdentificacion As Nit" & vbCrLf
					Else
						Strsql += ", CASE when T.IntIndentificacionAlterna =1 then T.StrTipoIdBanco  else T.StrTipoId end As TipoNit" & vbCrLf
						Strsql += ", CASE when T.IntIndentificacionAlterna =1 then T.StrIdentificacionBanco else T.StrIdEmpleado end As Nit" & vbCrLf
					End If
			End Select

			Strsql += ", T.StrFax As Fax" & vbCrLf
			Strsql += ", T.StrMail As Mail" & vbCrLf
			Strsql += ", T.StrDireccion As Direccion" & vbCrLf
			Strsql += ", T.StrCiudadBanco As CiudadBanco" & vbCrLf
			Strsql += ", T.StrCodigoBanco As CodigoOficina" & vbCrLf

			Strsql += ", isnull(T.IntDv,'') as Dv" & vbCrLf
			Strsql += ", TblConsignacion.IntTipoCuenta as TipoCuenta" & vbCrLf
			Strsql += ", TblConsignacion.StrCuenta as Cuenta" & vbCrLf
			Strsql += ", TblConsignacion.StrEntidad as Entidad" & vbCrLf
			Strsql += ", TblConsignacion.IntValor as Valor" & vbCrLf
			Strsql += ", TblConsignacion.StrDocumento as Documentos" & vbCrLf
			Strsql += ", TblConsignacion.StrObservaciones as Observaciones" & vbCrLf
			Strsql += ", isnull(TblConsignacion.StrTransaccion,'') as Transaccion" & vbCrLf
			Strsql += ", isnull(TblConsignacion.IntDocumento,'') as Documento" & vbCrLf
			Strsql += ", isnull(TblConsignacion.StrArchivo,'') as Archivo" & vbCrLf
			Strsql += " FROM TblConsignacion " & vbCrLf
			Select Case Origen
				Case 1
					Strsql += " Left JOIN TblTerceros T ON TblConsignacion.strTercero = T.StrIdTercero" & vbCrLf
				Case 2
					Strsql += " Left JOIN TblEmpleados T ON TblConsignacion.strTercero = T.StrIdEmpleado" & vbCrLf
			End Select

			Strsql += "Where StrUsuario = '" & Usuario & "'" & vbCrLf
			Strsql += " And IntEmpresa = " & EmpresaActual
			Strsql += " AND IntOrigen = " & Origen & vbCrLf

			'Cl_Funciones.IniciarBarrarProgreso("Generando ...", True, False)

			If Not IsNothing(obj_variables_globales) Then
				cmd.CerrarConexionSQL(obj_variables_globales)
				cmd = New Cl_EjecutarSQL(obj_variables_globales)
				LECTOR = New DataTable
				LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
			Else
				cmd = New Cl_EjecutarSQL(1)
				LECTOR = New DataTable
				LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			End If


			Dim J As Integer
			J = 0
			Envio = Cl_FuncionesBD.GetCorreoEnvio(obj_variables_globales)
			For J = 0 To LECTOR.Rows.Count - 1
				Try
					Tercero = LECTOR.Rows(J)("Codigo")
					Nombre = LECTOR.Rows(J)("Nombre")
					TipoIdentificacion = LECTOR.Rows(J)("TipoNit")
					Identificacion = LECTOR.Rows(J)("Nit")
					Dv = LECTOR.Rows(J)("Dv")
					'StrFax = LECTOR.Rows(J)("Fax")
					StrFax = ""
					Try
						StrMail = LECTOR.Rows(J)("Mail")
					Catch ex As Exception
						StrMail = ""
					End Try

					Try
						StrDireccion = LECTOR.Rows(J)("Direccion")
					Catch ex As Exception
						StrDireccion = ""
					End Try

					TipoCuenta = LECTOR.Rows(J)("TipoCuenta")
					Try
						Cuenta = LECTOR.Rows(J)("Cuenta")
					Catch ex As Exception
						Cuenta = ""
					End Try

					Try
						CiudadBanco = LECTOR.Rows(J)("CiudadBanco")
					Catch ex As Exception
						CiudadBanco = ""
					End Try

					Try
						CodigoOficinaTercero = LECTOR.Rows(J)("CodigoOficina")
					Catch ex As Exception
						CodigoOficinaTercero = ""
					End Try

					EntidadF = LECTOR.Rows(J)("Entidad")
					Valor = LECTOR.Rows(J)("Valor")
					Transaccion = LECTOR.Rows(J)("Transaccion")
					Try
						Documento = LECTOR.Rows(J)("Documento")
					Catch ex As Exception
						Documento = ""
					End Try

					Try
						Referencia = LECTOR.Rows(J)("Documentos")
						If Referencia.Length > 24 Then
							' Cuando el número de caracteres del documento es mayor al tamaño asignado en el archivo plano, elimina todo lo que esta despues del ultimo guión.
							Dim indiceUltimoGuion As Integer = Referencia.LastIndexOf("-")
							Referencia = Referencia.Substring(0, indiceUltimoGuion)
						End If
					Catch ex As Exception
						Referencia = ""
					End Try
					Try

						Concepto = LECTOR.Rows(J)("Observaciones")

					Catch ex As Exception
						Concepto = ""
					End Try

					If PGeneraMail Then
						With CamposMail



							Select Case Origen

								Case 1
									Dim Informe As New Cl_Informes(Forma1)

									EstablecerFormatoImpresion(Transaccion, obj_variables_globales)

									Dt = Cl_FuncionesBD.GetParametrosCorreo("1", obj_variables_globales)
									If Dt.Rows.Count > 0 Then
										EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
										EPDeDir = Dt.Rows(0)("StrMailEnvio")
										EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
										Try
											EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
										Catch ex As Exception
										End Try
										EPSSL = Dt.Rows(0)("BitSSlEnvio")
										Try
											EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
										Catch ex As Exception
											EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", obj_variables_globales)
										End Try
										Try
											EPCC = Dt.Rows(0)("StrMailEnvioCCo")
										Catch ex As Exception
											EPCC = ""
										End Try

										EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
									Else
										'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")
										Throw New ApplicationException("No Existe ninguna cuenta de correo configurada para el envió")
									End If

									Dim NombreEmpresa As String = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales)

									.Envio = Envio
									.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrMail", obj_variables_globales)
									.Asunto = "Anuncio de Pago " + NombreEmpresa

									Dim PlantillaHtml As String = FormatoEmailDetallePlano()

									'Try
									'	Dim LogoEmpresa As Object = Cl_FuncionesBD.GetEmpresaLogoByte(0, obj_variables_globales)

									'	If Not IsNothing(LogoEmpresa) Then

									'		Dim Logo_B64 As String = Convert.ToBase64String(LogoEmpresa)
									'		Dim Logo As String = "<img height='auto' src ='data:image/jpeg;base64," + Logo_B64 + "' style='border: none; border - radius:px; display: block; outline: none; text - decoration:none; height: auto; width: 100 %; font - size:13px;' width='200' />"

									'		PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", Logo)
									'	Else
									'		PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", "")
									'	End If

									'Catch ex As Exception
									'	PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", "")
									'End Try

									PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", "")

									PlantillaHtml = PlantillaHtml.Replace("{TituloNotificacion}", "ANUNCIO DE PAGO")
									PlantillaHtml = PlantillaHtml.Replace("{NombreCliente}", Nombre)
									PlantillaHtml = PlantillaHtml.Replace("{CuentaNumero}", Cuenta)
									PlantillaHtml = PlantillaHtml.Replace("{PagoBanco}", Cl_FuncionesBD.GetEntidadDescripcion(LECTOR.Rows(J)("Entidad"), obj_variables_globales))
									PlantillaHtml = PlantillaHtml.Replace("{PagoValor}", Format(Valor, "#,#"))

									If Len(Referencia) > 0 Then
										PlantillaHtml = PlantillaHtml.Replace("{PagoDocumento}", "<strong>Documento(s):</strong> " + Referencia + "<br />")
									Else
										PlantillaHtml = PlantillaHtml.Replace("{PagoDocumento}", "")
									End If

									If Len(Concepto) > 0 Then
										PlantillaHtml = PlantillaHtml.Replace("{PagoConcepto}", "<strong>Concepto:</strong> " + Concepto + "<br />")
									Else
										PlantillaHtml = PlantillaHtml.Replace("{PagoConcepto}", "")
									End If

									PlantillaHtml = PlantillaHtml.Replace("{EmpresaNombre}", NombreEmpresa)
									PlantillaHtml = PlantillaHtml.Replace("{EmpresaContacto}", "Teléfono:<br />" + Cl_FuncionesBD.GetEmpresaCampoString("StrTelefono", obj_variables_globales))

									.Cuerpo = PlantillaHtml

									.Tercero = Identificacion

									Informe.ImprimeDocumentoPagoSubReporte(Cl_FuncionesFormatos.GetSqlPago(Transaccion, Documento, IntFormato, obj_variables_globales), Cl_FuncionesFormatos.GetSqlAnexo(Nothing, 0, IntFormato, Transaccion, Documento, obj_variables_globales), Reporte, SubReporteAnexo, ImprimeAnexo, 2, Documento, Transaccion, False, obj_variables_globales, IntFormato)
									RutaExp = Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & Transaccion & "-" & Documento & ".pdf"

									If LECTOR.Rows(J)("Archivo") <> "" Then
										ReDim Preserve .Adjunto(1)
										.Adjunto(0) = RutaExp
										.Adjunto(1) = LECTOR.Rows(J)("Archivo")
									Else
										ReDim Preserve .Adjunto(0)
										.Adjunto(0) = RutaExp
									End If


									mail.enviar(CamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", True, obj_variables_globales)
								Case 2
									Dt = Cl_FuncionesBD.GetParametrosCorreo("3", obj_variables_globales)
									If Dt.Rows.Count > 0 Then
										EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
										EPDeDir = Dt.Rows(0)("StrMailEnvio")
										EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
										Try
											EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
										Catch ex As Exception
										End Try
										EPSSL = Dt.Rows(0)("BitSSlEnvio")
										Try
											EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
										Catch ex As Exception
											EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", obj_variables_globales)
										End Try
										Try
											EPCC = Dt.Rows(0)("StrMailEnvioCCo")
										Catch ex As Exception
											EPCC = ""
										End Try

										EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
									Else
										'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")
										Throw New ApplicationException("No Existe ninguna cuenta de correo configurada para el envió")

									End If
									.Envio = Envio
									.Cuenta = Cl_FuncionesBD.GetEmpleadoCampoString(Tercero, "StrMail", obj_variables_globales)
									.Asunto = "Anuncio de Pago de Nomina"

									Dim PlantillaHtml As String = FormatoEmailDetallePlano()

									Try
										Dim LogoEmpresa As Object = Cl_FuncionesBD.GetEmpresaLogoByte(0, obj_variables_globales)

										If Not IsNothing(LogoEmpresa) Then

											Dim Logo_B64 As String = Convert.ToBase64String(LogoEmpresa)
											Dim Logo As String = "<img height='auto' src ='data:image/jpeg;base64," + Logo_B64 + "' style='border: none; border - radius:px; display: block; outline: none; text - decoration:none; height: auto; width: 100 %; font - size:13px;' width='200' />"

											PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", Logo)
										Else
											PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", "")
										End If

									Catch ex As Exception
										PlantillaHtml = PlantillaHtml.Replace("{LogoEmpresa}", "")
									End Try

									PlantillaHtml = PlantillaHtml.Replace("{TituloNotificacion}", "ANUNCIO DE PAGO DE NÓMINA")
									PlantillaHtml = PlantillaHtml.Replace("{NombreCliente}", Nombre)
									PlantillaHtml = PlantillaHtml.Replace("{CuentaNumero}", Cuenta)
									PlantillaHtml = PlantillaHtml.Replace("{PagoBanco}", Cl_FuncionesBD.GetEntidadDescripcion(Entidad, obj_variables_globales))
									PlantillaHtml = PlantillaHtml.Replace("{PagoValor}", Format(Valor, "#,#"))

									If Len(Referencia) > 0 Then
										PlantillaHtml = PlantillaHtml.Replace("{PagoDocumento}", "<strong>Documento(s):</strong> " + Referencia + "<br />")
									Else
										PlantillaHtml = PlantillaHtml.Replace("{PagoDocumento}", "")
									End If

									If Len(Concepto) > 0 Then
										PlantillaHtml = PlantillaHtml.Replace("{PagoConcepto}", "<strong>Concepto:</strong> " + Concepto + "<br />")
									Else
										PlantillaHtml = PlantillaHtml.Replace("{PagoConcepto}", "")
									End If

									PlantillaHtml = PlantillaHtml.Replace("{EmpresaNombre}", Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales))
									PlantillaHtml = PlantillaHtml.Replace("{EmpresaContacto}", "")

									.Cuerpo = PlantillaHtml
									.Tercero = Identificacion

									If LECTOR.Rows(J)("Archivo") <> "" Then
										ReDim Preserve .Adjunto(0)
										.Adjunto(0) = LECTOR.Rows(J)("Archivo")
									End If
									mail.enviar(CamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", True, obj_variables_globales)

							End Select

						End With

					Else
						Call Consignacion(PstrBanco, CiudadBanco, PFechaElab, PFechaApl, PBytFormato, PbolMatricula, Tercero, EntidadF, TipoCuenta, Cuenta, TipoIdentificacion, Identificacion, Dv, Nombre, Valor, Referencia, Concepto, StrFax, StrMail, StrDireccion, PPlano, CodigoOficinaTercero, obj_variables_globales, Documento)
					End If

				Catch ex As Exception
					'Cl_FuncionesForms.MensajeCritico(ex.Message)
					Throw New ApplicationException(ex.Message, ex.InnerException)
				End Try
			Next J
			'Cl_FuncionesBD.MuestraResultadoMail(Envio, obj_variables_globales)
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' !!! Referencias: DetallePlano(que lo referencian (GeneraPlano(que no es usado) y EnvioMails(que no es usado))). Valida consignación
	''' </summary>
	''' <relation>Negocio</relation>
	''' <returns>True si la consignación es válida</returns>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Private Shared Function ValidarConsignacion(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Msg As String

		ValidarConsignacion = True
		If Cl_FuncionesBD.GetConsignacionCuentasNulas(Origen, obj_variables_globales) > 0 Then
			Msg = "Existen Cuentas No Validas Para Realizar la Consignacion" & vbCrLf
			Msg += " Favor Revisar y Repetir el Proceso"
			'Cl_Funciones.PararBarraProgreso()
			'Cl_FuncionesForms.MensajeCritico(Msg)

			Throw New ApplicationException(Msg)

			ValidarConsignacion = False
		End If
	End Function

	''' <summary>
	''' !!! Referencias: DetallePlano(que es referenciado por(GeneraPlano(que no es usado) y EnvioMails(que no es usado))).Realiza el enrutamiento de consignación según los datos de parámetros
	''' </summary>
	''' <param name="PstrBanco">Banco</param>
	''' ''' <param name="PstrCiudadBanco">Cuidad del Banco</param>
	''' <param name="PFechaTr">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PBytFormato">Formato: 0 Occidente, 1 Bancolombia, 2 Bogotá, 3 Bancafé, 4 Bancolombia
	''' , 5 Caja social, 6 Davivienda, 7 Santander, 8 AvVillas, 9 Colpatria, 10 BBVA, 11 Sudameris</param>
	''' <param name="PbolMatricula">True o False</param>
	''' <param name="PstrTercero">Tercero</param>
	''' <param name="PstrEntidadF">Entidad</param>
	''' <param name="PintTipoCuenta">Tipo cuenta</param>
	''' <param name="Pstrcuenta">Cuenta</param>
	''' <param name="PstrTipoId">Tipo id</param>
	''' <param name="PstrIdentificacion">Identificación</param>
	''' <param name="PStrDv">Dígito verificación</param>
	''' <param name="PstrNombre">Nombre</param>
	''' <param name="Pintvalor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PFax">Fax</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PDireccion">Dirección</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    ConsignacionOccidente
	'''    MatriculaBancolombia
	'''    ConsignacionBancolombiaPab
	'''    ConsignacionBogota
	'''    ConsignacionBancafe
	'''    ConsignacionBancolombiaSap
	'''    ConsignacionCajaSocial
	'''    ConsignacionDavivienda
	'''    ConsignacionSantander
	'''    ConsignacionAvVillas
	'''    ConsignacionColpatria
	'''    ConsignacionBBVA
	'''    ConsignacionSudameris
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Sub Consignacion(ByVal PstrBanco As String, ByVal PstrCiudadBanco As String, ByVal PFechaTr As Date, ByVal PFechaApl As Date, ByVal PBytFormato As Byte, ByVal PbolMatricula As Boolean, ByVal PstrTercero As String, ByVal PstrEntidadF As String, ByVal PintTipoCuenta As Byte, ByVal Pstrcuenta As String, ByVal PstrTipoId As String, ByVal PstrIdentificacion As String, ByVal PStrDv As String, ByVal PstrNombre As String, ByVal Pintvalor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PFax As String, ByVal PMail As String, ByVal PDireccion As String, ByVal PPlano As StreamWriter, ByVal CodigoOficinaTercero As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional Documento As String = Nothing)
		Select Case PBytFormato
			Case 0
				Call ConsignacionOccidente(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PFechaTr, PFechaApl, PPlano, obj_variables_globales, Documento)
			Case 1
				If PbolMatricula Then
					Call MatriculaBancolombia(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
				Else
					Call ConsignacionBancolombiaPab(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, PFax, PMail, PFechaApl, 0, PPlano, obj_variables_globales)
				End If
			Case 2
				Call ConsignacionBogota(PstrTercero, PstrBanco, PstrCiudadBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PPlano, obj_variables_globales)
			Case 3
				Call ConsignacionBancafe(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
			Case 4
				If PbolMatricula Then
					Call MatriculaBancolombia(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
				Else
					Call ConsignacionBancolombiaSap(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PPlano, obj_variables_globales)
				End If
			Case 5
				If PbolMatricula Then
					Call ConsignacionCajaSocial(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
				Else
					Call ConsignacionCajaSocial(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PPlano, obj_variables_globales)
				End If
			Case 6
				Call ConsignacionDavivienda(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
			Case 7
				Call ConsignacionSantander(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 1, PPlano, obj_variables_globales)
			Case 8
				Call ConsignacionAvVillas(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PPlano, obj_variables_globales)
			Case 9
				Call ConsignacionColpatria(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, 0, PFechaTr, PFechaApl, PPlano, obj_variables_globales)
			Case 10
				Call ConsignacionBBVA(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, PFechaApl, PMail, PDireccion, PPlano, CodigoOficinaTercero, obj_variables_globales)
			Case 11
				Call ConsignacionSudameris(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, PFechaApl, PMail, PDireccion, PPlano, obj_variables_globales)
			Case 12
				Call ConsignacionCorpBanca(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PStrDv, PstrNombre, Pintvalor, PReferencia, PConcepto, PFechaApl, PMail, PDireccion, PPlano, obj_variables_globales)
			Case 13
				ConsignacionPichioncha(PstrTercero, PstrBanco, PstrEntidadF, PintTipoCuenta, Pstrcuenta, PstrTipoId, PstrIdentificacion, PstrNombre, PMail, Pintvalor, PConcepto, PPlano, obj_variables_globales)
			Case Else
				Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
		End Select

	End Sub

	''' <summary>
	''' Procesa consignación banco Caja Social
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">!!!</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">Crear cuentas</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionCajaSocial(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("CajaSocial")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)


		With MiRegistro
			.TipoReg.Valor = 6

			If PTipoCuenta = 1 Then
				.TipoCuentaBeneficiario.Valor = "22"
				If PCrearCuentas = 1 Then
					.TipoCuentaBeneficiario.Valor = "23"
				End If
			Else
				.TipoCuentaBeneficiario.Valor = "32"
				If PCrearCuentas = 1 Then
					.TipoCuentaBeneficiario.Valor = "33"
				End If
			End If
			PValor = PValor * 100
			.Valor.Valor = PValor
			If PCrearCuentas = 1 Then
				.Valor.Valor = 0
			End If
			.CuentaBeneficiario.Valor = PCuenta
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.Validacion.Valor = "V"
			If PCrearCuentas = 1 Then
				.Validacion.Valor = ""
			End If
			.Referencia.Valor = PReferencia
			.Concepto.Valor = PConcepto



			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.Validacion)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.Espacio2)



			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco BBVA
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PDireccion">Dirección</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionBBVA(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PFechaApl As Date, PMail As String, PDireccion As String, ByVal PPlano As StreamWriter, ByVal CodigoOficinaTercero As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("BBVA")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)


		With MiRegistro

			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "01"
				Case "CE"
					.TipoIdBeneficiario.Valor = "02"
				Case "NI"
					.TipoIdBeneficiario.Valor = "03"
				Case "TI"
					.TipoIdBeneficiario.Valor = "04"
				Case "PA"
					.TipoIdBeneficiario.Valor = "05"
				Case Else
					.TipoIdBeneficiario.Valor = "01"

			End Select
			If PTipoIdentificacion = "NI" Then
				PIdentificacion = PIdentificacion & PDv
			Else
				PIdentificacion = PIdentificacion & "0"
			End If

			.NitBeneficiario.Valor = PIdentificacion
			.FormaPago.Valor = "1"

			.BancoCuentaBeneficiario.Valor = VCodBanco
			If VCodBanco = "0013" Then
				.CuentaBeneficiario.Valor = CodigoOficinaTercero
				.CuentaBeneficiario.Valor = .CuentaBeneficiario.Valor & "00"
				If PTipoCuenta = 1 Then
					.CuentaBeneficiario.Valor = .CuentaBeneficiario.Valor & "0100"
				Else
					.CuentaBeneficiario.Valor = .CuentaBeneficiario.Valor & "0200"
				End If
				.CuentaBeneficiario.Valor = .CuentaBeneficiario.Valor & Strings.Right(PCuenta, 6)
				.TipoCuentaBeneficiario.Valor = "00"
				.CuentaBeneficiario1.Valor = "00000000000000000"
			Else
				.CuentaBeneficiario.Valor = "0000000000000000"
				If PTipoCuenta = 1 Then
					.TipoCuentaBeneficiario.Valor = "01"
				Else
					.TipoCuentaBeneficiario.Valor = "02"
				End If
				.CuentaBeneficiario1.Valor = PCuenta
			End If


			PValor = PValor * 100
			.Valor.Valor = PValor

			.FechaApl.Valor = "00000000"
			.Oficina.Valor = "0000"
			.NombreBeneficiario.Valor = PNombre
			.DireccionBeneficiario.Valor = PDireccion
			.DireccionBeneficiario1.Valor = PDireccion
			.MailBeneficiario.Valor = PMail
			.Concepto.Valor = PConcepto



			Linea = ""


			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.FormaPago)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario1)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.FechaApl)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.DireccionBeneficiario)
			Linea = Linea & FormateaCampo(.DireccionBeneficiario1)
			Linea = Linea & FormateaCampo(.MailBeneficiario)
			Linea = Linea & FormateaCampo(.Concepto)


			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Sudameris
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo indentificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PDireccion">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionSudameris(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PFechaApl As Date, PMail As String, PDireccion As String, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Sudameris")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)


		With MiRegistro

			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "01"
				Case "CE"
					.TipoIdBeneficiario.Valor = "02"
				Case "NI"
					.TipoIdBeneficiario.Valor = "03"
				Case "TI"
					.TipoIdBeneficiario.Valor = "04"
				Case Else
					.TipoIdBeneficiario.Valor = "01"

			End Select


			.Espacio1.Valor = ""

			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(PBanco, "StrNumCuenta", obj_variables_globales)
			Select Case Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntTipoCuenta", obj_variables_globales)
				Case 1
					.TipoCuentaOr.Valor = "20"
				Case 2
					.TipoCuentaOr.Valor = "21"

			End Select


			'.BancoCuentaBeneficiario.Valor = PEntidadF
			.BancoCuentaBeneficiario.Valor = VCodBanco


			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "20"
				Case 2
					.TipoCuentaBeneficiario.Valor = "21"
			End Select
			.CuentaBeneficiario.Valor = PCuenta
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.Concepto.Valor = PConcepto
			PValor = PValor * 100
			.Valor.Valor = PValor
			.MailBeneficiario.Valor = PMail



			Linea = ""


			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.CuentaOr)
			Linea = Linea & FormateaCampo(.TipoCuentaOr)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.MailBeneficiario)


			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Bogotá
	''' </summary>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">Dígito verificación</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Sub ConsignacionBogota(ByVal PTercero As String, ByVal PBanco As String, ByVal PCiudadBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Bogota")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.TipoReg.Valor = 2
			.TipoIdBeneficiario.Valor = PTipoIdentificacion

			If Cl_FuncionesBD.GetTerceroCampoInteger(PTercero, "intregimen", obj_variables_globales) = 2 Then
				.NitBeneficiario.Valor = PIdentificacion & PDv
			Else
				.NitBeneficiario.Valor = PIdentificacion
				.TipoIdBeneficiario.Valor = "C"
			End If
			.NombreBeneficiario.Valor = PNombre


			.TipoCuentaBeneficiario.Valor = PTipoCuenta
			.CuentaBeneficiario.Valor = PCuenta
			PValor = PValor * 100
			.Valor.Valor = PValor
			.FormaPago.Valor = "A"
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.CiudadCuentaBeneficiario.Valor = "0" & Cl_FuncionesBD.GetCiudadCampoString(PCiudadBanco, "StrMunicipio", obj_variables_globales)
			.InicioInformacion.Valor = "TR"
			.Concepto.Valor = PConcepto

			.Factura.Valor = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				.Factura.Valor = obj_variables_globales.PeriodoActual
			End If

			.IndicFaxCorreo.Valor = "N"
			.Indicmensaje.Valor = "N"
			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.FormaPago)
			Linea = Linea & FormateaCampo(.Espacio2)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CiudadCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.InicioInformacion)
			Linea = Linea & FormateaCampo(.Espacio3)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Espacio4)
			Linea = Linea & FormateaCampo(.Factura)
			Linea = Linea & FormateaCampo(.IndicFaxCorreo)
			Linea = Linea & FormateaCampo(.Espacio5)
			Linea = Linea & FormateaCampo(.Indicmensaje)
			Linea = Linea & FormateaCampo(.Espacio6)
			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Av Villas
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">!!!</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PComentario">!!!</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Sub ConsignacionAvVillas(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("AvVillas")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.TipoReg.Valor = "02"
			.TipoMvto.Valor = "000013"

			Select Case Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntTipoCuenta", obj_variables_globales)
				Case 1
					.TipoCuentaOr.Valor = "06"
				Case 2
					.TipoCuentaOr.Valor = "01"

			End Select

			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(PBanco, "StrNumCuenta", obj_variables_globales)
			.BancoCuentaBeneficiario.Valor = PEntidadF
			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "06"
				Case 2
					.TipoCuentaBeneficiario.Valor = "01"
			End Select
			.CuentaBeneficiario.Valor = PCuenta
			.Secuencia.Valor += 1
			.Valor.Valor = PValor

			.Factura.Valor = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				.Factura.Valor = obj_variables_globales.PeriodoActual
			End If

			.Referencia.Valor = ""
			.Valor2.Valor = 0
			.NombreBeneficiario.Valor = PNombre
			.NitBeneficiario.Valor = PIdentificacion
			.Espacio1.Valor = 0
			.Espacio2.Valor = 0
			.Espacio3.Valor = ""



			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.TipoCuentaOr)
			Linea = Linea & FormateaCampo(.CuentaOr)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Secuencia)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.Factura)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.Valor2)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.Espacio2)
			Linea = Linea & FormateaCampo(.Espacio3)

			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Colpatria
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PFechaElab">!!!</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionColpatria(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PFechaElab As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Colpatria")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			IntConsecutivo += 1
			.Secuencia.Valor = IntConsecutivo
			.TipoReg.Valor = "02"
			.CuentaBeneficiario.Valor = PCuenta
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			Select Case PEntidadF
				Case "19"
					.Transaccion.Valor = "902"
				Case Else
					.Transaccion.Valor = "911"
			End Select

			Select Case Origen
				Case 1
					.TipoMvto.Valor = "02"
				Case Else
					.TipoMvto.Valor = "01"
			End Select
			.Valor.Valor = PValor
			.Factura.Valor = PReferencia
			.Referencia.Valor = 0
			.Valor2.Valor = 0
			.Valor3.Valor = 0
			.Fecha1.Valor = PFechaApl
			.Referencia2.Valor = 0
			.Valor4.Valor = 0
			.BancoCuentaBeneficiario.Valor = PEntidadF
			.CuentaBeneficiario.Valor = PCuenta
			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = 1
				Case 2
					.TipoCuentaBeneficiario.Valor = 2
			End Select
			.TipoIdBeneficiario.Valor = PTipoIdentificacion

			.Espacio1.Valor = ""
			.Concepto.Valor = PConcepto

			Linea = ""
			Linea = Linea & FormateaCampo(.Secuencia)
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.Transaccion)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.Factura)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.Valor2)
			Linea = Linea & FormateaCampo(.Valor3)
			Linea = Linea & FormateaCampo(.Fecha1)
			Linea = Linea & FormateaCampo(.Referencia2)
			Linea = Linea & FormateaCampo(.Valor4)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario1)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.Concepto)

			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With
	End Sub

	Private Shared Sub ConsignacionPichioncha(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PNombre As String, ByVal PMail As String, ByVal PValor As Double, ByVal PConcepto As String, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("PiChincha")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			IntConsecutivo += 1
			.Secuencia.Valor = IntConsecutivo
			.Espacio1.Valor = "|"
			If PTipoIdentificacion = "NI" Then
				.TipoIdBeneficiario.Valor = "NIT"
			Else
				.TipoIdBeneficiario.Valor = PTipoIdentificacion
			End If

			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.MailBeneficiario.Valor = PMail
			.BancoCuentaBeneficiario.Valor = PEntidadF
			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = 1
				Case 2
					.TipoCuentaBeneficiario.Valor = 2
			End Select
			.CuentaBeneficiario.Valor = PCuenta
			.Valor.Valor = PValor
			.Concepto.Valor = PConcepto

			Linea = ""
			Linea = Linea & FormateaCampo(.Secuencia)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.MailBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.Concepto)


			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Occidente
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PFechaElab">!!!</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesFecha
	''' </see></remarks>
	Private Shared Sub ConsignacionOccidente(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PFechaElab As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional PDocumento As String = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Occidente")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			IntConsecutivo += 1

			.TipoReg.Valor = 2
			.Secuencia.Valor = IntConsecutivo
			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(PBanco, "StrNumCuenta", obj_variables_globales)
			.NombreBeneficiario.Valor = PNombre
			.NitBeneficiario.Valor = PIdentificacion
			.BancoCuentaBeneficiario.Valor = PEntidadF
			'.FechaApl.Valor = PFechaApl
			.FechaApl.Valor = Cl_FuncionesFecha.Fecha8(PFechaApl)




			Select Case PEntidadF
				Case "23"
					.FormaPago.Valor = 2
				Case Else
					.FormaPago.Valor = 3
			End Select
			PValor = PValor * 100
			.Valor.Valor = PValor
			.CuentaBeneficiario.Valor = PCuenta
			.Factura.Valor = PReferencia

			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "C"
				Case 2
					.TipoCuentaBeneficiario.Valor = "A"
			End Select




			.TipoIdBeneficiario.Valor = PTipoIdentificacion

			.Espacio1.Valor = ""
			.Concepto.Valor = PConcepto

			Linea = ""
			Linea += FormateaCampo(.TipoReg)
			Linea += FormateaCampo(.Secuencia)
			Linea += FormateaCampo(.CuentaOr)
			Linea += FormateaCampo(.NombreBeneficiario)
			Linea += FormateaCampo(.NitBeneficiario)
			Linea += FormateaCampo(.BancoCuentaBeneficiario)
			Linea += FormateaCampo(.FechaApl)
			Linea += FormateaCampo(.FormaPago)
			Linea += FormateaCampo(.Valor)
			Linea += FormateaCampo(.CuentaBeneficiario)


			'[750088] Cuando se genera desde el administrativo se asigna el número del documento que se esta pagando y cambia el orden para que se genere como indica el banco.
			If Origen = 1 Then
				.Documento.Valor = PDocumento
				Linea += FormateaCampo(.Documento)
				Linea += FormateaCampo(.TipoCuentaBeneficiario)
				Linea += FormateaCampo(.Factura)
			Else
				Linea += FormateaCampo(.Factura)
				Linea += FormateaCampo(.TipoCuentaBeneficiario)
			End If
			Linea += FormateaCampo(.Concepto)

			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With
	End Sub

	''' <summary>
	''' Procesa consignación banco Bancolombia Sap
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">!!!</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionBancolombiaSap(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("BancolombiaSap")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.TipoReg.Valor = 6
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.CuentaBeneficiario.Valor = PCuenta
			.IndLugarPago.Valor = "S"
			If PTipoCuenta = 1 Then
				.TipoCuentaBeneficiario.Valor = "27"
			Else
				.TipoCuentaBeneficiario.Valor = "37"
			End If
			.Valor.Valor = PValor
			.Concepto.Valor = PConcepto
			.Referencia.Valor = PReferencia
			.Espacio1.Valor = ""
			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.IndLugarPago)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.Espacio1)
			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	''' <summary>
	''' Procesa consignación banco Bancolombia Pab
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">!!!</param>
	''' <param name="PIdentificacion"></param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">Referencia</param>
	''' <param name="PComentario">!!!</param>
	''' <param name="PFax">Fax</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesFecha
	''' </see></remarks>
	Private Shared Sub ConsignacionBancolombiaPab(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PFax As String, ByVal PMail As String, ByVal PFechaApl As Date, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("BancolombiaPab")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.TipoReg.Valor = 6
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.CuentaBeneficiario.Valor = PCuenta
			'.IndLugarPago.Valor = "S"

			If PTipoCuenta = 1 Then
				.TipoCuentaBeneficiario.Valor = "27"
			Else
				.TipoCuentaBeneficiario.Valor = "37"
			End If
			.Valor.Valor = PValor * 100
			.Fecha1.Valor = Cl_FuncionesFecha.Ano4(PFechaApl) & Cl_FuncionesFecha.Mes2(PFechaApl) & Cl_FuncionesFecha.Dia2(PFechaApl)
			.Referencia.Valor = PReferencia
			.TipoIdBeneficiario.Valor = "0"
			.Oficina.Valor = "00000"
			.FaxBeneficiario.Valor = PFax
			.MailBeneficiario.Valor = PMail
			' se quita el mail por solicitud de aplisalud caso 186708
			.MailBeneficiario.Valor = ""


			.Espacio1.Valor = ""
			.Espacio2.Valor = ""
			'.Concepto.Valor = ""

			Linea = ""
			Linea += FormateaCampo(.TipoReg)
			Linea += FormateaCampo(.NitBeneficiario)
			Linea += FormateaCampo(.NombreBeneficiario)
			Linea += FormateaCampo(.BancoCuentaBeneficiario)
			Linea += FormateaCampo(.CuentaBeneficiario)
			Linea += FormateaCampo(.IndLugarPago)
			Linea += FormateaCampo(.TipoCuentaBeneficiario)
			Linea += FormateaCampo(.Valor)
			Linea += FormateaCampo(.Fecha1)
			Linea += FormateaCampo(.Referencia)
			Linea += FormateaCampo(.TipoIdBeneficiario)
			Linea += FormateaCampo(.Oficina)
			Linea += FormateaCampo(.FaxBeneficiario)
			Linea += FormateaCampo(.MailBeneficiario)
			Linea += FormateaCampo(.Espacio1)
			Linea += FormateaCampo(.Espacio2)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub
	'Private Shared Sub ConsignacionBancafe(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter)

	'    Dim VCodBanco As String
	'    Dim Linea As String
	'    Dim MiRegistro As DatosPlanoBancos
	'    MiRegistro = New DatosPlanoBancos("Bancafe")
	'    VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)
	'    With MiRegistro
	'        .BancoCuentaBeneficiario.Valor = VCodBanco
	'        .NitBeneficiario.Valor = PIdentificacion
	'        .TipoIdBeneficiario.Valor = PTipoIdentificacion
	'        If PTipoIdentificacion = "CC" Then
	'            .TipoIdBeneficiario.Valor = 1
	'        End If
	'        If PTipoIdentificacion = "NI" Then
	'            .TipoIdBeneficiario.Valor = 1
	'        End If
	'        .TipoCuentaBeneficiario.Valor = 1
	'        .CuentaBeneficiario.Valor = PCuenta

	'        .TipoCuentaBeneficiario.Valor = PTipoCuenta
	'        .NombreBeneficiario.Valor = PNombre
	'        PValor = PValor * 100
	'        .Valor.Valor = PValor
	'        .TipoMvto.Valor = "999"
	'        .FechaApl.Valor = Now.Date
	'        .MailBeneficiario.Valor = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail")

	'        ' MiRegistro.FechaCaducidad = ano4(Date) & mes(Date) & Dia(Date)
	'        Linea = ""
	'        Linea = Linea & FormateaCampo(.TipoReg)
	'        Linea = Linea & FormateaCampo(.CuentaBeneficiario)
	'        Linea = Linea & FormateaCampo(.NitBeneficiario)
	'        Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
	'        Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
	'        Linea = Linea & FormateaCampo(.NombreBeneficiario)
	'        Linea = Linea & FormateaCampo(.Valor)
	'        Linea = Linea & FormateaCampo(.TipoMvto)
	'        Linea = Linea & FormateaCampo(.FechaApl)
	'        Linea = Linea & FormateaCampo(.Comentarios)
	'        Linea = Linea & FormateaCampo(.MailBeneficiario)
	'        PPlano.WriteLine(Linea)
	'        PPlano.Flush()



	'    End With

	'End Sub

	''' <summary>
	''' Procesa consignación banco Santander
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PComentario">!!!</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">!!!</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionSantander(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Santander")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.CuentaBeneficiario.Valor = PCuenta
			PValor = PValor * 100
			.Valor.Valor = PValor
			.Referencia.Valor = ""
			Select Case PTipoIdentificacion
				Case "CC"

					.TipoIdBeneficiario.Valor = "01"
				Case "NI"
					.TipoIdBeneficiario.Valor = "03"
				Case "TI"
					.TipoIdBeneficiario.Valor = "01"
				Case "CE"
					.TipoIdBeneficiario.Valor = "02"
				Case Else
					.TipoIdBeneficiario.Valor = "02"
			End Select
			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = 2
				Case 2
					.TipoCuentaBeneficiario.Valor = 1
				Case Else
					.TipoCuentaBeneficiario.Valor = 2
			End Select
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.Ciudad.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad", obj_variables_globales)
			.Espacio1.Valor = 1

			Linea = ""
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.NombreBeneficiario)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.CiudadCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Espacio1)
			PPlano.WriteLine(Linea)
			PPlano.Flush()


		End With

	End Sub

	''' <summary>
	''' Procesa consignación banco Davivienda
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">!!!</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionDavivienda(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Davivienda")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)

		With MiRegistro
			.TipoReg.Valor = "TR"
			.NitBeneficiario.Valor = PIdentificacion
			.Referencia.Valor = 0
			.CuentaBeneficiario.Valor = PCuenta

			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "CC"
				Case 2
					.TipoCuentaBeneficiario.Valor = "CA"
				Case 3
					.TipoCuentaBeneficiario.Valor = "DP"
				Case Else
					.TipoCuentaBeneficiario.Valor = "OP"
			End Select
			.BancoCuentaBeneficiario.Valor = VCodBanco
			PValor = PValor * 100
			.Valor.Valor = PValor
			.TipoMvto.Valor = 0

			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "02"

				Case "NI"
					.TipoIdBeneficiario.Valor = "01"
				Case "TI"
					.TipoIdBeneficiario.Valor = "03"
				Case "CE"
					.TipoIdBeneficiario.Valor = "04"
				Case Else
					.TipoIdBeneficiario.Valor = "02"
			End Select
			.Concepto.Valor = ""
			.Observaciones.Valor = ""

			.Validacion.Valor = 0
			.Resultado.Valor = "9999"



			Linea = ""

			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.Validacion)
			Linea = Linea & FormateaCampo(.Resultado)
			Linea = Linea & FormateaCampo(.Observaciones)
			Linea = Linea & FormateaCampo(.Valor2)
			Linea = Linea & FormateaCampo(.FechaApl)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Espacio1)
			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With

	End Sub
	Private Shared Sub ConsignacionDaviviendaAnt(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Davivienda")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)

		With MiRegistro
			.TipoReg.Valor = "TR"
			.NitBeneficiario.Valor = PIdentificacion
			.Referencia.Valor = 0
			.CuentaBeneficiario.Valor = PCuenta

			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "CC"
				Case 2
					.TipoCuentaBeneficiario.Valor = "CA"
				Case Else
					.TipoCuentaBeneficiario.Valor = "OP"
			End Select
			.BancoCuentaBeneficiario.Valor = VCodBanco
			PValor = PValor * 100
			.Valor.Valor = PValor
			.TipoMvto.Valor = 0

			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "02"

				Case "NI"
					.TipoIdBeneficiario.Valor = "01"
				Case "TI"
					.TipoIdBeneficiario.Valor = "03"
				Case "CE"
					.TipoIdBeneficiario.Valor = "04"
				Case Else
					.TipoIdBeneficiario.Valor = "02"
			End Select
			.Concepto.Valor = PConcepto
			.Observaciones.Valor = ""

			.Validacion.Valor = 0
			.Resultado.Valor = "9999"



			Linea = ""

			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.Validacion)
			Linea = Linea & FormateaCampo(.Resultado)
			Linea = Linea & FormateaCampo(.Observaciones)
			Linea = Linea & FormateaCampo(.Valor2)
			Linea = Linea & FormateaCampo(.FechaApl)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Espacio1)
			PPlano.WriteLine(Linea)
			PPlano.Flush()

		End With

	End Sub

	''' <summary>
	''' Procesa consignación banco Bancafé
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">!!!</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PComentario">Comentario</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionBancafe(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("Bancafe")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)

		With MiRegistro
			.TipoReg.Valor = "TR"
			.NitBeneficiario.Valor = PIdentificacion
			.Referencia.Valor = 0
			.CuentaBeneficiario.Valor = PCuenta

			Select Case PTipoCuenta
				Case 1

					.TipoCuentaBeneficiario.Valor = "CC"
				Case 2
					.TipoCuentaBeneficiario.Valor = "CA"
				Case Else
					.TipoCuentaBeneficiario.Valor = "OP"
			End Select
			.BancoCuentaBeneficiario.Valor = VCodBanco
			PValor = PValor * 100
			.Valor.Valor = PValor
			.TipoMvto.Valor = 0

			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "02"

				Case "NI"
					.TipoIdBeneficiario.Valor = "01"
				Case "TI"
					.TipoIdBeneficiario.Valor = "03"
				Case "CE"
					.TipoIdBeneficiario.Valor = "04"
			End Select
			.Concepto.Valor = PComentario
			.Observaciones.Valor = ""


			Linea = ""

			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.NitBeneficiario)
			Linea = Linea & FormateaCampo(.Referencia)
			Linea = Linea & FormateaCampo(.CuentaBeneficiario)
			Linea = Linea & FormateaCampo(.TipoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.BancoCuentaBeneficiario)
			Linea = Linea & FormateaCampo(.Valor)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.TipoIdBeneficiario)
			Linea = Linea & FormateaCampo(.Validacion)
			Linea = Linea & FormateaCampo(.Resultado)
			Linea = Linea & FormateaCampo(.Observaciones)
			Linea = Linea & FormateaCampo(.Valor2)
			Linea = Linea & FormateaCampo(.FechaApl)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.Concepto)
			Linea = Linea & FormateaCampo(.Espacio1)
			PPlano.WriteLine(Linea)
			PPlano.Flush()



		End With

	End Sub

	''' <summary>
	''' Matricula Bancolombia
	''' </summary>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo identificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">!!!</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PComentario">!!!</param>
	''' <param name="PCrearCuentas">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesTexto
	''' </see></remarks>
	Private Shared Sub MatriculaBancolombia(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PComentario As String, ByVal PCrearCuentas As Byte, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim PstrSeparador As String = ","

		MiRegistro = New DatosPlanoBancos("BancolombiaMat")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)
		With MiRegistro
			.TipoReg.Valor = 6
			.CuentaBeneficiario.Valor = PCuenta

			If PTipoCuenta = 1 Then
				.TipoCuentaBeneficiario.Valor = 1
			Else
				.TipoCuentaBeneficiario.Valor = 7
			End If
			.NombreBeneficiario.Valor = PNombre
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.NitBeneficiario.Valor = PIdentificacion

			If PTipoIdentificacion = "CC" Then
				.TipoIdBeneficiario.Valor = 1
			Else
				.TipoIdBeneficiario.Valor = 3
			End If
			.Espacio1.Valor = "Si"
			.Espacio2.Valor = ""
			.CiudadCuentaBeneficiario.Valor = Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrCiudad", obj_variables_globales), "StrDescripcion", obj_variables_globales)
			.MailBeneficiario.Valor = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail", obj_variables_globales)
			.TelefonoBeneficiario.Valor = Cl_FuncionesTexto.Solo9Numeros(Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrTelefono", obj_variables_globales))
			.FaxBeneficiario.Valor = 0
			.TopeDiario.Valor = 1



			Linea = ""
			Linea += .CuentaBeneficiario.Valor & PstrSeparador
			Linea += .TipoCuentaBeneficiario.Valor & PstrSeparador
			Linea += """" & .NombreBeneficiario.Valor & """" & PstrSeparador
			Linea += .BancoCuentaBeneficiario.Valor & PstrSeparador

			Linea += .NitBeneficiario.Valor & PstrSeparador
			Linea += .TipoIdBeneficiario.Valor & PstrSeparador
			Linea += """" & .Espacio1.Valor & """" & PstrSeparador
			Linea += """" & .Espacio2.Valor & """" & PstrSeparador
			Linea += """" & .CiudadCuentaBeneficiario.Valor & """" & PstrSeparador
			Linea += """" & .MailBeneficiario.Valor & """" & PstrSeparador
			Linea += .TelefonoBeneficiario.Valor & PstrSeparador
			Linea += .FaxBeneficiario.Valor & PstrSeparador
			Linea += .TopeDiario.Valor
			PPlano.WriteLine(Linea)
			PPlano.Flush()



		End With



	End Sub

	''' <summary>
	''' Genera encabezado banco Bogotá
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PFechaElab">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesFecha
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Sub EncabezadoBogota(ByVal Pbanco As String, ByVal PFechaElab As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("EBogota")
		'VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)
		With MiRegistro
			.TipoReg.Valor = 1
			.FechaApl.Valor = Year(PFechaApl) & Cl_FuncionesFecha.Mes2(PFechaApl) & Cl_FuncionesFecha.Dia2(PFechaApl)
			.FechaElab.Valor = Year(PFechaElab) & Cl_FuncionesFecha.Mes2(PFechaElab) & Cl_FuncionesFecha.Dia2(PFechaElab)

			.TipoCuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta", obj_variables_globales)
			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)
			.NombreEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales)
			.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
			.DvEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrDv", obj_variables_globales)

			.TipoMvto.Valor = "001"
			.Ciudad.Valor = "0" & Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad", obj_variables_globales), "StrMunicipio")

			.Oficina.Valor = Mid(.CuentaOr.Valor, 1, 3)
			.TipoIdEmpresa.Valor = "N"

			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.FechaApl)
			Linea = Linea & FormateaCampo(.Espacio1)
			Linea = Linea & FormateaCampo(.TipoCuentaOr)
			Linea = Linea & FormateaCampo(.Espacio2)
			Linea = Linea & FormateaCampo(.CuentaOr)
			Linea = Linea & FormateaCampo(.NombreEmpresa)
			Linea = Linea & FormateaCampo(.NitEmpresa)
			Linea = Linea & FormateaCampo(.DvEmpresa)
			Linea = Linea & FormateaCampo(.TipoMvto)
			Linea = Linea & FormateaCampo(.Ciudad)
			Linea = Linea & FormateaCampo(.FechaElab)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.TipoIdEmpresa)
			Linea = Linea & FormateaCampo(.Espacio3)
			Linea = Linea & FormateaCampo(.IndMensajes)
			Linea = Linea & FormateaCampo(.Espacio4)
			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	''' <summary>
	''' Genera encabezado banco Av Villas
	''' </summary>
	''' <param name="Pbanco">!!!</param>
	''' <param name="PFechaTr">Fecha</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesFecha
	''' </see></remarks>
	Public Shared Sub EncabezadoAvVillas(ByVal Pbanco As String, ByVal PFechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("EAvVillas")
		'VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)
		With MiRegistro
			.TipoReg.Valor = "01"
			.FechaElab.Valor = Cl_FuncionesFecha.Ano4(PFechaTr) & Cl_FuncionesFecha.Mes2(PFechaTr) & Cl_FuncionesFecha.Dia2(PFechaTr)
			.HoraElab.Valor = 120000
			.Oficina.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrOficina", obj_variables_globales)
			.Adquiriente.Valor = "02"

			Linea = ""
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.FechaElab)
			Linea = Linea & FormateaCampo(.HoraElab)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.Adquiriente)
			Linea = Linea & FormateaCampo(.Espacio1)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	''' <summary>
	''' Genera encabezado banco Colpatria
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PFechaTr">Fecha</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesFecha
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Sub EncabezadoColpatria(ByVal Pbanco As String, ByVal PFechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, ByVal POrigen As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		MiRegistro = New DatosPlanoBancos("EColpatria")
		'VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)

		With MiRegistro
			IntConsecutivo += 1
			.Secuencia.Valor = IntConsecutivo
			.TipoReg.Valor = "01"
			.FechaElab.Valor = Cl_FuncionesFecha.Dia2(PFechaTr) & Cl_FuncionesFecha.Mes2(PFechaTr) & Cl_FuncionesFecha.Ano4(PFechaTr)
			.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
			.ClaveEmpresa.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrId1", obj_variables_globales)
			MintValor = Cl_FuncionesBD.RegistrosConsignacion(POrigen, obj_variables_globales)
			.Registros.Valor = MintValor

			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)

			'.Oficina.Valor = Mid(.CuentaOr.Valor, 1, 3)
			.Oficina.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrOficina", obj_variables_globales)

			.Espacio1.Valor = ""


			Linea = ""
			Linea = Linea & FormateaCampo(.Secuencia)
			Linea = Linea & FormateaCampo(.TipoReg)
			Linea = Linea & FormateaCampo(.FechaElab)
			Linea = Linea & FormateaCampo(.NitEmpresa)
			Linea = Linea & FormateaCampo(.ClaveEmpresa)
			Linea = Linea & FormateaCampo(.Registros)
			Linea = Linea & FormateaCampo(.Oficina)
			Linea = Linea & FormateaCampo(.CuentaOr)
			Linea = Linea & FormateaCampo(.Espacio1)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	''' <summary>
	''' Genera encabezado banco Occidente
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PFechaTr">!!!</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesFecha
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Sub EncabezadoOccidente(ByVal Pbanco As String, ByVal PFechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		MiRegistro = New DatosPlanoBancos("EOccidente")
		'VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)

		With MiRegistro
			IntConsecutivo = 0
			.TipoReg.Valor = 1
			.Secuencia.Valor = 0

			'.FechaApl.Valor = Cl_FuncionesFecha.Ano4(PFechaApl) & Cl_FuncionesFecha.Mes2(PFechaApl) & Cl_FuncionesFecha.Dia2(PFechaApl)
			.FechaApl.Valor = Cl_FuncionesFecha.Fecha8(PFechaApl)

			MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
			.Registros.Valor = MintValor
			MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
			MintValor = MintValor * 100
			.Valor.Valor = MintValor
			.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)
			.Espacio1.Valor = 0
			.Espacio2.Valor = 0


			Linea = ""
			Linea += FormateaCampo(.TipoReg)
			Linea += FormateaCampo(.Secuencia)
			Linea += FormateaCampo(.FechaApl)
			Linea += FormateaCampo(.Registros)
			Linea += FormateaCampo(.Valor)
			Linea += FormateaCampo(.CuentaOr)
			Linea += FormateaCampo(.Espacio1)
			Linea += FormateaCampo(.Espacio2)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	Public Shared Sub EncabezadoPichincha(ByVal Pbanco As String, ByVal PFechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		'Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		MiRegistro = New DatosPlanoBancos("Epichincha")
		'VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch"), 0)

		With MiRegistro


			MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
			.Registros.Valor = MintValor
			MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
			.Espacio1.Valor = "|"
			MintValor = MintValor
			.Valor.Valor = MintValor


			Linea = ""

			Linea += FormateaCampo(.Registros)
			Linea += FormateaCampo(.Espacio1)
			Linea += FormateaCampo(.Valor)

			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With

	End Sub

	''' <summary>
	''' Genera encabezado banco Bancolombia Sap
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PbytOrigen">Origen</param>
	''' <param name="PfechaTr">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesFecha
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub EncabezadoBancolombiaSap(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("EBancolombiaSap")
			With MiRegistro
				.TipoReg.Valor = 1
				.TipoCuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta", obj_variables_globales)
				.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)
				.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
				.NombreEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales)
				.TipoMvto.Valor = "225"
				Select Case PbytOrigen
					Case 1
						.Proposito.Valor = "Proveedores"
					Case 2
						.Proposito.Valor = "Nomina"
				End Select

				.FechaElab.Valor = Cl_FuncionesFecha.Ano2(PfechaTr) & Cl_FuncionesFecha.Mes2(PfechaTr) & Cl_FuncionesFecha.Dia2(PfechaTr)
				.Secuencia.Valor = "A"
				.FechaApl.Valor = Cl_FuncionesFecha.Ano2(PFechaApl) & Cl_FuncionesFecha.Mes2(PFechaApl) & Cl_FuncionesFecha.Dia2(PFechaApl)

				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor
				.Debitos.Valor = 0
				MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
				.Creditos.Valor = MintValor

				If Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta", obj_variables_globales) = 1 Then
					.TipoCuentaOr.Valor = "D"

				Else
					.TipoCuentaOr.Valor = "S"

				End If



				Linea = ""
				Linea = Linea & FormateaCampo(.TipoReg)
				Linea = Linea & FormateaCampo(.NitEmpresa)
				Linea = Linea & FormateaCampo(.NombreEmpresa)
				Linea = Linea & FormateaCampo(.TipoMvto)
				Linea = Linea & FormateaCampo(.Proposito)
				Linea = Linea & FormateaCampo(.FechaElab)
				Linea = Linea & FormateaCampo(.Secuencia)
				Linea = Linea & FormateaCampo(.FechaApl)
				Linea = Linea & FormateaCampo(.Registros)
				Linea = Linea & FormateaCampo(.Debitos)
				Linea = Linea & FormateaCampo(.Creditos)
				Linea = Linea & FormateaCampo(.CuentaOr)
				Linea = Linea & FormateaCampo(.TipoCuentaOr)
				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Genera encabezado banco Bancolombia Pab
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PbytOrigen">Origen</param>
	''' <param name="PfechaTr">Fecha</param>
	''' <param name="PFechaApl">Fecha</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesFecha
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub EncabezadoBancolombiaPab(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("EBancolombiaPab")
			With MiRegistro
				.TipoReg.Valor = 1
				.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
				.Aplicacion.Valor = "I"


				Select Case PbytOrigen
					Case 1
						.TipoMvto.Valor = "220"
						.Proposito.Valor = "Proveedores"
					Case 2
						.TipoMvto.Valor = "225"
						.Proposito.Valor = "Nomina"
				End Select



				.NombreEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales)


				.FechaElab.Valor = Cl_FuncionesFecha.Ano4(PfechaTr) & Cl_FuncionesFecha.Mes2(PfechaTr) & Cl_FuncionesFecha.Dia2(PfechaTr)
				.Secuencia.Valor = "A"
				.FechaApl.Valor = Cl_FuncionesFecha.Ano4(PFechaApl) & Cl_FuncionesFecha.Mes2(PFechaApl) & Cl_FuncionesFecha.Dia2(PFechaApl)

				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor


				.Debitos.Valor = 0
				MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
				.Creditos.Valor = MintValor * 100


				'.TipoCuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta")

				.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)

				If Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta", obj_variables_globales) = 1 Then
					.TipoCuentaOr.Valor = "D"

				Else
					.TipoCuentaOr.Valor = "S"

				End If




				Linea = ""
				Linea += FormateaCampo(.TipoReg)
				Linea += FormateaCampo(.NitEmpresa)
				Linea += FormateaCampo(.Aplicacion)
				Linea += FormateaCampo(.Espacio1)
				Linea += FormateaCampo(.TipoMvto)
				Linea += FormateaCampo(.Proposito)


				Linea += FormateaCampo(.FechaElab)
				Linea += FormateaCampo(.Secuencia)
				Linea += FormateaCampo(.FechaApl)
				Linea += FormateaCampo(.Registros)
				Linea += FormateaCampo(.Debitos)
				Linea += FormateaCampo(.Creditos)
				Linea += FormateaCampo(.CuentaOr)
				Linea += FormateaCampo(.TipoCuentaOr)
				Linea += FormateaCampo(.Espacio2)
				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Genera encabezado banco Davivienda
	''' </summary>
	''' <param name="Pbanco">Banco</param>
	''' <param name="PbytOrigen">Origen</param>
	''' <param name="PfechaTr">Fecha</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesFecha
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub EncabezadoDavivienda(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("EDavivienda")
			With MiRegistro
				.TipoReg.Valor = "RC"
				.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
				.NitEmpresa.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrDv", obj_variables_globales)


				Select Case PbytOrigen
					Case 1
						.Codigo1.Valor = "Proveedores"
						.Codigo2.Valor = "Proveedores"
					Case 2
						.Codigo1.Valor = "Nomina"
						.Codigo2.Valor = "Nomina"
				End Select
				.CuentaOr.Valor = Cl_FuncionesBD.GetBancoCampoString(Pbanco, "StrNumCuenta", obj_variables_globales)
				Select Case Cl_FuncionesBD.GetBancoCampoByte(Pbanco, "IntTipoCuenta", obj_variables_globales)
					Case 1
						.TipoCuentaOr.Valor = "CC"

					Case Else
						.TipoCuentaOr.Valor = "CA"


				End Select

				.BancoOr.Valor = "000051"
				MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales) * 100
				.Valor.Valor = MintValor
				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor

				.FechaElab.Valor = Cl_FuncionesFecha.Ano4(PfechaTr) & Cl_FuncionesFecha.Mes2(PfechaTr) & Cl_FuncionesFecha.Dia2(PfechaTr)
				.HoraElab.Valor = "0"
				.Codigo3.Valor = "0"
				.Codigo4.Valor = "9999"
				.Fecha1.Valor = "0"
				.Hora1.Valor = "0"
				.Tipo1.Valor = "0"
				.TipoIdEmpresa.Valor = "01"
				.CodigoEmpresa.Valor = "0"
				.Oficina.Valor = "0"
				.Espacio1.Valor = "0"


				Linea = ""
				Linea = Linea & FormateaCampo(.TipoReg)
				Linea = Linea & FormateaCampo(.NitEmpresa)
				Linea = Linea & FormateaCampo(.Codigo1)
				Linea = Linea & FormateaCampo(.Codigo2)
				Linea = Linea & FormateaCampo(.CuentaOr)
				Linea = Linea & FormateaCampo(.TipoCuentaOr)
				Linea = Linea & FormateaCampo(.BancoOr)
				Linea = Linea & FormateaCampo(.Valor)
				Linea = Linea & FormateaCampo(.Registros)
				Linea = Linea & FormateaCampo(.FechaElab)
				Linea = Linea & FormateaCampo(.HoraElab)
				Linea = Linea & FormateaCampo(.Codigo3)
				Linea = Linea & FormateaCampo(.Codigo4)
				Linea = Linea & FormateaCampo(.Fecha1)
				Linea = Linea & FormateaCampo(.Hora1)
				Linea = Linea & FormateaCampo(.Tipo1)
				Linea = Linea & FormateaCampo(.TipoIdEmpresa)
				Linea = Linea & FormateaCampo(.CodigoEmpresa)
				Linea = Linea & FormateaCampo(.Oficina)
				Linea = Linea & FormateaCampo(.Espacio1)


				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try






	End Sub

	''' <summary>
	''' Totales banco Av Villas
	''' </summary>
	''' <param name="Pbanco">!!!</param>
	''' <param name="PbytOrigen">!!!</param>
	''' <param name="PfechaTr">!!!</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub TotalesAvVillas(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("TAvVillas")
			With MiRegistro
				.TipoReg.Valor = "03"

				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor
				MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
				.Valor.Valor = MintValor




				Linea = ""
				Linea = Linea & FormateaCampo(.TipoReg)
				Linea = Linea & FormateaCampo(.Registros)
				Linea = Linea & FormateaCampo(.Valor)
				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Totales banco Colpatria
	''' </summary>
	''' <param name="Pbanco">!!!</param>
	''' <param name="PbytOrigen">!!!</param>
	''' <param name="PfechaTr">!!!</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub TotalesColpatria(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("TColpatria")
			With MiRegistro
				IntConsecutivo += 1
				.Secuencia.Valor = IntConsecutivo

				.TipoReg.Valor = "03"

				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor
				.Espacio1.Valor = ""



				Linea = ""
				Linea = Linea & FormateaCampo(.Secuencia)
				Linea = Linea & FormateaCampo(.TipoReg)
				Linea = Linea & FormateaCampo(.Registros)
				Linea = Linea & FormateaCampo(.Espacio1)
				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Totales banco Occidente
	''' </summary>
	''' <param name="Pbanco">!!!</param>
	''' <param name="PbytOrigen">!!!</param>
	''' <param name="PfechaTr">!!!</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub TotalesOccidente(ByVal Pbanco As String, ByVal PbytOrigen As Byte, ByVal PfechaTr As Date, ByVal PFechaApl As Date, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		Dim MintValor As Double
		Try


			MiRegistro = New DatosPlanoBancos("TOccidente")
			With MiRegistro
				'IntConsecutivo += 1
				.TipoReg.Valor = 3
				.Secuencia.Valor = 9999
				MintValor = Cl_FuncionesBD.RegistrosConsignacion(Origen, obj_variables_globales)
				.Registros.Valor = MintValor
				MintValor = Cl_FuncionesBD.ValorConsignacion(Origen, obj_variables_globales)
				MintValor = MintValor * 100
				.Valor.Valor = MintValor
				.Espacio1.Valor = 0



				Linea = ""
				Linea += FormateaCampo(.TipoReg)
				Linea += FormateaCampo(.Secuencia)

				Linea += FormateaCampo(.Registros)
				Linea += FormateaCampo(.Valor)
				Linea += FormateaCampo(.Espacio1)



				PPlano.WriteLine(Linea)
				PPlano.Flush()
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	''' <summary>
	''' Constructor de la clase
	''' </summary>
	''' <param name="PForma">Forma</param>
	''' <relation>Negocio</relation>
	''' <remarks></remarks>
	Public Sub New(PForma As Form)
		Forma1 = PForma
		FuncionesForms = New Cl_FuncionesForms(Forma1)
	End Sub
	''' <summary>
	''' Procesa consignación banco CorpBanca
	''' </summary>
	''' <param name="PTercero">!!!</param>
	''' <param name="PBanco">Banco</param>
	''' <param name="PEntidadF">Entidad</param>
	''' <param name="PTipoCuenta">Tipo cuenta</param>
	''' <param name="PCuenta">Cuenta</param>
	''' <param name="PTipoIdentificacion">Tipo indentificación</param>
	''' <param name="PIdentificacion">Identificación</param>
	''' <param name="PDv">!!!</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PReferencia">!!!</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PFechaApl">!!!</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PDireccion">!!!</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub ConsignacionCorpBanca(ByVal PTercero As String, ByVal PBanco As String, ByVal PEntidadF As String, ByVal PTipoCuenta As Byte, ByVal PCuenta As String, ByVal PTipoIdentificacion As String, ByVal PIdentificacion As String, ByVal PDv As String, ByVal PNombre As String, ByVal PValor As Double, ByVal PReferencia As String, ByVal PConcepto As String, ByVal PFechaApl As Date, PMail As String, PDireccion As String, ByVal PPlano As StreamWriter, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim VCodBanco As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoBancos
		MiRegistro = New DatosPlanoBancos("CorpBanca")
		VCodBanco = Cl_FuncionesBD.GetEntidadCodAch(PEntidadF, Cl_FuncionesBD.GetBancoCampoByte(PBanco, "IntAch", obj_variables_globales), 0, obj_variables_globales)


		With MiRegistro
			.NitBeneficiario.Valor = PIdentificacion
			.NombreBeneficiario.Valor = PNombre
			.CuentaBeneficiario.Valor = PCuenta
			.Valor.Valor = PValor
			.Valor2.Valor = 0
			.Observaciones.Valor = PConcepto
			Select Case PTipoIdentificacion
				Case "CC"
					.TipoIdBeneficiario.Valor = "01"
				Case "CE"
					.TipoIdBeneficiario.Valor = "02"
				Case "NI"
					.TipoIdBeneficiario.Valor = "03"
				Case "TI"
					.TipoIdBeneficiario.Valor = "04"
				Case Else
					.TipoIdBeneficiario.Valor = "01"

			End Select
			Select Case PTipoCuenta
				Case 1
					.TipoCuentaBeneficiario.Valor = "1"
				Case 2
					.TipoCuentaBeneficiario.Valor = "2"
			End Select
			.BancoCuentaBeneficiario.Valor = VCodBanco
			.Plazo.Valor = 1
			.ValidaId.Valor = 1


			Linea = ""


			Linea += FormateaCampo(.NitBeneficiario)
			Linea += FormateaCampo(.NombreBeneficiario)
			Linea += FormateaCampo(.CuentaBeneficiario)
			Linea += FormateaCampo(.Valor)
			Linea += FormateaCampo(.Valor2)
			Linea += FormateaCampo(.Observaciones)
			Linea += FormateaCampo(.TipoIdBeneficiario)
			Linea += FormateaCampo(.TipoCuentaBeneficiario)
			Linea += FormateaCampo(.BancoCuentaBeneficiario)
			Linea += FormateaCampo(.Plazo)
			Linea += FormateaCampo(.ValidaId)


			PPlano.WriteLine(Linea)
			PPlano.Flush()
		End With
	End Sub

	''' <summary>
	''' Establecer formato de impresión
	''' </summary>
	''' <remarks></remarks>
	Public Shared Sub EstablecerFormatoImpresion(ByVal PTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		Dim Pformato3 As Byte()
		'Reporte = New XtraReport
		Reporte = New InformeDocumentosHgi

		SubReporteAnexo = New SubInformeCartera
		Try

			'Formato 
			IntFormato = Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntFormatoFactura", obj_variables_globales)

			'Destino
			Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino", obj_variables_globales)
			'Separa Doc
			SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc", obj_variables_globales)

			'Informe Ppal
			ImprimeAnexo = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera", obj_variables_globales)
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato", obj_variables_globales)


			IntTipoFormato = 2


			If ImprimeAnexo Then
				'Subreporte Anexo
				Cl_VariablesGlobales.TipoAnexo(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera", obj_variables_globales)
				Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1", obj_variables_globales)
				Dim Pstrem3 As New MemoryStream(Pformato3)
				SubReporteAnexo.LoadLayout(Pstrem3)
			End If


			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Reporte.LoadLayout(Pstrem1)
			FormatoCargado = True

		Catch ex As ArgumentNullException
			FormatoCargado = True
		Catch ex As ThreadAbortException
			FormatoCargado = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Public Shared Function FormatoEmailDetallePlano() As String
		Dim StrHtml As String = "<div style='margin: 0px auto; max-width: 600px;'><table class='card' style='width: 100%; margin-top: 5%; border-radius: 0.1875rem; border: 1px solid rgba(0,0,0,.125); background-clip: border-box; background-color: #fff;' border='0' cellspacing='0' cellpadding='0' align='center'><tbody><tr><td style='direction: ltr; font-size: 0px; padding: 0 0 0 0; text-align: center;'><div class='mj-column-per-100 mj-outlook-group-fix' style='font-size: 0px; text-align: left; direction: ltr; display: inline-block; vertical-align: top; width: 100%;'><table border='0' width='100%' cellspacing='0' cellpadding='0'><tbody><tr><td style='vertical-align: top; padding: 0 0 0 0;'><table border='0' width='100%' cellspacing='0' cellpadding='0'><tbody><tr><td style='font-size: 0px; padding: 0px 0px 0px 0px; padding-right: 0px; padding-left: 0px; word-break: break-word;' align='center'><table role='presentation' border='0' width='100%' cellspacing='0' cellpadding='0'><tbody><tr><td style='background: transparent; font-size: 0px; padding: 3px 25px 3px 25px; word-break: break-word;' align='left'><div style='font-family: Arial, sans-serif; font-size: 13px; letter-spacing: normal; line-height: 1; text-align: left; color: #000000;'><p class='text-build-content' style='margin: 10px 0; margin-top: 10px; margin-bottom: 10px;' data-testid='omtUJtpjEO'><span style='font-family: Arial; font-size: 10px;'>{LogoEmpresa}</span></p></div></td></tr></tbody></table></td></tr><tr><td style='background: #8A8A8A; font-size: 0px; padding: 3px 25px 3px 25px; word-break: break-word; border: 1px solid rgba(0,0,0,0); background-clip: border-box;' align='justify'><div style='font-family: Arial, sans-serif; font-size: 13px; letter-spacing: normal; line-height: 19px; text-align: justify; color: #000000;'><p style='margin: 10px 0; text-align: center;'><span style='color: #ffffff;'><span style='font-size: 17px;'>{TituloNotificacion}</span></span></p></div></td></tr></tbody></table></td></tr></tbody></table></div></td></tr></tbody></table></div><div style='background: #f3f3f3; background-color: #f3f3f3; margin: 0px auto; max-width: 600px;'><table style='width: 100%; border-radius: 0.1875rem; border: 1px solid rgba(0,0,0,.125); background-clip: border-box; background-color: #fff;' border='0' cellspacing='0' cellpadding='0' align='center'><tbody><tr><td style='border: 0px solid #ffffff; direction: ltr; font-size: 0px; padding: 0px; text-align: center;'><div class='mj-column-per-100 mj-outlook-group-fix' style='font-size: 0px; text-align: left; direction: ltr; display: inline-block; vertical-align: middle; width: 100%;'><table border='0' width='100%' cellspacing='0' cellpadding='0'><tbody><tr><td style='vertical-align: middle; padding: 0 0 0 0;'><table border='0' width='100%' cellspacing='0' cellpadding='0'><tbody><tr><td style='font-size: 0px; padding: 16px 40px 0px 40px; word-break: break-word;' align='justify'><div style='font-family: Arial, sans-serif; font-size: 13px; letter-spacing: normal; line-height: 22px; text-align: justify; color: #000000;'><p style='margin: 10px 0;'>Se&ntilde;ores:<strong><br />{NombreCliente}</strong></p><p style='margin: 10px 0;'>&nbsp;</p><p style='margin: 10px 0;'>Estamos informando la realizaci&oacute;n del siguiente pago:</p><p style='margin: 10px 0;'><strong><br />Cuenta:</strong> {CuentaNumero}<br /><strong>Banco:</strong> {PagoBanco}&nbsp;<br /><strong>Valor:</strong> {PagoValor}<br />{PagoDocumento} {PagoConcepto}</p><p style='margin: 10px 0;'>&nbsp;</p><p>&nbsp;</p><p style='text-align: center;'>Cordialmente,<br />{EmpresaNombre}<br />{EmpresaContacto}</p></div></td></tr><tr><td style='font-size: 0px; padding: 20px 40px 20px 40px; word-break: break-word;' align='justify'><div style='font-family: Arial, sans-serif; font-size: 13px; letter-spacing: normal; line-height: 22px; text-align: justify; color: #000000;'><p style='line-height: 15px; margin: 10px 0;'><span style='color: #999999;'><span style='font-size: 10px;'>El contenido de este documento y/o sus anexos son para uso exclusivo de su destinatario intencional y puede contener Informaci&oacute;n legalmente protegida por ser privilegiada o confidencial. Si usted no es el destinatario intencional de este documento por favor Inf&oacute;rmenos de inmediato y elimine el documento y sus anexos. Igualmente cualquier retenci&oacute;n, revisi&oacute;n no autorizada, distribuci&oacute;n, divulgaci&oacute;n, reenv&oacute;o, copia, impresi&oacute;n, reproducci&oacute;n, o uso indebido de este documento y/o sus anexos, est&oacute; estrictamente prohibida y sancionada legalmente. Agradecemos su atenci&oacute;n</span></span></p></div></td></tr></tbody></table></td></tr></tbody></table></div></td></tr></tbody></table></div>"

		Return StrHtml
	End Function


End Class

