using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version2023210
	{
		/// <summary>
		/// Script versión 2023.2
		/// /// Código Versión: 2023210
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023210()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.2 ****************************************/

				/********** CASO 694408 - Nuevos Campos **********/
				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroPV bit NOT NULL DEFAULT(0);

				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroDoc bit NOT NULL DEFAULT(0);


				/********** CASO 680084 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntAlertaDiferenciaPrecio smallint NOT NULL DEFAULT(0);


				/********** CASO 685990 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntDependenciaTerceroAux smallint NOT NULL DEFAULT(0);

				ALTER TABLE TblDocumentos
				ADD IntDependenciaAux varchar(50) NOT NULL DEFAULT('0');

				/********** CASO 689851 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntVendedorPorCaja bit NOT NULL DEFAULT(0);


				/********** CASO 686555 - Nuevos Campos **********/
				/*Se eliminan claves primarias y relaciones en ambas tablas*/

				ALTER TABLE TblDetalleInformes
				DROP CONSTRAINT FK_TblDetalleInformes_TblInformes, PK_TblDetalleInformes;

				ALTER TABLE TblInformes
				DROP CONSTRAINT PK_TblInformes;

				/*Se crea campo IntEmpresa en ambas tablas*/
				ALTER TABLE TblInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				ALTER TABLE TblDetalleInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblInformes
				ADD CONSTRAINT PK_TblInformes PRIMARY KEY (IntEmpresa, IntIdInforme);

				ALTER TABLE TblDetalleInformes
				ADD CONSTRAINT PK_TblDetalleInformes PRIMARY KEY (IntEmpresa, IntInforme, StrLinea);

				/*Se crea relación en TblDetalleInformes*/
				ALTER TABLE TblDetalleInformes  WITH CHECK ADD  CONSTRAINT FK_TblDetalleInformes_TblInformes FOREIGN KEY(IntEmpresa, IntInforme)
				REFERENCES TblInformes (IntEmpresa, IntIdInforme)
				ON UPDATE CASCADE
				ON DELETE CASCADE


				/********** CASO 691434 - Nueva Tabla **********/
				CREATE TABLE TblFisicoFecha(
					IntEmpresa smallint NOT NULL,
					IntAno smallint NOT NULL,
					IntPeriodo smallint NOT NULL,
					IntBodega varchar(50) NOT NULL,
					StrProducto varchar(50) NOT NULL,
					StrLote varchar(50) NOT NULL,
					StrTalla varchar(50) NOT NULL,
					StrColor varchar(50) NOT NULL,
					StrUbicacion varchar(50) NOT NULL,
					DatFecha date NOT NULL,
					IntFisico numeric(17, 5) NOT NULL,
					IntEntradas numeric(17, 5) NOT NULL,
					IntSalidas numeric(17, 5) NOT NULL,
					IntCantidad numeric(17, 5) NOT NULL,
					IntInicial numeric(17, 5) NOT NULL,
					IntImprimir bit NOT NULL,
					StrObservaciones varchar(150) NULL,
					IdSeguridad uniqueidentifier NOT NULL,
				 CONSTRAINT PK_TblFisicoFecha PRIMARY KEY CLUSTERED (
					IntEmpresa ASC,
					IntAno ASC,
					IntPeriodo ASC,
					IntBodega ASC,
					StrProducto ASC,
					StrLote ASC,
					StrTalla ASC,
					StrColor ASC,
					StrUbicacion ASC,
					DatFecha ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				) ON [PRIMARY]

				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntEmpresa  DEFAULT ((0)) FOR IntEmpresa
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntAno  DEFAULT ((0)) FOR IntAno
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntPeriodo  DEFAULT ((0)) FOR IntPeriodo
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntBodega  DEFAULT ('0') FOR IntBodega
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrLote  DEFAULT ('0') FOR StrLote
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrTalla  DEFAULT ('0') FOR StrTalla
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrColor  DEFAULT ('0') FOR StrColor
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrUbicacion  DEFAULT ((0)) FOR StrUbicacion
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_DatFecha  DEFAULT (getdate()) FOR DatFecha
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntFisico  DEFAULT ((0)) FOR IntFisico
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntEntradas  DEFAULT ((0)) FOR IntEntradas
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntSalidas  DEFAULT ((0)) FOR IntSalidas
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntCantidad  DEFAULT ((0)) FOR IntCantidad
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntInicial  DEFAULT ((0)) FOR IntInicial
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntImprimir  DEFAULT ((0)) FOR IntImprimir
				ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad
				ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblBodegas FOREIGN KEY(IntBodega)

				REFERENCES TblBodegas (IntIdBodega)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblBodegas

				ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblCalendarioAdm FOREIGN KEY(IntAno, IntPeriodo)
				REFERENCES TblCalendarioAdm (IntAno, IntPeriodo)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblCalendarioAdm

				ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblEmpresas FOREIGN KEY(IntEmpresa)
				REFERENCES TblEmpresas (IntIdEmpresa)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblEmpresas

				ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblLotes FOREIGN KEY(StrProducto, StrLote, StrTalla, StrColor)
				REFERENCES TblLotes (StrProducto, StrLote, StrTalla, StrColor)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblLotes

				ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblProductos FOREIGN KEY(StrProducto)
				REFERENCES TblProductos (StrIdProducto)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblProductos


				/********** CASO 689851 - Nueva Tabla **********/
				CREATE TABLE TblVendedoresCaja(
					StrIdCaja varchar(50) NOT NULL,
					StrIdVendedor varchar(50) NOT NULL,
					IdSeguridad uniqueidentifier NOT NULL,
				 CONSTRAINT PK_TblVendedoresCaja PRIMARY KEY CLUSTERED 
				(
					StrIdCaja ASC,
					StrIdVendedor ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				) ON [PRIMARY]

				ALTER TABLE TblVendedoresCaja ADD  DEFAULT ('') FOR StrIdCaja
				ALTER TABLE TblVendedoresCaja ADD  DEFAULT ('') FOR StrIdVendedor
				ALTER TABLE TblVendedoresCaja ADD  DEFAULT (newid()) FOR IdSeguridad
				ALTER TABLE TblVendedoresCaja  WITH CHECK ADD  CONSTRAINT FK_TblVendedoresCaja_TblVendedores FOREIGN KEY(StrIdVendedor)
				REFERENCES TblVendedores (StrIdVendedor)
				ALTER TABLE TblVendedoresCaja CHECK CONSTRAINT FK_TblVendedoresCaja_TblVendedores


				/********** CASO 693477 - Nuevos Campos **********/
				ALTER TABLE TblFacturaSerie
				ADD StrDetalle varchar(500) NULL;


				/********** CASO 699756 - Nuevos Campos **********/
				ALTER TABLE TblReferenciasTercero
				ADD StrVendedorExterno varchar(50) NOT NULL DEFAULT('0');


				/********** CASO 706178 - Nuevos Campos **********/
				ALTER TABLE TblMMDatos
				ADD IntValor27 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor28 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor29 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor30 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor31 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor32 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor33 numeric(17, 0) NULL DEFAULT(0);

				ALTER TABLE TblMMDatos
				ADD IntValor34 numeric(17, 0) NULL DEFAULT(0);


				/********** CASO 699756 - Nuevos Campos **********/
				ALTER TABLE TblNovedadesDocumentos
				ADD StrVendedorExterno varchar(50) NOT NULL DEFAULT('0');


				/********** CASO 682910 - Nuevo Campo **********/
				ALTER TABLE TblEmpresas
				ADD IntSeguridadContraseñas bit NOT NULL DEFAULT(0);


				/********** CASO 699756 - Valor Defecto 0 - NOT NULL **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero DISABLE TRIGGER ALL;

				/*Se actualiza valor de columna*/
				UPDATE TblReferenciasTercero
				SET IntDocumento = 0
				WHERE IntDocumento = NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero ENABLE TRIGGER ALL;

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntDocumento') and sys.objects.name='TblReferenciasTercero')
				BEGIN
				Drop statistics TblReferenciasTercero.IntDocumento
				END;

				/*Se modifica columna - restricción NOT NULL*/
				ALTER TABLE TblReferenciasTercero
				ALTER COLUMN IntDocumento int NOT NULL;


				/********** CASO 682910 - Nueva Tabla **********/
				CREATE TABLE TblParametrosContraseña(
					IntIdEmpresa smallint NOT NULL,
					IntRequisitoComplejidad bit NOT NULL,
					IntMayuscula bit NOT NULL,
					IntNumero bit NOT NULL,
					IntCaracterEspecial bit NOT NULL,
					IntVigencia bit NOT NULL,
					IntDiasVigencia smallint NOT NULL,
					IntAlertaVigencia bit NOT NULL,
					IntDiasAlerta smallint NOT NULL,
					IntHistorial bit NOT NULL,
					IntNumeroContraseñas smallint NOT NULL,
					IntLongitud bit NOT NULL,
					IntCantidadLogitud smallint NOT NULL,
					IdSeguridad uniqueidentifier NOT NULL,
				 CONSTRAINT PK_TblParametrosContraseña PRIMARY KEY CLUSTERED 
				(
					[IntIdEmpresa] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				) ON [PRIMARY]

				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntIdEmpresa  DEFAULT ((1)) FOR IntIdEmpresa
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntRequisitoComplejidad  DEFAULT ((0)) FOR IntRequisitoComplejidad
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntMayuscula  DEFAULT ((0)) FOR IntMayuscula
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntNumero  DEFAULT ((0)) FOR IntNumero
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntCaracterEspecial  DEFAULT ((0)) FOR IntCaracterEspecial
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntVigencia  DEFAULT ((0)) FOR IntVigencia
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntDiasVigencia  DEFAULT ((1)) FOR IntDiasVigencia
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntAlertaVigencia  DEFAULT ((0)) FOR IntAlertaVigencia
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntDiasAlerta  DEFAULT ((1)) FOR IntDiasAlerta
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntHistorial  DEFAULT ((0)) FOR IntHistorial
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntNumeroContraseñas  DEFAULT ((1)) FOR IntNumeroContraseñas
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntLongitud  DEFAULT ((0)) FOR IntLongitud
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntCantidadLogitud  DEFAULT ((3)) FOR IntCantidadLogitud
				ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad

				ALTER TABLE TblParametrosContraseña WITH CHECK ADD  CONSTRAINT FK_TblParametrosContraseña_TblEmpresas FOREIGN KEY(IntIdEmpresa)
				REFERENCES TblEmpresas (IntIdEmpresa)

				ALTER TABLE TblParametrosContraseña CHECK CONSTRAINT FK_TblParametrosContraseña_TblEmpresas


				/********** CASO 682910 - Nueva Tabla **********/
				CREATE TABLE TblUsuariosContraseñas(
					StrUsuario varchar(50) NOT NULL,
					StrClave varchar(50) NOT NULL,
					DatFechaCreacion datetime NOT NULL,
					IdSeguridad uniqueidentifier NOT NULL,
				 CONSTRAINT PK_TblUsuariosContraseñas PRIMARY KEY CLUSTERED 
				(
					StrUsuario ASC,
					StrClave ASC,
					DatFechaCreacion ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				) ON [PRIMARY]

				ALTER TABLE TblUsuariosContraseñas ADD  DEFAULT (getdate()) FOR DatFechaCreacion
				ALTER TABLE TblUsuariosContraseñas ADD  DEFAULT (newid()) FOR IdSeguridad

				ALTER TABLE TblUsuariosContraseñas  WITH CHECK ADD  CONSTRAINT FK_TblUsuariosContraseñas_TblUsuarios FOREIGN KEY(StrUsuario)
				REFERENCES TblUsuarios (StrIdUsuario)

				ALTER TABLE TblUsuariosContraseñas CHECK CONSTRAINT FK_TblUsuariosContraseñas_TblUsuarios


				/********** CASO 705127 - Nuevos campos **********/
				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				ALTER TABLE TblPresupuesto
				DROP CONSTRAINT FK_TblPresupuesto_TblEmpresas, PK_TblPresupuesto;

				/*Se crea campo IntEmpresa en ambas tablas*/
				ALTER TABLE TblPresupuesto
				ADD StrCuentaNiif varchar(50) NOT NULL DEFAULT('0');

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblPresupuesto
				ADD CONSTRAINT PK_TblPresupuesto PRIMARY KEY (IntEmpresa, IntAno, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, StrCuentaNiif);

				/*Se crean relaciones en TblPresupuesto*/
				ALTER TABLE TblPresupuesto  WITH CHECK ADD CONSTRAINT FK_TblPresupuesto_TblEmpresas FOREIGN KEY(IntEmpresa)
				REFERENCES TblEmpresas (IntIdEmpresa)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				ALTER TABLE TblPresupuesto WITH CHECK ADD CONSTRAINT FK_TblPresupuesto_TblPlanContableNiif FOREIGN KEY(IntEmpresa, StrCuentaNiif)
				REFERENCES TblPlanContableNIIF (IntEmpresa, StrIdCuenta)
				ON UPDATE CASCADE
				ON DELETE CASCADE


				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				ALTER TABLE TblPresupuestoCon
				DROP CONSTRAINT PK_TblPresupuestoCon;

				/*Se crea campo IntEmpresa en ambas tablas*/
				ALTER TABLE TblPresupuestoCon
				ADD StrCuentaNiif varchar(50) NOT NULL DEFAULT('0');

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblPresupuestoCon
				ADD CONSTRAINT PK_TblPresupuestoCon PRIMARY KEY (IntEmpresa, IntAno, IntPeriodo, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, StrCuentaNiif);


				/********** CASO 711730 - Nuevos campos **********/
				ALTER TABLE TblEmpresas
				ADD StrTerTipoIdDef varchar(2) NOT NULL DEFAULT('NI');

				ALTER TABLE TblEmpresas
				ADD StrTerDireccionDef varchar(80) NULL;

				ALTER TABLE TblEmpresas
				ADD StrTerTelefonoDef varchar(50) NULL;

				ALTER TABLE TblEmpresas
				ADD StrTerCodPostalDef varchar(80) NULL;


				/********** CASO 706178 - Actualización campo **********/

				/*Se inhabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL;

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'pabop'
				WHERE IntValor = 20

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'vapo'
				WHERE IntValor = 21

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'vaex'
				WHERE IntValor = 22

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor ENABLE TRIGGER ALL;



				/*Se inhabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos DISABLE TRIGGER ALL;

				UPDATE TblMMFormatos
				SET IntVersion = 4
				WHERE StrIdFormato = 2276

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos ENABLE TRIGGER ALL;


				/********** CASO 713213 - Ajuste Permiso **********/

				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				UPDATE Tblopciones
				SET OpcionPadre = '23101'
				WHERE IdOpcion = '23199'

				UPDATE Tblopciones
				SET StrClaseCss = null
				WHERE IdOpcion = '231991'

				UPDATE Tblopciones
				SET OpcionPadre = '23199'
				WHERE IdOpcion = '23199101'


				/********** CASO 712269 - Permiso Reportes **********/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				UPDATE Tblopciones
				SET OpcionPadre = '23101'
				WHERE IdOpcion = '23199'


				UPDATE Tblopciones
				SET StrClaseCss = null
				WHERE IdOpcion = '231991'


				UPDATE Tblopciones
				SET OpcionPadre = '23199'
				WHERE IdOpcion = '23199101'


				IF  not exists (Select * from TblOpciones where IdOpcion = '23500')
				BEGIN
					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'23500',	'Reportes',	'Ppal',	-1,	'Reportes',	'23',	0,	0,	1,	0,	NULL,	'icon-primitive-dot',	0,	NEWID())

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'235001',	'Reportes',	'Ppal',	-1,	'Reportes',	'23500',	0,	0,	1,	0,	NULL,	'icon-primitive-dot',	0,	NEWID())

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'2350011',	'Consulta Reportes',	'Ppal',	-1,	'Reportes',	'235001',	0,	0,	1,	0,	'Reportes',	'icon-file-spreadsheet',	0,	NEWID() )

					
					IF  exists (Select * from TblPerfiles where IdPerfil = '01')
					BEGIN
						/*PERMISOS POR PERFIL*/
						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'23500','01',1,1,1,1,1,1,1,0,NEWID())

						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'235001','01',1,1,1,1,1,1,1,0,NEWID())

						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'2350011','01',1,1,1,1,1,1,1,0,NEWID())
						
					END
	
				END
				ELSE 
				BEGIN
					UPDATE TblOpciones
					SET StrClaseCss = 'icon-primitive-dot'
					WHERE IdOpcion = '23500' or IdOpcion = '235001'


					UPDATE TblOpciones
					SET StrClaseCss = 'icon-file-spreadsheet', StrUrl = 'Reportes'
					WHERE IdOpcion = '2350011'
					
				END
				
				/********** CASO 686555 - Campo Nuevo y cambio primaria **********/
				/*TmpInforme*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme
				DROP CONSTRAINT PK_TmpInforme;

				/*Se crea campo IntEmpresa*/
				ALTER TABLE TmpInforme
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme
				ADD CONSTRAINT PK_TmpInforme PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Ci,IntEmpresa);

				/*TmpInforme1*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme1
				DROP CONSTRAINT PK_TmpInforme1;

				/*Se crea campo IntEmpresa*/
				ALTER TABLE TmpInforme1
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme1
				ADD CONSTRAINT PK_TmpInforme1 PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Tipo,IntEmpresa);

				/*TmpInforme2*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme2
				DROP CONSTRAINT PK_TmpInforme2;

				/*Se crea campo IntEmpresa*/
				ALTER TABLE TmpInforme2
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme2
				ADD CONSTRAINT PK_TmpInforme2 PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Tipo,IntEmpresa);

				UPDATE TblRegistro SET IntVersionBd = '2023210'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev1
		/// Código Versión: 2023211
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023211()
		{
			string sql = @"
				DELETE FROM TblOpciones where IdOpcion = '2350012'			

				/********** CASO 686555 - Campo Nuevo y cambio primaria **********/
				ALTER TABLE TblReferenciasTercero
				DROP CONSTRAINT PK_TblReferenciasTercero;

				ALTER TABLE TblReferenciasTercero
				ADD CONSTRAINT PK_TblReferenciasTercero PRIMARY KEY (IntEmpresa, StrReferencia, StrTercero, DatFechaI, StrVendedor, StrProducto);				

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero DISABLE TRIGGER ALL;

				/*Se actualiza valor de columna*/
				UPDATE TblReferenciasTercero
				SET IntDocumento = 0
				WHERE IntDocumento = NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero ENABLE TRIGGER ALL;


				/********** CASO 714167 - Cambio tipo dato **********/
				IF EXISTS ( SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntPorcentajeProduccion') and sys.objects.name='TblProductos')
					BEGIN
						Drop statistics TblProductos.IntPorcentajeProduccion
					END;

				ALTER TABLE TblProductos
				ALTER COLUMN IntPorcentajeProduccion numeric(17,5) NOT NULL;

				UPDATE TblRegistro SET IntVersionBd = '2023211'				
				";

			return sql;
		}


		/// <summary>
		/// Script versión 2023.2 Rev3
		/// Código Versión: 2023213
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023213()
		{
			string sql = @"
				/********** Nuevos campos **********/
				ALTER TABLE TblEmpresas
				ADD StrTerMailDef varchar(200) NULL;

				ALTER TABLE TblEmpresas
				ADD IntTerDireccionDef bit NOT NULL default(0);

				ALTER TABLE TblEmpresas
				ADD IntTerTelefonoDef bit NOT NULL default(0);

				ALTER TABLE TblEmpresas
				ADD IntTerCodPostalDef bit NOT NULL default(0);

				ALTER TABLE TblEmpresas
				ADD IntTerMailDef bit NOT NULL default(0);

				UPDATE TblRegistro SET IntVersionBd = '2023213'				
				";

			return sql;
		}


		/// <summary>
		/// Script versión 2023.2 Rev4
		/// Código Versión: 2023213
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023214()
		{
			string sql = @"
				UPDATE TblRegistro SET IntVersionBd = '2023214'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev5
		/// Código Versión: 2023215
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023215()
		{
			string sql = @"
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

				/********** CASO 720528 - Auditoria Opciones **********/
				UPDATE Tblopciones
				SET IntHabAuditoria = 1
				WHERE IdOpcion IN ('10531', '20531', '30531', '40531', '106317', '106318')


				/********** CASO 720526 - Actualiza edición de permiso **********/
				UPDATE TblOpciones
				SET Edicion = -1
				WHERE Idopcion = '23101493'

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;		
				";

			return sql;
		}

	}
}
