using CalculadoraNoProto;
using CalculadoraNoProto.Contracts;
using CalculadoraNoProto.Tipos;
using Grpc.Core;

namespace CalculadoraNoProto.Services
{
    public class SumarService : ISumar
    {
        public Task<Response> Sumar(Request request)
        {
            return Task.FromResult(new Response
            {
                Resultado = request.Valor1 + request.Valor2
            });
        }
    }
}
