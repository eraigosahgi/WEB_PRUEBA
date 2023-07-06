using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{
    public class Ctrl_Menu
    {

        //Menu Dinamico
        public string ListaNodos = "";
        public int NivelPrincipal = 0;
        public int Orden = 1;
        List<ObjMenuGlobal> ListaGlobal = new List<ObjMenuGlobal>();
        //Menu Dinamico

        List<TblOpcionesAyuda> lista_objeto_ayuda = new List<TblOpcionesAyuda>();

        public string ActivarMenu(ModeloAutenticacion authentication, string Usuario)
        {

            try
            {
                HGICtrlGeneral.Usuarios.Ctrl_Permisos _opiones = new HGICtrlGeneral.Usuarios.Ctrl_Permisos(authentication);

                TblOpciones opciones = new TblOpciones();

                //Obtengo los datos de la tabla para crear el Menu            
                var DatosMenu = _opiones.ConsultarPorUsuario(Usuario, "*");


                if ((authentication.Empresa_Identificacion.Equals("8890") || authentication.Empresa_Identificacion.Equals("900802574")) && authentication.App_Codigo == 23)
                {
                    HGICtrlUtilidades.Objetos.PermisoUsuario item_registro = new HGICtrlUtilidades.Objetos.PermisoUsuario();
                    item_registro.Aplicacion = "23";
                    item_registro.Opcion = "231069";
                    item_registro.OpcionPadre = "23106";
                    item_registro.Descripcion = "Hgi";
                    item_registro.StrClaseCss = "icon-primitive-dot";
                    item_registro.StrUrl = "";
                    DatosMenu.Add(item_registro);

                    item_registro = new HGICtrlUtilidades.Objetos.PermisoUsuario();
                    item_registro.Aplicacion = "23";
                    item_registro.Opcion = "2310691";
                    item_registro.OpcionPadre = "231069";
                    item_registro.Descripcion = "Registro";
                    item_registro.StrClaseCss = "icon-display";
                    item_registro.StrUrl = "Registro";
                    DatosMenu.Add(item_registro);

                    //Si el nit es 8890, es el usuario para crear reportes y documentacion, 
                    //por lo que ahora se usara tambien para crear los clientes de happgi
                    if (authentication.Empresa_Identificacion.Equals("8890"))
                    {
                        item_registro = new HGICtrlUtilidades.Objetos.PermisoUsuario();
                        item_registro.Aplicacion = "23";
                        item_registro.Opcion = "2310692";
                        item_registro.OpcionPadre = "231069";
                        item_registro.Descripcion = "Crear Nuevo Cliente";
                        item_registro.StrClaseCss = "icon-user";
                        item_registro.StrUrl = "NuevoCliente";
                        DatosMenu.Add(item_registro);
                    }
                }

                //objeto_ayuda
                #region Ayuda
                try
                {
                    StreamReader reader2;
                    List<TblOpcionesAyuda> datos = new List<TblOpcionesAyuda>();
                    string ruta_archivo_documentacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion");
                    string archivo_ayuda = string.Empty;
                    string ayuda = string.Empty;

                    archivo_ayuda = string.Format(@"{0}/DocumentacionMenu/Documentacion.json", ruta_archivo_documentacion);

                    WebClient client = new WebClient();
                    Stream stream = client.OpenRead(archivo_ayuda);
                    reader2 = new StreamReader(stream);
                    ayuda = reader2.ReadToEnd();

                    try
                    {
                        if (!string.IsNullOrEmpty(ayuda))
                        {
                            datos = JsonConvert.DeserializeObject<List<TblOpcionesAyuda>>(ayuda);
                            lista_objeto_ayuda = datos.Where(x => !string.IsNullOrEmpty(x.StrAyuda)).ToList();
                        }
                        try
                        {
                            reader2.Close();
                        }
                        catch (Exception)
                        {
                        }

                    }
                    catch (Exception)
                    {
                        reader2.Close();
                    }


                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
                #endregion
                //***************


                List<ObjMenu> ListMenu = new List<ObjMenu>();
                int i = 0;
                foreach (var item in DatosMenu)
                {
                    try
                    {

                        int opcion_item = Convert.ToInt32(item.Opcion);//.Replace("-", ""));


                        if (opcion_item == 23104201)
                        {
                            string o = "";

                        }
                        int opcion_item_padre = Convert.ToInt32(item.OpcionPadre);//.Replace("-", ""));

                        if (i > 0)
                        {
                            ///Valido la existencia de padres en la lista
                            var Padre = from LMenu in ListMenu
                                        where LMenu.Id.Equals(opcion_item_padre)
                                        select LMenu;

                            //////Validar si el registro tiene un padre ya que si se ingresar un hijo sin padre, este genera un error al convertir la lista de Nodos
                            if (Padre.Count() > 0)
                                ListMenu.Add(new ObjMenu(opcion_item, opcion_item_padre, item.Descripcion, item.StrClaseCss, item.StrUrl));
                            i++;
                        }
                        else
                        {
                            ListMenu.Add(new ObjMenu(opcion_item, opcion_item_padre, item.Descripcion, item.StrClaseCss, item.StrUrl));
                            i++;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                if (DatosMenu.Count == 0)
                {
                    return "";
                }
                ///Convierte la lista en un Nodo         
                var rootArbols = Arbol<ObjMenu>.CreateTree(ListMenu, l => l.Id, l => l.ParentId);

                var rootArbol = rootArbols.Single();

                NivelPrincipal = 1;
                //ListaNodos += "-- Orden: " + Orden + " Nivel: " + NivelPrincipal + " Padre: " + rootArbol.Value.Descripcion;
                ListaGlobal.Add(new ObjMenuGlobal(rootArbol.Value.Id, rootArbol.Value.ParentId, rootArbol.Value.Descripcion, rootArbol.Value.Clase, rootArbol.Value.Ruta, Orden, NivelPrincipal));
                NivelPrincipal = 2;
                foreach (var Arbol in rootArbol)
                {
                    NodosHijosPadres(Arbol, NivelPrincipal);
                }

                /////////
                int nivelActual = 0;
                int nivelAnterior = 0;


                //Se define cabecera del menú principal
                //string Menu = @"<ul class='navbar-nav' id='MenuPrincipal'>";
                string Menu = @"<ul class='nav' id='MenuPrincipal'>";
                string TipoItemAnt = ""; //Menu, SubMenu,Opcion
                                         //Se itero la lista de permisos para ir creado los tag del menú
                foreach (var item in ListaGlobal)
                {

                    if (item.Id > 27)
                    {



                        //Validamos si el padre tiene Hijos
                        var Hijo = from LMenu in ListaGlobal
                                   where LMenu.ParentId.Equals(item.Id)
                                   select LMenu;

                        if (Hijo.Count() > 0 || !string.IsNullOrEmpty(item.Ruta))
                        {

                            //Cierra del tag cuando es submenu
                            if (nivelAnterior > 0)
                                // if (string.IsNullOrEmpty(item.Ruta))
                                if (item.Nivel < nivelAnterior)
                                    for (int j = item.Nivel; j <= nivelAnterior - 1; j++)
                                    {
                                        if (TipoItemAnt.Equals("Opcion"))
                                        {
                                            Menu += CerrarTagSubMenu();
                                            TipoItemAnt = "SubMenu";
                                        }
                                        else
                                        {
                                            Menu += CerrarTagMenu();
                                            TipoItemAnt = "";
                                        }
                                    }

                            //////////////////////////////////////////////////////////////////////////////////////////////                                                                                                                
                            //opción para  submenu
                            //si ruta es vacia, creo un tag de menu
                            //Se abre un tag de opciones
                            if (string.IsNullOrEmpty(item.Ruta))
                            {
                                if ((item.Nivel > nivelAnterior && !TipoItemAnt.Equals("Menu")) || TipoItemAnt.Equals(""))
                                {
                                    //Menu += GenerarTagMenu(item.Id, item.Descripcion, item.Clase, (nivelAnterior == 0) ? "class='nav-item nav-item-levels mega-menu-full'" : "");
                                    Menu += GenerarTagMenu(item.Id, item.Descripcion, item.Clase, "class='nav-item nav-item-levels mega-menu-full'");
                                    TipoItemAnt = "Menu";
                                }
                                else
                                {
                                    //							Menu += GenerarSubTagMenu(item.Id, item.Descripcion, item.Clase, (nivelAnterior == 0) ? "class='nav-item nav-item-levels mega-menu-full'" : "");
                                    Menu += GenerarSubTagMenu(item.Id, item.Descripcion, item.Clase, "class='nav-item nav-item-levels mega-menu-full'");
                                    TipoItemAnt = "SubMenu";
                                }
                            }

                            //si tengo ruta, entonces creo una opcion
                            //Opción de Menú con opción a redirección
                            if (!string.IsNullOrEmpty(item.Ruta))
                            {
                                Menu += GenerarTagMenuopt(item.Id, item.Ruta, item.Clase, item.Descripcion);
                                TipoItemAnt = "Opcion";
                            }

                            nivelAnterior = item.Nivel;
                            //////////////////////////////////////////////////////////////////////////////////////////////
                        }
                    }

                }


                var Resultado = Menu + CerrarTagSubMenu();

                //
                //" <ul class='nav-item nav-item-levels mega-menu-full'><a class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='font-size-icon icon-primitive-dot mr-2'></i>Ayuda</a>  <div class='dropdown-menu dropdown-content'> <div class='dropdown-content-body'><div class='row'><div class='col-md-3'><div class='font-size-menu line-height-sm font-weight-semibold text-uppercase mt-1'>Ayuda<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li id='menu_2530421'><a id='link_2530421' class='dropdown-item rounded' href='https://www.youtube.com/channel/UCeHqR2JPESYPk_zCy2EmlGw' target='_blank'><i class='font-size-icon icon-youtube'></i><span style='margin: -10px; font-size: 14px !important'>Canal YouTube</span></a></li><li id='menu_2530422'><a id='link_Manual_Usuario_Menu' class='dropdown-item rounded' href='https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf' target='_blank'><i class='font-size-icon icon-address-book2'></i><span style='margin: -10px; font-size: 14px !important'>Manual Usuario</span></a><li id='LinkManualUsuarioApp2'><a class='dropdown-item rounded' href='https://zoom.us/join?descargar=+Ingresar' target='_blank'><i class='font-size-icon icon-video-camera2'></i><span style='margin: -10px; font-size: 14px !important'>Soporte Remoto</span></a></li></ul></div></div></div></div></div></div></div></ul>"
                // string menu_ayuda = "</div></div></div></li><li class='nav-item nav-item-levels mega-menu-full'><a class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='font-size-icon icon-primitive-dot mr-2'></i>Ayuda</a>  <div class='dropdown-menu dropdown-content'> <div class='dropdown-content-body'><div class='row'><div class='col-md-3'><div class='font-size-menu line-height-sm font-weight-semibold text-uppercase mt-1'>Ayuda<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li id='menu_2530421'><a id='link_2530421' class='dropdown-item rounded' href='https://www.youtube.com/channel/UCeHqR2JPESYPk_zCy2EmlGw' target='_blank'><i class='font-size-icon icon-youtube'></i><span style='margin: -10px; font-size: 14px !important'> Canal YouTube</span></a></li><li><a id='link_Manual_Usuario_Menu' class='dropdown-item rounded' href='https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf' target='_blank'><i class='font-size-icon icon-address-book2'></i><span style='margin: -10px; font-size: 14px !important'> Manual Usuario</span></a><li id='LinkManualUsuarioApp2'><a class='dropdown-item rounded' href='https://anydesk.com/es/downloads/windows?descargar=Ingresar' target='_blank'><i class='font-size-icon icon-video-camera2'></i><span style='margin: -10px; font-size: 14px !important'> Soporte Remoto</span></a></li></ul></div></div></div></div></div></div></div></li>";
                //string menu_ayuda = "</div></div></div></li><li class='nav-item nav-item-levels mega-menu-full'><a class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='font-size-icon icon-primitive-dot mr-2'></i>Ayuda</a>	<div class='dropdown-menu dropdown-content'>		<div class='dropdown-content-body'>			<div class='row'>				<div class='col-md-3'>					<div class='line-height-sm font-weight-semibold text-uppercase mt-1'>Ayuda<div>						<div class='dropdown-divider mb-2'></div>						<div class='dropdown-item-group mb-3 mb-md-0'>							<ul class='list-unstyled'>							<li id='menu_2530421'><a id='link_2530421' class='dropdown-item rounded' href='https://www.youtube.com/channel/UCeHqR2JPESYPk_zCy2EmlGw' target='_blank'><i class='font-size-icon icon-youtube'></i><span style='margin: -10px; font-size: 14px !important'>Canal YouTube</span></a></li>								<li><a id='link_Manual_Usuario_Menu' style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' href='https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf' target='_blank'><i class='font-size-icon icon-address-book2'></i><span style='margin: -10px; font-size: 14px !important'>Manual Usuario</span></a>													<li id='LinkManualUsuarioApp3'><a style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' data-ng-click=\"ListaTabsMenu('LinkManualUsuarioApp3','Documentación Happgi','DocAyuda',false)\"><i class='font-size-icon icon-info22'></i><span style='margin: -10px; font-size: 14px !important'>Documentación</span></a></li>							</ul>						</div>					</div>					</div>				</div>			</div>		</div>	</div></li>";
                string menu_ayuda = "</div></div></div></li><li class='nav-item nav-item-levels mega-menu-full'><a class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='font-size-icon icon-primitive-dot mr-2'></i>Ayuda</a>	<div class='dropdown-menu dropdown-content'>		<div class='dropdown-content-body'>			<div class='row'>				<div class='col-md-3'>					<div class='line-height-sm font-weight-semibold text-uppercase mt-1'>Ayuda<div>						<div class='dropdown-divider mb-2'></div>						<div class='dropdown-item-group mb-3 mb-md-0'>							<ul class='list-unstyled'>							<li id='menu_2530421'><a id='link_2530421' class='dropdown-item rounded' href='https://www.youtube.com/channel/UCeHqR2JPESYPk_zCy2EmlGw' target='_blank'><i class='font-size-icon icon-youtube'></i><span style='margin: -10px; font-size: 14px !important'>Canal YouTube</span></a></li>								<li><a id='link_Manual_Usuario_Menu' style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' href='https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf' target='_blank'><i class='font-size-icon icon-address-book2'></i><span style='margin: -10px; font-size: 14px !important'>Manual Usuario</span></a>								<li id='LinkManualUsuarioApp2'><a style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' href='https://hgi.com.co/Descargas/Aplicativos/Soporte/HGIRemoto.zip?x15856' target='_blank'><i class='font-size-icon icon-video-camera2'></i><span style='margin: -10px; font-size: 14px !important'>Soporte Remoto</span></a></li>								<li id='LinkManualUsuarioApp3'><a style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' data-ng-click=\"ListaTabsMenu('LinkManualUsuarioApp3','Documentación Happgi','DocAyuda',false)\"><i class='font-size-icon icon-info22'></i><span style='margin: -10px; font-size: 14px !important'>Documentación</span></a></li>							</ul>						</div>					</div>					</div>				</div>			</div>		</div>	</div></li>";
                Resultado = Menu + menu_ayuda + "</div></div></div></div></div></div></div></li></ul>";
                //Resultado = Menu + "</div></div></div></div></div></div></div></li></ul>";
                ////Guardo el Menu en un Cookies para no tener que crear nuevamente el Menu
                //string NuevoCokkies = Menu + "</ul> </li> </ul>";
                //NuevoCokkies = NuevoCokkies.Replace("<", "xxx").Replace(">", "zzz");
                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        #region Menu Dinamico
        /// <summary>
        /// Crea un tag de menú para incluir items dentro 
        /// </summary>
        /// <param Descripcion="IdMenu"></param>
        /// <param Descripcion="DescripcionTag"></param>
        /// <param Descripcion="IconoTag"></param>
        /// <returns></returns>
        public string GenerarTagMenu(int IdMenu, string DescripcionTag, string IconoTag, string Activo)
        {


            return "<li " + Activo + "  id='menu_" + IdMenu + "'> " +
                        "<a  class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='font-size-icon " + IconoTag + " mr-2'></i>" + DescripcionTag + "</a>  " +
                            "<div class='dropdown-menu dropdown-content'> <div class='dropdown-content-body'><div class='row'>";

        }



        public string GenerarSubTagMenu(int IdMenu, string DescripcionTag, string IconoTag, string Activo)
        {
            return "<div class='col-md-3'><div class='line-height-sm font-weight-semibold text-uppercase mt-1'z>" + DescripcionTag + "<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'>";
        }

        /// <summary>
        /// //Cierra un tag cuando es un submenu
        /// </summary>
        /// <returns></returns>
        public string CerrarTagMenu()
        {
            return @"</div></div></div></li>";
        }

        public string CerrarTagSubMenu()
        {
            return @"</ul></div></div></div></div>";
        }
        /// <summary>
        /// Crea una opción en el menú con el parametro url para redirección
        /// </summary>
        /// <param Descripcion="IdMenu"></param>
        /// <param Descripcion="url"></param>
        /// <param Descripcion="Icono"></param>
        /// <param Descripcion="DescripcionMenu"></param>
        /// <returns></returns>
        public string GenerarTagMenuopt(int IdMenu, string url, string Icono, string DescripcionMenu)
        {

            string ayuda = "";

            var datos = lista_objeto_ayuda.Where(x => x.IdOpcion == IdMenu.ToString()).FirstOrDefault();

            if (datos != null)
            {

                try
                {
                    datos.StrAyuda = datos.StrAyuda.Replace("'", "");

                    string es_nuevo = (datos.IntNuevo) ? "color:orange;" : "";
                    ayuda = "<div class='col-md-2'>" +
                                    "<i class='icon-info22' style='cursor: pointer; width: 100%; text-align: left; " + es_nuevo + "  '  onclick =\"MostrarAyuda('" + Icono + "', '" + IdMenu + "');\" title='Ver documentación'></i>" +
                                "</div>";
                }
                catch (Exception)
                {

                }

            }

            return @"<li class='row'  id='menu_" + IdMenu + "'>" +
                        "<div class='col-md-10'>" +
                            "<a id='link_" + IdMenu + "' style='padding: 0.4rem 0.4rem !important' class='dropdown-item rounded' data-ng-click=\"ListaTabsMenu('" + IdMenu + "','" + DescripcionMenu + "','" + url + "', false)\"><i class='font-size-icon " + Icono + "'></i><span style = 'margin: -10px; font-size: 12px !important'>" + DescripcionMenu + "</span></a>" +
                        "</div>" +
                            ayuda +
                    "</li>";

            //return @"<li class='row'  id='menu_" + IdMenu + "'>" +
            //			"<div class='col-md-10'>" +
            //				"<a id='link_" + IdMenu + "' class='dropdown-item rounded' href='#!/" + url + "'><i class='font-size-icon " + Icono + "'></i><span style = 'margin: -10px; font-size: 14px !important'>" + DescripcionMenu + "</span></a>" +
            //			"</div>" +
            //				ayuda +
            //		"</li>";

            //return @"<li  id='menu_" + IdMenu + "'>" +
            //			"<a id='link_" + IdMenu + "' class='dropdown-item rounded' href='#!/" + url + "'><i class='font-size-icon " + Icono + "'></i><span style = 'margin: -10px; font-size: 14px !important'>" + DescripcionMenu + "</span></a>" +
            //		"</li>";
        }


        /// <summary>
        /// Objeto de Ayuda de sobre el Menu de Happgi
        /// </summary>
        public class ObjetoAyuda
        {
            public string IdOpcion { get; set; }
            public string Descripcion { get; set; }
            public string StrAyuda { get; set; }
            public bool IntNuevo { get; set; }
        }


        private void NodosHijosPadres(Arbol<ObjMenu> rootArbol, int nivel)
        {
            int NodoInterno = 1;
            NivelPrincipal = nivel;
            foreach (var Arbol in rootArbol)
            {

                //Valido si estoy en el mismo nodo Hijo para no crear nuevamente el padre en la nueva lista
                if (NodoInterno == 1)
                {
                    foreach (var Arbol2 in Arbol.Ancestors)
                    {
                        Orden += 1;
                        //ListaNodos += "-- Orden: " + Orden + " Nivel: " + NivelPrincipal + " Padre: " + Arbol2.Value.Descripcion;
                        ListaGlobal.Add(new ObjMenuGlobal(Arbol2.Value.Id, Arbol2.Value.ParentId, Arbol2.Value.Descripcion, Arbol2.Value.Clase, Arbol2.Value.Ruta, Orden, NivelPrincipal));
                        break;
                    }
                }
                Orden += 1;
                //Anexo el items a la lista como hijo
                //ListaNodos += "-- Orden: " + Orden + " Nivel: " + (NivelPrincipal + 1) + " Hijo: " + Arbol.Value.Descripcion;
                ListaGlobal.Add(new ObjMenuGlobal(Arbol.Value.Id, Arbol.Value.ParentId, Arbol.Value.Descripcion, Arbol.Value.Clase, Arbol.Value.Ruta, Orden, NivelPrincipal + 1));
                //Valido si este hijo tiene mas hijos
                foreach (var Arbol2 in Arbol)
                {
                    Orden += 1;
                    if (Arbol2.Children.Count() == 0)
                    {
                        //ListaNodos += "-- Orden: " + Orden + " Nivel: " + (NivelPrincipal + 2) + " Hijo: " + Arbol2.Value.Descripcion;
                        ListaGlobal.Add(new ObjMenuGlobal(Arbol2.Value.Id, Arbol2.Value.ParentId, Arbol2.Value.Descripcion, Arbol2.Value.Clase, Arbol2.Value.Ruta, Orden, NivelPrincipal + 2));
                    }
                    //Contar si el segundo hijo tiene otro hijo

                    NodosHijosPadres(Arbol2, NivelPrincipal + 2);

                    NivelPrincipal = NivelPrincipal - 2;
                }

                NodoInterno += 1;

            }

        }


        /// <summary>
        /// Retorna el modelo de autenticacion para el manejo de la Ayuda
        /// </summary>
        /// <returns>ModeloAutenticacion</returns>
        public ModeloAutenticacion ObtenerModeloAyuda()
        {

            string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
            string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
            string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

            ModeloAutenticacion auth;
            MotorBd motor = new MotorBd();
            auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

            return auth;

        }

    }

    /// <summary>
    /// Tipo de Objeto en el que deseo converir mi consulta de permisos
    /// </summary>
    public class ObjMenu
    {
        public int Id;
        public int? ParentId;
        public string Descripcion;
        public string Clase;
        public string Ruta;

        public ObjMenu(int Id, int? ParentId, string Descripcion, string Clase, string Ruta)
        {
            this.Id = Id;
            this.ParentId = ParentId;
            this.Descripcion = Descripcion;
            this.Clase = Clase;
            this.Ruta = Ruta;
        }
    }

    /// <summary>
    /// Tipo de Objeto en el que deseo convertir mi objeto de permisos a mi objeto que llenara el Menu
    /// </summary>

    public class ObjMenuGlobal
    {
        public int Id;
        public int? ParentId;
        public string Descripcion;
        public string Clase;
        public string Ruta;
        public int Orden;
        public int Nivel;

        public ObjMenuGlobal(int Id, int? ParentId, string Descripcion, string Clase, string Ruta, int Orden, int Nivel)
        {
            this.Id = Id;
            this.ParentId = ParentId;
            this.Descripcion = Descripcion;
            this.Clase = Clase;
            this.Ruta = Ruta;
            this.Orden = Orden;
            this.Nivel = Nivel;
        }
    }


    #endregion


}

