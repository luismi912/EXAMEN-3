using Newtonsoft.Json;
using libreria_presentaciones_piscinas_LM.interfaces;
using System.Text;

namespace libreria_presentaciones_piscinas_LM.Implementaciones
{
    public class Comunicaciones : IComunicaciones
    {
        public async Task<Dictionary<string, object>> EjecutarConsultar(Dictionary<string, object> datos)
        {
            var Url = datos["Url"].ToString();
            datos.Remove("Url");

            var httpCliente = new HttpClient();
            httpCliente.Timeout = new TimeSpan(0, 4, 0);
            Console.WriteLine(Url);
            var message = await httpCliente.GetAsync(Url);

            if (!message.IsSuccessStatusCode)
                throw new Exception("Error de comunicacion");

            var resp = await message.Content.ReadAsStringAsync();
            httpCliente.Dispose(); httpCliente = null;

            resp = Replace(resp);

            return new Dictionary<string, object>()
            {
                {"Valor", resp}
            };
        }

        public async Task<Dictionary<string, object>> EjecutarCalculo(Dictionary<string, object> datos)
        {
            var Url = datos["Url"].ToString();
            datos.Remove("Url");

            var stringData = datos.ContainsKey("Entidad") ? JsonConvert.SerializeObject(datos["Entidad"]) : "{}";

            var body = new StringContent(stringData, Encoding.UTF8, "application/json");

            var httpClient = new HttpClient();
            httpClient.Timeout = new TimeSpan(0, 4, 0);

            var message = await httpClient.PostAsync(Url, body);

            if (!message.IsSuccessStatusCode)
                throw new Exception("Error Comunicacion");

            var resp = await message.Content.ReadAsStringAsync();
            httpClient.Dispose(); httpClient = null;

            resp = Replace(resp);

            return new Dictionary<string, object>()
            {
                {"Valor", resp}
            };
        }

        public async Task<Dictionary<string, object>> EjecutarEliminar(Dictionary<string, object> datos)
        {
            var Url = datos["Url"].ToString();
            datos.Remove("Url");

            var httpClient = new HttpClient();
            httpClient.Timeout = new TimeSpan(0, 4, 0);

            var message = await httpClient.DeleteAsync(Url);

            if (!message.IsSuccessStatusCode)
                throw new Exception("Error Comunicacion");

            var resp = await message.Content.ReadAsStringAsync();
            httpClient.Dispose(); httpClient = null;

            resp = Replace(resp);

            return new Dictionary<string, object>()
            {
                {"Valor", resp}
            };
        }

        public async Task<Dictionary<string, object>> EjecutarGuardar(Dictionary<string, object> datos)
        {
            var Url = datos["Url"].ToString();
            datos.Remove("Url");

            var stringData = datos.ContainsKey("Entidad") ? JsonConvert.SerializeObject(datos["Entidad"]) : "{}";

            var body = new StringContent(stringData, Encoding.UTF8, "application/json");

            var httpClient = new HttpClient();
            httpClient.Timeout = new TimeSpan(0, 4, 0);

            var message = await httpClient.PostAsync(Url, body);

            if (!message.IsSuccessStatusCode)
                throw new Exception("Error Comunicacion");

            var resp = await message.Content.ReadAsStringAsync();
            httpClient.Dispose(); httpClient = null;

            resp = Replace(resp);

            return new Dictionary<string, object>()
            {
                {"Valor", resp}
            };
        }

        public async Task<Dictionary<string, object>> EjecutarModificar(Dictionary<string, object> datos)
        {
            var Url = datos["Url"].ToString();
            datos.Remove("Url");

            var stringData = datos.ContainsKey("Entidad") ? JsonConvert.SerializeObject(datos["Entidad"]) : "{}";

            var body = new StringContent(stringData, Encoding.UTF8, "application/json");

            var httpClient = new HttpClient();
            httpClient.Timeout = new TimeSpan(0, 4, 0);

            var message = await httpClient.PutAsync(Url, body);

            if (!message.IsSuccessStatusCode)
                throw new Exception("Error Comunicacion");

            var resp = await message.Content.ReadAsStringAsync();
            httpClient.Dispose(); httpClient = null;

            resp = Replace(resp);

            return new Dictionary<string, object>()
            {
                {"Valor", resp}
            };
        }

        private string Replace(string resp)
        {
            return resp.Replace("\\\\r\\\\n", "")
                .Replace("\\r\\n", "")
                .Replace("\\", "")
                .Replace("\\\"", "\"")
                .Replace("\"", "'")
                .Replace("'[", "[")
                .Replace("]'", "]")
                .Replace("'{'", "{'")
                .Replace("\\\\", "\\")
                .Replace("'}'", "'}")
                .Replace("}'", "}")
                .Replace("\\n", "")
                .Replace("\\r", "")
                .Replace("    ", "")
                .Replace("'{", "{")
                .Replace("\"", "")
                .Replace("  ", "")
                .Replace("null", "''");
        }
    }
}