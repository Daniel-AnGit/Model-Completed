using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordFamList : List<WordFam>
    {
        public WordFamList() { }
        public WordFamList(IEnumerable<WordFam> list) : base(list) { }
        public WordFamList(IEnumerable<BaseEntity> list) : base(list.Cast<WordFam>().ToList()) { }
    }
}
