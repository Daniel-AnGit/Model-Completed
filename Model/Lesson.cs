using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Lesson : BaseEntity
    {
        private WordFam wordFamId;

        public WordFam WordFamId { get => wordFamId; set => wordFamId = value; }
    }
}
