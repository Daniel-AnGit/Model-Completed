using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : Person
    {
        private DateTime joinDate;

        public DateTime JoinDate { get => joinDate; set => joinDate = value; }
    }
}
