Option Explicit On
Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array
Imports System.IO


''' <summary>
''' Declaración de variables para la estructura
''' </summary>
''' <relation>Datos</relation>
''' <remarks></remarks>
Public Structure Tipo1
	Dim Tipo As CampoPlano
	''' <summary>
	''' Obligatorio. Lo genera automáticamente el operadorde información. 1. Electrónica,2. Asistida
	''' </summary>
	''' <remarks></remarks>
	Dim ModoPlanilla As CampoPlano
	Dim Secuencia As CampoPlano
	Dim Nombre As CampoPlano
	Dim TipoDoc As CampoPlano
	Dim Identificacion As CampoPlano
	Dim Dv As CampoPlano
	Dim TipoPlanilla As CampoPlano
	Dim NroPlanilla As CampoPlano
	Dim FechaPagoPlanilla As CampoPlano
	Dim FormaPres As CampoPlano
	Dim CodSucursal As CampoPlano
	Dim NomSucursal As CampoPlano
	Dim CodArp As CampoPlano
	Dim PerPago As CampoPlano
	Dim PerPagoSalud As CampoPlano
	Dim NRadicacion As CampoPlano
	Dim FechaPago As CampoPlano
	Dim TotEmpleados As CampoPlano
	Dim TotNomina As CampoPlano
	Dim TipoAportante As CampoPlano
	Dim CodOperador As CampoPlano

	''' <summary>
	''' Asigna el formato a las variables de la estructura
	''' </summary>
	''' <param name="PTipo">1</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Sub New(ByVal PTipo As Byte)
		Select Case PTipo
			Case 1
				Tipo.Tamano = 2
				Tipo.Relleno = 0
				Tipo.Alin = 1
				ModoPlanilla.Tamano = 1
				Secuencia.Tamano = 4
				Secuencia.Relleno = 0
				Secuencia.Alin = 1

				Nombre.Tamano = 200
				TipoDoc.Tamano = 2
				Identificacion.Tamano = 16
				Dv.Tamano = 1
				TipoPlanilla.Tamano = 1
				NroPlanilla.Tamano = 10
				'NroPlanilla.Relleno = 0
				'NroPlanilla.Alin = 1

				FechaPagoPlanilla.Tamano = 10
				FormaPres.Tamano = 1
				CodSucursal.Tamano = 10
				NomSucursal.Tamano = 40
				CodArp.Tamano = 6
				PerPago.Tamano = 7
				PerPagoSalud.Tamano = 7
				NRadicacion.Tamano = 10
				NRadicacion.Relleno = 0
				NRadicacion.Alin = 1
				FechaPago.Tamano = 10
				TotEmpleados.Tamano = 5
				TotEmpleados.Relleno = 0
				TotEmpleados.Alin = 1

				TotNomina.Tamano = 12
				TotNomina.Relleno = 0
				TotNomina.Alin = 1


				TipoAportante.Tamano = 2
				TipoAportante.Relleno = 0
				TipoAportante.Alin = 1
				CodOperador.Tamano = 2
				CodOperador.Relleno = 0
				CodOperador.Alin = 1



		End Select
	End Sub

End Structure

''' <summary>
''' Declaración de variables para la estructura
''' </summary>
''' <relation>Datos</relation>
''' <remarks></remarks>
Public Structure Tipo2
	Dim Tipo As CampoPlano
	Dim Secuencia As CampoPlano
	Dim TipoDoc As CampoPlano
	Dim Identificacion As CampoPlano
	Dim TipoCotizante As CampoPlano
	Dim SubTipoCotizante As CampoPlano
	Dim Extranjero As CampoPlano
	Dim Colombiano As CampoPlano
	Dim Departamento As CampoPlano
	Dim Muncipio As CampoPlano
	Dim PApellido As CampoPlano
	Dim SApellido As CampoPlano
	Dim PNombre As CampoPlano
	Dim SNombre As CampoPlano
	Dim Ing As CampoPlano
	Dim Ret As CampoPlano
	Dim Tde As CampoPlano
	Dim Tae As CampoPlano
	Dim Tdp As CampoPlano
	Dim Tap As CampoPlano
	Dim Vsp As CampoPlano
	Dim Vte As CampoPlano
	Dim Vst As CampoPlano
	Dim Sln As CampoPlano
	Dim Ige As CampoPlano
	Dim Lma As CampoPlano
	Dim Vac As CampoPlano
	Dim Avp As CampoPlano
	Dim Vct As CampoPlano
	Dim Irp As CampoPlano
	Dim CodAfp As CampoPlano
	Dim CodAfpT As CampoPlano
	Dim CodEps As CampoPlano
	Dim CodEpsT As CampoPlano
	Dim CodCcf As CampoPlano
	Dim DiasCotP As CampoPlano
	Dim DiasCotS As CampoPlano
	Dim DiasCotRp As CampoPlano
	Dim DiasCotPF As CampoPlano
	Dim SalBasico As CampoPlano
	Dim SalIntegral As CampoPlano
	Dim IbcP As CampoPlano
	Dim IbcS As CampoPlano
	Dim IbcRp As CampoPlano
	Dim IbcCCF As CampoPlano
	Dim TarP As CampoPlano
	Dim CotP As CampoPlano
	Dim ApoVolCotP As CampoPlano
	Dim ApoVolEmpP As CampoPlano

	Dim TotCotApoP As CampoPlano
	Dim ApoFsP As CampoPlano
	Dim ApoFsPSub As CampoPlano
	Dim NoRetApoVP As CampoPlano
	Dim TarS As CampoPlano
	Dim CotS As CampoPlano
	Dim UpcAd As CampoPlano
	Dim NroAutIEG As CampoPlano
	Dim VrIEG As CampoPlano
	Dim NroAutLM As CampoPlano
	Dim VrILM As CampoPlano
	Dim TarRp As CampoPlano
	Dim CodCt As CampoPlano
	Dim CotRP As CampoPlano
	Dim TarCc As CampoPlano
	Dim CotCc As CampoPlano
	Dim TarSena As CampoPlano
	Dim CotSena As CampoPlano
	Dim TarIcbf As CampoPlano
	Dim CotIcbf As CampoPlano
	Dim TarEsap As CampoPlano
	Dim CotEsap As CampoPlano
	Dim TarMen As CampoPlano
	Dim CotMen As CampoPlano
	Dim TDRUpc As CampoPlano
	Dim NIDRUpc As CampoPlano
	Dim ExoneracionParaf As CampoPlano
	'Código de la administradora de Riesgos Laborales a la cual pertenece el afiliado 
	Dim CodAdminRP As CampoPlano
	'Clase de riesgo en la que se encuentra el afiliado 
	Dim ClaseRP As CampoPlano
	'Indicador tarifa especial pensiones 
	Dim TarEP As CampoPlano
	Dim FecIngreso As CampoPlano
	Dim FecRetiro As CampoPlano
	Dim FecIniVSP As CampoPlano
	Dim FecIniSLN As CampoPlano
	Dim FecFinSLN As CampoPlano
	Dim FecIniIGE As CampoPlano
	Dim FecFinIGE As CampoPlano
	Dim FecIniLMA As CampoPlano
	Dim FecFinLMA As CampoPlano
	Dim FecIniVAC_LR As CampoPlano
	Dim FecFinVAC_LR As CampoPlano
	Dim FecIniVCT As CampoPlano
	Dim FecFinVCT As CampoPlano
	Dim FecIniIRL As CampoPlano
	Dim FecFinIRL As CampoPlano
	Dim IBC_Otros As CampoPlano
	Dim HoraLab As CampoPlano
	Dim ActividadEcoRiesgos As CampoPlano
	''' <summary>
	''' Fecha radicación en el exterior
	''' </summary>
	''' <remarks></remarks>
	Dim FecRadExt As CampoPlano


	''' <summary>
	''' Asigna el formato a las variables de la estructura
	''' </summary>
	''' <param name="PTipo">1</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Sub New(ByVal PTipo As Byte)
		Select Case PTipo
			Case 1
				Tipo.Tamano = 2
				Tipo.Relleno = 0
				Tipo.Alin = 1
				Secuencia.Tamano = 5
				Secuencia.Relleno = 0
				Secuencia.Alin = 1
				TipoDoc.Tamano = 2
				Identificacion.Tamano = 16
				TipoCotizante.Tamano = 2
				TipoCotizante.Relleno = 0
				TipoCotizante.Alin = 1
				SubTipoCotizante.Tamano = 2
				SubTipoCotizante.Relleno = 0
				SubTipoCotizante.Alin = 1
				Extranjero.Tamano = 1
				Colombiano.Tamano = 1
				Departamento.Tamano = 2
				Departamento.Relleno = 0
				Departamento.Alin = 1
				Muncipio.Tamano = 3
				Muncipio.Relleno = 0
				Muncipio.Alin = 1
				PApellido.Tamano = 20
				SApellido.Tamano = 30
				PNombre.Tamano = 20
				SNombre.Tamano = 30
				Ing.Tamano = 1
				Ret.Tamano = 1
				Tde.Tamano = 1
				Tae.Tamano = 1
				Tdp.Tamano = 1
				Tap.Tamano = 1
				Vsp.Tamano = 1
				Vte.Tamano = 1
				Vst.Tamano = 1
				Sln.Tamano = 1
				Ige.Tamano = 1
				Lma.Tamano = 1
				Vac.Tamano = 1
				Avp.Tamano = 1
				Vct.Tamano = 1
				Irp.Tamano = 2
				Irp.Relleno = 0
				Irp.Alin = 1
				CodAfp.Tamano = 6
				CodAfpT.Tamano = 6
				CodEps.Tamano = 6
				CodEpsT.Tamano = 6
				CodCcf.Tamano = 6
				DiasCotP.Tamano = 2
				DiasCotP.Relleno = 0
				DiasCotP.Alin = 1
				DiasCotS.Tamano = 2
				DiasCotS.Relleno = 0
				DiasCotS.Alin = 1
				DiasCotRp.Tamano = 2
				DiasCotRp.Relleno = 0
				DiasCotRp.Alin = 1
				DiasCotPF.Tamano = 2
				DiasCotPF.Relleno = 0
				DiasCotPF.Alin = 1
				SalBasico.Tamano = 9
				SalBasico.Relleno = 0
				SalBasico.Alin = 1
				SalIntegral.Tamano = 1
				IbcP.Tamano = 9
				IbcP.Relleno = 0
				IbcP.Alin = 1
				IbcS.Tamano = 9
				IbcS.Relleno = 0
				IbcS.Alin = 1
				IbcRp.Tamano = 9
				IbcRp.Relleno = 0
				IbcRp.Alin = 1
				IbcCCF.Tamano = 9
				IbcCCF.Relleno = 0
				IbcCCF.Alin = 1
				TarP.Tamano = 7
				TarP.Relleno = 0
				TarP.Alin = 0
				CotP.Tamano = 9
				CotP.Relleno = 0
				CotP.Alin = 1
				ApoVolCotP.Tamano = 9
				ApoVolCotP.Relleno = 0
				ApoVolCotP.Alin = 1
				ApoVolEmpP.Tamano = 9
				ApoVolEmpP.Relleno = 0
				ApoVolEmpP.Alin = 1
				TotCotApoP.Tamano = 9
				TotCotApoP.Relleno = 0
				TotCotApoP.Alin = 1
				ApoFsP.Tamano = 9
				ApoFsP.Relleno = 0
				ApoFsP.Alin = 1
				ApoFsPSub.Tamano = 9
				ApoFsPSub.Relleno = 0
				ApoFsPSub.Alin = 1
				NoRetApoVP.Tamano = 9
				NoRetApoVP.Relleno = 0
				NoRetApoVP.Alin = 1
				TarS.Tamano = 7
				TarS.Relleno = 0
				TarS.Alin = 0
				CotS.Tamano = 9
				CotS.Relleno = 0
				CotS.Alin = 1
				UpcAd.Tamano = 9
				UpcAd.Relleno = 0
				UpcAd.Alin = 1
				NroAutIEG.Tamano = 15
				VrIEG.Tamano = 9
				VrIEG.Relleno = 0
				VrIEG.Alin = 1
				NroAutLM.Tamano = 15
				VrILM.Tamano = 9
				VrILM.Relleno = 0
				VrILM.Alin = 1
				TarRp.Tamano = 9
				TarRp.Relleno = 0
				TarRp.Alin = 0
				CodCt.Tamano = 9
				CodCt.Relleno = 0
				CodCt.Alin = 1
				CotRP.Tamano = 9
				CotRP.Relleno = 0
				CotRP.Alin = 1
				TarCc.Tamano = 7
				TarCc.Relleno = 0
				TarCc.Alin = 0
				CotCc.Tamano = 9
				CotCc.Relleno = 0
				CotCc.Alin = 1
				TarSena.Tamano = 7
				TarSena.Relleno = 0
				TarSena.Alin = 0
				CotSena.Tamano = 9
				CotSena.Relleno = 0
				CotSena.Alin = 1
				TarIcbf.Tamano = 7
				TarIcbf.Relleno = 0
				TarIcbf.Alin = 0
				CotIcbf.Tamano = 9
				CotIcbf.Relleno = 0
				CotIcbf.Alin = 1
				TarEsap.Tamano = 7
				TarEsap.Relleno = 0
				TarEsap.Alin = 0
				CotEsap.Tamano = 9
				CotEsap.Relleno = 0
				CotEsap.Alin = 1
				TarMen.Tamano = 7
				TarMen.Relleno = 0
				TarMen.Alin = 0
				CotMen.Tamano = 9
				CotMen.Relleno = 0
				CotMen.Alin = 1
				TDRUpc.Tamano = 2
				NIDRUpc.Tamano = 16
				ExoneracionParaf.Tamano = 1

				CodAdminRP.Tamano = 6
				ClaseRP.Tamano = 1
				TarEP.Tamano = 1
				FecIngreso.Tamano = 10
				FecRetiro.Tamano = 10
				FecIniVSP.Tamano = 10
				FecIniSLN.Tamano = 10
				FecFinSLN.Tamano = 10
				FecIniIGE.Tamano = 10
				FecFinIGE.Tamano = 10
				FecIniLMA.Tamano = 10
				FecFinLMA.Tamano = 10
				FecIniVAC_LR.Tamano = 10
				FecFinVAC_LR.Tamano = 10
				FecIniVCT.Tamano = 10
				FecFinVCT.Tamano = 10
				FecIniIRL.Tamano = 10
				FecFinIRL.Tamano = 10
				IBC_Otros.Tamano = 9
				IBC_Otros.Relleno = 0
				IBC_Otros.Alin = 1
				HoraLab.Tamano = 3
				HoraLab.Relleno = 0
				HoraLab.Alin = 1
				FecRadExt.Tamano = 10
		End Select
	End Sub

