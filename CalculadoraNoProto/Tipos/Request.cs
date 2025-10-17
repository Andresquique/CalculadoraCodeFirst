using System.Runtime.Serialization;

namespace CalculadoraNoProto.Tipos
{
    [DataContract]
    public class Request
    {
        [DataMember(Order = 1)]
        public float Valor1 { get; set; }

        [DataMember(Order = 2)]
        public float Valor2 { get; set; }
    }
}