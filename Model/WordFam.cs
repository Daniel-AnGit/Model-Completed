using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordFam : BaseEntity
    {
        private string desc;

        public string Desc { get => desc; set => desc = value; }
    }
}