End Structure

''' <summary>
''' Declaración de variables para la estructura
''' </summary>
''' <relation>Datos</relation>
''' <remarks></remarks>
Public Structure Tipo4
	Dim Tipo As CampoPlano
	Dim Secuencia As CampoPlano
	Dim CodEps As CampoPlano
	Dim NitEps As CampoPlano
	Dim DvEps As CampoPlano
	Dim VrTotCotO As CampoPlano
	Dim VrTotUpcA As CampoPlano
	Dim NumAutPI As CampoPlano
	Dim VrTotIncP As CampoPlano
	Dim NumAutLmD As CampoPlano
	Dim VrTotLmP As CampoPlano
	Dim VrNetoApo As CampoPlano
	Dim DiasMora As CampoPlano
	Dim VrIntMCo As CampoPlano
	Dim VrIntMUpc As CampoPlano
	Dim SubApCo As CampoPlano
	Dim SubApUpc As CampoPlano
	Dim NumForU As CampoPlano
	Dim VrSFPACO As CampoPlano
	Dim VrSFPAUA As CampoPlano
	Dim TotPagCO As CampoPlano
	Dim TotPagUpc As CampoPlano
	Dim TotPag As CampoPlano
	Dim VrFosyga As CampoPlano
	Dim TotAfil As CampoPlano

	''' <summary>
	''' Asigna el formato a las variables de la estructura
	''' </summary>
	''' <param name="PTipo">1</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Sub New(ByVal PTipo As Byte)
		Select Case PTipo
			Case 1
				Tipo.Tamano = 2
				Tipo.Relleno = 0
				Tipo.Alin = 1
				Secuencia.Tamano = 5
				Secuencia.Relleno = 0
				Secuencia.Alin = 1

				CodEps.Tamano = 6
				NitEps.Tamano = 16
				DvEps.Tamano = 1
				DvEps.Relleno = 0
				DvEps.Alin = 1
				VrTotCotO.Tamano = 10
				VrTotCotO.Relleno = 0
				VrTotCotO.Alin = 1
				VrTotUpcA.Tamano = 10
				VrTotUpcA.Relleno = 0
				VrTotUpcA.Alin = 1
				NumAutPI.Tamano = 15
				VrTotIncP.Tamano = 10
				VrTotIncP.Relleno = 0
				VrTotIncP.Alin = 1
				NumAutLmD.Tamano = 15
				VrTotLmP.Tamano = 10
				VrTotLmP.Relleno = 0
				VrTotLmP.Alin = 1
				VrNetoApo.Tamano = 10
				VrNetoApo.Relleno = 0
				VrNetoApo.Alin = 1
				DiasMora.Tamano = 4
				DiasMora.Relleno = 0
				DiasMora.Alin = 1
				VrIntMCo.Tamano = 10
				VrIntMCo.Relleno = 0
				VrIntMCo.Alin = 1
				VrIntMUpc.Tamano = 10
				VrIntMUpc.Relleno = 0
				VrIntMUpc.Alin = 1
				SubApCo.Tamano = 10
				SubApCo.Relleno = 0
				SubApCo.Alin = 1
				SubApUpc.Tamano = 10
				SubApUpc.Relleno = 0
				SubApUpc.Alin = 1
				NumForU.Tamano = 10
				NumForU.Relleno = 0
				NumForU.Alin = 1
				VrSFPACO.Tamano = 10
				VrSFPACO.Relleno = 0
				VrSFPACO.Alin = 1
				VrSFPAUA.Tamano = 10
				VrSFPAUA.Relleno = 0
				VrSFPAUA.Alin = 1
				TotPagCO.Tamano = 10
				TotPagCO.Relleno = 0
				TotPagCO.Alin = 1
				TotPagUpc.Tamano = 10
				TotPagUpc.Relleno = 0
				TotPagUpc.Alin = 1
				TotPag.Tamano = 10
				TotPag.Relleno = 0
				TotPag.Alin = 1
				VrFosyga.Tamano = 10
				VrFosyga.Relleno = 0
				VrFosyga.Alin = 1
				TotAfil.Tamano = 6
				TotAfil.Relleno = 0
				TotAfil.Alin = 1


		End Select
	End Sub

End Structure

''' <summary>
''' Declaración de variables para la estructura
''' </summary>
''' <relation>Datos</relation>
''' <remarks></remarks>
Public Structure Tipo5
	Dim Tipo As CampoPlano
	Dim Secuencia As CampoPlano
	Dim CodArp As CampoPlano
	Dim NitArp As CampoPlano
	Dim DvArp As CampoPlano
	Dim VrTotCot As CampoPlano
	Dim NumAutPI As CampoPlano
	Dim VrIncPag As CampoPlano
	Dim VrApoPagOs As CampoPlano
	Dim VrNACot As CampoPlano
	Dim NumDiasMora As CampoPlano
	Dim VrInTMora As CampoPlano
	Dim SubApoCot As CampoPlano
	Dim NumForU As CampoPlano
	Dim VrSalFavPant As CampoPlano
	Dim TotPag As CampoPlano
	Dim FonRP As CampoPlano
	Dim TotAfil As CampoPlano

	''' <summary>
	''' Asigna el formato a las variables de la estructura
	''' </summary>
	''' <param name="PTipo">1</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Sub New(ByVal PTipo As Byte)
		Select Case PTipo
			Case 1
				Tipo.Tamano = 2
				Tipo.Relleno = 0
				Tipo.Alin = 1
				Secuencia.Tamano = 5
				Secuencia.Relleno = 0
				Secuencia.Alin = 1
				CodArp.Tamano = 6
				NitArp.Tamano = 16
				DvArp.Tamano = 1
				DvArp.Relleno = 0
				DvArp.Alin = 1
				VrTotCot.Tamano = 10
				VrTotCot.Relleno = 0
				VrTotCot.Alin = 1
				NumAutPI.Tamano = 15
				VrIncPag.Tamano = 10
				VrIncPag.Relleno = 0
				VrIncPag.Alin = 1
				VrApoPagOs.Tamano = 10
				VrApoPagOs.Relleno = 0
				VrApoPagOs.Alin = 1
				VrNACot.Tamano = 10
				VrNACot.Relleno = 0
				VrNACot.Alin = 1
				NumDiasMora.Tamano = 4
				NumDiasMora.Relleno = 0
				NumDiasMora.Alin = 1
				VrInTMora.Tamano = 10
				VrInTMora.Relleno = 0
				VrInTMora.Alin = 1
				SubApoCot.Tamano = 10
				SubApoCot.Relleno = 0
				SubApoCot.Alin = 1
				NumForU.Tamano = 10
				NumForU.Relleno = 0
				NumForU.Alin = 1
				VrSalFavPant.Tamano = 10
				VrSalFavPant.Relleno = 0
				VrSalFavPant.Alin = 1
				TotPag.Tamano = 10
				TotPag.Relleno = 0
				TotPag.Alin = 1
				FonRP.Tamano = 10
				FonRP.Relleno = 0
				FonRP.Alin = 1
				TotAfil.Tamano = 6
				TotAfil.Relleno = 0
				TotAfil.Alin = 1


		End Select
	End Sub

