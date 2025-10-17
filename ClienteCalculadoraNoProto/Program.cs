using CalculadoraNoProto.Contracts;
using CalculadoraNoProto.Services;
using CalculadoraNoProto.Tipos;
using Grpc.Net.Client;
using ProtoBuf.Grpc.Client;

namespace ClienteCalculadoraNoProto
{
    internal class Program
    {
        static async Task Main()
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7164");
            var client = channel.CreateGrpcService<ISumar>();
            var reply = await client.Sumar(new Request { Valor1 = 10, Valor2 = 3 });
            Console.WriteLine(reply.Resultado);
            Console.ReadKey();
        }
    }
}
