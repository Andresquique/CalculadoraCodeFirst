using CalculadoraNoProto.Services;
using ProtoBuf.Grpc.Server;

namespace CalculadoraNoProto
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCodeFirstGrpc();
            var app = builder.Build();

            app.MapGrpcService<SumarService>();
            app.Run();
        }
    }
}