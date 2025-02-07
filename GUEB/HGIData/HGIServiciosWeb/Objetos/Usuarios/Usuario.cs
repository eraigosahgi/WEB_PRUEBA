using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Usuario
    {
        public string UsuarioNombre { get; set; }
        public string Nombre { get; set; }
        public string Clave { get; set; }
        public short Estado { get; set; }
        public string CodigoArea { get; set; }
        public string NombreArea { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public string Correo { get; set; }
        public string CodigoPerfil { get; set; }
        public string NombrePerfil { get; set; }
        public int TiempoSeguimientoGps { get; set; }
        public short UsuarioExterno { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public DateTime FechaSeguridad { get; set; }
        public short MuestraUsuarios { get; set; }
        public string TerceroSmart { get; set; }
        public System.Guid IdToken { get; set; }
        public DateTime FechaToken { get; set; }
        public string RutaInicioSmart { get; set; }
        public Error Error { get; set; }
        public short ClicsConsulta { get; set; }
        public string Dato1 { get; set; }
        public int ListaPrecio { get; set; }
    }
}