End Structure




Public Class FrmPlanillaUnica
	Public FuncionesForms As New Cl_FuncionesForms(Me)
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Dim Strsql As String
	Public cmdEmpleados As New Cl_EjecutarSQL
	Public cmdEps As New Cl_EjecutarSQL
	Public cmdArp As New Cl_EjecutarSQL
	Private CtrlForma As Ctrl_FrmPlanillaUnica
	Public Ley1429 As Byte
	Public Ley1604 As Byte
	Public FechaPP As String
	Public NroSalariosEPpF As Integer = 10

	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Ley1429 = Cl_FuncionesBD.GetEmpresaCampoByte("IntLey1429")
		Ley1604 = Cl_FuncionesBD.GetEmpresaCampoByte("IntLey1604")
		FechaPP = Cl_FuncionesBD.GetEmpresaCampoString("DatFechaExoneracion")
		Cl_FuncionesForms.CentrarForma(Me)
		CtrlForma = New Ctrl_FrmPlanillaUnica(Me)
		With CboTipoPlanilla
			'.DataBindings.Add("EditValue", LECTOR, "TipoId")
			.Properties.DisplayMember = "Descripcion"
			.Properties.DisplayMember = "Codigo"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoPlanilla")
			.Inicializa1()

		End With
		CboTipoPlanilla.EditValue = "E"
		'        ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.Ruta & "\Planilla" & Cl_FuncionesFecha.Mes2Periodo(Cl_VariablesGlobales.MesActual) & ".Txt"
		CtrlForma.LeerDetalle(True)

	End Sub



	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Private Sub Grupo_TeclaEnter(ByVal Sender As Object)
		CtrlForma.LeerDetalle(True)
	End Sub

	Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click

		Dim PEditar As Boolean = True
		Try
			CtrlForma.GenerarPlanillaU4()
			CtrlForma.GenerarPlanillaU5()
			CtrlForma.EscribePlano(PEditar, ArcArchivo.TxtArchivo.Text)
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub


	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
		If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
			Exit Sub
		End If


		If Cl_FuncionesForms.MensajeInterrogacion("Esta Seguro de Cargar la Planilla?  Se Eliminaran Todos los cambios Realizados a la Planilla Actual", False) = DialogResult.No Then
			Exit Sub
		End If
		Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Datos ... ", True, False)

		CtrlForma.GenerarPlanillaU()
		Cl_Funciones.PararBarraProgreso()
		Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Incapacidades ... ", True, False)
		CtrlForma.NovedadesPlanillaULector()
		CtrlForma.NovedadesPlanillaUCambios()
		Cl_Funciones.PararBarraProgreso()
		Cl_Funciones.IniciarBarrarProgreso(" ... Calculando Aportes ... ", True, False)
		CtrlForma.GenerarPlanillaU4()
		CtrlForma.GenerarPlanillaU5()
		CtrlForma.NovedadesUGPP(False)
		CtrlForma.ValidacionTopeIBC()
		CtrlForma.LeerDetalle(True)
		Cl_Funciones.PararBarraProgreso()

	End Sub

	Private Sub CmdCalcular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCalcular.Click
		Cl_Funciones.IniciarBarrarProgreso(" ... Liquidando ... ", True, False)
		Try
			CtrlForma.CalculaAportes()
			CtrlForma.GenerarPlanillaU4()
			CtrlForma.GenerarPlanillaU5()
			CtrlForma.EliminaRegistroCero()
			CtrlForma.LeerDetalle(True)
		Catch ex As Exception

		End Try

		Cl_Funciones.PararBarraProgreso()
	End Sub
	Private Sub CboDetalle_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboDetalle1.SelectedIndexChanged
		CtrlForma.LeerDetalle(True)
	End Sub


	Private Sub XCargarVacaciones(ByVal PFechaI As Date, ByVal PFechaF As Date)
		Dim Strsql As String = ""
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim Dias As Integer



		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As DataTable
		Dim j As Integer
		Dim Empleado As String
		Dim PagaRP As Byte
		PagaRP = 0




		Strsql = "Select StrEmpleado as Empleado" & vbCrLf
		Strsql += ",min(DatFechaInicialD) AS FechaInicial"
		Strsql += ",max(DatFechaFinalD) AS FechaFinal"
		'Strsql += ",Sum(IntDiasAcumulados) AS DiasAcumulados"
		'Strsql += ",Sum(IntDiasDisfrutados) AS DiasDisfrutados"
		'Strsql += ",Sum(IntDiasPendientes) AS DiasPendientes"
		Strsql += ",min(DatFechaInicialD) AS FechaInicialD"
		Strsql += ",max(DatFechaFinalD) AS FechaFinalD"
		Strsql += ",Sum(IntValorDis) AS Valor" & vbCrLf
		Strsql += "From TblVacacionesDet" & vbCrLf
		Strsql += "Inner Join TblEmpleados on  TblVacacionesDet.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "WHERE DatFechaInicialD BETWEEN '" & PFechaI & "' AND '" & PFechaF & "'" & vbCrLf
		Strsql += "OR DatFechaFinalD BETWEEN '" & PFechaI & "' AND '" & PFechaF & "'" & vbCrLf
		Strsql += "GROUP BY TblVacacionesDet.StrEmpleado" & vbCrLf



		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j)("Empleado")
			If Empleado = "71789743" Then
				j = j

			End If

			PrdatFechaI = Dt.Rows(j)("FechaInicial")
			PrdatFechaF = Dt.Rows(j)("FechaFinal")
			If Cl_FuncionesFecha.Mes(PrdatFechaI) = Cl_FuncionesFecha.Mes(PrdatFechaF) Then
				Dias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PrdatFechaF, 0)
			Else

				If Cl_FuncionesFecha.Mes(PrdatFechaI) = Cl_VariablesGlobales.MesActual Then
					Dias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PFechaF, 0)
				Else
					Dias = Cl_FuncionesFecha.DiasEntreFechasMes(PFechaI, PrdatFechaF, 0)

				End If
			End If
			If Dias > 0 And PagaRP = 0 Then
				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "Set Vac = 'X'" & vbCrLf
				Strsql += ",IntNovedad = 1"
				Strsql += ",IntDiasCotRP = IntDiasCotRP - " & Dias & vbCrLf
				Strsql += ",IntIbcRp = IntIbcRp - IntIbcRp / 30 * " & Dias & vbCrLf
				Strsql += "Where StrEmpleado = '" & Empleado & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "set IntDiasCotRP = 0" & vbCrLf
				Strsql += "Where StrEmpleado = '" & Empleado & "'" & vbCrLf
				Strsql += "And IntDiasCotRP < 0" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)



				Strsql = "Update TblPlu2" & vbCrLf
				Strsql += "set IntDiasCotRP = 30 - " & Dias & vbCrLf
				Strsql += "Where StrEmpleado = '" & Empleado & "'" & vbCrLf
				'Strsql += "And IntDiasCotRP < 0" & vbCrLf
				'Cl_Funciones.EjecutaInstruccion(StrSql, 1)


			End If


			'Cl_Funciones.EjecutaInstruccion(StrSql, 1)




		Next

	End Sub
	Private Sub CboTipoPlanilla_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboTipoPlanilla.EditValueChanged
		TxtPlanilla.Visible = False
		TxtPlanilla.Text = "0"
		Select Case CboTipoPlanilla.EditValue
			Case "A", "N", "F"
				'TxtPlanilla.Visible = True
			Case Else
				TxtPlanilla.Text = "0"
		End Select
		ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\Planilla" & CboTipoPlanilla.EditValue & "_" & Cl_VariablesGlobales.AgnoActual & "-" & Cl_FuncionesFecha.Mes2Periodo(Cl_VariablesGlobales.MesActual) & ".Txt"
		CtrlForma.LeerDetalle(True)
	End Sub
	Private Sub DgrEmpleados_Actualizar(ByVal sender As Object) Handles DgrEmpleados.Actualizar
		CtrlForma.LeerDetalle(True)
	End Sub
	Private Sub DgrEmpleados_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrEmpleados.CambiaColumna
		Try
			Dim Total As Double
			With DgrEmpleados.GridView1
				If Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoAportante") <> "5" Then
					Total = CDbl(.GetRowCellValue(.FocusedRowHandle, "CotP")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "ApoFspSSol")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "ApoFspSSub")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotS")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotRP")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotCC")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotIcbf")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotSena")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotEsap")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotMen"))
				Else
					Total = CDbl(.GetRowCellValue(.FocusedRowHandle, "CotP")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "ApoFspSSol")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "ApoFspSSub")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotS")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotRP")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotCC")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotIcbf")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotSena")) + CDbl(.GetRowCellValue(.FocusedRowHandle, "CotEsap"))
				End If

				.SetRowCellValue(.FocusedRowHandle, "Total", Total)
			End With
		Catch ex As Exception
		End Try
	End Sub
	Private Sub DgrEmpleados_Guardar(ByVal sender As Object) Handles DgrEmpleados.Guardar
		cmdEmpleados.GrabarGrid()
		CtrlForma.LeerDetalle(True)
	End Sub
	Private Sub DgrEps_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrEps.CambiaFila, DgrArp.CambiaFila
		Try
			With sender
				TblFondo.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Fondo")
			End With
		Catch ex As Exception

		End Try

	End Sub
	Private Sub DgrEps_Guardar(ByVal sender As Object) Handles DgrEps.Guardar
		cmdEps.GrabarGrid()
	End Sub
	Private Sub DgrArp_Guardar(ByVal sender As Object) Handles DgrArp.Guardar
		cmdArp.GrabarGrid()
	End Sub
	Private Sub DgrArp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrArp.Click

	End Sub
	Private Sub DgrEmpleados_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrEmpleados.ValidatingEditor
		Dim Respuesta As Byte = 0
		Dim PStrValor As String
		Dim Campo As String
		Dim PintColumna As Integer
		Dim Mensaje As String = ""

		Try
			Respuesta = 0
			PStrValor = e.Value
			If PStrValor Is Nothing Then
				Exit Sub
			End If
			PintColumna = DgrEmpleados.GridView1.FocusedColumn.AbsoluteIndex
			Campo = LCase(DgrEmpleados.GridView1.Columns(PintColumna).FieldName)
			ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
			If Respuesta = 1 Then
				With DgrEmpleados.GridView1
					.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				End With
			End If
			If Respuesta = 2 Then
				e.ErrorText = Mensaje
				e.Valid = False
			End If
			'With DgrEmpleados.GridView1
			'    Total = .GetRowCellValue(.FocusedRowHandle, "CotP") + .GetRowCellValue(.FocusedRowHandle, "ApoFspSSol") + .GetRowCellValue(.FocusedRowHandle, "ApoFspSSub") + .GetRowCellValue(.FocusedRowHandle, "CotS") + .GetRowCellValue(.FocusedRowHandle, "CotRp") + .GetRowCellValue(.FocusedRowHandle, "CotCC") + .GetRowCellValue(.FocusedRowHandle, "CotIcbf") + .GetRowCellValue(.FocusedRowHandle, "CotSena") + .GetRowCellValue(.FocusedRowHandle, "CotEsap") + .GetRowCellValue(.FocusedRowHandle, "CotMen")
			'    .SetRowCellValue(.FocusedRowHandle, "Total", Total)
			'End With

			DgrEmpleados.ActualizoColumna = True
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
		Dim Empleado As String = ""
		Dim Valida As Boolean



		Valida = False
		'PValid = True
		Try

			With DgrEmpleados.GridView1
				Try
					Empleado = .GetRowCellValue(.FocusedRowHandle, "Empleado")
				Catch ex As Exception

				End Try

			End With

			Select Case LCase(PstrCampo)
				Case "empleado"
					With DgrEmpleados.GridView1
						Empleado = PValor
						If PValid Then

							If PValid Then




								If Respuesta = 0 Then
									.SetRowCellValue(.FocusedRowHandle, "Nombre", Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "strNombre"))



								End If
							End If
						End If

					End With

			End Select
			With DgrEmpleados.GridView1
				If Len(Empleado) = 0 Then
					.FocusedColumn = .Columns("Empleado")
					Valida = False
					Return Valida
					Exit Function

				End If
			End With
			If PactivarError Then
				With DgrEmpleados.GridView1
					Select Case Respuesta
						Case 1
							.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
						Case 2
							.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
							' .FocusedColumn = .Columns(PstrCampo)
							'.Focus()

					End Select
				End With

			End If
			If PValid = False Then

				Valida = False

			End If

			Return Valida
		Catch ex As Exception
			Return False
		End Try

	End Function
	Private Sub TblCCosto_TeclaEnter(Sender As Object) Handles TblCCosto1.TeclaEnter
		CtrlForma.LeerDetalle(True)
	End Sub
	Private Sub TblCCosto1_Load(sender As Object, e As EventArgs) Handles TblCCosto1.Load

	End Sub
	Private Sub CmdActualizarDatos_Click(sender As Object, e As EventArgs) Handles CmdActualizarDatos.Click
		Cl_Funciones.IniciarBarrarProgreso(" ... Actualizando Datos ... ", True, False)

		CtrlForma.NovedadesUGPP(True)

		Cl_Funciones.PararBarraProgreso()
	End Sub
	Private Sub CboSucursal_TeclaEnter(Sender As Object) Handles CboSucursal.TeclaEnter
		CtrlForma.LeerDetalle(True)
	End Sub

	Private Sub TblSubCCosto_TeclaEnter(Sender As Object) Handles TblSubCCosto.TeclaEnter
		CtrlForma.LeerDetalle(True)
	End Sub

	Private Sub TblEmpleados_TeclaEnter(Sender As Object) Handles TblEmpleados.TeclaEnter
		CtrlForma.LeerDetalle(True)
	End Sub

	Private Sub ChkSucursalGeneral_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSucursalPlano.CheckedChanged

		If ChkSucursalPlano.Checked Then
			'CmdActualizarDatos.Location = New Point(608, 351)
			ChkSucursalPlano.Location = New Point(613, 392)
		Else
			'CmdActualizarDatos.Location = New Point(670, 351)
			ChkSucursalPlano.Location = New Point(672, 392)
		End If
		GbSucursal.Visible = ChkSucursalPlano.Checked
		TxtCodigoSucursal.Focus()
	End Sub

	Private Sub TxtNombre_EditValueChanged(sender As Object, e As EventArgs) Handles TxtNombreSucursal.EditValueChanged

	End Sub

	Private Sub TxtCodigoSucursal_Enter(sender As Object, e As EventArgs) Handles TxtCodigoSucursal.Enter
		TxtCodigoSucursal.SelectAll()
	End Sub
End Class