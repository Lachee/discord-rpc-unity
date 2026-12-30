using System.IO;

namespace Lachee.IO.Exceptions
{
    public class NamedPipeOpenException : IOException
    {
        public int ErrorCode { get; private set; }
        internal NamedPipeOpenException(int err) : base("An exception has occured while trying to open the pipe. Error Code: " + err)
        {
            ErrorCode = err;
        }        
    }
}
