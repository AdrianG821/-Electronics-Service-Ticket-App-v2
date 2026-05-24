using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProject
{
    internal class Session
    {
        string token;
        string name;
        public int id;
        DateTime expirationDate;

        public Session(string t, DateTime e, string n, int i)
        {
            token = t;
            name = n;
            id = i;
            expirationDate = e;

        }

        public bool CheckValability()
        {
            if (expirationDate != null && expirationDate > DateTime.UtcNow)
            {
                return true;
            }
            else
            {
                return false;
            }
        }



    }
}
