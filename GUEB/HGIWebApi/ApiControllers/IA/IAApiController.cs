using HGICtrlAdministrativo;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGInetFeAPI.ServicioResolucion;
using HGIWebApi.ApiControllers.Reportes;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.ApiFE
{
    public class IAApiController : ApiController
    {
        private const string ApiKey =  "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";
        private const string ApiUrl = "https://api.openai.com/v1/chat/completions";
        public class ChatMessage
        {
            public string role { get; set; } // "system", "user", "assistant"
            public string content { get; set; }
        }

        public static class ChatSessionStorage
        {
            private static readonly Dictionary<string, List<ChatMessage>> _sessions = new Dictionary<string, List<ChatMessage>>();

            public static List<ChatMessage> GetSession(string sessionId)
            {
                if (!_sessions.ContainsKey(sessionId))
                    _sessions[sessionId] = new List<ChatMessage>();

                return _sessions[sessionId];
            }

            public static void ResetSession(string sessionId)
            {
                if (_sessions.ContainsKey(sessionId))
                    _sessions.Remove(sessionId);
            }
        }

        // GET: api/FEResolucion
        [JwtAuthentication]
        [HttpPost]
        [Route("api/IA/Consultar")]
        public async Task<HttpResponseMessage> Consultar(consulta consulta)
        {
            string respuesta = string.Empty;

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                if (string.IsNullOrEmpty(consulta.Consulta) || consulta.Consulta.Equals("true"))
                {
                    return Request.CreateResponse(HttpStatusCode.OK, "No logramos identificar tu pregunta, por favor intenta nuevamente");
                }

                var response = await GetChatGPTResponse(consulta.Consulta, auth, consulta.SesionId);

                var resultado = await EjecutarConsultaSQL(response, auth, consulta.Consulta);

                respuesta += $"{resultado}";



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class consulta
        {
            public string Consulta { get; set; }
            public string Token { get; set; }
            public string SesionId { get; set; }
        }


        public async Task<string> GetChatGPTResponse(string consulta, ModeloAutenticacion auth, string SessionID)
        {

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");

                var conversation = ChatSessionStorage.GetSession(SessionID);

                if (!conversation.Any(m => m.role == "system"))
                {

                    string esquema = await GetEsquemaForSQL(auth);
                    conversation.Add(new ChatMessage
                    {
                        role = "system",
                        content = $@"
Eres un asistente SQL server experto. A continuación se muestra el esquema de la base de datos:
{esquema}
❗ Instrucciones importantes:
- devuelve solo la consulta SQL en SQL Server
- Si detectas que el usuario quiere que los datos se usen para escribir algo (como una carta, un análisis, un grafico), al final de la respuesta añade:
  -- requiere_post_procesamiento: true
- No agregues filtros por fecha a menos que el usuario lo pida.
- Solo devuelve SELECT., no devuelvas ningun sql que alterere de alguna manera la base de datos, solo usa consultas.
- Sin alias inventados. El campo 'Valor' no existe.
- Devuelve resultados con separador de miles es punto(.) y el formato para las fechas es yyyy-MM-dd
- Las instrucciones más recientes tienen prioridad sobre las anteriores.
- Si notas contradicciones, siempre usa la intención más reciente.
- Sin explicaciones, solo SQL plano."
                    });

                }

                var requestBody = new
                {
                    model = "gpt-5",
                    messages = conversation,
                    temperature = 1
                };

                conversation.Add(new ChatMessage
                {
                    role = "user",
                    content = consulta
                });

                string jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(ApiUrl, content);
                response.EnsureSuccessStatusCode();

                string responseJson = await response.Content.ReadAsStringAsync();
                dynamic responseObject = JsonConvert.DeserializeObject(responseJson);
                return responseObject.choices[0].message.content.ToString();
            }
        }

        private static async Task<string> GetChatGPTResponse2(string prompt, List<Dictionary<string, object>> data)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");

                string datosJson = JsonConvert.SerializeObject(data, Formatting.Indented);

                var requestBody = new
                {
                    model = "gpt-5",
                    messages = new[]
                {
                    new {role= "system", content = @"Eres un asistente redactor profesional. El usuario te dará instrucciones y datos para que generes contenido directamente, sin introducciones, sin explicaciones y sin comentarios previos,  sin mencionar que no puedes generar PDF ni instrucciones adicionales.
Tu tarea es entregar el texto listo para ser mostrado y procesado como un PDF por el sistema.  
Ejemplo: si el usuario pide un top 10 en PDF, devuelve el contenido estructurado (lista, tabla o texto) sin hablar del PDF ni herramientas externas.
❗ Instrucciones importantes:
-NO escribas frases como 'Aquí tienes...' o 'A continuación se muestra...'.
- Devuelve * *únicamente * *el contenido solicitado, por ejemplo: el HTML, la carta, el resumen, etc.
- Si vas a generar algun canvas, por favor coloca un id dinamico para evitar que se repita.
- no hace falta que generes el script de canvas porque ya lo tengo en el master<script src='https://cdn.jsdelivr.net/npm/canvasjs@3.2.5/canvasjs.min.js'></script>
-No uses bloques de código como ```html o ```.
-Si vas a usar canvas, no uses esto window.onload = function () {, trata de usar esto (function () {
"},
                    new { role = "user", content = string.Format(" En base a estos datos {0} {1}" ,datosJson, prompt )}
                },
                    temperature = 1
                };

                string jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(ApiUrl, content);
                response.EnsureSuccessStatusCode();

                string responseJson = await response.Content.ReadAsStringAsync();
                dynamic responseObject = JsonConvert.DeserializeObject(responseJson);
                return responseObject.choices[0].message.content.ToString();
            }
        }

        public static async Task<string> GetDataForAISQLNew(ModeloAutenticacion auth)
        {

            DateTime fechaInicio = new DateTime();

            DateTime fechaFin = new DateTime();

            ReportesController _ctrl = new ReportesController();
            var sql = _ctrl.ConsultarOrigenIA("", "Periodo", fechaInicio, fechaFin, "999", auth, false);

            var resultList = new List<Dictionary<string, object>>();

            string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Usuario);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                var columnName = reader.GetName(i);
                                var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                row[columnName] = value;
                            }

                            resultList.Add(row);
                        }
                    }
                }
            }

            // Convertir a JSON con Newtonsoft.Json
            var json = JsonConvert.SerializeObject(resultList, Formatting.Indented);
            return json;
        }

        public static async Task<string> GetEsquemaForSQL(ModeloAutenticacion auth)
        {

            DateTime fechaInicio = new DateTime();

            DateTime fechaFin = new DateTime();

            ReportesController _ctrl = new ReportesController();
            var sql = _ctrl.ConsultarOrigenIA("", "Periodo", fechaInicio, fechaFin, "999", auth, false);
            return sql;
        }


        static readonly Regex RxComments = new Regex(
    @"(--[^\r\n]*$)|(/\*.*?\*/)",
    RegexOptions.Singleline | RegexOptions.Multiline | RegexOptions.Compiled);

        static readonly Regex RxStrings = new Regex(
            @"N?'(?:''|[^'])*'",
            RegexOptions.Singleline | RegexOptions.Compiled);

        static readonly Regex RxDanger = new Regex(
            @"\b(delete|update|insert|truncate|drop|alter|create|rename|merge|exec|execute|sp_executesql|xp_cmdshell|dbcc|backup|restore|reconfigure|grant|revoke|deny|attach|detach|openrowset|opendatasource)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        static bool IsSafeSelectOnly(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql)) return false;

            // 1) Normaliza
            string s = sql;
            s = RxComments.Replace(s, " ");   // quita comentarios
            s = RxStrings.Replace(s, "''");   // neutraliza literales
            s = s.ToLowerInvariant();
            s = Regex.Replace(s, @"\s+", " ").Trim();

            // 2) Debe ser UNA sola sentencia y empezar por SELECT
            if (!s.StartsWith("select ")) return false;
            if (s.Contains(";")) return false; // evita sentencias múltiples

            // 3) No debe contener patrones peligrosos (por si intentan colar algo)
            if (RxDanger.IsMatch(s)) return false;

            // 4) Opcional: bloquea SELECT INTO (crea tablas)
            if (Regex.IsMatch(s, @"\bselect\b.*\binto\b")) return false;

            return true;
        }



        public static async Task<string> EjecutarConsultaSQL(string sql, ModeloAutenticacion auth, string consulta)
        {

            var resultList = new List<Dictionary<string, object>>();
            sql = LimpiarQuery(sql);
            if (sql.Contains("delete"))
            {
                return $"Error al ejecutar la consulta: No se permite este tipo de operaciones";
            }

            if (sql.Contains("update"))
            {
                return $"Error al ejecutar la consulta: No se permite este tipo de operaciones";
            }

            if (sql.Contains("insert"))
            {
                return $"Error al ejecutar la consulta: No se permite este tipo de operaciones";
            }
            if (sql.Contains("truncate"))
            {
                return $"Error al ejecutar la consulta: No se permite este tipo de operaciones";
            }
            if (sql.Contains("drop"))
            {
                return $"Error al ejecutar la consulta: No se permite este tipo de operaciones";
            }

            if (!IsSafeSelectOnly(sql))
                return "Error al ejecutar la consulta: solo se permiten consultas de lectura (SELECT).";

            var resultado = new StringBuilder();
            try
            {
                string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Usuario);

                using (var conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    bool volver_a_consultar_AI = false;
                    if (sql.Contains("-- requiere_post_procesamiento: true"))
                    {
                        volver_a_consultar_AI = true;
                        sql = sql.Replace("-- requiere_post_procesamiento: true", "");
                    }

                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!reader.HasRows)
                            return "<p>Sin resultados.</p>";

                        if (!volver_a_consultar_AI)
                        {
                            // Comienza la tabla
                            resultado.Append("<table class='table table-bordered table-striped table-sm'>");
                            resultado.Append("<thead><tr>");

                            // Cabeceras
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                resultado.AppendFormat("<th>{0}</th>", reader.GetName(i));
                            }
                            resultado.Append("</tr></thead><tbody>");

                            // Filas
                            while (await reader.ReadAsync())
                            {
                                resultado.Append("<tr>");
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    resultado.AppendFormat("<td>{0}</td>", reader[i]);
                                }
                                resultado.Append("</tr>");
                            }

                            resultado.Append("</tbody></table>");
                        }
                        else
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new Dictionary<string, object>();

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var columnName = reader.GetName(i);
                                    var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                    row[columnName] = value;
                                }

                                resultList.Add(row);
                            }

                            return await GetChatGPTResponse2(consulta, resultList);
                        }

                    }
                }

                return resultado.ToString();

            }
            catch (Exception ex)
            {
                if(ex.Message.Contains("Too Many Requests"))
                {
                    return $"Tu solicitud fue muy extensa o compleja, y el sistema superó el límite de procesamiento permitido en este momento.";
                }

                return $"Intente mejorar su consulta";
            }
        }

        static string LimpiarQuery(string input)
        {
            // Reemplazar manualmente sin usar StringComparison
            if (input.Contains("```sql"))
                input = input.Replace("```sql", "");

            if (input.Contains("```"))
                input = input.Replace("```", "");

            return input.Trim();
        }

        //public static async Task<string> GetDataForAISQL()
        //{
        //    string query = "SELECT  Nombre, Precio AS price, Stock FROM Productos ORDER BY Stock DESC";

        //    var resultList = new List<Dictionary<string, object>>();

        //    string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Usuario);


        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        await conn.OpenAsync();

        //        using (SqlCommand cmd = new SqlCommand(query, conn))
        //        {
        //            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
        //            {
        //                while (await reader.ReadAsync())
        //                {
        //                    var row = new Dictionary<string, object>();

        //                    for (int i = 0; i < reader.FieldCount; i++)
        //                    {
        //                        var columnName = reader.GetName(i);
        //                        var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
        //                        row[columnName] = value;
        //                    }

        //                    resultList.Add(row);
        //                }
        //            }
        //        }
        //    }

        //    // Convertir a JSON con Newtonsoft.Json
        //    var json = JsonConvert.SerializeObject(resultList, Formatting.Indented);
        //    return json;
        //}


    }


}
