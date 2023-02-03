namespace HGIDataMigraciones.Migrations
{

	using System;
	using System.Data.Entity.Migrations;

	public partial class Inicial : DbMigration
	{
		public override void Up()
		{
			CreateTable(
				"dbo.cdr",
				c => new
				{
					duration = c.Int(nullable: false, defaultValueSql: "(0)"),
					billsec = c.Int(nullable: false, defaultValueSql: "(0)"),
					amaflags = c.Int(nullable: false, defaultValueSql: "(0)"),
					accountcode = c.String(nullable: false, maxLength: 20, unicode: false),
					userfield = c.String(nullable: false, maxLength: 255, unicode: false),
					uniqueid = c.String(nullable: false, maxLength: 32, unicode: false),
					calldate = c.DateTime(),
					clid = c.String(maxLength: 80, unicode: false),
					src = c.String(maxLength: 80, unicode: false),
					dst = c.String(maxLength: 80, unicode: false),
					dcontext = c.String(maxLength: 80, unicode: false),
					channel = c.String(maxLength: 80, unicode: false),
					dstchannel = c.String(maxLength: 80, unicode: false),
					lastapp = c.String(maxLength: 80, unicode: false),
					lastdata = c.String(maxLength: 80, unicode: false),
					disposition = c.String(maxLength: 45, unicode: false),
				})
				.PrimaryKey(t => new { t.duration, t.billsec, t.amaflags, t.accountcode, t.userfield, t.uniqueid });

			CreateTable(
				"dbo.DblParametrosContabilidad",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(),
					IntTipo = c.Short(),
					IntTransaccion = c.Short(),
					StrLinea = c.String(maxLength: 50, unicode: false),
					IntValor = c.String(maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrNaturaleza = c.Short(),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					StrComprobante = c.String(maxLength: 10, unicode: false),
					StrFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrDocRef = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrAgrupar = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Short(),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					StrIva = c.String(maxLength: 50, unicode: false),
					StrCartera = c.String(maxLength: 50, unicode: false),
					IntCabeza = c.Short(),
					StrFPago = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.Int(),
					IntRegimenTercero = c.Int(),
					IntBase2 = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.Id);

			CreateTable(
				"dbo.DblTiposLiquidacionNom",
				c => new
				{
					IntIdTipoLiquidacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntIdTipoLiquidacion);

			CreateTable(
				"dbo.DblTransaccionTipoTercero",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.StrTipoTercero });

			CreateTable(
				"dbo.DSysAudit",
				c => new
				{
					IntID = c.Int(nullable: false, identity: true),
					Tipo = c.String(maxLength: 50, unicode: false),
					Tabla = c.String(maxLength: 50, unicode: false),
					CampoClave = c.String(unicode: false),
					ValorClave = c.String(unicode: false),
					Campo = c.String(unicode: false),
					VrAnt = c.String(unicode: false),
					VrNuevo = c.String(unicode: false),
					Fecha = c.DateTime(),
					Usuario = c.String(maxLength: 50, unicode: false),
					Aplicacion = c.String(maxLength: 50, unicode: false),
					Maquina = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntID);

			CreateTable(
				"dbo.DTblIntereses",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDocRef = c.Int(defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					StrTercero = c.String(maxLength: 15, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntValorDocumento = c.Int(defaultValueSql: "(0)"),
					IntValorInTeres = c.Int(defaultValueSql: "(0)"),
					IntEdadDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.dtproperties",
				c => new
				{
					id = c.Int(nullable: false),
					property = c.String(nullable: false, maxLength: 64, unicode: false),
					version = c.Int(nullable: false),
					objectid = c.Int(),
					value = c.String(maxLength: 255, unicode: false),
					uvalue = c.String(maxLength: 255),
					lvalue = c.Binary(storeType: "image"),
				})
				.PrimaryKey(t => new { t.id, t.property, t.version });

			CreateTable(
				"dbo.QryFactor",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50),
					IntFactor = c.Double(),
				})
				.PrimaryKey(t => t.StrProducto);

			CreateTable(
				"dbo.TblAcciones",
				c => new
				{
					IntIdAccion = c.Int(nullable: false),
					IntTipoAccion = c.String(maxLength: 1, fixedLength: true),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdAccion);

			CreateTable(
				"dbo.TblActividadEco",
				c => new
				{
					StrIdActividadEco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 250, unicode: false),
					IntTarifaCree = c.Int(),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					DIntTarCree = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdActividadEco)
				.ForeignKey("dbo.TblTarifasCree", t => t.IntTarifaCree)
				.Index(t => t.IntTarifaCree);

			CreateTable(
				"dbo.TblActividadEcoTercero",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrActividad })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.ForeignKey("dbo.TblActividadEco", t => t.StrActividad)
				.Index(t => t.StrTercero)
				.Index(t => t.StrActividad);

			CreateTable(
				"dbo.TblTerceros",
				c => new
				{
					StrIdTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(nullable: false, maxLength: 150, unicode: false, defaultValueSql: "('Nombre')"),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false, defaultValueSql: "('NI')"),
					IntIdentificacion = c.String(maxLength: 50, unicode: false),
					IntDv = c.Short(defaultValueSql: "(0)"),
					IntDvC = c.Short(defaultValueSql: "(0)"),
					StrApellido1 = c.String(maxLength: 150, unicode: false),
					StrApellido2 = c.String(maxLength: 50, unicode: false),
					StrNombre1 = c.String(maxLength: 50, unicode: false),
					StrNombre2 = c.String(maxLength: 50, unicode: false),
					StrNombreComercial = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrDireccion2 = c.String(maxLength: 80, unicode: false),
					StrCodPostal = c.String(maxLength: 80, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPlazo = c.Short(defaultValueSql: "(0)"),
					IntDiasGracia = c.Short(defaultValueSql: "(0)"),
					StrVendedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCiudad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSector = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBarrio = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrActividadEco = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntTipoPersona = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntRegimen = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRegimenFiscal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp05 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp07 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp09 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp35 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAutoRetenedor = c.Short(defaultValueSql: "(0)"),
					IntContratoEstabilidad = c.Short(defaultValueSql: "(0)"),
					IntGranContribuyente = c.Short(defaultValueSql: "(0)"),
					StrRepLegal = c.String(maxLength: 50, unicode: false),
					StrContactoComercal = c.String(maxLength: 50, unicode: false),
					StrContactoCartera = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrMailFE = c.String(maxLength: 200, unicode: false),
					StrWeb = c.String(maxLength: 200, unicode: false),
					IntCupo = c.Long(defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorGenDocAux = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrFechaNacComercial = c.String(maxLength: 50, unicode: false),
					StrFechaNacCartera = c.String(maxLength: 50, unicode: false),
					StrFechaNacRepLegal = c.String(maxLength: 50, unicode: false),
					StrContactoTecnico1 = c.String(maxLength: 50, unicode: false),
					StrFechaNacTecnico1 = c.String(maxLength: 50, unicode: false),
					StrContactoTecnico2 = c.String(maxLength: 50, unicode: false),
					StrFechaNacTecnico2 = c.String(maxLength: 50, unicode: false),
					IntTEstado = c.Short(defaultValueSql: "(1)"),
					DatFechaIngreso = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaUNegocio = c.DateTime(defaultValueSql: "getdate()"),
					IntNoManejaBases = c.Short(defaultValueSql: "(0)"),
					IntFacturaSerie = c.Short(defaultValueSql: "(0)"),
					IntNoManejaBasesReteIva = c.Short(defaultValueSql: "(0)"),
					IntTipoCuenta = c.Short(defaultValueSql: "(1)"),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					StrCiudadBanco = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntTSaldoInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTSaldoFinal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetenedorIca = c.Short(defaultValueSql: "(0)"),
					StrParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParametro5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					InTPuntos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMarcado = c.Short(defaultValueSql: "(0)"),
					IntDato0 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDato1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDato2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDato0 = c.String(maxLength: 200, unicode: false),
					StrDato1 = c.String(maxLength: 200, unicode: false),
					StrDato2 = c.String(maxLength: 200, unicode: false),
					StrDato3 = c.String(maxLength: 200, unicode: false),
					StrDato4 = c.String(maxLength: 200, unicode: false),
					StrDato5 = c.String(maxLength: 200, unicode: false),
					StrDato6 = c.String(maxLength: 200, unicode: false),
					StrDato7 = c.String(maxLength: 200, unicode: false),
					StrOtrosDatos = c.String(unicode: false),
					IntActualizaNombre = c.Short(defaultValueSql: "(0)"),
					StrRepresentante = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProvTecnologico = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrEan = c.String(maxLength: 50, unicode: false),
					DatFechaRetiro = c.DateTime(),
					StrCausaRetiro = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					DatFechaActEstado = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					IntSms = c.Short(defaultValueSql: "(0)"),
					IntTelefono = c.Short(defaultValueSql: "(0)"),
					IntMail = c.Short(defaultValueSql: "(0)"),
					IntDireccion = c.Short(defaultValueSql: "(0)"),
					StrTarjetapuntos = c.String(maxLength: 50, unicode: false),
					StrCategoriaPuntos = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrLineaNegocio = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.StrIdTercero)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.ForeignKey("dbo.TblBarrios", t => t.StrBarrio)
				.ForeignKey("dbo.TblSectores", t => t.StrSector)
				.ForeignKey("dbo.TblTerParametro1", t => t.StrParametro1)
				.ForeignKey("dbo.TblTerParametro3", t => t.StrParametro3)
				.ForeignKey("dbo.TblTerParametro4", t => t.StrParametro4)
				.ForeignKey("dbo.TblTerParametro5", t => t.StrParametro5)
				.ForeignKey("dbo.TblTiposTercero", t => t.IntTipoTercero)
				.ForeignKey("dbo.TblActividadEco", t => t.StrActividadEco)
				.Index(t => t.IntTipoTercero)
				.Index(t => t.StrCiudad)
				.Index(t => t.StrSector)
				.Index(t => t.StrBarrio)
				.Index(t => t.StrActividadEco)
				.Index(t => t.StrParametro1)
				.Index(t => t.StrParametro3)
				.Index(t => t.StrParametro4)
				.Index(t => t.StrParametro5);

			CreateTable(
				"dbo.TblAplicativosServidores",
				c => new
				{
					StrCodigoLicencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCompania = c.String(nullable: false, maxLength: 255, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					StrServidor = c.String(nullable: false, maxLength: 255, unicode: false),
					StrBaseDatos = c.String(nullable: false, maxLength: 255, unicode: false),
					IntEstado = c.Byte(nullable: false, defaultValueSql: "(1)"),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					StrClaveBd = c.String(maxLength: 50, unicode: false),
					StrUsuarioBd = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntEmpresaEcommerce = c.Short(nullable: false, defaultValueSql: "(1)"),
				})
				.PrimaryKey(t => new { t.StrCodigoLicencia, t.StrIdCompania, t.StrTercero, t.DatFecha })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblAsambleasDetalle",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAsistente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(maxLength: 50, unicode: false),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					DatLLegada = c.String(maxLength: 50, unicode: false),
					IntCoef = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.DatFecha, t.StrLocal })
				.ForeignKey("dbo.TblAsambleas", t => t.DatFecha, cascadeDelete: true)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrAsistente, cascadeDelete: true)
				.Index(t => t.DatFecha)
				.Index(t => t.StrLocal)
				.Index(t => t.StrAsistente);

			CreateTable(
				"dbo.TblAsambleas",
				c => new
				{
					DatIdFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntQuorum = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVotaciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAsistentesT = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVotosT = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAsistentes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatApertura = c.DateTime(),
					DatCierre = c.DateTime(),
					IntTipo = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.DatIdFecha);

			CreateTable(
				"dbo.TblLocales",
				c => new
				{
					StrIdLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 150, unicode: false),
					IntTipoLocal = c.Short(defaultValueSql: "(0)"),
					IntArea1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntArea2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Matricula = c.String(maxLength: 50, unicode: false),
					StrPropietario = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrArrendatario = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrAdministrador = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrRepresentante = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDelegado = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUbicacion = c.String(maxLength: 50, unicode: false),
					StrCaracteristicas = c.String(maxLength: 1000, unicode: false),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCoef1 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCoef2 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCoef3 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCoef4 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCoef5 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					BloqueaIntereses = c.Int(nullable: false, defaultValueSql: "(0)"),
					BloqueaDF = c.Int(nullable: false, defaultValueSql: "(0)"),
					DiasSem1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					DiasFest1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					Dias1 = c.String(maxLength: 200, unicode: false),
					Incentivo1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DiasSem2 = c.Int(nullable: false, defaultValueSql: "(0)"),
					DiasFest2 = c.Int(nullable: false, defaultValueSql: "(0)"),
					Dias2 = c.String(maxLength: 200, unicode: false),
					Incentivo2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DiasSem3 = c.Int(nullable: false, defaultValueSql: "(0)"),
					DiasFest3 = c.Int(nullable: false, defaultValueSql: "(0)"),
					Dias3 = c.String(maxLength: 200, unicode: false),
					Incentivo3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEstadoAsamblea = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFactor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdLocal);

			CreateTable(
				"dbo.TblDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAnoCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodoCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					DatVencimiento = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTerceroAux = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrOportunidad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntBodegaDes = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProductoP = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrLoteP = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntCantidadP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBaseP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTranAux = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia1 = c.String(maxLength: 50, unicode: false),
					StrReferencia2 = c.String(maxLength: 50, unicode: false),
					StrReferencia3 = c.String(maxLength: 50, unicode: false),
					StrConceptoDocAdicional = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPlazo = c.String(maxLength: 50, unicode: false),
					StrFormaDePagoDian = c.String(maxLength: 50, unicode: false, defaultValueSql: "('1')"),
					IntTipoDoc = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSubtotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrImpuesto1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFletes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intPorIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOtrosCobros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetFte = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetCree = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntNeto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCostoAgregado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCambio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPasoCupo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntControl = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExportado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntGestion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTotalesManual = c.Short(nullable: false, defaultValueSql: "(0)"),
					Impresiones = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntActivacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPedido = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					IntValDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFeclDescuentoFin = c.DateTime(defaultValueSql: "getdate()"),
					IntInteres = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRegistros = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCuotas = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntIntervaloCuotas = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntConceptoNotasDian = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPuntos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatVencimientoPuntos = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					IntSaldoPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPuntosPVenc = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCaja = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTurno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					IntValorPar1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorPar2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorPar3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorPar4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFechaGra = c.DateTime(defaultValueSql: "getdate()"),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrFacturaECufe = c.String(maxLength: 200, unicode: false),
					StrTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntCosto1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntBienCubierto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridadEnvio = c.Guid(),
					IntSincronizado = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrMsjSincronizado = c.String(unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblVendedores", t => t.StrDVendedor)
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia)
				.ForeignKey("dbo.TblOportunidades", t => t.StrOportunidad)
				.ForeignKey("dbo.TblClases", t => t.StrClase)
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblTransportadores", t => t.StrTransportador)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodegaDes)
				.ForeignKey("dbo.TblConceptosDocAdicionalDIAN", t => t.StrConceptoDocAdicional)
				.ForeignKey("dbo.TblFormasdePagoDIAN", t => t.StrFormaDePagoDian)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrOportunidad)
				.Index(t => t.StrDVendedor)
				.Index(t => t.StrTransportador)
				.Index(t => t.IntBodegaDes)
				.Index(t => t.StrClase)
				.Index(t => t.StrMoneda)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.StrLocal)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrConceptoDocAdicional)
				.Index(t => t.StrFormaDePagoDian)
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblBodegas",
				c => new
				{
					IntIdBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBodega = c.String(maxLength: 50, unicode: false),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrResponsable = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 15, unicode: false),
					IntEstado = c.Int(defaultValueSql: "(0)"),
					IntListaPrecio = c.Int(defaultValueSql: "(1)"),
					IntEcommerce = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrCiudad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntIdBodega)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblCiudades",
				c => new
				{
					StrIdCiudad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrZona = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDivipola = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrMunicipio = c.String(maxLength: 50, unicode: false),
					StrDepartamento = c.String(maxLength: 50, unicode: false),
					StrPais = c.String(maxLength: 50, unicode: false, defaultValueSql: "('169')"),
					StrCodigoPaisIso = c.String(maxLength: 50, unicode: false, defaultValueSql: "('CO')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrCentroPoblado = c.String(maxLength: 50, unicode: false, defaultValueSql: "('000')"),
				})
				.PrimaryKey(t => t.StrIdCiudad)
				.ForeignKey("dbo.TblZonas", t => t.StrZona)
				.Index(t => t.StrZona);

			CreateTable(
				"dbo.TblContactos",
				c => new
				{
					StrIdContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrApellidos = c.String(maxLength: 100, unicode: false),
					StrNombres = c.String(maxLength: 100, unicode: false),
					DatFechaNac = c.DateTime(),
					StrCargo = c.String(maxLength: 50, unicode: false),
					StrProfesion = c.String(maxLength: 50, unicode: false),
					StrParentesco = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrExtension = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					IntPerfil = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.StrIdContacto, t.StrTercero })
				.ForeignKey("dbo.TblProfesiones", t => t.StrProfesion)
				.ForeignKey("dbo.TblParentesco", t => t.StrParentesco)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProfesion)
				.Index(t => t.StrParentesco)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblContactosCargo",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrContacto, t.StrCargo })
				.ForeignKey("dbo.TblCargos", t => t.StrCargo)
				.ForeignKey("dbo.TblContactos", t => new { t.StrTercero, t.StrContacto }, cascadeDelete: true)
				.Index(t => new { t.StrTercero, t.StrContacto })
				.Index(t => t.StrCargo);

			CreateTable(
				"dbo.TblCargos",
				c => new
				{
					StrIdCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					TxtFunciones = c.String(unicode: false),
					TxtPerfil = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCargo);

			CreateTable(
				"dbo.TblCargoProfesion",
				c => new
				{
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProfesion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntExperiencia = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrCargo, t.IntProfesion })
				.ForeignKey("dbo.TblProfesiones", t => t.IntProfesion)
				.ForeignKey("dbo.TblCargos", t => t.StrCargo, cascadeDelete: true)
				.Index(t => t.StrCargo)
				.Index(t => t.IntProfesion);

			CreateTable(
				"dbo.TblProfesiones",
				c => new
				{
					IntIdProfesion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Strnombre = c.String(maxLength: 50, unicode: false),
					IntEducacion = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdProfesion)
				.ForeignKey("dbo.TblEducacion", t => t.IntEducacion)
				.Index(t => t.IntEducacion);

			CreateTable(
				"dbo.TblEducacion",
				c => new
				{
					IntidEducacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					strEducacion = c.String(maxLength: 50, unicode: false),
					BolFormal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntidEducacion);

			CreateTable(
				"dbo.TblEmpleadoProfesion",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProfesion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrInstitucion = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrTarjProfesional = c.String(maxLength: 50, unicode: false),
					StrDuracion = c.String(maxLength: 50, unicode: false),
					StrAno = c.String(maxLength: 4, unicode: false),
					StrTermino = c.String(maxLength: 1, unicode: false),
					StrEstudia = c.String(maxLength: 1, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntProfesion })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.ForeignKey("dbo.TblProfesiones", t => t.IntProfesion)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntProfesion);

			CreateTable(
				"dbo.TblEmpleados",
				c => new
				{
					StrIdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrPApellido = c.String(maxLength: 50, unicode: false),
					StrSApellido = c.String(maxLength: 50, unicode: false),
					StrPNombre = c.String(maxLength: 50, unicode: false),
					StrSNombre = c.String(maxLength: 50, unicode: false),
					StrTipoId = c.String(maxLength: 2, unicode: false, defaultValueSql: "('CC')"),
					StrIdentificacion = c.String(maxLength: 11, unicode: false),
					StrCiudadDoc = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDv = c.String(maxLength: 50, unicode: false),
					Foto = c.Binary(),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrCiudadDir = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTelefono1 = c.String(maxLength: 50, unicode: false),
					StrTelefono2 = c.String(maxLength: 50, unicode: false),
					StrTelefono3 = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrBeeper = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					DatFecNac = c.DateTime(),
					StrCiudadNac = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrEstadoCivil = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntContratoActual = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrCategoria = c.String(maxLength: 1, unicode: false, defaultValueSql: "('N')"),
					IntRegimen = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntSalarioIntegral = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTipoSalario = c.String(maxLength: 1, unicode: false, defaultValueSql: "('F')"),
					IntEstado = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrTipoSangre = c.String(maxLength: 4, unicode: false),
					BolSexo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrConyugue = c.String(maxLength: 50, unicode: false),
					StrEscolaridad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntHijos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVivienda = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVehiculo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCargo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntEmpresaE = c.Short(defaultValueSql: "(1)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntSubTipoCotizante = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrFondoPensiones = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrFondoCesantias = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrFondoSalud = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCiudadLab = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPuesto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrASF = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrTarifaArp = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCodTarEspAFP = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					InTUpcAdicional = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrBeneficiarioPacto = c.String(maxLength: 50, unicode: false),
					InTFormaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEntidadF = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTipoCuenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuentaBancaria = c.String(maxLength: 20, unicode: false),
					StrCiudadBanco = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntPagaTransporte = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPignoracion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHorasDia = c.Short(nullable: false, defaultValueSql: "(8)"),
					IntValorHora = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVacaciones = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMarcado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTurno = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntProcRf = c.Short(defaultValueSql: "(1)"),
					IntPorcentajeRfP2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAportePension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntApoVolPension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMedPrepEdu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAporteAFC = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEduViv = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPersonasCargo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAporteSalud = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPromedioRf = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAuditaRf = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDeclaraRenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrAnotaciones = c.String(unicode: false),
					StrTipoIdAnt = c.String(maxLength: 2, unicode: false, defaultValueSql: "('CC')"),
					StrIdentificacionAnt = c.String(maxLength: 11, unicode: false),
					IntRiesgoAFP = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExtranjeroNoCotizaPension = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntColombianoExterior = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCondicionEspecial = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Ninguna')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntId = c.Int(nullable: false, identity: true),
					StrSubActividad = c.String(maxLength: 50, unicode: false),
					IntIndentificacionAlterna = c.Short(defaultValueSql: "(0)"),
					StrTipoIdBanco = c.String(maxLength: 2, unicode: false),
					StrIdentificacionBanco = c.String(maxLength: 11, unicode: false),
					StrTipoIDSeguridadSocial = c.String(maxLength: 2, unicode: false),
					StrIdentificacionSeguridadSocial = c.String(maxLength: 11, unicode: false),
				})
				.PrimaryKey(t => t.StrIdEmpleado)
				.ForeignKey("dbo.TblFormasdePago", t => t.InTFormaPago)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresaE, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresaE, t.StrSubCCosto })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresaE, t.StrCCosto })
				.ForeignKey("dbo.TblEntidades", t => t.StrEntidadF)
				.ForeignKey("dbo.TblFondos", t => t.StrFondoPensiones)
				.ForeignKey("dbo.TblPuesto", t => t.StrPuesto)
				.ForeignKey("dbo.TblRegimenLab", t => t.IntRegimen)
				.ForeignKey("dbo.TblTarifasArp", t => t.StrTarifaArp)
				.ForeignKey("dbo.TblCargos", t => t.StrCargo)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudadDoc)
				.Index(t => t.StrCiudadDoc)
				.Index(t => t.IntRegimen)
				.Index(t => t.StrCargo)
				.Index(t => new { t.IntEmpresaE, t.StrSucursal })
				.Index(t => new { t.IntEmpresaE, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresaE, t.StrCCosto })
				.Index(t => t.StrFondoPensiones)
				.Index(t => t.StrPuesto)
				.Index(t => t.StrTarifaArp)
				.Index(t => t.InTFormaPago)
				.Index(t => t.StrEntidadF)
				.Index(t => t.IntTurno);

			CreateTable(
				"dbo.TblCCosto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrGrupo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCCosto });

			CreateTable(
				"dbo.TblConDetalleDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					DatFecha = c.DateTime(),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IntSaldoAnt = c.Decimal(precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDebito = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCredito = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento, t.IntId })
				.ForeignKey("dbo.TblConActivos", t => new { t.IntEmpresa, t.StrActivo })
				.ForeignKey("dbo.TblConDocumentos", t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento }, cascadeDelete: true)
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrActivo })
				.Index(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblConActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrIdActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntVrAdquisicion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrActivoPpal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSerie = c.String(maxLength: 50, unicode: false),
					StrResponsable = c.String(maxLength: 50, unicode: false),
					StrGarantia = c.String(maxLength: 1000, unicode: false),
					StrPignoracion = c.String(maxLength: 1000, unicode: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IntEstado = c.Short(defaultValueSql: "(1)"),
					DatFechaRetiro = c.DateTime(),
					StrCuentaActivo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaDep = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaGasto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDepreciacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDepPeriodo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrPorDepreciar = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrCuentaActivoNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaDepNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaGastoNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaDesmantelamientoNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaDesmantelamientoGastoNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntMetodoNiif = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntVariableNiif = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntVidaUtilNiif = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDepreciacionNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDepPeriodoNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrPorDepreciarNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrResidualNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDesmantelamientoNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrParametro1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntDesmantelamientoNiif = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVrResidual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdActivo })
				.ForeignKey("dbo.TblActParametro1", t => t.StrParametro1)
				.ForeignKey("dbo.TblGrupoActivos", t => new { t.IntEmpresa, t.StrGrupo })
				.ForeignKey("dbo.TblUbicaciones", t => t.StrUbicacion)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrGrupo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrParametro1)
				.Index(t => t.StrUbicacion);

			CreateTable(
				"dbo.TblActParametro1",
				c => new
				{
					StrIdParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro1);

			CreateTable(
				"dbo.TblGrupoActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdGrupoActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdGrupoActivo });

			CreateTable(
				"dbo.TblUbicaciones",
				c => new
				{
					StrIdUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Int(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdUbicacion);

			CreateTable(
				"dbo.TblMaximoMinimo",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntMaximo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMinimo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntBodega })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblUbicaciones", t => t.StrUbicacion, cascadeDelete: true)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega, cascadeDelete: true)
				.Index(t => t.StrProducto)
				.Index(t => t.IntBodega)
				.Index(t => t.StrUbicacion);

			CreateTable(
				"dbo.TblProductos",
				c => new
				{
					StrIdProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 255, unicode: false),
					Strauxiliar = c.String(maxLength: 50, unicode: false),
					StrCodAlterno = c.String(maxLength: 50, unicode: false),
					StrProductoPpal = c.String(maxLength: 50, unicode: false),
					StrLinea = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrGrupo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrClase = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTipo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUnidad = c.String(maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					StrUndCompra = c.String(nullable: false, maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrProveedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPrecio1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDesc8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntImpConsumo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecioSug = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecioCompra = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntKardex = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntMovil = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntListaChequeo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIva = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntIvaMonofasico = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRetencion = c.String(maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					IntImpuesto1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntIca = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVigente = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntMarcado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAIU = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntActualizaDescripcion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActualizaPrecio = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaCantidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion1 = c.String(maxLength: 255, unicode: false),
					StrOrden = c.String(maxLength: 50, unicode: false),
					StrParam1 = c.String(maxLength: 200, unicode: false),
					StrParam2 = c.String(maxLength: 50, unicode: false),
					StrParam3 = c.String(maxLength: 50, unicode: false),
					StrPParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrPParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPParametro5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPParametro6 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPuntos = c.Short(defaultValueSql: "(0)"),
					IntPresupuesto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTotalCoef = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescPromocion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFechaIPromocion = c.DateTime(),
					DatFechaFPromocion = c.DateTime(),
					IntControl = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPeso = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDescripcionCorta = c.String(unicode: false),
					DatFechaIProdHab = c.DateTime(),
					DatFechaFProdHab = c.DateTime(),
					DatFechaIProdNuevo = c.DateTime(),
					DatFechaFProdNuevo = c.DateTime(),
					IntHabilitar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBajoPedido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMostrarPedido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMaximos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMinimos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHabilitarProd = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaAct = c.DateTime(),
					DatFechaActMovil = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntIncentivo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParam4 = c.String(maxLength: 50, unicode: false),
					StrParam5 = c.String(maxLength: 50, unicode: false),
					StrParam6 = c.String(maxLength: 50, unicode: false),
					StrParam7 = c.String(maxLength: 50, unicode: false),
					StrParam8 = c.String(maxLength: 50, unicode: false),
					StrParam9 = c.String(maxLength: 50, unicode: false),
					StrDescripcionUrlEcomerce = c.String(maxLength: 355, unicode: false),
					IntAncho = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAlto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntLargo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEmbalajeIndividual = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormaEmpaque = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdProducto)
				.ForeignKey("dbo.TblUnidades", t => t.StrUnidad)
				.ForeignKey("dbo.TblClases", t => t.StrClase)
				.ForeignKey("dbo.TblGrupos", t => t.StrGrupo)
				.ForeignKey("dbo.TblImpuesto1", t => t.IntImpuesto1)
				.ForeignKey("dbo.TblIvas", t => t.IntIva)
				.ForeignKey("dbo.TblLineas", t => t.StrLinea)
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda)
				.ForeignKey("dbo.TblProdParametro1", t => t.StrPParametro1)
				.ForeignKey("dbo.TblProdParametro2", t => t.StrPParametro2)
				.ForeignKey("dbo.TblProdParametro3", t => t.StrPParametro3)
				.ForeignKey("dbo.TblProdParametro4", t => t.StrPParametro4)
				.ForeignKey("dbo.TblProdParametro5", t => t.StrPParametro5)
				.ForeignKey("dbo.TblProdParametro6", t => t.StrPParametro6)
				.ForeignKey("dbo.TblRetencionFte", t => t.IntRetencion)
				.ForeignKey("dbo.TblTipos", t => t.StrTipo)
				.Index(t => t.StrLinea)
				.Index(t => t.StrGrupo)
				.Index(t => t.StrClase)
				.Index(t => t.StrTipo)
				.Index(t => t.StrUnidad)
				.Index(t => t.StrMoneda)
				.Index(t => t.IntIva)
				.Index(t => t.IntRetencion)
				.Index(t => t.IntImpuesto1)
				.Index(t => t.StrPParametro1)
				.Index(t => t.StrPParametro2)
				.Index(t => t.StrPParametro3)
				.Index(t => t.StrPParametro4)
				.Index(t => t.StrPParametro5)
				.Index(t => t.StrPParametro6);

			CreateTable(
				"dbo.TblClases",
				c => new
				{
					StrIdClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrIdBancoTCredito = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdClase)
				.ForeignKey("dbo.TblBancos", t => t.StrIdBancoTCredito)
				.Index(t => t.StrIdBancoTCredito);

			CreateTable(
				"dbo.TblBancos",
				c => new
				{
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntConsecutivo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntIncrementa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormatoEgreso = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoCuenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNumCuenta = c.String(maxLength: 50, unicode: false),
					IntConsElectronica = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					IntAch = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrId1 = c.String(maxLength: 50, unicode: false),
					StrOficina = c.String(maxLength: 50, unicode: false),
					StrComercioConfigId = c.String(maxLength: 50, unicode: false),
					StrComercioConfigDescrip = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdBanco);

			CreateTable(
				"dbo.TblFormasdePago",
				c => new
				{
					IntIdFormaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntFpGrupo = c.Short(defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetencion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComision = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntConsulta = c.Short(defaultValueSql: "(1)"),
					IntPos = c.Short(defaultValueSql: "(1)"),
					IntFpPuntosColombia = c.Short(defaultValueSql: "(0)"),
					StrCodigoDIAN = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrIdBancoFPago = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntIdFormaPago)
				.ForeignKey("dbo.TblBancos", t => t.StrIdBancoFPago)
				.Index(t => t.StrIdBancoFPago);

			CreateTable(
				"dbo.TblForPagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntRecibo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntRegistro = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntForPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntConciliado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNaturaleza = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCaja = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTurno = c.String(maxLength: 10, fixedLength: true),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo, t.IntRegistro })
				.ForeignKey("dbo.TblDocPagos", t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo }, cascadeDelete: true)
				.ForeignKey("dbo.TblFormasdePago", t => t.IntForPago)
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.Index(t => t.IntForPago)
				.Index(t => t.StrBanco);

			CreateTable(
				"dbo.TblDocPagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntRecibo = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntRecibido = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 500, unicode: false),
					IntEstado = c.Short(defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaPago = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntPosFechado = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrBeneficiario = c.String(maxLength: 180, unicode: false),
					IntPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiferencia = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntExportado = c.Short(defaultValueSql: "(0)"),
					StrCopia = c.String(maxLength: 50, unicode: false),
					DatFechaGra = c.DateTime(defaultValueSql: "getdate()"),
					StrUsuarioGra = c.String(maxLength: 50, unicode: false),
					IntCaja = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Impresiones = c.Int(defaultValueSql: "(0)"),
					IntActivacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTipoRecibo })
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrVendedor)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblCalendarioAdm",
				c => new
				{
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(storeType: "smalldatetime"),
					DatFechaFinal = c.DateTime(storeType: "smalldatetime"),
					IntCambio = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPer = c.Short(defaultValueSql: "(0)"),
					IntMes = c.Short(defaultValueSql: "(0)"),
					IntPaaG = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTasa = c.Decimal(precision: 17, scale: 6, storeType: "numeric", defaultValueSql: "(0)"),
					IntDias = c.Int(),
					IntFestivos = c.Int(),
					StrTexto1 = c.String(maxLength: 100, unicode: false),
					StrTexto2 = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblConDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					Impresiones = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntGestion = c.Short(nullable: false, defaultValueSql: "(0)"),
                    IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento })
				.ForeignKey("dbo.TblComprobantes", t => new { t.IntEmpresa, t.StrComprobante })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.Index(t => new { t.IntEmpresa, t.StrComprobante })
				.Index(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblComprobantes",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntManConsecutivo = c.Short(defaultValueSql: "(0)"),
					IntConsecutivo = c.Int(defaultValueSql: "(0)"),
					IntInicial = c.Int(defaultValueSql: "(0)"),
					IntFinal = c.Int(defaultValueSql: "(0)"),
					IntDiferencia = c.Int(defaultValueSql: "(0)"),
					IntRegistros = c.String(maxLength: 50, unicode: false),
					IntContFecha = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdComprobante });

			CreateTable(
				"dbo.TblFisico",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntFisico = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEntradas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSalidas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntImprimir = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntBodega, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.StrUbicacion })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa, cascadeDelete: true)
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor }, cascadeDelete: true)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo }, cascadeDelete: true)
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega, cascadeDelete: true)
				.Index(t => t.IntEmpresa)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.IntBodega)
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblEmpresas",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpresa = c.String(maxLength: 200, unicode: false),
					StrTipoId = c.String(maxLength: 2, unicode: false, defaultValueSql: "('NI')"),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDV = c.Short(),
					StrNombreComercial = c.String(maxLength: 50, unicode: false),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 50, unicode: false),
					StrWeb = c.String(maxLength: 50, unicode: false),
					StrEan = c.String(maxLength: 50, unicode: false),
					IntRegimen = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp05 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntResp07 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp09 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntResp35 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTipoPersona = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNaturalezaJuridica = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAutoRetenedor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntGranContribuyente = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNoManejaBasesReteFte = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNoManejaBasesReteIva = c.Short(nullable: false, defaultValueSql: "(0)"),
					strResolContri = c.String(maxLength: 200, unicode: false),
					StrActividad = c.String(maxLength: 50, unicode: false),
					IntTiempoTareas = c.Int(nullable: false, defaultValueSql: "(60)"),
					IntDiasCopia = c.Int(nullable: false, defaultValueSql: "(5)"),
					IntTipoPuntos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLogo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrLogo = c.String(maxLength: 50, unicode: false),
					LogoEnInformes = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPlantillaDefault = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPlantillaEcomerce = c.Short(nullable: false, defaultValueSql: "(1)"),
					Logo = c.Binary(),
					Logo1 = c.Binary(),
					IntLogoPantalla = c.Short(nullable: false, defaultValueSql: "(0)"),
					BitAutoGuardar = c.Boolean(nullable: false, defaultValueSql: "(-1)"),
					IntProcesosAdm = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntImagenes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSeparaCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSoloNetoInforme = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSoloNetoCxC = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSoloNetoCxP = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasPorCuota = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCalculaCartera = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormaCarteraCXP = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntActualizaCupo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAgrupaCarteraCxP = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIniciaCarteraPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlCupoCartera = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCupoXDependencia = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntControlDiasCartera = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasBloqueoCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCarteraPlazoMayor0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCartera6Col = c.Short(nullable: false, defaultValueSql: "(0)"),
					BitEdadXFDoc = c.Boolean(defaultValueSql: "(0)"),
					StrTextoEstadoCuenta1 = c.String(maxLength: 1000, unicode: false),
					StrTextoEstadoCuenta2 = c.String(maxLength: 1000, unicode: false),
					IntPagosSinCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCalculaInteres = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrReferenciaIntereses = c.String(maxLength: 50, unicode: false),
					IntTasaInteres = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntInteresesXFraccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInteresesEnTotal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFechaActualDoc = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrCodProcredito = c.String(maxLength: 50, unicode: false),
					StrCodDatacredito = c.String(maxLength: 50, unicode: false),
					StrTipoEntCifin = c.String(maxLength: 50, unicode: false),
					StrCodEntCifin = c.String(maxLength: 50, unicode: false),
					IntCodeudor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInfColumna1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntInfColumna1_1 = c.Int(nullable: false, defaultValueSql: "(30)"),
					IntInfColumna2 = c.Int(nullable: false, defaultValueSql: "(30)"),
					IntInfColumna2_1 = c.Int(nullable: false, defaultValueSql: "(60)"),
					IntInfColumna3 = c.Int(nullable: false, defaultValueSql: "(60)"),
					IntInfColumna3_1 = c.Int(nullable: false, defaultValueSql: "(90)"),
					IntInfColumna4 = c.Int(nullable: false, defaultValueSql: "(90)"),
					IntInfColumna4_1 = c.Int(nullable: false, defaultValueSql: "(120)"),
					IntInfColumna5 = c.Int(nullable: false, defaultValueSql: "(120)"),
					IntInfColumna5_1 = c.Int(nullable: false, defaultValueSql: "(180)"),
					IntInfColumna6 = c.Int(nullable: false, defaultValueSql: "(180)"),
					StrCargoCartera = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntNetearInforme = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTipoCuenta = c.String(maxLength: 50, unicode: false),
					StrDetCarteraCtaGasto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDetCarteraCtaDeterioro = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescSerie = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Serie')"),
					StrDescSerie1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Serie1')"),
					StrDescSerie2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Serie2')"),
					StrDescSerie3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Serie2')"),
					StrValidaSerie = c.String(maxLength: 50, unicode: false),
					StrDesAutoRetencion = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Aut. Rete Fte')"),
					StrValidaSerie1 = c.String(maxLength: 50, unicode: false),
					StrValidaSerie2 = c.String(maxLength: 50, unicode: false),
					StrValidaSerie3 = c.String(maxLength: 50, unicode: false),
					IntFormatoChequeo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoTraslado = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntKardexAut = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntProcesaPEntradas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValuacionInventario = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntInventarioPeriodico = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInventarioLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNombreLote = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Lote')"),
					IntFechaLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCostoLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEanLoteAuto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInvTalla = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrInvDesTalla = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Talla')"),
					IntInvColor = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrInvDesColor = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Color')"),
					IntFactorLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntUbicacionLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntUltUbicacionLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPesoLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntUsuarioLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormaCosteo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaCosteoSalidas = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntManSerie = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocVal1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocVal2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocVal3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocVal4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEnsambleRecalculaPrecio = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEnsambleRecalculaCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNuevoAlImprimir = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntReimprimir = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocControlUbicacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocConsultaXUsuario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSeparaIva = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTotalizaXLinea = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRetencionporproducto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRecalculaVrUnitario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocumentosGrabarAlImprimir = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTotalizaCantidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExportarAlImprimir = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCasoAuto = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntDescLista = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrIvaGeneral = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('1')"),
					IntAnularImpreso = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIncluyeDescuentoEnCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNitEnBeneficiario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInteresesPagos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAbreCajaF9 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInterfazCajon = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPCajon = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntPCajonBS = c.Int(nullable: false, defaultValueSql: "(9600)"),
					IntPCajonBDatos = c.Int(nullable: false, defaultValueSql: "(8)"),
					IntPCajonParidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPCajonBParada = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntPBalanza = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntPBalanzaBS = c.Int(nullable: false, defaultValueSql: "(9600)"),
					IntPBalanzaBDatos = c.Int(nullable: false, defaultValueSql: "(8)"),
					IntPBalanzaParidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPBalanzaBParada = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntPBalanzaTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPBalanzaFactor = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrPBalanzaComPesa = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('S11')"),
					StrPBalanzaComLector = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('S08F')"),
					IntMostrarBanco = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCorreoPos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManejaMesas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntModificaFPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImpresionPos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComisionRecProC = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrConceptoComision = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntComisionFechaVence = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRestaNotasComisiones = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImprimeComisionCero = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrFormatoValor = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoValorD = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoPorcentaje = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'p')"),
					StrFormatoValorContable = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoValorN = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoCantidad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoCantidadN = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoPrecio = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'n')"),
					StrFormatoFecha = c.String(maxLength: 50, unicode: false),
					IntDecimalesInterfaz = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesAdm = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesAdmD = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesCan = c.Short(nullable: false, defaultValueSql: "(2)"),
					IntDecimalesPrecio = c.Short(nullable: false, defaultValueSql: "(2)"),
					IntDecimalesPorcentaje = c.Short(nullable: false, defaultValueSql: "(2)"),
					IntDecimalesVotos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesCon = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesNom = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImportarInterfaz = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuentaInventario = c.String(maxLength: 50, unicode: false),
					IntIndirectosXtercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTercero2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntConCuadra = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuadreInterfaz = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDigitosPlanContable = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInterfazLinea = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNombreActParametro1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Aula')"),
					IntActualizaValorConBase = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoArchivoPlano = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBloqueoDocumentoInterfaz = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntValDep = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrRepLegal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrContador = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrRevisorFiscal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntFormatoDocumentoCon = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSaldoCero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXBodega = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXTalla = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXColor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXSerie = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXSerie1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXDctoRef = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosXVinculado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTotalizaPedido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosSoloSaldo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidoParcial = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidoIniciaEnPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidoIgnoraNegativos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidosSoloTercero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPedidoCargaCeros = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedidoCargaCeros1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCtlExistenciasPedidos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntVendedor0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSucursal0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCCosto0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSubCCosto0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrServidorRemoto = c.String(maxLength: 50, unicode: false),
					StrBDRemota = c.String(maxLength: 50, unicode: false),
					StrUsrRemoto = c.String(maxLength: 50, unicode: false),
					StrPwdRemoto = c.String(maxLength: 50, unicode: false),
					IntModoAutRemoto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCrmManejaVersion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInTerValo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNovedadesPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodosNom = c.Int(nullable: false, defaultValueSql: "(24)"),
					StrArp = c.String(maxLength: 50, unicode: false),
					StrNovedadProducto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoBasico = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoBasicoTurno = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoCesantias = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoIntCesantias = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoPrima = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoVacaciones = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoVacacionesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoVacacionesCom = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoVacacionesAnt = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoVacaAnticipada = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoIndemnizacion = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoEG = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrConceptoEGFinal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntDiasEGInicial = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrConceptoLM = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrConceptoLNR = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrConceptoAUS = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrConceptoAT = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrConceptoPriVac = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCHorasOd = c.String(maxLength: 50, unicode: false),
					StrCHorasON = c.String(maxLength: 50, unicode: false),
					StrCHorasFD = c.String(maxLength: 50, unicode: false),
					StrCHorasFN = c.String(maxLength: 50, unicode: false),
					StrCHorasED = c.String(maxLength: 50, unicode: false),
					StrCHorasEN = c.String(maxLength: 50, unicode: false),
					StrCHorasEFD = c.String(maxLength: 50, unicode: false),
					StrCHorasEFN = c.String(maxLength: 50, unicode: false),
					IntPrimaAuxTte = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntCesantiasAuxTte = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntIbcVacacionesMes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLiqPorFecha = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExoneracionParaf = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoAportante = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntDestajo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormulasLiqDef = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntIdentificacionAlt = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVlrFondoSolidaridad = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrEmpleadoParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro 1')"),
					IntCuentaDia31Vac = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPagaDia31Vac = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCargaVac = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFestivosVacComp = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFestivoVacaciones = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVacAnticipadas = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVacOtroPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVacPromBasico = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVacacionesNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrTextoLiquidacion = c.String(maxLength: 2000, unicode: false),
					StrTextoVacaciones = c.String(maxLength: 2000, unicode: false),
					IntLey1429 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLey1604 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAportesSLN = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAjustaDias = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRecargoNovedad = c.Short(nullable: false, defaultValueSql: "(1)"),
					DatFechaExoneracion = c.DateTime(storeType: "date"),
					IntDeduccionRteFte = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFormatoDocumentoNom = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoCesantias = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoCesantiasAnt = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoPrima = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoLiquidacionDef = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoCertificadoLab = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoSaldoContable = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoDocumentoCaso = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoTercero = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoTerceroPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoProducto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoVotosPh = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormatoRetiroPos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCasoValidaContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDefaultReg = c.Int(nullable: false, defaultValueSql: "(0)"),
					TblActividadDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblBarriosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblBancosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblBodegasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblCCostoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblCausasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblCiudadesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblClasesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblConceptosPagoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblConceptoPagoDFDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblConceptoPagoMVPDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblCptoCambioMoneda = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblDiagnosticosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblEntidadesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblEstadosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblEstadosCierre = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblFormasDePAgoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblFormaDefPagoPSE = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblFormaDefPagoTaCredito = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblFPAnticipoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					TblGruposDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblImpuesto1Def = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblIvasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblLineasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblMonedasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblNivelEventoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblProdParametro1Def = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblProdParametro2Def = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblProductosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblReferenciasDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblRegimenLabDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					TblRetencionFteDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblSectoresDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblSubCCostoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblSucursalesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTercerosDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTerParametro1Def = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTerParametro2Def = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTiposDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTiposEventoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTiposTerceroDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					TblTransportadoresDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblUnidadesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'Und')"),
					TblVendedoresDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTipoPersonaDef = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntRegimenDef = c.Short(nullable: false, defaultValueSql: "(1)"),
					TblTiposDocDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntPermiteDatoCero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPermiteDatoCeroTbl = c.Short(nullable: false, defaultValueSql: "(1)"),
					KardexDef = c.Short(nullable: false, defaultValueSql: "(1)"),
					CausacionImpuestos = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IntCausacionClaseEnDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					FotoAgenda = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					StrFuenteNombre = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'Arial')"),
					StrFuenteTamano = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "((6.75))"),
					StrFuenteDocNom = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'Tahoma')"),
					StrFuenteDocTam = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "((8.25))"),
					StrFuenteNombrePOS = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'Tahoma')"),
					StrFuenteTamanoPOS = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(28)"),
					IntMargenSup = c.Short(nullable: false, defaultValueSql: "(25)"),
					IntMargenInf = c.Short(nullable: false, defaultValueSql: "(25)"),
					IntMargenDer = c.Short(nullable: false, defaultValueSql: "(25)"),
					IntMargenIzq = c.Short(nullable: false, defaultValueSql: "(25)"),
					BitAgrupaSeccion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntGridAltoTit = c.Int(nullable: false, defaultValueSql: "(30)"),
					IntGridAltoFila = c.Int(nullable: false, defaultValueSql: "(20)"),
					IntGridAltoAnchar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IntGridColorPar = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntGridColorImpar = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrFormatoIValor = c.String(maxLength: 50, unicode: false, defaultValueSql: "('#,###')"),
					StrFormatoICantidad = c.String(maxLength: 50, unicode: false, defaultValueSql: "('#,###')"),
					StrFormatoIPrecio = c.String(maxLength: 50, unicode: false, defaultValueSql: "('#,###')"),
					BitMaximizaConsulta = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					BitConsultaInactivos = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntMaestrosMemoria = c.Short(nullable: false, defaultValueSql: "(0)"),
					BitImagenesM = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntModoGral = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntOrdenaContable = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActualizaPrecio1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntReordenar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActualizaPrecioAuto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAnchoProducto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInfUtilidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrLinUtilidad = c.String(maxLength: 50, unicode: false),
					IntUtilidadP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntUtilidadA = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntActualizaConPrecio1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPorPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDocParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro 1')"),
					StrProductoParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro 1')"),
					StrProductoParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro2')"),
					StrProductoParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro3')"),
					StrProductoParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro4')"),
					StrProductoParametro5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro5')"),
					StrProductoParametro6 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro6')"),
					BitProductoConsultaCodAlt = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntLabel1Doc = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLabel2Doc = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLabel3Doc = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrParam1Producto = c.String(maxLength: 50, unicode: false),
					StrParam2Producto = c.String(maxLength: 50, unicode: false),
					StrParam3Producto = c.String(maxLength: 50, unicode: false),
					StrF8Dato1 = c.String(maxLength: 50, unicode: false),
					StrF8Dato2 = c.String(maxLength: 50, unicode: false),
					IntF8SoloBodega = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntF6TodasListas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam1ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam2ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam3ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam1ProductoTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTerceroDato0 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato2 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato3 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato4 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato5 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato6 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato7 = c.String(maxLength: 50, unicode: false),
					StrTerceroDatoN1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDatoN2 = c.String(maxLength: 50, unicode: false),
					IntTerceroAnchoDato0 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato5 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato6 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDato7 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDatoN1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAnchoDatoN2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					BitTerceroConsultaDato1 = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					StrTerceroParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro1')"),
					StrTerceroParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro2')"),
					StrTerceroParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro3')"),
					StrTerceroParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro4')"),
					StrTerceroParametro5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro5')"),
					StrCrmParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro1')"),
					StrCrmParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro2')"),
					StrCrmParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro1')"),
					IntMostrarTransDoc = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMostrarFecVen = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntModFechas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntColorEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFecha1 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFecha2 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFecha3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFecha4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDesFecha1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('FechaPr')"),
					StrDesFecha2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Fecha2')"),
					StrDesFecha3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Fecha3')"),
					StrDesFecha4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Fecha4')"),
					StrNombreContactoTecnico1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Tecnico 1')"),
					StrNombreContactoTecnico2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Tecnico 2')"),
					StrNombreContactoTecnico3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Tecnico 3')"),
					StrNombreContactoTecnico4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Tecnico 4')"),
					StrNombreContactoTecnico5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Tecnico 5')"),
					StrTerceroDian = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'Nit de La dian')"),
					StrRutaTempo = c.String(maxLength: 150, unicode: false),
					StrRutaCopias = c.String(maxLength: 150, unicode: false),
					StrRutaCDR = c.String(maxLength: 150, unicode: false),
					StrRutaImagenes = c.String(maxLength: 150, unicode: false),
					StrRutaDocumentos = c.String(maxLength: 150, unicode: false),
					IntControlTrUsuario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlTrTipoTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntConcatenaNombreTercero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntSeguridadEnCampos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVariableInventario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMuestraDocumento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIAD1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPh = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPhTerceroAux = c.Short(nullable: false, defaultValueSql: "(0)"),
					PhFacturaxInmueble = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPhTiempoAsamblea = c.Int(nullable: false, defaultValueSql: "(30)"),
					IntIncentivoModo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIncentivoPorDia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIncentivoPorFestivo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					TblIncentivoProducto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntBusquedaCodigo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMensajeXDocumento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPorUtilidadSobreVenta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPermiteValorPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaPuertoLpt1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocValST = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntProcesando = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCursorDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMostrarDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMostrarArbol = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntlOrdenaDocumento = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObsListaPrecios = c.String(maxLength: 1000, unicode: false),
					IntCostoConIva = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormaReliquida = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntManPresupuesto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEdiDocPedido = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntEdiCambiaPrecio = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEdiCantidadPedido = c.Short(nullable: false, defaultValueSql: "(2)"),
					IntWapFormato = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntApl1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntApl2 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntApl3 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntApl4 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntApl5 = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrSerialFacturaE = c.String(maxLength: 50, unicode: false),
					StrSerialCloudServices = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					StrTitulo1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('AUTENTICACIÓN')"),
					StrBoton = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('INGRESAR')"),
					IntVisibleDocTer = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVisibleCodEmp = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVisibleCodCom = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntColorSmart = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCargaVisible = c.Int(nullable: false, defaultValueSql: "(0)"),
					LogoSmart = c.Binary(),
					StrPlantilla = c.String(maxLength: 50, unicode: false),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrRutaTerminos = c.String(maxLength: 150, unicode: false),
					StrRutaManual = c.String(maxLength: 150, unicode: false),
					StrRutaOtros = c.String(maxLength: 150, unicode: false),
					StrDescripcionOtros = c.String(maxLength: 150, unicode: false),
					StrInicioUsuarioExterno = c.String(maxLength: 50, unicode: false),
					StrInicioUsuarioInterno = c.String(maxLength: 50, unicode: false),
					IntTiempoToken = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntMovilCampo1 = c.Short(defaultValueSql: "(0)"),
					IntMovilCampo2 = c.Short(defaultValueSql: "(0)"),
					IntMovilCampo3 = c.Short(defaultValueSql: "(0)"),
					IntMovilCampo4 = c.Short(defaultValueSql: "(0)"),
					StrCondicionEspecial = c.String(maxLength: 500, unicode: false),
					IntMostrarSaldoCero = c.Short(defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrSeccionalDIAN = c.String(maxLength: 3, unicode: false),
					IntPedidosEnCupoCartera = c.Short(defaultValueSql: "(0)"),
					IntInformacionXempresa = c.Short(defaultValueSql: "(1)"),
					IntMaestrosXempresa = c.Short(defaultValueSql: "(0)"),
					StrCrmParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Parametro4')"),
					TblCajaDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					TblTrTactilDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTransaccionDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTerceroDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVendedorDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBodegaDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrRutaFisica = c.String(maxLength: 50, unicode: false),
					IntDiasXDependencia = c.Short(defaultValueSql: "(0)"),
					IntPasaValorCero = c.Short(defaultValueSql: "(0)"),
					IntF6ProdutosSinSaldo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrConceptoApoyoSostenimiento = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTiempoSincronizacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTransaccionDocCRM = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntInvUbicacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrParam4Producto = c.String(maxLength: 50, unicode: false),
					StrParam5Producto = c.String(maxLength: 50, unicode: false),
					StrParam6Producto = c.String(maxLength: 50, unicode: false),
					StrParam7Producto = c.String(maxLength: 50, unicode: false),
					StrParam8Producto = c.String(maxLength: 50, unicode: false),
					StrParam9Producto = c.String(maxLength: 50, unicode: false),
					IntParam4ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam5ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam6ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam7ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam8ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParam9ProductoAncho = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSeparaCuenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAmbienteFENomina = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrPOSParametro1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Parametro1')"),
					StrPOSParametro2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Parametro2')"),
					StrPOSParametro1Destino = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrPOSParametro2Destino = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrPerfilCrmUsuarioExterno = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUrlCrm = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Parametro2')"),
					StrFacebook = c.String(maxLength: 200, unicode: false),
					StrTwitter = c.String(maxLength: 200, unicode: false),
					StrInstagram = c.String(maxLength: 200, unicode: false),
					StrYouTube = c.String(maxLength: 200, unicode: false),
					StrLinkedIn = c.String(maxLength: 200, unicode: false),
					StrWhatsapp = c.String(maxLength: 15, unicode: false),
					StrTextowhatsapp = c.String(maxLength: 200, unicode: false),
					StrAvisoPrivacidadEcommerce = c.String(maxLength: 200, unicode: false),
					StrTerminosEcommerce = c.String(maxLength: 200, unicode: false),
					StrGuiaUsoEcomerce = c.String(maxLength: 200, unicode: false),
					IntMostrarColor = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					StrUrlEcomerce = c.String(maxLength: 200, unicode: false),
					IntConcatenaLinea = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntConcatenaGrupo = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntAnchoImagenTactil = c.Int(nullable: false, defaultValueSql: "(170)"),
					IntAltoImagenTactil = c.Int(nullable: false, defaultValueSql: "(170)"),
					StrProductoSeguridadSocial = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrProdutoPrestacionesSociales = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntCodigoProductoEcommerce = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPreferenciaTransportadora = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVacacionesIBCParafiscales = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEstadoPedidoMovil = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntUsarValorDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntOperacionIncentivo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntNotificaVendedorEcommerce = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntResumenCompraEcommerce = c.Boolean(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblEmpresasCamposFormato",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrCampo1 = c.String(maxLength: 1000, unicode: false),
					StrCampo2 = c.String(maxLength: 1000, unicode: false),
				})
				.PrimaryKey(t => t.IntEmpresa)
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.Index(t => t.IntEmpresa);

			CreateTable(
				"dbo.TblParametrosCorreo",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrtipoCorreo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrMailEnvio = c.String(maxLength: 50, unicode: false),
					StrMailEnvioNombre = c.String(maxLength: 50, unicode: false),
					StrCuentaEnvio = c.String(maxLength: 50, unicode: false),
					StrPwdMailEnvio = c.String(maxLength: 50, unicode: false),
					StrHostEnvio = c.String(maxLength: 50, unicode: false),
					IntPuertoEnvio = c.Int(nullable: false, defaultValueSql: "(0)"),
					BitSslEnvio = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					StrMailEnvioCCO = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntIdEmpresa, t.StrtipoCorreo })
				.ForeignKey("dbo.TblTiposCorreo", t => t.StrtipoCorreo)
				.ForeignKey("dbo.TblEmpresas", t => t.IntIdEmpresa)
				.Index(t => t.IntIdEmpresa)
				.Index(t => t.StrtipoCorreo);

			CreateTable(
				"dbo.TblTiposCorreo",
				c => new
				{
					StrIdTipoCorreo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipoCorreo);

			CreateTable(
				"dbo.TblPresupuesto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrCuenta, t.StrSucursal, t.StrCCosto, t.StrSubCCosto })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal }, cascadeDelete: true)
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuenta })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCuenta })
				.Index(t => new { t.IntEmpresa, t.StrCCosto });

			CreateTable(
				"dbo.TblPlanContablePCGA",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTercero2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoTercero2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntReferencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoRef = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSucursal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSubCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActivoFijo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBase = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrCuentaEQ = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCuenta });

			CreateTable(
				"dbo.TblDetalleDocumentosGastos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntRegistro = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCcosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCcosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTRet = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntVrRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTIva = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntVrIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTRIva = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntVrRIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntNaturaleza = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntRegistro })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCcosto })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCcosto })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCcosto })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblPlanContableNIIF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrIdCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTercero2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoTercero2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntReferencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSaldoRef = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSucursal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSubCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActivoFijo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBase = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuentaEQ = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCuenta });

			CreateTable(
				"dbo.TblDetallePagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntRecibo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntRegistro = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCuota = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrGrupo = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTipoCartera = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPago = c.Decimal(nullable: false, precision: 18, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntGrupo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocRef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntNaturaleza = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo, t.IntRegistro })
				.ForeignKey("dbo.TblConceptosPago", t => t.StrConcepto)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblDocPagos", t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo }, cascadeDelete: true)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => t.StrConcepto)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblConceptosPago",
				c => new
				{
					StrIdConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipoConcepto = c.Short(defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntOperacion = c.Int(defaultValueSql: "(0)"),
					IntCartera = c.Short(defaultValueSql: "(0)"),
					IntComision = c.Int(defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntActualizaValor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidasaldocartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdConceptoPago);

			CreateTable(
				"dbo.TblSubCCosto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdSubCCosto });

			CreateTable(
				"dbo.TblDetalleDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSerie = c.String(nullable: false, maxLength: 100, unicode: false, defaultValueSql: "(0)"),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSerie2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSerie3 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntId = c.Int(nullable: false, identity: true),
					IntCantidadDoc = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorTotal = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrImpuesto1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorCosto = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorUnitarioW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDocRefD = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCostoAgregado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntReteFte = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoI = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVUSaldoI = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVUSaldoF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDescripcion1 = c.String(maxLength: 500, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImpresion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntGratis = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntVlrBaseImpto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBienCubierto = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrActivoFijo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntRegistroTransporte = c.Boolean(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion })
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor })
				.ForeignKey("dbo.TblPresentacion", t => new { t.StrProducto, t.StrUnidad })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega)
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor })
				.Index(t => new { t.StrProducto, t.StrUnidad })
				.Index(t => t.IntBodega);

			CreateTable(
				"dbo.TblDetalleListaChequeo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSerie = c.String(nullable: false, maxLength: 100, unicode: false, defaultValueSql: "(0)"),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntItem = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrNotas = c.String(maxLength: 500, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					StrReferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrReferencia1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrPParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCaracteristica1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCaracteristica2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCaracteristica3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCaracteristica4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCaracteristica5 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Impresiones = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntBodegaDes = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrContacto = c.String(maxLength: 50, unicode: false),
					StrNGuia = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.IntItem })
				.ForeignKey("dbo.TblDetalleDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion });

			CreateTable(
				"dbo.TblLotes",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatProduccion = c.DateTime(defaultValueSql: "getdate()"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatVencimiento = c.DateTime(defaultValueSql: "getdate()"),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUltUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUsuarioUbico = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPeso = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					StrEAN = c.String(maxLength: 50, unicode: false),
					StrSKU = c.String(maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false, identity: true),
					IntDias = c.Int(defaultValueSql: "(0)"),
					IntCotizacion = c.Int(defaultValueSql: "(0)"),
					IntProceso = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntPrecio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblFisicoTmp",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					DatFecha = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFisico = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor }, cascadeDelete: true)
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblPresentacion",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrUnidad })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblSucursales",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrIdSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntDato1 = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdSucursal });

			CreateTable(
				"dbo.TblVariablesDetalle",
				c => new
				{
					IntVariable = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCcosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCcosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPresupuesto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrAnalisisCausa = c.String(unicode: false),
					StrPropuesta = c.String(unicode: false),
					BolCumple = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					BolReqAccion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntAccion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntVariable, t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrSucursal, t.StrCcosto, t.StrSubCcosto, t.StrReferencia })
				.ForeignKey("dbo.TblVariables", t => t.IntVariable)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCcosto })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => t.IntVariable)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCcosto })
				.Index(t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblVariables",
				c => new
				{
					IntIdVariable = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Short(defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					StrArea = c.String(maxLength: 50, unicode: false),
					StrFrecuencia = c.String(maxLength: 50, unicode: false),
					StrFuente = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdVariable);

			CreateTable(
				"dbo.TblRetRegimen",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTerceroReg = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroResp05 = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IntTerceroResp07 = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntTerceroResp09 = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntTerceroGranC = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntTerceroAutoR = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntIva = c.Boolean(defaultValueSql: "(0)"),
					IntRetIva = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					BolRetFuente = c.Boolean(defaultValueSql: "(0)"),
					BolRetCree = c.Boolean(defaultValueSql: "(1)"),
					IntRetIvaSubTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetIca = c.Boolean(defaultValueSql: "(1)"),
					IntRestaRetFte = c.Boolean(defaultValueSql: "(0)"),
					IntRestaRetIva = c.Boolean(defaultValueSql: "(0)"),
					IntRestaRetIca = c.Boolean(defaultValueSql: "(0)"),
					IntPersonaReg = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntTerceroReg, t.IntTerceroResp05, t.IntTerceroResp07, t.IntTerceroResp09, t.IntTerceroGranC, t.IntTerceroAutoR })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblTransacciones",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipoTransaccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntOperacionDoc = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntFacturaE = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFactura = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPuntoVenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoDocumentoElectronico = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPagoF3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIva = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntIvaIncluido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIvaMonofasico = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManImpuesto1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBaseReteFteXTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBaseReteIvaXTercero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntBaseReteCreeAIU = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActividadCreetercero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPrecioUnitario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCxC = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCxP = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRevCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCarteraOtroPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSoloNeto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntManCuotas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIntervaloCuotas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManInteres = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCapPorIntereses = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCapCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDefaultCartera = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntDctoRef = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaDocRef = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodega = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodegaDestino = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodegaAux = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVendedor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVendedorUsuario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPedido = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntGestionPedidos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntVinculado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImagenes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCasos = c.Short(defaultValueSql: "(0)"),
					IntResumen = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImpresionLote = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEmailAuto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEmailDependencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntParametro1 = c.Short(defaultValueSql: "(0)"),
					IntOpControlReferencia = c.Short(defaultValueSql: "(0)"),
					IntControlReferencia = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPagos = c.Short(defaultValueSql: "(0)"),
					IntForPagoDIAN = c.Short(defaultValueSql: "(0)"),
					IntConceptoDocAdicional = c.Short(defaultValueSql: "(0)"),
					IntGratis = c.Short(defaultValueSql: "(0)"),
					IntVlrBaseImpto = c.Short(defaultValueSql: "(0)"),
					IntTalla = c.Short(defaultValueSql: "(0)"),
					IntColor = c.Short(defaultValueSql: "(0)"),
					IntLote = c.Short(defaultValueSql: "(0)"),
					IntManReferencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTextoReferencia = c.String(maxLength: 50, unicode: false),
					IntValReferencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaTotal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAjuste = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAjusteValor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCampoProdDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBaseImptoDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaDescuento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapPorDescuento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoPrioridad1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoPrioridad2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoPrioridad3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescMaxPrioridad1 = c.Short(nullable: false, defaultValueSql: "(4)"),
					IntDescMaxPrioridad2 = c.Short(nullable: false, defaultValueSql: "(3)"),
					IntDescMaxPrioridad3 = c.Short(nullable: false, defaultValueSql: "(2)"),
					IntDescMaxPrioridad4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoAplicacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaPorDescuento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoFin = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDescuentoFinProd = c.Short(defaultValueSql: "(0)"),
					IntTipoCosteo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMuestraCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMuestraExistencias = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIvaenCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMuestra = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrPrefijo = c.String(maxLength: 50, unicode: false),
					StrResolucion = c.String(maxLength: 80, unicode: false),
					DatFechaAprob = c.DateTime(),
					DatFechaResol = c.DateTime(),
					DatFechaIniResol = c.DateTime(),
					IntDocI = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDocF = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrNumResolucion = c.String(maxLength: 80, unicode: false),
					StrIdSetDian = c.String(maxLength: 50, unicode: false),
					StrClaveTecnicaDIAN = c.String(maxLength: 150, unicode: false),
					IntControlRangos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAvisoRango = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAvisoRangoDias = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntMandatario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManejaAnexos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVersionFe = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoFacturaE = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocRefDian = c.Short(defaultValueSql: "(0)"),
					InDespatchReference = c.Short(defaultValueSql: "(4)"),
					IntAdditionalReference = c.Short(defaultValueSql: "(5)"),
					IntFechaAdditionalReference = c.Short(defaultValueSql: "(5)"),
					IntReceiptDocument = c.Short(defaultValueSql: "(5)"),
					IntAgrupaDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IntObservacionTercero = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntManConsecutivo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlCambios = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManLista = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidadUno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidadMinima = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMuestraCantidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManFactor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCalculoFactor = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrFactorTexto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Factor')"),
					IntNoCantidadFactor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFactorFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTotalCantidadXFactor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaCantidadFactor = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAsignaFactor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntControlExistencias = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntManEvento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSerie = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIncrementaSerie = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSerie1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSerie2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSerie3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManDocRefD = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManEnsamble = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTrEnsamble = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTipoEnsamble = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEnsamblexBodega = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManMenudeo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPermiteAjuste = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccionPedido = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTipoComprobante = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntVisible = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntProductoProduccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidadProduccion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntVrUnitarioProduccion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPermitePago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoReciboPago = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConceptoPago = c.String(maxLength: 50, unicode: false),
					StrTipoCarteraDiferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntBloqueaPagoNoTercero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntIncluyeProductoEnsamble = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActualizaIvaIncluido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActualizaConsecutivo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPlazoDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTotalesManual = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoPedido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCausacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroRfcia = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNombreTerceroRef = c.String(maxLength: 50, unicode: false),
					StrTipoTerceroRef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IntBasesTerceroReferencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntGenDocumento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntGenDocumentoCar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccionGenDocumento = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPorcentajeGen = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDocumentoAuxTerceroAux = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrMonedaDocAux = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntFecha1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFecha2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormatoFecha = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntManReferencia2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTextoReferencia2 = c.String(maxLength: 50, unicode: false),
					IntManReferencia3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTextoReferencia3 = c.String(maxLength: 50, unicode: false),
					IntReferenciaDatosLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSmartPdfAdjunto = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCampania = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntFletes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFleteNoBases = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFleteXCiudad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManejaPuntos = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatVencePuntos = c.DateTime(storeType: "date"),
					IntMuestraTexto1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAnchoRef1 = c.Short(nullable: false, defaultValueSql: "(1000)"),
					IntUtilidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCapturaEncabezado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntManClase = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLocalEnc = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInicial = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrBodegaDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBodegaDDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTerceroDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrClaseDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrFPAnticiposDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCCostoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCostoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursalesDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTransaccionDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrFormaDePagoDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('1')"),
					StrConceptoDocAdicionalDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTipoCarteraDef = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntFinal = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiferencia = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValidaPrecio1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSucursal = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManSubCCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntContFecha = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFechas = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrFecha1 = c.String(maxLength: 50, unicode: false),
					StrFecha2 = c.String(maxLength: 50, unicode: false),
					StrFecha3 = c.String(maxLength: 50, unicode: false),
					StrFecha4 = c.String(maxLength: 50, unicode: false),
					StrFechaDif = c.String(maxLength: 50, unicode: false),
					IntBloqueaPrecioMenorCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntListaPreciosMinimo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidadHoras = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoEvento = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMoneda = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCargarF8 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntCCostoDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImportar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCostoAlImportar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManMoneda = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSucursalDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSubCCostoDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVendedorDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTerceroDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntVinculadoDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAlfaRef2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAlfaRef3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCuadre = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValParametro1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValParametro2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValParametro3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValParametro4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrValParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Valor 1')"),
					StrValParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Valor 2')"),
					StrValParametro3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Valor 3')"),
					StrValParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Valor 4')"),
					IntPorValParametro1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorValParametro2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorValParametro3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorValParametro4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAplicaValParametro1 = c.Short(defaultValueSql: "(0)"),
					IntAplicaValParametro2 = c.Short(defaultValueSql: "(0)"),
					IntAplicaValParametro3 = c.Short(defaultValueSql: "(0)"),
					IntAplicaValParametro4 = c.Short(defaultValueSql: "(0)"),
					StrDescDianVal1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescDianVal2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescDianVal3 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescDianVal4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntEditableValor1 = c.Short(defaultValueSql: "(1)"),
					IntEditableValor2 = c.Short(defaultValueSql: "(1)"),
					IntEditableValor3 = c.Short(defaultValueSql: "(1)"),
					IntEditableValor4 = c.Short(defaultValueSql: "(1)"),
					IntPorOrigen1 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorMaximo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSumValaTotal = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAfectaCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlFechaLote = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMensajeMAx = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMensajeMin = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBloqueoFecha = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodegaDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormaPagoCap = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManReferencia1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTextoReferencia1 = c.String(maxLength: 50, unicode: false),
					IntAlfaRef1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCargaDescripcion1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormatoFactura = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormato1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormato2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImprimeCant0 = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrPagoAbr = c.String(maxLength: 1, unicode: false),
					IntTipoPago = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNit = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTercero2Detalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMuestraCxcYCxp = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMonedaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManCartera = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntBase = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCuenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComision = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTerceroDefecto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAccion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipoReciboAux = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntCambiar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBeneficiario = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntOrigenConceptoPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocRefF9 = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrComprobante = c.String(maxLength: 50, unicode: false),
					IntCostoAgregado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValidaCantidad = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntUndMedida = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCambiaVrUnitario = c.Short(defaultValueSql: "(0)"),
					IntRegrabaDoc = c.Short(defaultValueSql: "(0)"),
					IntValidaCosto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesDet = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesCartera = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDecimalesTotales = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActPosVenta = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManPresupuesto = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntPermitePedidoCero = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntBtnTerminar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManUbicacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValorPagoPasarela = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAccionGestionPedido = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExtensionDIAN = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCostoAValidar = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCostoXEtapas = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntOrigenPrecioUnitario = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTextoFormatoMovil = c.String(maxLength: 500, unicode: false),
					IntPosicionTextoFormatoMovil = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntFormatoMovil = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEnvioGratis = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntPagoContraEntrega = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntRecoleccionTienda = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntPaqueteTienda = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntManejaEnvio = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntPlazoDesFinanciero = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntFormaPagoDian = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntSincronizaWS = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntAlertaAnexos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEditAlertaCasos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEdadxFechaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntActivoFijo = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntControlUVT = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdTransaccion });

			CreateTable(
				"dbo.TblFormatosTransaccion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormato = c.Int(nullable: false),
					StrLinea = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.IntFormato })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.StrTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrTransaccion });

			CreateTable(
				"dbo.TblParametrosContabilidadAdm",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCabeza = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntValor = c.String(maxLength: 50, unicode: false),
					StrFPago = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					IntRegimenTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					IntResp05 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrParametro1Tercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrTarActividad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrCartera = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrVendedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrLinea = c.String(maxLength: 100, unicode: false, defaultValueSql: "(N'*')"),
					StrIva = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrImpuesto1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrIRetFte = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrSucursalF = c.String(maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrCCostoF = c.String(maxLength: 100, unicode: false, defaultValueSql: "('*')"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrNaturaleza = c.Int(defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'=')"),
					IntOriCCosto = c.Int(defaultValueSql: "(0)"),
					StrCCosto = c.String(nullable: false, maxLength: 100, unicode: false, defaultValueSql: "(N'=')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'=')"),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrAgrupar = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntBase2 = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Int(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntCabeza, t.IntId })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblRecaudos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					DatFecha = c.DateTime(storeType: "date"),
					StrBanco = c.String(maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					StrProcedencia = c.String(maxLength: 50, unicode: false),
					StrMedios = c.String(maxLength: 50, unicode: false),
					IntNroOperacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAutorizacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCodigoEntidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCodigoSucursal = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSecuencia = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCausalDev = c.String(maxLength: 50, unicode: false),
					StrReferencia1 = c.String(maxLength: 100, unicode: false),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => t.StrBanco)
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblDocParametro1",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblSaldoPedidos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntDocumentoRef = c.String(nullable: false, maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPedidoInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoAnterior = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFactor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.StrVinculado, t.StrProducto, t.StrSerie1, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.IntDocumentoRef })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblTransaccionesCaja",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdTransaccion, t.StrIdCaja })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntIdTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntIdTransaccion });

			CreateTable(
				"dbo.TblTransaccionesRestriccion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntAccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrMensaje = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.IntTipo, t.StrValor, t.IntValor })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.StrTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrTransaccion });

			CreateTable(
				"dbo.TblTransaccionUsuario",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.IntTransaccion, t.StrUsuario })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblSaldosBancos",
				c => new
				{
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntSaldoI = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoF = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo, t.StrBanco, t.IntEmpresa })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrBanco)
				.Index(t => t.IntEmpresa);

			CreateTable(
				"dbo.TblVendedores",
				c => new
				{
					StrIdVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrCargo = c.String(maxLength: 50, unicode: false),
					StrCedula = c.String(maxLength: 50, unicode: false),
					StrSupervisor = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntListaPrecios = c.Short(defaultValueSql: "(0)"),
					StrReferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPwd = c.String(maxLength: 10, unicode: false),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrVendDato1 = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdVendedor);

			CreateTable(
				"dbo.TblOportunidadesEntradas",
				c => new
				{
					IdEntrada = c.Int(nullable: false, identity: true),
					BolSexo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrEdad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferenciaLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferenciaMarca = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPresupuesto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntArticuloPara = c.Int(defaultValueSql: "(0)"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrFuente = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrOportunidad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdEntrada)
				.ForeignKey("dbo.TblFuentes", t => t.StrFuente)
				.ForeignKey("dbo.TblReferenciaLinea", t => t.StrReferenciaLinea)
				.ForeignKey("dbo.TblReferenciaMarca", t => t.StrReferenciaMarca)
				.ForeignKey("dbo.TblOportunidades", t => t.StrOportunidad)
				.ForeignKey("dbo.TblOportunidadesEdades", t => t.StrEdad)
				.ForeignKey("dbo.TblOportunidadesPresupuesto", t => t.StrPresupuesto)
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrEdad)
				.Index(t => t.StrReferenciaLinea)
				.Index(t => t.StrReferenciaMarca)
				.Index(t => t.StrPresupuesto)
				.Index(t => t.StrVendedor)
				.Index(t => t.StrFuente)
				.Index(t => t.StrOportunidad)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblFuentes",
				c => new
				{
					IdFuente = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdFuente);

			CreateTable(
				"dbo.TblOportunidades",
				c => new
				{
					IdOportunidad = c.String(nullable: false, maxLength: 50, unicode: false),
					Empresa = c.Int(),
					Nombre = c.String(maxLength: 50, unicode: false),
					Direccion = c.String(maxLength: 100, unicode: false),
					Telefono = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					Email = c.String(maxLength: 50, unicode: false),
					Contacto = c.String(maxLength: 50, unicode: false),
					Cargo = c.String(maxLength: 50, unicode: false),
					Emailcontacto = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Usuario = c.String(maxLength: 50, unicode: false),
					Interes = c.String(maxLength: 50, unicode: false),
					Fecha = c.DateTime(storeType: "smalldatetime"),
					CierreEst = c.DateTime(storeType: "smalldatetime"),
					PrActual = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					Satisfaccion = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Fuente = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					Vendedor = c.String(maxLength: 50, unicode: false),
					Parametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					Parametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					PrCompetidor = c.String(maxLength: 50, unicode: false),
					Presupuesto = c.Int(),
					Estado = c.String(maxLength: 50, unicode: false),
					FechaCierre = c.DateTime(storeType: "smalldatetime"),
					Resultado = c.String(maxLength: 50, unicode: false),
					Causa = c.String(maxLength: 50, unicode: false),
					Observaciones = c.String(maxLength: 2000, unicode: false),
					Contacto2 = c.String(maxLength: 50, unicode: false),
					TelContacto2 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCrmParametro2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdOportunidad)
				.ForeignKey("dbo.TblEstado", t => t.Estado)
				.ForeignKey("dbo.TblCausas", t => t.Causa)
				.ForeignKey("dbo.TblCrmParametro1", t => t.StrCrmParametro1)
				.ForeignKey("dbo.TblCrmParametro2", t => t.StrCrmParametro2)
				.ForeignKey("dbo.TblResultados", t => t.Resultado)
				.Index(t => t.Estado)
				.Index(t => t.Resultado)
				.Index(t => t.Causa)
				.Index(t => t.StrCrmParametro1)
				.Index(t => t.StrCrmParametro2);

			CreateTable(
				"dbo.TblCausas",
				c => new
				{
					StrIdCausa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCausa);

			CreateTable(
				"dbo.TblEventos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntIdEvento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					Oportunidad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSolicito = c.String(maxLength: 150, unicode: false),
					StrRecibio = c.String(maxLength: 50, unicode: false),
					StrAtendio = c.String(maxLength: 50, unicode: false),
					StrUsuarioAsignado = c.String(maxLength: 50, unicode: false),
					StrUsuarioCerro = c.String(maxLength: 50, unicode: false),
					DatFechaSol = c.DateTime(),
					StrReferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTipoEventoI = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDescripcion = c.String(maxLength: 1000, unicode: false),
					StrDiagnostico = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFechaDiagnostico = c.DateTime(),
					DatFechaCerro = c.DateTime(),
					DatFechaUltAct = c.DateTime(),
					DatFechaProy = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					StrSolucion = c.String(maxLength: 1000, unicode: false),
					StrCausa = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrArea = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTiempo = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntActualizado = c.Short(defaultValueSql: "(0)"),
					IntPrioridad = c.Short(defaultValueSql: "(0)"),
					StrTipoEvento = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntNivel = c.Short(defaultValueSql: "(1)"),
					IntEstado = c.String(maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					StrVersion = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntReqAccion = c.Short(defaultValueSql: "(0)"),
					IntAccion = c.Int(),
					IntSatisfaccion = c.Short(defaultValueSql: "(0)"),
					IntEnvioEmail = c.Short(defaultValueSql: "(0)"),
					IntEventoOrigen = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					DatFechaInicio = c.DateTime(),
					StrParametro4 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPorAvance = c.Int(),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdEvento })
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblEstado", t => t.IntEstado)
				.ForeignKey("dbo.TblNivelEvento", t => t.IntNivel)
				.ForeignKey("dbo.TblPrioridadesEventos", t => t.IntPrioridad)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia)
				.ForeignKey("dbo.TblVersiones", t => t.StrVersion)
				.ForeignKey("dbo.TblCausas", t => t.StrCausa)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrCausa)
				.Index(t => t.IntPrioridad)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.IntNivel)
				.Index(t => t.IntEstado)
				.Index(t => t.StrVersion);

			CreateTable(
				"dbo.TblDetalleEventos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEvento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntId = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrActividad = c.String(maxLength: 50, unicode: false),
					IdCita = c.Int(),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					DatFechaF = c.DateTime(),
					StrAtendio = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 1000, unicode: false),
					IntEstadoEvento = c.String(maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					IntNivel = c.Short(defaultValueSql: "(1)"),
					StrTipoEvento = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrUsuarioEmail = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntEvento, t.IntId })
				.ForeignKey("dbo.TblEventos", t => new { t.IntEmpresa, t.IntEvento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntEvento });

			CreateTable(
				"dbo.TblEstado",
				c => new
				{
					IntIdEstado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEditar = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntFecha = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntColor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEstado);

			CreateTable(
				"dbo.TblEstadosXTipoEvento",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntOrden = c.Int(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.StrEstado })
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblEstado", t => t.StrEstado)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.StrEstado);

			CreateTable(
				"dbo.TblTiposEvento",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControl = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblNivelEvento",
				c => new
				{
					IntIdNivel = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdNivel);

			CreateTable(
				"dbo.TblPrioridadesEventos",
				c => new
				{
					IntIdCodigo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntColor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdCodigo);

			CreateTable(
				"dbo.TblReferencias",
				c => new
				{
					StrIdReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					StrMarca = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrModelo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSerie = c.String(maxLength: 50, unicode: false),
					StrMotor = c.String(maxLength: 50, unicode: false),
					StrChasis = c.String(maxLength: 50, unicode: false),
					StrCapacidad = c.String(maxLength: 50, unicode: false),
					StrMastil = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(defaultValueSql: "getdate()"),
					StrProveedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValidacion = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrTipoCombustible = c.String(maxLength: 50, unicode: false),
					IntControl = c.Int(defaultValueSql: "(0)"),
					IntControlActual = c.Int(defaultValueSql: "(0)"),
					IntControlMes = c.Int(defaultValueSql: "(0)"),
					DatFechaControl = c.DateTime(defaultValueSql: "getdate()"),
					StrLinea = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrAnoFab = c.String(maxLength: 4, unicode: false),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					IntMarcado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdReferencia)
				.ForeignKey("dbo.TblReferenciaLinea", t => t.StrLinea)
				.ForeignKey("dbo.TblReferenciaMarca", t => t.StrMarca)
				.Index(t => t.StrMarca)
				.Index(t => t.StrLinea);

			CreateTable(
				"dbo.TblEncCabeza",
				c => new
				{
					IntEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNroEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrReferencia = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUsuario = c.String(maxLength: 50, unicode: false, defaultValueSql: "('admin')"),
					DatFecha = c.DateTime(),
					StrRespondio = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEncuesta, t.IntNroEncuesta })
				.ForeignKey("dbo.TblEncuestas", t => t.IntEncuesta)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario, cascadeDelete: true)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.IntEncuesta)
				.Index(t => t.StrTercero)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblEncDetalle",
				c => new
				{
					IntEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNroEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipoPregunta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPregunta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCalificacion = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservacion = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEncuesta, t.IntNroEncuesta, t.IntTipoPregunta, t.IntPregunta })
				.ForeignKey("dbo.TblEncCabeza", t => new { t.IntEncuesta, t.IntNroEncuesta }, cascadeDelete: true)
				.Index(t => new { t.IntEncuesta, t.IntNroEncuesta });

			CreateTable(
				"dbo.TblEncuestas",
				c => new
				{
					IntEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipoEncuesta = c.Int(defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntEncuesta)
				.ForeignKey("dbo.TblEncTipoEncuestas", t => t.IntTipoEncuesta)
				.Index(t => t.IntTipoEncuesta);

			CreateTable(
				"dbo.TblEncTipoEncuestas",
				c => new
				{
					IntIdTipoEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoEncuesta);

			CreateTable(
				"dbo.TblUsuarios",
				c => new
				{
					StrIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 256, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					IntPerfil = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMensajeEnNuevo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntExportacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImpresionDos = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrImpresora = c.String(maxLength: 150, unicode: false),
					IntCargarDatos = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrMoneda = c.String(maxLength: 50, unicode: false),
					StrArea = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntCosto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAnulaDocumentos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEliminaDocumentos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCapturaImpresora = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEmpresaAd = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAnoAd = c.Short(nullable: false, defaultValueSql: "(2012)"),
					IntPeriodoAd = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoAd = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEstacionAd = c.String(maxLength: 50, unicode: false),
					DatUaAd = c.DateTime(),
					IntEmpresaCo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAnoCo = c.Short(nullable: false, defaultValueSql: "(2012)"),
					IntPeriodoCo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoCo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEstacionCo = c.String(maxLength: 50, unicode: false),
					DatUaCo = c.DateTime(),
					IntModoCo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntEmpresaNo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAnoNo = c.Short(nullable: false, defaultValueSql: "(2012)"),
					IntPeriodoNo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoNo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEstacionNo = c.String(maxLength: 50, unicode: false),
					DatUaNo = c.DateTime(),
					IntEmpresaPo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAnoPo = c.Short(nullable: false, defaultValueSql: "(2012)"),
					IntPeriodoPo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoPo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEstacionPo = c.String(maxLength: 50, unicode: false),
					DatUaPo = c.DateTime(),
					StrTerceroSmart = c.String(maxLength: 50, unicode: false),
					Grafico = c.Short(nullable: false, defaultValueSql: "(0)"),
					ImgUsuario = c.Binary(),
					ColorUsuario = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstadoUsuario = c.Short(nullable: false, defaultValueSql: "(1)"),
					ExportarInformes = c.Short(nullable: false, defaultValueSql: "(1)"),
					OtrosUsuarios = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntProcesos = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntUsuarioExterno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IdToken = c.Guid(),
					DatFechaToken = c.DateTime(),
					DatFechaSeguridad = c.DateTime(),
					IntClick = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrCelular = c.String(maxLength: 50, unicode: false),
					StrNombreRemitente = c.String(maxLength: 50, unicode: false),
					StrEmailRemitente = c.String(maxLength: 50, unicode: false),
					IntEnvioEmail = c.Int(nullable: false, defaultValue: 0, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdUsuario);

			CreateTable(
				"dbo.TblCitas",
				c => new
				{
					IdCita = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					Oportunidad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrActividad = c.String(maxLength: 50, unicode: false),
					StrParametro1 = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntEvento = c.Int(defaultValueSql: "(0)"),
					DatInicio = c.DateTime(defaultValueSql: "(0)"),
					DatFinal = c.DateTime(),
					IntEstado = c.Short(defaultValueSql: "(5)"),
					IntClasificacion = c.Int(),
					BitAgendar = c.Boolean(defaultValueSql: "(1)"),
					BitTodoDia = c.Boolean(),
					BitRecordar = c.Boolean(),
					BitVolverRecordar = c.Boolean(),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					StrUsuarioCreo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('admin')"),
					DatFechaCreo = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdCita)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrUsuario)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblHistoricoClics",
				c => new
				{
					IntIdConsulta = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false),
					DatFechaConsulta = c.DateTime(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntUsuarioTipo = c.Short(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrFiltroBusqueda = c.String(nullable: false, maxLength: 50, unicode: false),
					IntStockActual = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntCompras = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					DatFechaInforme = c.DateTime(),
					StrUsuarioInforme = c.String(maxLength: 50, unicode: false),
					StrIdentificadorClic = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdConsulta)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblOpcXUsuario",
				c => new
				{
					Aplicacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('admin')"),
					Activado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Editar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Ingresar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Eliminar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Anular = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Imprimir = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Gestion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Servicios = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Opcion, t.Usuario })
				.ForeignKey("dbo.TblOpciones", t => new { t.Aplicacion, t.Opcion }, cascadeDelete: true)
				.ForeignKey("dbo.TblUsuarios", t => t.Usuario, cascadeDelete: true)
				.Index(t => new { t.Aplicacion, t.Opcion })
				.Index(t => t.Usuario);

			CreateTable(
				"dbo.TblOpciones",
				c => new
				{
					Aplicacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Descripcion = c.String(maxLength: 255, unicode: false, defaultValueSql: "(0)"),
					Menu = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Edicion = c.Int(nullable: false, defaultValueSql: "(1)"),
					control = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					OpcionPadre = c.String(maxLength: 50, unicode: false),
					IdImagen = c.Int(nullable: false, defaultValueSql: "(0)"),
					Auditoria = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntActual = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHabAuditoria = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrUrl = c.String(maxLength: 255, unicode: false),
					StrClaseCss = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.IdOpcion });

			CreateTable(
				"dbo.TblOpcXPerfil",
				c => new
				{
					Aplicacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Activado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Editar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Ingresar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Eliminar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Anular = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Imprimir = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Gestion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Servicios = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Opcion, t.Perfil })
				.ForeignKey("dbo.TblOpciones", t => new { t.Aplicacion, t.Opcion }, cascadeDelete: true)
				.Index(t => new { t.Aplicacion, t.Opcion });

			CreateTable(
				"dbo.TblUsuariosCaja",
				c => new
				{
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					strIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdCaja, t.strIdUsuario })
				.ForeignKey("dbo.TblUsuarios", t => t.strIdUsuario, cascadeDelete: true)
				.Index(t => t.strIdUsuario);

			CreateTable(
				"dbo.TblUsuariosMesas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrMesa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrMesa, t.StrEstablecimiento, t.StrUsuario })
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblUsuariosXPerfil",
				c => new
				{
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Activado = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Perfil, t.Usuario })
				.ForeignKey("dbo.TblUsuarios", t => t.Usuario, cascadeDelete: true)
				.Index(t => t.Usuario);

			CreateTable(
				"dbo.TblReferenciaLinea",
				c => new
				{
					StrIdReferenciaLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdReferenciaLinea);

			CreateTable(
				"dbo.TblReferenciaMarca",
				c => new
				{
					StrIdReferenciaMarca = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdReferenciaMarca);

			CreateTable(
				"dbo.TblReferenciasTercero",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFechaI = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrCodLic = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					DatFechaF = c.DateTime(defaultValueSql: "getdate()"),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
					StrComentario = c.String(maxLength: 50, unicode: false),
					StrEspecificaciones = c.String(maxLength: 1000, unicode: false),
					IntCantidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Int(nullable: false, defaultValueSql: "(12)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRenovacion = c.Boolean(defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValorContrato = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrReferencia, t.StrTercero, t.DatFechaI })
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblVersiones",
				c => new
				{
					StrIdVersion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdVersion);

			CreateTable(
				"dbo.TblAplicativosActualizacion",
				c => new
				{
					IntIdAplicativo = c.Int(nullable: false),
					StrVersion = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntIdAplicativo, t.StrVersion })
				.ForeignKey("dbo.TblAplicativos", t => t.IntIdAplicativo)
				.ForeignKey("dbo.TblVersiones", t => t.StrVersion)
				.Index(t => t.IntIdAplicativo)
				.Index(t => t.StrVersion);

			CreateTable(
				"dbo.TblAplicativos",
				c => new
				{
					IntIdAplicativo = c.Int(nullable: false),
					IntEmpresa = c.Int(defaultValueSql: "(1)"),
					StrCod = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntEdicion = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNroCompanias = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNroEmpresas = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNroEstaciones = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNroAccesos = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					DatFechaFin = c.DateTime(),
					IntEstacionesComprados = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEtapa = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntEstado = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFechaAct = c.DateTime(),
					StrIp = c.String(maxLength: 200, unicode: false),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrObservacionVerificacion = c.String(unicode: false),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					StrDP1 = c.String(maxLength: 50, unicode: false),
					StrDPS1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDP1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTerceroDPS1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrIpWeb = c.String(maxLength: 200, unicode: false),
				})
				.PrimaryKey(t => t.IntIdAplicativo);

			CreateTable(
				"dbo.TblEstacionesLic",
				c => new
				{
					IntIdEstacion = c.Int(nullable: false),
					IntIdAplicativo = c.Int(),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrPIN = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IntEstado = c.Int(),
					IntAccesos = c.Int(defaultValueSql: "(1)"),
					StrLog = c.String(unicode: false),
					IntVersionBd = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFechaAct = c.DateTime(),
					StrObservacionVerificacion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEstacion)
				.ForeignKey("dbo.TblAplicativos", t => t.IntIdAplicativo, cascadeDelete: true)
				.Index(t => t.IntIdAplicativo);

			CreateTable(
				"dbo.TblCrmParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblCrmParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblResultados",
				c => new
				{
					IdResultado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdResultado);

			CreateTable(
				"dbo.TblOportunidadesEdades",
				c => new
				{
					StrIdOportunidadesEdades = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdOportunidadesEdades);

			CreateTable(
				"dbo.TblOportunidadesPresupuesto",
				c => new
				{
					StrIdOportunidadesPresupuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdOportunidadesPresupuesto);

			CreateTable(
				"dbo.TblParametrosComisiones",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNro = c.Int(nullable: false),
					StrTipo = c.String(maxLength: 50, unicode: false),
					IntValorVenta = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComVenta = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRecaudo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComRecaudo1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango5 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango6 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntComRecaudo7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRango7 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.IntNro })
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor, cascadeDelete: true)
				.Index(t => t.StrVendedor);

			CreateTable(
				"dbo.TblVinculados",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIdVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrNombre = c.String(maxLength: 150, unicode: false, defaultValueSql: "('Dependencia')"),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrZona = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSector = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBarrio = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTipoTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrContacto = c.String(maxLength: 50, unicode: false),
					StrEan = c.String(maxLength: 50, unicode: false),
					IntCupo = c.Int(defaultValueSql: "(0)"),
					StrMail = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.IntIdVinculado })
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrVendedor);

			CreateTable(
				"dbo.TblNetos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFormaPago = c.Short(defaultValueSql: "(0)"),
					StrEntidadF = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrValorLetras = c.String(maxLength: 255, unicode: false),
					IntRiesgoAFP = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrBancoOr = c.String(maxLength: 50, unicode: false),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntDocumento, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblBancos", t => t.StrBancoOr)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrBancoOr);

			CreateTable(
				"dbo.TblCalendarioNom",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntHoras = c.Short(defaultValueSql: "(0)"),
					IntMes = c.Short(defaultValueSql: "(0)"),
					IntEvento = c.Short(defaultValueSql: "(1)"),
					IntDias = c.Short(defaultValueSql: "(15)"),
					IntFestivos = c.Short(defaultValueSql: "(0)"),
					IntHorasBaseTL = c.Short(defaultValueSql: "(0)"),
					IntFestivosTL = c.Short(defaultValueSql: "(0)"),
					StrTexto1 = c.String(maxLength: 100, unicode: false),
					StrTexto2 = c.String(maxLength: 100, unicode: false),
					IntNovedadesP = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblDeducciones",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblLiquidacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntCuota = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoAnt = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					intAcu = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 250),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento, t.DatFecha, t.DatFechaInicial, t.IntNomina })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblConceptosNom",
				c => new
				{
					StrIdConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntRecargo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTipoConcepto = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntOperacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntFormaLiquida = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValorBase = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRecargoFestivo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCtaCte = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntControlSaldo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRestaHorasBase = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrConceptoDed = c.String(maxLength: 50, unicode: false),
					IntPrioridad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodicidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					StrGrupoUGPP = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntLiquidaPorEmpleado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntGrupo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTipoAusentismo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntOperacionHoras = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntHaceBase1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase5 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase6 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase7 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase8 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase9 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase10 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBase11 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH2 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH3 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH4 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH5 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH6 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH7 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH8 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH9 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH10 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseH11 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseFestivos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHaceBaseOtrosIBC = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrPeriodicidad = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Quincenal')"),
					StrDescripcionPago = c.String(maxLength: 150, unicode: false),
					StrBeneficiarioPago = c.String(maxLength: 150, unicode: false),
					IntPorcentajeBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IntPorBaseParaFiscales = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrCodigoDian = c.String(maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
				})
				.PrimaryKey(t => t.StrIdConcepto)
				.ForeignKey("dbo.TblGruposUGPP", t => t.StrGrupoUGPP)
				.ForeignKey("dbo.TblTipoConceptosNom", t => t.IntTipoConcepto)
				.ForeignKey("dbo.TblUnidades", t => t.StrUnidad)
				.Index(t => t.IntTipoConcepto)
				.Index(t => t.StrUnidad)
				.Index(t => t.StrGrupoUGPP);

			CreateTable(
				"dbo.TblConceptoEmpleado",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrEmpleado })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrConcepto)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblGruposUGPP",
				c => new
				{
					StrIdGrupoUGPP = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntAgrupa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdGrupoUGPP);

			CreateTable(
				"dbo.TblLiqConceptos",
				c => new
				{
					StrConceptoPPal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConceptoLiq = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrConceptoPPal, t.StrConceptoLiq })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConceptoPPal)
				.Index(t => t.StrConceptoPPal);

			CreateTable(
				"dbo.TblNoLiquidables",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRegimen = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrRegimen, t.StrCargo, t.StrEmpleado })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblNovedadesG",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IntProceso = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblNovedadesP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IntProceso = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento, t.DatFecha, t.IntNomina })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblNovedadesTurnoG",
				c => new
				{
					IntTurno = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntTurno, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.IntTurno)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblTurnos",
				c => new
				{
					IntIdTurno = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntHoraI = c.String(maxLength: 50, unicode: false),
					IntHoraF = c.String(maxLength: 50, unicode: false),
					IntHorasBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTrabajaFestivos = c.Short(defaultValueSql: "(0)"),
					IntCompensaFestivos = c.Short(defaultValueSql: "(0)"),
					IntBaseFactura = c.Short(defaultValueSql: "(0)"),
					IntTiempoTurno = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntDescanso = c.Short(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntIdTurno);

			CreateTable(
				"dbo.TblNovedadesTurnoP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTurno = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTurno, t.StrConcepto, t.IntDocumento, t.DatFecha })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.IntTurno)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblSaldosNom",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSaldoAnterior = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIngresos = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntSalidas = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoActual = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntCuota = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntInteres = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrConcepto, t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntDocumento })
				.ForeignKey("dbo.TblPrestamos", t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblPrestamos",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCuota = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTipoConceptosNom",
				c => new
				{
					IntIdTipoConcepto = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoConcepto);

			CreateTable(
				"dbo.TblUnidades",
				c => new
				{
					StrIdUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoDIAN = c.String(maxLength: 6, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdUnidad);

			CreateTable(
				"dbo.TblPagosEmpleado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					intValor = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblEnsamble",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrProductoPPal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProductoSecundario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false, defaultValueSql: "('Und')"),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 255, unicode: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrProductoPPal, t.StrProductoSecundario, t.IntTipo })
				.ForeignKey("dbo.TblProductos", t => t.StrProductoPPal)
				.ForeignKey("dbo.TblProductos", t => t.StrProductoSecundario)
				.Index(t => t.StrProductoPPal)
				.Index(t => t.StrProductoSecundario);

			CreateTable(
				"dbo.TblFacturaSerie",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(defaultValueSql: "('1/1/2008')"),
					DatFechaFinal = c.DateTime(defaultValueSql: "('01/01/2099')"),
					IntCantidad = c.Decimal(precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Int(defaultValueSql: "(0)"),
					IntFactor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Tipo = c.Short(defaultValueSql: "(1)"),
					Grupo = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrProducto, t.StrLocal, t.StrSerie })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProducto)
				.Index(t => t.StrLocal);

			CreateTable(
				"dbo.TblGrupos",
				c => new
				{
					StrIdGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrTexto = c.String(maxLength: 50, unicode: false),
					Producto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					TipoGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPrioridad = c.Int(nullable: false, defaultValueSql: "(0)"),
					Imagen = c.Binary(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdGrupo);

			CreateTable(
				"dbo.TblImpuesto1",
				c => new
				{
					IntIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdCodigo);

			CreateTable(
				"dbo.TblIvas",
				c => new
				{
					IntIdIva = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdIva);

			CreateTable(
				"dbo.TblLineas",
				c => new
				{
					StrIdLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVendedorDetalle = c.Short(defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVerGrupo = c.Short(nullable: false, defaultValueSql: "(0)"),
					Imagen = c.Binary(),
					IdSeguridad = c.Guid(nullable: false),
					IntUVT = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdLinea);

			CreateTable(
				"dbo.TblListaChequeo",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntIdItem = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrLinea, t.IntIdItem })
				.ForeignKey("dbo.TblLineas", t => t.StrLinea)
				.Index(t => t.StrLinea);

			CreateTable(
				"dbo.TblCaracteristicas",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrIdCaracteristica = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntItem = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntCaracteristica = c.Int(nullable: false, defaultValueSql: "('1')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrLinea, t.StrIdCaracteristica })
				.ForeignKey("dbo.TblListaChequeo", t => new { t.StrLinea, t.IntItem })
				.Index(t => new { t.StrLinea, t.IntItem });

			CreateTable(
				"dbo.TblMonedas",
				c => new
				{
					StrIdMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoMonedaIso = c.String(maxLength: 50, unicode: false, defaultValueSql: "('COP')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdMoneda);

			CreateTable(
				"dbo.TblCambioMonedas",
				c => new
				{
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntCambio = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrMoneda, t.DatFecha })
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda, cascadeDelete: true)
				.Index(t => t.StrMoneda);

			CreateTable(
				"dbo.TblNovedadesDocumentos",
				c => new
				{
					Tipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDoc = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSerie = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDocumentoRef = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntCantidad = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IntCantidadAgrupada = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					IntValorUnitario = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEdad = c.Int(defaultValueSql: "(0)"),
					DatFecha = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaI = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaf = c.DateTime(defaultValueSql: "getdate()"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntOrigen = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Tipo, t.IntEmpresa, t.StrTercero, t.StrVinculado, t.StrDoc, t.StrProducto, t.StrLote, t.StrSerie, t.StrSerie1, t.StrDocumentoRef })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblProdParametro1",
				c => new
				{
					StrIdPParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro1);

			CreateTable(
				"dbo.TblProdParametro2",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro3",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro4",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro5",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro6",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProductosEquivalentes",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEquivalente = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProceso = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrEquivalente })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblProductosXCategoria",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCategoria = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrCategoria })
				.ForeignKey("dbo.TblCategoriasProd", t => t.StrCategoria, cascadeDelete: true)
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto)
				.Index(t => t.StrCategoria);

			CreateTable(
				"dbo.TblCategoriasProd",
				c => new
				{
					StrIdCategoria = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 256, unicode: false),
					StrIdCategoriaPadre = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Boolean(nullable: false),
					IntMenu = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCategoria);

			CreateTable(
				"dbo.TblRangosPrecio",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntListaPrecios = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntListaPrecios, t.IntCantidad })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblRetencionFte",
				c => new
				{
					IntIdRetencion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntBase = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorcentajePn = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBaseIca = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorcentajeIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdRetencion);

			CreateTable(
				"dbo.TblTipos",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrConceptoAux = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblCesantiasAno",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDiasLab = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiasPag = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSalario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntInteresesAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrEmpleado })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblEmpleadoEvaluacion",
				c => new
				{
					IntAno = c.Int(nullable: false, defaultValueSql: "(2012)"),
					StrPeriodo = c.String(nullable: false, maxLength: 6, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEvaluacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCalificacion = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntAno, t.StrPeriodo, t.StrEmpleado, t.IntEvaluacion })
				.ForeignKey("dbo.TblEvaluacion", t => t.IntEvaluacion, cascadeDelete: true)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntEvaluacion);

			CreateTable(
				"dbo.TblEvaluacion",
				c => new
				{
					IntIdEvaluacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEvaluacion = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEvaluacion);

			CreateTable(
				"dbo.TblEmpleadosContratos",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoContrato = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrTipoCotizante = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrTipoVinculacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					datFecIngreso = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					DatVenceContrato = c.DateTime(storeType: "date"),
					DatInicioAno = c.DateTime(storeType: "date"),
					IntSalarioActual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSalarioHora = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFecRetiro = c.DateTime(),
					StrMotivoRetiro = c.String(maxLength: 2000, unicode: false),
					DatLiqUltimaNomina = c.DateTime(),
					IntLiqAuxTransporte = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntLiqCesantias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIntCesantias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqVacaciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqPrima = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqSalariosXPagar = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIndemnizacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqOtrosPagos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqDeducciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntdiasLaborados = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntBaseLiquidacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrLiqCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqVacaciones = c.String(maxLength: 50, unicode: false),
					StrLiqPrima = c.String(maxLength: 50, unicode: false),
					StrLiqIndemnizacion = c.String(maxLength: 50, unicode: false),
					IntLiqCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIntCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrLiqCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrOtrosPagos = c.String(maxLength: 200, unicode: false),
					StrDeducciones = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato })
				.ForeignKey("dbo.TblTipoContrato", t => t.IntTipoContrato)
				.ForeignKey("dbo.TblTiposCotizantes", t => t.StrTipoCotizante)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntTipoContrato)
				.Index(t => t.StrTipoCotizante);

			CreateTable(
				"dbo.TblTipoContrato",
				c => new
				{
					IntIdTipoContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcionTipoContrato = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoContrato);

			CreateTable(
				"dbo.TblTiposCotizantes",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblEntidades",
				c => new
				{
					StrIdEntidad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoAch = c.String(maxLength: 50, unicode: false),
					StrCodigoAch1 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdEntidad);

			CreateTable(
				"dbo.TblFondos",
				c => new
				{
					StrIdFondo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDv = c.String(maxLength: 1, unicode: false),
					IntTipo = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdFondo);

			CreateTable(
				"dbo.TblGestionDocumentos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrClaseDoc = c.String(maxLength: 50, unicode: false),
					StrTipoDoc = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrProducto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntEvento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPrimaSem",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSemestre = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
					IntDias = c.Short(defaultValueSql: "(0)"),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntSemestre, t.StrEmpleado })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPuesto",
				c => new
				{
					StrIdPuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdPuesto);

			CreateTable(
				"dbo.TblTurnoLaboradoPeriodo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPuesto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDia1 = c.Int(),
					IntDia2 = c.Int(),
					IntDia3 = c.Int(),
					IntDia4 = c.Int(),
					IntDia5 = c.Int(),
					IntDia6 = c.Int(),
					IntDia7 = c.Int(),
					IntDia8 = c.Int(),
					IntDia9 = c.Int(),
					IntDia10 = c.Int(),
					IntDia11 = c.Int(),
					IntDia12 = c.Int(),
					IntDia13 = c.Int(),
					IntDia14 = c.Int(),
					IntDia15 = c.Int(),
					IntDia16 = c.Int(),
					IntDia17 = c.Int(),
					IntDia18 = c.Int(),
					IntDia19 = c.Int(),
					IntDia20 = c.Int(),
					IntDia21 = c.Int(),
					IntDia22 = c.Int(),
					IntDia23 = c.Int(),
					IntDia24 = c.Int(),
					IntDia25 = c.Int(),
					IntDia26 = c.Int(),
					IntDia27 = c.Int(),
					IntDia28 = c.Int(),
					IntDia29 = c.Int(),
					IntDia30 = c.Int(),
					IntDia31 = c.Int(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrPuesto })
				.ForeignKey("dbo.TblPuesto", t => t.StrPuesto)
				.Index(t => t.StrPuesto);

			CreateTable(
				"dbo.TblRegimenLab",
				c => new
				{
					IntIdRegimen = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntCesantias = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntDiasCesantias = c.Short(nullable: false, defaultValueSql: "(30)"),
					IntPrimaServicios = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntDiasPrimaServicios = c.Short(nullable: false, defaultValueSql: "(15)"),
					IntVacaciones = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntDiasVacaciones = c.Short(nullable: false, defaultValueSql: "(15)"),
					BitSabadosFestivos = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntPrimaVacaciones = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasPrimaVacaciones = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntLiquidaSalario = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdRegimen);

			CreateTable(
				"dbo.TblSalarios",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntSalario = c.Decimal(precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.DatFecha })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTarifasArp",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					StrCodTrabajo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblTiempoLaborado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatHoraI = c.DateTime(nullable: false),
					DatHoraF = c.DateTime(nullable: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatHoraI })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTurnoLaborado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					IntTurno = c.Int(nullable: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado, cascadeDelete: true)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblVacaciones",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntDiasCausados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasLiquidados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasPendientes = c.Short(nullable: false, defaultValueSql: "(0)"),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					IntDiasDisfrutados1 = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasLaborados1 = c.Short(defaultValueSql: "(0)"),
					DatFechaInicialD1 = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaFinalD1 = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaRegreso1 = c.DateTime(defaultValueSql: "getdate()"),
					IntValor1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorLab1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorP11 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorP21 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorP31 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblContactosReferencia",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					IntChequeo1 = c.Int(),
					IntChequeo2 = c.Int(),
					IntValor1 = c.Int(),
					IntValor2 = c.Int(),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrContacto, t.StrReferencia })
				.ForeignKey("dbo.TblContactos", t => new { t.StrTercero, t.StrContacto }, cascadeDelete: true)
				.Index(t => new { t.StrTercero, t.StrContacto });

			CreateTable(
				"dbo.TblParentesco",
				c => new
				{
					StrIdParentesco = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Ninguno')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParentesco);

			CreateTable(
				"dbo.TblFletes",
				c => new
				{
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCiudad = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTransportador, t.StrCiudad })
				.ForeignKey("dbo.TblTransportadores", t => t.StrTransportador)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.Index(t => t.StrTransportador)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblTransportadores",
				c => new
				{
					StrIdTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntVrSeguro = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMinSeguro = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTransportador);

			CreateTable(
				"dbo.TblZonas",
				c => new
				{
					StrIdZona = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdZona);

			CreateTable(
				"dbo.TblCartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCuota = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					IntValorDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIntereses = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrPrefijo = c.String(maxLength: 1, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntCuota, t.IntAno, t.IntPeriodo, t.StrGrupo, t.StrTipoCartera })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblConceptosDocAdicionalDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDescuentoFin",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFeclDescuentoFin = c.DateTime(nullable: false),
					StrConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPorDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					IntValDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntDias = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.DatFeclDescuentoFin, t.StrConceptoPago })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosAdquiriente",
				c => new
				{
					StrIdRegistro = c.String(nullable: false, maxLength: 50),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDocAdquiriente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntEmpresa = c.Short(nullable: false),
					IntProcesoDian = c.Int(defaultValueSql: "(0)"),
					StrProcesoDes = c.String(maxLength: 500, unicode: false),
					StrMotivoRechazo = c.String(maxLength: 500, unicode: false),
					StrRutaAcuse = c.String(maxLength: 255, unicode: false),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Int(defaultValueSql: "(0)"),
					IntGestion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					IntAprobado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntEstadoEvento = c.Short(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdRegistro)
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosCuotas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCuota = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatVencimiento = c.DateTime(),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntInteres = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCapital = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntCuota })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosPago",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntForPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDocref = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdRegistro = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTransref = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDenominacion = c.Int(),
					IntCant = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorUni = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntForPago, t.StrDocref })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblExtensionesDian",
				c => new
				{
					IntId = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					StrCampo4 = c.String(maxLength: 50, unicode: false),
					StrCampo5 = c.String(maxLength: 50, unicode: false),
					StrCampo6 = c.String(maxLength: 50, unicode: false),
					StrCampo7 = c.String(maxLength: 50, unicode: false),
					StrCampo8 = c.String(maxLength: 50, unicode: false),
					StrCampo9 = c.String(maxLength: 50, unicode: false),
					StrCampo10 = c.String(maxLength: 50, unicode: false),
					StrCampo11 = c.String(maxLength: 50, unicode: false),
					StrCampo12 = c.String(maxLength: 50, unicode: false),
					StrCampo13 = c.String(maxLength: 50, unicode: false),
					StrCampo14 = c.String(maxLength: 50, unicode: false),
					StrCampo15 = c.String(maxLength: 50, unicode: false),
					StrCampo16 = c.String(maxLength: 50, unicode: false),
					StrCampo17 = c.String(maxLength: 50, unicode: false),
					StrCampo18 = c.String(maxLength: 50, unicode: false),
					StrCampo19 = c.String(maxLength: 50, unicode: false),
					StrCampo20 = c.String(maxLength: 50, unicode: false),
					StrCampo21 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrCampo22 = c.String(maxLength: 50, unicode: false),
					StrCampo23 = c.String(maxLength: 50, unicode: false),
					StrCampo24 = c.String(maxLength: 50, unicode: false),
					StrCampo25 = c.String(maxLength: 50, unicode: false),
					StrCampo26 = c.String(maxLength: 50, unicode: false),
					StrCampo27 = c.String(maxLength: 50, unicode: false),
					StrCampo28 = c.String(maxLength: 50, unicode: false),
					StrCampo29 = c.String(maxLength: 50, unicode: false),
					StrCampo30 = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntId, t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblFacturaE",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrFacturaEGuid = c.String(maxLength: 50, unicode: false),
					DatFechaEnvio = c.DateTime(),
					IntProceso = c.Int(defaultValueSql: "(0)"),
					StrProcesoDes = c.String(maxLength: 500, unicode: false),
					IntEstado = c.Short(defaultValueSql: "(0)"),
					DatFechaProceso = c.DateTime(),
					IntAceptacionAdquiriente = c.Int(),
					StrMotivoRechazo = c.String(maxLength: 500, unicode: false),
					IntProcesoFinalizado = c.Int(),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAnexos = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					Strmensaje = c.String(unicode: false),
					IntEnviar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IntVersionFe = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEstadoFacturaE = c.Short(defaultValueSql: "(0)"),
					StrCodigoQR = c.String(unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblFormasdePagoDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblLocalesApertura",
				c => new
				{
					Local = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Fecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					NoAbrio = c.Boolean(defaultValueSql: "(0)"),
					NoCApertura = c.Boolean(defaultValueSql: "(0)"),
					NoCCierre = c.Boolean(defaultValueSql: "(0)"),
					HoraAp = c.String(maxLength: 50, unicode: false),
					Funcionario = c.String(maxLength: 50, unicode: false),
					Observaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Local, t.Fecha })
				.ForeignKey("dbo.TblLocales", t => t.Local, cascadeDelete: true)
				.Index(t => t.Local);

			CreateTable(
				"dbo.TblLocalesPropietarios",
				c => new
				{
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPropietario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrLocal, t.StrPropietario })
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrPropietario)
				.Index(t => t.StrLocal)
				.Index(t => t.StrPropietario);

			CreateTable(
				"dbo.TblBarrios",
				c => new
				{
					StrIdBarrio = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdBarrio);

			CreateTable(
				"dbo.TblCorreosEnviados",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntEnvio = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrAsunto = c.String(maxLength: 50, unicode: false),
					StrAdjunto = c.String(maxLength: 2000, unicode: false),
					StrEstacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.Int(nullable: false),
					StrResultado = c.String(nullable: false, maxLength: 200, unicode: false),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.Id)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblCorreosEnvio",
				c => new
				{
					StrIdMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrCampania = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrApellido = c.String(maxLength: 200, unicode: false, defaultValueSql: "(0)"),
					StrNombre = c.String(maxLength: 200, unicode: false),
					StrEmpresa = c.String(maxLength: 200, unicode: false),
					StrResultado = c.String(maxLength: 200, unicode: false, defaultValueSql: "('')"),
					IntResultado = c.Short(defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdMail, t.StrCampania })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblParDiferidos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntModo = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(),
					IntValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCuentaDep = c.String(maxLength: 50, unicode: false),
					StrCuentaGasto = c.String(maxLength: 50, unicode: false),
					StrCuentaCredito = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntVrDiferido = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAmortizacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAmortizacionMes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTercero, t.StrSucursal, t.StrCCosto, t.StrSubCCosto, t.StrDocumento, t.IntModo })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblProductosTercero",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrRefTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPrecio = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLista = c.Int(defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrLinea, t.StrGrupo, t.StrProducto, t.StrVinculado, t.StrRefTercero })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblResponsabilidadesTerceros",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrResponsabilidad = c.String(nullable: false, maxLength: 10, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrResponsabilidad })
				.ForeignKey("dbo.TblResponsabilidadesDIAN", t => t.StrResponsabilidad)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrResponsabilidad);

			CreateTable(
				"dbo.TblResponsabilidadesDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 10, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblSectores",
				c => new
				{
					StrIdSector = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdSector);

			CreateTable(
				"dbo.TblTerParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro3",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro4",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro5",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTiposTercero",
				c => new
				{
					IntIdTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPrecio = c.Short(defaultValueSql: "(0)"),
					IntDiasBloqueoCartera = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntListaValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAgrupa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidadMinima = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorMinimo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoTercero);

			CreateTable(
				"dbo.TblTarifasCree",
				c => new
				{
					IntIdTarifaCree = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50),
					IntPorTar = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTarifaCree);

			CreateTable(
				"dbo.TblActividades",
				c => new
				{
					StrIdActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdActividad);

			CreateTable(
				"dbo.TblActividadTipoEvento",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.StrActividad });

			CreateTable(
				"dbo.TblAcumulado",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntDiasH = c.Int(defaultValueSql: "(0)"),
					IntDiasF = c.Int(defaultValueSql: "(0)"),
					IntDiasLaborados = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor9 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor10 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato });

			CreateTable(
				"dbo.TblAgendaEstados",
				c => new
				{
					StrIdArea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IntCodigo = c.Short(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdArea, t.IntTipo, t.IntCodigo })
				.ForeignKey("dbo.TblAreas", t => t.StrIdArea)
				.Index(t => t.StrIdArea);

			CreateTable(
				"dbo.TblAreas",
				c => new
				{
					StrIdArea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					DatHoraInicio = c.DateTime(),
					DatHoraFinal = c.DateTime(),
					IntDiasLaborales = c.Int(defaultValueSql: "(0)"),
					BitRecordarCitas = c.Boolean(defaultValueSql: "(0)"),
					IntRecordarCitasAntes = c.Int(defaultValueSql: "(0)"),
					BitMostrarFotosAgenda = c.Boolean(defaultValueSql: "(0)"),
					BitCargarFestivos = c.Boolean(defaultValueSql: "(0)"),
					FotoArea = c.Binary(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdArea);

			CreateTable(
				"dbo.TblAnos",
				c => new
				{
					IntIdAno = c.Int(nullable: false),
					IntDiasCalendario = c.Short(nullable: false, defaultValueSql: "(30)"),
					IntPeriodosAdm = c.Short(nullable: false, defaultValueSql: "(12)"),
					IntPeriodosCon = c.Short(nullable: false, defaultValueSql: "(13)"),
					IntSalarioMinimo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSubTransporte = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntUvt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValPensionE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSaludE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSalud = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValPension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValCC = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValICBF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSena = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValEsap = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValMinE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Borrar = c.String(maxLength: 1, unicode: false),
					IntPeriodosNom1 = c.Short(nullable: false, defaultValueSql: "(24)"),
					IntIpc1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdAno);

			CreateTable(
				"dbo.TblBalanzaRegistros",
				c => new
				{
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEANDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntFacturado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntBodega, t.StrEANDoc, t.StrProducto, t.DatFecha });

			CreateTable(
				"dbo.TblCajas",
				c => new
				{
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntActiva = c.Boolean(defaultValueSql: "(0)"),
					IntEstado = c.Boolean(defaultValueSql: "(0)"),
					IntActivaTope = c.Boolean(defaultValueSql: "(0)"),
					IntValorTope = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetiros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFechaA = c.DateTime(),
					StrIdUsuarioA = c.String(maxLength: 50, unicode: false),
					DatFechaC = c.DateTime(),
					StrIdUsuarioC = c.String(maxLength: 50, unicode: false),
					IntEstado2 = c.Boolean(),
					StrIdUsuarioO = c.String(maxLength: 50, unicode: false),
					Intturno = c.Int(defaultValueSql: "(0)"),
					DatFechaO = c.DateTime(),
					IntPermiteCierreSaldo = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCaja);

			CreateTable(
				"dbo.TblMovimientosCaja",
				c => new
				{
					IntIdRegistroCaja = c.Int(nullable: false),
					StrIdCaja = c.String(maxLength: 50, unicode: false),
					DatFechaA = c.DateTime(),
					StrIdUsuarioA = c.String(maxLength: 15, unicode: false),
					DatFechaC = c.DateTime(),
					StrIdUsuarioC = c.String(maxLength: 15, unicode: false),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetiros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEstado = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdRegistroCaja)
				.ForeignKey("dbo.TblCajas", t => t.StrIdCaja)
				.Index(t => t.StrIdCaja);

			CreateTable(
				"dbo.TblDetalleMovCaja",
				c => new
				{
					IdDetReg = c.Int(nullable: false),
					IntIdRegCaja = c.Int(),
					StrIdUsuario = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IntDocumento = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObs = c.String(unicode: false),
					IntTurno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdDetReg)
				.ForeignKey("dbo.TblMovimientosCaja", t => t.IntIdRegCaja)
				.Index(t => t.IntIdRegCaja);

			CreateTable(
				"dbo.TblDetalleMovCaja1",
				c => new
				{
					IdDetReg1 = c.Int(nullable: false, identity: true),
					IdDetReg = c.Int(),
					IntFormaPago = c.Int(),
					IntDenominacion = c.String(maxLength: 50, unicode: false),
					IntCant = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorUni = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTurno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdDetReg1)
				.ForeignKey("dbo.TblDetalleMovCaja", t => t.IdDetReg)
				.Index(t => t.IdDetReg);

			CreateTable(
				"dbo.TblCalendarioEstado",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAplicativo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCerrado = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntAplicativo });

			CreateTable(
				"dbo.TblCambioTurno",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Int(nullable: false),
					StrCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDispensador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFinal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCalibracion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdTurno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntCargar = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntCerrado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.DatFecha, t.IntTurno, t.StrCaja, t.StrDispensador, t.StrProducto });

			CreateTable(
				"dbo.TblCampos",
				c => new
				{
					StrCampo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTabla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTexto = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrCampo, t.StrTabla });

			CreateTable(
				"dbo.TblCategoriaPuntos",
				c => new
				{
					StrIdCategoriaPuntos = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCategoriaPuntos);

			CreateTable(
				"dbo.TblCategoriasEmpl",
				c => new
				{
					StrIdCategoria = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCategoria);

			CreateTable(
				"dbo.TblCertificadosRet",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntValorRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorCer = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrTercero, t.StrCuenta });

			CreateTable(
				"dbo.TblCertificadosRetW",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntValorRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrCuenta });

			CreateTable(
				"dbo.TblCesantiasAnt",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "(0)"),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrEmpleado, t.DatFecha });

			CreateTable(
				"dbo.TblClasesDoc",
				c => new
				{
					StrIdClaseDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdClaseDoc);

			CreateTable(
				"dbo.TblColores",
				c => new
				{
					StrIdColor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					Color = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdColor);

			CreateTable(
				"dbo.TblComisiones",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntRecibo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntConcepto = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrDocumento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorComisionRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComisionRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVrPago1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCantVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorComisionVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComisionVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEdadDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntParticipa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFechaDocumento = c.DateTime(),
					DatFechaPago = c.DateTime(),
					IntDescuentos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.IntTipoRecibo, t.IntRecibo, t.StrVendedor, t.IntConcepto, t.StrTipo, t.IntFormaPago });

			CreateTable(
				"dbo.TblComparativo",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorU1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorU2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorU3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrProducto);

			CreateTable(
				"dbo.TblCompetidores",
				c => new
				{
					IdCompetidor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdCompetidor);

			CreateTable(
				"dbo.TblConActivosSeguros",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPoliza = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAsegurador = c.String(maxLength: 50, unicode: false),
					IntValor = c.Int(defaultValueSql: "(0)"),
					DatFechaI = c.DateTime(),
					DatFechaF = c.DateTime(),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrActivo, t.StrPoliza });

			CreateTable(
				"dbo.TblConAdm",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 15, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldoC = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoA = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiferencia = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrCuenta, t.StrTercero, t.StrReferencia });

			CreateTable(
				"dbo.TblConceptosNomDIAN",
				c => new
				{
					StrIdCodigoDian = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOperacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdCodigoDian, t.IntOperacion });

			CreateTable(
				"dbo.TblConceptosNotasDIAN",
				c => new
				{
					IntIdCodigo = c.Short(nullable: false),
					IntTipo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 200),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntIdCodigo, t.IntTipo });

			CreateTable(
				"dbo.TblConGrupos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntIdConGrupo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdConGrupo });

			CreateTable(
				"dbo.TblConsignacion",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 150, unicode: false),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					IntTipoCuenta = c.Short(),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					StrDocumento = c.String(maxLength: 900, unicode: false),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					StrTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntOrigen = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrArchivo = c.String(maxLength: 300, unicode: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblConsultas",
				c => new
				{
					StrIdConsulta = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(),
					Strsql = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdConsulta);

			CreateTable(
				"dbo.TblCorreosBloqueados",
				c => new
				{
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					DatFecha = c.DateTime(storeType: "date"),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrMail);

			CreateTable(
				"dbo.TblCorreosCampanias",
				c => new
				{
					StrIdCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrAsunto = c.String(maxLength: 158, unicode: false),
					StrDetalle = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCampania);

			CreateTable(
				"dbo.TblCorreosPos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoProceso = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.IntTipoProceso });

			CreateTable(
				"dbo.TblCrmParametro3",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblCrmParametro4",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntOrden = c.Int(),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdParametro, t.StrParametro });

			CreateTable(
				"dbo.TblDenominaciones",
				c => new
				{
					StrIdDenominacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Double(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdDenominacion);

			CreateTable(
				"dbo.TblDepartamento",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 60, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDivipola",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrDepartamento = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo)
				.ForeignKey("dbo.TblDepartamento", t => t.StrDepartamento)
				.Index(t => t.StrDepartamento);

			CreateTable(
				"dbo.TblDescuentos",
				c => new
				{
					StrIdDescuento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdDescuento);

			CreateTable(
				"dbo.TblDescuentosDian",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDespacho",
				c => new
				{
					IntTransaccion = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDetalleInformes",
				c => new
				{
					IntInforme = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCInicial = c.String(maxLength: 50, unicode: false),
					StrCFinal = c.String(maxLength: 50, unicode: false),
					StrCInicialNIIF = c.String(maxLength: 50, unicode: false),
					StrCFinalNIIF = c.String(maxLength: 50, unicode: false),
					IntNivel = c.Short(defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IntSigno = c.Short(defaultValueSql: "(0)"),
					IntVer = c.Short(defaultValueSql: "(1)"),
					StrDetalle = c.String(maxLength: 1, unicode: false),
					IntCreDeb = c.Short(defaultValueSql: "(0)"),
					BitDetalle = c.Short(defaultValueSql: "(0)"),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrNotas = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntInforme, t.StrLinea })
				.ForeignKey("dbo.TblInformes", t => t.IntInforme, cascadeDelete: true)
				.Index(t => t.IntInforme);

			CreateTable(
				"dbo.TblInformes",
				c => new
				{
					IntIdInforme = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLineaPor = c.String(maxLength: 50, unicode: false),
					IntDigitos = c.Short(defaultValueSql: "(0)"),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrLineaAV = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdInforme);

			CreateTable(
				"dbo.TblDetallesPagoE",
				c => new
				{
					StrIdRegistro = c.Guid(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Int(nullable: false),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdRegistro, t.IntDocumento });

			CreateTable(
				"dbo.TblDetDocumentoValidacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntCantidadDoc = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntId = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorUnitarioActual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto });

			CreateTable(
				"dbo.TblDeterioroCartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntEdad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDeteriorado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDeterioroCal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDeterioro = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.IntCuota });

			CreateTable(
				"dbo.TblDetPedidosDocumento",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric", defaultValueSql: "(0)"),
					IntId = c.Int(nullable: false, identity: true),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.String(maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					StrDescripcion1 = c.String(maxLength: 500, unicode: false),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorTotal = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntOrdenCompra = c.Int(),
					DatFechaLlego = c.DateTime(),
					IntEstadoVentas = c.String(maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					DatFechaInformo = c.DateTime(),
					IntPedido = c.Int(),
					IntFactura = c.Int(),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto });

			CreateTable(
				"dbo.TblDiagnosticos",
				c => new
				{
					StrIdDiagnostico = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrObservacion = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdDiagnostico);

			CreateTable(
				"dbo.TblDiasSinIva",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblDireccionesComprador",
				c => new
				{
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IdComprador = c.Guid(nullable: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
				})
				.PrimaryKey(t => t.IdSeguridad);

			CreateTable(
				"dbo.TblDispositivos",
				c => new
				{
					StrIdDispositivo = c.String(nullable: false, maxLength: 50),
					StrDescripcion = c.String(nullable: false, maxLength: 50),
					StrIp = c.String(maxLength: 50),
					IntModelo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPuerto = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntContrasena = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdDispositivo, t.StrDescripcion });

			CreateTable(
				"dbo.TblDocumentosAnexos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrArchivo });

			CreateTable(
				"dbo.TblDocumentosGestion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(unicode: false),
					IntCodigoCita = c.Int(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.DatFecha });

			CreateTable(
				"dbo.TblDotacionEmpleados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDotacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrDotacion });

			CreateTable(
				"dbo.TblDotaciones",
				c => new
				{
					StrIdDotacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdDotacion);

			CreateTable(
				"dbo.TblEcommerceComprador",
				c => new
				{
					Guid = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false, defaultValueSql: "('NI')"),
					IntIdentificacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombres = c.String(nullable: false, maxLength: 100, unicode: false),
					StrApellidos = c.String(nullable: false, maxLength: 100, unicode: false),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrDireccion = c.String(nullable: false, maxLength: 80, unicode: false),
					StrCodPostal = c.String(nullable: false, maxLength: 80, unicode: false),
					StrCiudad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrClave = c.String(maxLength: 256, unicode: false),
					StrCodClave = c.String(maxLength: 256, unicode: false),
					BitValidadoMail = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					BitValidadoTercero = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntPerfil = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.Guid);

			CreateTable(
				"dbo.TblEcommerceDoc",
				c => new
				{
					Guid = c.Guid(nullable: false, defaultValueSql: "newid()"),
					DatFecha = c.DateTime(),
					StrDataComprador = c.String(unicode: false),
					StrDataCarroCompras = c.String(unicode: false),
					StrDataPagoE = c.String(unicode: false),
					IntEstadoPagoE = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IntEmpresa = c.Short(),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					GuidComprador = c.Guid(),
					GuidDocumento = c.Guid(),
					DatFechaDocumento = c.DateTime(),
					IntEstadoPedido = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntTipoEntrega = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.Guid)
				.ForeignKey("dbo.TblEcommerceComprador", t => t.GuidComprador)
				.Index(t => t.GuidComprador);

			CreateTable(
				"dbo.TblEcommerceEntrega",
				c => new
				{
					Guid = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false),
					IdEcommerceDoc = c.Guid(nullable: false),
					IdComprador = c.Guid(nullable: false),
					IdTransportadora = c.String(nullable: false, maxLength: 50, unicode: false),
					DatEntregaEstimada = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					DatFechaEntrega = c.DateTime(nullable: false),
					StrNumeroGuia = c.String(nullable: false, maxLength: 100, unicode: false),
					StrGuiaTransportadora = c.String(nullable: false, maxLength: 100, unicode: false),
					StrItemsAsociados = c.String(unicode: false),
					IntTipoDependencia = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDireccionComprador = c.String(nullable: false, maxLength: 80, unicode: false),
					IntValorFlete = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrPdfRotulo = c.String(maxLength: 300, unicode: false),
					StrPdfGuia = c.String(maxLength: 300, unicode: false),
					StrUsuarioDespacho = c.Guid(),
					StrEstadoEnvio = c.String(maxLength: 100, unicode: false),
				})
				.PrimaryKey(t => t.Guid);

			CreateTable(
				"dbo.TblEdiOc",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					DatFecha = c.DateTime(),
					DatFechaEntregaMin = c.DateTime(),
					DatFechaEntregaMax = c.DateTime(),
					DatHora = c.String(maxLength: 50, unicode: false),
					StrOrden = c.String(maxLength: 50, unicode: false),
					StrProveedor = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrDependencia = c.String(maxLength: 50, unicode: false),
					StrSeccion = c.String(maxLength: 50, unicode: false),
					StrEntrega = c.String(maxLength: 50, unicode: false),
					StrFacturaA = c.String(maxLength: 50, unicode: false),
					StrCodigoBarras = c.String(maxLength: 50, unicode: false),
					IntItem = c.Int(),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPrecio1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEmbalaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrLocalizacion = c.String(maxLength: 50, unicode: false),
					IntCantidad2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblEmpParametro1",
				c => new
				{
					StrIdTParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTParametro1);

			CreateTable(
				"dbo.TblEmpresasXPerfil",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.Perfil });

			CreateTable(
				"dbo.TblEmpresasXUsuario",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.Usuario });

			CreateTable(
				"dbo.TblEncabezadoPagosE",
				c => new
				{
					StrIdRegistro = c.Guid(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					StrIdHgi = c.String(maxLength: 50, unicode: false),
					StrIdPlataforma = c.String(maxLength: 50, unicode: false),
					IntEstadoVerificacion = c.Short(),
					DatFecha = c.DateTime(nullable: false),
					StrTicketId = c.String(maxLength: 50, unicode: false),
					StrTransaccionPago = c.String(maxLength: 50, unicode: false),
					IntEstadoPago = c.Int(),
					StrCliente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					IntCicloTransaccion = c.Int(),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					StrDescripcionBanco = c.String(maxLength: 200, unicode: false),
					IntCodigoServicio = c.Int(),
					IntFormaPago = c.Int(),
					StrCodigoFranquicia = c.String(maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					DatFechaVerificacion = c.DateTime(),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					StrCodigoBancoPago = c.String(maxLength: 50, unicode: false),
					IntTipoPago = c.Short(),
					StrTransDocPago = c.String(maxLength: 50, unicode: false),
					IntDocPago = c.Int(),
					StrPeticionInicio = c.Binary(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntProcesar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IntEstado = c.Int(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdRegistro);

			CreateTable(
				"dbo.TblEncPreguntas",
				c => new
				{
					IntTipoEncuesta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipoPregunta = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntIdPregunta = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntTipoEncuesta, t.IntTipoPregunta, t.IntIdPregunta })
				.ForeignKey("dbo.TblEncTipoPreguntas", t => new { t.IntTipoEncuesta, t.IntTipoPregunta })
				.Index(t => new { t.IntTipoEncuesta, t.IntTipoPregunta });

			CreateTable(
				"dbo.TblEncTipoPreguntas",
				c => new
				{
					IntTipoEncuesta = c.Int(nullable: false),
					IntIdTipoPregunta = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntTipoEncuesta, t.IntIdTipoPregunta });

			CreateTable(
				"dbo.TblEscolaridad",
				c => new
				{
					StrIdEscolaridad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdEscolaridad);

			CreateTable(
				"dbo.TblEstablecimientos",
				c => new
				{
					StrIdEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdEstablecimiento);

			CreateTable(
				"dbo.TblEstacionesPos",
				c => new
				{
					StrIdEstacion = c.String(nullable: false, maxLength: 50),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrUbicacion = c.String(maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdEstacion)
				.ForeignKey("dbo.TblEstablecimientos", t => t.StrEstablecimiento)
				.Index(t => t.StrEstablecimiento);

			CreateTable(
				"dbo.TblEstadoCivil",
				c => new
				{
					IntIdEstadoCivil = c.Short(nullable: false, defaultValueSql: "(0)"),
					Strnombre = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEstadoCivil);

			CreateTable(
				"dbo.TblEstados",
				c => new
				{
					IntIdEstado = c.Short(nullable: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('General')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEstado);

			CreateTable(
				"dbo.TblEventoParametro4",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEvento = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblEventosAlerta",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNivel = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					BolMail = c.Boolean(),
					BolAlerta = c.Boolean(),
					BolTercero = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.IntNivel, t.IntEstado, t.StrUsuario });

			CreateTable(
				"dbo.TblEventosLlamada",
				c => new
				{
					StrLlamada = c.String(nullable: false, maxLength: 32, unicode: false),
					IntEvento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrLlamada, t.IntEvento });

			CreateTable(
				"dbo.TblEventosRelacionados",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntEventoPPal = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEventoRalacionado = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntEventoPPal, t.IntEventoRalacionado });

			CreateTable(
				"dbo.TblExportacion",
				c => new
				{
					IntCodigo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntCodigo);

			CreateTable(
				"dbo.TblExtracto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntConciliado = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(defaultValueSql: "getdate()"),
					StrDetalle = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrBanco, t.IntId });

			CreateTable(
				"dbo.TblExtractoMov",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrBanco = c.String(maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					DatFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					IntNaturaleza = c.Short(defaultValueSql: "(0)"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntConciliado = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblFEListaItems",
				c => new
				{
					IntCodLista = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCodigo = c.String(nullable: false, maxLength: 50, defaultValueSql: "(0)"),
					StrNombre = c.String(nullable: false, maxLength: 250),
					StrNombreLista = c.String(nullable: false, maxLength: 250),
					IntEstado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntCodLista, t.StrCodigo });

			CreateTable(
				"dbo.TblFestivos",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblFisicoInf",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntExistencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntKardex = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCosto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntImprimir = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntBodega, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.StrUbicacion });

			CreateTable(
				"dbo.TblFormasUsuario",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrForma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrObjeto = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrForma, t.StrObjeto });

			CreateTable(
				"dbo.TblFormatosNet",
				c => new
				{
					IntIdFormato = c.Int(nullable: false),
					IntTipo = c.Int(),
					StrNombre = c.String(maxLength: 50, unicode: false),
					ByteFormato = c.Binary(),
					ByteFormato1 = c.Binary(),
					ByteFormato2 = c.Binary(),
					IntDestino = c.Short(defaultValueSql: "(0)"),
					BitImprimeCartera = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					BitSeparaDoc = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					BitDetalleGrupo = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntNroRegistros = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipoCartera = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntActualizaValores = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntStickers = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntImprimeImagenes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAnexoSoloTr = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAgrupa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAgrupaDetalle = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrMarcaAgua = c.String(maxLength: 100, unicode: false),
					IntNrCopias = c.Int(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					ByteFormatoWeb = c.Binary(),
					IntTipoDiseno = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntIdFormato);

			CreateTable(
				"dbo.TblFrecuencias",
				c => new
				{
					StrIdFrecuencia = c.String(nullable: false, maxLength: 10, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdFrecuencia);

			CreateTable(
				"dbo.TblGeneracionInforme",
				c => new
				{
					IntInforme = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IntVer = c.Short(defaultValueSql: "(1)"),
					IntEstadistica = c.Short(defaultValueSql: "(0)"),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPre13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPreAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRep13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorRepAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAH1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAH2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAV1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAV2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAV3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAV4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntInforme, t.StrLinea });

			CreateTable(
				"dbo.TblGruposConcepto",
				c => new
				{
					IntIdGrupo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdGrupo);

			CreateTable(
				"dbo.TblHojas",
				c => new
				{
					StrPagina = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrTexto = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrPagina);

			CreateTable(
				"dbo.TblImagenes",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrTabla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					Imagen = c.Binary(),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					DatFechaAct = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTabla, t.StrIdCodigo, t.IntOrden });

			CreateTable(
				"dbo.TblImpresoras",
				c => new
				{
					StrIdImpresora = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrRuta = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdImpresora);

			CreateTable(
				"dbo.TblIncapacidades",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrFondo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDiagnostico = c.String(maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntProrroga = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					IntDias = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasCobro = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					DatFechaPago = c.DateTime(defaultValueSql: "(0)"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.StrDocumento });

			CreateTable(
				"dbo.TblInconsistencias",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrMensaje = c.String(unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblInformesMant",
				c => new
				{
					IntIdInforme = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrLineaPor = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdInforme);

			CreateTable(
				"dbo.TblInstituciones",
				c => new
				{
					IntIdInstitucion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdInstitucion);

			CreateTable(
				"dbo.TblInteresesRangos",
				c => new
				{
					IntIntervalo = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntIntervalo, t.IntCuota });

			CreateTable(
				"dbo.TblInterfaz",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntOrigen = c.Int(defaultValueSql: "(0)"),
					IntSeccion = c.Int(defaultValueSql: "(0)"),
					IntEmpresa = c.Int(),
					StrComprobante = c.String(maxLength: 6, unicode: false),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
					IntAno = c.Int(),
					IntPeriodo = c.Int(),
					DatFecha = c.DateTime(),
					IntForPago = c.Short(),
					StrBanco = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDocRef = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero2 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrActivo = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IntNaturaleza = c.Short(defaultValueSql: "(0)"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBase2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblInventarioPeriodico",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblLineasXTercero",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrLinea, t.StrTercero });

			CreateTable(
				"dbo.TblLiqDef",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(precision: 18, scale: 0, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento });

			CreateTable(
				"dbo.TblLogCopias",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRutaCopias = c.String(maxLength: 250, unicode: false),
					DatFecha = c.DateTime(),
					StrAplicativo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblMarcaciones",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50),
					DatFecha = c.DateTime(nullable: false),
					IntDispositivo = c.Int(nullable: false),
					IntOperacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.DatFecha, t.IntDispositivo });

			CreateTable(
				"dbo.TblMaxMinInf",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(N'admin')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMaximo = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMinimo = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMenMin = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMayMax = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntUnEmp = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPromedio = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntTransito = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrProveedor = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPrecioCompra = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntReorden = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrProducto, t.IntBodega });

			CreateTable(
				"dbo.TblMMConceptos",
				c => new
				{
					StrIdConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdConcepto);

			CreateTable(
				"dbo.TblMMConceptosFormato",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrFormato })
				.ForeignKey("dbo.TblMMFormatos", t => t.StrFormato, cascadeDelete: true)
				.ForeignKey("dbo.TblMMConceptos", t => t.StrConcepto, cascadeDelete: true)
				.Index(t => t.StrConcepto)
				.Index(t => t.StrFormato);

			CreateTable(
				"dbo.TblMMFormatos",
				c => new
				{
					StrIdFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntVersion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntManConcepto = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntManTercero2 = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdFormato);

			CreateTable(
				"dbo.TblMMParametros",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCol = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaF = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTope = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					BitActiva = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					BitCambiaSigno = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrFormato, t.StrConcepto, t.IntCol, t.StrCuenta })
				.ForeignKey("dbo.TblMMFormatos", t => t.StrFormato, cascadeDelete: true)
				.ForeignKey("dbo.TblMMConceptos", t => t.StrConcepto, cascadeDelete: true)
				.Index(t => t.StrFormato)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblMMDatos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false, defaultValueSql: "(2013)"),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrTipoDoc = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDv = c.String(maxLength: 50, unicode: false),
					StrPApellido = c.String(maxLength: 150, unicode: false),
					StrSApellido = c.String(maxLength: 50, unicode: false),
					StrPNombre = c.String(maxLength: 50, unicode: false),
					StrSNombre = c.String(maxLength: 50, unicode: false),
					StrRazSocial = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrDpto = c.String(maxLength: 50, unicode: false),
					StrMunicipio = c.String(maxLength: 50, unicode: false),
					StrPais = c.String(maxLength: 50, unicode: false),
					StrEmail = c.String(maxLength: 200, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor1 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor3 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor4 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor5 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor6 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor7 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor8 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor9 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor10 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor11 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor12 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor13 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor14 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor15 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor16 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor17 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor18 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					StrTipoDoc2 = c.String(maxLength: 50, unicode: false),
					StrNit2 = c.String(maxLength: 50, unicode: false),
					StrDv2 = c.String(maxLength: 50, unicode: false),
					StrPApellido2 = c.String(maxLength: 150, unicode: false),
					StrSApellido2 = c.String(maxLength: 50, unicode: false),
					StrPNombre2 = c.String(maxLength: 50, unicode: false),
					StrSNombre2 = c.String(maxLength: 50, unicode: false),
					StrRazSocial2 = c.String(maxLength: 150, unicode: false),
					StrDireccion2 = c.String(maxLength: 80, unicode: false),
					StrDpto2 = c.String(maxLength: 50, unicode: false),
					StrMunicipio2 = c.String(maxLength: 50, unicode: false),
					StrPais2 = c.String(maxLength: 50, unicode: false),
					DatFecha1 = c.DateTime(storeType: "date"),
					DatFecha2 = c.DateTime(storeType: "date"),
					DatFecha3 = c.DateTime(storeType: "date"),
					StrDpto3 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntValor19 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor20 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor21 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor22 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor23 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor24 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor25 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor26 = c.Decimal(precision: 17, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblMMDatosEnca",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false, defaultValueSql: "(2013)"),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrFormato });

			CreateTable(
				"dbo.TblMMFormatosValor",
				c => new
				{
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					StrCodigo = c.String(maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrFormato, t.IntValor });

			CreateTable(
				"dbo.TblMMTemporal",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					IntValorX = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBaseX = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDebitoX = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCreditoX = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblModelos",
				c => new
				{
					StrModelo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrModelo);

			CreateTable(
				"dbo.TblMotivosRechCot",
				c => new
				{
					StrCodMotivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrCodMotivo);

			CreateTable(
				"dbo.TblNominaDian",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntProceso = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(defaultValueSql: "(0)"),
					IntEstadoNomniaE = c.Short(defaultValueSql: "(0)"),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					IntEnviar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					StrNominaECude = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					Strmensaje = c.String(maxLength: 500, unicode: false),
					DatFechaEnvio = c.DateTime(),
					DatFechaProceso = c.DateTime(),
					StrNominaDianGuid = c.String(maxLength: 50, unicode: false),
					IntVariacionNomina = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntReenvio = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEmpleado, t.IntContrato, t.StrDocumento });

			CreateTable(
				"dbo.TblNominaDianAjuste",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDocumentoPpal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntProceso = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(defaultValueSql: "(0)"),
					IntEstadoNomniaE = c.Short(defaultValueSql: "(0)"),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					IntEnviar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					StrNominaECude = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					Strmensaje = c.String(maxLength: 500, unicode: false),
					DatFechaEnvio = c.DateTime(),
					DatFechaProceso = c.DateTime(),
					StrNominaDianGuid = c.String(maxLength: 50, unicode: false),
					IntReenvio = c.Short(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEmpleado, t.IntContrato, t.StrDocumento });

			CreateTable(
				"dbo.TblNoServicio",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblNotasEF",
				c => new
				{
					IntInforme = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					StrNota = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTitulo = c.String(maxLength: 50, unicode: false),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntInforme, t.IntAno, t.StrNota });

			CreateTable(
				"dbo.TblNotasUGPP",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblOpcExtrasXPerfil",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTipo = c.Int(nullable: false),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntEstadoDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
					Activado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Editar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Ingresar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Eliminar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Anular = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Imprimir = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Gestion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Seguimiento = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.Perfil, t.StrValor, t.IntValor });

			CreateTable(
				"dbo.TblOpcExtrasXUsuario",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTipo = c.Int(nullable: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntEstadoDoc = c.Int(nullable: false, defaultValueSql: "(0)"),
					Activado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Editar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Ingresar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Eliminar = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Anular = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Imprimir = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Gestion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Seguimiento = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.Usuario, t.StrValor, t.IntValor });

			CreateTable(
				"dbo.TblOpcionesAyuda",
				c => new
				{
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(nullable: false, maxLength: 255, unicode: false),
					StrAyuda = c.String(),
					IntNuevo = c.Boolean(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IdOpcion);

			CreateTable(
				"dbo.TblOpcionesAyudaGuiada",
				c => new
				{
					Aplicacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Descripcion = c.String(nullable: false, maxLength: 255, unicode: false, defaultValueSql: "(0)"),
					Edicion = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrElement = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrPath = c.String(maxLength: 255, unicode: false),
					StrPlacement = c.String(maxLength: 255, unicode: false),
					StrContent = c.String(),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.IdOpcion });

			CreateTable(
				"dbo.TblOpcRapXUsuario",
				c => new
				{
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Opcion, t.Usuario });

			CreateTable(
				"dbo.TblOperaciones",
				c => new
				{
					IntIdOperacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrOperacion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdOperacion);

			CreateTable(
				"dbo.TblPagoEConfirmacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdPlataforma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdHgi = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstadoVerificacion = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					StrTicketID = c.String(maxLength: 50, unicode: false),
					StrTransaccionPago = c.String(maxLength: 50, unicode: false),
					IntEstadoPago = c.Int(),
					StrCliente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo3 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCicloTransaccion = c.Int(),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntCodigoServicio = c.Int(),
					IntFormaPago = c.Int(),
					StrCodigoFranquicia = c.String(maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					DatFechaVerificacion = c.DateTime(),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					StrCodigoBancoPago = c.String(maxLength: 50, unicode: false),
					IntDocPago = c.Short(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdPlataforma, t.StrIdHgi });

			CreateTable(
				"dbo.TblPagoEDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdPlataforma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdHgi = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdPlataforma, t.StrIdHgi, t.IntDocumento, t.IntTransaccion });

			CreateTable(
				"dbo.TblParAjustesInflacion",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(defaultValueSql: "(0)"),
					StrCAjustar = c.String(maxLength: 50, unicode: false),
					StrCDebito = c.String(maxLength: 50, unicode: false),
					StrCCredito = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParametrosCia",
				c => new
				{
					IntCompania = c.Int(nullable: false),
					StrRutaPublica = c.String(maxLength: 50, unicode: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 50, unicode: false),
					IntTPProductos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTPImgProductos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTPDocumentos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntListaPreciosDef = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntNivelesRep = c.Int(nullable: false, defaultValueSql: "(12)"),
					IntValAud = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntRegistrosMax = c.Int(nullable: false, defaultValueSql: "(1000000)"),
					IntRegistrosBloque = c.Int(nullable: false, defaultValueSql: "(100000)"),
					StrUrlPlataformaServicios = c.String(nullable: false, maxLength: 200, unicode: false, defaultValueSql: "('http://cloudservices.hginet.co/')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrUsuarioHgi = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('admin')"),
					StrUsuarioEnvios = c.String(maxLength: 50, unicode: false, defaultValueSql: "('()')"),
					StrClaveEnvios = c.String(maxLength: 50, unicode: false, defaultValueSql: "('()')"),
					StrApiKey = c.String(unicode: false),
					StrUrlServiciosWeb = c.String(maxLength: 200, unicode: false),
					IntCiaSyncServicios = c.Int(),
				})
				.PrimaryKey(t => t.IntCompania);

			CreateTable(
				"dbo.TblParametrosComisionFPago",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormaPago = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntComision = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.StrTipo, t.IntFormaPago });

			CreateTable(
				"dbo.TblParametrosContabilidadNom",
				c => new
				{
					IntId = c.Int(nullable: false),
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDestino = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntSeccion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrConcepto = c.String(nullable: false, maxLength: 10, unicode: false),
					IntValor = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrCcosto = c.String(nullable: false, maxLength: 100, unicode: false, defaultValueSql: "('*')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrEPPF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(1)"),
					StrNaturaleza = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrComprobante = c.String(maxLength: 50, unicode: false),
					StrFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrDocRef = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursalCon = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('=')"),
					StrCcostoCon = c.String(nullable: false, maxLength: 100, unicode: false, defaultValueSql: "('=')"),
					StrSubCCostoCon = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('=')"),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntRegimen = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrAgrupar = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('Empleado')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntId, t.IntEmpresa, t.IntTipo });

			CreateTable(
				"dbo.TblParametrosMesas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrMesa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntPosicionY = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPosicionX = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAncho = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntAlto = c.Int(nullable: false, defaultValueSql: "(0)"),
					Imagen = c.Binary(),
					IntUnido = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrMesaUnida = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrMesa, t.StrEstablecimiento });

			CreateTable(
				"dbo.TblParametrosSms",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrHostEnvio = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblParAperturaNIIF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					BolAplica = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrCuentaPCGA });

			CreateTable(
				"dbo.TblParCierreAnual",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(defaultValueSql: "(0)"),
					IntEmpresa = c.Int(defaultValueSql: "(0)"),
					StrCInicial = c.String(maxLength: 50, unicode: false),
					StrCFinal = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(defaultValueSql: "(0)"),
					StrCDestino = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(defaultValueSql: "(0)"),
					IntGrupo = c.Int(defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParDeterioroCartera",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEdad1 = c.Int(nullable: false),
					IntEdad2 = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTipoTercero, t.StrClase, t.IntEdad1 });

			CreateTable(
				"dbo.TblParDisCosto",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(defaultValueSql: "(0)"),
					IntEmpresa = c.Int(defaultValueSql: "(0)"),
					StrCAjustar = c.String(maxLength: 50, unicode: false),
					StrCAjusteC = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrCAjInfl = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParDisValores",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntModo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCAjustar = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCAjusteC = c.String(maxLength: 50, unicode: false),
					IntVariable = c.Int(defaultValueSql: "(0)"),
					IntSucursal = c.Boolean(defaultValueSql: "(0)"),
					IntCCosto = c.Boolean(defaultValueSql: "(0)"),
					IntSubCCosto = c.Boolean(defaultValueSql: "(0)"),
					IntVisible = c.Boolean(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntModo, t.StrCAjustar });

			CreateTable(
				"dbo.TblParIndirectos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(defaultValueSql: "(0)"),
					IntEmpresa = c.Int(defaultValueSql: "(0)"),
					StrSucursal = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrSubCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'*')"),
					StrCBase = c.String(maxLength: 50, unicode: false),
					StrCDebito = c.String(maxLength: 50, unicode: false),
					StrCCredito = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					StrSucursalDes = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'=')"),
					StrCCostoDes = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'=')"),
					StrSubCCostoDes = c.String(maxLength: 50, unicode: false, defaultValueSql: "(N'=')"),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVisible = c.Boolean(defaultValueSql: "(0)"),
					IntGrupo = c.Short(defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParInstrumentosF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrCuentaOrigen = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTiempo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrCuentaDebito = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaCredito = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					BolAplica = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.StrCuentaOrigen });

			CreateTable(
				"dbo.TblPendientes",
				c => new
				{
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntDocumento });

			CreateTable(
				"dbo.TblPendientesDoc",
				c => new
				{
					Intid = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(defaultValueSql: "(0)"),
					IntTransaccion = c.Short(defaultValueSql: "(0)"),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
					StrPendiente = c.String(maxLength: 255, unicode: false),
					BitEstado = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					DateFechaCierre = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.Intid);

			CreateTable(
				"dbo.TblPerfiles",
				c => new
				{
					IdPerfil = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Descripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdPerfil);

			CreateTable(
				"dbo.TblPlantillaCorreo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoPlantilla = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTitulo = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Planilla de pago de Nómina')"),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoPlantilla });

			CreateTable(
				"dbo.TblPlantillas",
				c => new
				{
					Informe = c.String(nullable: false, maxLength: 100, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Aplicacion = c.Int(nullable: false),
					Plantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					Titulo = c.String(maxLength: 100, unicode: false),
					StrFuenteNom = c.String(maxLength: 50, unicode: false, defaultValueSql: "('Arial')"),
					IntFuenteTam = c.Decimal(precision: 5, scale: 2, storeType: "numeric", defaultValueSql: "(6.75)"),
					AgrupaSeccion = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					Agrupa11 = c.Boolean(),
					Agrupa21 = c.Boolean(),
					Agrupa31 = c.Boolean(),
					Agrupa41 = c.Boolean(),
					Agrupa51 = c.Boolean(),
					Agrupa61 = c.Boolean(),
					Agrupa71 = c.Boolean(),
					Agrupa81 = c.Boolean(),
					Agrupa91 = c.Boolean(),
					Muestra1 = c.Boolean(),
					Muestra2 = c.Boolean(),
					Muestra3 = c.Boolean(),
					Muestra4 = c.Boolean(),
					Muestra5 = c.Boolean(),
					Muestra6 = c.Boolean(),
					Muestra7 = c.Boolean(),
					Muestra8 = c.Boolean(),
					Muestra9 = c.Boolean(),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					StrCampo4 = c.String(maxLength: 50, unicode: false),
					StrCampo5 = c.String(maxLength: 50, unicode: false),
					StrCampo6 = c.String(maxLength: 50, unicode: false),
					StrCampo7 = c.String(maxLength: 50, unicode: false),
					StrCampo8 = c.String(maxLength: 50, unicode: false),
					StrCampo9 = c.String(maxLength: 50, unicode: false),
					StrOrden1 = c.String(maxLength: 50, unicode: false),
					StrOrden2 = c.String(maxLength: 50, unicode: false),
					StrOrden3 = c.String(maxLength: 50, unicode: false),
					StrOrden4 = c.String(maxLength: 50, unicode: false),
					StrOrden5 = c.String(maxLength: 50, unicode: false),
					StrOrden6 = c.String(maxLength: 50, unicode: false),
					StrOrden7 = c.String(maxLength: 50, unicode: false),
					StrOrden8 = c.String(maxLength: 50, unicode: false),
					StrOrden9 = c.String(maxLength: 50, unicode: false),
					IntOrden1 = c.Short(),
					IntOrden2 = c.Short(),
					IntOrden3 = c.Short(),
					IntOrden4 = c.Short(),
					IntOrden5 = c.Short(),
					IntOrden6 = c.Short(),
					IntOrden7 = c.Short(),
					IntOrden8 = c.Short(),
					IntOrden9 = c.Short(),
					IntAlto1 = c.Int(defaultValueSql: "(15)"),
					IntAlto2 = c.Int(defaultValueSql: "(15)"),
					IntAlto3 = c.Int(defaultValueSql: "(15)"),
					IntAlto4 = c.Int(defaultValueSql: "(15)"),
					IntAlto5 = c.Int(defaultValueSql: "(15)"),
					IntAlto6 = c.Int(),
					IntAlto7 = c.Int(defaultValueSql: "(15)"),
					IntAlto8 = c.Int(defaultValueSql: "(15)"),
					IntAlto9 = c.Int(),
					IntSp1 = c.Short(),
					IntSp2 = c.Short(),
					IntSp3 = c.Short(),
					IntSp4 = c.Short(),
					IntSp5 = c.Short(),
					IntSp6 = c.Short(),
					IntSp7 = c.Short(),
					IntSp8 = c.Short(),
					IntSp9 = c.Short(),
					IntBorde1 = c.Int(),
					IntBorde2 = c.Int(),
					IntBorde3 = c.Int(),
					IntBorde4 = c.Int(),
					IntBorde5 = c.Int(),
					IntBorde6 = c.Int(),
					IntBorde7 = c.Int(),
					IntBorde8 = c.Int(),
					IntBorde9 = c.Int(),
					StrTexto1 = c.String(unicode: false),
					StrTexto2 = c.String(unicode: false),
					StrTexto3 = c.String(unicode: false),
					StrTexto4 = c.String(unicode: false),
					StrTexto5 = c.String(unicode: false),
					StrTexto6 = c.String(unicode: false),
					StrTexto7 = c.String(unicode: false),
					StrTexto8 = c.String(unicode: false),
					StrTexto9 = c.String(unicode: false),
					IntRepite1 = c.Short(),
					IntRepite2 = c.Short(),
					IntRepite3 = c.Short(),
					IntRepite4 = c.Short(),
					IntRepite5 = c.Short(),
					IntRepite6 = c.Short(),
					IntRepite7 = c.Short(),
					IntRepite8 = c.Short(),
					IntRepite9 = c.Short(),
					StrCol1 = c.String(maxLength: 50, unicode: false),
					StrCol2 = c.String(maxLength: 50, unicode: false),
					StrCol3 = c.String(maxLength: 50, unicode: false),
					StrCol4 = c.String(maxLength: 50, unicode: false),
					StrCol5 = c.String(maxLength: 50, unicode: false),
					StrCol6 = c.String(maxLength: 50, unicode: false),
					StrCol7 = c.String(maxLength: 50, unicode: false),
					StrCol8 = c.String(maxLength: 50, unicode: false),
					StrCol9 = c.String(maxLength: 50, unicode: false),
					StrCol10 = c.String(maxLength: 50, unicode: false),
					IntAnchoCol1 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol2 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol3 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol4 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol5 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol6 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol7 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol8 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol9 = c.Int(defaultValueSql: "(0)"),
					IntAnchoCol10 = c.Int(defaultValueSql: "(0)"),
					StrTxt1 = c.String(unicode: false),
					StrTxt2 = c.String(unicode: false),
					StrTxt3 = c.String(unicode: false),
					StrTxt4 = c.String(unicode: false),
					StrTxt5 = c.String(unicode: false),
					StrTxt6 = c.String(unicode: false),
					StrTxt7 = c.String(unicode: false),
					StrTxt8 = c.String(unicode: false),
					StrTxt9 = c.String(unicode: false),
					IntChk1 = c.Int(defaultValueSql: "(0)"),
					IntChk2 = c.Int(defaultValueSql: "(0)"),
					IntChk3 = c.Int(defaultValueSql: "(0)"),
					IntChk4 = c.Int(defaultValueSql: "(0)"),
					IntChk5 = c.Int(defaultValueSql: "(0)"),
					IntChk6 = c.Int(defaultValueSql: "(0)"),
					IntChk7 = c.Int(defaultValueSql: "(0)"),
					IntChk8 = c.Int(defaultValueSql: "(0)"),
					IntChk9 = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Informe, t.Usuario, t.Aplicacion, t.Plantilla });

			CreateTable(
				"dbo.TblPlantillasGr",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					Grafico = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Plantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					Campo = c.String(nullable: false, maxLength: 50, unicode: false),
					Area = c.Int(),
					Indice = c.Int(),
					Intervalo = c.Int(),
					Ancho = c.Int(),
					ValorCampo = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Grafico, t.Usuario, t.Plantilla, t.Campo });

			CreateTable(
				"dbo.TblPlantillasReportes",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Aplicacion = c.Int(nullable: false),
					StrPlantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPlantillaFiltros = c.String(unicode: false),
					StrPlantillaCampos = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdReporte, t.StrUsuario, t.Aplicacion, t.StrPlantilla });

			CreateTable(
				"dbo.TblPlu2",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrTipoPlanilla = c.String(nullable: false, maxLength: 1, unicode: false, defaultValueSql: "('E')"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false, defaultValueSql: "(1)"),
					IntId = c.Int(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					DatFecIngreso = c.DateTime(storeType: "date"),
					DatFecRetiro = c.DateTime(storeType: "date"),
					ExoneracionParaf = c.String(nullable: false, maxLength: 1, unicode: false, defaultValueSql: "('N')"),
					ING = c.String(maxLength: 1, unicode: false),
					RET = c.String(maxLength: 1, unicode: false),
					TDE = c.String(maxLength: 1, unicode: false),
					TAE = c.String(maxLength: 1, unicode: false),
					TDP = c.String(maxLength: 1, unicode: false),
					TAP = c.String(maxLength: 1, unicode: false),
					VSP = c.String(maxLength: 1, unicode: false),
					DatFecIniVSP = c.DateTime(storeType: "date"),
					VTE = c.String(maxLength: 1, unicode: false),
					VST = c.String(maxLength: 1, unicode: false),
					SLN = c.String(maxLength: 1, unicode: false),
					DatFecIniSLN = c.DateTime(storeType: "date"),
					DatFecFinSLN = c.DateTime(storeType: "date"),
					IntDiasSLN = c.String(maxLength: 1, unicode: false),
					IGE = c.String(maxLength: 1, unicode: false),
					DatFecIniIGE = c.DateTime(storeType: "date"),
					DatFecFinIGE = c.DateTime(storeType: "date"),
					IntdiasIGE = c.String(maxLength: 1, unicode: false),
					LMA = c.String(maxLength: 1, unicode: false),
					DatFecIniLMA = c.DateTime(storeType: "date"),
					DatFecFinLMA = c.DateTime(storeType: "date"),
					IntDiasLMA = c.String(maxLength: 1, unicode: false),
					VAC = c.String(maxLength: 1, unicode: false),
					DatFecIniVacLr = c.DateTime(storeType: "date"),
					DatFecFinVacLr = c.DateTime(storeType: "date"),
					IntDiasVAC = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					IntDiasLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					AVP = c.String(maxLength: 1, unicode: false),
					VCP = c.String(maxLength: 1, unicode: false),
					DatFecIniVCT = c.DateTime(storeType: "date"),
					DatFecFinVCT = c.DateTime(storeType: "date"),
					IRP = c.Short(defaultValueSql: "(0)"),
					DatFecIniIRL = c.DateTime(storeType: "date"),
					DatFecFinIRL = c.DateTime(storeType: "date"),
					StrCodAfp = c.String(maxLength: 6, unicode: false),
					StrCodAfpT = c.String(maxLength: 6, unicode: false),
					StrCodEps = c.String(maxLength: 6, unicode: false),
					StrCodEpsT = c.String(maxLength: 6, unicode: false),
					StrCodCCf = c.String(maxLength: 6, unicode: false),
					IntDiasLaborales = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasCotP = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasCotS = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasCotRP = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasCotCCF = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasCotPF = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBasico = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IBCOtros = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIBCP = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIBCS = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIBCRP = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIBCCCF = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIBCPF = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarP = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoVolCotP = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntApoVolEmpP = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntApoFspSSol = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoFspSSub = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApovrNoRet = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarS = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotS = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntUpcAdic = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					StrAutIncEg = c.String(maxLength: 15, unicode: false),
					IntVrIncEg = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					StrAutIncLm = c.String(maxLength: 15, unicode: false),
					IntVrIncLm = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarRp = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCtRP = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotRp = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarCC = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotCC = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarSena = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotSena = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarIcbf = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotIcbf = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarEsap = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotEsap = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTarMen = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCotMen = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntNovedad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorNoIBC = c.Decimal(nullable: false, precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasLr = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntHorasLaboradas = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorVacionesCom = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasVacionesCom = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasIncapacidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntDiasVacaciones = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrRiesgoAFP = c.String(maxLength: 2, unicode: false),
					StrBeneficiarioPacto = c.String(maxLength: 50, unicode: false),
					IntRegPadre = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrTipoPlanilla, t.StrEmpleado, t.IntContrato, t.IntId });

			CreateTable(
				"dbo.TblPlu4",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEps = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAutPI = c.String(maxLength: 50, unicode: false),
					IntValPI = c.Int(defaultValueSql: "(0)"),
					StrAutDLM = c.String(maxLength: 50, unicode: false),
					IntValDLM = c.Int(defaultValueSql: "(0)"),
					StrNroPlanSF = c.Int(defaultValueSql: "(0)"),
					IntValSFCo = c.Int(defaultValueSql: "(0)"),
					IntValSFUa = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEps });

			CreateTable(
				"dbo.TblPlu5",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrArp = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAutPI = c.String(maxLength: 50, unicode: false),
					IntValPI = c.Int(defaultValueSql: "(0)"),
					IntVrAPoOS = c.Int(defaultValueSql: "(0)"),
					StrNroPlanSF = c.Int(defaultValueSql: "(0)"),
					IntValSF = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrArp });

			CreateTable(
				"dbo.TblPOSParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblPOSParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblPreciosXBodegas",
				c => new
				{
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(1)"),
					IntListaPrecios = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntBodega, t.IntTipoTercero, t.IntListaPrecios, t.StrProducto });

			CreateTable(
				"dbo.TblPrecioUnitario",
				c => new
				{
					IntIdPrecioUnitario = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdPrecioUnitario);

			CreateTable(
				"dbo.TblPrestaciones",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCesantiasDiasBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCesantiasDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCesantiasValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCesantiasIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVacacionesDiasBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVacacionesDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntVacacionesValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPresupuestoCon",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Int(nullable: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrCuenta, t.StrSucursal, t.StrCCosto, t.StrSubCCosto });

			CreateTable(
				"dbo.TblPresupuestoVentas",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDato0 = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.StrSucursal, t.StrCCosto, t.StrSubCCosto, t.StrVendedor, t.StrTercero, t.StrProducto });

			CreateTable(
				"dbo.TblProdActividad",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDias = c.Int(nullable: false),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntDias, t.StrActividad });

			CreateTable(
				"dbo.TblProductosModelo",
				c => new
				{
					StrModelo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrModelo, t.StrIdTipo, t.StrIdProducto });

			CreateTable(
				"dbo.TblProgramacionPagos",
				c => new
				{
					DatFecha = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					IntPagar = c.Boolean(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblPromocion",
				c => new
				{
					DatFechaI = c.DateTime(nullable: false),
					DatFechaF = c.DateTime(nullable: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IntPrecio = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLista = c.Int(defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDescuento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrPParametro1 = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
				})
				.PrimaryKey(t => new { t.DatFechaI, t.DatFechaF, t.StrLinea, t.StrGrupo, t.StrProducto });

			CreateTable(
				"dbo.TblProvTecnologico",
				c => new
				{
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrNit);

			CreateTable(
				"dbo.TblPuntos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntsaldoInicial = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPuntosPeriodo = c.Int(defaultValueSql: "(0)"),
					IntPuntosRedimidos = c.Int(defaultValueSql: "(0)"),
					IntPuntosvencidos = c.Int(defaultValueSql: "(0)"),
					IntSaldoFinal = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.DatFecha, t.StrTercero });

			CreateTable(
				"dbo.TblPuntosColombia",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false),
					StrUrlPuntosColombia = c.String(maxLength: 200),
					StrPrefijo = c.String(maxLength: 50),
					StrRutaCertificado = c.String(maxLength: 200),
					StrClaveCertificado = c.String(maxLength: 200),
					StrToken = c.String(maxLength: 200),
					DatFechaHora = c.DateTime(),
					StrClientID = c.String(maxLength: 200),
					StrClientSecret = c.String(maxLength: 200),
					StrScope = c.String(maxLength: 200),
					IntConsecutivoRedencion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntConsecutivoAcumulacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntConsecutivoAnulacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrUrlFtp = c.String(maxLength: 300, unicode: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblPuntosXFPago",
				c => new
				{
					IntFormaPago = c.Short(nullable: false),
					IntTipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntFormaPago, t.IntTipo });

			CreateTable(
				"dbo.TblPuntosXProductos",
				c => new
				{
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('*')"),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPuntos = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTransaccion, t.StrLinea, t.StrGrupo, t.StrProducto });

			CreateTable(
				"dbo.TblReferenciaControl",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntCantidad = c.Int(defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.DatFecha });

			CreateTable(
				"dbo.TblReferenciasPendientes",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.DatFecha });

			CreateTable(
				"dbo.TblReferenciaTipoEvento",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoEvento = c.String(nullable: false, maxLength: 15, unicode: false),
					IntControl = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IntUltimoControl = c.Int(defaultValueSql: "(0)"),
					IntUltimoEvento = c.Int(defaultValueSql: "(0)"),
					DatUltimoControl = c.DateTime(),
					DatUltimoEvento = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.StrTipoEvento });

			CreateTable(
				"dbo.TblRegimenTrib",
				c => new
				{
					IntIdRegimen = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					PorRetIva = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrCodigoDian = c.String(maxLength: 5, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdRegimen);

			CreateTable(
				"dbo.TblRegistro",
				c => new
				{
					StrNombre = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(defaultValueSql: "(0)"),
					StrRutaC = c.String(maxLength: 255, unicode: false),
					IntVersionBd = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntValAud = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNit = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrNombre);

			CreateTable(
				"dbo.TblReportes",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReporte = c.String(),
					Activado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdReporte);

			CreateTable(
				"dbo.TblReportesCampos",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrColumna = c.String(nullable: false, maxLength: 100),
					StrTipo = c.String(nullable: false, maxLength: 100, defaultValueSql: "(N'string')"),
					IntTotaliza = c.Boolean(nullable: false, defaultValueSql: "(0)"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.StrIdReporte, t.StrColumna });

			CreateTable(
				"dbo.TblRetencionIca",
				c => new
				{
					StrActividadEco = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBaseIca = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPorcentajeIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrActividadEco, t.StrSucursal });

			CreateTable(
				"dbo.TblRetenedores",
				c => new
				{
					IntIdRetenedor = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdRetenedor);

			CreateTable(
				"dbo.TblRetFuente",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntUvtSuma = c.Short(defaultValueSql: "(0)"),
					IntUvtResta = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblRetMinFuente",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntRetencion = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblSaldosNomTmp",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSaldoAnterior = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntIngresos = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					InTSalidas = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntSaldoActual = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntCuota = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntCuotaFija = c.Decimal(precision: 12, scale: 0, storeType: "numeric", defaultValueSql: "(0)"),
					IntTasa = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrConcepto, t.IntDocumento });

			CreateTable(
				"dbo.TblSeguimientoGps",
				c => new
				{
					IntIdentificador = c.Int(nullable: false, identity: true),
					IntIdMovil = c.Int(nullable: false, defaultValueSql: "(0)"),
					DatFechaHora = c.DateTime(nullable: false),
					IntAccion = c.Short(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(defaultValueSql: "(0)"),
					StrLatitud = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLongitud = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPrecision = c.String(maxLength: 50, unicode: false),
					StrAltura = c.String(maxLength: 50, unicode: false),
					StrVelocidad = c.String(maxLength: 50, unicode: false),
					StrCurso = c.String(maxLength: 50, unicode: false),
					StrObservaciones = c.String(unicode: false),
					StrDeviceId = c.String(maxLength: 50, unicode: false),
					StrImei = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdentificador);

			CreateTable(
				"dbo.TblSexos",
				c => new
				{
					IntIdSExo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrSexo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdSExo);

			CreateTable(
				"dbo.TblSmsCampanias",
				c => new
				{
					StrIdCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 160, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdCampania);

			CreateTable(
				"dbo.TblSMSEnviados",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntEnvio = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrCelular = c.String(nullable: false, maxLength: 15, unicode: false),
					StrEstacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.Int(nullable: false),
					StrResultado = c.String(nullable: false, maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.Id);

			CreateTable(
				"dbo.TblSmsEnvio",
				c => new
				{
					StrCelular = c.String(nullable: false, maxLength: 15, unicode: false),
					StrCampania = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrApellido = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrEmpresa = c.String(maxLength: 50, unicode: false),
					StrResultado = c.String(maxLength: 200, unicode: false, defaultValueSql: "('')"),
					IntResultado = c.Short(defaultValueSql: "(3)"),
					DatFecha = c.DateTime(),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrCelular, t.StrCampania });

			CreateTable(
				"dbo.TblSocios",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVal = c.Int(defaultValueSql: "(0)"),
					IntVPar = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrTercero);

			CreateTable(
				"dbo.TblTallas",
				c => new
				{
					StrIdTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntOrden = c.Int(nullable: false, defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => t.StrIdTalla);

			CreateTable(
				"dbo.TblTareas",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdFrecuencia = c.String(nullable: false, maxLength: 10, unicode: false),
					IntEmpresa = c.Int(nullable: false, defaultValueSql: "(1)"),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntAplicacion = c.Int(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50),
					IntNotificaLog = c.Short(nullable: false),
					IntRegistrosPorUsuario = c.Short(nullable: false),
					IntRegistrosPorTercero = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaUltEjec = c.DateTime(nullable: false),
					DatFechaProxEjec = c.DateTime(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasParametros",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIdParametro = c.Int(nullable: false),
					StrValor = c.String(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.IntIdParametro })
				.ForeignKey("dbo.TblTareas", t => t.StrIdTarea, cascadeDelete: true)
				.Index(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasProgramacion",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPeriodicidad = c.Int(nullable: false),
					DatHoraInicial = c.DateTime(),
					DatHoraFinal = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.IntPeriodicidad })
				.ForeignKey("dbo.TblTareas", t => t.StrIdTarea, cascadeDelete: true)
				.Index(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasEmailTerceros",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.StrIdTercero });

			CreateTable(
				"dbo.TblTareasEmailUsuarios",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.StrIdUsuario });

			CreateTable(
				"dbo.TblTareasTipos",
				c => new
				{
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntFormUsuarios = c.Short(nullable: false),
					IntFormTerceros = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipoTarea);

			CreateTable(
				"dbo.TblTareasTiposParametros",
				c => new
				{
					IntIdParametro = c.Int(nullable: false, identity: true),
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoDato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdParametro);

			CreateTable(
				"dbo.TblTelefonos",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrTelefono });

			CreateTable(
				"dbo.TblTercerosXEmpresa",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTercero });

			CreateTable(
				"dbo.TblTerParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTiempoLabBase",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFechaHora = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.DatFechaHora });

			CreateTable(
				"dbo.TblTiempoLaboradoD",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntSemana = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHorasOD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasON = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasED = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha, t.IntSemana });

			CreateTable(
				"dbo.TblTiempoLaboradoP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntSemana = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHorasOD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasON = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasED = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasEFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntSemana });

			CreateTable(
				"dbo.TblTiempoLaboradoR",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntConsecutivo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPrioridad = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntHoras = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrTipo = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
					IntDescanso = c.Short(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha, t.IntConsecutivo, t.IntPrioridad });

			CreateTable(
				"dbo.TblTiempoXPeriodo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					DatFechaFinal = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntFestivos = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.DatFechaInicial });

			CreateTable(
				"dbo.TblTipoProcesoPuntosColombia",
				c => new
				{
					IntTipoTransaccion = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntTipoTransaccion);

			CreateTable(
				"dbo.TblTiposAnalisis",
				c => new
				{
					IntIdTipoAnalisis = c.Int(nullable: false, identity: true),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPonderacion = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoAnalisis);

			CreateTable(
				"dbo.TblTiposCalificacionAnalisis",
				c => new
				{
					IntIdTipoCalificacion = c.Int(nullable: false, identity: true),
					IntTipoAnalisis = c.Int(nullable: false),
					IntValorIgual = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntValorDesde = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntValorHasta = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntCalificacion = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipoCalificacion)
				.ForeignKey("dbo.TblTiposAnalisis", t => t.IntTipoAnalisis)
				.Index(t => t.IntTipoAnalisis);

			CreateTable(
				"dbo.TblTiposCartera",
				c => new
				{
					StrIdTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipoCartera);

			CreateTable(
				"dbo.TblTiposDoc",
				c => new
				{
					StrIdTipoDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.StrIdTipoDoc);

			CreateTable(
				"dbo.TblTiposInterfazAdm",
				c => new
				{
					IntIdTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipo);

			CreateTable(
				"dbo.TblTiposInterfazNom",
				c => new
				{
					IntIdTipo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdTipo);

			CreateTable(
				"dbo.TblTiposRecibo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntidTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntConsecutivo = c.Int(defaultValueSql: "(0)"),
					StrAbreviatura = c.String(maxLength: 2, unicode: false),
					IntTipo = c.Short(defaultValueSql: "(0)"),
					IntVisible = c.Short(defaultValueSql: "(0)"),
					IntFormato = c.Short(defaultValueSql: "(0)"),
					IntFormato1 = c.Short(defaultValueSql: "(0)"),
					IntContConsecutivo = c.Short(defaultValueSql: "(0)"),
					IntNit = c.Short(defaultValueSql: "(0)"),
					IntDetalle = c.Short(defaultValueSql: "(0)"),
					IntBase = c.Short(defaultValueSql: "(0)"),
					IntCuenta = c.Short(defaultValueSql: "(0)"),
					IntTerceroDefecto = c.Short(defaultValueSql: "(0)"),
					IntOperacion = c.Short(defaultValueSql: "(0)"),
					StrPrefijo = c.String(maxLength: 1, unicode: false),
					IntTipoReciboAux = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntResta = c.Short(defaultValueSql: "(1)"),
					IntInicial = c.Int(defaultValueSql: "(0)"),
					IntFinal = c.Int(defaultValueSql: "(0)"),
					IntDiferencia = c.Int(defaultValueSql: "(0)"),
					IntRegistros = c.String(maxLength: 50, unicode: false),
					IntContFecha = c.Short(defaultValueSql: "(0)"),
					IntCambiar = c.Short(defaultValueSql: "(0)"),
					IntCuadre = c.Short(defaultValueSql: "(0)"),
					IntBeneficiario = c.Short(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntidTipoRecibo });

			CreateTable(
				"dbo.TblTransaccionesPuntosColombia",
				c => new
				{
					IdTransaccion = c.Guid(nullable: false),
					StrCodUnicoTransac = c.String(nullable: false, maxLength: 50),
					IntIdEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFechaHora = c.DateTime(nullable: false),
					StrCanal = c.String(nullable: false, maxLength: 50),
					StrPuntoVenta = c.String(nullable: false, maxLength: 50),
					StrCajero = c.String(nullable: false, maxLength: 50),
					IntTipoTransaccion = c.Int(nullable: false),
					IntValorTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrApi = c.String(nullable: false, maxLength: 256),
					IntExitoso = c.Boolean(nullable: false),
					StrIp = c.String(nullable: false, maxLength: 20),
					StrEstacionID = c.String(nullable: false, maxLength: 50),
					StrRecordType = c.String(maxLength: 4),
					IntNumeroRegistro = c.Int(),
					StrlocationCode = c.String(maxLength: 10),
					StrEstacionoriginalTransac = c.String(maxLength: 50),
					IntDocumentoOriginalTransac = c.String(maxLength: 50),
					StrCajeroOriginalTransac = c.String(maxLength: 50),
					StrlocationCodeOriginalTransac = c.String(maxLength: 50),
					DatFechaHoraOriginalTransac = c.DateTime(),
					IntpointsEarned = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					StrdocumentNo = c.String(maxLength: 20),
					StrapprobationNumber = c.String(maxLength: 50),
					StrDocumentType = c.String(maxLength: 4),
					IntTotalPrice = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntBonuspointsEarned = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntPointRedeemed = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					InttotalCashRedeemed = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					ResultCode = c.String(),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IdTransaccion);

			CreateTable(
				"dbo.TblTransportadoras",
				c => new
				{
					StrCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 100, unicode: false),
					StrLogo = c.String(maxLength: 100, unicode: false),
				})
				.PrimaryKey(t => t.StrCodigo);

			CreateTable(
				"dbo.TblUGPP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrTipoCotizante = c.String(maxLength: 2, unicode: false, defaultValueSql: "('01')"),
					IntSubTipoCotizante = c.Int(defaultValueSql: "(0)"),
					StrcondicionespecialEmpresa = c.String(maxLength: 200, unicode: false),
					IntExtranjeroNoCotizaPension = c.String(maxLength: 2, unicode: false, defaultValueSql: "(0)"),
					IntColombianoExterior = c.String(maxLength: 2, unicode: false, defaultValueSql: "(0)"),
					IntActividadAltoriesgo = c.String(maxLength: 2, unicode: false, defaultValueSql: "(0)"),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false, defaultValueSql: "('CC')"),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					TipoDocumentoPagodeaportes = c.String(nullable: false, maxLength: 2, unicode: false, defaultValueSql: "('CC')"),
					DocumentoPagoDeAportes = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrCargo = c.String(maxLength: 50, unicode: false),
					IntSalarioIntegral = c.String(nullable: false, maxLength: 1, unicode: false, defaultValueSql: "(0)"),
					StrNovedadIncapacidad = c.String(maxLength: 1, unicode: false),
					StrNovedadMaternidad = c.String(maxLength: 1, unicode: false),
					StrLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					StrNovedadSuspencion = c.String(maxLength: 1, unicode: false),
					StrNovedadVacaciones = c.String(maxLength: 1, unicode: false),
					IntDiasLaborados = c.Int(defaultValueSql: "(0)"),
					IntDiasIncapacidad = c.Int(defaultValueSql: "(0)"),
					IntDiasMaternidad = c.Int(defaultValueSql: "(0)"),
					IntDiasLicenciaRemunerada = c.Int(defaultValueSql: "(0)"),
					IntLicenciaNoRemunerada = c.Int(defaultValueSql: "(0)"),
					IntDiasVacaciones = c.Int(defaultValueSql: "(0)"),
					IntDiasHuelga = c.Int(defaultValueSql: "(0)"),
					IntTotalDias = c.Int(defaultValueSql: "(0)"),
					StrIngreso = c.String(maxLength: 1, unicode: false),
					DatFechaIngreso = c.DateTime(storeType: "date"),
					StrRetiro = c.String(maxLength: 1, unicode: false),
					DatFecRetiro = c.DateTime(storeType: "date"),
					DatInicioVacaciones = c.DateTime(storeType: "date"),
					DatTerminaVacaciones = c.DateTime(storeType: "date"),
					DatInicioLicenciaRemunerada = c.DateTime(storeType: "date"),
					DatInicioLicenciaNoRemunerada = c.DateTime(storeType: "date"),
					DatInicioHuela = c.DateTime(storeType: "date"),
					StrObserevaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.IntAno, t.IntMes });

			CreateTable(
				"dbo.TblUsuarioTerceros",
				c => new
				{
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.Usuario, t.StrTercero });

			CreateTable(
				"dbo.TblVacacionesDet",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntSecuencia = c.Int(nullable: false),
					DatFechaInicialD = c.DateTime(),
					DatFechaFinalD = c.DateTime(),
					DatFechaRegreso = c.DateTime(),
					IntDiasDisfrutados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasCompensados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorAct = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorAnt = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorDis = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorCom = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPV = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP1 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP2 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP3 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC1 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC2 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC3 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo, t.IntSecuencia });

			CreateTable(
				"dbo.TblValores",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntCantidad = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntFisico = c.Int(defaultValueSql: "(0)"),
					IntNuevoFisico = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntBodega });

			CreateTable(
				"dbo.TblValorNetoR",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					IntValorNeto = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntBodega, t.StrProducto, t.StrLote });

			CreateTable(
				"dbo.TblVendedoresTipo",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoCom = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.StrTipo });

			CreateTable(
				"dbo.TblVentasPos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					intCaja = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IntBase = c.Int(defaultValueSql: "(0)"),
					IntIngresos = c.Int(defaultValueSql: "(0)"),
					IntVentas = c.Int(defaultValueSql: "(0)"),
					IntRetiros = c.Int(defaultValueSql: "(0)"),
					IntSaldo = c.Int(defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.intCaja, t.DatFecha, t.IntTurno });

			CreateTable(
				"dbo.TblVentasPosDetalle",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					intCaja = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDocumento = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntTipo = c.Short(defaultValueSql: "(0)"),
					IntValor = c.Int(defaultValueSql: "(0)"),
					StrAutorizo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.intCaja, t.DatFecha, t.IntTurno, t.IntDocumento });

			CreateTable(
				"dbo.TblVotaciones",
				c => new
				{
					DatFecha = c.DateTime(nullable: false, defaultValueSql: "getdate()"),
					IntIdVotacion = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrVotacion = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntIdVotacion });

			CreateTable(
				"dbo.TblVotacionesDetalle",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					IntIdVotacion = c.Int(nullable: false),
					StrInmueble = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRespuesta = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntIdVotacion, t.StrInmueble });

			CreateTable(
				"dbo.TblWap",
				c => new
				{
					StrDocumento = c.String(nullable: false, maxLength: 12, unicode: false),
					IntId = c.Int(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrVinculado = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntDescuentoPie = c.Int(nullable: false, defaultValueSql: "(0)"),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					StrProducto = c.String(maxLength: 50, unicode: false),
					IntCantidad = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntPrecio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntCambio = c.Short(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrDocumento, t.IntId });

			CreateTable(
				"dbo.TmpAcumulados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntAno = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntMes = c.Short(nullable: false, defaultValueSql: "(0)"),
					intValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntAno, t.IntMes });

			CreateTable(
				"dbo.TmpCarteraEnvio",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					IntCuota = c.Short(),
					IntDocRef = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					StrTDeudor = c.String(maxLength: 1, unicode: false, defaultValueSql: "('D')"),
					StrTercero = c.String(maxLength: 15, unicode: false),
					StrNombre = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntValorDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorTotalDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorSaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorMora = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntEdadDoc = c.Int(defaultValueSql: "(0)"),
					StrNovedad = c.String(maxLength: 50, unicode: false, defaultValueSql: "('01')"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TmPConActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdActivo });

			CreateTable(
				"dbo.TmpConsaldo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrTercero });

			CreateTable(
				"dbo.TmpExtracto",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntTipoRecibo = c.String(maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntRecibo = c.Int(defaultValueSql: "(0)"),
					StrBanco = c.String(maxLength: 50, unicode: false),
					StrDocumentoM = c.String(maxLength: 50, unicode: false),
					StrDocumentoE = c.String(maxLength: 50, unicode: false),
					IntExtracto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TmpInforme",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Ci = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Valor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Nivel = c.Short(defaultValueSql: "(0)"),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					StrNotas = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Ci });

			CreateTable(
				"dbo.TmpInforme1",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Tipo = c.Int(nullable: false, defaultValueSql: "(0)"),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Nivel = c.Short(),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					Ci = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Tipo });

			CreateTable(
				"dbo.TmpInforme2",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Tipo = c.Int(nullable: false),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Nivel = c.Short(),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					Ci = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Tipo });

			CreateTable(
				"dbo.TMPLiquidacionEmpleados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntTipoContrato = c.Short(nullable: false, defaultValueSql: "(1)"),
					datFecIngreso = c.DateTime(nullable: false, storeType: "date", defaultValueSql: "getdate()"),
					DatVenceContrato = c.DateTime(storeType: "date"),
					DatInicioAno = c.DateTime(storeType: "date"),
					IntSalarioActual = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					DatFecRetiro = c.DateTime(),
					DatLiqUltimaNomina = c.DateTime(),
					StrMotivoRetiro = c.String(maxLength: 2000, unicode: false),
					IntLiqAuxTransporte = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntdiasLaborados = c.Int(defaultValueSql: "(0)"),
					IntdiasSemestre = c.Int(defaultValueSql: "(0)"),
					IntdiasIndemnizacion = c.Int(defaultValueSql: "(0)"),
					IntdiasAno = c.Int(defaultValueSql: "(0)"),
					IntdiasUltimoAno = c.Int(defaultValueSql: "(0)"),
					IntdiasVacaciones = c.Int(defaultValueSql: "(0)"),
					IntBaseCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAnticipoCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMesesCesantias = c.Int(defaultValueSql: "(0)"),
					IntLiqCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAnticipoIntCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIntCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBaseVacaciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMesesVacaciones = c.Int(defaultValueSql: "(0)"),
					IntLiqVacaciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBasePrima = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntMesesPrima = c.Int(defaultValueSql: "(0)"),
					IntLiqPrima = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIndemnizacion = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntBaseLiquidacion = c.Int(defaultValueSql: "(0)"),
					StrLiqCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqVacaciones = c.String(maxLength: 50, unicode: false),
					StrLiqPrima = c.String(maxLength: 50, unicode: false),
					StrLiqIndemnizacion = c.String(maxLength: 50, unicode: false),
					IntBaseCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAnticipoCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntAnticipoIntCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntLiqIntCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					StrLiqCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantiasAnt = c.String(maxLength: 50, unicode: false),
					IntLiqPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato });

			CreateTable(
				"dbo.TmpMovCaja",
				c => new
				{
					IdDetReg = c.Int(nullable: false),
					IntIdRegCaja = c.Int(),
					IntDocumento = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Intsaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObs = c.String(unicode: false),
					IntTurno = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.IdDetReg);

			CreateTable(
				"dbo.TmpProductos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldoI = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEntradas = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntSalidas = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidadFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotalFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrProducto });

			CreateTable(
				"dbo.TmpRotacionInventario",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					Seleccionar = c.Boolean(),
					IntVentasDia = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVentasMes = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVMesAnterior = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntSaldo = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntPromedio = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntReorden = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVrUltCompra = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntId = c.Int(nullable: false, identity: true),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrUsuarioGra });

			CreateTable(
				"dbo.TmpSp_Cartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCuota = c.String(maxLength: 50, unicode: false),
					DatVencimiento = c.DateTime(),
					DatFecha = c.DateTime(),
					IntEdadDoc = c.Int(),
					IntEdadDocDoc = c.Int(),
					StrGrupo = c.String(maxLength: 50, unicode: false),
					IntSaldoI = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntSaldoF = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					StrTipoCartera = c.String(maxLength: 50, unicode: false),
					IntVrDocumento = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntIngresos = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntPagos = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					StrDescripcionLocal = c.String(maxLength: 150, unicode: false),
					IntIntereses = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.IntDocRef, t.StrClase, t.StrLocal, t.StrIdVendedor });

			CreateTable(
				"dbo.TmpTemporal",
				c => new
				{
					IntAno = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					IntNomina = c.Short(nullable: false, defaultValueSql: "(1)"),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValorbase = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHoras = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntHorasDia = c.Short(defaultValueSql: "(0)"),
					IntMarcado = c.Short(defaultValueSql: "(0)"),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrConcepto, t.IntNomina });

			CreateTable(
				"dbo.TmpVacacionesMasiva",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntPeriodo = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IntBasico = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntPromedio = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntDiasCausados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasLiquidados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasPendientes = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasDisfrutados = c.Short(nullable: false, defaultValueSql: "(0)"),
					IntDiasLaborados = c.Short(defaultValueSql: "(0)"),
					IntDiasCompensados = c.Short(nullable: false, defaultValueSql: "(0)"),
					DatFechaInicialD = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaFinalD = c.DateTime(defaultValueSql: "getdate()"),
					DatFechaRegreso = c.DateTime(defaultValueSql: "getdate()"),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorAct = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorAnt = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorDis = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorCom = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPV = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP1 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP2 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorP3 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC1 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC2 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntValorPC3 = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IntBase = c.Decimal(nullable: false, precision: 18, scale: 0, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo });
		}

		public override void Down()
		{
			DropForeignKey("dbo.TblTiposCalificacionAnalisis", "IntTipoAnalisis", "dbo.TblTiposAnalisis");
			DropForeignKey("dbo.TblTareasProgramacion", "StrIdTarea", "dbo.TblTareas");
			DropForeignKey("dbo.TblTareasParametros", "StrIdTarea", "dbo.TblTareas");
			DropForeignKey("dbo.TblMMParametros", "StrConcepto", "dbo.TblMMConceptos");
			DropForeignKey("dbo.TblMMConceptosFormato", "StrConcepto", "dbo.TblMMConceptos");
			DropForeignKey("dbo.TblMMParametros", "StrFormato", "dbo.TblMMFormatos");
			DropForeignKey("dbo.TblMMConceptosFormato", "StrFormato", "dbo.TblMMFormatos");
			DropForeignKey("dbo.TblEstacionesPos", "StrEstablecimiento", "dbo.TblEstablecimientos");
			DropForeignKey("dbo.TblEncPreguntas", new[] { "IntTipoEncuesta", "IntTipoPregunta" }, "dbo.TblEncTipoPreguntas");
			DropForeignKey("dbo.TblEcommerceDoc", "GuidComprador", "dbo.TblEcommerceComprador");
			DropForeignKey("dbo.TblDetalleInformes", "IntInforme", "dbo.TblInformes");
			DropForeignKey("dbo.TblDivipola", "StrDepartamento", "dbo.TblDepartamento");
			DropForeignKey("dbo.TblDetalleMovCaja", "IntIdRegCaja", "dbo.TblMovimientosCaja");
			DropForeignKey("dbo.TblDetalleMovCaja1", "IdDetReg", "dbo.TblDetalleMovCaja");
			DropForeignKey("dbo.TblMovimientosCaja", "StrIdCaja", "dbo.TblCajas");
			DropForeignKey("dbo.TblAgendaEstados", "StrIdArea", "dbo.TblAreas");
			DropForeignKey("dbo.TblTerceros", "StrActividadEco", "dbo.TblActividadEco");
			DropForeignKey("dbo.TblActividadEco", "IntTarifaCree", "dbo.TblTarifasCree");
			DropForeignKey("dbo.TblActividadEcoTercero", "StrActividad", "dbo.TblActividadEco");
			DropForeignKey("dbo.TblVinculados", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblTerceros", "IntTipoTercero", "dbo.TblTiposTercero");
			DropForeignKey("dbo.TblTerceros", "StrParametro5", "dbo.TblTerParametro5");
			DropForeignKey("dbo.TblTerceros", "StrParametro4", "dbo.TblTerParametro4");
			DropForeignKey("dbo.TblTerceros", "StrParametro3", "dbo.TblTerParametro3");
			DropForeignKey("dbo.TblTerceros", "StrParametro1", "dbo.TblTerParametro1");
			DropForeignKey("dbo.TblTerceros", "StrSector", "dbo.TblSectores");
			DropForeignKey("dbo.TblResponsabilidadesTerceros", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblResponsabilidadesTerceros", "StrResponsabilidad", "dbo.TblResponsabilidadesDIAN");
			DropForeignKey("dbo.TblReferenciasTercero", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblProductosTercero", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblParDiferidos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblNovedadesDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblLocalesPropietarios", "StrPropietario", "dbo.TblTerceros");
			DropForeignKey("dbo.TblFacturaSerie", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblEventos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblEncCabeza", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocParametro1", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocPagos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDetallePagos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCorreosEnvio", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCorreosEnviados", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblContactos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblConDetalleDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblConActivos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCitas", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblTerceros", "StrBarrio", "dbo.TblBarrios");
			DropForeignKey("dbo.TblAsambleasDetalle", "StrAsistente", "dbo.TblTerceros");
			DropForeignKey("dbo.TblLocalesPropietarios", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblLocalesApertura", "Local", "dbo.TblLocales");
			DropForeignKey("dbo.TblFacturaSerie", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblDocumentos", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblDocumentos", "StrFormaDePagoDian", "dbo.TblFormasdePagoDIAN");
			DropForeignKey("dbo.TblFacturaE", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblExtensionesDian", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosPago", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosCuotas", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosAdquiriente", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDescuentoFin", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentos", "StrConceptoDocAdicional", "dbo.TblConceptosDocAdicionalDIAN");
			DropForeignKey("dbo.TblCartera", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblMaximoMinimo", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblFisico", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblDocumentos", "IntBodegaDes", "dbo.TblBodegas");
			DropForeignKey("dbo.TblDetalleDocumentos", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblCiudades", "StrZona", "dbo.TblZonas");
			DropForeignKey("dbo.TblTerceros", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblFletes", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblFletes", "StrTransportador", "dbo.TblTransportadores");
			DropForeignKey("dbo.TblDocumentos", "StrTransportador", "dbo.TblTransportadores");
			DropForeignKey("dbo.TblEmpleados", "StrCiudadDoc", "dbo.TblCiudades");
			DropForeignKey("dbo.TblContactos", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblContactos", "StrParentesco", "dbo.TblParentesco");
			DropForeignKey("dbo.TblContactosReferencia", new[] { "StrTercero", "StrContacto" }, "dbo.TblContactos");
			DropForeignKey("dbo.TblContactosCargo", new[] { "StrTercero", "StrContacto" }, "dbo.TblContactos");
			DropForeignKey("dbo.TblEmpleados", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblContactosCargo", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblCargoProfesion", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblEmpleadoProfesion", "IntProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblVacaciones", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblTurnoLaborado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblTiempoLaborado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "StrTarifaArp", "dbo.TblTarifasArp");
			DropForeignKey("dbo.TblSalarios", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "IntRegimen", "dbo.TblRegimenLab");
			DropForeignKey("dbo.TblTurnoLaboradoPeriodo", "StrPuesto", "dbo.TblPuesto");
			DropForeignKey("dbo.TblEmpleados", "StrPuesto", "dbo.TblPuesto");
			DropForeignKey("dbo.TblPrimaSem", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblPrestamos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblPagosEmpleado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNovedadesP", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNovedadesG", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNetos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblLiquidacion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblGestionDocumentos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "StrFondoPensiones", "dbo.TblFondos");
			DropForeignKey("dbo.TblEmpleados", "StrEntidadF", "dbo.TblEntidades");
			DropForeignKey("dbo.TblEmpleadosContratos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadosContratos", "StrTipoCotizante", "dbo.TblTiposCotizantes");
			DropForeignKey("dbo.TblEmpleadosContratos", "IntTipoContrato", "dbo.TblTipoContrato");
			DropForeignKey("dbo.TblEmpleadoProfesion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadoEvaluacion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadoEvaluacion", "IntEvaluacion", "dbo.TblEvaluacion");
			DropForeignKey("dbo.TblDeducciones", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblConceptoEmpleado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblCesantiasAno", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrCcosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCcosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblMaximoMinimo", "StrUbicacion", "dbo.TblUbicaciones");
			DropForeignKey("dbo.TblProductos", "StrTipo", "dbo.TblTipos");
			DropForeignKey("dbo.TblSaldoPedidos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "IntRetencion", "dbo.TblRetencionFte");
			DropForeignKey("dbo.TblRangosPrecio", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductosXCategoria", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductosXCategoria", "StrCategoria", "dbo.TblCategoriasProd");
			DropForeignKey("dbo.TblProductosEquivalentes", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrPParametro6", "dbo.TblProdParametro6");
			DropForeignKey("dbo.TblProductos", "StrPParametro5", "dbo.TblProdParametro5");
			DropForeignKey("dbo.TblProductos", "StrPParametro4", "dbo.TblProdParametro4");
			DropForeignKey("dbo.TblProductos", "StrPParametro3", "dbo.TblProdParametro3");
			DropForeignKey("dbo.TblProductos", "StrPParametro2", "dbo.TblProdParametro2");
			DropForeignKey("dbo.TblProductos", "StrPParametro1", "dbo.TblProdParametro1");
			DropForeignKey("dbo.TblPresentacion", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblNovedadesDocumentos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblDocumentos", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblCambioMonedas", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblMaximoMinimo", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrLinea", "dbo.TblLineas");
			DropForeignKey("dbo.TblListaChequeo", "StrLinea", "dbo.TblLineas");
			DropForeignKey("dbo.TblCaracteristicas", new[] { "StrLinea", "IntItem" }, "dbo.TblListaChequeo");
			DropForeignKey("dbo.TblProductos", "IntIva", "dbo.TblIvas");
			DropForeignKey("dbo.TblProductos", "IntImpuesto1", "dbo.TblImpuesto1");
			DropForeignKey("dbo.TblProductos", "StrGrupo", "dbo.TblGrupos");
			DropForeignKey("dbo.TblFisico", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblFacturaSerie", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblEnsamble", "StrProductoSecundario", "dbo.TblProductos");
			DropForeignKey("dbo.TblEnsamble", "StrProductoPPal", "dbo.TblProductos");
			DropForeignKey("dbo.TblDetalleDocumentos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrClase", "dbo.TblClases");
			DropForeignKey("dbo.TblDocumentos", "StrClase", "dbo.TblClases");
			DropForeignKey("dbo.TblSaldosBancos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblRecaudos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblNetos", "StrBancoOr", "dbo.TblBancos");
			DropForeignKey("dbo.TblSaldosNom", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblPagosEmpleado", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNovedadesP", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNovedadesG", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNetos", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblLiquidacion", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblProductos", "StrUnidad", "dbo.TblUnidades");
			DropForeignKey("dbo.TblConceptosNom", "StrUnidad", "dbo.TblUnidades");
			DropForeignKey("dbo.TblConceptosNom", "IntTipoConcepto", "dbo.TblTipoConceptosNom");
			DropForeignKey("dbo.TblSaldosNom", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblSaldosNom", new[] { "StrEmpleado", "StrConcepto", "IntDocumento" }, "dbo.TblPrestamos");
			DropForeignKey("dbo.TblNovedadesTurnoP", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesTurnoG", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesTurnoP", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblNovedadesTurnoG", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblEmpleados", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblNovedadesP", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesG", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNoLiquidables", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblLiquidacion", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblLiqConceptos", "StrConceptoPPal", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblConceptosNom", "StrGrupoUGPP", "dbo.TblGruposUGPP");
			DropForeignKey("dbo.TblConceptoEmpleado", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblDeducciones", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblForPagos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblFormasdePago", "StrIdBancoFPago", "dbo.TblBancos");
			DropForeignKey("dbo.TblForPagos", "IntForPago", "dbo.TblFormasdePago");
			DropForeignKey("dbo.TblVinculados", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblParametrosComisiones", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrPresupuesto", "dbo.TblOportunidadesPresupuesto");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrEdad", "dbo.TblOportunidadesEdades");
			DropForeignKey("dbo.TblOportunidades", "Resultado", "dbo.TblResultados");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrOportunidad", "dbo.TblOportunidades");
			DropForeignKey("dbo.TblDocumentos", "StrOportunidad", "dbo.TblOportunidades");
			DropForeignKey("dbo.TblOportunidades", "StrCrmParametro2", "dbo.TblCrmParametro2");
			DropForeignKey("dbo.TblOportunidades", "StrCrmParametro1", "dbo.TblCrmParametro1");
			DropForeignKey("dbo.TblOportunidades", "Causa", "dbo.TblCausas");
			DropForeignKey("dbo.TblEventos", "StrCausa", "dbo.TblCausas");
			DropForeignKey("dbo.TblEventos", "StrVersion", "dbo.TblVersiones");
			DropForeignKey("dbo.TblAplicativosActualizacion", "StrVersion", "dbo.TblVersiones");
			DropForeignKey("dbo.TblEstacionesLic", "IntIdAplicativo", "dbo.TblAplicativos");
			DropForeignKey("dbo.TblAplicativosActualizacion", "IntIdAplicativo", "dbo.TblAplicativos");
			DropForeignKey("dbo.TblReferenciasTercero", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblReferencias", "StrMarca", "dbo.TblReferenciaMarca");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrReferenciaMarca", "dbo.TblReferenciaMarca");
			DropForeignKey("dbo.TblReferencias", "StrLinea", "dbo.TblReferenciaLinea");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrReferenciaLinea", "dbo.TblReferenciaLinea");
			DropForeignKey("dbo.TblEventos", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblEncCabeza", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblUsuariosXPerfil", "Usuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblUsuariosMesas", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblUsuariosCaja", "strIdUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblOpcXUsuario", "Usuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblOpcXUsuario", new[] { "Aplicacion", "Opcion" }, "dbo.TblOpciones");
			DropForeignKey("dbo.TblOpcXPerfil", new[] { "Aplicacion", "Opcion" }, "dbo.TblOpciones");
			DropForeignKey("dbo.TblHistoricoClics", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblEncCabeza", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblCitas", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblEncuestas", "IntTipoEncuesta", "dbo.TblEncTipoEncuestas");
			DropForeignKey("dbo.TblEncCabeza", "IntEncuesta", "dbo.TblEncuestas");
			DropForeignKey("dbo.TblEncDetalle", new[] { "IntEncuesta", "IntNroEncuesta" }, "dbo.TblEncCabeza");
			DropForeignKey("dbo.TblDocumentos", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblEventos", "IntPrioridad", "dbo.TblPrioridadesEventos");
			DropForeignKey("dbo.TblEventos", "IntNivel", "dbo.TblNivelEvento");
			DropForeignKey("dbo.TblOportunidades", "Estado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEventos", "IntEstado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEstadosXTipoEvento", "StrEstado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEventos", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblEstadosXTipoEvento", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblDocumentos", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblDetalleEventos", new[] { "IntEmpresa", "IntEvento" }, "dbo.TblEventos");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrFuente", "dbo.TblFuentes");
			DropForeignKey("dbo.TblDocumentos", "StrDVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblDocPagos", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblForPagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" }, "dbo.TblDocPagos");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" }, "dbo.TblDocPagos");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblSaldosBancos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblFisico", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblVariablesDetalle", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblSaldosBancos", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblRetRegimen", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblTransaccionUsuario", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblTransaccionesRestriccion", new[] { "IntEmpresa", "StrTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblTransaccionesCaja", new[] { "IntEmpresa", "IntIdTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblSaldoPedidos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRetRegimen", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRecaudos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRecaudos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblDocumentos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblDocPagos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblParametrosContabilidadAdm", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblFormatosTransaccion", new[] { "IntEmpresa", "StrTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblDocPagos", new[] { "IntEmpresa", "IntTipoRecibo" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblPresupuesto", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCuenta" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSubCcosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSubCcosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblVariablesDetalle", "IntVariable", "dbo.TblVariables");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrUnidad" }, "dbo.TblPresentacion");
			DropForeignKey("dbo.TblFisicoTmp", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblFisico", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblDetalleListaChequeo", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento", "StrProducto", "StrLote", "StrTalla", "StrColor", "IntBodega", "StrSerie", "StrSerie1", "StrUbicacion" }, "dbo.TblDetalleDocumentos");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetallePagos", "StrConcepto", "dbo.TblConceptosPago");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblParametrosCorreo", "IntIdEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblParametrosCorreo", "StrtipoCorreo", "dbo.TblTiposCorreo");
			DropForeignKey("dbo.TblFisico", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblEmpresasCamposFormato", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblDocPagos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblConDocumentos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrComprobante", "IntDocumento" }, "dbo.TblConDocumentos");
			DropForeignKey("dbo.TblConDocumentos", new[] { "IntEmpresa", "StrComprobante" }, "dbo.TblComprobantes");
			DropForeignKey("dbo.TblEmpleados", "InTFormaPago", "dbo.TblFormasdePago");
			DropForeignKey("dbo.TblClases", "StrIdBancoTCredito", "dbo.TblBancos");
			DropForeignKey("dbo.TblConActivos", "StrUbicacion", "dbo.TblUbicaciones");
			DropForeignKey("dbo.TblConActivos", new[] { "IntEmpresa", "StrGrupo" }, "dbo.TblGrupoActivos");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrActivo" }, "dbo.TblConActivos");
			DropForeignKey("dbo.TblConActivos", "StrParametro1", "dbo.TblActParametro1");
			DropForeignKey("dbo.TblProfesiones", "IntEducacion", "dbo.TblEducacion");
			DropForeignKey("dbo.TblContactos", "StrProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblCargoProfesion", "IntProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblBodegas", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblAsambleasDetalle", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblAsambleasDetalle", "DatFecha", "dbo.TblAsambleas");
			DropForeignKey("dbo.TblAplicativosServidores", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblActividadEcoTercero", "StrTercero", "dbo.TblTerceros");
			DropIndex("dbo.TblTiposCalificacionAnalisis", new[] { "IntTipoAnalisis" });
			DropIndex("dbo.TblTareasProgramacion", new[] { "StrIdTarea" });
			DropIndex("dbo.TblTareasParametros", new[] { "StrIdTarea" });
			DropIndex("dbo.TblMMParametros", new[] { "StrConcepto" });
			DropIndex("dbo.TblMMParametros", new[] { "StrFormato" });
			DropIndex("dbo.TblMMConceptosFormato", new[] { "StrFormato" });
			DropIndex("dbo.TblMMConceptosFormato", new[] { "StrConcepto" });
			DropIndex("dbo.TblEstacionesPos", new[] { "StrEstablecimiento" });
			DropIndex("dbo.TblEncPreguntas", new[] { "IntTipoEncuesta", "IntTipoPregunta" });
			DropIndex("dbo.TblEcommerceDoc", new[] { "GuidComprador" });
			DropIndex("dbo.TblDetalleInformes", new[] { "IntInforme" });
			DropIndex("dbo.TblDivipola", new[] { "StrDepartamento" });
			DropIndex("dbo.TblDetalleMovCaja1", new[] { "IdDetReg" });
			DropIndex("dbo.TblDetalleMovCaja", new[] { "IntIdRegCaja" });
			DropIndex("dbo.TblMovimientosCaja", new[] { "StrIdCaja" });
			DropIndex("dbo.TblAgendaEstados", new[] { "StrIdArea" });
			DropIndex("dbo.TblResponsabilidadesTerceros", new[] { "StrResponsabilidad" });
			DropIndex("dbo.TblResponsabilidadesTerceros", new[] { "StrTercero" });
			DropIndex("dbo.TblProductosTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblParDiferidos", new[] { "StrTercero" });
			DropIndex("dbo.TblCorreosEnvio", new[] { "StrTercero" });
			DropIndex("dbo.TblCorreosEnviados", new[] { "StrTercero" });
			DropIndex("dbo.TblLocalesPropietarios", new[] { "StrPropietario" });
			DropIndex("dbo.TblLocalesPropietarios", new[] { "StrLocal" });
			DropIndex("dbo.TblLocalesApertura", new[] { "Local" });
			DropIndex("dbo.TblFacturaE", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblExtensionesDian", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosPago", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosCuotas", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosAdquiriente", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDescuentoFin", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblCartera", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblFletes", new[] { "StrCiudad" });
			DropIndex("dbo.TblFletes", new[] { "StrTransportador" });
			DropIndex("dbo.TblContactosReferencia", new[] { "StrTercero", "StrContacto" });
			DropIndex("dbo.TblVacaciones", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTurnoLaborado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTiempoLaborado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblSalarios", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTurnoLaboradoPeriodo", new[] { "StrPuesto" });
			DropIndex("dbo.TblPrimaSem", new[] { "StrEmpleado" });
			DropIndex("dbo.TblGestionDocumentos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "StrTipoCotizante" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "IntTipoContrato" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblEmpleadoEvaluacion", new[] { "IntEvaluacion" });
			DropIndex("dbo.TblEmpleadoEvaluacion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblCesantiasAno", new[] { "StrEmpleado" });
			DropIndex("dbo.TblRangosPrecio", new[] { "StrProducto" });
			DropIndex("dbo.TblProductosXCategoria", new[] { "StrCategoria" });
			DropIndex("dbo.TblProductosXCategoria", new[] { "StrProducto" });
			DropIndex("dbo.TblProductosEquivalentes", new[] { "StrProducto" });
			DropIndex("dbo.TblNovedadesDocumentos", new[] { "StrProducto" });
			DropIndex("dbo.TblNovedadesDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblCambioMonedas", new[] { "StrMoneda" });
			DropIndex("dbo.TblCaracteristicas", new[] { "StrLinea", "IntItem" });
			DropIndex("dbo.TblListaChequeo", new[] { "StrLinea" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrLocal" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrProducto" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrTercero" });
			DropIndex("dbo.TblEnsamble", new[] { "StrProductoSecundario" });
			DropIndex("dbo.TblEnsamble", new[] { "StrProductoPPal" });
			DropIndex("dbo.TblPagosEmpleado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblPagosEmpleado", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblPrestamos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblSaldosNom", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblSaldosNom", new[] { "StrEmpleado", "StrConcepto", "IntDocumento" });
			DropIndex("dbo.TblNovedadesTurnoP", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesTurnoP", new[] { "IntTurno" });
			DropIndex("dbo.TblNovedadesTurnoG", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesTurnoG", new[] { "IntTurno" });
			DropIndex("dbo.TblNovedadesP", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesP", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNovedadesP", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNovedadesG", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNovedadesG", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesG", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNoLiquidables", new[] { "StrConcepto" });
			DropIndex("dbo.TblLiqConceptos", new[] { "StrConceptoPPal" });
			DropIndex("dbo.TblConceptoEmpleado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblConceptoEmpleado", new[] { "StrConcepto" });
			DropIndex("dbo.TblConceptosNom", new[] { "StrGrupoUGPP" });
			DropIndex("dbo.TblConceptosNom", new[] { "StrUnidad" });
			DropIndex("dbo.TblConceptosNom", new[] { "IntTipoConcepto" });
			DropIndex("dbo.TblLiquidacion", new[] { "StrConcepto" });
			DropIndex("dbo.TblLiquidacion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblLiquidacion", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDeducciones", new[] { "StrEmpleado" });
			DropIndex("dbo.TblDeducciones", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNetos", new[] { "StrBancoOr" });
			DropIndex("dbo.TblNetos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNetos", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblVinculados", new[] { "StrVendedor" });
			DropIndex("dbo.TblVinculados", new[] { "StrTercero" });
			DropIndex("dbo.TblParametrosComisiones", new[] { "StrVendedor" });
			DropIndex("dbo.TblEstacionesLic", new[] { "IntIdAplicativo" });
			DropIndex("dbo.TblAplicativosActualizacion", new[] { "StrVersion" });
			DropIndex("dbo.TblAplicativosActualizacion", new[] { "IntIdAplicativo" });
			DropIndex("dbo.TblReferenciasTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblReferenciasTercero", new[] { "StrReferencia" });
			DropIndex("dbo.TblUsuariosXPerfil", new[] { "Usuario" });
			DropIndex("dbo.TblUsuariosMesas", new[] { "StrUsuario" });
			DropIndex("dbo.TblUsuariosCaja", new[] { "strIdUsuario" });
			DropIndex("dbo.TblOpcXPerfil", new[] { "Aplicacion", "Opcion" });
			DropIndex("dbo.TblOpcXUsuario", new[] { "Usuario" });
			DropIndex("dbo.TblOpcXUsuario", new[] { "Aplicacion", "Opcion" });
			DropIndex("dbo.TblHistoricoClics", new[] { "StrUsuario" });
			DropIndex("dbo.TblCitas", new[] { "StrTercero" });
			DropIndex("dbo.TblCitas", new[] { "StrUsuario" });
			DropIndex("dbo.TblEncuestas", new[] { "IntTipoEncuesta" });
			DropIndex("dbo.TblEncDetalle", new[] { "IntEncuesta", "IntNroEncuesta" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrUsuario" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrReferencia" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrTercero" });
			DropIndex("dbo.TblEncCabeza", new[] { "IntEncuesta" });
			DropIndex("dbo.TblReferencias", new[] { "StrLinea" });
			DropIndex("dbo.TblReferencias", new[] { "StrMarca" });
			DropIndex("dbo.TblEstadosXTipoEvento", new[] { "StrEstado" });
			DropIndex("dbo.TblEstadosXTipoEvento", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblDetalleEventos", new[] { "IntEmpresa", "IntEvento" });
			DropIndex("dbo.TblEventos", new[] { "StrVersion" });
			DropIndex("dbo.TblEventos", new[] { "IntEstado" });
			DropIndex("dbo.TblEventos", new[] { "IntNivel" });
			DropIndex("dbo.TblEventos", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblEventos", new[] { "IntPrioridad" });
			DropIndex("dbo.TblEventos", new[] { "StrCausa" });
			DropIndex("dbo.TblEventos", new[] { "StrReferencia" });
			DropIndex("dbo.TblEventos", new[] { "StrTercero" });
			DropIndex("dbo.TblOportunidades", new[] { "StrCrmParametro2" });
			DropIndex("dbo.TblOportunidades", new[] { "StrCrmParametro1" });
			DropIndex("dbo.TblOportunidades", new[] { "Causa" });
			DropIndex("dbo.TblOportunidades", new[] { "Resultado" });
			DropIndex("dbo.TblOportunidades", new[] { "Estado" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrTercero" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrOportunidad" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrFuente" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrVendedor" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrPresupuesto" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrReferenciaMarca" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrReferenciaLinea" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrEdad" });
			DropIndex("dbo.TblSaldosBancos", new[] { "IntEmpresa" });
			DropIndex("dbo.TblSaldosBancos", new[] { "StrBanco" });
			DropIndex("dbo.TblSaldosBancos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblTransaccionUsuario", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblTransaccionesRestriccion", new[] { "IntEmpresa", "StrTransaccion" });
			DropIndex("dbo.TblTransaccionesCaja", new[] { "IntEmpresa", "IntIdTransaccion" });
			DropIndex("dbo.TblSaldoPedidos", new[] { "StrProducto" });
			DropIndex("dbo.TblSaldoPedidos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblDocParametro1", new[] { "StrTercero" });
			DropIndex("dbo.TblRecaudos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblRecaudos", new[] { "StrBanco" });
			DropIndex("dbo.TblRecaudos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblParametrosContabilidadAdm", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblFormatosTransaccion", new[] { "IntEmpresa", "StrTransaccion" });
			DropIndex("dbo.TblRetRegimen", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrCcosto" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSubCcosto" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntVariable" });
			DropIndex("dbo.TblPresentacion", new[] { "StrProducto" });
			DropIndex("dbo.TblFisicoTmp", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblDetalleListaChequeo", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento", "StrProducto", "StrLote", "StrTalla", "StrColor", "IntBodega", "StrSerie", "StrSerie1", "StrUbicacion" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntBodega" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrUnidad" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetallePagos", new[] { "StrTercero" });
			DropIndex("dbo.TblDetallePagos", new[] { "StrConcepto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "StrTercero" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCcosto" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSubCcosto" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCuenta" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblParametrosCorreo", new[] { "StrtipoCorreo" });
			DropIndex("dbo.TblParametrosCorreo", new[] { "IntIdEmpresa" });
			DropIndex("dbo.TblEmpresasCamposFormato", new[] { "IntEmpresa" });
			DropIndex("dbo.TblFisico", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblFisico", new[] { "IntBodega" });
			DropIndex("dbo.TblFisico", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblFisico", new[] { "IntEmpresa" });
			DropIndex("dbo.TblConDocumentos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblConDocumentos", new[] { "IntEmpresa", "StrComprobante" });
			DropIndex("dbo.TblDocPagos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblDocPagos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDocPagos", new[] { "StrVendedor" });
			DropIndex("dbo.TblDocPagos", new[] { "StrTercero" });
			DropIndex("dbo.TblDocPagos", new[] { "IntEmpresa", "IntTipoRecibo" });
			DropIndex("dbo.TblForPagos", new[] { "StrBanco" });
			DropIndex("dbo.TblForPagos", new[] { "IntForPago" });
			DropIndex("dbo.TblForPagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" });
			DropIndex("dbo.TblFormasdePago", new[] { "StrIdBancoFPago" });
			DropIndex("dbo.TblClases", new[] { "StrIdBancoTCredito" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro6" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro5" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro4" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro3" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro2" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro1" });
			DropIndex("dbo.TblProductos", new[] { "IntImpuesto1" });
			DropIndex("dbo.TblProductos", new[] { "IntRetencion" });
			DropIndex("dbo.TblProductos", new[] { "IntIva" });
			DropIndex("dbo.TblProductos", new[] { "StrMoneda" });
			DropIndex("dbo.TblProductos", new[] { "StrUnidad" });
			DropIndex("dbo.TblProductos", new[] { "StrTipo" });
			DropIndex("dbo.TblProductos", new[] { "StrClase" });
			DropIndex("dbo.TblProductos", new[] { "StrGrupo" });
			DropIndex("dbo.TblProductos", new[] { "StrLinea" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "StrUbicacion" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "IntBodega" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "StrProducto" });
			DropIndex("dbo.TblConActivos", new[] { "StrUbicacion" });
			DropIndex("dbo.TblConActivos", new[] { "StrParametro1" });
			DropIndex("dbo.TblConActivos", new[] { "StrTercero" });
			DropIndex("dbo.TblConActivos", new[] { "IntEmpresa", "StrGrupo" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrComprobante", "IntDocumento" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrActivo" });
			DropIndex("dbo.TblEmpleados", new[] { "IntTurno" });
			DropIndex("dbo.TblEmpleados", new[] { "StrEntidadF" });
			DropIndex("dbo.TblEmpleados", new[] { "InTFormaPago" });
			DropIndex("dbo.TblEmpleados", new[] { "StrTarifaArp" });
			DropIndex("dbo.TblEmpleados", new[] { "StrPuesto" });
			DropIndex("dbo.TblEmpleados", new[] { "StrFondoPensiones" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrCCosto" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSubCCosto" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSucursal" });
			DropIndex("dbo.TblEmpleados", new[] { "StrCargo" });
			DropIndex("dbo.TblEmpleados", new[] { "IntRegimen" });
			DropIndex("dbo.TblEmpleados", new[] { "StrCiudadDoc" });
			DropIndex("dbo.TblEmpleadoProfesion", new[] { "IntProfesion" });
			DropIndex("dbo.TblEmpleadoProfesion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblProfesiones", new[] { "IntEducacion" });
			DropIndex("dbo.TblCargoProfesion", new[] { "IntProfesion" });
			DropIndex("dbo.TblCargoProfesion", new[] { "StrCargo" });
			DropIndex("dbo.TblContactosCargo", new[] { "StrCargo" });
			DropIndex("dbo.TblContactosCargo", new[] { "StrTercero", "StrContacto" });
			DropIndex("dbo.TblContactos", new[] { "StrCiudad" });
			DropIndex("dbo.TblContactos", new[] { "StrParentesco" });
			DropIndex("dbo.TblContactos", new[] { "StrProfesion" });
			DropIndex("dbo.TblContactos", new[] { "StrTercero" });
			DropIndex("dbo.TblCiudades", new[] { "StrZona" });
			DropIndex("dbo.TblBodegas", new[] { "StrCiudad" });
			DropIndex("dbo.TblDocumentos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblDocumentos", new[] { "StrFormaDePagoDian" });
			DropIndex("dbo.TblDocumentos", new[] { "StrConceptoDocAdicional" });
			DropIndex("dbo.TblDocumentos", new[] { "StrReferencia" });
			DropIndex("dbo.TblDocumentos", new[] { "StrLocal" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblDocumentos", new[] { "StrMoneda" });
			DropIndex("dbo.TblDocumentos", new[] { "StrClase" });
			DropIndex("dbo.TblDocumentos", new[] { "IntBodegaDes" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTransportador" });
			DropIndex("dbo.TblDocumentos", new[] { "StrDVendedor" });
			DropIndex("dbo.TblDocumentos", new[] { "StrOportunidad" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblDocumentos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "StrAsistente" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "StrLocal" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "DatFecha" });
			DropIndex("dbo.TblAplicativosServidores", new[] { "StrTercero" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro5" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro4" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro3" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro1" });
			DropIndex("dbo.TblTerceros", new[] { "StrActividadEco" });
			DropIndex("dbo.TblTerceros", new[] { "StrBarrio" });
			DropIndex("dbo.TblTerceros", new[] { "StrSector" });
			DropIndex("dbo.TblTerceros", new[] { "StrCiudad" });
			DropIndex("dbo.TblTerceros", new[] { "IntTipoTercero" });
			DropIndex("dbo.TblActividadEcoTercero", new[] { "StrActividad" });
			DropIndex("dbo.TblActividadEcoTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblActividadEco", new[] { "IntTarifaCree" });
			DropTable("dbo.TmpVacacionesMasiva");
			DropTable("dbo.TmpTemporal");
			DropTable("dbo.TmpSp_Cartera");
			DropTable("dbo.TmpRotacionInventario");
			DropTable("dbo.TmpProductos");
			DropTable("dbo.TmpMovCaja");
			DropTable("dbo.TMPLiquidacionEmpleados");
			DropTable("dbo.TmpInforme2");
			DropTable("dbo.TmpInforme1");
			DropTable("dbo.TmpInforme");
			DropTable("dbo.TmpExtracto");
			DropTable("dbo.TmpConsaldo");
			DropTable("dbo.TmPConActivos");
			DropTable("dbo.TmpCarteraEnvio");
			DropTable("dbo.TmpAcumulados");
			DropTable("dbo.TblWap");
			DropTable("dbo.TblVotacionesDetalle");
			DropTable("dbo.TblVotaciones");
			DropTable("dbo.TblVentasPosDetalle");
			DropTable("dbo.TblVentasPos");
			DropTable("dbo.TblVendedoresTipo");
			DropTable("dbo.TblValorNetoR");
			DropTable("dbo.TblValores");
			DropTable("dbo.TblVacacionesDet");
			DropTable("dbo.TblUsuarioTerceros");
			DropTable("dbo.TblUGPP");
			DropTable("dbo.TblTransportadoras");
			DropTable("dbo.TblTransaccionesPuntosColombia");
			DropTable("dbo.TblTiposRecibo");
			DropTable("dbo.TblTiposInterfazNom");
			DropTable("dbo.TblTiposInterfazAdm");
			DropTable("dbo.TblTiposDoc");
			DropTable("dbo.TblTiposCartera");
			DropTable("dbo.TblTiposCalificacionAnalisis");
			DropTable("dbo.TblTiposAnalisis");
			DropTable("dbo.TblTipoProcesoPuntosColombia");
			DropTable("dbo.TblTiempoXPeriodo");
			DropTable("dbo.TblTiempoLaboradoR");
			DropTable("dbo.TblTiempoLaboradoP");
			DropTable("dbo.TblTiempoLaboradoD");
			DropTable("dbo.TblTiempoLabBase");
			DropTable("dbo.TblTerParametro2");
			DropTable("dbo.TblTercerosXEmpresa");
			DropTable("dbo.TblTelefonos");
			DropTable("dbo.TblTareasTiposParametros");
			DropTable("dbo.TblTareasTipos");
			DropTable("dbo.TblTareasEmailUsuarios");
			DropTable("dbo.TblTareasEmailTerceros");
			DropTable("dbo.TblTareasProgramacion");
			DropTable("dbo.TblTareasParametros");
			DropTable("dbo.TblTareas");
			DropTable("dbo.TblTallas");
			DropTable("dbo.TblSocios");
			DropTable("dbo.TblSmsEnvio");
			DropTable("dbo.TblSMSEnviados");
			DropTable("dbo.TblSmsCampanias");
			DropTable("dbo.TblSexos");
			DropTable("dbo.TblSeguimientoGps");
			DropTable("dbo.TblSaldosNomTmp");
			DropTable("dbo.TblRetMinFuente");
			DropTable("dbo.TblRetFuente");
			DropTable("dbo.TblRetenedores");
			DropTable("dbo.TblRetencionIca");
			DropTable("dbo.TblReportesCampos");
			DropTable("dbo.TblReportes");
			DropTable("dbo.TblRegistro");
			DropTable("dbo.TblRegimenTrib");
			DropTable("dbo.TblReferenciaTipoEvento");
			DropTable("dbo.TblReferenciasPendientes");
			DropTable("dbo.TblReferenciaControl");
			DropTable("dbo.TblPuntosXProductos");
			DropTable("dbo.TblPuntosXFPago");
			DropTable("dbo.TblPuntosColombia");
			DropTable("dbo.TblPuntos");
			DropTable("dbo.TblProvTecnologico");
			DropTable("dbo.TblPromocion");
			DropTable("dbo.TblProgramacionPagos");
			DropTable("dbo.TblProductosModelo");
			DropTable("dbo.TblProdActividad");
			DropTable("dbo.TblPresupuestoVentas");
			DropTable("dbo.TblPresupuestoCon");
			DropTable("dbo.TblPrestaciones");
			DropTable("dbo.TblPrecioUnitario");
			DropTable("dbo.TblPreciosXBodegas");
			DropTable("dbo.TblPOSParametro2");
			DropTable("dbo.TblPOSParametro1");
			DropTable("dbo.TblPlu5");
			DropTable("dbo.TblPlu4");
			DropTable("dbo.TblPlu2");
			DropTable("dbo.TblPlantillasReportes");
			DropTable("dbo.TblPlantillasGr");
			DropTable("dbo.TblPlantillas");
			DropTable("dbo.TblPlantillaCorreo");
			DropTable("dbo.TblPerfiles");
			DropTable("dbo.TblPendientesDoc");
			DropTable("dbo.TblPendientes");
			DropTable("dbo.TblParInstrumentosF");
			DropTable("dbo.TblParIndirectos");
			DropTable("dbo.TblParDisValores");
			DropTable("dbo.TblParDisCosto");
			DropTable("dbo.TblParDeterioroCartera");
			DropTable("dbo.TblParCierreAnual");
			DropTable("dbo.TblParAperturaNIIF");
			DropTable("dbo.TblParametrosSms");
			DropTable("dbo.TblParametrosMesas");
			DropTable("dbo.TblParametrosContabilidadNom");
			DropTable("dbo.TblParametrosComisionFPago");
			DropTable("dbo.TblParametrosCia");
			DropTable("dbo.TblParAjustesInflacion");
			DropTable("dbo.TblPagoEDocumentos");
			DropTable("dbo.TblPagoEConfirmacion");
			DropTable("dbo.TblOperaciones");
			DropTable("dbo.TblOpcRapXUsuario");
			DropTable("dbo.TblOpcionesAyudaGuiada");
			DropTable("dbo.TblOpcionesAyuda");
			DropTable("dbo.TblOpcExtrasXUsuario");
			DropTable("dbo.TblOpcExtrasXPerfil");
			DropTable("dbo.TblNotasUGPP");
			DropTable("dbo.TblNotasEF");
			DropTable("dbo.TblNoServicio");
			DropTable("dbo.TblNominaDianAjuste");
			DropTable("dbo.TblNominaDian");
			DropTable("dbo.TblMotivosRechCot");
			DropTable("dbo.TblModelos");
			DropTable("dbo.TblMMTemporal");
			DropTable("dbo.TblMMFormatosValor");
			DropTable("dbo.TblMMDatosEnca");
			DropTable("dbo.TblMMDatos");
			DropTable("dbo.TblMMParametros");
			DropTable("dbo.TblMMFormatos");
			DropTable("dbo.TblMMConceptosFormato");
			DropTable("dbo.TblMMConceptos");
			DropTable("dbo.TblMaxMinInf");
			DropTable("dbo.TblMarcaciones");
			DropTable("dbo.TblLogCopias");
			DropTable("dbo.TblLiqDef");
			DropTable("dbo.TblLineasXTercero");
			DropTable("dbo.TblInventarioPeriodico");
			DropTable("dbo.TblInterfaz");
			DropTable("dbo.TblInteresesRangos");
			DropTable("dbo.TblInstituciones");
			DropTable("dbo.TblInformesMant");
			DropTable("dbo.TblInconsistencias");
			DropTable("dbo.TblIncapacidades");
			DropTable("dbo.TblImpresoras");
			DropTable("dbo.TblImagenes");
			DropTable("dbo.TblHojas");
			DropTable("dbo.TblGruposConcepto");
			DropTable("dbo.TblGeneracionInforme");
			DropTable("dbo.TblFrecuencias");
			DropTable("dbo.TblFormatosNet");
			DropTable("dbo.TblFormasUsuario");
			DropTable("dbo.TblFisicoInf");
			DropTable("dbo.TblFestivos");
			DropTable("dbo.TblFEListaItems");
			DropTable("dbo.TblExtractoMov");
			DropTable("dbo.TblExtracto");
			DropTable("dbo.TblExportacion");
			DropTable("dbo.TblEventosRelacionados");
			DropTable("dbo.TblEventosLlamada");
			DropTable("dbo.TblEventosAlerta");
			DropTable("dbo.TblEventoParametro4");
			DropTable("dbo.TblEstados");
			DropTable("dbo.TblEstadoCivil");
			DropTable("dbo.TblEstacionesPos");
			DropTable("dbo.TblEstablecimientos");
			DropTable("dbo.TblEscolaridad");
			DropTable("dbo.TblEncTipoPreguntas");
			DropTable("dbo.TblEncPreguntas");
			DropTable("dbo.TblEncabezadoPagosE");
			DropTable("dbo.TblEmpresasXUsuario");
			DropTable("dbo.TblEmpresasXPerfil");
			DropTable("dbo.TblEmpParametro1");
			DropTable("dbo.TblEdiOc");
			DropTable("dbo.TblEcommerceEntrega");
			DropTable("dbo.TblEcommerceDoc");
			DropTable("dbo.TblEcommerceComprador");
			DropTable("dbo.TblDotaciones");
			DropTable("dbo.TblDotacionEmpleados");
			DropTable("dbo.TblDocumentosGestion");
			DropTable("dbo.TblDocumentosAnexos");
			DropTable("dbo.TblDispositivos");
			DropTable("dbo.TblDireccionesComprador");
			DropTable("dbo.TblDiasSinIva");
			DropTable("dbo.TblDiagnosticos");
			DropTable("dbo.TblDetPedidosDocumento");
			DropTable("dbo.TblDeterioroCartera");
			DropTable("dbo.TblDetDocumentoValidacion");
			DropTable("dbo.TblDetallesPagoE");
			DropTable("dbo.TblInformes");
			DropTable("dbo.TblDetalleInformes");
			DropTable("dbo.TblDespacho");
			DropTable("dbo.TblDescuentosDian");
			DropTable("dbo.TblDescuentos");
			DropTable("dbo.TblDivipola");
			DropTable("dbo.TblDepartamento");
			DropTable("dbo.TblDenominaciones");
			DropTable("dbo.TblCrmParametro4");
			DropTable("dbo.TblCrmParametro3");
			DropTable("dbo.TblCorreosPos");
			DropTable("dbo.TblCorreosCampanias");
			DropTable("dbo.TblCorreosBloqueados");
			DropTable("dbo.TblConsultas");
			DropTable("dbo.TblConsignacion");
			DropTable("dbo.TblConGrupos");
			DropTable("dbo.TblConceptosNotasDIAN");
			DropTable("dbo.TblConceptosNomDIAN");
			DropTable("dbo.TblConAdm");
			DropTable("dbo.TblConActivosSeguros");
			DropTable("dbo.TblCompetidores");
			DropTable("dbo.TblComparativo");
			DropTable("dbo.TblComisiones");
			DropTable("dbo.TblColores");
			DropTable("dbo.TblClasesDoc");
			DropTable("dbo.TblCesantiasAnt");
			DropTable("dbo.TblCertificadosRetW");
			DropTable("dbo.TblCertificadosRet");
			DropTable("dbo.TblCategoriasEmpl");
			DropTable("dbo.TblCategoriaPuntos");
			DropTable("dbo.TblCampos");
			DropTable("dbo.TblCambioTurno");
			DropTable("dbo.TblCalendarioEstado");
			DropTable("dbo.TblDetalleMovCaja1");
			DropTable("dbo.TblDetalleMovCaja");
			DropTable("dbo.TblMovimientosCaja");
			DropTable("dbo.TblCajas");
			DropTable("dbo.TblBalanzaRegistros");
			DropTable("dbo.TblAnos");
			DropTable("dbo.TblAreas");
			DropTable("dbo.TblAgendaEstados");
			DropTable("dbo.TblAcumulado");
			DropTable("dbo.TblActividadTipoEvento");
			DropTable("dbo.TblActividades");
			DropTable("dbo.TblTarifasCree");
			DropTable("dbo.TblTiposTercero");
			DropTable("dbo.TblTerParametro5");
			DropTable("dbo.TblTerParametro4");
			DropTable("dbo.TblTerParametro3");
			DropTable("dbo.TblTerParametro1");
			DropTable("dbo.TblSectores");
			DropTable("dbo.TblResponsabilidadesDIAN");
			DropTable("dbo.TblResponsabilidadesTerceros");
			DropTable("dbo.TblProductosTercero");
			DropTable("dbo.TblParDiferidos");
			DropTable("dbo.TblCorreosEnvio");
			DropTable("dbo.TblCorreosEnviados");
			DropTable("dbo.TblBarrios");
			DropTable("dbo.TblLocalesPropietarios");
			DropTable("dbo.TblLocalesApertura");
			DropTable("dbo.TblFormasdePagoDIAN");
			DropTable("dbo.TblFacturaE");
			DropTable("dbo.TblExtensionesDian");
			DropTable("dbo.TblDocumentosPago");
			DropTable("dbo.TblDocumentosCuotas");
			DropTable("dbo.TblDocumentosAdquiriente");
			DropTable("dbo.TblDescuentoFin");
			DropTable("dbo.TblConceptosDocAdicionalDIAN");
			DropTable("dbo.TblCartera");
			DropTable("dbo.TblZonas");
			DropTable("dbo.TblTransportadores");
			DropTable("dbo.TblFletes");
			DropTable("dbo.TblParentesco");
			DropTable("dbo.TblContactosReferencia");
			DropTable("dbo.TblVacaciones");
			DropTable("dbo.TblTurnoLaborado");
			DropTable("dbo.TblTiempoLaborado");
			DropTable("dbo.TblTarifasArp");
			DropTable("dbo.TblSalarios");
			DropTable("dbo.TblRegimenLab");
			DropTable("dbo.TblTurnoLaboradoPeriodo");
			DropTable("dbo.TblPuesto");
			DropTable("dbo.TblPrimaSem");
			DropTable("dbo.TblGestionDocumentos");
			DropTable("dbo.TblFondos");
			DropTable("dbo.TblEntidades");
			DropTable("dbo.TblTiposCotizantes");
			DropTable("dbo.TblTipoContrato");
			DropTable("dbo.TblEmpleadosContratos");
			DropTable("dbo.TblEvaluacion");
			DropTable("dbo.TblEmpleadoEvaluacion");
			DropTable("dbo.TblCesantiasAno");
			DropTable("dbo.TblTipos");
			DropTable("dbo.TblRetencionFte");
			DropTable("dbo.TblRangosPrecio");
			DropTable("dbo.TblCategoriasProd");
			DropTable("dbo.TblProductosXCategoria");
			DropTable("dbo.TblProductosEquivalentes");
			DropTable("dbo.TblProdParametro6");
			DropTable("dbo.TblProdParametro5");
			DropTable("dbo.TblProdParametro4");
			DropTable("dbo.TblProdParametro3");
			DropTable("dbo.TblProdParametro2");
			DropTable("dbo.TblProdParametro1");
			DropTable("dbo.TblNovedadesDocumentos");
			DropTable("dbo.TblCambioMonedas");
			DropTable("dbo.TblMonedas");
			DropTable("dbo.TblCaracteristicas");
			DropTable("dbo.TblListaChequeo");
			DropTable("dbo.TblLineas");
			DropTable("dbo.TblIvas");
			DropTable("dbo.TblImpuesto1");
			DropTable("dbo.TblGrupos");
			DropTable("dbo.TblFacturaSerie");
			DropTable("dbo.TblEnsamble");
			DropTable("dbo.TblPagosEmpleado");
			DropTable("dbo.TblUnidades");
			DropTable("dbo.TblTipoConceptosNom");
			DropTable("dbo.TblPrestamos");
			DropTable("dbo.TblSaldosNom");
			DropTable("dbo.TblNovedadesTurnoP");
			DropTable("dbo.TblTurnos");
			DropTable("dbo.TblNovedadesTurnoG");
			DropTable("dbo.TblNovedadesP");
			DropTable("dbo.TblNovedadesG");
			DropTable("dbo.TblNoLiquidables");
			DropTable("dbo.TblLiqConceptos");
			DropTable("dbo.TblGruposUGPP");
			DropTable("dbo.TblConceptoEmpleado");
			DropTable("dbo.TblConceptosNom");
			DropTable("dbo.TblLiquidacion");
			DropTable("dbo.TblDeducciones");
			DropTable("dbo.TblCalendarioNom");
			DropTable("dbo.TblNetos");
			DropTable("dbo.TblVinculados");
			DropTable("dbo.TblParametrosComisiones");
			DropTable("dbo.TblOportunidadesPresupuesto");
			DropTable("dbo.TblOportunidadesEdades");
			DropTable("dbo.TblResultados");
			DropTable("dbo.TblCrmParametro2");
			DropTable("dbo.TblCrmParametro1");
			DropTable("dbo.TblEstacionesLic");
			DropTable("dbo.TblAplicativos");
			DropTable("dbo.TblAplicativosActualizacion");
			DropTable("dbo.TblVersiones");
			DropTable("dbo.TblReferenciasTercero");
			DropTable("dbo.TblReferenciaMarca");
			DropTable("dbo.TblReferenciaLinea");
			DropTable("dbo.TblUsuariosXPerfil");
			DropTable("dbo.TblUsuariosMesas");
			DropTable("dbo.TblUsuariosCaja");
			DropTable("dbo.TblOpcXPerfil");
			DropTable("dbo.TblOpciones");
			DropTable("dbo.TblOpcXUsuario");
			DropTable("dbo.TblHistoricoClics");
			DropTable("dbo.TblCitas");
			DropTable("dbo.TblUsuarios");
			DropTable("dbo.TblEncTipoEncuestas");
			DropTable("dbo.TblEncuestas");
			DropTable("dbo.TblEncDetalle");
			DropTable("dbo.TblEncCabeza");
			DropTable("dbo.TblReferencias");
			DropTable("dbo.TblPrioridadesEventos");
			DropTable("dbo.TblNivelEvento");
			DropTable("dbo.TblTiposEvento");
			DropTable("dbo.TblEstadosXTipoEvento");
			DropTable("dbo.TblEstado");
			DropTable("dbo.TblDetalleEventos");
			DropTable("dbo.TblEventos");
			DropTable("dbo.TblCausas");
			DropTable("dbo.TblOportunidades");
			DropTable("dbo.TblFuentes");
			DropTable("dbo.TblOportunidadesEntradas");
			DropTable("dbo.TblVendedores");
			DropTable("dbo.TblSaldosBancos");
			DropTable("dbo.TblTransaccionUsuario");
			DropTable("dbo.TblTransaccionesRestriccion");
			DropTable("dbo.TblTransaccionesCaja");
			DropTable("dbo.TblSaldoPedidos");
			DropTable("dbo.TblDocParametro1");
			DropTable("dbo.TblRecaudos");
			DropTable("dbo.TblParametrosContabilidadAdm");
			DropTable("dbo.TblFormatosTransaccion");
			DropTable("dbo.TblTransacciones");
			DropTable("dbo.TblRetRegimen");
			DropTable("dbo.TblVariables");
			DropTable("dbo.TblVariablesDetalle");
			DropTable("dbo.TblSucursales");
			DropTable("dbo.TblPresentacion");
			DropTable("dbo.TblFisicoTmp");
			DropTable("dbo.TblLotes");
			DropTable("dbo.TblDetalleListaChequeo");
			DropTable("dbo.TblDetalleDocumentos");
			DropTable("dbo.TblSubCCosto");
			DropTable("dbo.TblConceptosPago");
			DropTable("dbo.TblDetallePagos");
			DropTable("dbo.TblPlanContableNIIF");
			DropTable("dbo.TblDetalleDocumentosGastos");
			DropTable("dbo.TblPlanContablePCGA");
			DropTable("dbo.TblPresupuesto");
			DropTable("dbo.TblTiposCorreo");
			DropTable("dbo.TblParametrosCorreo");
			DropTable("dbo.TblEmpresasCamposFormato");
			DropTable("dbo.TblEmpresas");
			DropTable("dbo.TblFisico");
			DropTable("dbo.TblComprobantes");
			DropTable("dbo.TblConDocumentos");
			DropTable("dbo.TblCalendarioAdm");
			DropTable("dbo.TblDocPagos");
			DropTable("dbo.TblForPagos");
			DropTable("dbo.TblFormasdePago");
			DropTable("dbo.TblBancos");
			DropTable("dbo.TblClases");
			DropTable("dbo.TblProductos");
			DropTable("dbo.TblMaximoMinimo");
			DropTable("dbo.TblUbicaciones");
			DropTable("dbo.TblGrupoActivos");
			DropTable("dbo.TblActParametro1");
			DropTable("dbo.TblConActivos");
			DropTable("dbo.TblConDetalleDocumentos");
			DropTable("dbo.TblCCosto");
			DropTable("dbo.TblEmpleados");
			DropTable("dbo.TblEmpleadoProfesion");
			DropTable("dbo.TblEducacion");
			DropTable("dbo.TblProfesiones");
			DropTable("dbo.TblCargoProfesion");
			DropTable("dbo.TblCargos");
			DropTable("dbo.TblContactosCargo");
			DropTable("dbo.TblContactos");
			DropTable("dbo.TblCiudades");
			DropTable("dbo.TblBodegas");
			DropTable("dbo.TblDocumentos");
			DropTable("dbo.TblLocales");
			DropTable("dbo.TblAsambleas");
			DropTable("dbo.TblAsambleasDetalle");
			DropTable("dbo.TblAplicativosServidores");
			DropTable("dbo.TblTerceros");
			DropTable("dbo.TblActividadEcoTercero");
			DropTable("dbo.TblActividadEco");
			DropTable("dbo.TblAcciones");
			DropTable("dbo.QryFactor");
			DropTable("dbo.dtproperties");
			DropTable("dbo.DTblIntereses");
			DropTable("dbo.DSysAudit");
			DropTable("dbo.DblTransaccionTipoTercero");
			DropTable("dbo.DblTiposLiquidacionNom");
			DropTable("dbo.DblParametrosContabilidad");
			DropTable("dbo.cdr");
		}
	}
}
