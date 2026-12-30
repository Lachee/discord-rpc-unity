using System.IO;

namespace Lachee.IO.Exceptions
{
    public class NamedPipeReadException : IOException
    {
        public int ErrorCode { get; private set; }
        internal NamedPipeReadException(int err) : base("An exception occured while reading from the pipe. Error Code: " + err)
        {
            ErrorCode = err;
        }
    }
}
