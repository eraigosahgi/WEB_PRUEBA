using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Gestion_Comercial
{
    public class Ctrl_OportunidadesEntradas : BaseObject<TblOportunidadesEntradas>
    {
        #region Constructores 

        public Ctrl_OportunidadesEntradas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la entrada de oportunidad a la base de datos
        /// </summary>
        /// <param name="entradas">entradas</param>
        /// <returns>Oportunidad de base de datos</returns>
        public List<OportunidadesEntradas> Agregar(List<OportunidadesEntradas> entradas)
        {
            try
            {
                foreach (var item in entradas)
                {
                    try
                    {
                        TblOportunidadesEntradas tmp_entradas = Agregar(item);

                        item.Codigo = tmp_entradas.IdEntrada;

                        item.ArticuloParaDescripcion = ObtenerDescripcionArticuloPara((item.ArticuloPara.HasValue) ? item.ArticuloPara.Value : 0);
                        item.DescripcionEdad = (tmp_entradas.TblOportunidadesEdades != null) ? tmp_entradas.TblOportunidadesEdades.StrDescripcion : "";
                        item.DescripcionLinea = (tmp_entradas.TblReferenciaLinea != null) ? tmp_entradas.TblReferenciaLinea.StrDescripcion : "";
                        item.DescripcionMarca = (tmp_entradas.TblReferenciaMarca != null) ? tmp_entradas.TblReferenciaMarca.StrDescripcion : "";
                        item.DescripcionFuente = (tmp_entradas.TblFuentes != null) ? tmp_entradas.TblFuentes.Descripcion : "";
                        item.DescripcionPesupuesto = (tmp_entradas.TblOportunidadesPresupuesto != null) ? tmp_entradas.TblOportunidadesPresupuesto.StrDescripcion : "";
                        item.DescripcionVendedor = (tmp_entradas.TblVendedores != null) ? tmp_entradas.TblVendedores.StrNombre : "";
                        item.SexoDescripcion = ObtenerDescripcionArticuloPara((item.Sexo == null) ? item.Sexo : 0);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.creacion);
                    }
                }

                return entradas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la entrada de oportunidad a la base de datos
        /// </summary>
        /// <param name="entrada">entrada</param>
        /// <returns>Oportunidad a la base de datos</returns>
        public TblOportunidadesEntradas Agregar(OportunidadesEntradas entrada)
        {
            try
            {
                OportunidadesEntradas oportunidades_entradas = new OportunidadesEntradas();

                if (entrada.Fecha == DateTime.MinValue)
                {
                    entrada.Fecha = Cl_Fecha.GetFecha();
                }

                // valida que el objeto no contenga error
                if (entrada.Error != null)
                    return oportunidades_entradas.Convertir(entrada);

                // valida los datos de la entrada
                entrada = Validar(entrada);


                // convertir el objeto a base de datos
                TblOportunidadesEntradas ent = oportunidades_entradas.Convertir(entrada);

                // inserta el seguimiento en la base de datos
                var flag_datos = ent;
                this.Add(ent); 

                return ent;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las entradas de oportunidad detallada
        /// </summary>
        /// <param name="codigo_entrada">codigo_entrada</param>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_interes">codigo_interes</param>
        /// <param name="codigo_marca">codigo_marca</param>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Entradas de oportunidad detallada</returns>
        public List<OportunidadesEntradas> ObtenerDetalles(string codigo_entrada, string codigo_oportunidad, string codigo_vendedor,
            string codigo_interes, string codigo_marca, string codigo_fuente, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                char separador = ',';

                List<string> oportunidad = Cl_Coleccion.ConvertirLista(codigo_oportunidad, separador);
                List<string> vendedor = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);
                List<string> interes = Cl_Coleccion.ConvertirLista(codigo_interes, separador);
                List<string> marca = Cl_Coleccion.ConvertirLista(codigo_marca, separador);
                List<string> fuente = Cl_Coleccion.ConvertirLista(codigo_fuente, separador);

                int cod_entrada = -1;
                int.TryParse(codigo_entrada, out cod_entrada);

                fecha_inicio = fecha_inicio.Date;
                fecha_fin = fecha_fin.Date.AddDays(1).AddTicks(-1);

                var consulta = from entrada in context.TblOportunidadesEntradas
                               join edad in context.TblOportunidadesEdades on entrada.StrEdad equals edad.StrIdOportunidadesEdades
                               join fuentes in context.TblFuentes on entrada.StrFuente equals fuentes.IdFuente
                               join presup in context.TblOportunidadesPresupuesto on entrada.StrPresupuesto equals presup.StrIdOportunidadesPresupuesto
                               join linea in context.TblReferenciaLinea on entrada.StrReferenciaLinea equals linea.StrIdReferenciaLinea
                               join marcaJoin in context.TblReferenciaMarca on entrada.StrReferenciaMarca equals marcaJoin.StrIdReferenciaMarca
                               join vend in context.TblVendedores on entrada.StrVendedor equals vend.StrIdVendedor
                               where (entrada.IdEntrada == cod_entrada || codigo_entrada == "*")
                                     && (oportunidad.Contains(entrada.StrOportunidad) || codigo_oportunidad == "*")
                                     && (vendedor.Contains(entrada.StrVendedor) || codigo_vendedor == "*")
                                     && (interes.Contains(entrada.StrReferenciaLinea) || codigo_interes == "*")
                                     && (marca.Contains(entrada.StrReferenciaMarca) || codigo_marca == "*")
                                     && (fuente.Contains(entrada.StrFuente) || codigo_fuente == "*")
                                     && (entrada.DatFecha >= fecha_inicio && entrada.DatFecha <= fecha_fin)
                               select new
                               {
                                   Entrada = entrada,
                                   DescripcionEdad = edad.StrDescripcion,
                                   DescripcionFuente = fuentes.Descripcion,
                                   DescripcionPresupuesto = presup.StrDescripcion,
                                   DescripcionLinea = linea.StrDescripcion,
                                   DescripcionMarca = marcaJoin.StrDescripcion,
                                   DescripcionVendedor = vend.StrNombre
                               };
                    List<OportunidadesEntradas> reporte = consulta
                    .AsEnumerable()
                    .Select(reg => new OportunidadesEntradas
                    {
                        Codigo = reg.Entrada.IdEntrada,
                        Fecha = reg.Entrada.DatFecha ?? new DateTime(1900, 1, 1),
                        ArticuloPara = reg.Entrada.IntArticuloPara,
                        ArticuloParaDescripcion = ObtenerDescripcionArticuloPara(reg.Entrada.IntArticuloPara ?? 0),
                        Edad = reg.Entrada.StrEdad,
                        DescripcionEdad = reg.DescripcionEdad,
                        Fuentes = reg.Entrada.StrFuente,
                        DescripcionFuente = reg.DescripcionFuente,
                        Oportunidad = reg.Entrada.StrOportunidad,
                        Presupuesto = reg.Entrada.StrPresupuesto,
                        DescripcionPesupuesto = reg.DescripcionPresupuesto,
                        Interes = reg.Entrada.StrReferenciaLinea,
                        DescripcionLinea = reg.DescripcionLinea,
                        Marca = reg.Entrada.StrReferenciaMarca,
                        DescripcionMarca = reg.DescripcionMarca,
                        Sexo = reg.Entrada.BolSexo,
                        SexoDescripcion = ObtenerDescripcionArticuloPara(reg.Entrada.BolSexo),
                        Tercero = reg.Entrada.StrTercero,
                        Vendedor = reg.Entrada.StrVendedor,
                        DescripcionVendedor = reg.DescripcionVendedor
                    })
                    .OrderByDescending(detalle => detalle.Fecha)
                    .ToList();

                return reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la descripción de Articulo Para
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Genero</returns>
        public string ObtenerDescripcionArticuloPara(int codigo)
        {
            string art_para = string.Empty;
            try
            {
                switch (codigo)
                {
                    case 0:
                        art_para = "Mujer";
                        break;
                    case 1:
                        art_para = "Hombre";
                        break;
                    case 2:
                        art_para = "Bebé";
                        break;
                    default:
                        throw new Exception(string.Format("Dato {0} No Existe", art_para));
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return art_para;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
		/// Obtiene la información del filtro de búsqueda de oportunidad y tercero
		/// permite buscar por codigo, mail y telefono
		/// 1: tercero - 2: oportunidad        
        /// </summary>
        /// <param name="filtro_busqueda">filtro_busqueda</param>
        /// <returns>Información del filtro</returns>
        public List<ResumenMaestros> ObtenerResumenFiltro(string filtro_busqueda)
        {
            try
            {
                List<ResumenMaestros> lista_retorno = new List<ResumenMaestros>();

                //Consulta Terceros
                lista_retorno = (from tercero in context.TblTerceros
                                 where tercero.StrIdTercero.Contains(filtro_busqueda)
                                 || tercero.StrNombre.Contains(filtro_busqueda)
                                 || tercero.StrMail.Contains(filtro_busqueda)
                                 || tercero.StrTelefono.Contains(filtro_busqueda)
                                 select tercero).AsEnumerable().Select(tercero => new ResumenMaestros
                                 {
                                     Codigo = tercero.StrIdTercero,
                                     Nombre = tercero.StrNombre,
                                     Mail = tercero.StrMail,
                                     Telefono = tercero.StrTelefono,
                                     IdentificadorMestro = HGICtrlUtilidades.Enumerables.DatosFijos.Maestros.Terceros.GetHashCode(),
                                     DescripcionIdentificador = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<HGICtrlUtilidades.Enumerables.DatosFijos.Maestros>(HGICtrlUtilidades.Enumerables.DatosFijos.Maestros.Terceros.GetHashCode())),
                                     IdSeguridad = (tercero.IdSeguridad != null) ? tercero.IdSeguridad : Guid.Empty
                                 }).ToList();

                //Consulta Oportunidades
                lista_retorno.AddRange((from oportunidad in context.TblOportunidades
                                        where
                                        oportunidad.IdOportunidad.Contains(filtro_busqueda)
                                        || oportunidad.Nombre.Contains(filtro_busqueda)
                                        || oportunidad.Email.Contains(filtro_busqueda)
                                        || oportunidad.Telefono.Contains(filtro_busqueda)
                                        select oportunidad).AsEnumerable().Select(oportunidad =>  new ResumenMaestros
                                        {
                                            Codigo = oportunidad.IdOportunidad,
                                            Nombre = oportunidad.Nombre,
                                            Mail = oportunidad.Email,
                                            Telefono = oportunidad.Telefono,
                                            IdentificadorMestro = HGICtrlUtilidades.Enumerables.DatosFijos.Maestros.Oportunidades.GetHashCode(),
                                            DescripcionIdentificador = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<HGICtrlUtilidades.Enumerables.DatosFijos.Maestros>(HGICtrlUtilidades.Enumerables.DatosFijos.Maestros.Oportunidades.GetHashCode())),
                                            IdSeguridad = (oportunidad.IdSeguridad != null) ? oportunidad.IdSeguridad : Guid.Empty
                                        }).ToList());


                return lista_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las oportunidadesEntradas por código
        /// </summary>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_interes">codigo_interes</param>
        /// <param name="codigo_marca">codigo_marca</param>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>OportunidadesEntradas por código</returns>
        public List<TblOportunidadesEntradas> ConsultarLista(string codigo_oportunidad, string codigo_vendedor,
            string codigo_interes, string codigo_marca, string codigo_fuente, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                char separador = ',';
                List<string> oportunidad = Cl_Coleccion.ConvertirLista(codigo_oportunidad, separador);
                List<string> vendedor = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);
                List<string> interes = Cl_Coleccion.ConvertirLista(codigo_interes, separador);
                List<string> marca = Cl_Coleccion.ConvertirLista(codigo_marca, separador);
                List<string> fuente = Cl_Coleccion.ConvertirLista(codigo_fuente, separador);

                var entradas = (from _entrada in context.TblOportunidadesEntradas
                                where (oportunidad.Contains(_entrada.StrOportunidad) || codigo_oportunidad.Equals("*"))
                                    && (vendedor.Contains(_entrada.StrVendedor) || codigo_vendedor.Equals("*"))
                                    && (interes.Contains(_entrada.StrReferenciaLinea) || codigo_interes.Equals("*"))
                                    && (marca.Contains(_entrada.StrReferenciaMarca) || codigo_marca.Equals("*"))
                                    && (fuente.Contains(_entrada.StrFuente) || codigo_fuente.Equals("*"))
                                    && (_entrada.DatFecha >= fecha_inicio && _entrada.DatFecha <= fecha_fin)
                                select _entrada).ToList();

                return entradas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtener entrada detallada por código
        /// </summary>
        /// <param name="codigo_entrada">codigo_entrada</param>
        /// <returns>Entrada detallada por código</returns>
        public List<OportunidadesEntradasDetallada> ObtenerDetallada(string codigo_entrada)
        {
            try
            {
                Ctrl_OportunidadesEdades _edades = new Ctrl_OportunidadesEdades(autenticacion);        
                Ctrl_ReferenciaMarca _marcas = new Ctrl_ReferenciaMarca(autenticacion);  
                Ctrl_ReferenciaLinea _lineas = new Ctrl_ReferenciaLinea(autenticacion);     
                Ctrl_OportunidadesPresupuesto _presupuestos = new Ctrl_OportunidadesPresupuesto(autenticacion);
                Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
                Ctrl_Fuentes _fuentes = new Ctrl_Fuentes(autenticacion);
                Ctrl_Oportunidades _oportunidades = new Ctrl_Oportunidades(autenticacion);
                Ctrl_Terceros _terceros = new Ctrl_Terceros(autenticacion);

                int codigo = -1;
                int.TryParse(codigo_entrada, out codigo);

                List<OportunidadesEntradasDetallada> _reporte = (from _entrada in context.TblOportunidadesEntradas
                                                                 where (_entrada.IdEntrada == codigo || codigo_entrada.Equals("*"))
                                                                 select _entrada).AsEnumerable().Select(_entrada => new OportunidadesEntradasDetallada
                                                                 {
                                                                     ArticuloPara = _entrada.IntArticuloPara,
                                                                     Codigo = _entrada.IdEntrada,
                                                                     Edad = _edades.ObtenerEdades(_entrada.StrEdad),
                                                                     Fecha = (_entrada.DatFecha.HasValue) ? _entrada.DatFecha.Value : new DateTime(1900, 1, 1),
                                                                     Fuente = _fuentes.ObtenerFuente(_entrada.StrFuente),
                                                                     Oportunidad = _oportunidades.ObtenerDetalladaPorCodigo(_entrada.StrOportunidad, false),
                                                                     PresupuestoOportunidad = _presupuestos.ObtenerPresupuestos(_entrada.StrPresupuesto),
                                                                     ReferenciaLinea = _lineas.Obtener(_entrada.StrReferenciaLinea),
                                                                     ReferenciaMarca = _marcas.Obtener(_entrada.StrReferenciaMarca),
                                                                     Sexo = _entrada.BolSexo,
                                                                     Tercero = _terceros.ObtenerTercero(_entrada.StrTercero),
                                                                     Vendedor = _vendedor.ObtenerVendedor(_entrada.StrVendedor),
                                                                     ArticuloParaDescripcion = ObtenerDescripcionArticuloPara((_entrada.IntArticuloPara.HasValue) ? _entrada.IntArticuloPara.Value : 0),
                                                                     SexoDescripcion = ObtenerDescripcionArticuloPara(_entrada.BolSexo),
                                                                 }).ToList();

                return _reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Indicadores
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de las entradas de almacén
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <param name="oportunidad">oportunidad</param>
        /// <returns>Indicadores de las entradas de almacén</returns>
        public Crecimiento Indicadores(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                Crecimiento indicador = new Crecimiento();
                indicador.Nombre = "Entradas de Almacén";

                List<CrecimientoValores> entradas = (from _entrada in context.TblOportunidadesEntradas
                                                     where (_entrada.DatFecha >= fecha_inicial && _entrada.DatFecha <= fecha_final)
                                                     && (_entrada.StrVendedor.Equals(usuario) || usuario.Equals("*"))
                                                     && (_entrada.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                     && (_entrada.StrOportunidad.Equals(oportunidad) || oportunidad.Equals("*"))
                                                     orderby _entrada.DatFecha ascending
                                                     group _entrada by new { _entrada.DatFecha.Value.Month, _entrada.DatFecha.Value.Year } into fecha
                                                     select fecha).AsEnumerable().Select(recaudo => new CrecimientoValores
                                                     {
                                                         Anyo = recaudo.FirstOrDefault().DatFecha.Value.Year,
                                                         Mes = recaudo.FirstOrDefault().DatFecha.Value.Month,
                                                         NombreMes = Cl_Fecha.MesLetras(recaudo.FirstOrDefault().DatFecha.Value.Month),
                                                         Valor = recaudo.Count(),
                                                         CrecimientoIndicador = 0,
                                                         CrecimientoPorcentual = 0,
                                                         NombreCrecimiento = "Igual"
                                                     }).ToList();

                entradas = entradas.OrderBy(a => a.Anyo).ThenBy(m => m.Mes).ToList();

                indicador.Valores = new List<CrecimientoValores>();

                long diferencia_mes = Cl_Fecha.Diferencia(fecha_inicial, fecha_final, Cl_Fecha.DateInterval.Month) + 1;

                DateTime fecha_temp = fecha_inicial;

                for (int i = 0; i < diferencia_mes; i++)
                {
                    if (i >= 1)
                    {
                        fecha_temp = fecha_temp.AddMonths(1);
                    }

                    indicador.Valores.Add(new CrecimientoValores() { NombreCrecimiento = "Igual", CrecimientoIndicador = 0, CrecimientoPorcentual = 0, Valor = 0, Anyo = fecha_temp.Year, Mes = fecha_temp.Month, NombreMes = Cl_Fecha.MesLetras(fecha_temp.Month) });
                }

                CrecimientoValores indicador_anterior = null;

                if (entradas.Count() > 0)
                {
                    foreach (var item in indicador.Valores)
                    {
                        CrecimientoValores indicador_qry = entradas.Where(ind => ind.Anyo == item.Anyo && ind.Mes == item.Mes).FirstOrDefault();

                        //El indicador no es el primer item y el valor existe en el qry
                        if (indicador_anterior != null && indicador_qry != null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((indicador_qry.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                            item.Valor = indicador_qry.Valor;
                        }
                        else if (indicador_anterior != null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((item.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                        }
                        else if (indicador_anterior == null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = 0;
                        }
                        else
                        {
                            if (indicador_qry.Valor == 0)
                                item.CrecimientoIndicador = 0;
                            else
                                item.CrecimientoIndicador = 1;

                            item.Valor = indicador_qry.Valor;
                        }

                        //Calcula el porcentaje de crecimiento
                        item.CrecimientoPorcentual = item.CrecimientoIndicador * 100;

                        if (item.CrecimientoIndicador < 0)
                            item.NombreCrecimiento = "Decrecimiento";
                        else if (item.CrecimientoIndicador > 0)
                            item.NombreCrecimiento = "Crecimiento";

                        indicador_anterior = indicador_qry;
                    }
                }

                indicador.Valores = indicador.Valores.OrderByDescending(a => a.Anyo).ThenByDescending(m => m.Mes).ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Validar

        public OportunidadesEntradas Validar(OportunidadesEntradas entrada)
        {
            // Validar existencia del código de la Edad
            bool existeEdad = (from item in context.TblOportunidadesEdades
                               where item.StrIdOportunidadesEdades == entrada.Edad
                               select item).Any();
            if (!existeEdad)
                throw new ApplicationException($"El código de la Edad {entrada.Edad} no Existe.");

            // Validar existencia del código del Presupuesto
            bool existePresupuesto = (from item in context.TblOportunidadesPresupuesto
                                      where item.StrIdOportunidadesPresupuesto == entrada.Presupuesto
                                      select item).Any();
            if (!existePresupuesto)
                throw new ApplicationException($"El código del Presupuesto {entrada.Presupuesto} no Existe.");

            // Validar existencia del código de la Línea de Referencia
            bool existeLinea = (from item in context.TblReferenciaLinea
                                where item.StrIdReferenciaLinea == entrada.Interes
                                select item).Any();
            if (!existeLinea)
                throw new ApplicationException($"El código de la Línea de Referencia {entrada.Interes} no Existe.");

            // Validar existencia del código de la Marca de Referencia
            bool existeMarca = (from item in context.TblReferenciaMarca
                                where item.StrIdReferenciaMarca == entrada.Marca
                                select item).Any();
            if (!existeMarca)
                throw new ApplicationException($"El código de la Marca de Referencia {entrada.Marca} no Existe.");

            // Validar existencia del código del Vendedor
            bool existeVendedor = (from item in context.TblVendedores
                                   where item.StrIdVendedor == entrada.Vendedor
                                   select item).Any();
            if (!existeVendedor)
                throw new ApplicationException($"El código del Vendedor {entrada.Vendedor} no Existe.");

            // Validar existencia del código de la Fuente
            bool existeFuente = (from item in context.TblFuentes
                                 where item.IdFuente == entrada.Fuentes
                                 select item).Any();
            if (!existeFuente)
                throw new ApplicationException($"El código de la Fuente {entrada.Fuentes} no Existe.");

            // Validar existencia del código de la Oportunidad
            bool existeOportunidad = (from item in context.TblOportunidades
                                      where item.IdOportunidad == entrada.Oportunidad
                                      select item).Any();
            if (!existeOportunidad)
                throw new ApplicationException($"El código de la Oportunidad {entrada.Oportunidad} no Existe.");

            // Validar que la fecha no sea nula (DateTime nunca es null, pero puedes validar por defecto mínimo)
            if (entrada.Fecha == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Fecha", "DateTime"));

            return entrada;
        }
        
        #endregion

        #endregion

    }
}
