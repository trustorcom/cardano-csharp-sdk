using System;

namespace Cardano.Core
{
    public class CardanoCliError : CardanoException
    {
        public CardanoCliError() : base() { }
        public CardanoCliError(string message) : base(message) { }
        public CardanoCliError(string message, Exception innerException)
            : base(message, innerException) { }
    }
}