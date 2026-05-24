using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProject
{
    internal static class SessionManager
    {
        public static Session CurrentSession{ get; private set; }

        public static void SetSession(string t, DateTime e, string n, int i)
        {
            CurrentSession = new Session(t, e, n, i);
        }

        public static void ClearSession()
        {
            CurrentSession = null;
        }

        public static bool SessionValid()
        {
            if (CurrentSession == null)
                return false;

            return CurrentSession.CheckValability();
        }

    }
}
