using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordList : List<Word>
    {
        public WordList() { }
        public WordList(IEnumerable<Word> list) : base(list) { }
        public WordList(IEnumerable<BaseEntity> list) : base(list.Cast<Word>().ToList()) { }
    }
}
