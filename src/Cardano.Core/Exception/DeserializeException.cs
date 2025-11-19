using System;

namespace Cardano.Core
{
    public class DeserializeException : CardanoException
    {
        public DeserializeException() : base() { }
        public DeserializeException(string message) : base(message) { }
        public DeserializeException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}