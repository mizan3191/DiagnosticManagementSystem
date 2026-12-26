using System;
using System.Collections.Generic;
using System.Text;

namespace Diagnostic.DataAccess.Ifaces.Common
{
    public interface IDbLogger
    {
        void CriticalEntry(string username, string message);
        void InfoEntry(string username, string message);
    }
}
