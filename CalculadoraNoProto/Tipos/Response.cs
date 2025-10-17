using System.Runtime.Serialization;

namespace CalculadoraNoProto.Tipos
{
    [DataContract]
    public class Response
    {
        [DataMember(Order = 1)]
        public float Resultado { get; set; }
    }
}
