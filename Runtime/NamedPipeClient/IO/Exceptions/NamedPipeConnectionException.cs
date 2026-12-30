using System.IO;

namespace Lachee.IO.Exceptions
{
    public class NamedPipeConnectionException : IOException
    {
        internal NamedPipeConnectionException(string message) : base(message) { }
    }
}
