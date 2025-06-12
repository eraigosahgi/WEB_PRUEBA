using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Usuarios;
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

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_HistoricoClics : BaseObject<TblHistoricoClics>
    {
        #region Constructores 

        public Ctrl_HistoricoClics(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web

        #region Agregar 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega las consultas de productos.
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_producto">codigo_producto"</param>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="identificador_clic">identificador_clic</param>
        /// <returns>Las consultas de productos</returns>
        public TblHistoricoClics AgregarReporteProductos(string codigo_tercero, string codigo_producto, string codigo_usuario, string identificador_clic)
        {
            try
            {
                Ctrl_Usuarios clase_usuario = new Ctrl_Usuarios(autenticacion);

                HistoricoClics registro = new HistoricoClics();
                registro.CodigoEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                registro.CodigoUsuario = codigo_usuario;
                registro.FechaConsulta = Cl_Fecha.GetFecha();
                registro.FiltroBusqueda = codigo_producto;
                registro.TipoUsuario = clase_usuario.CosultarListaUsuarios(codigo_usuario).FirstOrDefault().IntUsuarioExterno;
                registro.IdentificadorClic = identificador_clic;

                if (!string.IsNullOrWhiteSpace(codigo_tercero))
                    registro.CodigoTercero = codigo_tercero;
                else
                    registro.CodigoTercero = "*";

                // valida los datos de la consulta.
                registro = Validar(registro, Crud.Insertar);

                // convertir el objeto a base de datos
                TblHistoricoClics datos_registro = Convertir(registro);

                // inserta el pago en la base de datos
                this.Add(datos_registro);

                return datos_registro;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion 

        #region Actualizar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la fecha y el usuario de generación del informe
        /// </summary>
        /// <param name="codigo_producto"></param>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public List<HistoricoClics> ActualizarDatosInforme(string codigo_producto, string usuario)
        {
            try
            {
                char separador = ',';
                //Convierte una cadena de texto en lista.
                List<string> lista_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);
                List<HistoricoClics> registros_actualizados = new List<HistoricoClics>();

                foreach (string item in lista_productos)
                {
                    List<TblHistoricoClics> registro_bd = null;

                    registro_bd = ConsultarTodo(item);

                    foreach (TblHistoricoClics item_bd in registro_bd)
                    {
                        item_bd.DatFechaInforme = Cl_Fecha.GetFecha();

                        // actualiza el registro en la base de datos
                        this.Edit(item_bd);

                        registros_actualizados.Add(Convertir(item_bd));
                    }
                }

                return registros_actualizados;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Convertir
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="TblHistoricoClicks" type="TblHistoricoClicks">objeto de base de datos</param>
        /// <returns type="HistoricoClicks">objeto de servicios</returns>
        public HistoricoClics Convertir(TblHistoricoClics objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblHistoricoClics", "TblHistoricoClics"));

                HistoricoClics retorno = new HistoricoClics();
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);

                TblUsuarios usuarios = ctrl_Usuarios.Consultar(objeto_bd.StrUsuario);

                retorno.CantidadCompras = objeto_bd.IntCompras;
                retorno.CantidadVentas = objeto_bd.IntVentas;
                retorno.CodigoEmpresa = objeto_bd.IntEmpresa;
                retorno.CodigoTercero = objeto_bd.StrTercero;
                retorno.CodigoUsuario = objeto_bd.StrUsuario;
                retorno.CodigoUsuarioInforme = objeto_bd.StrUsuarioInforme;
                retorno.FechaConsulta = objeto_bd.DatFechaConsulta;
                retorno.FechaInforme = (objeto_bd.DatFechaInforme.HasValue) ? objeto_bd.DatFechaInforme.Value : new DateTime(1900, 01, 01);
                retorno.FiltroBusqueda = objeto_bd.StrFiltroBusqueda;
                retorno.IdConsulta = objeto_bd.IntIdConsulta;
                retorno.NombreUsuario = usuarios.StrNombre;
                retorno.StockActual = objeto_bd.IntStockActual;
                retorno.TipoUsuario = objeto_bd.IntUsuarioTipo;
                retorno.IdentificadorClic = objeto_bd.StrIdentificadorClic;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="registro" type="registro">objeto de servicios</param>
        /// <returns type="TblHistoricoClicks">objeto de base de datos</returns>
        public TblHistoricoClics Convertir(HistoricoClics objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "HistoricoClics", "TblHistoricoClics"));

                TblHistoricoClics retorno = new TblHistoricoClics();

                retorno.IntCompras = objeto_ws.CantidadCompras;
                retorno.IntVentas = objeto_ws.CantidadVentas;
                retorno.IntEmpresa = objeto_ws.CodigoEmpresa;
                retorno.StrTercero = objeto_ws.CodigoTercero;
                retorno.StrUsuario = objeto_ws.CodigoUsuario;
                retorno.StrUsuarioInforme = objeto_ws.CodigoUsuarioInforme;
                retorno.DatFechaConsulta = objeto_ws.FechaConsulta;
                retorno.DatFechaInforme = objeto_ws.FechaInforme;
                retorno.StrFiltroBusqueda = objeto_ws.FiltroBusqueda;
                retorno.IntIdConsulta = objeto_ws.IdConsulta;
                retorno.IntStockActual = objeto_ws.StockActual;
                retorno.IntUsuarioTipo = objeto_ws.TipoUsuario;
                retorno.StrIdentificadorClic = objeto_ws.IdentificadorClic;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Insertar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega los datos de la consulta a la base de datos
        /// </summary>
        /// <param name="registros">registros</param>
        /// <returns>Los datos agregados</returns>
        public List<HistoricoClics> Agregar(List<HistoricoClics> registros)
        {
            try
            {
                List<HistoricoClics> datos_retorno = new List<HistoricoClics>();

                foreach (var item in registros)
                {
                    try
                    {
                        TblHistoricoClics tmp_pagos = Agregar(item);
                        datos_retorno.Add(Convertir(tmp_pagos));
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega los datos de los pagos a la base de datos
        /// </summary>
        /// <param name="registro">registro</param>
        /// <returns>datos de los pagos</returns>
        public TblHistoricoClics Agregar(HistoricoClics registro)
        {
            try
            {
                // valida que el objeto no contenga error
                if (registro.Error != null)
                    return Convertir(registro);

                // valida los datos de la consulta.
                registro = Validar(registro, Crud.Insertar);

                // convertir el objeto a base de datos
                TblHistoricoClics datos_registro = Convertir(registro);

                // inserta el pago en la base de datos
                this.Add(datos_registro);

                return datos_registro;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Valida los datos de la consulta.
        /// </summary>
        /// <param name="registro">registro</param>
        /// <param name="operador">operador</param>
        /// <returns>Datos consultados</returns>
        public HistoricoClics Validar(HistoricoClics registro, Crud operador)
        {
            Ctrl_Usuarios clase_usuario = new Ctrl_Usuarios(autenticacion);

            TblUsuarios clase_user_new = clase_usuario.Consultar(registro.CodigoUsuario);

            if (clase_user_new == null)
                throw new ApplicationException(string.Format("El código del usuario {0} que realizó la consulta, no existe.", registro.CodigoUsuario));

            if (operador == Crud.Insertar)
            {
                DateTime fecha_inicio = new DateTime();
                Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);

                List<TblHistoricoClics> datos_registro = Consultar();

                List<TblHistoricoClics> datos_filtro = datos_registro.Where(x => x.StrFiltroBusqueda.Equals(registro.FiltroBusqueda)).OrderByDescending(x => x.DatFechaConsulta).ToList();

                if (datos_filtro.Count() > 0)
                    fecha_inicio = datos_filtro.FirstOrDefault().DatFechaConsulta;
                else
                    fecha_inicio = Cl_Fecha.GetFecha();

                Ctrl_Saldo clase_saldo = new Ctrl_Saldo(autenticacion);
                registro.StockActual = clase_saldo.Obtener(registro.FiltroBusqueda, "*", "*", autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString()).Sum(x => x.Cantidad);

                decimal cantidad_ventas = 0;
                decimal cantidad_compras = 0;

                cantidad_compras = clase_documento.CantidadCompras("*", registro.FiltroBusqueda, fecha_inicio, Cl_Fecha.GetFecha());
                cantidad_ventas = clase_documento.CantidadVentas("*", registro.FiltroBusqueda, fecha_inicio, Cl_Fecha.GetFecha());

                registro.CantidadCompras = cantidad_compras;
                registro.CantidadVentas = cantidad_ventas;
            }

            return registro;
        }

        /// <summary>
        /// Valida si el usuario puede o no consultar de acuerdo al limite de clics y al número de consultas realizadas.
        /// El rango de fechas inicia el primer día del mes actual hasta la fecha actual.
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <returns>Valida la consulta del usuario</returns>
        public bool ValidaConsultaUsuario(string codigo_usuario)
        {
            try
            {
                //bool respuesta = true;
                Ctrl_Usuarios clase_usuario = new Ctrl_Usuarios(autenticacion);

                DateTime fecha_inicio = new DateTime(Cl_Fecha.GetFecha().Year, Cl_Fecha.GetFecha().Month, 01);
                DateTime fecha_fin = Cl_Fecha.GetFecha();

                //Número de consultas / clics asignadas al usuario.
                short numero_clics = clase_usuario.CosultarListaUsuarios(codigo_usuario).FirstOrDefault().IntClick;

                if (numero_clics == -1)
                    return true;

                //Cantidad de consultas realizadas desde el primer día del mes actual hasta la fecha actual.
                int numero_consultas = ConsultarPorFechas("*", codigo_usuario, fecha_inicio, fecha_fin).GroupBy(x => x.IdentificadorClic).Count();

                //Valida si el número de consultas es mayor al número de clics y retorna false.
                if (numero_consultas >= numero_clics)
                    return false;

                return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Consultar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los historicos
        /// </summary>
        /// <returns>Historicos</returns>
        public List<TblHistoricoClics> Consultar()
        {
            try
            {
                var lista_historico = (from item in context.TblHistoricoClics
                                       select item).ToList();

                return lista_historico;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los historicos convertido a objeto de servicios 
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="filtro_fecha">filtro_fecha</param>
        /// <returns>Historicos convertido a objeto de servicios</returns>
        public List<HistoricoClics> ConsultarLista(string codigo_producto, string codigo_usuario, bool filtro_fecha)
        {
            try
            {
                List<TblHistoricoClics> registros = (from consulta in context.TblHistoricoClics
                                                     where (consulta.StrFiltroBusqueda.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                                     && (consulta.StrUsuario.Equals(codigo_usuario) || codigo_usuario.Equals("*"))
                                                     && ((filtro_fecha) ? consulta.DatFechaInforme == null : false)
                                                     select consulta).ToList();

                return (from datos in registros select Convertir(datos)).ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el historico por rango de fechas convertidos a objeto de servicios.
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Historico por rango de fechas</returns>
        public List<HistoricoClics> ConsultarPorFechas(string codigo_producto, string codigo_usuario, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                List<TblHistoricoClics> registros = (from consulta in context.TblHistoricoClics
                                                     where (consulta.StrFiltroBusqueda.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                                     && (consulta.StrUsuario.Equals(codigo_usuario) || codigo_usuario.Equals("*"))
                                                     && (consulta.DatFechaConsulta >= fecha_inicio && consulta.DatFechaConsulta <= fecha_fin)
                                                     select consulta).ToList();

                return (from datos in registros select Convertir(datos)).ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el informe de demanda de los clientes-usuarios
        /// </summary>
        /// <param name="fecha_corte">fecha_corte</param>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="consultas_minimas">consultas_minimas</param>
        /// <param name="tipo_usuario">tipo_usuario</param>
        /// <returns>Informe de demanda</returns>
        public List<AnalisisDemanda> ConsultarDemandaUsuarios(DateTime fecha_corte, string codigo_usuario, string consultas_minimas, string tipo_usuario)
        {
            try
            {
                int minimo_clics = 0;
                int.TryParse(consultas_minimas, out minimo_clics);

                short tipo = 0;
                short.TryParse(tipo_usuario, out tipo);

                List<AnalisisDemanda> reporte = (from consulta in context.TblHistoricoClics
                                                 where (consulta.StrUsuario.Equals(codigo_usuario) || codigo_usuario.Equals("*"))
                                                 && (consulta.DatFechaConsulta <= fecha_corte.Date)
                                                 && (consulta.IntUsuarioTipo == tipo || tipo_usuario.Equals("*"))
                                                 group consulta by consulta.StrUsuario into retorno
                                                 select new AnalisisDemanda
                                                 {
                                                     CodigoBusqueda = retorno.FirstOrDefault().StrUsuario,
                                                     Descripcion = retorno.FirstOrDefault().TblUsuarios.StrNombre,
                                                     CantidadClics = retorno.GroupBy(x => x.StrIdentificadorClic).Count(),
                                                     CantidadClicsDisponibles = retorno.FirstOrDefault().TblUsuarios.IntClick,
                                                     UltimaBusqueda = retorno.OrderByDescending(datos => datos.DatFechaConsulta).FirstOrDefault().StrFiltroBusqueda,
                                                     FechaFin = retorno.OrderByDescending(datos => datos.DatFechaConsulta).FirstOrDefault().DatFechaConsulta
                                                 }).ToList();

                //Valida si el filtro consultas_minimas es asterisco para retornar todos los datos o los que cumplan con el minimo de consultas
                if (!consultas_minimas.Equals("*"))
                    reporte = reporte.Where(x => x.CantidadClics >= minimo_clics).ToList();

                DateTime fecha_inicio = new DateTime(Cl_Fecha.GetFecha().Year, Cl_Fecha.GetFecha().Month, 1);

                foreach (var item in reporte)
                {
                    item.CantidadClicsDisponibles = item.CantidadClicsDisponibles - ConsultarPorFechas("*", item.CodigoBusqueda, fecha_inicio, Cl_Fecha.GetFecha()).GroupBy(x => x.IdentificadorClic).Count();
                }
                return reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el informe de demanda de productos
        /// apartir de la última fecha de generación del informe hasta la fecha actual.
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="consultas_minimas">codigo_producto</param>
        /// <param name="criticidad">0: Ninguno - 1: Rojo (Calificación menor o igual a 1.7) - 2: Amarillo (Calificación entre 1.71 y 3) - 3: Verde (Calificación mayor a 3.1)</param>
        /// Análisis 1 (corresponde al 65%): Cantidades por clic (Cantidad en promedio / Numero de Clicks) * 100
        /// Análisis 2 (corresponde al 17.5%): Ventas por Cantidad (Cantidades vendidas/ Cantidad en promedio) * 100 
        /// Análisis 3 (corresponde al 17.5%): Ventas por Clic (Cantidades vendidas / Numero de Clics) * 100
        /// Calificación: Analisis1*65% + Analisis2*17.5% + Analisis3*17.5%
        /// <returns>Demanda de productos</returns>
        public List<AnalisisDemanda> ConsultarDemandaProductos(string codigo_producto, string consultas_minimas, string criticidad)
        {
            try
            {
                int minimo_clics = 0;
                int.TryParse(consultas_minimas, out minimo_clics);

                char separador = ',';

                List<AnalisisDemanda> reporte_retorno = new List<AnalisisDemanda>();
                //Convierte una cadena de texto en lista.
                List<string> lista_productos = Cl_Coleccion.ConvertirLista(codigo_producto, separador);

                List<string> lista_criticidad = Cl_Coleccion.ConvertirLista(criticidad, separador);

                //obtiene todos los registros de la bd.
                List<TblHistoricoClics> consulta_todos = Consultar().OrderByDescending(datos => datos.DatFechaInforme).ToList();

                List<AnalisisDemanda> reporte = (from consulta in context.TblHistoricoClics
                                                 join producto in context.TblProductos on consulta.StrFiltroBusqueda equals producto.StrIdProducto
                                                 where (lista_productos.Contains(consulta.StrFiltroBusqueda) || codigo_producto.Equals("*"))
                                                 && (consulta.DatFechaInforme == null)
                                                 group new { consulta, producto } by new { consulta.StrFiltroBusqueda } into retorno
                                                 select new AnalisisDemanda
                                                 {
                                                     CodigoBusqueda = retorno.FirstOrDefault().consulta.StrFiltroBusqueda,
                                                     Descripcion = retorno.FirstOrDefault().producto.StrDescripcion,
                                                     CantidadClics = retorno.Count(),
                                                     StockActual = retorno.OrderByDescending(datos => datos.consulta.DatFechaConsulta).FirstOrDefault().consulta.IntStockActual,
                                                     StockPromedio = (retorno.Sum(x => x.consulta.IntStockActual) / retorno.Count()),
                                                     CantidadVentas = retorno.Sum(x => x.consulta.IntVentas),
                                                     CantidadCompras = retorno.Sum(x => x.consulta.IntCompras),
                                                     FechaInicio = retorno.OrderBy(datos => datos.consulta.DatFechaConsulta).FirstOrDefault().consulta.DatFechaConsulta,
                                                     FechaFin = retorno.OrderByDescending(datos => datos.consulta.DatFechaConsulta).FirstOrDefault().consulta.DatFechaConsulta
                                                 }).ToList();


                //obtiene los tipos de analisis de la bd.
                Ctrl_TiposAnalisis ctrl_TiposAnalisis = new Ctrl_TiposAnalisis(autenticacion);
                List<TblTiposAnalisis> tipos_analisis = ctrl_TiposAnalisis.Consultar().ToList();

                //obtiene las clasificaciones de los analisis de la bd.
                List<TblTiposCalificacionAnalisis> clasificaciones_analisis = ctrl_TiposAnalisis.ConsultarCalificacion().ToList();

                //Valida si el filtro consultas_minimas es asterisco para retornar todos los datos o los que cumplan con el minimo de consultas.
                if (!consultas_minimas.Equals("*"))
                    reporte = reporte.Where(x => x.CantidadClics >= minimo_clics).ToList();

                foreach (AnalisisDemanda item in reporte)
                {
                    int i = 0;
                    //cantidad de clics.
                    int numero_clics = item.CantidadClics;
                    // Obtiene el stock de la última consulta
                    decimal cantidad_ultimo_clic = consulta_todos.Where(x => x.StrFiltroBusqueda.Equals(item.CodigoBusqueda)).OrderByDescending(x => x.DatFechaConsulta).FirstOrDefault().IntStockActual;

                    decimal calculo_promedio = 0, cantidad_promedio = 0;

                    if (cantidad_ultimo_clic > 0)
                    {
                        //Calcula el promedio
                        calculo_promedio = (cantidad_ultimo_clic / item.StockPromedio) * 100;
                        //Valida el calculo del promedio y define el dato que debe utilizar.
                        cantidad_promedio = ((calculo_promedio > tipos_analisis.Where(x => x.IntIdTipoAnalisis == 4).FirstOrDefault().IntPonderacion) ? cantidad_ultimo_clic : item.StockPromedio);

                        //Cantidad Total de Ventas
                        decimal cantidades_vendidas = item.CantidadVentas;

                        //Calculo Analisis 1.
                        decimal cantidad_por_clic = (cantidad_promedio / numero_clics) * 100;
                        //Calculo Analisis 2.
                        decimal ventas_por_cantidad = (cantidades_vendidas / cantidad_promedio) * 100;
                        //Calculo Analisis 3.
                        decimal ventas_por_clic = (cantidades_vendidas / numero_clics) * 100;

                        decimal calificacion_final = 0;

                        //recorre las clasificaciones para obtener la calificación final.
                        foreach (var clasificaciones in clasificaciones_analisis)
                        {
                            if (clasificaciones.IntCalificacion == null)
                                clasificaciones.IntCalificacion = 1;

                            if (clasificaciones.IntTipoAnalisis == 1)
                            {
                                if ((cantidad_por_clic > clasificaciones.IntValorDesde && cantidad_por_clic <= clasificaciones.IntValorHasta) || cantidad_por_clic == clasificaciones.IntValorIgual)
                                {
                                    decimal ponderacion = tipos_analisis.Where(x => x.IntIdTipoAnalisis == clasificaciones.IntTipoAnalisis).FirstOrDefault().IntPonderacion;
                                    calificacion_final += (clasificaciones.IntCalificacion.Value * ponderacion) / 100;
                                }
                            }
                            else if (clasificaciones.IntTipoAnalisis == 2)
                            {
                                if ((ventas_por_cantidad > clasificaciones.IntValorDesde && ventas_por_cantidad <= clasificaciones.IntValorHasta) || ventas_por_cantidad == clasificaciones.IntValorIgual)
                                {
                                    decimal ponderacion = tipos_analisis.Where(x => x.IntIdTipoAnalisis == clasificaciones.IntTipoAnalisis).FirstOrDefault().IntPonderacion;
                                    calificacion_final += (clasificaciones.IntCalificacion.Value * ponderacion) / 100;
                                }
                            }
                            else if (clasificaciones.IntTipoAnalisis == 3)
                            {
                                if ((ventas_por_clic > clasificaciones.IntValorDesde && ventas_por_clic <= clasificaciones.IntValorHasta) || ventas_por_clic == clasificaciones.IntValorIgual)
                                {
                                    decimal ponderacion = tipos_analisis.Where(x => x.IntIdTipoAnalisis == clasificaciones.IntTipoAnalisis).FirstOrDefault().IntPonderacion;
                                    calificacion_final += (clasificaciones.IntCalificacion.Value * ponderacion) / 100;
                                }
                            }

                            item.Calificacion = calificacion_final;

                            //valida la calificación del producto, para clasificar los registros por criticidad/calificaciones y filtrarlos según el parametro calificacion.
                            if (clasificaciones.IntTipoAnalisis == 5 && i == 0)
                            {
                                i++;
                                List<TblTiposCalificacionAnalisis> puntuaciones = ctrl_TiposAnalisis.ConsultarTodo(clasificaciones.IntTipoAnalisis);

                                foreach (TblTiposCalificacionAnalisis item_puntuacion in puntuaciones)
                                {
                                    if ((calificacion_final > item_puntuacion.IntValorDesde && calificacion_final <= item_puntuacion.IntValorHasta) || calificacion_final == item_puntuacion.IntValorIgual)
                                    {
                                        string calificacion = Convert.ToInt32(item_puntuacion.IntCalificacion).ToString();
                                        item.ValorCriticidad = Convert.ToInt32(item_puntuacion.IntCalificacion);

                                        if (lista_criticidad.Contains(calificacion) && !lista_criticidad.Contains("0"))
                                            reporte_retorno.Add(item);
                                    }
                                }
                            }
                        }
                    }
                }

                //Valida si el reporte es 0 para el retorno
                if (lista_criticidad.Contains("0"))
                    return reporte;
                else
                    return reporte_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista del filtro de busqueda
        /// </summary>
        /// <param name="filtro">filtro</param>
        /// <returns>Lista del filtro de busqueda</returns>
        public List<TblHistoricoClics> ConsultarTodo(string filtro)
        {
            try
            {
                var lista_historico = (from item in context.TblHistoricoClics
                                       where (item.StrFiltroBusqueda.Equals(filtro) || filtro.Equals("*"))
                                       && item.DatFechaInforme == null
                                       select item).ToList();

                return lista_historico;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #endregion
    }
}