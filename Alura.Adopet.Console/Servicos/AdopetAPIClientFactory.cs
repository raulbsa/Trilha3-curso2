using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Alura.Adopet.Console.Servicos
{
    public class AdopetAPIClientFactory : IHttpClientFactory
    {
        private string url = "http://localhost:5057";
        
        public HttpClient CreateClient(string name)
        {
            // esta construção de objeto está acontecendo tando no comando Import, quanto no comando List
            HttpClient _client = new HttpClient(); // objeto do tipo HttpClient, representa uma conexão HTTP, um cliente que vai se conectar com um servidor
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _client.BaseAddress = new Uri(url);
            return _client;
        }
    }
}
