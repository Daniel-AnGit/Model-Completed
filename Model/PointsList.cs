using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PointsList : List<Points>
    {
        public PointsList() { }
        public PointsList(IEnumerable<Points> list) : base(list) { }
        public PointsList(IEnumerable<BaseEntity> list) : base(list.Cast<Points>().ToList()) { }
    }

}
