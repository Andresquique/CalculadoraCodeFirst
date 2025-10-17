using CalculadoraNoProto.Tipos;
using ProtoBuf.Grpc;
using System.ServiceModel;

namespace CalculadoraNoProto.Contracts
{
    [ServiceContract]
    public interface ISumar
    {
        [OperationContract]
        public Task<Response> Sumar(Request request);
    }
}
