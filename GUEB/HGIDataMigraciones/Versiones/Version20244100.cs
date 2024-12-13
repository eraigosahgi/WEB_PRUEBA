using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20244100
	{

		/// <summary>
		/// Script versión 2024.4
		/// Código Versión: 20244100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20244100(ObjAutenticacion auth)
		{

			byte seguridad_campos = 0;
			try
			{
				DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
				seguridad_campos = System.Convert.ToByte(dt_empresa.Rows[0]["IntSeguridadEnCampos"]);
			}
			catch (Exception) { seguridad_campos = 0; }

			string sql = @"
				/**************************************** VERSIÓN 2024.4 ****************************************/

				/********** CASO 765620 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValidacionPrMin' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntValidacionPrMin smallint NOT NULL Default(0);
				END


				/********** CASO 726549 - Actualización Campo **********/
				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrComentario' AND TABLE_NAME = 'TblReferenciasTercero')
				BEGIN
					ALTER TABLE TblReferenciasTercero
					ALTER COLUMN StrComentario varchar(255);
				END


				/********** CASO 773282 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCambiaFPago' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntCambiaFPago smallint NOT NULL Default(0);
				END


				/********** CASO 773282 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuesto33' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntImpuesto33 smallint NOT NULL Default(0);
				END


				/********** CASO 763605 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipoContrato' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntTipoContrato smallint NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipoContrato' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntTipoContrato smallint NOT NULL Default(0);
				END


				/********** CASO 776739 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntFacturaxIva' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntFacturaxIva smallint NOT NULL Default(0);
				END


				/********** CASO 763605 - Nuevos Registros **********/
				-- Inserta Formatos

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos DISABLE TRIGGER ALL

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5247')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5247', '5247 Pagos o abonos en cuenta y retenciones practicadas en Contratos de Colaboración empresarial', 1, 1, 1, 1);
				END

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5248')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5248', '5248 Ingresos Recibidos en Contratos de Colaboración Empresarial', 1, 1, 1, 1);
				END

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5249')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5249', '5249 IVA Descontable en Contratos de Colaboración Empresarial', 1, 1, 1, 1);
				END

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5250')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5250', '5250 IVA Generado en Contratos de Colaboración Empresarial', 1, 1, 1, 1);
				END

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5251')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5251', '5251 Saldo en Cuentas por Cobrar al 31 de diciembre en Contratos de Colaboración Empresarial y Otros Contratos', 1, 1, 1, 1);
				END

				IF  not exists 
				(SELECT * FROM TblMMFormatos where StrIdFormato = '5252')
				BEGIN
					INSERT INTO TblMMFormatos (StrIdFormato, StrDescripcion, IntVersion, IntEstado, IntManConcepto,IntManTercero2) 
					VALUES ('5252', '5252 Saldo en Cuentas por Pagar al 31 de diciembre en Contratos de Colaboración Empresarial y Otros Contratos', 1, 1, 1, 1);
				END

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos ENABLE TRIGGER ALL

				-- Inserta Valores para los formatos

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL

				-- Formato 5247
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 1, 'pago', 'Pago o abono en cuenta');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 2)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 2, 'ivam', 'IVA mayor valor del costo o gasto');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 3)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 3, 'reprar', 'Retención en la fuente practicada RENTA');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 4)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 4, 'rasre', 'Retención en la fuente asumida RENTA');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 5)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 5, 'repric', 'Retención en la fuente practicada Iva Régimen Común');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5247' AND IntValor = 6)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5247', 6, 'rasnod', 'Retención en la fuente asumida no domiciliados');
				END

				-- Formato 5248
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5248' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES  ('5248', 1, 'ibure', 'Ingresos brutos recibidos');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5248' AND IntValor = 2)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5248', 2, 'dred', 'Devoluciones, rebajas y descuentos');
				END			

				-- Formato 5249
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5249' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5249', 1, 'ivad', 'IVA descontable');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5249' AND IntValor = 2)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5249', 2, 'ivar', 'IVA resultante por devoluciones en ventas anuladas, rescindidas o resueltas');
				END

				-- Formato 5250
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5250' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5250', 1, 'ivag', 'IVA generado');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5250' AND IntValor = 2)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5250', 2, 'ivar', 'IVA en devoluciones en compras anuladas, rescindidas o resueltas');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5250' AND IntValor = 3)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5250', 3, 'imco', 'Impuesto al consumo');
				END

				-- Formato 5251
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5251' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5251', 1, 'saldos', 'Saldo cuentas por cobrar al 31 de diciembre');
				END

				-- Formato 5252
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '5252' AND IntValor = 1)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES ('5252', 1, 'saldos', 'Saldo cuentas por cobrar al 31 de diciembre');
				END

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor ENABLE TRIGGER ALL

				-- Inserta Conceptos

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos DISABLE TRIGGER ALL

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1330')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1330', '1330 - Cuentas en participación');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1360')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1360', '1360 - Joint Venture');
				END
   
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1380')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1380', '1380 - Convenios de cooperación con entidades públicas');
				END
   
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '2230')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('2230', '2230 - Cuentas en participación');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '2260')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('2260', '2260 - Joint Venture');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '2280')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('2280', '2280 - Convenios de cooperación con entidades públicas');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4030')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4030', '4030 - Cuentas en participación');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4060')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4060', '4060 - Joint Venture');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4080')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4080', '4080 - Convenios de cooperación con entidades públicas');
				END

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos ENABLE TRIGGER ALL

				-- Inserta los conceptos asociados a cada formato

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptosFormato DISABLE TRIGGER ALL

				-- Formato 5247
				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5247');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5247');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5247');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5247');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5247');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5247');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5247')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5247');
				END

				-- Formato 5248
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5248');
				END  
  
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5248');
				END   
  
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5248');
				END   

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5248');
				END  

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5248');
				END  

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5248');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5248');
				END 

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5248')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5248');
				END

				-- Formato 5249
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5249');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5249')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5249');
				END

				-- Formato 5250
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5250');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5250')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5250');
				END

				-- Formato 5251
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5251');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5251')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5251');
				END

				-- Formato 5252
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4040' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4040', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4010' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4010', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4050' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4050', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4060' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4060', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4030' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4030', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '4080' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('4080', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1340' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1340', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1370' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1370', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1350' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1350', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1360' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1360', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1330' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1330', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '1380' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('1380', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2240' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2240', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2270' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2270', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2250' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2250', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2260' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2260', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2230' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2230', '5252');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrConcepto = '2280' AND StrFormato = '5252')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrConcepto,StrFormato)
					VALUES ('2280', '5252');
				END

				/********** CASO 785399 - Nuevos Campos **********/
				ALTER TABLE TblDocPagos DISABLE TRIGGER ALL
				UPDATE TblDocPagos SET IdSeguridad = NEWID()
				ALTER TABLE TblDocPagos ENABLE TRIGGER ALL


				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptosFormato ENABLE TRIGGER ALL


				/*Se eliminan permisos de Causaciones Happgi - ERP WEB*/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Opcion LIKE '2310213'
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Opcion LIKE '2310213'
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE Tblopciones DISABLE TRIGGER ALL
				DELETE FROM Tblopciones WHERE IdOpcion LIKE '2310213'
				ALTER TABLE Tblopciones ENABLE TRIGGER ALL";

			if (auth.app_edicion_codigo > 1)
			{
				sql += @"
					/*Se eliminan permisos de informes en los modulos Admin, contable y nómina - ERP WEB*/
					ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
					DELETE FROM TblOpcXPerfil WHERE Opcion LIKE '23104%' OR Opcion LIKE '24204%' OR  Opcion LIKE '25304%' OR Opcion LIKE '235003%' OR Opcion LIKE '235004%' OR Opcion = '2350021' OR Opcion = '2350023'
					ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

					ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
					DELETE FROM TblOpcXUsuario WHERE Opcion LIKE '23104%' OR Opcion LIKE '24204%' OR  Opcion LIKE '25304%' OR Opcion LIKE '235003%' OR Opcion LIKE '235004%' OR Opcion = '2350021' OR Opcion = '2350023'
					ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

					ALTER TABLE Tblopciones DISABLE TRIGGER ALL
					DELETE FROM Tblopciones WHERE IdOpcion LIKE '23104%' OR IdOpcion LIKE '24204%' OR  IdOpcion LIKE '25304%' OR IdOpcion LIKE '235003%' OR IdOpcion LIKE '235004%' OR IdOpcion = '2350021' OR IdOpcion = '2350023'
					ALTER TABLE Tblopciones ENABLE TRIGGER ALL";
			}


			sql += @"/********** CASO 785399 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPlantillaCamposVisor' AND TABLE_NAME = 'TblPlantillasReportes')
				BEGIN
					ALTER TABLE TblPlantillasReportes
					ADD StrPlantillaCamposVisor varchar(MAX) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntModoCo' AND TABLE_NAME = 'TblPlantillasReportes')
				BEGIN
					ALTER TABLE TblPlantillasReportes
					ADD IntModoCo int NOT NULL DEFAULT(2);
				END
			

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

			+ GestionPermisos.PermisosHappgiAdministrativo(auth)
			+ GestionPermisos.PermisosHappgiContable(auth)
			+ GestionPermisos.PermisosHappgiNomina(auth)
			+ GestionPermisos.PermisosHappgiPos(auth)
			+ GestionPermisos.PermisosHappgiCRM(auth)
			+ GestionPermisos.PermisosHappgiWMS(auth);

			if (seguridad_campos == 1)
			{
				sql += @"/********** CASO 752572 Nuevos Permisos **********/"

				+ GestionPermisos.GestionPermisoBD(1, "1011506", "Movimiento", "Movimiento", "Ppal", 1, "Movimiento", "10115", 2, 0)
				+ GestionPermisos.GestionPermisoBD(1, "1012207", "Movimiento", "Movimiento", "Ppal", 1, "Movimiento", "10122", 1, 0)
				+ GestionPermisos.GestionPermisoBD(2, "2012107", "Movimiento", "Movimiento", "Ppal", 1, "Movimiento", "20121", 2, 0)
				+ GestionPermisos.GestionPermisoBD(4, "4011507", "Movimiento", "Movimiento", "Ppal", 1, "Movimiento", "40115", 2, 0)
				+ GestionPermisos.GestionPermisoBD(4, "4012206", "Movimiento", "Movimiento", "Ppal", 1, "Movimiento", "40122", 2, 0);
			}

			sql += @"/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones ENABLE TRIGGER ALL";

			return sql;
		}

		/// <summary>
		/// Script versión 2024.4 Rev1
		/// Código Versión: 20244101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20244101(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.4 Rev1 ****************************************/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL

				UPDATE TblOpciones
				SET IdImagen = 2
				WHERE IdOpcion = '1012207'

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL

				DELETE FROM TblMMFormatosValor
				WHERE (StrFormato = '5247' AND IntValor = 7) or (StrFormato = '5248' AND IntValor = 3)

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL"

			+ GestionPermisos.PermisosHappgiAdministrativo(auth)
			+ GestionPermisos.PermisosHappgiContable(auth)
			+ GestionPermisos.PermisosHappgiNomina(auth)
			+ GestionPermisos.PermisosHappgiPos(auth)
			+ GestionPermisos.PermisosHappgiCRM(auth)
			+ GestionPermisos.PermisosHappgiWMS(auth);

			return sql;
		}

		/// <summary>
		/// Script versión 2024.4 Rev2
		/// Código Versión: 20244102
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20244102(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.4 Rev2 ****************************************/
				
				/********** CASO 788055 Actualización Campo **********/
				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrRutaFisica' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ALTER COLUMN StrRutaFisica varchar(200);
				END	

				/********** CASO 788055 Nuevos Permisos **********/				
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

			+ GestionPermisos.GestionPermisoBD(1, "1063131", "Actualiza Puntos", "UActualizaPuntos", "Ppal", 1, "Movimiento", "10631", 1, 0)
			+ ProcesosGenerales.PermisosXPerfil(1, "1063131") + ProcesosGenerales.PermisosXUsuario(1, "1063131");

			sql += @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL";

			return sql;
		}


		/// <summary>
		/// Script versión 2024.4 Rev3
		/// Código Versión: 20244103
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20244103(ObjAutenticacion auth)
		{
			string sql = @"
				/********** CASO 785234 Actualización Campo y datos **********/

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('intValor') and sys.objects.name='TblImpuesto1')
				BEGIN
					Drop statistics TblImpuesto1.intValor
				END;

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblImpuesto1 DISABLE TRIGGER ALL;

				/*Actualizar para que todos los valores actuales no sean NULL*/
				UPDATE TblImpuesto1
				SET intValor = 0
				WHERE intValor IS NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblImpuesto1 ENABLE TRIGGER ALL

				/*Eliminar restricción*/
				BEGIN TRY
					ALTER TABLE TblImpuesto1
					DROP CONSTRAINT DF_TblImpuesto1_intValor;
				END TRY
				BEGIN CATCH
				END CATCH				

				/*Modificar el campo para que no acepte valores NULL*/
				ALTER TABLE TblImpuesto1
				ALTER COLUMN intValor numeric(17, 5) NOT NULL;

				/*Agregar un valor por defecto para futuras inserciones*/
				ALTER TABLE TblImpuesto1
				ADD CONSTRAINT DF_TblImpuesto1_intValor DEFAULT 0 FOR intValor;
				";

			return sql;
		}


	}
}
