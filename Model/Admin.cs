using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Admin : Person
    {
        private int accessLevel;
        private Roles roleId;

        public int AccessLevel { get => accessLevel; set => accessLevel = value; }
        public Roles RoleId { get => roleId; set => roleId = value; }
    }
}
