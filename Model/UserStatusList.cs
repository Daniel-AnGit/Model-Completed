using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserStatusList : List<UserStatus>
    {
        public UserStatusList() { }
        public UserStatusList(IEnumerable<UserStatus> list) : base(list) { }
        public UserStatusList(IEnumerable<BaseEntity> list) : base(list.Cast<UserStatus>().ToList()) { }
    }



}
