using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordCompList : List<WordComp>
    {
        public WordCompList() { }
        public WordCompList(IEnumerable<WordComp> list) : base(list) { }
        public WordCompList(IEnumerable<BaseEntity> list) : base(list.Cast<WordComp>().ToList()) { }
    }



}
